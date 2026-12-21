using Andre.IO.VFS;
using StudioCore.Editors.MetadataEditor;
using SoulsFormats;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace StudioCore.Editors.FxEditor;

/// <summary>
/// Every effect in the project's sfx binders, by id. The index is built on a background task (binder file
/// tables only); an effect's FXR is read when it is first selected. Saving writes the effect to every binder
/// that holds it, through the project file system.
/// </summary>
public partial class FxBank : IDisposable
{
    public FxData Data;
    public ProjectEntry Project;

    /// <summary>Effects by id. Filled once indexing finishes; empty before.</summary>
    public SortedDictionary<int, FxEntry> Entries = new();

    // Indexing progress, read by the effect list
    public volatile bool IsIndexing;
    public volatile bool IsIndexed;
    public volatile int IndexedBinders;
    public volatile int TotalBinders;

    // Save progress, shown in the editor's menu bar. Recompressing a large binder (e.g. commoneffects) can take
    // tens of seconds, so the save shows where it is.
    public volatile bool IsSaving;
    public volatile int SaveDone;
    public volatile int SaveTotal;
    public volatile string SaveCurrent;

    /// <summary>Bumped whenever <see cref="Entries"/> is replaced, so lists can rebuild their caches.</summary>
    public int Version;

    private Task _indexTask;
    private CancellationTokenSource _cancel;
    private readonly ConcurrentQueue<SortedDictionary<int, FxEntry>> _finished = new();

    public FxBank(FxData data, ProjectEntry project)
    {
        Data = data;
        Project = project;
    }

    private VirtualFileSystem FS => Project.VFS.FS;

    // ---------------------------------------------------------------- index

    /// <summary>Starts indexing the sfx binders, once. Call every frame; results are picked up by <see cref="Update"/>.</summary>
    public void StartIndexing()
    {
        if (IsIndexing || IsIndexed)
            return;

        // In path order; DES / DS2 twins (x.ffxbnd beside x.ffxbnd.dcx) read once, from the .dcx
        var binders = FxBinderIndex.ReadOrder(Project.Locator.SfxFiles?.Entries ?? new(), e => e.Path, IsFfx);
        bool dlse = IsFfx;
        var effectExtension = EffectExtension;

        TotalBinders = binders.Count;
        IndexedBinders = 0;
        IsIndexing = true;
        _cancel = new CancellationTokenSource();
        var token = _cancel.Token;

        // The alias names are read on the main thread, before the task
        var aliases = new Dictionary<int, string>();
        if (Project.Handler.ProjectData?.Aliases != null
            && Project.Handler.ProjectData.Aliases.TryGetValue(ProjectAliasType.Particles, out var particles))
        {
            foreach (var a in particles)
                if (int.TryParse(a.ID, out var id))
                    aliases[id] = a.Name;
        }

        _indexTask = Task.Run(() =>
        {
            var entries = new SortedDictionary<int, FxEntry>();
            var textures = new Dictionary<string, List<FxBinderRef>>(StringComparer.OrdinalIgnoreCase);
            var models = new Dictionary<string, List<FxBinderRef>>(StringComparer.OrdinalIgnoreCase);
            var animations = new Dictionary<string, List<FxBinderRef>>(StringComparer.OrdinalIgnoreCase);
            // DLSE: every copy of each id, in binder order, grouped into versions once every binder is read
            var copies = new Dictionary<int, List<DlseCopy>>();
            bool effectTable = false;
            var tableBinders = new List<FileDictionaryEntry>();
            foreach (var binder in binders)
            {
                if (token.IsCancellationRequested)
                    return;

                try
                {
                    if (FS.FileExists(binder.Path))
                    {
                        var reader = FxBinderIndex.Open(FS.ReadFileOrThrow(binder.Path), dlse);

                        // Only a binder the project has saved can differ from the game's: its effects are compared
                        // with the game's copy of the binder (FX.md (Effect List and Effect Tree actions) §1)
                        Dictionary<string, byte[]> vanilla = null;
                        if (Project.VFS.ProjectFS.FileExists(binder.Path))
                            vanilla = ReadVanillaEffects(binder.Path);

                        var sorted = FxBinderIndex.Classify(reader, effectExtension);

                        // Each effect's ffxreslist, for copying into binders it's added to
                        var lists = new Dictionary<string, BinderFileHeader>(StringComparer.OrdinalIgnoreCase);
                        foreach (var f in sorted)
                            if (f.Kind == FxBinderFileKind.ResourceList)
                                lists[f.Key] = f.Header;

                        foreach (var f in sorted)
                        {
                            var file = f.Header;
                            Dictionary<string, List<FxBinderRef>> resources = null;
                            switch (f.Kind)
                            {
                                // DS2 / DS2S keep a per-effect table (FX.md, FFX §22.2): effects can't be added or removed until it's understood
                                case FxBinderFileKind.EffectTable:
                                    effectTable = true;
                                    if (!tableBinders.Contains(binder))
                                        tableBinders.Add(binder);
                                    continue;
                                // Effect textures (s<id>[_type].tpf), animations (s<id>.anibnd, beside a RichModel's
                                // FLVER) and models (s<id>.flver): which binders hold them, for the viewport
                                case FxBinderFileKind.Texture: resources = textures; break;
                                case FxBinderFileKind.Animation: resources = animations; break;
                                case FxBinderFileKind.Model: resources = models; break;
                                case FxBinderFileKind.Effect: break;
                                default: continue;
                            }
                            if (resources != null)
                            {
                                if (!resources.TryGetValue(f.Key, out var list))
                                    resources[f.Key] = list = new();
                                list.Add(new FxBinderRef(binder, file.Name));
                                continue;
                            }

                            int id = f.Id;

                            if (dlse)
                            {
                                if (!copies.TryGetValue(id, out var list))
                                    copies[id] = list = new();
                                byte[] original = null;
                                vanilla?.TryGetValue(file.Name, out original);
                                list.Add(new DlseCopy(new FxBinderRef(binder, file.Name), reader.ReadFile(file).ToArray(), vanilla != null, original));
                                continue;
                            }

                            if (!entries.TryGetValue(id, out var entry))
                            {
                                entry = new FxEntry { Id = id, Alias = aliases.GetValueOrDefault(id, "") };
                                entries[id] = entry;
                            }

                            var r = new FxBinderRef(binder, file.Name);
                            entry.Binders.Add(r);
                            entry.OnDisk[binder.Path] = r;

                            if (entry.ResourceList == null && lists.TryGetValue(entry.Stem, out var resourceList))
                                entry.ResourceList = reader.ReadFile(resourceList).ToArray();

                            // Keep the effect's bytes, packed, from the first binder that has it (copies in
                            // other binders are identical), so selecting it later never decompresses a binder
                            if (entry.Packed == null)
                            {
                                var bytes = reader.ReadFile(file);
                                entry.Packed = Pack(bytes.Span);
                                entry.PackedLength = bytes.Length;

                                // How it compares with the game's copy, judged from the binder it's read from
                                if (vanilla != null)
                                {
                                    if (!vanilla.TryGetValue(file.Name, out var original))
                                        entry.Vanilla = FxVanillaState.Added;
                                    else if (!bytes.Span.SequenceEqual(original))
                                    {
                                        entry.Vanilla = FxVanillaState.Modified;
                                        entry.VanillaPacked = Pack(original);
                                        entry.VanillaLength = original.Length;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("FX_Data_Failed_Index_Binder", binder.Path), e);
                }

                IndexedBinders++;
            }

            if (dlse)
                foreach (var (id, list) in copies)
                    entries[id] = MakeVersions(id, list, aliases.GetValueOrDefault(id, ""));

            // Each binder was decompressed whole (textures included, up to ~350 MB in ER); release those
            // buffers now rather than whenever the GC gets round to them
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: false, compacting: true);

            _finishedTextures = textures;
            _finishedModels = models;
            _finishedAnimations = animations;
            _finishedEffectTable = effectTable;
            _finishedTableBinders = tableBinders;
            _finished.Enqueue(entries);
        }, token);
    }

    /// <summary>
    /// Effect textures by name (s88610_a, as the TPF and the texture in it are named), with the binders holding
    /// them, in binder order. Filled by indexing.
    /// </summary>
    public Dictionary<string, List<FxBinderRef>> Textures { get; private set; } = new(StringComparer.OrdinalIgnoreCase);
    private volatile Dictionary<string, List<FxBinderRef>> _finishedTextures;

    /// <summary>
    /// The binders hold per-effect tables (.sfxparam: DS2, DS2S), kept in step when effects are added, renumbered or
    /// deleted (FX.md, FFX §22.8, F8b). Filled by indexing.
    /// </summary>
    public bool HasEffectTable { get; private set; }
    private volatile bool _finishedEffectTable;

    /// <summary>The binders holding effect tables (DS2: sfx9999; DS2S: sfx9999 and sfx9999_Append). Filled by indexing.</summary>
    public List<FileDictionaryEntry> TableBinders { get; private set; } = new();
    private volatile List<FileDictionaryEntry> _finishedTableBinders;

    /// <summary>Effect models by name (s88300), with the binders holding them. Filled by indexing.</summary>
    public Dictionary<string, List<FxBinderRef>> Models { get; private set; } = new(StringComparer.OrdinalIgnoreCase);
    private volatile Dictionary<string, List<FxBinderRef>> _finishedModels;

    /// <summary>Effect animations by name (s88760, as sfxhkxs88760.anibnd), with the binders holding them. Filled by indexing.</summary>
    public Dictionary<string, List<FxBinderRef>> Animations { get; private set; } = new(StringComparer.OrdinalIgnoreCase);
    private volatile Dictionary<string, List<FxBinderRef>> _finishedAnimations;

    /// <summary>The game's own copy of a binder: its effects' bytes by internal name. Empty when the game has no such binder.</summary>
    private Dictionary<string, byte[]> ReadVanillaEffects(string path)
    {
        var result = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        var vfs = Project.VFS.VanillaFS;
        if (!vfs.FileExists(path))
            return result;
        return FxBinderIndex.ReadEffects(FxBinderIndex.Open(vfs.ReadFileOrThrow(path), IsFfx), EffectExtension);
    }

    /// <summary>One binder's copy of a DLSE effect, as read by indexing.</summary>
    private sealed record DlseCopy(FxBinderRef Where, byte[] Bytes, bool VanillaKnown, byte[] Vanilla);

    /// <summary>
    /// The entry of a DLSE id: its copies grouped by content, in binder order, one entry per version (DES keeps
    /// different effects under one id in ds_sfxbnd_main and the other binders). The first version is the bank's entry
    /// and lists them all in <see cref="FxEntry.Versions"/>; each only holds the binders with its content.
    /// </summary>
    private static FxEntry MakeVersions(int id, List<DlseCopy> list, string alias)
    {
        var groups = new List<List<DlseCopy>>();
        foreach (var c in list)
        {
            var group = groups.FirstOrDefault(g => g[0].Bytes.AsSpan().SequenceEqual(c.Bytes));
            if (group == null)
                groups.Add(group = new());
            group.Add(c);
        }

        var versions = new List<FxEntry>();
        foreach (var group in groups)
        {
            var first = group[0];
            var entry = new FxEntry
            {
                Id = id,
                Alias = alias,
                NameStem = Path.GetFileNameWithoutExtension(first.Where.InternalName.Replace('\\', '/')),
                CopyVersions = groups.Count,
                Packed = Pack(first.Bytes),
                PackedLength = first.Bytes.Length,
            };
            // A binder holding the file twice under one name (DS2S sfx9999_Append) counts once: saving writes both
            foreach (var c in group)
            {
                if (!entry.Binders.Contains(c.Where))
                    entry.Binders.Add(c.Where);
                entry.OnDisk[c.Where.Binder.Path] = c.Where;
            }

            // How it compares with the game's copy, judged from the binder it's read from (as for FXR3)
            if (first.VanillaKnown)
            {
                if (first.Vanilla == null)
                    entry.Vanilla = FxVanillaState.Added;
                else if (!first.Vanilla.AsSpan().SequenceEqual(first.Bytes))
                {
                    entry.Vanilla = FxVanillaState.Modified;
                    entry.VanillaPacked = Pack(first.Vanilla);
                    entry.VanillaLength = first.Vanilla.Length;
                }
            }
            versions.Add(entry);
        }

        if (versions.Count > 1)
        {
            versions[0].Versions = versions;
            foreach (var v in versions.Skip(1))
                v.Primary = versions[0];
        }
        return versions[0];
    }

    /// <summary>The effects are an older game's .ffx files in BND3 or BND4 binders (DLSE: DES, DS2, DS2S; FXR1: DS1, DS1R).</summary>
    public bool IsFfx => Data.IsFfx;

    /// <summary>The effect files' extension in this game's binders.</summary>
    public string EffectExtension => IsFfx && Data.FfxGame != SoulsFormats.FfxGame.BB ? ".ffx" : ".fxr";

    /// <summary>A BND3 (DES, DS1, DS1R) or BND4 (DS2) binder, compressed or not.</summary>
    private static BinderReader OpenBinder(Memory<byte> bytes) => FxBinderIndex.Open(bytes, ffx: true);

    /// <summary>The game's copy of the effect, read fresh; null when it has none (or it's the same as the project's, see <see cref="ReadCopy"/>).</summary>
    public FXR ReadVanilla(FxEntry entry)
    {
        if (IsFfx)
            return null;
        try
        {
            return entry.Vanilla switch
            {
                FxVanillaState.Modified when entry.VanillaPacked != null => FXR.Read(Unpack(entry.VanillaPacked, entry.VanillaLength)),
                FxVanillaState.Same => ReadCopy(entry),
                _ => null,
            };
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// The game's copy of the effect as a file object of this game's format (FXR, FFXDLSE or FXR1), read fresh; null
    /// when the game has none (FX.md, FFX §22, F8: Revert and Compare with Vanilla for every format).
    /// </summary>
    public object ReadVanillaFile(FxEntry entry)
    {
        if (!IsFfx)
            return ReadVanilla(entry);
        try
        {
            return entry.Vanilla switch
            {
                FxVanillaState.Modified when entry.VanillaPacked != null => Model.FfxEffectFile.Read(Data.Format, Unpack(entry.VanillaPacked, entry.VanillaLength)),
                // Same: the packed copy is the game's, unless an unsaved edit is all that differs (then the packed bytes still are)
                FxVanillaState.Same when entry.Packed != null => Model.FfxEffectFile.Read(Data.Format, Unpack(entry.Packed, entry.PackedLength)),
                _ => null,
            };
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// The effect as it is now (unsaved edits included), as a separate file object of any format; null when it can't
    /// be read. Off the main thread only for an unloaded entry.
    /// </summary>
    public object ReadFileCopy(FxEntry entry)
    {
        try
        {
            if (entry.File != null)
                return Model.FfxEffectFile.Copy(entry.File);
            var packed = entry.Packed;
            return packed == null ? null : Model.FfxEffectFile.Read(Data.Format, Unpack(packed, entry.PackedLength));
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Puts a file object of this game's format in the entry as its loaded effect (the model is rebuilt from it).</summary>
    public static void SetLoaded(FxEntry entry, object file)
    {
        entry.Fxr = file as FXR;
        entry.Ffx = file as FFXDLSE;
        entry.Fxr1 = file as FXR1;
        entry.ModelCache = null;
    }

    /// <summary>
    /// How many digits the game pads effect names to: the shortest name in the bank (7 for DES, DS1, DS1R, DS2; 9 for
    /// BB and the FXR3 games), as vanilla names longer ids at their own length (§22.6).
    /// </summary>
    public int NameWidth
    {
        get
        {
            if (_nameWidthVersion != Version)
            {
                _nameWidth = Entries.Values.Select(e => e.Stem.Length - 1).Where(n => n > 0).DefaultIfEmpty(9).Min();
                _nameWidthVersion = Version;
            }
            return _nameWidth;
        }
    }
    private int _nameWidth = 9, _nameWidthVersion = -1;

    /// <summary>The file name stem a new effect with this id gets in this game (f0000030, f000620400).</summary>
    public string StemFor(int id) => IsFfx ? Model.FfxEffectFile.Stem(id, NameWidth) : $"f{id:D9}";

    /// <summary>s88300.flver(.dcx), or DS2's s000010.flv, with any folder, to s88300.</summary>
    public static bool TryParseModel(string internalName, out string name) => FxBinderIndex.TryParseModel(internalName, out name);

    /// <summary>
    /// The name of the texture (or model) with this id as a binder holds it, whatever its digit count (DES s0003,
    /// DS2 s000002, FXR3 s88610); null when no binder holds one. A typed texture (s88610_a) is found from its id too.
    /// </summary>
    public string ResourceName(Dictionary<string, List<FxBinderRef>> names, int id)
    {
        foreach (var name in names.Keys)
        {
            var digits = name[1..];
            int underscore = digits.IndexOf('_');
            if (underscore >= 0)
                digits = digits[..underscore];
            if (int.TryParse(digits, out var n) && n == id)
                return name;
        }
        return null;
    }

    /// <summary>s88760.anibnd(.dcx), with any folder, to s88760.</summary>
    public static bool TryParseAnibnd(string internalName, out string name) => FxBinderIndex.TryParseAnibnd(internalName, out name);

    /// <summary>s88610_a.tpf(.dcx), with any folder, to s88610_a.</summary>
    public static bool TryParseTexture(string internalName, out string name) => FxBinderIndex.TryParseTexture(internalName, out name);

    // FXRs are mostly zeros and repeated words, so they pack small (the index holds one per effect)
    private static byte[] Pack(ReadOnlySpan<byte> data)
    {
        using var output = new MemoryStream();
        using (var deflate = new System.IO.Compression.DeflateStream(output, System.IO.Compression.CompressionLevel.Fastest))
            deflate.Write(data);
        return output.ToArray();
    }

    /// <summary>
    /// The effect's bytes as a save would write them: the loaded file when it has unsaved edits, else the packed copy
    /// from indexing; null when it has neither (FX Merge's view of mine, FX Merge Plan §5). Main thread.
    /// </summary>
    public byte[] CurrentBytes(FxEntry entry)
    {
        if (entry.IsLoaded && entry.IsDirty)
            return Model.FfxEffectFile.Write(entry.File);
        return entry.Packed == null ? null : Unpack(entry.Packed, entry.PackedLength);
    }

    internal static byte[] Unpack(byte[] packed, int length)
    {
        var result = new byte[length];
        using var deflate = new System.IO.Compression.DeflateStream(new MemoryStream(packed), System.IO.Compression.CompressionMode.Decompress);
        deflate.ReadExactly(result);
        return result;
    }

    /// <summary>Picks up a finished index. Call on the main thread.</summary>
    public void Update()
    {
        ApplySavedResources();

        if (_finished.TryDequeue(out var entries))
        {
            Entries = entries;

            // Reads of the old index's entries, which nothing asks for any more
            _reads.Clear();

            Textures = _finishedTextures ?? Textures;
            Models = _finishedModels ?? Models;
            Animations = _finishedAnimations ?? Animations;
            HasEffectTable = _finishedEffectTable;
            TableBinders = _finishedTableBinders ?? new();
            IsIndexing = false;
            IsIndexed = true;
            Version++;
            Smithbox.Log(this, LOC.Get("FX_Data_Indexed", entries.Count, TotalBinders));
        }
    }

    /// <summary>f000620400.fxr (with any folder) to 620400.</summary>
    public static bool TryParseId(string internalName, out int id) => TryParseId(internalName, ".fxr", out id);

    /// <summary>f000620400.fxr, or f0000030.ffx with <paramref name="extension"/> ".ffx" (with any folder), to the id.</summary>
    public static bool TryParseId(string internalName, string extension, out int id) => FxBinderIndex.TryParseId(internalName, extension, out id);

    // ---------------------------------------------------------------- load

    /// <summary>
    /// Reads the effect if it isn't loaded: from the packed copy made while indexing (no binder is read), or,
    /// without one, from its first binder. Returns false on failure (logged).
    /// </summary>
    public bool Load(FxEntry entry)
    {
        if (entry.IsLoaded)
            return true;

        var request = ReadRequest.For(this, entry);
        if (request == null)
            return false;

        var file = request.Read();
        if (file == null)
            return false;

        SetLoaded(entry, file);
        entry.IsDirty = false;
        return true;
    }

    // ---------------------------------------------------------------- background load

    // The effects being read on pool threads, by entry; a failed read stays here (null result) so it isn't retried
    // every frame. Main thread only.
    private readonly Dictionary<FxEntry, Task<object>> _reads = new(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Loads the effect without holding the main thread: the first call starts reading and parsing it on a pool
    /// thread, as map and model loads do, and a later call (the next frames) puts the result in the entry. Call on
    /// the main thread, each frame until it is <see cref="FxLoadState.Loaded"/>. A failure is logged once, and stays
    /// <see cref="FxLoadState.Failed"/> until the entry is reloaded.
    /// </summary>
    public FxLoadState LoadInBackground(FxEntry entry)
    {
        if (entry.IsLoaded)
        {
            _reads.Remove(entry);
            return FxLoadState.Loaded;
        }

        if (!_reads.TryGetValue(entry, out var read))
        {
            var request = ReadRequest.For(this, entry);
            if (request == null)
                return FxLoadState.Failed;

            _reads[entry] = read = Task.Run(request.Read);
        }

        if (!read.IsCompleted)
            return FxLoadState.Loading;

        var file = read.Result;
        if (file == null)
            return FxLoadState.Failed;

        _reads.Remove(entry);
        SetLoaded(entry, file);
        entry.IsDirty = false;
        return FxLoadState.Loaded;
    }

    /// <summary>
    /// Forgets a background read nothing waits for any more (an effect passed over in the list), so its parsed file
    /// isn't held. A read still running finishes and is dropped.
    /// </summary>
    public void ForgetRead(FxEntry entry)
    {
        if (entry != null)
            _reads.Remove(entry);
    }

    /// <summary>Whether the effect is being read on a pool thread (see <see cref="LoadInBackground"/>)</summary>
    public bool IsReading(FxEntry entry) => entry != null && _reads.TryGetValue(entry, out var read) && !read.IsCompleted;

    /// <summary>
    /// What reading one effect needs, taken from the entry on the main thread, so the read itself (a pool thread's,
    /// for <see cref="LoadInBackground"/>) touches nothing the main thread changes.
    /// </summary>
    private sealed class ReadRequest
    {
        private FxBank Bank;
        private string Stem;
        private byte[] Packed;
        private int PackedLength;
        private string BinderPath;
        private string InternalName;

        public static ReadRequest For(FxBank bank, FxEntry entry)
        {
            var source = entry.Binders.FirstOrDefault();
            if (source == null)
                return null;

            return new ReadRequest
            {
                Bank = bank,
                Stem = entry.Stem,
                Packed = entry.Packed,
                PackedLength = entry.PackedLength,
                BinderPath = source.Binder.Path,
                InternalName = source.InternalName,
            };
        }

        /// <summary>
        /// The effect as this game's file object, from the packed copy made while indexing (no binder is read), or,
        /// without one, from its first binder. Null on failure (logged). Safe off the main thread.
        /// </summary>
        public object Read()
        {
            try
            {
                if (Packed != null)
                    return Bank.ReadFile(Unpack(Packed, PackedLength));

                var fs = Bank.FS;
                var reader = Bank.IsFfx ? OpenBinder(fs.ReadFileOrThrow(BinderPath)) : new BND4Reader(fs.ReadFileOrThrow(BinderPath));
                var file = reader.Files.FirstOrDefault(f => f.Name == InternalName);
                if (file == null)
                {
                    Smithbox.LogError(Bank, LOC.Get("FX_Data_Failed_Find_Effect", Stem, BinderPath));
                    return null;
                }

                return Bank.ReadFile(reader.ReadFile(file));
            }
            catch (Exception e)
            {
                Smithbox.LogError(Bank, LOC.Get("FX_Data_Failed_Read_Effect", Stem, BinderPath), e);
                return null;
            }
        }
    }

    /// <summary>Reads an effect's bytes as this game's format (an FXR1, FFXDLSE or FXR). Safe off the main thread.</summary>
    private object ReadFile(Memory<byte> bytes)
    {
        if (Data.Format == Model.FxFormat.Fxr1)
            return FXR1.Read(bytes);
        if (IsFfx)
            return FFXDLSE.Read(bytes);
        return FXR.Read(bytes);
    }

    /// <summary>
    /// A separate copy of the effect, read from the packed bytes without loading the entry (for surveys of the whole
    /// bank, which shouldn't keep thousands of effects in memory). Null if it can't be read, and for DLSE games
    /// (the surveys read FXRs). Safe off the main thread.
    /// </summary>
    public FXR ReadCopy(FxEntry entry)
    {
        if (IsFfx)
            return null;
        try
        {
            var packed = entry.Packed;
            return packed == null ? null : FXR.Read(Unpack(packed, entry.PackedLength));
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// A DLSE game's effect as a separate copy (FX.md, FFX §21, F7a templates): the loaded file written and
    /// read back when the entry is loaded (so edits count), else read from the packed bytes. Null when it can't be read.
    /// </summary>
    public FFXDLSE ReadFfxCopy(FxEntry entry)
    {
        if (!IsFfx)
            return null;
        try
        {
            if (entry.Ffx != null)
                return FFXDLSE.Read(entry.Ffx.Write());
            var packed = entry.Packed;
            return packed == null ? null : FFXDLSE.Read(Unpack(packed, entry.PackedLength));
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// An FXR1 / FXR v2 game's effect as a separate copy (FX.md, FFX §21.8, F7b templates): the loaded file
    /// written and read back when the entry is loaded, else read from the packed bytes. Null when it can't be read.
    /// </summary>
    public FXR1 ReadFxr1Copy(FxEntry entry)
    {
        if (Data.Format != Model.FxFormat.Fxr1)
            return null;
        try
        {
            if (entry.Fxr1 != null)
                return FXR1.Read(entry.Fxr1.Write());
            var packed = entry.Packed;
            return packed == null ? null : FXR1.Read(Unpack(packed, entry.PackedLength));
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Adds an effect made in the editor. It's written into its binders on the next save.</summary>
    public void AddNew(FxEntry entry)
    {
        entry.IsNew = entry.OnDisk.Count == 0;
        if (entry.IsNew)
            entry.Vanilla = FxVanillaState.Added;
        Restore(entry);
    }

    /// <summary>Takes a new effect out again (its creation was undone). Once saved, the next save removes its files.</summary>
    public void RemoveNew(FxEntry entry) => Delete(entry);

    /// <summary>
    /// Effects deleted in the editor whose files are still in binders: the next save removes them
    /// (FX.md (Effect List and Effect Tree actions) §2). Their ids stay taken until then.
    /// </summary>
    public List<FxEntry> Deleted = new();

    /// <summary>Whether an effect id is in use, or was deleted and not saved since.</summary>
    public bool IsIdTaken(int id) => Entries.ContainsKey(id) || Deleted.Any(e => e.Id == id);

    /// <summary>The first id from <paramref name="from"/> up that isn't taken.</summary>
    public int FreeId(int from)
    {
        int id = Math.Max(0, from);
        while (IsIdTaken(id))
            id++;
        return id;
    }

    /// <summary>Takes an effect out of the bank; its files go on the next save. Undone by <see cref="Restore"/>.</summary>
    public void Delete(FxEntry entry)
    {
        if (Entries.TryGetValue(entry.Id, out var e) && e == entry)
            Entries.Remove(entry.Id);
        if (entry.OnDisk.Count > 0 && !Deleted.Contains(entry))
            Deleted.Add(entry);
        Version++;
    }

    /// <summary>Puts an effect (back) in the bank; it's written to its binders on the next save.</summary>
    public void Restore(FxEntry entry)
    {
        Deleted.Remove(entry);
        Entries[entry.Id] = entry;
        // Every version of the id (DES): after a save removed their files, each is written back to its own binders
        foreach (var v in entry.AllVersions)
            v.IsDirty = true;
        // DS2 / DS2S: a save that deleted it also removed its table records, which come back with it
        if (entry.RecordBodies != null)
            entry.NeedsRecord = true;
        Version++;
    }

    /// <summary>Whether a save has anything to do: modified effects, or files to add or remove.</summary>
    public bool HasChanges => Deleted.Count > 0 || PendingResources.Count > 0 || AllEntries.Any(e => e.IsLoaded && e.IsDirty);

    /// <summary>Every entry, with every version of the ids that have several (DES).</summary>
    public IEnumerable<FxEntry> AllEntries => Entries.Values.SelectMany(e => e.Versions ?? (IEnumerable<FxEntry>)new[] { e });

    /// <summary>Every file the next save removes: from binders an effect left, and every file of a deleted effect.</summary>
    public List<(FxEntry entry, FxBinderRef where)> PendingRemovals()
    {
        var result = new List<(FxEntry, FxBinderRef)>();
        // Every version of an id (DES keeps two under some ids, each in its own binders)
        foreach (var e in AllEntries)
            if (e.OnDisk.Count > 0 && e.MembershipChanged)
                foreach (var r in e.OnDisk.Values)
                    if (!e.InBinder(r.Binder.Path))
                        result.Add((e, r));
        foreach (var e in Deleted.SelectMany(d => d.AllVersions))
            foreach (var r in e.OnDisk.Values)
                result.Add((e, r));
        return result;
    }

    /// <summary>Notes a version change, so lists rebuild (binder membership, aliases).</summary>
    public void Touch() => Version++;

    /// <summary>The internal name an effect would have in a binder, from another effect's name there.</summary>
    public static string SiblingName(string internalName, string stem, string extension) => FxBinderOps.SiblingName(internalName, stem, extension);

    /// <summary>Drops unsaved changes: reads the effect again from the project's files.</summary>
    public bool Reload(FxEntry entry)
    {
        // A new effect has nothing saved to go back to
        if (entry.IsNew)
            return true;

        // A background read (or its failure) is of the file as it was
        _reads.Remove(entry);

        entry.Fxr = null;
        entry.Ffx = null;
        entry.Fxr1 = null;
        entry.IsDirty = false;
        return Load(entry);
    }

    public void MarkDirty(FxEntry entry)
    {
        if (entry != null)
            entry.IsDirty = true;
    }

    public IEnumerable<FxEntry> DirtyEntries => AllEntries.Where(e => e.IsLoaded && e.IsDirty);

    // ---------------------------------------------------------------- save

    /// <summary>Saves the given effects. Each binder they touch is read and written once.</summary>
    public async Task<bool> Save(IEnumerable<FxEntry> entries)
    {
        // What to do is settled on the calling (main) thread, before the work moves off it
        if (IsFfx)
        {
            var dlse = entries.Where(e => e.Ffx != null || e.Fxr1 != null).ToList();
            var dlseRemovals = PendingRemovals();
            var dlseDeleted = Deleted.ToList();
            // DS2 / DS2S effect tables: new ids that need a record, deleted ids whose record goes (§22.8)
            var recordAdds = HasEffectTable ? AllEntries.Where(e => e.NeedsRecord).ToList() : new();
            var recordRemoves = HasEffectTable ? dlseDeleted.Where(d => !Entries.ContainsKey(d.Id)).ToList() : new();
            var dlseResources = PendingResources.ToList();
            await Task.Yield();
            return SaveDlse(dlse, dlseRemovals, dlseDeleted, recordAdds, recordRemoves, dlseResources);
        }
        var list = entries.Where(e => e.Fxr != null).ToList();
        var removals = PendingRemovals();
        var deleted = Deleted.ToList();
        // Imported textures and models, as they are now: an import made while the save runs waits for the next one
        var resources = PendingResources.ToList();

        await Task.Yield();

        if (list.Count == 0 && removals.Count == 0 && resources.Count == 0)
        {
            Smithbox.Log(this, LOC.Get("FX_Data_Save_Nothing"));
            return true;
        }

        Smithbox.Log(this, LOC.Get("FX_Data_Save_Start", list.Count, list.Sum(e => e.Binders.Count), Project.Descriptor.ProjectPath));
        if (removals.Count > 0)
            Smithbox.Log(this, LOC.Get("FX_Data_Save_Removals", removals.Count));

        // Serialize on the calling thread order, then write per binder
        var bytes = new Dictionary<FxEntry, byte[]>();
        // Each effect's edit version before it is serialized: one edited while the binders are written stays unsaved
        var versions = new Dictionary<FxEntry, long>();
        foreach (var entry in list)
        {
            try
            {
                versions[entry] = entry.Edits.BeginSave();
                if (entry.Fxr.Version == FXR.FXRVersion.Sekiro)
                    entry.Fxr.RebuildReferences();
                bytes[entry] = entry.Fxr.Write();
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("FX_Data_Failed_Write_Effect", entry.Stem), e);
            }
        }

        // Every binder touched: by a write, or by a removal
        var work = bytes.Keys
            .SelectMany(e => e.Binders.Select(b => (binder: b.Binder, entry: e, r: b, remove: false)))
            .Concat(removals.Select(x => (binder: x.where.Binder, x.entry, r: x.where, remove: true)))
            .GroupBy(x => x.binder.Path, StringComparer.OrdinalIgnoreCase)
            .Select(g => (binder: g.First().binder, items: g.ToList()))
            .ToList();

        // Binders only an import touches are read and written too; those an effect touches take it in the same write
        foreach (var binder in resources.SelectMany(p => p.Binders))
            if (!work.Any(w => w.binder.Path.Equals(binder.Path, StringComparison.OrdinalIgnoreCase)))
                work.Add((binder, new()));

        SaveTotal = work.Count;
        SaveDone = 0;

        bool ok = true;
        var done = new List<(FxEntry entry, FxBinderRef r, bool remove)>();
        foreach (var (binderEntry, group) in work)
        {
            SaveCurrent = binderEntry.Filename;
            try
            {
                var bnd = BND4.Read(FS.ReadFileOrThrow(binderEntry.Path));
                bool groupOk = true;

                // Removals first, so an id deleted and made again in one save gets a fresh file
                foreach (var (_, entry, r, _) in group.Where(x => x.remove))
                    FxBinderOps.RemoveEffectFile(bnd, r.InternalName, entry.Stem);

                foreach (var (_, entry, r, _) in group.Where(x => !x.remove))
                {
                    var file = bnd.Files.FirstOrDefault(f => f.Name == r.InternalName);
                    // A binder the effect wasn't in yet (a new effect, or Add to Binder) gets the file
                    if (file == null && !entry.OnDisk.ContainsKey(binderEntry.Path))
                        file = AddEffectFile(bnd, entry, r.InternalName);
                    if (file == null)
                    {
                        Smithbox.LogError(this, LOC.Get("FX_Data_Failed_Find_Effect", entry.Stem, binderEntry.Path));
                        ok = groupOk = false;
                        continue;
                    }
                    file.Bytes = bytes[entry];
                    UpdateResourceList(bnd, entry);
                }
                var resourcesWritten = WritePendingResources(bnd.Files, binderEntry.Path, resources);
                var written = bnd.Write();
                Project.VFS.ProjectFS.WriteFile(binderEntry.Path, written);
                Smithbox.Log(this, LOC.Get("FX_Data_Saved_Binder", binderEntry.Path, group.Count(), written.Length / 1024));

                if (groupOk)
                    done.AddRange(group.Select(x => (x.entry, x.r, x.remove)));
                OnResourcesWritten(binderEntry, resourcesWritten);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("FX_Data_Failed_Write_Binder", binderEntry.Path), e);
                ok = false;
            }
            SaveDone++;
        }

        // The binders now hold what was written to them
        foreach (var (entry, r, remove) in done)
        {
            if (remove)
                entry.OnDisk.Remove(r.Binder.Path);
            else
                entry.OnDisk[r.Binder.Path] = r;
        }
        foreach (var e in deleted)
            if (e.OnDisk.Count == 0)
                Deleted.Remove(e);

        if (ok)
        {
            foreach (var (entry, data) in bytes)
            {
                entry.Edits.ClearIfUnchanged(versions[entry]);
                entry.IsNew = false;
                UpdateVanillaState(entry, data);
                // Reloading now shows what was saved
                entry.Packed = Pack(data);
                entry.PackedLength = data.Length;
            }
        }

        SaveCurrent = null;

        // The binders were decompressed and recompressed whole; release those buffers
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: false, compacting: true);

        return ok;
    }

    /// <summary>
    /// Saves the older games' effects (DLSE: DES, DS2, DS2S; FXR1: DS1, DS1R): each into the binders holding its version, which are read and written once
    /// each, BND3 or BND4, with the binder's own compression (DES DCX_EDGE, DS2 and DS1R DFLT, DS1 none). Where the game also ships the
    /// binder uncompressed next to it (x.ffxbnd beside x.ffxbnd.dcx), that copy is written too, so both stay the same.
    /// A binder an effect wasn't in gets its file, and files of deleted effects or binders an effect left are removed,
    /// laid out as the binder numbers its files (FX.md, FFX §22, F8; <see cref="Model.FfxBinders.SchemeOf"/>).
    /// </summary>
    private bool SaveDlse(List<FxEntry> list, List<(FxEntry entry, FxBinderRef where)> removals, List<FxEntry> deleted,
        List<FxEntry> recordAdds, List<FxEntry> recordRemoves, List<FxPendingResource> resources)
    {
        bool tables = recordAdds.Count > 0 || recordRemoves.Count > 0;
        if (list.Count == 0 && removals.Count == 0 && !tables && resources.Count == 0)
        {
            Smithbox.Log(this, LOC.Get("FX_Data_Save_Nothing"));
            return true;
        }
        Smithbox.Log(this, LOC.Get("FX_Data_Save_Start", list.Count, list.Sum(e => e.Binders.Count), Project.Descriptor.ProjectPath));
        if (removals.Count > 0)
            Smithbox.Log(this, LOC.Get("FX_Data_Save_Removals", removals.Count));

        var bytes = new Dictionary<FxEntry, byte[]>();
        // As in Save: an effect edited while the binders are written stays unsaved
        var versions = new Dictionary<FxEntry, long>();
        foreach (var entry in list)
        {
            try
            {
                versions[entry] = entry.Edits.BeginSave();
                // Ids the effect uses that its resource lists lack are appended (§8.6). Every vanilla list holds its own
                // effect's ids, so an effect whose ids didn't change keeps its lists as they are
                // (DLSE only: FXR1 keeps its resource ids in each ActionData, which an edit changes in place)
                int appended = entry.Ffx != null ? Model.FfxResources.AppendMissing(entry.Ffx) : 0;
                if (appended > 0)
                    Smithbox.Log(this, LOC.Get("FX_Data_Resources_Appended", entry.Stem, appended));
                bytes[entry] = entry.Ffx != null ? entry.Ffx.Write() : entry.Fxr1.Write();
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("FX_Data_Failed_Write_Effect", entry.Stem), e);
            }
        }

        // Every binder touched: by a write (replacing the file, or adding it where the effect wasn't yet), or by a removal
        var work = bytes.Keys
            .SelectMany(e => e.Binders.Select(b => (binder: b.Binder, entry: e, r: b, remove: false)))
            .Concat(removals.Select(x => (binder: x.where.Binder, x.entry, r: x.where, remove: true)))
            .GroupBy(x => x.binder.Path, StringComparer.OrdinalIgnoreCase)
            .Select(g => (binder: g.First().binder, items: g.ToList()))
            .ToList();
        // The binders holding effect tables are written when a record changes, even if no effect file in them does
        if (tables)
            foreach (var tb in TableBinders)
                if (!work.Any(w => w.binder.Path.Equals(tb.Path, StringComparison.OrdinalIgnoreCase)))
                    work.Add((tb, new()));
        // Binders only an import touches (DS2's res binders, DES's commonresources)
        foreach (var binder in resources.SelectMany(p => p.Binders))
            if (!work.Any(w => w.binder.Path.Equals(binder.Path, StringComparison.OrdinalIgnoreCase)))
                work.Add((binder, new()));
        SaveTotal = work.Count;
        SaveDone = 0;

        bool ok = true;
        bool tablesOk = true;
        var saved = new HashSet<FxEntry>(bytes.Keys);
        var done = new List<(FxEntry entry, FxBinderRef r, bool remove)>();
        foreach (var (binderEntry, group) in work)
        {
            SaveCurrent = binderEntry.Filename;
            bool isTableBinder = tables && TableBinders.Any(t => t.Path.Equals(binderEntry.Path, StringComparison.OrdinalIgnoreCase));
            try
            {
                var writes = group.Where(x => !x.remove).ToList();
                List<(FxPendingResource pending, string internalName)> resourcesWritten = new();
                var edit = new Model.FfxBinders.Edit(
                    Replace: writes.Where(x => x.entry.OnDisk.ContainsKey(binderEntry.Path)).Select(x => (x.r.InternalName, bytes[x.entry])).ToList(),
                    Add: writes.Where(x => !x.entry.OnDisk.ContainsKey(binderEntry.Path)).Select(x => (x.r.InternalName, bytes[x.entry], x.entry.Id)).ToList(),
                    Remove: group.Where(x => x.remove).Select(x => x.r.InternalName).ToList())
                {
                    TableAdds = isTableBinder
                        ? recordAdds.Select(e => (e.Id, e.RecordFrom, (IReadOnlyDictionary<string, byte[]>)e.RecordBodies?.GetValueOrDefault(binderEntry.Path))).ToList()
                        : null,
                    TableRemoves = isTableBinder ? recordRemoves.Select(e => e.Id).ToList() : null,
                    AfterEdits = files => resourcesWritten = WritePendingResources(files, binderEntry.Path, resources),
                };
                var written = Model.FfxBinders.Write(FS.ReadFileOrThrow(binderEntry.Path), edit, out var missing, out var plain);
                if (isTableBinder)
                {
                    foreach (var t in edit.UnreadTables)
                    {
                        Smithbox.LogError(this, LOC.Get("FX_Data_Failed_Table", t, binderEntry.Path));
                        tablesOk = ok = false;
                    }
                    if (edit.RecordsAdded > 0 || edit.RecordsRemoved > 0)
                        Smithbox.Log(this, LOC.Get("FX_Data_Saved_Table", binderEntry.Filename, edit.RecordsAdded, edit.RecordsRemoved));
                    // Kept with the deleted effect, so undoing the delete puts the same records back
                    foreach (var ((id, table), rec) in edit.RemovedRecords)
                    {
                        var owner = recordRemoves.First(e => e.Id == id);
                        owner.RecordBodies ??= new(StringComparer.OrdinalIgnoreCase);
                        if (!owner.RecordBodies.TryGetValue(binderEntry.Path, out var byTable))
                            owner.RecordBodies[binderEntry.Path] = byTable = new(StringComparer.OrdinalIgnoreCase);
                        byTable[table] = rec;
                    }
                }
                bool groupOk = true;
                foreach (var name in missing)
                {
                    var entry = group.First(x => x.r.InternalName == name).entry;
                    Smithbox.LogError(this, LOC.Get("FX_Data_Failed_Find_Effect", entry.Stem, binderEntry.Path));
                    saved.Remove(entry);
                    ok = groupOk = false;
                }
                Project.VFS.ProjectFS.WriteFile(binderEntry.Path, written);
                Smithbox.Log(this, LOC.Get("FX_Data_Saved_Binder", binderEntry.Path, group.Count(), written.Length / 1024));

                // The uncompressed twin the game also ships (DES: every binder; DS2: sfx9999)
                var twin = Model.FfxBinders.TwinOf(binderEntry.Path);
                if (twin != null && FS.FileExists(twin))
                {
                    Project.VFS.ProjectFS.WriteFile(twin, plain);
                    Smithbox.Log(this, LOC.Get("FX_Data_Saved_Binder", twin, group.Count(), plain.Length / 1024));
                }
                OnResourcesWritten(binderEntry, resourcesWritten);
                if (groupOk)
                    done.AddRange(group.Select(x => (x.entry, x.r, x.remove)));
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("FX_Data_Failed_Write_Binder", binderEntry.Path), e);
                foreach (var x in group)
                    saved.Remove(x.entry);
                ok = false;
                if (isTableBinder)
                    tablesOk = false;
            }
            SaveDone++;
        }

        // Records now in every table: the next save leaves them be
        if (tables && tablesOk)
            foreach (var e in recordAdds)
                e.NeedsRecord = false;

        // The binders now hold what was written to them
        foreach (var (entry, r, remove) in done)
        {
            if (remove)
                entry.OnDisk.Remove(r.Binder.Path);
            else
                entry.OnDisk[r.Binder.Path] = r;
        }
        foreach (var e in deleted)
            if (e.AllVersions.All(v => v.OnDisk.Count == 0))
                Deleted.Remove(e);

        // An effect is saved once every binder of its version took it
        foreach (var (entry, data) in bytes)
        {
            if (!saved.Contains(entry))
                continue;
            entry.Edits.ClearIfUnchanged(versions[entry]);
            entry.IsNew = false;
            UpdateVanillaState(entry, data);
            entry.Packed = Pack(data);
            entry.PackedLength = data.Length;
        }

        SaveCurrent = null;
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: false, compacting: true);
        return ok;
    }

    public Task<bool> SaveAll() => SaveGuarded(DirtyEntries.ToList());

    /// <summary>One save at a time: a save started while another runs is skipped (and logged).</summary>
    public async Task<bool> SaveGuarded(List<FxEntry> entries)
    {
        if (IsSaving)
        {
            Smithbox.Log(this, LOC.Get("FX_Data_Save_Busy"));
            return false;
        }
        IsSaving = true;
        try
        {
            return await Save(entries);
        }
        finally
        {
            IsSaving = false;
        }
    }

    private static BinderFile AddEffectFile(BND4 bnd, FxEntry entry, string name) =>
        FxBinderOps.AddEffectFile(bnd, name, entry.Stem, entry.ResourceListFrom >= 0 ? $"f{entry.ResourceListFrom:D9}" : null, entry.ResourceList);

    /// <summary>
    /// After a save, whether the saved bytes still match the game's. An effect that matched until now had the game's
    /// bytes as its packed copy, so that copy is kept as the vanilla one before it's replaced.
    /// </summary>
    private static void UpdateVanillaState(FxEntry entry, byte[] saved)
    {
        if (entry.Vanilla == FxVanillaState.Added)
            return;
        if (entry.Vanilla == FxVanillaState.Same && entry.VanillaPacked == null)
        {
            entry.VanillaPacked = entry.Packed;
            entry.VanillaLength = entry.PackedLength;
        }
        if (entry.VanillaPacked == null)
            return;
        var original = Unpack(entry.VanillaPacked, entry.VanillaLength);
        entry.Vanilla = original.AsSpan().SequenceEqual(saved) ? FxVanillaState.Same : FxVanillaState.Modified;
    }

    /// <summary>
    /// ER, AC6 and NR keep f&lt;id&gt;.ffxreslist next to each FXR: the build tool's list of the effect's source
    /// resources (textures as s&lt;id&gt;_&lt;type&gt;.tif, models as s&lt;id&gt;.sib), including ones it derives from models
    /// that can't be rebuilt from the FXR. So the stored list is kept as is, and only resources the effect
    /// references directly that are missing from it are appended (FX.md §2).
    /// </summary>
    private void UpdateResourceList(BND4 bnd, FxEntry entry)
    {
        var listFile = bnd.Files.FirstOrDefault(f =>
            Path.GetFileName(f.Name.Replace('\\', '/')).Equals($"{entry.Stem}.ffxreslist", StringComparison.OrdinalIgnoreCase));
        if (listFile == null)
            return;

        // FX Merge took another mod's list: it replaces the stored one, then gets the same appending
        if (entry.ReplaceResourceList && entry.ResourceList != null)
            listFile.Bytes = entry.ResourceList.ToArray();

        var text = Encoding.ASCII.GetString(listFile.Bytes.Span);
        var lines = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).ToList();
        var present = new HashSet<string>(lines, StringComparer.OrdinalIgnoreCase);

        int added = 0;
        foreach (var r in FxrResources.Collect(entry.Fxr, Data.Schema, Data.Game))
        {
            if (r.Id <= 0)
                continue;
            string name = r.Kind switch
            {
                "texture" => $"s{r.Id:D5}_{r.TextureType ?? "a"}.tif",
                "model" => $"s{r.Id:D5}.sib",
                _ => null,
            };
            if (name != null && present.Add(name))
            {
                lines.Add(name);
                added++;
            }
        }

        if (added > 0)
            listFile.Bytes = Encoding.ASCII.GetBytes(string.Concat(lines.Select(l => l + "\r\n")));
    }

    public void Dispose()
    {
        // Disposing after Cancel is safe for the indexing task: it was scheduled with the token, and disposal only
        // drops that registration
        _cancel?.Cancel();
        _cancel?.Dispose();
        _cancel = null;
        Entries = new();
        GC.SuppressFinalize(this);
    }
}
