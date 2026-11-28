using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>What a merge item does (Claude/Documentation/EMEVD Merge Plan.md §2.1)</summary>
public enum EmevdMergeKind
{
    /// <summary>Only they have it (and the game doesn't): add theirs</summary>
    Added,

    /// <summary>Only they changed it: take theirs</summary>
    Changed,

    /// <summary>Both changed it differently, both added it differently, or I deleted it and they changed it</summary>
    Conflict,

    /// <summary>They deleted a vanilla event I still have (whole sources only)</summary>
    RemovedByThem,

    /// <summary>Both changed an event's body: their lines merged into mine (§3), with any overlaps as Lines conflicts</summary>
    Merged
}

/// <summary>The level a merge item works at</summary>
public enum EmevdMergeLevel
{
    /// <summary>A whole file only they have. Added by the editor (Add File), not by <see cref="EmevdMerge.Apply"/>.</summary>
    File,

    /// <summary>The file's own fields: linked files, string data (compression stays mine)</summary>
    Properties,

    /// <summary>A whole event (added, re-added over my deletion, removed, or added by both differently)</summary>
    Event,

    /// <summary>An event's rest behaviour</summary>
    Header,

    /// <summary>An event's instructions and parameters: whole (Changed, Conflict) or line by line (Merged)</summary>
    Body,

    /// <summary>A part of a Merged body both sides changed differently (a hunk), resolved Mine / Theirs</summary>
    Lines
}

/// <summary>The starting choice for conflicts</summary>
public enum EmevdMergeConflictMode
{
    KeepMine = 0,
    TakeTheirs = 1,
    AskEach = 2
}

/// <summary>A conflict's resolution</summary>
public enum EmevdMergeChoice
{
    Unresolved,
    Mine,
    Theirs,

    /// <summary>
    /// Both_Added only (D3): keep mine, and add theirs under <see cref="EmevdMergeItem.NewID"/>, their calls to it
    /// retargeted (§5)
    /// </summary>
    NewID
}

public record EmevdMergeOptions
{
    /// <summary>
    /// The source holds its files whole, so a vanilla event it lacks was deleted. False for partial sources, which
    /// never report removals.
    /// </summary>
    public bool SourceIsWhole { get; init; } = true;

    public EmevdMergeConflictMode ConflictMode { get; init; } = EmevdMergeConflictMode.KeepMine;

    /// <summary>Tick Removed-by-Them items by default. Never ticks one where I changed the event.</summary>
    public bool IncludeRemovals { get; init; } = false;

    /// <summary>Merge bodies both sides changed line by line (D1). Off, or without <see cref="Catalog"/>: whole-body conflicts.</summary>
    public bool MergeLines { get; init; } = true;

    /// <summary>The game's layouts: the line merge needs them to find skip counts, gotos and labels</summary>
    public EmevdCatalog Catalog { get; init; }

    /// <summary>
    /// The files calls fall back to after the calling file's own events, in order (EmevdBank.SharedEventFiles):
    /// for dependencies and new IDs (§4, §5)
    /// </summary>
    public IReadOnlyList<string> SharedFiles { get; init; } = new[] { "common_func", "common" };
}

/// <summary>Something that kept a file or event out of the merge (localization key suffix: EMEVD_Merge_Problem_{Code})</summary>
public record EmevdMergeProblem(string Code, string Subject, string Detail = null);

/// <summary>
/// A file as the merge sees it: its stored bytes, its parsed EMEVD, or both. A file with unsaved edits is given
/// parsed (a clone) and without bytes, as its stored bytes no longer say what it holds. A file whose bytes equal the
/// other side's is never parsed.
/// </summary>
public class EmevdMergeFile
{
    /// <summary>The file name without extensions (m10_00_00_00), or the regulation entry's name without extension</summary>
    public string Name { get; init; }

    /// <summary>The stored bytes (as read, compressed or not), or empty</summary>
    public ReadOnlyMemory<byte> Bytes { get; init; }

    /// <summary>The caller's own reference (an EmevdFileWrapper in the editor)</summary>
    public object Tag { get; init; }

    private EMEVD _emevd;
    private bool _readFailed;

    public EmevdMergeFile(EMEVD emevd = null)
    {
        _emevd = emevd;
    }

    /// <summary>The parsed file, read from the bytes the first time it is asked for. Null if it can't be read.</summary>
    public EMEVD Emevd
    {
        get
        {
            if (_emevd != null || _readFailed || Bytes.IsEmpty)
                return _emevd;

            try
            {
                _emevd = EMEVD.Read(Bytes.ToArray());
            }
            catch (Exception)
            {
                _readFailed = true;
            }

            return _emevd;
        }
    }

    public bool ReadFailed => Emevd == null;

    public bool HasBytes => !Bytes.IsEmpty;

    /// <summary>Whether both hold the same stored bytes (false when either has none)</summary>
    public bool SameBytes(EmevdMergeFile other) =>
        other != null && HasBytes && other.HasBytes && Bytes.Span.SequenceEqual(other.Bytes.Span);
}

/// <summary>
/// One change the merge would make. Vanilla / Mine / Theirs are the objects at this level: EMEVD (File,
/// Properties) or EMEVD.Event (the event levels); null where that side lacks it. Mine is what was analysed, for the
/// stale check.
/// </summary>
public class EmevdMergeItem
{
    public EmevdMergeLevel Level { get; init; }
    public EmevdMergeKind Kind { get; init; }

    public string FileName { get; init; }

    /// <summary>The event ID (event levels), else -1</summary>
    public long EventID { get; init; } = -1;

    public object Vanilla { get; init; }
    public object Mine { get; init; }
    public object Theirs { get; init; }

    /// <summary>Removed by Them: I changed the event they deleted, so it is never ticked by default</summary>
    public bool MineChanged { get; init; }

    /// <summary>An event they add: their earlier events' IDs, nearest first. It goes after the first one the file has.</summary>
    public IReadOnlyList<long> Preceding { get; init; } = Array.Empty<long>();

    /// <summary>Why it is a conflict (localization key suffix, e.g. "Both_Changed")</summary>
    public string Reason { get; init; }

    public bool Included { get; set; }

    /// <summary>Conflicts only</summary>
    public EmevdMergeChoice Choice { get; set; } = EmevdMergeChoice.Unresolved;

    /// <summary>Merged: the line merge, and its hunks' items (Lines level, in hunk order)</summary>
    public EmevdMergeLines LineMerge { get; init; }
    public List<EmevdMergeItem> HunkItems { get; } = new();

    /// <summary>Lines: the hunk's index in <see cref="LineMerge"/>, and the Merged item it belongs to</summary>
    public int HunkIndex { get; init; } = -1;
    public EmevdMergeItem Parent { get; init; }

    /// <summary>Things the result does that neither side did (e.g. Duplicate_Initialize:…), for the report</summary>
    public List<string> Warnings { get; } = new();

    /// <summary>A Merged item's body for the current hunk choices (an unticked or undecided hunk keeps mine); null with the reason if it can't be laid out</summary>
    public EMEVD.Event BuildMerged(out string failure, EmevdMergeRetarget retarget = null)
    {
        failure = "Not_Merged";
        return LineMerge?.Build(i =>
        {
            var h = HunkItems[i];
            return h.Included && h.Choice == EmevdMergeChoice.Theirs ? EmevdMergeChoice.Theirs : EmevdMergeChoice.Mine;
        }, out failure, retarget == null ? null : retarget.ApplyLine);
    }

    /// <summary>
    /// Both_Added: the ID theirs goes in under when <see cref="Choice"/> is NewID. Suggested by the analysis
    /// (<see cref="EmevdMergeLinks.SuggestNewIds"/>), editable; -1 when there is no free one
    /// </summary>
    public long NewID { get; set; } = -1;

    /// <summary>Whether Take as new ID applies (a Both_Added event)</summary>
    public bool CanTakeAsNewId => Level == EmevdMergeLevel.Event && Kind == EmevdMergeKind.Conflict && Reason == "Both_Added";

    /// <summary>
    /// Events only they added that their content here starts (Initialize Event), in this file or a shared one
    /// (§4); and the items that start this one. Set by <see cref="EmevdMergeLinks.Link"/>.
    /// </summary>
    public List<EmevdMergeItem> Needs { get; } = new();
    public List<EmevdMergeItem> NeededBy { get; } = new();

    /// <summary>Whether applying this item writes their side (else it is skipped or keeps mine)</summary>
    public bool TakesTheirs => Included && (Kind != EmevdMergeKind.Conflict || Choice is EmevdMergeChoice.Theirs or EmevdMergeChoice.NewID);

    public string Path => Level switch
    {
        EmevdMergeLevel.File => FileName,
        EmevdMergeLevel.Properties => $"{FileName} -> (properties)",
        EmevdMergeLevel.Event => $"{FileName} -> {EventID}",
        EmevdMergeLevel.Header => $"{FileName} -> {EventID} -> (rest behaviour)",
        EmevdMergeLevel.Lines => $"{FileName} -> {EventID} -> (lines, hunk {HunkIndex + 1})",
        _ => $"{FileName} -> {EventID} -> (body)"
    };

    public override string ToString() => $"{Kind} {Level} {Path}{(Reason != null ? $" ({Reason})" : "")}";
}

/// <summary>The merge plan for one file</summary>
public class EmevdMergeFilePlan
{
    public string FileName { get; init; }

    public EmevdMergeFile Vanilla { get; init; }
    public EmevdMergeFile Mine { get; init; }
    public EmevdMergeFile Theirs { get; init; }

    public List<EmevdMergeItem> Items { get; } = new();

    /// <summary>Events or the file left out of the merge, and why</summary>
    public List<EmevdMergeProblem> Problems { get; } = new();

    public int Count(EmevdMergeKind kind) => Items.Count(e => e.Kind == kind);

    public bool HasUnresolved => Items.Any(e =>
        e.Included && e.Kind == EmevdMergeKind.Conflict && e.Choice == EmevdMergeChoice.Unresolved);
}

/// <summary>Result of applying items to a file</summary>
public class EmevdMergeApplyResult
{
    public int Applied;

    /// <summary>Items whose target changed since the analysis, left alone</summary>
    public int Stale;

    public List<string> StaleItems { get; } = new();

    /// <summary>Merged bodies whose chosen hunks couldn't be laid out (mine kept), with the reason</summary>
    public int Failed;

    public List<string> FailedItems { get; } = new();

    /// <summary>What applying did (or, from Prepare, would do) to the file; null when nothing</summary>
    public EmevdMergeFileChange Change;

    public void Add(EmevdMergeApplyResult other)
    {
        Applied += other.Applied;
        Stale += other.Stale;
        StaleItems.AddRange(other.StaleItems);
        Failed += other.Failed;
        FailedItems.AddRange(other.FailedItems);
    }
}

/// <summary>
/// Three-way EMEVD merge: vanilla (V) / mine (M) / theirs (O) (Claude/Documentation/EMEVD Merge Plan.md §2.1).
/// Files match by name, events by ID. Per event: O = M or O = V: nothing (my edits kept). M = V: Changed (theirs).
/// Only O, not in V: Added. Both changed differently, both added differently, or I deleted and they changed:
/// Conflict. In V and M but not O (whole sources): Removed by Them. An event's rest behaviour and its body are
/// separate items, so those combine; P1 merges a body as a whole (P2 line by line).
///
/// No editor dependencies, so Claude/Tools/EmevdMergeSurvey and the Full Mod merge can run it.
/// </summary>
public static class EmevdMerge
{
    #region Plan

    /// <summary>
    /// The plan for one file. <paramref name="vanilla"/> is null when the game has no such file, <paramref name="mine"/>
    /// when the project has none (then theirs is a whole File item). Theirs must be given.
    /// </summary>
    public static EmevdMergeFilePlan Plan(string fileName, EmevdMergeFile vanilla, EmevdMergeFile mine,
        EmevdMergeFile theirs, EmevdMergeOptions options)
    {
        options ??= new EmevdMergeOptions();

        var plan = new EmevdMergeFilePlan { FileName = fileName, Vanilla = vanilla, Mine = mine, Theirs = theirs };

        // Byte checks first: an untouched file (the common case) is never parsed
        if (theirs.SameBytes(mine) || theirs.SameBytes(vanilla))
            return plan;

        if (theirs.ReadFailed)
        {
            plan.Problems.Add(new EmevdMergeProblem("Read_Failed", fileName));
            return plan;
        }

        if (mine == null)
        {
            if (vanilla == null)
            {
                plan.Items.Add(new EmevdMergeItem
                {
                    Level = EmevdMergeLevel.File,
                    Kind = EmevdMergeKind.Added,
                    FileName = fileName,
                    Theirs = theirs.Emevd,
                    Included = true
                });
            }
            else
            {
                plan.Problems.Add(new EmevdMergeProblem("Mine_Missing", fileName));
            }

            return plan;
        }

        if (mine.ReadFailed)
        {
            plan.Problems.Add(new EmevdMergeProblem("Read_Failed", fileName, "mine"));
            return plan;
        }

        var m = mine.Emevd;
        var o = theirs.Emevd;

        // A different layout (DS2's 32-bit vs SotFS's 64-bit, another game's file) isn't merged
        if (m.Format != o.Format)
        {
            plan.Problems.Add(new EmevdMergeProblem("Format_Mismatch", fileName, $"{m.Format} / {o.Format}"));
            return plan;
        }

        EMEVD v = null;
        if (vanilla != null)
        {
            v = vanilla.Emevd;

            if (v == null)
                plan.Problems.Add(new EmevdMergeProblem("Vanilla_Unreadable", fileName));
            else if (v.Format != m.Format)
            {
                plan.Problems.Add(new EmevdMergeProblem("Vanilla_Unreadable", fileName, $"{v.Format}"));
                v = null;
            }
        }

        PlanProperties(plan, v, m, o, options);
        PlanEvents(plan, v, m, o, options);

        return plan;
    }

    private static void PlanProperties(EmevdMergeFilePlan plan, EMEVD v, EMEVD m, EMEVD o, EmevdMergeOptions options)
    {
        if (EmevdCompare.SameProperties(o, m) || (v != null && EmevdCompare.SameProperties(o, v)))
            return;

        var mineChanged = v == null || !EmevdCompare.SameProperties(m, v);

        plan.Items.Add(MakeItem(EmevdMergeLevel.Properties, mineChanged ? EmevdMergeKind.Conflict : EmevdMergeKind.Changed,
            plan.FileName, -1, v, m, o, mineChanged ? (v == null ? "Both_Added" : "Both_Changed") : null, options));
    }

    private static void PlanEvents(EmevdMergeFilePlan plan, EMEVD v, EMEVD m, EMEVD o, EmevdMergeOptions options)
    {
        var vEvents = Index(v, plan, "vanilla");
        var mEvents = Index(m, plan, "mine");
        var oEvents = Index(o, plan, "theirs");

        // Their order first (so Added events know their predecessors), then mine-only events
        var theirOrder = o.Events.Select(e => e.ID).Where(oEvents.ContainsKey).Distinct().ToList();

        for (var i = 0; i < theirOrder.Count; i++)
        {
            var id = theirOrder[i];
            vEvents.TryGetValue(id, out var ve);
            mEvents.TryGetValue(id, out var me);
            var oe = oEvents[id];

            if (me == null)
            {
                if (ve == null)
                {
                    plan.Items.Add(MakeItem(EmevdMergeLevel.Event, EmevdMergeKind.Added, plan.FileName, id, null, null, oe,
                        null, options, Preceding(theirOrder, i)));
                }
                else if (!EmevdCompare.SameEvent(oe, ve))
                {
                    // I deleted it, they changed it
                    plan.Items.Add(MakeItem(EmevdMergeLevel.Event, EmevdMergeKind.Conflict, plan.FileName, id, ve, null, oe,
                        "Deleted_Changed", options, Preceding(theirOrder, i)));
                }

                continue;
            }

            if (EmevdCompare.SameEvent(oe, me))
                continue;

            if (ve == null)
            {
                // Preceding: where theirs goes if it's taken as a new ID
                plan.Items.Add(MakeItem(EmevdMergeLevel.Event, EmevdMergeKind.Conflict, plan.FileName, id, null, me, oe,
                    "Both_Added", options, Preceding(theirOrder, i)));
                continue;
            }

            // Rest behaviour
            if (oe.RestBehavior != me.RestBehavior && oe.RestBehavior != ve.RestBehavior)
            {
                var mineChanged = me.RestBehavior != ve.RestBehavior;
                plan.Items.Add(MakeItem(EmevdMergeLevel.Header, mineChanged ? EmevdMergeKind.Conflict : EmevdMergeKind.Changed,
                    plan.FileName, id, ve, me, oe, mineChanged ? "Both_Changed" : null, options));
            }

            // Body
            if (!EmevdCompare.SameBody(oe, me) && !EmevdCompare.SameBody(oe, ve))
            {
                var mineChanged = !EmevdCompare.SameBody(me, ve);

                if (!mineChanged)
                {
                    plan.Items.Add(MakeItem(EmevdMergeLevel.Body, EmevdMergeKind.Changed, plan.FileName, id, ve, me, oe, null, options));
                }
                else if (!options.MergeLines || options.Catalog == null)
                {
                    plan.Items.Add(MakeItem(EmevdMergeLevel.Body, EmevdMergeKind.Conflict, plan.FileName, id, ve, me, oe, "Both_Changed", options));
                }
                else
                {
                    PlanLines(plan, id, ve, me, oe, options);
                }
            }
        }

        // They deleted a vanilla event I still have
        if (!options.SourceIsWhole || v == null)
            return;

        foreach (var ve in v.Events)
        {
            if (oEvents.ContainsKey(ve.ID) || !vEvents.TryGetValue(ve.ID, out var vEvent) || vEvent != ve ||
                !mEvents.TryGetValue(ve.ID, out var me))
                continue;

            var mineChanged = !EmevdCompare.SameEvent(me, ve);

            plan.Items.Add(new EmevdMergeItem
            {
                Level = EmevdMergeLevel.Event,
                Kind = EmevdMergeKind.RemovedByThem,
                FileName = plan.FileName,
                EventID = ve.ID,
                Vanilla = ve,
                Mine = me,
                MineChanged = mineChanged,
                Included = options.IncludeRemovals && !mineChanged
            });
        }
    }

    /// <summary>
    /// Both changed the body: merged line by line (§3). Their lines all fitting in → one Merged item; overlapping
    /// changes → also a Lines conflict per hunk. When the lines can't be laid out (or the result is mine already),
    /// a whole-body conflict with the reason (or nothing).
    /// </summary>
    private static void PlanLines(EmevdMergeFilePlan plan, long id, EMEVD.Event ve, EMEVD.Event me, EMEVD.Event oe, EmevdMergeOptions options)
    {
        var lines = EmevdMergeLines.Merge(options.Catalog, ve, me, oe);

        if (lines.Failure != null)
        {
            plan.Items.Add(MakeItem(EmevdMergeLevel.Body, EmevdMergeKind.Conflict, plan.FileName, id, ve, me, oe, lines.Failure, options));
            return;
        }

        var merged = new EmevdMergeItem
        {
            Level = EmevdMergeLevel.Body,
            Kind = EmevdMergeKind.Merged,
            FileName = plan.FileName,
            EventID = id,
            Vanilla = ve,
            Mine = me,
            Theirs = oe,
            LineMerge = lines,
            Included = true
        };

        for (var i = 0; i < lines.Hunks.Count; i++)
        {
            var hunk = MakeItem(EmevdMergeLevel.Lines, EmevdMergeKind.Conflict, plan.FileName, id, ve, me, oe, "Both_Changed", options);
            var item = new EmevdMergeItem
            {
                Level = hunk.Level, Kind = hunk.Kind, FileName = hunk.FileName, EventID = id,
                Vanilla = ve, Mine = me, Theirs = oe, Reason = hunk.Reason, Included = true, Choice = hunk.Choice,
                HunkIndex = i, Parent = merged
            };
            merged.HunkItems.Add(item);
        }

        // Every change of theirs is in mine already: nothing to do
        if (lines.Hunks.Count == 0 && merged.BuildMerged(out _) is { } result && EmevdCompare.SameBody(result, me))
            return;

        merged.Warnings.AddRange(lines.Warnings);
        plan.Items.Add(merged);
        plan.Items.AddRange(merged.HunkItems);
    }

    private static IReadOnlyList<long> Preceding(List<long> order, int index)
    {
        var preceding = new List<long>(index);
        for (var j = index - 1; j >= 0; j--)
            preceding.Add(order[j]);
        return preceding;
    }

    private static EmevdMergeItem MakeItem(EmevdMergeLevel level, EmevdMergeKind kind, string fileName, long id,
        object v, object m, object o, string reason, EmevdMergeOptions options, IReadOnlyList<long> preceding = null)
    {
        return new EmevdMergeItem
        {
            Level = level,
            Kind = kind,
            FileName = fileName,
            EventID = id,
            Vanilla = v,
            Mine = m,
            Theirs = o,
            Reason = reason,
            Preceding = preceding ?? Array.Empty<long>(),
            Included = true,
            Choice = kind != EmevdMergeKind.Conflict ? EmevdMergeChoice.Unresolved : options.ConflictMode switch
            {
                EmevdMergeConflictMode.KeepMine => EmevdMergeChoice.Mine,
                EmevdMergeConflictMode.TakeTheirs => EmevdMergeChoice.Theirs,
                _ => EmevdMergeChoice.Unresolved
            }
        };
    }

    /// <summary>
    /// A file's events by ID. An ID held twice is left out of the merge (Duplicate_Event): which copy the game runs
    /// isn't something the merge can tell.
    /// </summary>
    private static Dictionary<long, EMEVD.Event> Index(EMEVD file, EmevdMergeFilePlan plan, string side)
    {
        var index = new Dictionary<long, EMEVD.Event>();
        if (file == null)
            return index;

        var duplicates = new HashSet<long>();

        foreach (var ev in file.Events)
        {
            if (!index.TryAdd(ev.ID, ev))
                duplicates.Add(ev.ID);
        }

        foreach (var id in duplicates)
        {
            index.Remove(id);
            plan.Problems.Add(new EmevdMergeProblem("Duplicate_Event", $"{plan.FileName} -> {id}", side));
        }

        return index;
    }

    #endregion

    #region Apply

    /// <summary>
    /// Applies the plan's ticked items to <paramref name="target"/> (mine, or a copy of it): <see cref="Prepare"/>,
    /// then <see cref="EmevdMergeFileChange.Do"/>. The result's Change undoes it.
    /// </summary>
    public static EmevdMergeApplyResult Apply(EMEVD target, IEnumerable<EmevdMergeItem> items, EmevdMergeRetarget retarget = null)
    {
        var result = Prepare(target, items, retarget);
        result.Change?.Do();
        return result;
    }

    /// <summary>
    /// Works out what the plan's ticked items do to <paramref name="target"/> without changing it: a
    /// <see cref="EmevdMergeFileChange"/> that swaps in a new event list, new instruction / parameter lists and rest
    /// behaviours, and new file properties, keeping the old ones for undo (old objects are never changed, so undo is
    /// exact). Every item's stale check runs first: the target's event (or properties) must still equal the analysed
    /// Mine. Their objects are copied in, so a plan can be applied more than once. File items are left to the caller.
    /// Order: properties, removals, headers and bodies, whole-event conflicts, then additions.
    /// <paramref name="retarget"/> (from <see cref="EmevdMergeLinks.RetargetFor"/>): their calls to events taken as a
    /// new ID are pointed at the new ID, in everything of theirs that goes in (§5); mine's lines keep the old ID.
    /// </summary>
    public static EmevdMergeApplyResult Prepare(EMEVD target, IEnumerable<EmevdMergeItem> items, EmevdMergeRetarget retarget = null)
    {
        var result = new EmevdMergeApplyResult();
        var work = new List<EmevdMergeItem>();

        foreach (var item in items)
        {
            // Hunks are applied through their Merged item
            if (!item.Included || item.Level is EmevdMergeLevel.File or EmevdMergeLevel.Lines)
                continue;

            var applies = item.Kind == EmevdMergeKind.RemovedByThem || item.TakesTheirs;
            if (!applies)
                continue;

            if (!StillMine(target, item))
            {
                result.Stale++;
                result.StaleItems.Add(item.Path);
                continue;
            }

            work.Add(item);
        }

        var change = new EmevdMergeFileChange(target);
        var events = change.NewEvents;

        foreach (var item in work.Where(e => e.Level == EmevdMergeLevel.Properties))
        {
            var o = (EMEVD)item.Theirs;
            change.SetProperties(o.LinkedFileOffsets.ToList(), (byte[])(o.StringData ?? Array.Empty<byte>()).Clone());
            result.Applied++;
        }

        foreach (var item in work.Where(e => e.Kind == EmevdMergeKind.RemovedByThem))
        {
            var ev = events.FirstOrDefault(e => e.ID == item.EventID);
            if (ev != null)
                events.Remove(ev);
            result.Applied++;
        }

        foreach (var item in work.Where(e => e.Level is EmevdMergeLevel.Header or EmevdMergeLevel.Body))
        {
            var ev = events.First(e => e.ID == item.EventID);
            var o = (EMEVD.Event)item.Theirs;
            var edit = change.EditOf(ev);

            if (item.Level == EmevdMergeLevel.Header)
            {
                edit.NewRest = o.RestBehavior;
            }
            else if (item.Kind == EmevdMergeKind.Merged)
            {
                var body = item.BuildMerged(out var why, retarget);
                if (body == null)
                {
                    result.Failed++;
                    result.FailedItems.Add($"{item.Path}: {why}");
                    continue;
                }

                edit.NewInstructions = body.Instructions;
                edit.NewParameters = body.Parameters;
            }
            else
            {
                var copy = EmevdCompare.Clone(o);
                retarget?.Apply(copy);
                edit.NewInstructions = copy.Instructions;
                edit.NewParameters = copy.Parameters;
                edit.NewEmptyParametersOffset = copy.EmptyParametersOffset;
            }

            result.Applied++;
        }

        // Whole events taken over mine (Both_Added) or over my deletion (Deleted_Changed)
        foreach (var item in work.Where(e => e.Level == EmevdMergeLevel.Event && e.Kind == EmevdMergeKind.Conflict))
        {
            var copy = EmevdCompare.Clone((EMEVD.Event)item.Theirs);
            retarget?.Apply(copy);

            if (item.Choice == EmevdMergeChoice.NewID)
            {
                // Mine stays; theirs goes in under the new ID, after mine's event of the old one
                copy.ID = item.NewID;
                Insert(events, copy, new[] { item.EventID }.Concat(item.Preceding).ToList());
                result.Applied++;
                continue;
            }

            var existing = events.FindIndex(e => e.ID == item.EventID);

            if (existing >= 0)
                events[existing] = copy;
            else
                Insert(events, copy, item.Preceding);

            result.Applied++;
        }

        // Additions, in their order, so each one's predecessors are already in
        foreach (var item in work.Where(e => e.Level == EmevdMergeLevel.Event && e.Kind == EmevdMergeKind.Added))
        {
            var copy = EmevdCompare.Clone((EMEVD.Event)item.Theirs);
            retarget?.Apply(copy);
            Insert(events, copy, item.Preceding);
            result.Applied++;
        }

        result.Change = result.Applied > 0 ? change : null;
        return result;
    }

    /// <summary>Whether the target still holds what the item was analysed against</summary>
    private static bool StillMine(EMEVD target, EmevdMergeItem item)
    {
        if (item.Level == EmevdMergeLevel.Properties)
            return item.Mine is EMEVD m && EmevdCompare.SameProperties(target, m);

        var ev = Find(target, item.EventID);

        // Take as new ID: mine as analysed, and the new ID still free
        if (item.Choice == EmevdMergeChoice.NewID && item.CanTakeAsNewId)
            return item.NewID >= 0 && Find(target, item.NewID) == null && ev != null && item.Mine is EMEVD.Event m2 && EmevdCompare.SameEvent(ev, m2);

        if (item.Mine is not EMEVD.Event mine)
            return ev == null;

        return ev != null && item.Level switch
        {
            EmevdMergeLevel.Header => ev.RestBehavior == mine.RestBehavior,
            EmevdMergeLevel.Body => EmevdCompare.SameBody(ev, mine),
            _ => EmevdCompare.SameEvent(ev, mine)
        };
    }

    /// <summary>
    /// After the first of <paramref name="preceding"/> the list has; at the start when they put it first (no
    /// preceding events), else at the end
    /// </summary>
    public static void Insert(List<EMEVD.Event> events, EMEVD.Event ev, IReadOnlyList<long> preceding)
    {
        if (preceding.Count == 0)
        {
            events.Insert(0, ev);
            return;
        }

        foreach (var id in preceding)
        {
            var index = events.FindIndex(e => e.ID == id);
            if (index >= 0)
            {
                events.Insert(index + 1, ev);
                return;
            }
        }

        events.Add(ev);
    }

    private static EMEVD.Event Find(EMEVD file, long id) => file.Events.FirstOrDefault(e => e.ID == id);
    #endregion
}
