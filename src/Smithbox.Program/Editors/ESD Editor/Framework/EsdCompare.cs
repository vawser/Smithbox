using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// Ids of theirs renumbered by a merge (Claude/Documentation/ESD Merge Plan.md §5): sub-machines file-wide, states
/// per machine (keyed by their machine id). Applied to theirs only, when comparing and when copying their content in.
/// </summary>
public sealed class EsdIdMap
{
    public Dictionary<long, long> Machines { get; } = new();

    /// <summary>Their machine id → (their state id → new state id)</summary>
    public Dictionary<long, Dictionary<long, long>> States { get; } = new();

    public long Machine(long id) => Machines.TryGetValue(id, out var n) ? n : id;

    /// <summary>The map for states of their machine <paramref name="machine"/> (empty when none renumbered)</summary>
    public IReadOnlyDictionary<long, long> StatesOf(long machine) =>
        States.TryGetValue(machine, out var m) ? m : Empty;

    public Dictionary<long, long> StatesFor(long machine)
    {
        if (!States.TryGetValue(machine, out var m))
            States[machine] = m = new();
        return m;
    }

    public bool IsEmpty => Machines.Count == 0 && States.All(s => s.Value.Count == 0);

    private static readonly Dictionary<long, long> Empty = new();
}

/// <summary>
/// Value comparison and copies of ESD content for the merge. Equality is by value and ignores condition sharing (a
/// shared and an unshared copy of equal conditions are equal). The overloads with a map read the second side's state
/// targets and machine calls through it (theirs, renumbered). Pure: compiled into Claude/Tools/EsdMergeSurvey too.
/// </summary>
public static class EsdCompare
{
    private static readonly IReadOnlyDictionary<long, long> NoStates = new Dictionary<long, long>();

    /// <summary>The file's own fields (the writer's EndAlignment / Padding aren't content)</summary>
    public static bool SameProperties(ESD a, ESD b) =>
        a.LongFormat == b.LongFormat && a.DarkSoulsCount == b.DarkSoulsCount && a.Name == b.Name &&
        a.Unk70 == b.Unk70 && a.Unk74 == b.Unk74 && a.Unk78 == b.Unk78 && a.Unk7C == b.Unk7C;

    public static bool SameBytes(byte[] a, byte[] b) =>
        (a ?? Array.Empty<byte>()).AsSpan().SequenceEqual(b ?? Array.Empty<byte>());

    public static bool SameCommand(ESD.CommandCall a, ESD.CommandCall b, EsdIdMap map = null)
    {
        if (a.CommandBank != b.CommandBank || a.Arguments.Count != b.Arguments.Count)
            return false;

        var bid = map != null && EsdLayout.KindOf(b) == EsdCommandKind.CallMachine ? map.Machine(b.CommandID) : b.CommandID;
        if (a.CommandID != bid)
            return false;

        for (var i = 0; i < a.Arguments.Count; i++)
            if (!SameBytes(a.Arguments[i], b.Arguments[i]))
                return false;

        return true;
    }

    public static bool SameCommands(List<ESD.CommandCall> a, List<ESD.CommandCall> b, EsdIdMap map = null)
    {
        if (a.Count != b.Count)
            return false;
        for (var i = 0; i < a.Count; i++)
            if (!SameCommand(a[i], b[i], map))
                return false;
        return true;
    }

    public static bool SameCondition(ESD.Condition a, ESD.Condition b, EsdIdMap map = null, IReadOnlyDictionary<long, long> states = null)
    {
        if (ReferenceEquals(a, b) && map == null && states == null)
            return true;

        var bt = b.TargetState is long t && states != null && states.TryGetValue(t, out var n) ? n : b.TargetState;

        return a.TargetState == bt && SameBytes(a.Evaluator, b.Evaluator) &&
               SameCommands(a.PassCommands, b.PassCommands, map) &&
               SameConditions(a.Subconditions, b.Subconditions, map, states);
    }

    public static bool SameConditions(List<ESD.Condition> a, List<ESD.Condition> b, EsdIdMap map = null, IReadOnlyDictionary<long, long> states = null)
    {
        if (a.Count != b.Count)
            return false;
        for (var i = 0; i < a.Count; i++)
            if (!SameCondition(a[i], b[i], map, states))
                return false;
        return true;
    }

    /// <summary>
    /// Whether two states hold the same. With <paramref name="map"/> and <paramref name="machine"/>, b's targets go
    /// through the renumbering of its machine and its calls through the sub-machine renumbering.
    /// </summary>
    public static bool SameState(ESD.State a, ESD.State b, EsdIdMap map = null, long machine = 0)
    {
        if (ReferenceEquals(a, b) && map == null)
            return true;

        var states = map?.StatesOf(machine);
        return SameCommands(a.EntryCommands, b.EntryCommands, map) &&
               SameCommands(a.WhileCommands, b.WhileCommands, map) &&
               SameCommands(a.ExitCommands, b.ExitCommands, map) &&
               SameConditions(a.Conditions, b.Conditions, map, states);
    }

    /// <summary>Same state ids holding the same states (order is not compared: it changes only the bytes)</summary>
    public static bool SameMachine(Dictionary<long, ESD.State> a, Dictionary<long, ESD.State> b, EsdIdMap map = null, long machine = 0)
    {
        if (ReferenceEquals(a, b) && map == null)
            return true;
        if (a.Count != b.Count)
            return false;

        var states = map?.StatesOf(machine) ?? NoStates;

        foreach (var (id, bs) in b)
        {
            var aid = states.TryGetValue(id, out var n) ? n : id;
            if (!a.TryGetValue(aid, out var s) || !SameState(s, bs, map, machine))
                return false;
        }

        return true;
    }

    public static bool SameEsd(ESD a, ESD b)
    {
        if (!SameProperties(a, b) || a.StateGroups.Count != b.StateGroups.Count)
            return false;
        foreach (var (id, m) in b.StateGroups)
            if (!a.StateGroups.TryGetValue(id, out var am) || !SameMachine(am, m))
                return false;
        return true;
    }

    #region Copies

    /// <summary>
    /// A deep copy of theirs' state with its targets and machine calls renumbered (<paramref name="map"/> may be
    /// null). Shares nothing with the original; conditions shared inside the state stay shared in the copy.
    /// </summary>
    public static ESD.State CloneState(ESD.State s, EsdIdMap map = null, long machine = 0)
    {
        var copy = EsdEdits.CloneState(s);
        if (map != null && !map.IsEmpty)
            Renumber(copy, map, map.StatesOf(machine));
        return copy;
    }

    /// <summary>A copy of a whole machine (state order kept), renumbered as <see cref="CloneState"/></summary>
    public static Dictionary<long, ESD.State> CloneMachine(Dictionary<long, ESD.State> m, EsdIdMap map = null, long machine = 0)
    {
        var copy = new Dictionary<long, ESD.State>(m.Count);
        var states = map?.StatesOf(machine) ?? NoStates;
        foreach (var (id, s) in m)
            copy[states.TryGetValue(id, out var n) ? n : id] = CloneState(s, map, machine);
        return copy;
    }

    /// <summary>A deep copy of a whole file; conditions shared anywhere in it stay shared in the copy</summary>
    public static ESD CloneEsd(ESD esd)
    {
        var map = new Dictionary<ESD.Condition, ESD.Condition>(ReferenceEqualityComparer.Instance);
        var copy = new ESD(esd.LongFormat, esd.DarkSoulsCount)
        {
            Name = esd.Name,
            Unk70 = esd.Unk70, Unk74 = esd.Unk74, Unk78 = esd.Unk78, Unk7C = esd.Unk7C,
            EndAlignment = esd.EndAlignment,
            Padding = esd.Padding == null ? null : (byte[])esd.Padding.Clone(),
            StateGroups = new()
        };

        foreach (var (mid, m) in esd.StateGroups)
        {
            var cm = new Dictionary<long, ESD.State>(m.Count);
            foreach (var (sid, s) in m)
            {
                var cs = new ESD.State();
                cs.EntryCommands.AddRange(s.EntryCommands.Select(EsdEdits.CloneCommand));
                cs.WhileCommands.AddRange(s.WhileCommands.Select(EsdEdits.CloneCommand));
                cs.ExitCommands.AddRange(s.ExitCommands.Select(EsdEdits.CloneCommand));
                foreach (var c in s.Conditions)
                    cs.Conditions.Add(CloneShared(c, map));
                cm[sid] = cs;
            }
            copy.StateGroups[mid] = cm;
        }

        return copy;
    }

    private static ESD.Condition CloneShared(ESD.Condition c, Dictionary<ESD.Condition, ESD.Condition> map)
    {
        if (map.TryGetValue(c, out var done))
            return done;

        var copy = new ESD.Condition { TargetState = c.TargetState, Evaluator = EsdEdits.Copy(c.Evaluator) };
        map[c] = copy;
        copy.PassCommands.AddRange(c.PassCommands.Select(EsdEdits.CloneCommand));
        foreach (var s in c.Subconditions)
            copy.Subconditions.Add(CloneShared(s, map));
        return copy;
    }

    /// <summary>Rewrites a copy's targets and machine calls in place (each shared condition once)</summary>
    private static void Renumber(ESD.State s, EsdIdMap map, IReadOnlyDictionary<long, long> states)
    {
        void Commands(List<ESD.CommandCall> list)
        {
            foreach (var c in list)
                if (EsdLayout.KindOf(c) == EsdCommandKind.CallMachine)
                    c.CommandID = (int)map.Machine(c.CommandID);
        }

        Commands(s.EntryCommands);
        Commands(s.WhileCommands);
        Commands(s.ExitCommands);

        var seen = new HashSet<ESD.Condition>(ReferenceEqualityComparer.Instance);
        var stack = new Stack<ESD.Condition>(s.Conditions);
        while (stack.Count > 0)
        {
            var c = stack.Pop();
            if (!seen.Add(c))
                continue;
            if (c.TargetState is long t && states.TryGetValue(t, out var n))
                c.TargetState = n;
            Commands(c.PassCommands);
            foreach (var sub in c.Subconditions)
                stack.Push(sub);
        }
    }

    #endregion

    #region References

    /// <summary>The slot arg of each talk-list entry a state adds (commands the catalogue names AddTalkListData…, arg "slot")</summary>
    public static IEnumerable<long> TalkListSlots(ESD.State s, EsdKindCatalog cat)
    {
        if (cat == null)
            yield break;

        foreach (var c in s.EntryCommands.Concat(s.WhileCommands).Concat(s.ExitCommands))
        {
            if (EsdLayout.KindOf(c) != EsdCommandKind.Game || cat.Command(c.CommandBank, c.CommandID) is not { } def ||
                def.Name == null || !def.Name.StartsWith("AddTalkListData", StringComparison.Ordinal))
                continue;
            var slot = def.Args.FindIndex(a => a.Name == "slot");
            if (slot < 0 || slot >= c.Arguments.Count)
                continue;
            if (EsdExpr.Decode(c.Arguments[slot]) is { } node && EsdExpr.Constant(node) is long value)
                yield return value;
        }
    }

    /// <summary>Every state id a state's conditions go to</summary>
    public static IEnumerable<long> Targets(ESD.State s)
    {
        var seen = new HashSet<ESD.Condition>(ReferenceEqualityComparer.Instance);
        var stack = new Stack<ESD.Condition>(s.Conditions);
        while (stack.Count > 0)
        {
            var c = stack.Pop();
            if (!seen.Add(c))
                continue;
            if (c.TargetState is long t)
                yield return t;
            foreach (var sub in c.Subconditions)
                stack.Push(sub);
        }
    }

    /// <summary>Every machine a state calls (bank 6), in its commands and its conditions' pass commands</summary>
    public static IEnumerable<long> Calls(ESD.State s)
    {
        foreach (var c in s.EntryCommands.Concat(s.WhileCommands).Concat(s.ExitCommands))
            if (EsdLayout.KindOf(c) == EsdCommandKind.CallMachine)
                yield return c.CommandID;

        var seen = new HashSet<ESD.Condition>(ReferenceEqualityComparer.Instance);
        var stack = new Stack<ESD.Condition>(s.Conditions);
        while (stack.Count > 0)
        {
            var c = stack.Pop();
            if (!seen.Add(c))
                continue;
            foreach (var p in c.PassCommands)
                if (EsdLayout.KindOf(p) == EsdCommandKind.CallMachine)
                    yield return p.CommandID;
            foreach (var sub in c.Subconditions)
                stack.Push(sub);
        }
    }

    #endregion
}

/// <summary>
/// Copies of their content for one merge apply, renumbered through the plan's map. A condition of theirs shared by
/// several of their states is copied once per machine, so it stays shared in the result; merged conditions built from
/// the same (mine, theirs) pair with the same result are shared too (Claude/Documentation/ESD Merge Plan.md §3.2).
/// </summary>
public sealed class EsdTheirsCopier
{
    private readonly EsdIdMap Map;
    private readonly Dictionary<(long, ESD.Condition), ESD.Condition> Copies = new(new PairComparer());
    private readonly Dictionary<(ESD.Condition, ESD.Condition), List<ESD.Condition>> Merged = new(new MergedComparer());

    public EsdTheirsCopier(EsdIdMap map)
    {
        Map = map ?? new EsdIdMap();
    }

    public ESD.CommandCall Command(ESD.CommandCall c)
    {
        var copy = EsdEdits.CloneCommand(c);
        if (EsdLayout.KindOf(copy) == EsdCommandKind.CallMachine)
            copy.CommandID = (int)Map.Machine(copy.CommandID);
        return copy;
    }

    public ESD.Condition Condition(ESD.Condition c, long machine)
    {
        if (Copies.TryGetValue((machine, c), out var done))
            return done;

        var states = Map.StatesOf(machine);
        var copy = new ESD.Condition
        {
            TargetState = c.TargetState is long t && states.TryGetValue(t, out var n) ? n : c.TargetState,
            Evaluator = EsdEdits.Copy(c.Evaluator)
        };
        Copies[(machine, c)] = copy;
        copy.PassCommands.AddRange(c.PassCommands.Select(Command));
        foreach (var s in c.Subconditions)
            copy.Subconditions.Add(Condition(s, machine));
        return copy;
    }

    public ESD.State State(ESD.State s, long machine)
    {
        var copy = new ESD.State();
        copy.EntryCommands.AddRange(s.EntryCommands.Select(Command));
        copy.WhileCommands.AddRange(s.WhileCommands.Select(Command));
        copy.ExitCommands.AddRange(s.ExitCommands.Select(Command));
        foreach (var c in s.Conditions)
            copy.Conditions.Add(Condition(c, machine));
        return copy;
    }

    /// <summary>A whole machine of theirs; <paramref name="machine"/> is its id on their side</summary>
    public Dictionary<long, ESD.State> Machine(Dictionary<long, ESD.State> m, long machine)
    {
        var states = Map.StatesOf(machine);
        var copy = new Dictionary<long, ESD.State>(m.Count);
        foreach (var (id, s) in m)
            copy[states.TryGetValue(id, out var n) ? n : id] = State(s, machine);
        return copy;
    }

    /// <summary>An equal merged condition built before from the same pair, else <paramref name="built"/> (kept for later ones)</summary>
    public ESD.Condition ShareMerged(ESD.Condition mine, ESD.Condition theirs, ESD.Condition built)
    {
        if (!Merged.TryGetValue((mine, theirs), out var list))
            Merged[(mine, theirs)] = list = new();
        foreach (var c in list)
            if (EsdCompare.SameCondition(c, built))
                return c;
        list.Add(built);
        return built;
    }

    private sealed class PairComparer : IEqualityComparer<(long, ESD.Condition)>
    {
        public bool Equals((long, ESD.Condition) a, (long, ESD.Condition) b) => a.Item1 == b.Item1 && ReferenceEquals(a.Item2, b.Item2);
        public int GetHashCode((long, ESD.Condition) k) => HashCode.Combine(k.Item1, System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(k.Item2));
    }

    private sealed class MergedComparer : IEqualityComparer<(ESD.Condition, ESD.Condition)>
    {
        public bool Equals((ESD.Condition, ESD.Condition) a, (ESD.Condition, ESD.Condition) b) => ReferenceEquals(a.Item1, b.Item1) && ReferenceEquals(a.Item2, b.Item2);
        public int GetHashCode((ESD.Condition, ESD.Condition) k) => HashCode.Combine(
            System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(k.Item1), System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(k.Item2));
    }
}
