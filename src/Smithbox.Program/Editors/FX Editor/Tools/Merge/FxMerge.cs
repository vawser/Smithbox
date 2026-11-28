using SoulsFormats;
using StudioCore.Editors.FxEditor.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace StudioCore.Editors.FxEditor;

// FX Merge, the editor-free model (Claude/Documentation/FX Merge Plan.md §2, §5): effect identity, versions, the
// whole-effect three-way rules (D1), binder membership and the equality ladder (D3). SoulsFormats + BCL + the FX
// model only, so Claude/Tools/FxMergeSurvey links it.

public enum FxMergeKind
{
    /// <summary>Only they have it (the game doesn't).</summary>
    Added,
    /// <summary>They changed it and I didn't.</summary>
    Changed,
    /// <summary>See <see cref="FxMergeItem.Reason"/>.</summary>
    Conflict,
    /// <summary>In the game and mine, not in theirs (a whole source holding its binders).</summary>
    RemovedByThem,
    /// <summary>The content agrees; only the binders holding it differ.</summary>
    Membership,
}

public enum FxMergeReason
{
    None,
    Both_Changed,
    Both_Added,
    Deleted_Changed,
    /// <summary>The binders hold different versions of the id (DES, BB) and theirs don't line up with mine.</summary>
    Version_Mismatch,
    /// <summary>A side doesn't read; compared by raw bytes only.</summary>
    Unreadable,
}

public enum FxMergeChoice
{
    /// <summary>Not decided yet (Ask Each); Apply is refused while any included conflict is.</summary>
    Unresolved,
    Mine,
    Theirs,
    /// <summary>Theirs under another id (<see cref="FxMergeItem.NewId"/>), mine kept (D4).</summary>
    NewId,
}

public enum FxMergeConflictStart
{
    KeepMine = 0,
    TakeTheirs = 1,
    AskEach = 2,
}

public sealed class FxMergeOptions
{
    public FxMergeConflictStart ConflictStart = FxMergeConflictStart.KeepMine;

    /// <summary>Tick Removed by Them items and binder removals (never ones I changed).</summary>
    public bool IncludeRemovals;
}

/// <summary>
/// Something the merge couldn't use. <see cref="Code"/> names the localized message (FX_Merge_Problem_{Code});
/// <see cref="Subject"/> is the file or effect, <see cref="Detail"/> any extra text.
/// </summary>
public sealed record FxMergeProblem(string Code, string Subject, string Detail = "")
{
    public override string ToString() => $"{Code}: {Subject}{(string.IsNullOrEmpty(Detail) ? "" : $" ({Detail})")}";
}

/// <summary>
/// One version of an effect on one side: its bytes (no DCX) and the binders holding exactly this content, by
/// <see cref="FxMerge.BinderKey"/>. <see cref="Binders"/> is null when the side doesn't say (loose files).
/// </summary>
public sealed class FxMergeCopy
{
    public int Id;
    public byte[] Bytes;
    public SortedSet<string> Binders;
    /// <summary>The file name without extension (f000620400; DES / DS2 use other digit counts).</summary>
    public string Stem;
    /// <summary>Its ffxreslist (ER, AC6, NR) from the first binder that has one, or null.</summary>
    public byte[] ResourceList;

    private string _hash;
    public string Hash => _hash ??= FxMerge.HashOf(Bytes);
}

/// <summary>
/// The effects one side holds, by id: each id's versions in binder order (copies grouped by content; one version
/// unless the binders hold different contents). <see cref="Binders"/> are the binders the side holds at all — an
/// effect a side lacks counts as removed only from binders the side holds (a mod folder ships only what it changed).
/// </summary>
public sealed class FxMergeSide
{
    public string Name = "";
    public Dictionary<int, List<FxMergeCopy>> Effects = new();
    public SortedSet<string> Binders = new(StringComparer.Ordinal);

    /// <summary>The side holds its binders whole, so what they lack was removed (mod folder, project).</summary>
    public bool Whole = true;

    public List<FxMergeProblem> Problems = new();

    /// <summary>The source couldn't be used at all (see <see cref="Problems"/>).</summary>
    public bool Failed;

    /// <summary>The folder the side was read from (project / mod folder), or null.</summary>
    public string Root;

    /// <summary>Each binder key's path as the side's file system names it (/sfx/x.ffxbnd.dcx), for Add Binder.</summary>
    public Dictionary<string, string> BinderPaths = new(StringComparer.Ordinal);

    /// <summary>Textures, models and anibnds by (kind, name, binder key), when the side was read with resources (P3).</summary>
    public Dictionary<(string Kind, string Name, string Binder), FxMergeResource> Resources = new();

    /// <summary>DS2 / DS2S effect tables (.sfxparam) by binder key and table internal name.</summary>
    public Dictionary<string, Dictionary<string, FfxEffectTable>> Tables = new(StringComparer.Ordinal);

    /// <summary>The table records of an id in one binder, by table internal name (empty when none).</summary>
    public Dictionary<string, byte[]> RecordsOf(int id, string binder)
    {
        var result = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        if (Tables.TryGetValue(binder, out var tables))
            foreach (var (name, table) in tables)
                if (table.Records.TryGetValue(id, out var rec))
                    result[name] = rec;
        return result;
    }

    /// <summary>Adds one binder's copy of an effect, grouping it with an equal copy of the same id.</summary>
    public void Add(int id, string binderKey, byte[] bytes, string stem, byte[] resourceList)
    {
        if (binderKey != null)
            Binders.Add(binderKey);
        if (!Effects.TryGetValue(id, out var versions))
            Effects[id] = versions = new();
        var copy = versions.FirstOrDefault(v => v.Bytes.AsSpan().SequenceEqual(bytes));
        if (copy == null)
        {
            copy = new FxMergeCopy { Id = id, Bytes = bytes, Stem = stem, Binders = binderKey == null ? null : new(StringComparer.Ordinal) };
            versions.Add(copy);
        }
        if (binderKey != null)
            copy.Binders.Add(binderKey);
        copy.ResourceList ??= resourceList;
    }
}

/// <summary>
/// One binder's copy of a texture, model or anibnd: its content hash, and (theirs) where to read its bytes again
/// (<see cref="Source"/>: the binder file on disk), since sides don't keep resource bytes (a binder can hold hundreds of
/// MB of textures).
/// </summary>
public sealed class FxMergeResource
{
    public string Kind;
    /// <summary>The index name: s12345_a, s0003, s88760.</summary>
    public string Name;
    public string Binder;
    public string InternalName;
    public string Hash;
    public string Source;

    /// <summary>The resource id in the name (s12345_a → 12345), or -1.</summary>
    public int Id => FxMerge.ResourceIdOf(Name);
}

/// <summary>A texture, model or anibnd of theirs that differs from the game's (D5: brought by default).</summary>
public sealed class FxMergeResourceItem
{
    public FxMergeKind Kind;
    public FxMergeReason Reason;
    public FxMergeResource Vanilla, Mine, Theirs;
    /// <summary>Taken effects that use it.</summary>
    public List<FxMergeItem> NeededBy = new();
    /// <summary>Mine lacks the binder it's in: reported, not applied.</summary>
    public bool MissingBinder;
    public bool Included;
    public FxMergeChoice Choice;
    public bool TakesTheirs => Included && !MissingBinder && Choice == FxMergeChoice.Theirs;
    public override string ToString() => $"{Theirs.Name} in {System.IO.Path.GetFileName(Theirs.Binder)} {Kind}{(Reason != FxMergeReason.None ? " " + Reason : "")}";
}

/// <summary>One thing the merge offers: an effect (one version of an id) with what each side has.</summary>
public sealed class FxMergeItem
{
    public int Id;
    public FxMergeKind Kind;
    public FxMergeReason Reason;

    public FxMergeCopy Vanilla, Mine, Theirs;

    /// <summary>Binders they added the effect to (that mine lacks), and binders they removed it from (that mine has).</summary>
    public List<string> AddBinders = new();
    public List<string> RemoveBinders = new();

    /// <summary>Binders of theirs that mine doesn't have at all: the effect can't go there until the binder is added.</summary>
    public List<string> MissingBinders = new();

    /// <summary>For a Removed by Them item or binder removal: I changed it, so it's never ticked.</summary>
    public bool MineChanged;

    /// <summary>Theirs has no binder information (loose files): an Added effect needs target binders picked.</summary>
    public bool NeedsBinders;

    /// <summary>The step that told mine / theirs (or theirs / vanilla) apart, for the report.</summary>
    public FxMergeStep Decided;

    public bool Included;
    public FxMergeChoice Choice;
    public int NewId = -1;

    /// <summary>Apply <see cref="RemoveBinders"/> too (the *Tick Removed by Them* option; never when I changed the effect).</summary>
    public bool IncludeRemovals;

    /// <summary>Effects of theirs this one Proxies / calls that are items too (§3); and the items that need this one.</summary>
    public List<FxMergeItem> Needs = new();
    public List<FxMergeItem> NeededBy = new();

    /// <summary>Resource items this one uses (taken with it by default, D5).</summary>
    public List<FxMergeResourceItem> NeedsResources = new();

    /// <summary>
    /// ER / AC6 / NR: take theirs' ffxreslist (mine's equals the game's, theirs differs). Otherwise mine's stored list is
    /// kept and the save appends what the effect uses (FX.md §1.3).
    /// </summary>
    public bool TakeResourceList;

    /// <summary>DS2 / DS2S: theirs' table records for an effect mine doesn't have, by binder key and table name.</summary>
    public Dictionary<string, Dictionary<string, byte[]>> Records = new(StringComparer.Ordinal);

    /// <summary>Mine's content hash when analysed: an item whose effect changed since is stale and skipped.</summary>
    public string MineHash;

    public bool TakesTheirs => Included && Choice is FxMergeChoice.Theirs or FxMergeChoice.NewId;

    /// <summary>The binders of the version this item is about (an id with several versions shows which).</summary>
    public string VersionLabel => string.Join(", ", ((Theirs ?? Mine ?? Vanilla)?.Binders ?? new SortedSet<string>()).Select(Path.GetFileName));

    public override string ToString() => $"f{Id} {Kind}{(Reason != FxMergeReason.None ? " " + Reason : "")}";
}

/// <summary>What the merge does to one effect id on apply: its new content and binders (null bytes: deleted).</summary>
public sealed record FxMergeChange(int Id, byte[] Bytes, SortedSet<string> Binders, FxMergeItem Item);

public enum FxMergeStep { Raw, Canonical, Model, Different }

/// <summary>
/// One game's effect format for the merge: reading, the canonical form and the model view, and the equality ladder
/// (D3: raw bytes → canonical bytes → model diff), with canonical bytes cached by content hash.
/// </summary>
public sealed class FxMergeFormat
{
    public readonly FxFormat Format;
    private readonly FxrSchema _fxrSchema;
    private readonly FxrGame _fxrGame;
    private readonly FfxSchema _ffxSchema;
    private readonly FfxGame _ffxGame;
    private readonly Dictionary<string, byte[]> _canonical = new();

    /// <summary>How often each step decided, for the report (P0 asked how often step 3 is reached).</summary>
    public readonly int[] Decided = new int[4];

    public FxMergeFormat(FxrSchema schema, FxrGame game)
    {
        Format = FxFormat.Fxr3;
        _fxrSchema = schema;
        _fxrGame = game;
    }

    public FxMergeFormat(FxFormat format, FfxSchema schema, FfxGame game)
    {
        Format = format;
        _ffxSchema = schema;
        _ffxGame = game;
    }

    public bool IsFfx => Format != FxFormat.Fxr3;
    public string EffectExtension => FxBinderIndex.EffectExtension(IsFfx, _ffxGame == FfxGame.BB && IsFfx);

    public object Read(byte[] bytes) => FfxEffectFile.Read(Format, bytes);

    public byte[] Write(object file) => file is FXR fxr ? fxr.Write() : FfxEffectFile.Write(file);

    public IFxEffect Adapt(object file) => file switch
    {
        FXR fxr => FxrModel.Adapt(fxr, _fxrSchema, _fxrGame),
        FFXDLSE ffx => FfxModel.Adapt(ffx, _ffxSchema, _ffxGame),
        FXR1 fxr1 => Fxr1Model.Adapt(fxr1, _ffxSchema, _ffxGame),
        _ => throw new ArgumentException("Not an effect file"),
    };

    /// <summary>
    /// Layout-free bytes. The readers keep each file's layout, so a plain rewrite gives the same bytes back; FXR3 is
    /// rebuilt through the public API and written in the game's default layout (P0: every foreign layout tried came
    /// out equal). The older formats have no default-layout writer: a plain rewrite.
    /// </summary>
    public byte[] Canonical(byte[] bytes)
    {
        var key = FxMerge.HashOf(bytes);
        if (_canonical.TryGetValue(key, out var cached))
            return cached;
        byte[] result;
        if (Format == FxFormat.Fxr3)
        {
            var fxr = FXR.Read(bytes);
            var copy = FXR.Create(_fxrGame, fxr.Id);
            copy.Minor = fxr.Minor;
            copy.Version = fxr.Version;
            copy.ComponentBoundsFromLast = fxr.ComponentBoundsFromLast;
            copy.States = fxr.States.Select(FxClone.State).ToList();
            copy.Root = FxClone.Node(fxr.Root);
            copy.SfxReferences = fxr.SfxReferences.ToList();
            copy.ExternalValues1 = fxr.ExternalValues1.ToList();
            copy.ExternalValues2 = fxr.ExternalValues2.ToList();
            result = copy.Write();
        }
        else
        {
            result = Write(Read(bytes));
        }
        return _canonical[key] = result;
    }

    /// <summary>The model diff is empty; false when either doesn't read or there's no schema (the Full Mod merge has none).</summary>
    public bool ModelSame(byte[] a, byte[] b)
    {
        if (_fxrSchema == null && _ffxSchema == null)
            return false;
        try
        {
            return FxModelCompare.Diff(Adapt(Read(a)), Adapt(Read(b))).Count == 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Where the ladder told the two apart; <see cref="FxMergeStep.Different"/> when nothing found them equal.</summary>
    public FxMergeStep Compare(byte[] a, byte[] b)
    {
        var step = CompareCore(a, b);
        Decided[(int)step]++;
        return step;
    }

    private FxMergeStep CompareCore(byte[] a, byte[] b)
    {
        if (a.AsSpan().SequenceEqual(b))
            return FxMergeStep.Raw;
        byte[] ca, cb;
        try
        {
            ca = Canonical(a);
            cb = Canonical(b);
        }
        catch
        {
            // A side that doesn't read is compared by raw bytes only (Unreadable)
            return FxMergeStep.Different;
        }
        if (ca.AsSpan().SequenceEqual(cb))
            return FxMergeStep.Canonical;
        return ModelSame(a, b) ? FxMergeStep.Model : FxMergeStep.Different;
    }

    public bool Same(byte[] a, byte[] b) => Compare(a, b) != FxMergeStep.Different;

    /// <summary>
    /// The effects it Proxies (FXR3: node 2001's action 132, Fields1[0]) or calls (older formats), and the resources it
    /// uses as (kind, id); kind "any" where the older formats' model doesn't say (FX Merge Plan §3). Sounds aren't
    /// sfx files and are left out. Empty when it doesn't read.
    /// </summary>
    public (List<int> Targets, List<(string Kind, int Id)> Resources) Uses(byte[] bytes)
    {
        try
        {
            var file = Read(bytes);
            if (file is FXR fxr)
            {
                var targets = new List<int>();
                foreach (var a in ProxyActions(fxr))
                    targets.Add((int)a.Fields1[0]);
                var res = FxrResources.Collect(fxr, _fxrSchema, _fxrGame).Where(r => r.Id > 0)
                    .Select(r => (Kind: r.Kind.ToLowerInvariant(), r.Id))
                    .Where(r => r.Kind is "texture" or "model" or "anibnd").Distinct().ToList();
                return (targets.Where(t => t > 0).Distinct().ToList(), res);
            }
            var eff = Adapt(file);
            var names = FxModelUsage.Resources(eff).Select(s => ("any", FxMerge.ResourceIdOf(s))).Where(r => r.Item2 >= 0).ToList();
            return (FxModelUsage.Targets(eff), names);
        }
        catch
        {
            return (new(), new());
        }
    }

    private static IEnumerable<FxrAction> ProxyActions(FXR fxr)
    {
        var nodes = new Stack<FxrNode>();
        nodes.Push(fxr.Root);
        while (nodes.Count > 0)
        {
            var n = nodes.Pop();
            if (n.Type == 2001)
                foreach (var a in n.Actions.Where(a => a.Type == 132 && a.Fields1.Count > 0))
                    yield return a;
            foreach (var ch in n.Children)
                nodes.Push(ch);
        }
    }

    /// <summary>
    /// The effect with every Proxy / call to <paramref name="from"/> pointed at <paramref name="to"/> (FXR3: the Proxy
    /// action and the header's sfx reference list); the same bytes when nothing pointed there.
    /// </summary>
    public byte[] Retarget(byte[] bytes, int from, int to)
    {
        var file = Read(bytes);
        int changed = 0;
        if (file is FXR fxr)
        {
            foreach (var a in ProxyActions(fxr).Where(a => (int)a.Fields1[0] == from))
            {
                a.Fields1[0] = (uint)to;
                changed++;
            }
            for (int i = 0; i < fxr.SfxReferences.Count; i++)
                if (fxr.SfxReferences[i] == from)
                {
                    fxr.SfxReferences[i] = to;
                    changed++;
                }
            // The header list is stored sorted (FX.md §1.2)
            fxr.SfxReferences.Sort();
        }
        else
        {
            changed = FfxEffectFile.RetargetCalls(file, from, to);
        }
        return changed == 0 ? bytes : Write(file);
    }

    /// <summary>Reads, or null when the bytes aren't a readable effect.</summary>
    public bool Reads(byte[] bytes)
    {
        try { Read(bytes); return true; }
        catch { return false; }
    }
}

public static class FxMerge
{
    public static string HashOf(byte[] bytes) => Convert.ToHexString(SHA1.HashData(bytes));

    /// <summary>
    /// A binder's identity across sides: the path from the game root, lower case, '/' separated, with a leading '/'
    /// and without ".dcx" (a mod may store a binder uncompressed).
    /// </summary>
    public static string BinderKey(string path)
    {
        var p = path.Replace('\\', '/').ToLowerInvariant();
        if (!p.StartsWith('/'))
            p = "/" + p;
        if (p.EndsWith(".dcx"))
            p = p[..^4];
        return p;
    }

    /// <summary>
    /// The items of a merge of <paramref name="theirs"/> into <paramref name="mine"/> against <paramref name="vanilla"/>
    /// (the game's copies of at least the binders either side holds). Rules in FX Merge Plan §2.3.
    /// </summary>
    public static List<FxMergeItem> Analyse(FxMergeSide vanilla, FxMergeSide mine, FxMergeSide theirs, FxMergeFormat format,
        FxMergeOptions options, List<FxMergeProblem> problems)
    {
        var items = new List<FxMergeItem>();
        var ids = new SortedSet<int>(theirs.Effects.Keys);

        // Effects theirs lacks but whose binders it holds: candidates for Removed by Them
        if (theirs.Whole)
        {
            foreach (var (id, versions) in vanilla.Effects)
                if (!theirs.Effects.ContainsKey(id) && versions.Any(v => v.Binders != null && v.Binders.Overlaps(theirs.Binders)))
                    ids.Add(id);
        }

        foreach (var id in ids)
        {
            var v = vanilla.Effects.GetValueOrDefault(id);
            var m = mine.Effects.GetValueOrDefault(id);
            var o = theirs.Effects.GetValueOrDefault(id);
            foreach (var (vv, mm, oo, mismatch) in MatchVersions(v, m, o))
            {
                if (mismatch)
                {
                    items.Add(new FxMergeItem { Id = id, Kind = FxMergeKind.Conflict, Reason = FxMergeReason.Version_Mismatch, Vanilla = vv, Mine = mm, Theirs = oo });
                    continue;
                }
                var item = Classify(id, vv, mm, oo, theirs, mine, format);
                if (item != null)
                    items.Add(item);
            }
        }

        foreach (var item in items)
        {
            item.MineHash = item.Mine?.Hash;
            Defaults(item, options);
            ResourceListAndRecords(item, vanilla, theirs, problems);
        }
        RecordChanges(vanilla, mine, theirs, problems);
        return items;
    }

    /// <summary>
    /// Theirs' ffxreslist is taken when it differs from mine and mine's is the game's (else mine's is kept and the save
    /// appends: FX.md §1.3). Theirs' table records come with an effect mine doesn't have; a changed record of an
    /// effect mine has is reported (the save adds and removes records, it doesn't change them).
    /// </summary>
    private static void ResourceListAndRecords(FxMergeItem item, FxMergeSide vanilla, FxMergeSide theirs, List<FxMergeProblem> problems)
    {
        var o = item.Theirs;
        if (o == null)
            return;
        if (o.ResourceList != null && item.Mine != null && !Same(o.ResourceList, item.Mine.ResourceList)
            && Same(item.Mine.ResourceList, item.Vanilla?.ResourceList))
            item.TakeResourceList = true;

        if (theirs.Tables.Count == 0 || o.Binders == null)
            return;
        // An effect mine doesn't have brings its records
        if (item.Mine == null)
            foreach (var b in o.Binders)
            {
                var records = theirs.RecordsOf(item.Id, b);
                if (records.Count > 0)
                    item.Records[b] = records;
            }

        static bool Same(byte[] a, byte[] b) => a == null ? b == null : b != null && a.AsSpan().SequenceEqual(b);
    }

    /// <summary>
    /// Records theirs changed (or added) for effects mine has, whether or not the effect itself changed: reported, not
    /// applied (the save adds and removes records, it doesn't change them).
    /// </summary>
    private static void RecordChanges(FxMergeSide vanilla, FxMergeSide mine, FxMergeSide theirs, List<FxMergeProblem> problems)
    {
        var reported = new HashSet<(int, string)>();
        foreach (var (binder, tables) in theirs.Tables)
            foreach (var (name, table) in tables)
                foreach (var (id, rec) in table.Records)
                {
                    if (!mine.Effects.ContainsKey(id))
                        continue;
                    byte[] was = null;
                    if (vanilla.Tables.TryGetValue(binder, out var vt) && vt.TryGetValue(name, out var t))
                        t.Records.TryGetValue(id, out was);
                    if ((was == null || !was.AsSpan().SequenceEqual(rec)) && reported.Add((id, binder)))
                        problems.Add(new FxMergeProblem("Record_Changed", $"f{id}", Path.GetFileName(binder)));
                }
    }

    /// <summary>The id in a resource name: s12345_a, s0003, sfxhkxs88760 → the digits after the last 's' run.</summary>
    public static int ResourceIdOf(string name)
    {
        if (string.IsNullOrEmpty(name))
            return -1;
        var m = System.Text.RegularExpressions.Regex.Match(name, @"s(\d+)(?:_\w+)?$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        return m.Success && int.TryParse(m.Groups[1].Value, out var id) ? id : -1;
    }

    /// <summary>
    /// Their textures, models and anibnds that differ from the game's copy in the same binder, three-way by content
    /// hash: Added (the game and mine lack it), Changed (mine is the game's), Conflict (mine changed it too, or added
    /// it differently). Never removes. Mine lacking the binder: <see cref="FxMergeResourceItem.MissingBinder"/>.
    /// </summary>
    public static List<FxMergeResourceItem> AnalyseResources(FxMergeSide vanilla, FxMergeSide mine, FxMergeSide theirs, FxMergeOptions options)
    {
        var items = new List<FxMergeResourceItem>();
        foreach (var (key, o) in theirs.Resources)
        {
            var v = vanilla.Resources.GetValueOrDefault(key);
            var m = mine.Resources.GetValueOrDefault(key);
            if (v != null && v.Hash == o.Hash)
                continue;
            if (m != null && m.Hash == o.Hash)
                continue;
            var item = new FxMergeResourceItem { Vanilla = v, Mine = m, Theirs = o, MissingBinder = !mine.Binders.Contains(o.Binder) };
            if (m == null)
                item.Kind = v == null ? FxMergeKind.Added : FxMergeKind.Changed; // a resource I removed comes back
            else if (v != null && m.Hash == v.Hash)
                item.Kind = FxMergeKind.Changed;
            else
            {
                item.Kind = FxMergeKind.Conflict;
                item.Reason = v == null ? FxMergeReason.Both_Added : FxMergeReason.Both_Changed;
            }
            item.Included = true;
            item.Choice = item.Kind != FxMergeKind.Conflict ? FxMergeChoice.Theirs : options.ConflictStart switch
            {
                FxMergeConflictStart.TakeTheirs => FxMergeChoice.Theirs,
                FxMergeConflictStart.AskEach => FxMergeChoice.Unresolved,
                _ => FxMergeChoice.Mine,
            };
            items.Add(item);
        }
        return items.OrderBy(i => i.Theirs.Kind).ThenBy(i => i.Theirs.Name, StringComparer.OrdinalIgnoreCase).ThenBy(i => i.Theirs.Binder).ToList();
    }

    /// <summary>
    /// Links each effect item of theirs to the effect items it Proxies / calls and to the resource items it uses
    /// (by kind and id; "any" for the older formats' models and textures).
    /// </summary>
    public static void Link(List<FxMergeItem> items, List<FxMergeResourceItem> resources, FxMergeFormat format)
    {
        var byId = items.Where(i => i.Theirs != null).ToLookup(i => i.Id);
        var resById = resources.ToLookup(r => r.Theirs.Id);
        foreach (var item in items.Where(i => i.Theirs != null && i.Kind is not (FxMergeKind.Membership or FxMergeKind.RemovedByThem)))
        {
            var (targets, used) = format.Uses(item.Theirs.Bytes);
            foreach (var t in targets.Where(t => t != item.Id))
                foreach (var target in byId[t].Where(x => x.Kind is not (FxMergeKind.Membership or FxMergeKind.RemovedByThem)))
                {
                    item.Needs.Add(target);
                    target.NeededBy.Add(item);
                }
            foreach (var (kind, id) in used)
                foreach (var r in resById[id].Where(r => kind == "any" || r.Theirs.Kind == kind))
                    if (!item.NeedsResources.Contains(r))
                    {
                        item.NeedsResources.Add(r);
                        r.NeededBy.Add(item);
                    }
        }
    }

    /// <summary>What a taken effect needs that isn't taken: effects (unticked, or a conflict kept as mine) and resources.</summary>
    public static List<(FxMergeItem Item, string Needed)> Unmet(IEnumerable<FxMergeItem> items)
    {
        var result = new List<(FxMergeItem, string)>();
        foreach (var item in items.Where(i => i.TakesTheirs))
        {
            foreach (var n in item.Needs.Where(n => !n.TakesTheirs))
                result.Add((item, $"f{n.Id}"));
            foreach (var r in item.NeedsResources.Where(r => !r.TakesTheirs))
                result.Add((item, r.Theirs.Name));
        }
        return result;
    }

    /// <summary>
    /// Pairs an id's versions across the sides. One version each (the common case) pairs directly; with several
    /// (DES, BB), each of theirs pairs with the vanilla and mine version sharing most binders. A version of theirs
    /// with no binder in common with any of mine, or two of theirs claiming one of mine, is a mismatch.
    /// </summary>
    private static IEnumerable<(FxMergeCopy V, FxMergeCopy M, FxMergeCopy O, bool Mismatch)> MatchVersions(
        List<FxMergeCopy> v, List<FxMergeCopy> m, List<FxMergeCopy> o)
    {
        int vc = v?.Count ?? 0, mc = m?.Count ?? 0, oc = o?.Count ?? 0;
        if (vc <= 1 && mc <= 1 && oc <= 1)
        {
            yield return (v?.FirstOrDefault(), m?.FirstOrDefault(), o?.FirstOrDefault(), false);
            yield break;
        }

        static FxMergeCopy Best(List<FxMergeCopy> list, SortedSet<string> binders) =>
            list == null || binders == null ? null : list
                .Select(c => (c, n: c.Binders?.Count(binders.Contains) ?? 0))
                .Where(x => x.n > 0).OrderByDescending(x => x.n).Select(x => x.c).FirstOrDefault();

        var usedMine = new HashSet<FxMergeCopy>(ReferenceEqualityComparer.Instance);
        var usedVanilla = new HashSet<FxMergeCopy>(ReferenceEqualityComparer.Instance);
        if (o != null)
        {
            foreach (var oo in o)
            {
                var vv = Best(v, oo.Binders) ?? (vc == 1 ? v[0] : null);
                var mm = Best(m, oo.Binders) ?? (mc == 1 ? m[0] : null);
                bool mismatch = oo.Binders == null && (vc > 1 || mc > 1) // loose file: which version is it?
                    || mm != null && !usedMine.Add(mm)
                    || vv != null && !usedVanilla.Add(vv);
                yield return (vv, mm, oo, mismatch);
            }
        }
        // Versions theirs lacks (Removed by Them candidates)
        if (v != null)
            foreach (var vv in v.Where(x => !usedVanilla.Contains(x)))
            {
                var mm = Best(m, vv.Binders);
                if (mm != null && usedMine.Contains(mm))
                    continue;
                yield return (vv, mm, null, false);
            }
    }

    private static FxMergeItem Classify(int id, FxMergeCopy v, FxMergeCopy m, FxMergeCopy o, FxMergeSide theirs, FxMergeSide mine, FxMergeFormat f)
    {
        FxMergeItem New(FxMergeKind kind, FxMergeReason reason = FxMergeReason.None) =>
            new() { Id = id, Kind = kind, Reason = reason, Vanilla = v, Mine = m, Theirs = o };

        if (o == null)
        {
            // Lacking from binders theirs holds: removed there (whole sources only)
            if (v == null || m == null || !theirs.Whole)
                return null;
            var held = v.Binders?.Where(theirs.Binders.Contains).Where(b => m.Binders?.Contains(b) == true).ToList() ?? new();
            if (held.Count == 0)
                return null;
            bool mineChanged = !f.Same(m.Bytes, v.Bytes);
            // Gone from every binder of mine: the whole effect; else only those binders
            bool whole = m.Binders.All(held.Contains);
            var item = New(whole ? FxMergeKind.RemovedByThem : FxMergeKind.Membership);
            item.MineChanged = mineChanged;
            item.RemoveBinders.AddRange(held);
            return item;
        }

        bool readable = f.Reads(o.Bytes);

        if (v == null)
        {
            if (m == null)
            {
                var added = New(FxMergeKind.Added);
                SetMembership(added, null, null, o, theirs, mine);
                return added;
            }
            if (Same(f, m, o, out var step))
                return MembershipOnly(id, v, m, o, theirs, mine, step);
            var both = New(FxMergeKind.Conflict, readable ? FxMergeReason.Both_Added : FxMergeReason.Unreadable);
            both.Decided = step;
            return both;
        }

        // Theirs equals the game's: nothing they changed, except maybe where it is stored
        if (Same(f, o, v, out var ov))
            return m == null ? null : MembershipOnly(id, v, m, o, theirs, mine, ov);

        if (m == null)
        {
            var deleted = New(FxMergeKind.Conflict, FxMergeReason.Deleted_Changed);
            deleted.Decided = ov;
            return deleted;
        }
        if (Same(f, m, o, out var mo))
            return MembershipOnly(id, v, m, o, theirs, mine, mo);

        FxMergeItem result;
        if (Same(f, m, v, out var mv))
            result = New(FxMergeKind.Changed);
        else
            result = New(FxMergeKind.Conflict, readable ? FxMergeReason.Both_Changed : FxMergeReason.Unreadable);
        result.Decided = mv;
        SetMembership(result, v, m, o, theirs, mine);
        return result;
    }

    private static bool Same(FxMergeFormat f, FxMergeCopy a, FxMergeCopy b, out FxMergeStep step)
    {
        step = f.Compare(a.Bytes, b.Bytes);
        return step != FxMergeStep.Different;
    }

    /// <summary>The content agrees; an item only when theirs moved it between binders.</summary>
    private static FxMergeItem MembershipOnly(int id, FxMergeCopy v, FxMergeCopy m, FxMergeCopy o, FxMergeSide theirs, FxMergeSide mine, FxMergeStep step)
    {
        var item = new FxMergeItem { Id = id, Kind = FxMergeKind.Membership, Vanilla = v, Mine = m, Theirs = o, Decided = step };
        SetMembership(item, v, m, o, theirs, mine);
        return item.AddBinders.Count > 0 || item.RemoveBinders.Count > 0 || item.MissingBinders.Count > 0 ? item : null;
    }

    /// <summary>
    /// Three-way per binder, only over binders theirs holds: a binder they added (not the game's, not mine) is added;
    /// a binder of the game's they dropped and I kept is removed. A binder mine doesn't have at all is missing.
    /// </summary>
    private static void SetMembership(FxMergeItem item, FxMergeCopy v, FxMergeCopy m, FxMergeCopy o, FxMergeSide theirs, FxMergeSide mine)
    {
        if (o.Binders == null)
        {
            item.NeedsBinders = m == null;
            return;
        }
        var vb = v?.Binders ?? new SortedSet<string>(StringComparer.Ordinal);
        var mb = m?.Binders ?? new SortedSet<string>(StringComparer.Ordinal);
        foreach (var b in o.Binders)
        {
            if (!mine.Binders.Contains(b))
                item.MissingBinders.Add(b);
            else if (!vb.Contains(b) && !mb.Contains(b))
                item.AddBinders.Add(b);
        }
        if (theirs.Whole && m != null)
            foreach (var b in vb.Where(theirs.Binders.Contains).Where(b => !o.Binders.Contains(b) && mb.Contains(b)))
                item.RemoveBinders.Add(b);
    }

    /// <summary>The starting tick and choice of an item (as Gparam Merge: Changed / Added taken, conflicts by the option).</summary>
    public static void Defaults(FxMergeItem item, FxMergeOptions options)
    {
        item.IncludeRemovals = options.IncludeRemovals && !item.MineChanged;
        switch (item.Kind)
        {
            case FxMergeKind.Added:
            case FxMergeKind.Changed:
                item.Included = true;
                item.Choice = FxMergeChoice.Theirs;
                break;
            case FxMergeKind.Membership:
                // Added binders taken; removals only with the option, never when I changed the effect
                item.Included = item.AddBinders.Count > 0 || item.RemoveBinders.Count > 0 && item.IncludeRemovals;
                item.Choice = FxMergeChoice.Theirs;
                break;
            case FxMergeKind.RemovedByThem:
                item.Included = options.IncludeRemovals && !item.MineChanged;
                item.Choice = FxMergeChoice.Theirs;
                break;
            case FxMergeKind.Conflict:
                item.Included = true;
                item.Choice = options.ConflictStart switch
                {
                    FxMergeConflictStart.TakeTheirs => FxMergeChoice.Theirs,
                    FxMergeConflictStart.AskEach => FxMergeChoice.Unresolved,
                    _ => FxMergeChoice.Mine,
                };
                break;
        }
    }

    /// <summary>Apply is refused while an included conflict is unresolved.</summary>
    public static bool CanApply(IEnumerable<FxMergeItem> items) =>
        !items.Any(i => i.Included && i.Kind == FxMergeKind.Conflict && i.Choice == FxMergeChoice.Unresolved);

    /// <summary>
    /// What applying the chosen items does, per effect version: new bytes and binders. <paramref name="stale"/> says
    /// whether mine changed since the analysis (checked against <see cref="FxMergeItem.MineHash"/>); stale items are
    /// skipped. Binders an effect can't go to (missing in mine) are left out; a theirs-only effect with none left
    /// is skipped (the report lists both). NewId takes put theirs under the new id (calls aren't retargeted here: P3).
    /// </summary>
    public static List<FxMergeChange> Changes(IEnumerable<FxMergeItem> items, Func<FxMergeItem, bool> stale, List<FxMergeProblem> problems,
        FxMergeFormat format = null)
    {
        var result = ChangesCore(items, stale, problems);
        if (format == null)
            return result;

        // Take as new ID (D4, §2.5): their effects taken in this merge that Proxy / call the id are pointed at the new
        // id (the new effect itself too). Mine's effects keep pointing at mine.
        var moves = result.Where(c => c.Item.Choice == FxMergeChoice.NewId && c.Id != c.Item.Id).Select(c => (From: c.Item.Id, To: c.Id)).ToList();
        if (moves.Count == 0)
            return result;
        for (int i = 0; i < result.Count; i++)
        {
            var c = result[i];
            if (c.Bytes == null || !c.Item.TakesTheirs || c.Item.Kind == FxMergeKind.Membership)
                continue;
            var bytes = c.Bytes;
            foreach (var (from, to) in moves)
                bytes = format.Retarget(bytes, from, to);
            if (!ReferenceEquals(bytes, c.Bytes))
            {
                result[i] = c with { Bytes = bytes };
                problems.Add(new FxMergeProblem("Retargeted", $"f{c.Id}", string.Join(", ", moves.Select(m => $"f{m.From} → f{m.To}"))));
            }
        }
        return result;
    }

    private static List<FxMergeChange> ChangesCore(IEnumerable<FxMergeItem> items, Func<FxMergeItem, bool> stale, List<FxMergeProblem> problems)
    {
        var result = new List<FxMergeChange>();
        foreach (var item in items.Where(i => i.Included))
        {
            if (item.Kind == FxMergeKind.Conflict && item.Choice is FxMergeChoice.Mine or FxMergeChoice.Unresolved)
                continue;
            if (stale(item))
            {
                problems.Add(new FxMergeProblem("Stale", $"f{item.Id}"));
                continue;
            }
            foreach (var b in item.MissingBinders)
                problems.Add(new FxMergeProblem("Missing_Binder", $"f{item.Id}", b));

            var binders = new SortedSet<string>(item.Mine?.Binders ?? new SortedSet<string>(StringComparer.Ordinal), StringComparer.Ordinal);
            switch (item.Kind)
            {
                case FxMergeKind.RemovedByThem:
                    result.Add(new FxMergeChange(item.Id, null, new(StringComparer.Ordinal), item));
                    continue;
                case FxMergeKind.Membership:
                    binders.UnionWith(item.AddBinders);
                    if (item.IncludeRemovals)
                        binders.ExceptWith(item.RemoveBinders);
                    // Removing it from its last binder deletes it (as Remove from Binder does)
                    result.Add(new FxMergeChange(item.Id, binders.Count == 0 ? null : item.Mine.Bytes, binders, item));
                    continue;
            }

            // Added / Changed / Conflict taken
            if (item.Choice == FxMergeChoice.NewId)
            {
                if (item.NewId < 0)
                {
                    problems.Add(new FxMergeProblem("No_New_Id", $"f{item.Id}"));
                    continue;
                }
                var theirsBinders = new SortedSet<string>((item.Theirs.Binders ?? item.Mine?.Binders ?? new SortedSet<string>(StringComparer.Ordinal)).Where(b => !item.MissingBinders.Contains(b)), StringComparer.Ordinal);
                result.Add(new FxMergeChange(item.NewId, item.Theirs.Bytes, theirsBinders, item));
                continue;
            }

            if (item.Mine == null)
            {
                // Theirs only (Added, or I deleted it): their binders that mine has
                binders = new SortedSet<string>((item.Theirs.Binders ?? new SortedSet<string>(StringComparer.Ordinal)).Where(b => !item.MissingBinders.Contains(b)), StringComparer.Ordinal);
                if (binders.Count == 0)
                {
                    problems.Add(new FxMergeProblem(item.NeedsBinders ? "Needs_Binders" : "No_Binder", $"f{item.Id}"));
                    continue;
                }
            }
            else
            {
                binders.UnionWith(item.AddBinders);
                if (item.IncludeRemovals)
                    binders.ExceptWith(item.RemoveBinders);
            }
            result.Add(new FxMergeChange(item.Id, item.Theirs.Bytes, binders, item));
        }
        return result;
    }

    /// <summary>
    /// The side that results from applying <paramref name="changes"/> to <paramref name="mine"/> (a copy; mine isn't
    /// touched). The editor applies changes through undoable actions instead; the survey checks merges with this.
    /// </summary>
    public static FxMergeSide ApplyTo(FxMergeSide mine, List<FxMergeChange> changes, FxMergeFormat format)
    {
        var result = new FxMergeSide { Name = mine.Name + " (merged)", Whole = mine.Whole };
        result.Binders.UnionWith(mine.Binders);
        foreach (var (id, versions) in mine.Effects)
            foreach (var copy in versions)
            {
                // The item's mine version, by content and binders (the side applied to may be another read of mine)
                var change = changes.FirstOrDefault(c => c.Id == id && c.Item.Mine is { } m && m.Hash == copy.Hash
                    && (m.Binders == null ? copy.Binders == null : copy.Binders != null && m.Binders.SetEquals(copy.Binders)));
                if (change == null)
                {
                    foreach (var b in copy.Binders ?? new SortedSet<string>(StringComparer.Ordinal))
                        result.Add(id, b, copy.Bytes, copy.Stem, copy.ResourceList);
                    if (copy.Binders == null) result.Add(id, null, copy.Bytes, copy.Stem, copy.ResourceList);
                    continue;
                }
                if (change.Bytes == null)
                    continue;
                foreach (var b in change.Binders)
                    result.Add(id, b, change.Bytes, copy.Stem, copy.ResourceList);
            }
        // New effects (theirs only, or under a new id)
        foreach (var c in changes.Where(c => c.Bytes != null && (c.Item.Mine == null || c.Id != c.Item.Id)))
        {
            var bytes = c.Id == c.Item.Id ? c.Bytes : WithId(c.Bytes, c.Id, format);
            foreach (var b in c.Binders)
                result.Add(c.Id, b, bytes, c.Item.Theirs.Stem, c.Item.Theirs.ResourceList);
        }
        return result;
    }

    /// <summary>The effect's bytes with another id stored in it.</summary>
    public static byte[] WithId(byte[] bytes, int id, FxMergeFormat format)
    {
        var file = format.Read(bytes);
        FfxEffectFile.SetId(file, id);
        return format.Write(file);
    }
}
