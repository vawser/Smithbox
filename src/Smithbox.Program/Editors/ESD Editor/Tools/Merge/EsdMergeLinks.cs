using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// What a merge's items depend on, new IDs for entry machines, and the talk-list slot fix
/// (Claude/Documentation/ESD Merge Plan.md §3.3, §4, §5). No editor dependencies.
/// </summary>
public static class EsdMergeLinks
{
    #region Dependencies (§4)

    /// <summary>
    /// Links each item that takes their content to the states and machines only they added that it goes to or calls
    /// (in the ids those go in under). Sets <see cref="EsdMergeItem.Needs"/> and <see cref="EsdMergeItem.NeededBy"/>.
    /// A Merged state counts their whole state (some of its parts may not be taken: the safe side).
    /// </summary>
    public static void Link(EsdMergePlan plan)
    {
        foreach (var item in plan.Items)
        {
            item.Needs.Clear();
            item.NeededBy.Clear();
        }

        var addedStates = plan.Items
            .Where(i => i is { Level: EsdMergeLevel.State, Kind: EsdMergeKind.Added })
            .GroupBy(i => (i.MachineID, i.TargetStateID))
            .ToDictionary(g => g.Key, g => g.First());
        var addedMachines = plan.Items
            .Where(i => i is { Level: EsdMergeLevel.Machine, Kind: EsdMergeKind.Added })
            .GroupBy(i => i.TargetMachineID)
            .ToDictionary(g => g.Key, g => g.First());

        if (addedStates.Count == 0 && addedMachines.Count == 0)
            return;

        foreach (var item in plan.Items)
        {
            if (item.Kind == EsdMergeKind.RemovedByThem || item.Level is EsdMergeLevel.Esd or EsdMergeLevel.Properties or EsdMergeLevel.Lists)
                continue;

            var needs = new HashSet<EsdMergeItem>();
            var map = item.Map ?? new EsdIdMap();

            if (item.Level == EsdMergeLevel.State && item.Theirs is ESD.State os)
            {
                var states = map.StatesOf(item.MachineID);
                foreach (var t in EsdCompare.Targets(os))
                {
                    var id = states.TryGetValue(t, out var n) ? n : t;
                    if (addedStates.TryGetValue((item.MachineID, id), out var dep) && dep != item)
                        needs.Add(dep);
                }
                foreach (var c in EsdCompare.Calls(os))
                    if (addedMachines.TryGetValue(map.Machine(c), out var dep))
                        needs.Add(dep);
            }
            else if (item.Level == EsdMergeLevel.Machine && item.Theirs is Dictionary<long, ESD.State> om)
            {
                foreach (var s in om.Values)
                    foreach (var c in EsdCompare.Calls(s))
                        if (addedMachines.TryGetValue(map.Machine(c), out var dep) && dep != item)
                            needs.Add(dep);
            }

            foreach (var dep in needs)
            {
                item.Needs.Add(dep);
                dep.NeededBy.Add(item);
            }
        }
    }

    /// <summary>Ticks an item and, transitively, the added states and machines it needs</summary>
    public static void Include(EsdMergeItem item)
    {
        var stack = new Stack<EsdMergeItem>();
        stack.Push(item);
        var seen = new HashSet<EsdMergeItem>();
        while (stack.Count > 0)
        {
            var i = stack.Pop();
            if (!seen.Add(i))
                continue;
            i.Included = true;
            foreach (var dep in i.Needs)
                stack.Push(dep);
        }
    }

    /// <summary>Taken items whose needed states or machines stay out: "item needs dep" lines, for the report</summary>
    public static List<string> MissingDependencies(IEnumerable<EsdMergeItem> items) =>
        items.Where(i => i.TakesTheirs)
            .SelectMany(i => i.Needs.Where(d => !d.TakesTheirs).Select(d => $"{i.Path} needs {d.Path}"))
            .ToList();

    #endregion

    #region New IDs for entry machines (§5)

    /// <summary>Whether a both-added machine can go in under a new id: an entry machine ≥ 1000 that nothing of theirs calls</summary>
    public static bool CanTakeAsNewId(EsdMergeItem item, ESD theirs) =>
        item is { Level: EsdMergeLevel.Machine, Kind: EsdMergeKind.Conflict, Reason: "Both_Added" } &&
        !EsdLayout.IsSubMachine(item.MachineID) && item.MachineID >= 1000 &&
        !theirs.StateGroups.Values.SelectMany(m => m.Values).Any(s => EsdCompare.Calls(s).Contains(item.MachineID));

    /// <summary>Suggests a free id for each item that can take a new id (one past the highest entry machine anyone has)</summary>
    public static void SuggestNewIds(EsdMergePlan plan)
    {
        foreach (var item in plan.Items.Where(i => i.CanTakeAsNewId))
        {
            var id = Math.Max(1000, UsedEntryIds(plan).DefaultIfEmpty(0).Max() + 1);
            item.NewID = IsNewIdFree(plan, item, id) ? id : -1;
        }
    }

    /// <summary>Whether an id is free for <paramref name="item"/>: an entry machine id ≥ 1000 no side and no other item uses</summary>
    public static bool IsNewIdFree(EsdMergePlan plan, EsdMergeItem item, long id) =>
        id >= 1000 && id < EsdLayout.SubMachineTop - EsdLayout.SubMachineRange &&
        !Machines(plan).Contains(id) &&
        !plan.Items.Any(i => i != item && i.Level == EsdMergeLevel.Machine && (i.TargetMachineID == id || (i.Choice == EsdMergeChoice.NewID && i.NewID == id)));

    private static IEnumerable<long> UsedEntryIds(EsdMergePlan plan) =>
        Machines(plan).Concat(plan.Items.Where(i => i.NewID >= 0).Select(i => i.NewID)).Where(k => !EsdLayout.IsSubMachine(k));

    private static IEnumerable<long> Machines(EsdMergePlan plan) =>
        new[] { plan.Vanilla?.Esd, plan.Mine?.Esd, plan.Theirs?.Esd }.Where(e => e != null).SelectMany(e => e.StateGroups.Keys);

    #endregion

    #region Talk-list slot fix (§3.3, D5)

    /// <summary>
    /// A merged state with theirs' talk-list entries moved off slots mine also uses: each of theirs (an
    /// AddTalkListData… command that isn't mine's object) on a slot used more than once gets the next free slot, and
    /// their tests <c>GetTalkListEntryResult() == old</c> in this state are rewritten to match. Mine's commands and
    /// conditions are never touched; theirs' rewritten parts are new objects. Returns the state unchanged when
    /// there is nothing to move or no catalogue.
    /// </summary>
    public static ESD.State FixTalkListSlots(ESD.State built, ESD.State mine, EsdKindCatalog cat)
    {
        if (cat == null || mine == null)
            return built;

        var resultFn = cat.Functions.Values.FirstOrDefault(f => f.Name == "GetTalkListEntryResult")?.Id;

        var mineCommands = new HashSet<ESD.CommandCall>(mine.EntryCommands.Concat(mine.WhileCommands).Concat(mine.ExitCommands), ReferenceEqualityComparer.Instance);
        var mineConditions = new HashSet<ESD.Condition>(ReferenceEqualityComparer.Instance);
        var stack = new Stack<ESD.Condition>(mine.Conditions);
        while (stack.Count > 0)
        {
            var c = stack.Pop();
            if (!mineConditions.Add(c))
                continue;
            foreach (var s in c.Subconditions)
                stack.Push(s);
        }

        var slots = new List<(List<ESD.CommandCall> List, int Index, int Arg, long Slot)>();
        foreach (var list in new[] { built.EntryCommands, built.WhileCommands, built.ExitCommands })
        {
            for (var i = 0; i < list.Count; i++)
            {
                var c = list[i];
                if (TalkSlotArg(c, cat) is int arg && EsdExpr.Decode(c.Arguments[arg]) is { } node && EsdExpr.Constant(node) is long slot)
                    slots.Add((list, i, arg, slot));
            }
        }

        var used = slots.Select(s => s.Slot).ToHashSet();
        var renumber = new Dictionary<long, long>();
        var next = used.DefaultIfEmpty(-1).Max() + 1;

        foreach (var group in slots.GroupBy(s => s.Slot).Where(g => g.Count() > 1))
        {
            foreach (var (list, index, arg, slot) in group.Where(s => !mineCommands.Contains(s.List[s.Index])))
            {
                // Mine keeps the slot; each of theirs on it moves (one old slot maps to one new slot per state)
                if (!renumber.TryGetValue(slot, out var to))
                {
                    if (!group.Any(s => mineCommands.Contains(s.List[s.Index])))
                    {
                        // Only theirs use it twice: their own choice, leave it
                        continue;
                    }
                    renumber[slot] = to = next++;
                }

                var copy = EsdEdits.CloneCommand(list[index]);
                copy.Arguments[arg] = EsdExpr.Encode(EsdExprNode.Integer(to));
                list[index] = copy;
            }
        }

        if (renumber.Count == 0 || resultFn is not int fn)
            return built;

        for (var i = 0; i < built.Conditions.Count; i++)
            built.Conditions[i] = Rewrite(built.Conditions[i], mineConditions, renumber, fn);

        return built;
    }

    /// <summary>The slot arg's index of a talk-list entry command, or null</summary>
    private static int? TalkSlotArg(ESD.CommandCall c, EsdKindCatalog cat)
    {
        if (EsdLayout.KindOf(c) != EsdCommandKind.Game || cat.Command(c.CommandBank, c.CommandID) is not { } def ||
            def.Name == null || !def.Name.StartsWith("AddTalkListData", StringComparison.Ordinal))
            return null;
        var arg = def.Args.FindIndex(a => a.Name == "slot");
        return arg >= 0 && arg < c.Arguments.Count ? arg : null;
    }

    /// <summary>A condition of theirs with its slot tests rewritten (a new object if anything changed); mine's are left alone</summary>
    private static ESD.Condition Rewrite(ESD.Condition c, HashSet<ESD.Condition> mine, Dictionary<long, long> renumber, int fn)
    {
        if (mine.Contains(c))
            return c;

        var evaluator = RewriteTests(c.Evaluator, renumber, fn);
        var subs = c.Subconditions.Select(s => Rewrite(s, mine, renumber, fn)).ToList();

        if (ReferenceEquals(evaluator, c.Evaluator) && subs.Zip(c.Subconditions).All(p => ReferenceEquals(p.First, p.Second)))
            return c;

        var copy = new ESD.Condition { TargetState = c.TargetState, Evaluator = evaluator };
        copy.PassCommands.AddRange(c.PassCommands);
        copy.Subconditions.AddRange(subs);
        return copy;
    }

    /// <summary>The expression with each <c>GetTalkListEntryResult() == old</c> (either side) made <c>== new</c>; the same array when none</summary>
    private static byte[] RewriteTests(byte[] code, Dictionary<long, long> renumber, int fn)
    {
        var root = EsdExpr.Decode(code);
        if (root == null)
            return code;

        var result = code;
        foreach (var (node, path) in EsdEdits.Literals(root).ToList())
        {
            if (node.Kind != EsdExprKind.Int || !renumber.TryGetValue(node.IntValue, out var to) || path.Count == 0)
                continue;

            var parent = EsdEdits.At(root, path.Take(path.Count - 1).ToList());
            if (parent is not { Kind: EsdExprKind.Binary, Op: 0x94 })
                continue;

            var other = EsdExpr.Strip(parent.Children[1 - path[^1]]);
            if (other is not { Kind: EsdExprKind.Call } || other.FunctionId != fn || other.CallArgCount != 0)
                continue;

            result = EsdEdits.SetLiteral(result, path, intValue: to) ?? result;
        }

        return result;
    }

    #endregion
}
