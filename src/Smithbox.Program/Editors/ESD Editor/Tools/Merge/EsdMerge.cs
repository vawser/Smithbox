using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.EsdEditor;

/// <summary>What a merge item does (Claude/Documentation/ESD Merge Plan.md §2.1)</summary>
public enum EsdMergeKind
{
    /// <summary>Only they have it: add theirs (possibly under a new id, §5)</summary>
    Added,

    /// <summary>Only they changed it: take theirs</summary>
    Changed,

    /// <summary>Both changed it differently, both added it differently (where it can't be renumbered), or I deleted it and they changed it</summary>
    Conflict,

    /// <summary>They deleted a vanilla machine or state I still have (whole sources only)</summary>
    RemovedByThem,

    /// <summary>Both changed a state: their changes merged into mine list by list (§3), overlaps as Lists conflicts</summary>
    Merged
}

/// <summary>The level a merge item works at</summary>
public enum EsdMergeLevel
{
    /// <summary>A whole ESD only they have. Added by the caller (into the binder, or as a file), not by <see cref="EsdMerge.Apply"/>.</summary>
    Esd,

    /// <summary>The file's own fields (DarkSoulsCount, Name, Unk70–7C)</summary>
    Properties,

    /// <summary>A whole machine (added, re-added over my deletion, removed, or added by both differently)</summary>
    Machine,

    /// <summary>A whole state of a machine all three have, or its lists merged (Merged)</summary>
    State,

    /// <summary>A part of a Merged state both sides changed differently (a hunk), resolved Mine / Theirs</summary>
    Lists
}

public enum EsdMergeConflictMode
{
    KeepMine = 0,
    TakeTheirs = 1,
    AskEach = 2
}

public enum EsdMergeChoice
{
    Unresolved,
    Mine,
    Theirs,

    /// <summary>
    /// A both-added entry machine (§5): keep mine, and add theirs under <see cref="EsdMergeItem.NewID"/>
    /// (<see cref="EsdMergeItem.CanTakeAsNewId"/>)
    /// </summary>
    NewID
}

public record EsdMergeOptions
{
    /// <summary>The source holds its ESDs whole, so a vanilla machine or state it lacks was deleted</summary>
    public bool SourceIsWhole { get; init; } = true;

    public EsdMergeConflictMode ConflictMode { get; init; } = EsdMergeConflictMode.KeepMine;

    /// <summary>Tick Removed-by-Them items by default. Never ticks one where I changed it.</summary>
    public bool IncludeRemovals { get; init; } = false;

    /// <summary>Merge states both sides changed list by list (D1). Off: whole-state conflicts.</summary>
    public bool MergeLists { get; init; } = true;

    /// <summary>The ESD kind's catalogue, for the guard's arg counts and the talk-list warning (optional)</summary>
    public EsdKindCatalog Catalog { get; init; }
}

/// <summary>Something that kept an ESD or machine out of the merge (localization key suffix: ESD_Merge_Problem_{Code})</summary>
public record EsdMergeProblem(string Code, string Subject, string Detail = null);

/// <summary>
/// An ESD as the merge sees it: its bytes (a binder entry's, or a loose file's as stored), its parsed ESD, or both.
/// One with unsaved edits is given parsed (a clone) without bytes. One whose bytes equal the other side's is never
/// parsed. <see cref="Reader"/> reads the bytes (DES: through EsdDlseConvert).
/// </summary>
public class EsdMergeEsd
{
    /// <summary>The ESD's name without extension (t100000, c0000)</summary>
    public string Name { get; init; }

    public ReadOnlyMemory<byte> Bytes { get; init; }

    /// <summary>The caller's own reference (an EsdFileWrapper in the editor)</summary>
    public object Tag { get; init; }

    public Func<byte[], ESD> Reader { get; init; } = ReadAny;

    /// <summary>An fSSL ESD, or a DES DLSE one through the converter (as EsdFileWrapper.Read does)</summary>
    public static ESD ReadAny(byte[] data)
    {
        Memory<byte> raw = DCX.Is(data) ? DCX.Decompress(data) : data;
        if (raw.Length >= 4 && raw.Span[..4].SequenceEqual("DLSE"u8))
            return EsdDlseConvert.ToEsd(ESDDLSE.Read(data), out _);
        return ESD.Read(data);
    }

    private ESD _esd;
    private bool _readFailed;

    public EsdMergeEsd(ESD esd = null)
    {
        _esd = esd;
    }

    public ESD Esd
    {
        get
        {
            if (_esd != null || _readFailed || Bytes.IsEmpty)
                return _esd;

            try
            {
                _esd = Reader(Bytes.ToArray());
            }
            catch (Exception)
            {
                _readFailed = true;
            }

            return _esd;
        }
    }

    public bool ReadFailed => Esd == null;

    public bool HasBytes => !Bytes.IsEmpty;

    public bool SameBytes(EsdMergeEsd other) =>
        other != null && HasBytes && other.HasBytes && Bytes.Span.SequenceEqual(other.Bytes.Span);
}

/// <summary>
/// One change the merge would make. Vanilla / Mine / Theirs are the objects at this level: ESD (Esd, Properties),
/// a machine's state dictionary (Machine) or ESD.State (State); null where that side lacks it. Mine is what was
/// analysed, for the stale check. Ids are theirs; <see cref="NewMachineID"/> / <see cref="NewStateID"/> are set when
/// theirs is renumbered (§5) and is what goes in.
/// </summary>
public class EsdMergeItem
{
    public EsdMergeLevel Level { get; init; }
    public EsdMergeKind Kind { get; init; }

    public string EsdName { get; init; }

    /// <summary>The machine id (Machine, State levels), else -1</summary>
    public long MachineID { get; init; } = -1;

    /// <summary>The state id (State level), else -1</summary>
    public long StateID { get; init; } = -1;

    /// <summary>Their machine renumbered: the id it goes in under, else -1</summary>
    public long NewMachineID { get; init; } = -1;

    /// <summary>Their state renumbered: the id it goes in under, else -1</summary>
    public long NewStateID { get; init; } = -1;

    public long TargetMachineID => NewMachineID >= 0 ? NewMachineID : MachineID;
    public long TargetStateID => NewStateID >= 0 ? NewStateID : StateID;

    public bool Renumbered => NewMachineID >= 0 || NewStateID >= 0;

    public object Vanilla { get; init; }
    public object Mine { get; init; }
    public object Theirs { get; init; }

    /// <summary>Removed by Them: I changed what they deleted, so it is never ticked by default</summary>
    public bool MineChanged { get; init; }

    /// <summary>Their earlier keys at this level (in the ids they go in under), nearest first. It goes after the first one present.</summary>
    public IReadOnlyList<long> Preceding { get; init; } = Array.Empty<long>();

    /// <summary>Why it is a conflict (localization key suffix, e.g. "Both_Changed")</summary>
    public string Reason { get; init; }

    /// <summary>The plan's renumbering, applied to their content as it goes in</summary>
    public EsdIdMap Map { get; init; }

    public bool Included { get; set; }

    public EsdMergeChoice Choice { get; set; } = EsdMergeChoice.Unresolved;

    public List<string> Warnings { get; } = new();

    /// <summary>Merged: the list merge, and its hunks' items (Lists level, in hunk order)</summary>
    public EsdMergeLists Lists { get; init; }
    public List<EsdMergeItem> HunkItems { get; } = new();

    /// <summary>Lists: the hunk's index, and the Merged item it belongs to</summary>
    public int HunkIndex { get; init; } = -1;
    public EsdMergeItem Parent { get; init; }

    /// <summary>A Merged item's state for the current hunk choices (an unticked or undecided hunk keeps mine)</summary>
    public ESD.State BuildMerged(EsdTheirsCopier copier = null) =>
        Lists?.Build(i => HunkItems[i] is { Included: true, Choice: EsdMergeChoice.Theirs }, copier ?? new EsdTheirsCopier(Map));

    public bool TakesTheirs => Included && (Kind != EsdMergeKind.Conflict || Choice is EsdMergeChoice.Theirs or EsdMergeChoice.NewID);

    /// <summary>
    /// The added states and machines of theirs that this item's content goes to or calls, and the items that need
    /// this one (§4). Set by <see cref="EsdMergeLinks.Link"/>.
    /// </summary>
    public List<EsdMergeItem> Needs { get; } = new();
    public List<EsdMergeItem> NeededBy { get; } = new();

    /// <summary>Whether Take as new ID applies: a both-added entry machine ≥ 1000 nothing of theirs calls (§5)</summary>
    public bool CanTakeAsNewId { get; set; }

    /// <summary>The id theirs goes in under when <see cref="Choice"/> is NewID (suggested, editable); -1 when none is free</summary>
    public long NewID { get; set; } = -1;

    /// <summary>Merged: move theirs' talk-list entries off slots mine uses, their slot tests with them (D5; opt-in)</summary>
    public bool FixTalkListSlots { get; set; }

    /// <summary>The ESD kind's catalogue (Merged items: for the talk-list fix)</summary>
    public EsdKindCatalog Catalog { get; init; }

    /// <summary>A Merged state for the current choices, with the talk-list fix when it's on</summary>
    public ESD.State BuildResult(EsdTheirsCopier copier = null)
    {
        var built = BuildMerged(copier);
        return built != null && FixTalkListSlots ? EsdMergeLinks.FixTalkListSlots(built, Mine as ESD.State, Catalog) : built;
    }

    public string Path => Level switch
    {
        EsdMergeLevel.Esd => EsdName,
        EsdMergeLevel.Properties => $"{EsdName} -> (properties)",
        EsdMergeLevel.Machine => $"{EsdName} -> {EsdLayout.MachineLabel(MachineID)}{(NewMachineID >= 0 ? $" (as {EsdLayout.MachineLabel(NewMachineID)})" : "")}",
        EsdMergeLevel.Lists => $"{EsdName} -> {EsdLayout.MachineLabel(MachineID)} -> {StateID} -> ({Parent?.Lists?.Hunks[HunkIndex].Where}, hunk {HunkIndex + 1})",
        _ => $"{EsdName} -> {EsdLayout.MachineLabel(MachineID)} -> {StateID}{(NewStateID >= 0 ? $" (as {NewStateID})" : "")}"
    };

    public override string ToString() => $"{Kind} {Level} {Path}{(Reason != null ? $" ({Reason})" : "")}";
}

/// <summary>The merge plan for one ESD</summary>
public class EsdMergePlan
{
    public string EsdName { get; init; }

    public EsdMergeEsd Vanilla { get; init; }
    public EsdMergeEsd Mine { get; init; }
    public EsdMergeEsd Theirs { get; init; }

    public List<EsdMergeItem> Items { get; } = new();

    public List<EsdMergeProblem> Problems { get; } = new();

    /// <summary>Their sub-machines and states renumbered (§5)</summary>
    public EsdIdMap Map { get; } = new();

    public int Count(EsdMergeKind kind) => Items.Count(e => e.Kind == kind);

    public bool HasUnresolved => Items.Any(e =>
        e.Included && e.Kind == EsdMergeKind.Conflict && e.Choice == EsdMergeChoice.Unresolved);
}

public class EsdMergeApplyResult
{
    public int Applied;

    /// <summary>Items whose target changed since the analysis, left alone</summary>
    public int Stale;

    public List<string> StaleItems { get; } = new();

    /// <summary>Items that couldn't go in (e.g. a removal of a state something still goes to), with the reason</summary>
    public int Failed;

    public List<string> FailedItems { get; } = new();

    /// <summary>What applying did (or, from Prepare, would do); null when nothing</summary>
    public EsdMergeChange Change;

    public void Add(EsdMergeApplyResult other)
    {
        Applied += other.Applied;
        Stale += other.Stale;
        StaleItems.AddRange(other.StaleItems);
        Failed += other.Failed;
        FailedItems.AddRange(other.FailedItems);
    }
}

/// <summary>
/// Three-way ESD merge: vanilla (V) / mine (M) / theirs (O) (Claude/Documentation/ESD Merge Plan.md §2). ESDs match
/// by name, machines by id, states by id within a machine. Per machine and state: O = M or O = V: nothing. M = V:
/// Changed. Only O: Added. Both changed differently, or I deleted and they changed: Conflict. In V and M but not O
/// (whole sources): Removed by Them. States and sub-machines both sides added under one id with different content
/// are renumbered on their side (§5, D3), their targets and calls rewritten; entry machines both added differently
/// are a Both_Added conflict. P1 merges a state as a whole (P2 merges its lists).
///
/// No editor dependencies, so Claude/Tools/EsdMergeSurvey and the Full Mod merge can run it.
/// </summary>
public static class EsdMerge
{
    #region Plan

    public static EsdMergePlan Plan(string name, EsdMergeEsd vanilla, EsdMergeEsd mine, EsdMergeEsd theirs, EsdMergeOptions options)
    {
        options ??= new EsdMergeOptions();

        var plan = new EsdMergePlan { EsdName = name, Vanilla = vanilla, Mine = mine, Theirs = theirs };

        // An untouched ESD (the common case) is never parsed
        if (theirs.SameBytes(mine) || theirs.SameBytes(vanilla))
            return plan;

        if (theirs.ReadFailed)
        {
            plan.Problems.Add(new EsdMergeProblem("Read_Failed", name));
            return plan;
        }

        if (mine == null)
        {
            if (vanilla == null)
                plan.Items.Add(new EsdMergeItem { Level = EsdMergeLevel.Esd, Kind = EsdMergeKind.Added, EsdName = name, Theirs = theirs.Esd, Included = true });
            else
                plan.Problems.Add(new EsdMergeProblem("Mine_Missing", name));
            return plan;
        }

        if (mine.ReadFailed)
        {
            plan.Problems.Add(new EsdMergeProblem("Read_Failed", name, "mine"));
            return plan;
        }

        var m = mine.Esd;
        var o = theirs.Esd;

        if (m.LongFormat != o.LongFormat)
        {
            plan.Problems.Add(new EsdMergeProblem("Format_Mismatch", name, $"{(m.LongFormat ? 64 : 32)} / {(o.LongFormat ? 64 : 32)}"));
            return plan;
        }

        ESD v = null;
        if (vanilla != null)
        {
            v = vanilla.Esd;
            if (v == null)
                plan.Problems.Add(new EsdMergeProblem("Vanilla_Unreadable", name));
            else if (v.LongFormat != m.LongFormat)
            {
                plan.Problems.Add(new EsdMergeProblem("Vanilla_Unreadable", name, "format"));
                v = null;
            }
        }

        if (!EsdCompare.SameProperties(o, m) && (v == null || !EsdCompare.SameProperties(o, v)))
        {
            var mineChanged = v == null || !EsdCompare.SameProperties(m, v);
            plan.Items.Add(MakeItem(plan, EsdMergeLevel.Properties, mineChanged ? EsdMergeKind.Conflict : EsdMergeKind.Changed,
                -1, -1, v, m, o, mineChanged ? (v == null ? "Both_Added" : "Both_Changed") : null, options));
        }

        RenumberMachines(plan, v, m, o);
        PlanMachines(plan, v, m, o, options);

        // Dependencies (§4) and new ids for both-added entry machines (§5)
        foreach (var item in plan.Items)
            item.CanTakeAsNewId = EsdMergeLinks.CanTakeAsNewId(item, o);
        EsdMergeLinks.Link(plan);
        EsdMergeLinks.SuggestNewIds(plan);

        return plan;
    }

    /// <summary>
    /// Sub-machines both added under one id with different content: theirs gets the next free x&lt;n&gt; (D3). Repeated
    /// until stable, since a renumbered call can make two otherwise equal machines differ. Not without vanilla: then
    /// an id both have may be one edited, not two added.
    /// </summary>
    private static void RenumberMachines(EsdMergePlan plan, ESD v, ESD m, ESD o)
    {
        if (v == null)
            return;

        var candidates = o.StateGroups.Keys
            .Where(id => EsdLayout.IsSubMachine(id) && !v.StateGroups.ContainsKey(id) && m.StateGroups.ContainsKey(id))
            .ToList();
        if (candidates.Count == 0)
            return;

        var used = v.StateGroups.Keys.Concat(m.StateGroups.Keys).Concat(o.StateGroups.Keys)
            .Where(EsdLayout.IsSubMachine).Select(k => EsdLayout.SubMachineTop - k).DefaultIfEmpty(-1).Max();
        var next = used + 1;

        bool changed;
        do
        {
            changed = false;
            foreach (var id in candidates)
            {
                if (plan.Map.Machines.ContainsKey(id) || EsdCompare.SameMachine(m.StateGroups[id], o.StateGroups[id], plan.Map, id))
                    continue;
                if (next >= EsdLayout.SubMachineRange)
                    return; // full: left as a Both_Added conflict
                plan.Map.Machines[id] = EsdLayout.SubMachineTop - next++;
                changed = true;
            }
        } while (changed);
    }

    /// <summary>States both added under one id with different content: theirs gets the next free id of the machine (D3)</summary>
    private static void RenumberStates(EsdMergePlan plan, long mid, Dictionary<long, ESD.State> v, Dictionary<long, ESD.State> m, Dictionary<long, ESD.State> o)
    {
        var candidates = o.Keys.Where(id => !v.ContainsKey(id) && m.ContainsKey(id)).ToList();
        if (candidates.Count == 0)
            return;

        var next = v.Keys.Concat(m.Keys).Concat(o.Keys).Max() + 1;
        var states = plan.Map.StatesFor(mid);

        bool changed;
        do
        {
            changed = false;
            foreach (var id in candidates)
            {
                if (states.ContainsKey(id) || EsdCompare.SameState(m[id], o[id], plan.Map, mid))
                    continue;
                states[id] = next++;
                changed = true;
            }
        } while (changed);
    }

    private static void PlanMachines(EsdMergePlan plan, ESD v, ESD m, ESD o, EsdMergeOptions options)
    {
        var vg = v?.StateGroups ?? new Dictionary<long, Dictionary<long, ESD.State>>();
        var mg = m.StateGroups;
        var order = o.StateGroups.Keys.ToList();

        for (var i = 0; i < order.Count; i++)
        {
            var id = order[i];
            var om = o.StateGroups[id];
            vg.TryGetValue(id, out var vm);
            mg.TryGetValue(id, out var mm);
            var preceding = Preceding(order, i, plan.Map.Machine);

            if (plan.Map.Machines.TryGetValue(id, out var newId))
            {
                plan.Items.Add(MakeItem(plan, EsdMergeLevel.Machine, EsdMergeKind.Added, id, -1, null, null, om, null, options,
                    preceding, newMachine: newId));
                continue;
            }

            if (mm == null)
            {
                if (vm == null)
                    plan.Items.Add(MakeItem(plan, EsdMergeLevel.Machine, EsdMergeKind.Added, id, -1, null, null, om, null, options, preceding));
                else if (!EsdCompare.SameMachine(vm, om, plan.Map, id))
                    plan.Items.Add(MakeItem(plan, EsdMergeLevel.Machine, EsdMergeKind.Conflict, id, -1, vm, null, om, "Deleted_Changed", options, preceding));
                continue;
            }

            if (EsdCompare.SameMachine(mm, om, plan.Map, id))
                continue;

            if (vm == null && v != null)
            {
                // Both added it (an entry machine, or a sub-machine with no free id left)
                plan.Items.Add(MakeItem(plan, EsdMergeLevel.Machine, EsdMergeKind.Conflict, id, -1, null, mm, om, "Both_Added", options, preceding));
                continue;
            }

            if (vm != null && EsdCompare.SameMachine(vm, om, plan.Map, id))
                continue;

            RenumberStates(plan, id, vm ?? new Dictionary<long, ESD.State>(), mm, om);
            PlanStates(plan, id, vm, mm, om, v, m, o, options);
        }

        if (!options.SourceIsWhole || v == null)
            return;

        foreach (var (id, vm) in vg)
        {
            if (o.StateGroups.ContainsKey(id) || !mg.TryGetValue(id, out var mm))
                continue;

            var mineChanged = !EsdCompare.SameMachine(mm, vm);
            plan.Items.Add(new EsdMergeItem
            {
                Level = EsdMergeLevel.Machine, Kind = EsdMergeKind.RemovedByThem, EsdName = plan.EsdName, MachineID = id,
                Vanilla = vm, Mine = mm, MineChanged = mineChanged, Included = options.IncludeRemovals && !mineChanged, Map = plan.Map
            });
        }
    }

    /// <summary>
    /// A machine all sides have (or mine and theirs, with no vanilla), state by state. Without vanilla a state both
    /// have that differs is a Both_Added conflict (never renumbered).
    /// </summary>
    private static void PlanStates(EsdMergePlan plan, long mid, Dictionary<long, ESD.State> v, Dictionary<long, ESD.State> m,
        Dictionary<long, ESD.State> o, ESD ve, ESD me, ESD oe, EsdMergeOptions options)
    {
        EsdMergeLists.GuardContext guard = null;
        var map = plan.Map;
        var states = map.StatesOf(mid);
        var order = o.Keys.ToList();

        for (var i = 0; i < order.Count; i++)
        {
            var id = order[i];
            var os = o[id];
            ESD.State vs = null;
            v?.TryGetValue(id, out vs);
            m.TryGetValue(id, out var ms);
            var preceding = Preceding(order, i, k => states.TryGetValue(k, out var n) ? n : k);

            if (states.TryGetValue(id, out var newId))
            {
                plan.Items.Add(MakeItem(plan, EsdMergeLevel.State, EsdMergeKind.Added, mid, id, null, ms, os, null, options,
                    preceding, newState: newId));
                continue;
            }

            if (ms == null)
            {
                if (vs == null)
                    plan.Items.Add(MakeItem(plan, EsdMergeLevel.State, EsdMergeKind.Added, mid, id, null, null, os, null, options, preceding));
                else if (!EsdCompare.SameState(vs, os, map, mid))
                    plan.Items.Add(MakeItem(plan, EsdMergeLevel.State, EsdMergeKind.Conflict, mid, id, vs, null, os, "Deleted_Changed", options, preceding));
                continue;
            }

            if (EsdCompare.SameState(ms, os, map, mid) || (vs != null && EsdCompare.SameState(vs, os, map, mid)))
                continue;

            if (vs == null)
            {
                plan.Items.Add(MakeItem(plan, EsdMergeLevel.State, EsdMergeKind.Conflict, mid, id, null, ms, os, "Both_Added", options, preceding));
                continue;
            }

            var mineChanged = !EsdCompare.SameState(ms, vs);
            if (mineChanged && options.MergeLists)
            {
                guard ??= Guard(plan, mid, v, m, o, ve, me, oe, options);
                PlanLists(plan, mid, id, vs, ms, os, options, preceding, guard);
                continue;
            }

            plan.Items.Add(MakeItem(plan, EsdMergeLevel.State, mineChanged ? EsdMergeKind.Conflict : EsdMergeKind.Changed,
                mid, id, vs, ms, os, mineChanged ? "Both_Changed" : null, options, preceding));
        }

        if (!options.SourceIsWhole || v == null)
            return;

        foreach (var (id, vs) in v)
        {
            if (o.ContainsKey(id) || !m.TryGetValue(id, out var ms))
                continue;

            var mineChanged = !EsdCompare.SameState(ms, vs);
            plan.Items.Add(new EsdMergeItem
            {
                Level = EsdMergeLevel.State, Kind = EsdMergeKind.RemovedByThem, EsdName = plan.EsdName, MachineID = mid, StateID = id,
                Vanilla = vs, Mine = ms, MineChanged = mineChanged, Included = options.IncludeRemovals && !mineChanged, Map = map
            });
        }
    }

    /// <summary>
    /// What the merged machine can reach, for the list merge's guard: mine's states and machines, plus theirs that
    /// will go in (only theirs, or renumbered), under the ids they go in under
    /// </summary>
    private static EsdMergeLists.GuardContext Guard(EsdMergePlan plan, long mid, Dictionary<long, ESD.State> v, Dictionary<long, ESD.State> m,
        Dictionary<long, ESD.State> o, ESD ve, ESD me, ESD oe, EsdMergeOptions options)
    {
        var map = plan.Map;
        var states = map.StatesOf(mid);
        var mergedStates = new HashSet<long>(m.Keys);
        foreach (var k in o.Keys)
            if (states.TryGetValue(k, out var n))
                mergedStates.Add(n);
            else if (!m.ContainsKey(k) && (v == null || !v.ContainsKey(k)))
                mergedStates.Add(k);

        var mergedMachines = new HashSet<long>(me.StateGroups.Keys);
        foreach (var k in oe.StateGroups.Keys)
            if (map.Machines.TryGetValue(k, out var n))
                mergedMachines.Add(n);
            else if (!me.StateGroups.ContainsKey(k) && (ve == null || !ve.StateGroups.ContainsKey(k)))
                mergedMachines.Add(k);

        return new EsdMergeLists.GuardContext(
            mergedStates.Contains, mergedMachines.Contains,
            v ?? new Dictionary<long, ESD.State>(), m, o,
            k => ve?.StateGroups.ContainsKey(k) ?? false, me.StateGroups.ContainsKey, oe.StateGroups.ContainsKey,
            options.Catalog);
    }

    /// <summary>
    /// Both changed a state: merged list by list (§3). One Merged item, and a Lists conflict per hunk; when the lists
    /// can't be merged (the guard), a whole-state conflict with the reason; nothing when the result is mine already.
    /// </summary>
    private static void PlanLists(EsdMergePlan plan, long mid, long id, ESD.State vs, ESD.State ms, ESD.State os,
        EsdMergeOptions options, IReadOnlyList<long> preceding, EsdMergeLists.GuardContext guard)
    {
        var lists = EsdMergeLists.Merge(id, vs, ms, os, plan.Map, mid, guard);

        if (lists.Failure != null)
        {
            plan.Items.Add(MakeItem(plan, EsdMergeLevel.State, EsdMergeKind.Conflict, mid, id, vs, ms, os, lists.Failure, options, preceding));
            return;
        }

        var merged = new EsdMergeItem
        {
            Level = EsdMergeLevel.State, Kind = EsdMergeKind.Merged, EsdName = plan.EsdName, MachineID = mid, StateID = id,
            Vanilla = vs, Mine = ms, Theirs = os, Lists = lists, Preceding = preceding, Map = plan.Map, Included = true,
            Catalog = options.Catalog
        };

        for (var i = 0; i < lists.Hunks.Count; i++)
        {
            var proto = MakeItem(plan, EsdMergeLevel.Lists, EsdMergeKind.Conflict, mid, id, vs, ms, os, "Both_Changed", options);
            merged.HunkItems.Add(new EsdMergeItem
            {
                Level = EsdMergeLevel.Lists, Kind = EsdMergeKind.Conflict, EsdName = plan.EsdName, MachineID = mid, StateID = id,
                Vanilla = vs, Mine = ms, Theirs = os, Reason = "Both_Changed", Map = plan.Map, Included = true,
                Choice = proto.Choice, HunkIndex = i, Parent = merged
            });
        }

        // Every change of theirs is in mine already
        if (lists.Hunks.Count == 0 && EsdCompare.SameState(merged.BuildMerged(), ms))
            return;

        merged.Warnings.AddRange(lists.Warnings);
        plan.Items.Add(merged);
        plan.Items.AddRange(merged.HunkItems);
    }

    private static IReadOnlyList<long> Preceding(List<long> order, int index, Func<long, long> map)
    {
        var preceding = new List<long>(index);
        for (var j = index - 1; j >= 0; j--)
            preceding.Add(map(order[j]));
        return preceding;
    }

    private static EsdMergeItem MakeItem(EsdMergePlan plan, EsdMergeLevel level, EsdMergeKind kind, long machine, long state,
        object v, object m, object o, string reason, EsdMergeOptions options, IReadOnlyList<long> preceding = null,
        long newMachine = -1, long newState = -1)
    {
        return new EsdMergeItem
        {
            Level = level,
            Kind = kind,
            EsdName = plan.EsdName,
            MachineID = machine,
            StateID = state,
            NewMachineID = newMachine,
            NewStateID = newState,
            Vanilla = v,
            Mine = m,
            Theirs = o,
            Reason = reason,
            Preceding = preceding ?? Array.Empty<long>(),
            Map = plan.Map,
            Included = true,
            Choice = kind != EsdMergeKind.Conflict ? EsdMergeChoice.Unresolved : options.ConflictMode switch
            {
                EsdMergeConflictMode.KeepMine => EsdMergeChoice.Mine,
                EsdMergeConflictMode.TakeTheirs => EsdMergeChoice.Theirs,
                _ => EsdMergeChoice.Unresolved
            }
        };
    }

    #endregion

    #region Apply

    /// <summary><see cref="Prepare"/>, then <see cref="EsdMergeChange.Do"/>. The result's Change undoes it.</summary>
    public static EsdMergeApplyResult Apply(ESD target, IEnumerable<EsdMergeItem> items)
    {
        var result = Prepare(target, items);
        result.Change?.Do();
        return result;
    }

    /// <summary>
    /// Works out what the ticked items do to <paramref name="target"/> (mine, or a copy of it) without changing it.
    /// Every item's stale check runs first (the target must still hold what was analysed as Mine). Their content is
    /// copied in, renumbered through the plan's map, so a plan can be applied more than once. Esd items are left to
    /// the caller. Order: properties, states, machines, then removals, which are skipped (Failed) while anything left
    /// still goes to the state or calls the machine.
    /// </summary>
    public static EsdMergeApplyResult Prepare(ESD target, IEnumerable<EsdMergeItem> items)
    {
        var result = new EsdMergeApplyResult();
        var work = new List<EsdMergeItem>();

        foreach (var item in items)
        {
            // Hunks go in through their Merged item
            if (!item.Included || item.Level is EsdMergeLevel.Esd or EsdMergeLevel.Lists)
                continue;
            if (item.Kind != EsdMergeKind.RemovedByThem && !item.TakesTheirs)
                continue;

            if (!StillMine(target, item))
            {
                result.Stale++;
                result.StaleItems.Add(item.Path);
                continue;
            }

            work.Add(item);
        }

        var change = new EsdMergeChange(target);

        // One copier per plan map, so their shared conditions stay shared across the states taken
        var copiers = new Dictionary<EsdIdMap, EsdTheirsCopier>(ReferenceEqualityComparer.Instance);
        EsdTheirsCopier Copier(EsdIdMap map)
        {
            map ??= new EsdIdMap();
            if (!copiers.TryGetValue(map, out var c))
                copiers[map] = c = new EsdTheirsCopier(map);
            return c;
        }

        foreach (var item in work.Where(e => e.Level == EsdMergeLevel.Properties))
        {
            change.SetHeader((ESD)item.Theirs);
            result.Applied++;
        }

        // States: replaced where they are, re-added or added after their preceding state
        foreach (var item in work.Where(e => e.Level == EsdMergeLevel.State && e.Kind != EsdMergeKind.RemovedByThem))
        {
            var copier = Copier(item.Map);
            var copy = item.Kind == EsdMergeKind.Merged
                ? item.BuildResult(copier)
                : copier.State((ESD.State)item.Theirs, item.MachineID);
            change.SetState(item.MachineID, item.TargetStateID, copy, item.Preceding);
            result.Applied++;
        }

        foreach (var item in work.Where(e => e.Level == EsdMergeLevel.Machine && e.Kind != EsdMergeKind.RemovedByThem))
        {
            var copy = Copier(item.Map).Machine((Dictionary<long, ESD.State>)item.Theirs, item.MachineID);
            if (item.Choice == EsdMergeChoice.NewID && item.CanTakeAsNewId)
            {
                // Mine stays; theirs goes in under the new id, after mine's machine of the old one
                change.SetMachine(item.NewID, copy, new[] { item.MachineID }.Concat(item.Preceding).ToList());
                result.Applied++;
                continue;
            }
            change.SetMachine(item.TargetMachineID, copy, item.Preceding);
            result.Applied++;
        }

        // Removals last, so what they'd leave dangling is known
        foreach (var group in work.Where(e => e.Level == EsdMergeLevel.State && e.Kind == EsdMergeKind.RemovedByThem).GroupBy(e => e.MachineID))
        {
            // A removal something kept still goes to is skipped, which keeps what it goes to too; repeated until
            // stable. Removed states going to each other all go.
            var removed = group.ToDictionary(e => e.StateID);
            var states = change.MachineStates(group.Key).ToList();
            bool blocked;
            do
            {
                blocked = false;
                foreach (var (sid, item) in removed.ToList())
                {
                    if (!states.Any(s => !removed.ContainsKey(s.Key) && EsdCompare.Targets(s.Value).Contains(sid)))
                        continue;
                    removed.Remove(sid);
                    result.Failed++;
                    result.FailedItems.Add($"{item.Path}: Still_Targeted");
                    blocked = true;
                }
            } while (blocked);

            foreach (var sid in removed.Keys)
            {
                change.RemoveState(group.Key, sid);
                result.Applied++;
            }
        }

        foreach (var item in work.Where(e => e.Level == EsdMergeLevel.Machine && e.Kind == EsdMergeKind.RemovedByThem))
        {
            var called = change.MachineIds.Where(id => id != item.MachineID)
                .Any(id => change.MachineStates(id).Any(s => EsdCompare.Calls(s.Value).Contains(item.MachineID)));
            if (called)
            {
                result.Failed++;
                result.FailedItems.Add($"{item.Path}: Still_Called");
                continue;
            }

            change.RemoveMachine(item.MachineID);
            result.Applied++;
        }

        if (result.Applied > 0)
        {
            change.Finish();
            result.Change = change;
        }

        return result;
    }

    /// <summary>Whether the target still holds what the item was analysed against</summary>
    private static bool StillMine(ESD target, EsdMergeItem item)
    {
        if (item.Level == EsdMergeLevel.Properties)
            return item.Mine is ESD me && EsdCompare.SameProperties(target, me);

        target.StateGroups.TryGetValue(item.Level == EsdMergeLevel.Machine ? item.TargetMachineID : item.MachineID, out var machine);

        if (item.Level == EsdMergeLevel.Machine)
        {
            // Take as new id: mine's machine as analysed, and the new id still free
            if (item.Choice == EsdMergeChoice.NewID && item.CanTakeAsNewId)
                return item.NewID >= 0 && !target.StateGroups.ContainsKey(item.NewID) &&
                       machine != null && item.Mine is Dictionary<long, ESD.State> m2 && EsdCompare.SameMachine(machine, m2);

            if (item.Mine is not Dictionary<long, ESD.State> mm)
                return machine == null;
            return machine != null && EsdCompare.SameMachine(machine, mm);
        }

        if (machine == null)
            return false;

        machine.TryGetValue(item.TargetStateID, out var state);

        // A renumbered state goes in under a new id: that id must still be free (mine's state of the old id stays)
        if (item.NewStateID >= 0)
            return state == null;

        if (item.Mine is not ESD.State ms)
            return state == null;
        return state != null && EsdCompare.SameState(state, ms);
    }

    #endregion
}
