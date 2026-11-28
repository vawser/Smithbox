using Andre.IO.VFS;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace StudioCore.Editors.FxEditor;

/// <summary>
/// The project's effects as the merge sees them, taken on the main thread (FX Merge Plan §5): each bank version's id,
/// binders and either its bytes (written now when it has unsaved edits) or its packed copy, unpacked on the worker
/// only for the ids the merge needs.
/// </summary>
public sealed class FxMergeMine
{
    public sealed record Version(FxEntry Entry, int Id, List<string> BinderKeys, string Stem, byte[] Bytes, byte[] Packed, int Length, byte[] ResourceList);

    public readonly List<Version> Versions = new();

    /// <summary>Imports not saved yet (they count as mine): kind, name, binder paths, content hash.</summary>
    public readonly List<(string Kind, string Name, List<string> Binders, string InternalName, string Hash)> Pending = new();

    /// <summary>Binder key → the project's binder (twins: the one indexing reads).</summary>
    public readonly Dictionary<string, FileDictionaryEntry> Binders = new(StringComparer.Ordinal);

    /// <summary>The bank's version of a side copy, by id and content (filled by <see cref="ToSide"/>).</summary>
    public readonly Dictionary<(int, string), FxEntry> EntryOf = new();

    public static FxMergeMine Take(FxBank bank)
    {
        var mine = new FxMergeMine();
        foreach (var b in FxBinderIndex.ReadOrder(bank.Project.Locator.SfxFiles?.Entries ?? new(), e => e.Path, bank.IsFfx))
            mine.Binders.TryAdd(FxMerge.BinderKey(b.Path), b);
        foreach (var e in bank.AllEntries)
        {
            var keys = e.Binders.Select(b => FxMerge.BinderKey(b.Binder.Path)).Distinct().ToList();
            byte[] bytes = e.IsLoaded && e.IsDirty ? Model.FfxEffectFile.Write(e.File) : null;
            mine.Versions.Add(new Version(e, e.Id, keys, e.Stem, bytes, e.Packed, e.PackedLength, e.ResourceList));
        }
        foreach (var p in bank.PendingResources)
            mine.Pending.Add((p.Kind, p.Name, p.Binders.Select(b => b.Path).ToList(), p.FileName, FxMerge.HashOf(p.Bytes)));
        return mine;
    }

    /// <summary>The side of the wanted ids (worker). Every binder of the project counts as held.</summary>
    public FxMergeSide ToSide(Func<int, bool> wanted)
    {
        var side = new FxMergeSide { Name = "mine", Whole = true };
        side.Binders.UnionWith(Binders.Keys);
        foreach (var v in Versions.Where(v => wanted(v.Id)))
        {
            var bytes = v.Bytes ?? (v.Packed == null ? null : FxBank.Unpack(v.Packed, v.Length));
            if (bytes == null)
                continue;
            foreach (var key in v.BinderKeys)
                side.Add(v.Id, key, bytes, v.Stem, v.ResourceList);
            EntryOf[(v.Id, FxMerge.HashOf(bytes))] = v.Entry;
        }
        return side;
    }
}

/// <summary>An analysis, kept for review and apply.</summary>
public sealed class FxMergeAnalysis
{
    public FxMergeFormat Format;
    public FxMergeMine Mine;
    public FxMergeSide Vanilla, MineSide, Theirs;
    public List<FxMergeItem> Items = new();
    /// <summary>Their textures, models and anibnds that differ from the game's (D5).</summary>
    public List<FxMergeResourceItem> Resources = new();
    public List<FxMergeProblem> Problems = new();
    public string SourceName = "";
}

/// <summary>Runs a merge analysis (worker) and turns the chosen items into one undoable action (main thread).</summary>
public static class FxMergeApplier
{
    public static FxMergeFormat FormatFor(FxData data) =>
        data.Format == Model.FxFormat.Fxr3 ? new FxMergeFormat(data.Schema, data.Game) : new FxMergeFormat(data.Format, data.FfxSchema, data.FfxGame);

    /// <summary>
    /// The analysis of <paramref name="theirs"/> against the snapshot (worker). Only the ids theirs holds, plus (whole
    /// sources) every id of mine in the binders theirs holds, are unpacked; the game's copies of those binders, and of
    /// the other binders holding those ids, are read from <paramref name="vanillaFs"/>.
    /// </summary>
    public static FxMergeAnalysis Run(FxMergeMine mine, FxMergeSide theirs, VirtualFileSystem vanillaFs, VirtualFileSystem projectFs,
        FxMergeFormat format, FxMergeOptions options, CancellationToken token = default)
    {
        var result = new FxMergeAnalysis { Format = format, Mine = mine, Theirs = theirs, SourceName = theirs.Name };
        result.Problems.AddRange(theirs.Problems);
        if (theirs.Failed)
            return result;

        var ids = new HashSet<int>(theirs.Effects.Keys);
        if (theirs.Whole)
            foreach (var v in mine.Versions.Where(v => v.BinderKeys.Any(theirs.Binders.Contains)))
                ids.Add(v.Id);

        // Binders of theirs this project doesn't have can't be read from the game either: they're reported per item
        var keys = new HashSet<string>(theirs.Binders.Where(mine.Binders.ContainsKey), StringComparer.Ordinal);
        foreach (var v in mine.Versions.Where(v => ids.Contains(v.Id)))
            keys.UnionWith(v.BinderKeys);
        token.ThrowIfCancellationRequested();

        var paths = keys.Where(mine.Binders.ContainsKey).Select(k => mine.Binders[k].Path).Where(vanillaFs.FileExists).ToList();
        result.Vanilla = FxMergeSource.ReadBinders(vanillaFs, paths, format, "vanilla", whole: true, token);
        result.Problems.AddRange(result.Vanilla.Problems);
        result.MineSide = mine.ToSide(ids.Contains);
        token.ThrowIfCancellationRequested();

        result.Items = FxMerge.Analyse(result.Vanilla, result.MineSide, theirs, format, options, result.Problems);

        // Mine's resources in the binders theirs holds: the project's copy of a binder it saved, else the game's; an
        // unsaved import counts as mine
        foreach (var key in theirs.Binders.Where(mine.Binders.ContainsKey))
        {
            token.ThrowIfCancellationRequested();
            var path = mine.Binders[key].Path;
            var from = projectFs.FileExists(path)
                ? FxMergeSource.ReadBinders(projectFs, new[] { path }, format, "mine", whole: true, token).Resources
                : result.Vanilla.Resources.Where(r => r.Key.Binder == key).ToDictionary(r => r.Key, r => r.Value);
            foreach (var (k, r) in from)
                result.MineSide.Resources[k] = r;
        }
        foreach (var p in mine.Pending)
            foreach (var path in p.Binders)
            {
                var key = FxMerge.BinderKey(path);
                result.MineSide.Resources[(p.Kind, p.Name.ToLowerInvariant(), key)] =
                    new FxMergeResource { Kind = p.Kind, Name = p.Name, Binder = key, InternalName = p.InternalName, Hash = p.Hash };
            }

        result.Resources = FxMerge.AnalyseResources(result.Vanilla, result.MineSide, theirs, options);
        FxMerge.Link(result.Items, result.Resources, format);
        return result;
    }

    /// <summary>
    /// Stages the chosen resource items as imports (not undoable, as imports aren't; the Resources tool lists them with
    /// Remove). Their bytes are read again from theirs' binders and must still be what was analysed. Returns how many.
    /// </summary>
    public static int StageResources(FxBank bank, FxMergeAnalysis analysis, List<FxMergeProblem> report)
    {
        var wanted = analysis.Resources.Where(r => r.TakesTheirs).ToList();
        foreach (var r in analysis.Resources.Where(r => r.Included && r.MissingBinder))
            report.Add(new FxMergeProblem("Missing_Binder", r.Theirs.Name, r.Theirs.Binder));
        if (wanted.Count == 0)
            return 0;
        var bytes = FxMergeSource.LoadResources(wanted.Select(r => r.Theirs), analysis.Format);
        int staged = 0;
        foreach (var r in wanted)
        {
            if (!bytes.TryGetValue(r.Theirs, out var b) || !analysis.Mine.Binders.TryGetValue(r.Theirs.Binder, out var binder))
            {
                report.Add(new FxMergeProblem("Resource_Not_Read", r.Theirs.Name, r.Theirs.Binder));
                continue;
            }
            var fileName = System.IO.Path.GetFileName(r.Theirs.InternalName.Replace('\\', '/'));
            bank.StageMergedResource(r.Theirs.Kind, r.Theirs.Name, fileName, b, new() { binder });
            staged++;
        }
        return staged;
    }

    /// <summary>
    /// One undoable step for the chosen items ("FX Merge from X"), or null when nothing applies; what couldn't be
    /// applied goes to <paramref name="report"/>. Per effect: a restore or a new entry (presence), its content
    /// (replace) and its binders (membership), in that order, so undo takes them back in reverse.
    /// </summary>
    public static CompoundAction BuildApply(FxBank bank, FxMergeAnalysis analysis, IEnumerable<FxMergeItem> chosen, Action changed,
        List<FxMergeProblem> report)
    {
        var format = analysis.Format;
        var items = chosen.ToList();
        var changes = FxMerge.Changes(items, item => IsStale(bank, analysis, item), report, format);
        var actions = new List<EditorAction>();
        var samples = SampleNames(bank);

        foreach (var change in changes)
        {
            var item = change.Item;
            FxEntry entry = item.Mine != null && change.Id == item.Id ? analysis.Mine.EntryOf.GetValueOrDefault((item.Id, item.Mine.Hash)) : null;

            if (entry != null)
            {
                if (change.Bytes == null)
                {
                    // Only a whole id can go: deleting one version of several isn't something the bank does
                    if (entry.Main.Versions != null)
                    {
                        report.Add(new FxMergeProblem("Version_Delete", $"f{item.Id}"));
                        continue;
                    }
                    actions.Add(new FxEntryPresenceAction(bank, new() { entry }, false));
                    continue;
                }
                if (!change.Bytes.AsSpan().SequenceEqual(item.Mine.Bytes))
                    actions.Add(new FxReplaceEffectAction(bank, entry, format.Read(change.Bytes)));
                if (item.TakeResourceList && item.TakesTheirs && item.Theirs?.ResourceList != null)
                    actions.Add(new FxResourceListAction(bank, entry, item.Theirs.ResourceList));
                var refs = Refs(bank, analysis.Mine, entry, change.Binders, samples);
                if (!refs.Select(r => r.Binder.Path).ToHashSet(StringComparer.OrdinalIgnoreCase).SetEquals(entry.Binders.Select(b => b.Binder.Path)))
                    actions.Add(new FxMembershipAction(bank, entry, refs));
                continue;
            }

            if (change.Bytes == null)
                continue;

            // An effect mine doesn't have: one I deleted comes back; otherwise a new entry
            var deleted = bank.Deleted.FirstOrDefault(d => d.Id == change.Id);
            if (deleted != null && change.Id == item.Id)
            {
                actions.Add(new FxEntryPresenceAction(bank, new() { deleted }, true));
                actions.Add(new FxReplaceEffectAction(bank, deleted, format.Read(change.Bytes)));
                actions.Add(new FxMembershipAction(bank, deleted, Refs(bank, analysis.Mine, deleted, change.Binders, samples)));
                continue;
            }
            if (bank.IsIdTaken(change.Id))
            {
                report.Add(new FxMergeProblem("Id_Taken", $"f{change.Id}"));
                continue;
            }
            var created = NewEntry(bank, analysis.Mine, change, samples, format);
            if (created.Binders.Count == 0)
            {
                report.Add(new FxMergeProblem("No_Binder", $"f{change.Id}"));
                continue;
            }
            actions.Add(new FxEntryPresenceAction(bank, new() { created }, true));
        }

        if (actions.Count == 0)
            return null;
        var compound = new CompoundAction(actions);
        compound.SetPostExecutionAction(_ =>
        {
            bank.Touch();
            changed?.Invoke();
        });
        return compound;
    }

    /// <summary>Mine changed since the analysis: its version's bytes now differ from what was analysed (or it's gone).</summary>
    private static bool IsStale(FxBank bank, FxMergeAnalysis analysis, FxMergeItem item)
    {
        if (item.Mine == null)
            return bank.Entries.ContainsKey(item.Id) && item.Choice != FxMergeChoice.NewId;
        var entry = analysis.Mine.EntryOf.GetValueOrDefault((item.Id, item.Mine.Hash));
        if (entry == null || bank.Deleted.Contains(entry))
            return true;
        var now = bank.CurrentBytes(entry);
        return now == null || FxMerge.HashOf(now) != item.MineHash;
    }

    /// <summary>A sample internal name per binder (DES's ds_sfxbnd_main keeps effects in its own folder), as Duplicate names files.</summary>
    private static Dictionary<string, string> SampleNames(FxBank bank)
    {
        var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in bank.AllEntries)
            foreach (var b in e.Binders)
                names.TryAdd(b.Binder.Path, b.InternalName);
        return names;
    }

    private static string NameIn(FxBank bank, FileDictionaryEntry binder, string stem, Dictionary<string, string> samples)
    {
        var sample = samples.GetValueOrDefault(binder.Path) ?? samples.Values.FirstOrDefault() ?? $"sfx\\effect\\{stem}{bank.EffectExtension}";
        return FxBank.SiblingName(sample, stem, bank.EffectExtension);
    }

    /// <summary>The entry's binder references for the given keys: its existing name where it's already stored, else the binder's naming.</summary>
    private static List<FxBinderRef> Refs(FxBank bank, FxMergeMine mine, FxEntry entry, IEnumerable<string> keys, Dictionary<string, string> samples)
    {
        var list = new List<FxBinderRef>();
        foreach (var key in keys)
        {
            if (!mine.Binders.TryGetValue(key, out var binder))
                continue;
            var existing = entry.Binders.FirstOrDefault(b => b.Binder.Path.Equals(binder.Path, StringComparison.OrdinalIgnoreCase))
                ?? (entry.OnDisk.TryGetValue(binder.Path, out var was) ? was : null);
            list.Add(existing ?? new FxBinderRef(binder, NameIn(bank, binder, entry.Stem, samples)));
        }
        return list;
    }

    /// <summary>A new entry for an effect of theirs (Added, or Take as new ID), as Duplicate to New ID makes one.</summary>
    private static FxEntry NewEntry(FxBank bank, FxMergeMine mine, FxMergeChange change, Dictionary<string, string> samples, FxMergeFormat format)
    {
        var file = format.Read(change.Bytes);
        Model.FfxEffectFile.SetId(file, change.Id);
        var stem = bank.StemFor(change.Id);
        var entry = new FxEntry
        {
            Id = change.Id,
            NameStem = bank.IsFfx ? stem : null,
            ResourceList = change.Item.Theirs?.ResourceList,
            // DS2 / DS2S: a table record; theirs where they have one (by this project's binder path), else the tables' commonest
            NeedsRecord = bank.HasEffectTable,
        };
        foreach (var (key, tables) in change.Item.Records)
            if (mine.Binders.TryGetValue(key, out var tableBinder))
            {
                entry.RecordBodies ??= new(StringComparer.OrdinalIgnoreCase);
                entry.RecordBodies[tableBinder.Path] = new Dictionary<string, byte[]>(tables, StringComparer.OrdinalIgnoreCase);
            }
        entry.Binders = change.Binders
            .Where(mine.Binders.ContainsKey)
            .Select(k => new FxBinderRef(mine.Binders[k], NameIn(bank, mine.Binders[k], stem, samples)))
            .OrderBy(b => b.Binder.Path, StringComparer.OrdinalIgnoreCase)
            .ToList();
        FxBank.SetLoaded(entry, file);
        return entry;
    }
}

/// <summary>
/// Takes another mod's ffxreslist for an effect (FX Merge, ER / AC6 / NR): the save writes it over the stored list,
/// then appends what the effect uses. Undo puts back the entry's list and flag.
/// </summary>
public class FxResourceListAction : EditorAction
{
    private readonly FxBank Bank;
    private readonly FxEntry Entry;
    private readonly byte[] OldList, NewList;
    private readonly bool OldReplace;

    public FxResourceListAction(FxBank bank, FxEntry entry, byte[] list)
    {
        Bank = bank;
        Entry = entry;
        OldList = entry.ResourceList;
        OldReplace = entry.ReplaceResourceList;
        NewList = list;
    }

    public override ActionEvent Execute()
    {
        Entry.ResourceList = NewList;
        Entry.ReplaceResourceList = true;
        Bank.MarkDirty(Entry);
        return ActionEvent.NoEvent;
    }

    public override ActionEvent Undo()
    {
        Entry.ResourceList = OldList;
        Entry.ReplaceResourceList = OldReplace;
        Bank.MarkDirty(Entry);
        return ActionEvent.NoEvent;
    }
}
