using SoulsFormats;
using StudioCore.Editors.TextureViewer;

namespace StudioCore.Editors.FxEditor;

/// <summary>
/// A texture, model or animation imported in the editor and not saved yet (FX.md §2.2): the next save writes it into
/// <see cref="Binders"/>, replacing a file of the same name there. Until then the viewport reads it from here.
/// </summary>
public sealed class FxPendingResource
{
    /// <summary>"texture", "model" or "anibnd", as the schemas name resource fields.</summary>
    public string Kind;

    /// <summary>The name the index and the viewport use: s12345_a, s0003, s008500 (no extension).</summary>
    public string Name;

    /// <summary>The file's name in a binder: s12345_a.tpf, s0003.flver, s008500.flv, s04002.anibnd.</summary>
    public string FileName;

    public int Id;

    public byte[] Bytes;

    /// <summary>The binders it's written to.</summary>
    public List<FileDictionaryEntry> Binders = new();

    /// <summary>By binder: an internal name of the same kind in the game's binders, for naming the file where that binder has none.</summary>
    public Dictionary<string, string> Templates = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The game numbers this kind in bands (100000 tex, 200000 model, 300000 hkx), judged from its own file.</summary>
    public bool BandedGame;

    /// <summary>Whether a binder already held a file of this name when it was imported (the import replaces it there).</summary>
    public bool Replaces;

    /// <summary>The index entries staging added, so dropping the import takes them back out.</summary>
    internal List<FxBinderRef> AddedRefs = new();

    /// <summary>The folder a binder without any file of the kind gets it under (vanilla FXR3: sfx\tex, sfx\model, sfx\hkx).</summary>
    public string FallbackFolder => Kind switch { "model" => "model", "anibnd" => "hkx", _ => "tex" };
}

/// <summary>One of the game's own files of a kind, read once per binder, that imports are built like (FX.md §2.2).</summary>
public sealed class FxResourceSample
{
    /// <summary>The file's bytes (decompressed when the binder stores it in a DCX: see <see cref="Dcx"/>).</summary>
    public byte[] Bytes;

    /// <summary>The DCX the binder stores the file in, or None.</summary>
    public DCX.Type Dcx = DCX.Type.None;

    /// <summary>The file's id in its binder: 100000+ where the game numbers its binders in kind bands.</summary>
    public int FileId = -1;

    /// <summary>Textures: the TPF (platform, encoding, header fields).</summary>
    public TPF Tpf;

    /// <summary>Textures: the DXGI formats the game's sfx textures in that binder use, with the TPF format byte each has.</summary>
    public Dictionary<int, byte> Formats = new();
}

public partial class FxBank
{
    /// <summary>Imported textures, models and animations the next save writes.</summary>
    public List<FxPendingResource> PendingResources { get; } = new();

    /// <summary>Bumped when <see cref="PendingResources"/> changes, so the viewport reloads what it showed for those names.</summary>
    public int ResourceVersion;

    /// <summary>The index of a kind: <see cref="Textures"/>, <see cref="Models"/> or <see cref="Animations"/>.</summary>
    public Dictionary<string, List<FxBinderRef>> IndexFor(string kind) => kind switch
    {
        "model" => Models,
        "anibnd" => Animations,
        _ => Textures,
    };

    private static bool IsResourceKind(string kind) => kind is "texture" or "model" or "anibnd";

    // ---------------------------------------------------------------- where and how a game stores them

    private (int Version, Dictionary<string, FileDictionaryEntry> ByStem, HashSet<string> EffectBinders, FileDictionaryEntry Common) _binderFacts;

    private static string BinderStem(string path)
    {
        var name = Path.GetFileName(path);
        int dot = name.IndexOf('.');
        return dot > 0 ? name[..dot] : name;
    }

    private (int Version, Dictionary<string, FileDictionaryEntry> ByStem, HashSet<string> EffectBinders, FileDictionaryEntry Common) BinderFacts()
    {
        if (_binderFacts.ByStem != null && _binderFacts.Version == Version)
            return _binderFacts;

        var entries = Project.Locator.SfxFiles?.Entries ?? new();
        var byStem = new Dictionary<string, FileDictionaryEntry>(StringComparer.OrdinalIgnoreCase);
        // The .dcx of a binder shipped both ways (DES) is the one the bank reads and writes
        foreach (var e in entries.OrderBy(e => e.Path.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase) ? 0 : 1))
            byStem.TryAdd(BinderStem(e.Path), e);

        var effectBinders = AllEntries.SelectMany(e => e.Binders.Select(b => b.Binder.Path)).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // The binder holding the most resources and no effects (DES ds_sfxbnd_commonresources)
        var counts = Textures.Values.Concat(Models.Values).SelectMany(l => l).Select(r => r.Binder)
            .Where(b => !effectBinders.Contains(b.Path))
            .GroupBy(b => b.Path, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        _binderFacts = (Version, byStem, effectBinders, counts?.First());
        return _binderFacts;
    }

    /// <summary>
    /// The binder an effect's resources are written to, from the game's own binders:
    /// <list type="number">
    /// <item>a resource sibling: frpg_sfxbnd_x_effect → _resource (DS3), ds_sfxbnd_commoneffects → commonresources
    /// (DES), sfx5037 → sfx5037res and sfx9999_Append → sfx9999res_Append (DS2);</item>
    /// <item>else the effect's binder itself when it holds resources (DS1, SDT, ER, AC6, NR, DES main);</item>
    /// <item>else the binder holding the most resources and no effects (DES m01–m08 → commonresources);</item>
    /// <item>else the effect's binder.</item>
    /// </list>
    /// </summary>
    public FileDictionaryEntry ResourceBinderFor(FileDictionaryEntry effectBinder)
    {
        var facts = BinderFacts();
        var stem = BinderStem(effectBinder.Path);

        var candidates = new List<string>
        {
            stem.Replace("_effect", "_resource", StringComparison.OrdinalIgnoreCase),
            stem.Replace("effects", "resources", StringComparison.OrdinalIgnoreCase),
        };
        var ds2 = System.Text.RegularExpressions.Regex.Match(stem, @"^(sfx\d+)(.*)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (ds2.Success)
            candidates.Add($"{ds2.Groups[1].Value}res{ds2.Groups[2].Value}");

        foreach (var c in candidates)
            if (!c.Equals(stem, StringComparison.OrdinalIgnoreCase) && facts.ByStem.TryGetValue(c, out var sibling))
                return sibling;

        bool holdsResources = Textures.Values.Concat(Models.Values).Any(l => l.Any(r => r.Binder.Path.Equals(effectBinder.Path, StringComparison.OrdinalIgnoreCase)));
        if (holdsResources)
            return effectBinder;

        return facts.Common ?? effectBinder;
    }

    /// <summary>
    /// Whether the game names textures by type (s88610_a.tpf: ER, AC6, NR) rather than by id with the odd typed one
    /// (s00028_n beside s00211: DES, DS1, DS2, DS3, SDT): most of the binders' textures have a type.
    /// </summary>
    public bool TypedTextureNames => Textures.Count > 0 && Textures.Keys.Count(k => k.Contains('_')) * 2 > Textures.Count;

    /// <summary>How many digits the game's names of a kind have (DES 4, DS1/DS3/ER 5, DS2 6): the commonest.</summary>
    public int ResourceDigits(string kind)
    {
        var names = IndexFor(kind).Keys.ToList();
        if (names.Count == 0 && kind == "anibnd")
            names = Models.Keys.ToList();
        var digits = names.Where(n => FxResourceFiles.ResourceKey(n) != null).Select(n => n.Skip(1).TakeWhile(char.IsDigit).Count());
        return digits.GroupBy(c => c).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault(5);
    }

    /// <summary>The name a resource with this id has (s88610_a, s0003, s008500), without extension.</summary>
    public string ResourceStem(string kind, int id, string textureType)
    {
        var digits = $"s{id.ToString().PadLeft(ResourceDigits(kind), '0')}";
        return kind == "texture" && TypedTextureNames ? $"{digits}_{(string.IsNullOrEmpty(textureType) ? "a" : textureType)}" : digits;
    }

    /// <summary>The extension a kind's files have in the game's binders: .tpf, .flver (or DS2's .flv), .anibnd.</summary>
    public string ResourceExtension(string kind)
    {
        if (kind == "texture")
            return ".tpf";
        if (kind == "anibnd")
            return ".anibnd";
        return Models.Values.SelectMany(l => l).Select(r =>
            {
                var n = Path.GetFileName(r.InternalName.Replace('\\', '/'));
                if (n.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase))
                    n = n[..^4];
                return Path.GetExtension(n).ToLowerInvariant();
            })
            .GroupBy(e => e).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault(".flver");
    }

    /// <summary>An internal name of the kind, in this binder when it holds one, else in any of the game's binders; null when none does.</summary>
    private string TemplateName(string kind, string binderPath)
    {
        var refs = IndexFor(kind).Values.SelectMany(l => l).Where(r => !PendingResources.Any(p => p.AddedRefs.Contains(r))).ToList();
        return refs.FirstOrDefault(r => r.Binder.Path.Equals(binderPath, StringComparison.OrdinalIgnoreCase))?.InternalName
            ?? refs.FirstOrDefault()?.InternalName;
    }

    private readonly Dictionary<(string Kind, string Binder), FxResourceSample> _samples = new();

    /// <summary>
    /// One of the game's own files of the kind, from the binder (else from any binder holding one), that an import
    /// is built like; textures also list the formats the binder's TPFs use. Null when the game has none.
    /// </summary>
    public FxResourceSample ResourceSample(string kind, string binderPath)
    {
        if (_samples.TryGetValue((kind, binderPath), out var cached))
            return cached;

        var refs = IndexFor(kind).Values.SelectMany(l => l).Where(r => !PendingResources.Any(p => p.AddedRefs.Contains(r))).ToList();
        var inBinder = refs.Where(r => r.Binder.Path.Equals(binderPath, StringComparison.OrdinalIgnoreCase)).ToList();
        var source = inBinder.Count > 0 ? inBinder : refs.Where(r => r.Binder.Path.Equals(refs.FirstOrDefault()?.Binder.Path, StringComparison.OrdinalIgnoreCase)).ToList();
        FxResourceSample sample = null;
        if (source.Count > 0)
        {
            try
            {
                var reader = OpenBinder(FS.ReadFileOrThrow(source[0].Binder.Path));
                var wanted = source.Select(r => r.InternalName).ToHashSet(StringComparer.OrdinalIgnoreCase);
                foreach (var file in reader.Files.Where(f => wanted.Contains(f.Name)).Take(kind == "texture" ? 40 : 1))
                {
                    var bytes = reader.ReadFile(file).ToArray();
                    var dcx = DCX.Type.None;
                    if (DCX.Is(bytes))
                        bytes = DCX.Decompress(bytes, out dcx).ToArray();
                    if (sample == null)
                        sample = new FxResourceSample { Bytes = bytes, Dcx = dcx, FileId = file.ID };
                    if (kind != "texture")
                        break;
                    var tpf = TPF.Read(bytes);
                    sample.Tpf ??= tpf.Textures.Count == 1 ? tpf : null;
                    foreach (var t in tpf.Textures)
                    {
                        var info = TextureFormats.GetInfo(tpf, t);
                        if (info.Readable)
                            sample.Formats.TryAdd(info.Dxgi, t.Format);
                    }
                }
                if (sample != null && kind == "texture" && sample.Tpf == null)
                    sample.Tpf = TPF.Read(sample.Bytes);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("FX_Data_Failed_Read_Sample", source[0].Binder.Path), e);
            }
        }
        _samples[(kind, binderPath)] = sample;
        return sample;
    }

    /// <summary>s88610_a, s88610 or s000010 to the id (88610, 10); null when the name isn't one.</summary>
    public static int? ResourceIdOf(string name) => FxResourceFiles.ResourceKey(name)?.Id;

    /// <summary>
    /// An id no texture, model or animation uses yet (they share one numbering: s88610.flver uses s88610_a.tpf and
    /// s88610.anibnd): the one after the highest, else the first free one, within the game's digit count.
    /// </summary>
    public int FreeResourceId()
    {
        var used = new HashSet<int>();
        foreach (var name in Textures.Keys.Concat(Models.Keys).Concat(Animations.Keys).Concat(PendingResources.Select(p => p.Name)))
            if (ResourceIdOf(name) is int n)
                used.Add(n);
        int max = (int)Math.Pow(10, Math.Min(9, ResourceDigits("texture"))) - 1;
        int next = used.Count > 0 ? used.Max() + 1 : 1;
        if (next <= max)
            return next;
        for (int id = 1; id <= max; id++)
            if (!used.Contains(id))
                return id;
        return next;
    }

    /// <summary>The binders an import for this effect goes to: each of its binders' resource binder, once.</summary>
    public List<FileDictionaryEntry> ResourceBindersFor(FxEntry effect) =>
        effect.Binders.Select(b => ResourceBinderFor(b.Binder)).DistinctBy(b => b.Path, StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>
    /// Stages an imported file for the effect's resource binders, replacing an earlier import of the same name, and
    /// lists it in the index so fields and the viewport find it at once.
    /// </summary>
    public FxPendingResource StageResource(string kind, int id, string textureType, byte[] bytes, FxEntry effect)
    {
        var name = ResourceStem(kind, id, textureType);
        var pending = new FxPendingResource
        {
            Kind = kind,
            Id = id,
            Name = name,
            FileName = name + ResourceExtension(kind),
            Bytes = bytes,
        };

        foreach (var binder in ResourceBindersFor(effect))
        {
            pending.Binders.Add(binder);
            pending.Templates[binder.Path] = TemplateName(kind, binder.Path);
        }

        pending.BandedGame = pending.Binders.Count > 0 && ResourceSample(kind, pending.Binders[0].Path) is { FileId: >= 100000 };

        var earlier = PendingResource(kind, name);
        if (earlier != null)
        {
            // Binders the earlier import went to keep getting it
            foreach (var b in earlier.Binders)
                if (!pending.Binders.Any(x => x.Path.Equals(b.Path, StringComparison.OrdinalIgnoreCase)))
                {
                    pending.Binders.Add(b);
                    pending.Templates[b.Path] = earlier.Templates.GetValueOrDefault(b.Path);
                }
            RemovePendingResource(earlier);
        }

        var index = IndexFor(kind);
        if (!index.TryGetValue(name, out var refs))
            index[name] = refs = new();
        pending.Replaces = refs.Count > 0;
        foreach (var b in pending.Binders)
        {
            if (refs.Any(x => x.Binder.Path.Equals(b.Path, StringComparison.OrdinalIgnoreCase)))
                continue;
            var added = new FxBinderRef(b, pending.FileName);
            refs.Add(added);
            pending.AddedRefs.Add(added);
        }

        PendingResources.Add(pending);
        ResourceVersion++;
        return pending;
    }

    /// <summary>
    /// Stages a resource another mod holds (FX Merge, FX Merge Plan §3), as an import: into the given binders under its
    /// file name there (replacing a file of that name), listed in the index at once, written on save, and listed in the
    /// Resources tool with Remove (not undoable, as imports aren't).
    /// </summary>
    public FxPendingResource StageMergedResource(string kind, string name, string fileName, byte[] bytes, List<FileDictionaryEntry> binders)
    {
        var pending = new FxPendingResource
        {
            Kind = kind,
            Id = ResourceIdOf(name) ?? -1,
            Name = name,
            FileName = fileName,
            Bytes = bytes,
        };
        foreach (var binder in binders)
        {
            pending.Binders.Add(binder);
            pending.Templates[binder.Path] = TemplateName(kind, binder.Path);
        }
        pending.BandedGame = pending.Binders.Count > 0 && ResourceSample(kind, pending.Binders[0].Path) is { FileId: >= 100000 };

        var earlier = PendingResource(kind, name);
        if (earlier != null)
        {
            foreach (var b in earlier.Binders)
                if (!pending.Binders.Any(x => x.Path.Equals(b.Path, StringComparison.OrdinalIgnoreCase)))
                {
                    pending.Binders.Add(b);
                    pending.Templates[b.Path] = earlier.Templates.GetValueOrDefault(b.Path);
                }
            RemovePendingResource(earlier);
        }

        var index = IndexFor(kind);
        if (!index.TryGetValue(name, out var refs))
            index[name] = refs = new();
        pending.Replaces = refs.Count > 0;
        foreach (var b in pending.Binders)
        {
            if (refs.Any(x => x.Binder.Path.Equals(b.Path, StringComparison.OrdinalIgnoreCase)))
                continue;
            var added = new FxBinderRef(b, pending.FileName);
            refs.Add(added);
            pending.AddedRefs.Add(added);
        }

        PendingResources.Add(pending);
        ResourceVersion++;
        return pending;
    }

    /// <summary>Drops an import that isn't saved: the binders keep what they hold.</summary>
    public void RemovePendingResource(FxPendingResource pending)
    {
        if (!PendingResources.Remove(pending))
            return;
        var index = IndexFor(pending.Kind);
        if (index.TryGetValue(pending.Name, out var refs))
        {
            refs.RemoveAll(r => pending.AddedRefs.Contains(r));
            if (refs.Count == 0)
                index.Remove(pending.Name);
        }
        ResourceVersion++;
    }

    /// <summary>The import waiting for a name of a kind (s88610_a, s0003), or null.</summary>
    public FxPendingResource PendingResource(string kind, string name) =>
        PendingResources.FirstOrDefault(p => p.Kind == kind && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    /// <summary>Writes the imports waiting for this binder into its files. Returns them with the internal name each got.</summary>
    private static List<(FxPendingResource pending, string internalName)> WritePendingResources(List<BinderFile> files, string binderPath, List<FxPendingResource> pending)
    {
        var written = new List<(FxPendingResource, string)>();
        foreach (var p in pending)
        {
            if (!p.Binders.Any(b => b.Path.Equals(binderPath, StringComparison.OrdinalIgnoreCase)))
                continue;
            FxResourceFiles.AddResourceFile(files, p.FileName, p.Bytes, p.Templates.GetValueOrDefault(binderPath), p.FallbackFolder, out var internalName, p.BandedGame);
            written.Add((p, internalName));
        }
        return written;
    }

    // Imports a save wrote, by binder, handed to the main thread (the index and the pending list are read there)
    private readonly System.Collections.Concurrent.ConcurrentQueue<(FxPendingResource pending, FileDictionaryEntry binder, string internalName)> _resourcesSaved = new();

    /// <summary>Hands what a binder took to the main thread, and logs it.</summary>
    private void OnResourcesWritten(FileDictionaryEntry binder, List<(FxPendingResource pending, string internalName)> written)
    {
        foreach (var (pending, internalName) in written)
            _resourcesSaved.Enqueue((pending, binder, internalName));
        if (written.Count > 0)
            Smithbox.Log(this, LOC.Get("FX_Data_Saved_Resources", binder.Path, string.Join(", ", written.Select(x => x.pending.FileName))));
    }

    /// <summary>
    /// On the main thread: the index points at what saves wrote, and an import every binder of which took it is no
    /// longer pending (one staged again while the save ran is a new import, still waiting). Samples are read again.
    /// </summary>
    private void ApplySavedResources()
    {
        var written = new Dictionary<FxPendingResource, HashSet<string>>();
        while (_resourcesSaved.TryDequeue(out var item))
        {
            OnPendingResourceWritten(item.pending, item.binder, item.internalName);
            if (!written.TryGetValue(item.pending, out var paths))
                written[item.pending] = paths = new(StringComparer.OrdinalIgnoreCase);
            paths.Add(item.binder.Path);
        }
        foreach (var (pending, paths) in written)
            if (pending.Binders.All(b => paths.Contains(b.Path)))
                PendingResources.Remove(pending);
        if (written.Count > 0)
            _samples.Clear();
    }

    /// <summary>After a binder took an import: the index points at the file as it is named there.</summary>
    private void OnPendingResourceWritten(FxPendingResource pending, FileDictionaryEntry binder, string internalName)
    {
        var index = IndexFor(pending.Kind);
        if (!index.TryGetValue(pending.Name, out var refs))
            index[pending.Name] = refs = new();
        int at = refs.FindIndex(r => r.Binder.Path.Equals(binder.Path, StringComparison.OrdinalIgnoreCase));
        var saved = new FxBinderRef(binder, internalName);
        if (at >= 0)
            refs[at] = saved;
        else
            refs.Add(saved);
    }
}
