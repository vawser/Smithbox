using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.EsdEditor;

/// <summary>A part of a state both sides changed differently, resolved Mine / Theirs (§3.1)</summary>
public sealed class EsdMergeHunk
{
    /// <summary>Where in the state: entry, while, exit, conditions, or a nested path such as conditions[2]/subconditions</summary>
    public string Where { get; init; }

    /// <summary>The items each side has here: ESD.CommandCall or ESD.Condition (theirs not renumbered)</summary>
    public IReadOnlyList<object> Vanilla { get; init; }
    public IReadOnlyList<object> Mine { get; init; }
    public IReadOnlyList<object> Theirs { get; init; }
}

/// <summary>
/// The list merge of one state both sides changed (Claude/Documentation/ESD Merge Plan.md §3): the entry, while and exit
/// commands and the conditions, each three-way (LCS of mine and theirs against vanilla, then diff3).
/// - Commands match by value. Conditions match by their evaluator, target (theirs renumbered) and whether they hold
///   subconditions; a condition all three have whose pass commands or subconditions both sides changed is merged one
///   level down, recursively.
/// - Both inserting at one place: mine, then theirs, theirs' items mine also inserted there once (D2).
/// - Overlapping changes otherwise: a hunk (Mine / Theirs).
/// - Expressions and arguments are never merged inside (D1).
/// Guard (§3.2): the all-mine and all-theirs layouts may hold, per problem kind (EsdChecks), no more than
/// max(M, O, M + O − V) for the state; else <see cref="Failure"/> is Adds_Problem and the state is a whole conflict.
/// </summary>
public sealed class EsdMergeLists
{
    private enum SegKind { Mine, Theirs, Hunk, Merged }

    private sealed class Seg
    {
        public SegKind Kind;
        public object Item;
        public int Hunk = -1;
        public MergedCondition Condition;
    }

    private sealed class MergedCondition
    {
        public ESD.Condition Mine;
        public ESD.Condition Theirs;
        public List<Seg> Pass;
        public List<Seg> Subconditions;
    }

    public List<EsdMergeHunk> Hunks { get; } = new();

    /// <summary>Why the state can't be merged list by list (the whole-state conflict's reason), or null</summary>
    public string Failure { get; private set; }

    public string FailureDetail { get; private set; }

    /// <summary>Things the result does that neither side did, e.g. Duplicate_Talk_List_Index:5</summary>
    public List<string> Warnings { get; } = new();

    private readonly EsdIdMap Map;
    private readonly long Machine;
    private List<Seg> Entry, While, Exit, Conditions;

    private EsdMergeLists(EsdIdMap map, long machine)
    {
        Map = map ?? new EsdIdMap();
        Machine = machine;
    }

    /// <summary>Context for the guard: which states and machines the result can reach</summary>
    public sealed record GuardContext(
        Func<long, bool> MergedHasState, Func<long, bool> MergedHasMachine,
        Dictionary<long, ESD.State> VanillaMachine, Dictionary<long, ESD.State> MineMachine, Dictionary<long, ESD.State> TheirsMachine,
        Func<long, bool> VanillaHasMachine, Func<long, bool> MineHasMachine, Func<long, bool> TheirsHasMachine,
        EsdKindCatalog Catalog);

    public static EsdMergeLists Merge(long stateId, ESD.State v, ESD.State m, ESD.State o, EsdIdMap map, long machine, GuardContext guard = null)
    {
        var r = new EsdMergeLists(map, machine);
        r.Entry = r.Commands(v.EntryCommands, m.EntryCommands, o.EntryCommands, "entry");
        r.While = r.Commands(v.WhileCommands, m.WhileCommands, o.WhileCommands, "while");
        r.Exit = r.Commands(v.ExitCommands, m.ExitCommands, o.ExitCommands, "exit");
        r.Conditions = r.Conds(v.Conditions, m.Conditions, o.Conditions, "conditions");

        if (guard != null)
            r.Guard(stateId, v, m, o, guard);

        return r;
    }

    #region diff3

    private List<Seg> Commands(List<ESD.CommandCall> v, List<ESD.CommandCall> m, List<ESD.CommandCall> o, string where) =>
        Diff3(v, m, o, where,
            (a, b) => EsdCompare.SameCommand(a, b), (a, b) => EsdCompare.SameCommand(a, b, Map),
            (a, b) => EsdCompare.SameCommand(a, b), (a, b) => EsdCompare.SameCommand(a, b, Map), (a, b) => EsdCompare.SameCommand(a, b, Map),
            null);

    private List<Seg> Conds(List<ESD.Condition> v, List<ESD.Condition> m, List<ESD.Condition> o, string where)
    {
        var states = Map.StatesOf(Machine);
        long? T(ESD.Condition c) => c.TargetState is long t && states.TryGetValue(t, out var n) ? n : c.TargetState;

        bool Shallow(ESD.Condition a, ESD.Condition b, bool bTheirs) =>
            a.TargetState == (bTheirs ? T(b) : b.TargetState) && EsdCompare.SameBytes(a.Evaluator, b.Evaluator) &&
            (a.Subconditions.Count > 0) == (b.Subconditions.Count > 0);

        return Diff3(v, m, o, where,
            (a, b) => Shallow(a, b, false), (a, b) => Shallow(a, b, true),
            (a, b) => EsdCompare.SameCondition(a, b), (a, b) => EsdCompare.SameCondition(a, b, Map, states),
            (a, b) => EsdCompare.SameCondition(a, b, Map, states),
            (vc, mc, oc, at) => MergeCondition(vc, mc, oc, at));
    }

    /// <summary>A condition all three have (same evaluator and target) that both changed inside</summary>
    private Seg MergeCondition(ESD.Condition v, ESD.Condition m, ESD.Condition o, string where) => new()
    {
        Kind = SegKind.Merged,
        Condition = new MergedCondition
        {
            Mine = m,
            Theirs = o,
            Pass = Commands(v.PassCommands, m.PassCommands, o.PassCommands, where + "/pass"),
            Subconditions = Conds(v.Subconditions, m.Subconditions, o.Subconditions, where + "/subconditions")
        }
    };

    /// <summary>
    /// diff3 of one list. <paramref name="keyVM"/> / <paramref name="keyVO"/> align mine and theirs to vanilla;
    /// <paramref name="sameVM"/> / <paramref name="sameVO"/> / <paramref name="sameMO"/> are value equality (the second
    /// argument of the O ones is theirs). <paramref name="mergeItem"/> merges an aligned item both changed (conditions),
    /// or null (it's then a hunk).
    /// </summary>
    private List<Seg> Diff3<T>(List<T> v, List<T> m, List<T> o, string where,
        Func<T, T, bool> keyVM, Func<T, T, bool> keyVO,
        Func<T, T, bool> sameVM, Func<T, T, bool> sameVO, Func<T, T, bool> sameMO,
        Func<T, T, T, string, Seg> mergeItem) where T : class
    {
        var segs = new List<Seg>();
        var vm = Align(v, m, sameVM, keyVM);
        var vo = Align(v, o, sameVO, keyVO);

        int iv = 0, im = 0, io = 0;
        while (true)
        {
            // The next vanilla item both sides kept (aligned)
            var j = iv;
            while (j < v.Count && (vm[j] < 0 || vo[j] < 0))
                j++;

            var mEnd = j < v.Count ? vm[j] : m.Count;
            var oEnd = j < v.Count ? vo[j] : o.Count;

            Chunk(segs, v, m, o, iv, j, im, mEnd, io, oEnd, where, sameVM, sameVO, sameMO);

            if (j >= v.Count)
                break;

            // The aligned item: values may still differ inside
            var (vi, mi, oi) = (v[j], m[mEnd], o[oEnd]);
            var mSame = sameVM(vi, mi);
            var oSame = sameVO(vi, oi);
            if (oSame || sameMO(mi, oi))
                segs.Add(new Seg { Kind = SegKind.Mine, Item = mi });
            else if (mSame)
                segs.Add(new Seg { Kind = SegKind.Theirs, Item = oi });
            else if (mergeItem != null)
                segs.Add(mergeItem(vi, mi, oi, $"{where}[{j}]"));
            else
                segs.Add(AddHunk(where, new object[] { vi }, new object[] { mi }, new object[] { oi }));

            iv = j + 1;
            im = mEnd + 1;
            io = oEnd + 1;
        }

        return segs;
    }

    private void Chunk<T>(List<Seg> segs, List<T> v, List<T> m, List<T> o, int v0, int v1, int m0, int m1, int o0, int o1,
        string where, Func<T, T, bool> sameVM, Func<T, T, bool> sameVO, Func<T, T, bool> sameMO) where T : class
    {
        int nv = v1 - v0, nm = m1 - m0, no = o1 - o0;
        if (nv == 0 && nm == 0 && no == 0)
            return;

        bool Same(List<T> a, int a0, List<T> b, int b0, int n, Func<T, T, bool> eq)
        {
            for (var k = 0; k < n; k++)
                if (!eq(a[a0 + k], b[b0 + k]))
                    return false;
            return true;
        }

        void Take(List<T> list, int from, int to, SegKind kind)
        {
            for (var k = from; k < to; k++)
                segs.Add(new Seg { Kind = kind, Item = list[k] });
        }

        if (nv == 0)
        {
            // Insertions at one place: mine, then theirs not also inserted by me (D2)
            Take(m, m0, m1, SegKind.Mine);
            for (var k = o0; k < o1; k++)
            {
                var dup = false;
                for (var q = m0; q < m1 && !dup; q++)
                    dup = sameMO(m[q], o[k]);
                if (!dup)
                    segs.Add(new Seg { Kind = SegKind.Theirs, Item = o[k] });
            }
            return;
        }

        var mineKept = nm == nv && Same(v, v0, m, m0, nv, sameVM);
        var theirsKept = no == nv && Same(v, v0, o, o0, nv, sameVO);

        if (theirsKept || (nm == no && Same(m, m0, o, o0, nm, sameMO)))
            Take(m, m0, m1, SegKind.Mine);
        else if (mineKept)
            Take(o, o0, o1, SegKind.Theirs);
        else
            segs.Add(AddHunk(where, v.Skip(v0).Take(nv).Cast<object>().ToList(), m.Skip(m0).Take(nm).Cast<object>().ToList(),
                o.Skip(o0).Take(no).Cast<object>().ToList()));
    }

    private Seg AddHunk(string where, IReadOnlyList<object> v, IReadOnlyList<object> m, IReadOnlyList<object> o)
    {
        Hunks.Add(new EsdMergeHunk { Where = where, Vanilla = v, Mine = m, Theirs = o });
        return new Seg { Kind = SegKind.Hunk, Hunk = Hunks.Count - 1 };
    }

    /// <summary>
    /// For each item of a, the index of its match in b, or -1. Equal items are matched first (an LCS); then, in each
    /// gap between them, items matching by <paramref name="key"/> (a condition both sides changed inside) are paired,
    /// but only where the key is unique in the gap on both sides: siblings sharing a key (often parent conditions with
    /// the same test and no target) would otherwise pair the wrong two, and a wrong pair merges the wrong insides.
    /// Left unpaired, they become a hunk instead (the safe side).
    /// </summary>
    private static int[] Align<T>(List<T> a, List<T> b, Func<T, T, bool> same, Func<T, T, bool> key)
    {
        var match = Enumerable.Repeat(-1, a.Count).ToArray();
        Lcs((i, j) => same(a[i], b[j]), 0, a.Count, 0, b.Count, match);

        int ia = 0, ib = 0;
        for (var i = 0; i <= a.Count; i++)
        {
            if (i < a.Count && match[i] < 0)
                continue;

            var ja = i;
            var jb = i < a.Count ? match[i] : b.Count;
            if (ja > ia && jb > ib)
            {
                // Items of one key pair in order, k-th with k-th, and only when the gap holds as many of that key
                // on both sides (the key's arguments are (a, b) order: theirs maps its targets). One more or fewer
                // on a side leaves no telling which was added or dropped.
                int ga0 = ia, ga1 = ja, gb0 = ib, gb1 = jb;
                bool Paired(int x, int y)
                {
                    if (!key(a[x], b[y]))
                        return false;
                    int na = 0, ra = 0, nb = 0, rb = 0;
                    for (var q = ga0; q < ga1; q++)
                        if (key(a[q], b[y])) { na++; if (q < x) ra++; }
                    for (var q = gb0; q < gb1; q++)
                        if (key(a[x], b[q])) { nb++; if (q < y) rb++; }
                    return na == nb && ra == rb;
                }

                Lcs(Paired, ia, ja, ib, jb, match);
            }

            if (i < a.Count)
            {
                ia = i + 1;
                ib = match[i] + 1;
            }
        }

        return match;
    }

    /// <summary>Longest common subsequence of a[a0..a1) and b[b0..b1), written into <paramref name="match"/></summary>
    private static void Lcs(Func<int, int, bool> eq, int a0, int a1, int b0, int b1, int[] match)
    {
        int start = 0, endA = a1 - a0, endB = b1 - b0;

        while (start < endA && start < endB && eq(a0 + start, b0 + start))
        {
            match[a0 + start] = b0 + start;
            start++;
        }
        while (endA > start && endB > start && eq(a0 + endA - 1, b0 + endB - 1))
        {
            endA--;
            endB--;
            match[a0 + endA] = b0 + endB;
        }

        int n = endA - start, k = endB - start;
        if (n == 0 || k == 0)
            return;

        var dp = new int[n + 1, k + 1];
        for (var i = n - 1; i >= 0; i--)
            for (var j = k - 1; j >= 0; j--)
                dp[i, j] = eq(a0 + start + i, b0 + start + j) ? dp[i + 1, j + 1] + 1 : Math.Max(dp[i + 1, j], dp[i, j + 1]);

        for (int i = 0, j = 0; i < n && j < k;)
        {
            if (eq(a0 + start + i, b0 + start + j))
            {
                match[a0 + start + i] = b0 + start + j;
                i++;
                j++;
            }
            else if (dp[i + 1, j] >= dp[i, j + 1])
                i++;
            else
                j++;
        }
    }

    #endregion

    #region Build

    /// <summary>
    /// The merged state for the hunks' choices (true: theirs). Mine's commands and conditions go in as they are (so
    /// mine's sharing is kept); theirs are copied through <paramref name="copier"/>.
    /// </summary>
    public ESD.State Build(Func<int, bool> takeTheirs, EsdTheirsCopier copier)
    {
        var s = new ESD.State();
        s.EntryCommands.AddRange(BuildList<ESD.CommandCall>(Entry, takeTheirs, copier));
        s.WhileCommands.AddRange(BuildList<ESD.CommandCall>(While, takeTheirs, copier));
        s.ExitCommands.AddRange(BuildList<ESD.CommandCall>(Exit, takeTheirs, copier));
        s.Conditions.AddRange(BuildList<ESD.Condition>(Conditions, takeTheirs, copier));
        return s;
    }

    private IEnumerable<T> BuildList<T>(List<Seg> segs, Func<int, bool> takeTheirs, EsdTheirsCopier copier) where T : class
    {
        foreach (var seg in segs)
        {
            switch (seg.Kind)
            {
                case SegKind.Mine:
                    yield return (T)seg.Item;
                    break;
                case SegKind.Theirs:
                    yield return (T)Copy(seg.Item, copier);
                    break;
                case SegKind.Hunk:
                    var h = Hunks[seg.Hunk];
                    if (takeTheirs(seg.Hunk))
                        foreach (var item in h.Theirs)
                            yield return (T)Copy(item, copier);
                    else
                        foreach (var item in h.Mine)
                            yield return (T)item;
                    break;
                case SegKind.Merged:
                    var mc = seg.Condition;
                    var built = new ESD.Condition { TargetState = mc.Mine.TargetState, Evaluator = EsdEdits.Copy(mc.Mine.Evaluator) };
                    built.PassCommands.AddRange(BuildList<ESD.CommandCall>(mc.Pass, takeTheirs, copier));
                    built.Subconditions.AddRange(BuildList<ESD.Condition>(mc.Subconditions, takeTheirs, copier));
                    yield return (T)(object)copier.ShareMerged(mc.Mine, mc.Theirs, built);
                    break;
            }
        }
    }

    private object Copy(object item, EsdTheirsCopier copier) => item switch
    {
        ESD.CommandCall c => copier.Command(c),
        ESD.Condition c => copier.Condition(c, Machine),
        _ => item
    };

    #endregion

    #region Guard and warnings

    private void Guard(long sid, ESD.State v, ESD.State m, ESD.State o, GuardContext g)
    {
        Dictionary<EsdProblemKind, int> Count(ESD.State s, long id, Func<long, bool> hasState, Func<long, bool> hasMachine)
        {
            var list = new List<EsdProblem>();
            EsdChecks.State(list, s, Machine, id, hasState, hasMachine, g.Catalog);
            return list.GroupBy(p => p.Kind).ToDictionary(e => e.Key, e => e.Count());
        }

        var cv = Count(v, sid, g.VanillaMachine.ContainsKey, g.VanillaHasMachine);
        var cm = Count(m, sid, g.MineMachine.ContainsKey, g.MineHasMachine);
        var co = Count(o, sid, g.TheirsMachine.ContainsKey, g.TheirsHasMachine);

        foreach (var (layout, theirs) in new[] { ("mine", false), ("theirs", true) })
        {
            var built = Build(_ => theirs, new EsdTheirsCopier(Map));
            foreach (var (kind, n) in Count(built, sid, g.MergedHasState, g.MergedHasMachine))
            {
                int Get(Dictionary<EsdProblemKind, int> d) => d.TryGetValue(kind, out var x) ? x : 0;
                var allowed = Math.Max(Math.Max(Get(cm), Get(co)), Get(cm) + Get(co) - Get(cv));
                if (n > allowed)
                {
                    Failure = "Adds_Problem";
                    FailureDetail = $"{kind} {n} > {allowed} (all {layout})";
                    return;
                }
            }

            // A talk-list slot used more often than on either side (both added an entry under one slot)
            if (g.Catalog != null && !theirs)
            {
                var mineSlots = EsdCompare.TalkListSlots(m, g.Catalog).GroupBy(x => x).ToDictionary(e => e.Key, e => e.Count());
                var theirSlots = EsdCompare.TalkListSlots(o, g.Catalog).GroupBy(x => x).ToDictionary(e => e.Key, e => e.Count());
                foreach (var slot in EsdCompare.TalkListSlots(built, g.Catalog).GroupBy(x => x).Where(e => e.Count() > 1))
                {
                    var most = Math.Max(mineSlots.GetValueOrDefault(slot.Key), theirSlots.GetValueOrDefault(slot.Key));
                    if (slot.Count() > most)
                        Warnings.Add($"Duplicate_Talk_List_Index:{slot.Key}");
                }
            }
        }
    }

    #endregion
}
