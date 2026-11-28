using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>A part of an event both sides changed differently: the game's lines and each side's lines there (indices)</summary>
public class EmevdMergeHunk
{
    public int VanillaStart, VanillaCount;
    public int MineStart, MineCount;
    public int TheirsStart, TheirsCount;
}

/// <summary>
/// A three-way merge of one event's lines (Claude/Documentation/EMEVD Merge Plan.md §3), for an event both sides
/// changed. Lines are aligned with the game's (LCS on bank, ID, layer, argument bytes with skip counts masked, and the
/// parameters writing the line), then cut into chunks between lines all three share:
/// - changed by one side → that side's lines; by both alike → once;
/// - both only inserted there → mine, then theirs (lines both inserted once, D2);
/// - else a conflict hunk, resolved Mine / Theirs.
/// <see cref="Build"/> lays out the result for a set of choices: skip counts recomputed to land on the line each side
/// meant (the side that changed the target wins), gotos checked to land on their side's label (a label number both
/// sides added is renumbered on their side), parameters following their line, and the editor's checks as a guard.
/// No editor dependencies (catalog, script and checks are pure).
/// </summary>
public class EmevdMergeLines
{
    private sealed class Side
    {
        public EMEVD.Event Event;
        public EmevdScript Script;
        public string[] Keys;
        /// <summary>Each line's parameters in file order</summary>
        public List<EMEVD.Parameter>[] Params;
        public int Count => Keys.Length;
    }

    private enum SegKind { Lines, Hunk }

    private sealed class Segment
    {
        public SegKind Kind;
        /// <summary>Lines: (mine index, theirs index); -1 where the line isn't that side's</summary>
        public List<(int M, int O)> Lines = new();
        public int HunkIndex = -1;
    }

    private readonly EmevdCatalog Catalog;
    private Side V, M, O;
    private int[] MToV, OToV;
    private readonly List<Segment> Segments = new();

    public List<EmevdMergeHunk> Hunks { get; } = new();

    /// <summary>Why the event can't be merged line by line (localization suffix); null when it can</summary>
    public string Failure { get; private set; }

    /// <summary>Where and why the last build failed, for diagnostics</summary>
    public string FailureDetail { get; private set; }

    /// <summary>Things the merged event does that neither side did, e.g. Duplicate_Initialize</summary>
    public List<string> Warnings { get; } = new();

    public EMEVD.Event Vanilla => V.Event;
    public EMEVD.Event Mine => M.Event;
    public EMEVD.Event Theirs => O.Event;

    /// <summary>Larger middles (after the shared start and end are trimmed) aren't aligned</summary>
    public const long MaxAlignCells = 16_000_000;

    private EmevdMergeLines(EmevdCatalog catalog)
    {
        Catalog = catalog;
    }

    /// <summary>
    /// Works out the merge. Check <see cref="Failure"/>: when set, the event is a whole-body conflict. The default
    /// layouts (every hunk Mine, every hunk Theirs) are built as a check, so a failure there is reported here too.
    /// </summary>
    public static EmevdMergeLines Merge(EmevdCatalog catalog, EMEVD.Event vanilla, EMEVD.Event mine, EMEVD.Event theirs)
    {
        var merge = new EmevdMergeLines(catalog);
        merge.Run(vanilla, mine, theirs);
        return merge;
    }

    private void Run(EMEVD.Event vanilla, EMEVD.Event mine, EMEVD.Event theirs)
    {
        if (Catalog == null)
        {
            Failure = "No_Layouts";
            return;
        }

        V = MakeSide(vanilla);
        M = MakeSide(mine);
        O = MakeSide(theirs);

        if (Failure != null)
            return;

        // The event's parameter slots: callers' argument layouts depend on them, so only one side may change them
        var vs = Slots(V);
        var ms = Slots(M);
        var os = Slots(O);
        if (!ms.SetEquals(vs) && !os.SetEquals(vs) && !ms.SetEquals(os))
        {
            Failure = "Parameters_Changed";
            return;
        }

        MToV = Align(V.Keys, M.Keys);
        OToV = Align(V.Keys, O.Keys);

        if (MToV == null || OToV == null)
        {
            Failure = "Too_Large";
            return;
        }

        Chunk();

        // Both extremes must lay out; mixtures are checked again when applied
        if (Build(_ => EmevdMergeChoice.Mine, out var why) == null ||
            (Hunks.Count > 0 && Build(_ => EmevdMergeChoice.Theirs, out why) == null))
            Failure = why;
    }

    #region Sides

    private Side MakeSide(EMEVD.Event ev)
    {
        var script = EmevdScript.Build(Catalog, ev);
        var side = new Side
        {
            Event = ev,
            Script = script,
            Keys = new string[script.Lines.Count],
            Params = new List<EMEVD.Parameter>[script.Lines.Count]
        };

        for (var i = 0; i < side.Count; i++)
            side.Params[i] = new List<EMEVD.Parameter>();

        if (script.BadParams > 0)
            Failure ??= "Bad_Parameters";

        foreach (var p in ev.Parameters)
        {
            if (p.InstructionIndex >= 0 && p.InstructionIndex < side.Count)
                side.Params[p.InstructionIndex].Add(p);
        }

        var game = Catalog.Game;

        foreach (var line in script.Lines)
        {
            var flow = EmevdControlFlow.Find(game, line.Instr.Bank, line.Instr.ID);

            // A skip or goto the layouts can't read: its count or label can't be followed
            if (flow.Kind is EmevdFlowKind.Skip or EmevdFlowKind.Goto && line.Kind is not (EmevdBlockKind.Skip or EmevdBlockKind.Goto))
                Failure ??= "Undecoded_Flow";

            // A skip count a parameter supplies changes meaning with any line added or removed
            if (line.Kind == EmevdBlockKind.Skip && line.Params.ContainsKey(line.FlowArgOffset))
                Failure ??= "Parameter_Skip";

            side.Keys[line.Index] = KeyOf(line, side.Params[line.Index]);
        }

        return side;
    }

    /// <summary>A fixed skip: its count is in the file</summary>
    private static bool IsSkip(EmevdLine l) => l.Kind == EmevdBlockKind.Skip && l.SkipCount >= 0 && !l.Params.ContainsKey(l.FlowArgOffset);

    private static bool IsGoto(EmevdLine l) => l.Kind == EmevdBlockKind.Goto && l.GotoLabel >= 0 && !l.Params.ContainsKey(l.FlowArgOffset);

    /// <summary>Bank, ID, layer, argument bytes (a skip's count masked: it is laid out again), parameters (not UnkID)</summary>
    private static string KeyOf(EmevdLine line, List<EMEVD.Parameter> ps)
    {
        var sb = new StringBuilder();
        sb.Append(line.Instr.Bank).Append(':').Append(line.Instr.ID).Append(':').Append(line.Instr.Layer?.ToString() ?? "-").Append(':');

        var args = (byte[])(line.Instr.ArgData ?? Array.Empty<byte>()).Clone();

        if (IsSkip(line))
        {
            var arg = line.Decoded.Args.First(a => a.Offset == line.FlowArgOffset);
            Array.Clear(args, arg.Offset, arg.Size);
        }

        sb.Append(Convert.ToHexString(args));

        foreach (var p in ps)
            sb.Append('|').Append(p.TargetStartByte).Append(',').Append(p.SourceStartByte).Append(',').Append(p.ByteCount);

        return sb.ToString();
    }

    private static HashSet<(long, int)> Slots(Side s) => s.Event.Parameters.Select(p => (p.SourceStartByte, p.ByteCount)).ToHashSet();

    #endregion

    #region Alignment

    /// <summary>For each line of <paramref name="b"/>, the line of <paramref name="a"/> it matches (LCS), or -1. Null if too large.</summary>
    private static int[] Align(string[] a, string[] b)
    {
        var map = Enumerable.Repeat(-1, b.Length).ToArray();

        var pre = 0;
        while (pre < a.Length && pre < b.Length && a[pre] == b[pre])
        {
            map[pre] = pre;
            pre++;
        }

        var suf = 0;
        while (suf < a.Length - pre && suf < b.Length - pre && a[a.Length - 1 - suf] == b[b.Length - 1 - suf])
        {
            map[b.Length - 1 - suf] = a.Length - 1 - suf;
            suf++;
        }

        var n = a.Length - pre - suf;
        var m = b.Length - pre - suf;

        if (n == 0 || m == 0)
            return map;

        if ((long)(n + 1) * (m + 1) > MaxAlignCells)
            return null;

        // Suffix-length table: lcs[i, j] = LCS of a[pre+i..] and b[pre+j..]
        var lcs = new int[n + 1, m + 1];
        for (var i = n - 1; i >= 0; i--)
            for (var j = m - 1; j >= 0; j--)
                lcs[i, j] = a[pre + i] == b[pre + j] ? lcs[i + 1, j + 1] + 1 : Math.Max(lcs[i + 1, j], lcs[i, j + 1]);

        int x = 0, y = 0;
        while (x < n && y < m)
        {
            if (a[pre + x] == b[pre + y])
            {
                map[pre + y] = pre + x;
                x++;
                y++;
            }
            else if (lcs[x + 1, y] >= lcs[x, y + 1])
                x++;
            else
                y++;
        }

        return map;
    }

    /// <summary>Cuts the event into shared lines and the chunks between them (diff3)</summary>
    private void Chunk()
    {
        var vToM = Inverse(MToV, V.Count);
        var vToO = Inverse(OToV, V.Count);

        int pv = -1, pm = -1, po = -1;

        for (var v = 0; v <= V.Count; v++)
        {
            var end = v == V.Count;
            if (!end && (vToM[v] < 0 || vToO[v] < 0))
                continue;

            var mi = end ? M.Count : vToM[v];
            var oi = end ? O.Count : vToO[v];

            // Matches run in order on each side, but a shared line can still sit before the last one taken on a side
            if (!end && (mi <= pm || oi <= po))
                continue;

            ResolveChunk(pv + 1, v - pv - 1, pm + 1, mi - pm - 1, po + 1, oi - po - 1);

            if (!end)
                AddLines().Lines.Add((mi, oi));

            pv = v;
            pm = mi;
            po = oi;
        }
    }

    private static int[] Inverse(int[] map, int count)
    {
        var inv = Enumerable.Repeat(-1, count).ToArray();
        for (var i = 0; i < map.Length; i++)
            if (map[i] >= 0)
                inv[map[i]] = i;
        return inv;
    }

    private Segment AddLines()
    {
        if (Segments.Count > 0 && Segments[^1].Kind == SegKind.Lines)
            return Segments[^1];

        var seg = new Segment { Kind = SegKind.Lines };
        Segments.Add(seg);
        return seg;
    }

    private void ResolveChunk(int vs, int vn, int ms, int mn, int os, int on)
    {
        if (vn == 0 && mn == 0 && on == 0)
            return;

        var vk = V.Keys.Skip(vs).Take(vn).ToList();
        var mk = M.Keys.Skip(ms).Take(mn).ToList();
        var ok = O.Keys.Skip(os).Take(on).ToList();

        if (mk.SequenceEqual(vk))
        {
            // Only they changed it
            var seg = AddLines();
            for (var i = 0; i < on; i++)
                seg.Lines.Add((-1, os + i));
            return;
        }

        if (ok.SequenceEqual(vk))
        {
            var seg = AddLines();
            for (var i = 0; i < mn; i++)
                seg.Lines.Add((ms + i, -1));
            return;
        }

        if (mk.SequenceEqual(ok))
        {
            var seg = AddLines();
            for (var i = 0; i < mn; i++)
                seg.Lines.Add((ms + i, os + i));
            return;
        }

        if (vn == 0)
        {
            // Both inserted here: mine, then theirs; a line they inserted that I did too goes in once
            var seg = AddLines();
            var used = new bool[mn];

            for (var i = 0; i < mn; i++)
                seg.Lines.Add((ms + i, -1));

            for (var j = 0; j < on; j++)
            {
                var same = -1;
                for (var i = 0; i < mn && same < 0; i++)
                    if (!used[i] && mk[i] == ok[j])
                        same = i;

                if (same >= 0)
                {
                    used[same] = true;
                    var at = seg.Lines.IndexOf((ms + same, -1));
                    seg.Lines[at] = (ms + same, os + j);
                }
                else
                {
                    seg.Lines.Add((-1, os + j));
                }
            }

            return;
        }

        Hunks.Add(new EmevdMergeHunk
        {
            VanillaStart = vs, VanillaCount = vn,
            MineStart = ms, MineCount = mn,
            TheirsStart = os, TheirsCount = on
        });
        Segments.Add(new Segment { Kind = SegKind.Hunk, HunkIndex = Hunks.Count - 1 });
    }

    #endregion

    #region Build

    /// <summary>
    /// The merged instructions and parameters for these hunk choices (Unresolved keeps mine), as a new event with
    /// mine's ID, rest behaviour and empty-parameters offset; null with the reason when it can't be laid out.
    /// </summary>
    public EMEVD.Event Build(Func<int, EmevdMergeChoice> choice, out string failure,
        Action<EMEVD.Instruction, EmevdLine> theirsLine = null)
    {
        failure = null;

        var lines = new List<(int M, int O)>();
        foreach (var seg in Segments)
        {
            if (seg.Kind == SegKind.Lines)
            {
                lines.AddRange(seg.Lines);
                continue;
            }

            var h = Hunks[seg.HunkIndex];
            if (choice(seg.HunkIndex) == EmevdMergeChoice.Theirs)
                for (var i = 0; i < h.TheirsCount; i++) lines.Add((-1, h.TheirsStart + i));
            else
                for (var i = 0; i < h.MineCount; i++) lines.Add((h.MineStart + i, -1));
        }

        LastLines = lines;
        var mPos = Enumerable.Repeat(-1, M.Count).ToArray();
        var oPos = Enumerable.Repeat(-1, O.Count).ToArray();
        for (var p = 0; p < lines.Count; p++)
        {
            if (lines[p].M >= 0) mPos[lines[p].M] = p;
            if (lines[p].O >= 0) oPos[lines[p].O] = p;
        }

        // Instructions: mine's copy of a shared line, else theirs'; bytes cloned (counts and labels are rewritten)
        var instrs = new List<EMEVD.Instruction>(lines.Count);
        var src = new List<EmevdLine>(lines.Count);
        foreach (var (m, o) in lines)
        {
            var line = m >= 0 ? M.Script.Lines[m] : O.Script.Lines[o];
            src.Add(line);
            var instr = new EMEVD.Instruction(line.Instr.Bank, line.Instr.ID, (byte[])(line.Instr.ArgData ?? Array.Empty<byte>()).Clone())
            {
                Layer = line.Instr.Layer
            };

            // A line only they have: their calls to an event taken as a new ID are retargeted (shared lines are mine too)
            if (m < 0)
                theirsLine?.Invoke(instr, line);

            instrs.Add(instr);
        }

        // Skips
        for (var p = 0; p < lines.Count; p++)
        {
            var line = src[p];
            if (!IsSkip(line))
                continue;

            var (m, o) = lines[p];
            var target = SkipTarget(m, o, mPos, oPos, lines.Count);

            if (target < 0)
            {
                FailureDetail = SkipDetail(p, m, o, mPos, oPos, lines.Count);
                failure = "Skip_Target";
                return null;
            }

            var count = target - p - 1;
            if (count < 0)
            {
                failure = "Skip_Target";
                return null;
            }

            var arg = line.Decoded.Args.First(a => a.Offset == line.FlowArgOffset);
            if (!EmevdDecoded.EncodeInt(arg.Type, count, out var bytes))
            {
                failure = "Skip_Overflow";
                return null;
            }

            bytes.CopyTo(instrs[p].ArgData, arg.Offset);
        }

        // Labels their side added under a number mine uses too: renumbered on their side
        Relabel(lines, src, instrs);

        // Gotos land on the label their side meant
        for (var p = 0; p < lines.Count; p++)
        {
            var line = src[p];
            if (!IsGoto(line))
                continue;

            var label = GotoLabelOf(instrs[p], line);
            var landed = FindLabel(instrs, p + 1, label);
            var (m, o) = lines[p];

            var expected = GotoExpected(m, o, mPos, oPos);
            if (expected == -2 || landed != expected)
            {
                failure = "Label_Clash";
                return null;
            }
        }

        // Parameters follow their line
        var parameters = new List<EMEVD.Parameter>();
        for (var p = 0; p < lines.Count; p++)
        {
            var (m, o) = lines[p];
            var ps = m >= 0 ? M.Params[m] : O.Params[o];
            foreach (var q in ps)
                parameters.Add(new EMEVD.Parameter(p, q.TargetStartByte, q.SourceStartByte, q.ByteCount) { UnkID = q.UnkID });
        }

        var ev = new EMEVD.Event(M.Event.ID, M.Event.RestBehavior)
        {
            Name = M.Event.Name,
            EmptyParametersOffset = M.Event.EmptyParametersOffset,
            Instructions = instrs,
            Parameters = parameters
        };

        // Guard: no more problems of a kind than the sides brought
        var merged = EmevdScript.Build(Catalog, ev);
        var mp = Count(EmevdChecks.Run(M.Script));
        var op = Count(EmevdChecks.Run(O.Script));
        var vp = Count(EmevdChecks.Run(V.Script));

        foreach (var (kind, n) in Count(EmevdChecks.Run(merged)))
        {
            mp.TryGetValue(kind, out var a);
            op.TryGetValue(kind, out var b);
            vp.TryGetValue(kind, out var c);

            if (n > Math.Max(Math.Max(a, b), a + b - c))
            {
                failure = "Adds_Problem";
                return null;
            }
        }

        WarnDuplicateInits(merged);

        return ev;
    }

    private static Dictionary<EmevdProblemKind, int> Count(List<EmevdProblem> problems) =>
        problems.GroupBy(p => p.Kind).ToDictionary(g => g.Key, g => g.Count());

    /// <summary>
    /// Where a skip lands in the merged list (lines.Count for the end), or -1. A shared skip lands where the side
    /// that changed its target meant; when neither did (or both alike), where mine meant.
    /// </summary>
    private int SkipTarget(int m, int o, int[] mPos, int[] oPos, int end)
    {
        int Resolve(Side s, int index, int[] pos)
        {
            var t = index + 1 + s.Script.Lines[index].SkipCount;
            for (; t < s.Count; t++)
                if (pos[t] >= 0)
                    return pos[t];
            return end;
        }

        if (o < 0) return Resolve(M, m, mPos);
        if (m < 0) return Resolve(O, o, oPos);

        var fromM = Resolve(M, m, mPos);
        var fromO = Resolve(O, o, oPos);
        if (fromM == fromO)
            return fromM;

        var v = MToV[m];
        if (v < 0 || OToV[o] != v)
            return -1;

        var vt = v + 1 + V.Script.Lines[v].SkipCount;
        var mKeeps = TargetIsVanilla(M, MToV, m, vt);
        var oKeeps = TargetIsVanilla(O, OToV, o, vt);

        if (mKeeps && !oKeeps) return fromO;
        if (oKeeps && !mKeeps) return fromM;

        // Both moved the target onto lines they inserted at the same place (both put a line just past the skip):
        // the first one, when only inserted lines lie between the two
        if (!mKeeps && !oKeeps)
        {
            var (lo, hi) = (Math.Min(fromM, fromO), Math.Max(fromM, fromO));
            var onlyInserted = true;
            for (var q = lo; q < hi && q < LastLines.Count && onlyInserted; q++)
                if (LastLines[q].M >= 0 && LastLines[q].O >= 0)
                    onlyInserted = false;

            if (onlyInserted)
                return lo;
        }

        return -1;
    }

    // The merged lines of the build in progress
    private List<(int M, int O)> LastLines = new();

    private string SkipDetail(int p, int m, int o, int[] mPos, int[] oPos, int end)
    {
        string Side(Side s, int i, int[] toV, int[] pos)
        {
            if (i < 0) return "-";
            var t = i + 1 + s.Script.Lines[i].SkipCount;
            return $"idx {i} count {s.Script.Lines[i].SkipCount} target {t}/{s.Count} toV {(t < s.Count ? toV[t] : -9)} pos {(t < s.Count ? pos[t] : end)}";
        }

        var v = m >= 0 ? MToV[m] : -1;
        var vs = v >= 0 ? $"idx {v} count {V.Script.Lines[v].SkipCount} target {v + 1 + V.Script.Lines[v].SkipCount}/{V.Count}" : "-";
        return $"merged {p}: V [{vs}] M [{Side(M, m, MToV, mPos)}] O [{Side(O, o, OToV, oPos)}] OToV(o) {(o >= 0 ? OToV[o] : -9)}";
    }

    private bool TargetIsVanilla(Side s, int[] toV, int index, int vt)
    {
        var t = index + 1 + s.Script.Lines[index].SkipCount;
        if (t >= s.Count)
            return vt >= V.Count;
        return toV[t] == vt;
    }

    private static int GotoLabelOf(EMEVD.Instruction instr, EmevdLine line)
    {
        var arg = line.Decoded.Args.First(a => a.Offset == line.FlowArgOffset);
        var span = instr.ArgData.AsSpan(arg.Offset, arg.Size);
        return arg.Size switch
        {
            1 => span[0],
            2 => BitConverter.ToUInt16(span),
            _ => (int)BitConverter.ToUInt32(span)
        };
    }

    private static int FindLabel(List<EMEVD.Instruction> instrs, int from, int label)
    {
        for (var i = from; i < instrs.Count; i++)
            if (instrs[i].Bank == 1014 && instrs[i].ID == label)
                return i;
        return -1;
    }

    private static int FindLabel(Side s, int from, int label)
    {
        for (var i = from; i < s.Count; i++)
            if (s.Script.Lines[i].LabelId == label)
                return i;
        return -1;
    }

    /// <summary>
    /// Where a goto should land in the merged list: -1 for nowhere (its side's goto had no label either), -2 when the
    /// sides disagree and neither kept the game's landing
    /// </summary>
    private int GotoExpected(int m, int o, int[] mPos, int[] oPos)
    {
        int Landing(Side s, int index, int[] pos)
        {
            var l = FindLabel(s, index + 1, s.Script.Lines[index].GotoLabel);
            return l < 0 ? -1 : pos[l] >= 0 ? pos[l] : -2;
        }

        if (o < 0) return Landing(M, m, mPos);
        if (m < 0) return Landing(O, o, oPos);

        var fromM = Landing(M, m, mPos);
        var fromO = Landing(O, o, oPos);
        if (fromM == fromO)
            return fromM;

        var v = MToV[m];
        if (v < 0)
            return -2;

        var vl = FindLabel(V, v + 1, V.Script.Lines[v].GotoLabel);
        int ToV(Side s, int[] toV, int index)
        {
            var l = FindLabel(s, index + 1, s.Script.Lines[index].GotoLabel);
            return l < 0 ? -1 : toV[l];
        }

        var mKeeps = ToV(M, MToV, m) == vl;
        var oKeeps = ToV(O, OToV, o) == vl;

        if (mKeeps && !oKeeps) return fromO;
        if (oKeeps && !mKeeps) return fromM;
        return -2;
    }

    /// <summary>
    /// A label only they have whose number mine's lines also use: it and their own gotos to it get the lowest free
    /// label number (as Wrap In → Goto picks), when every goto of theirs landing there is theirs alone
    /// </summary>
    private void Relabel(List<(int M, int O)> lines, List<EmevdLine> src, List<EMEVD.Instruction> instrs)
    {
        var mineLabels = new HashSet<int>();
        for (var p = 0; p < lines.Count; p++)
            if (lines[p].M >= 0 && src[p].Kind == EmevdBlockKind.Label)
                mineLabels.Add(src[p].LabelId);

        for (var p = 0; p < lines.Count; p++)
        {
            var (m, o) = lines[p];
            if (m >= 0 || src[p].Kind != EmevdBlockKind.Label || !mineLabels.Contains(instrs[p].ID))
                continue;

            var label = instrs[p].ID;

            // Their gotos landing on this label
            var gotos = new List<int>();
            var shared = false;
            for (var q = 0; q < lines.Count; q++)
            {
                if (lines[q].O < 0 || !IsGoto(src[q]) || src[q].GotoLabel != label)
                    continue;

                if (FindLabel(O, lines[q].O + 1, label) != o)
                    continue;

                if (lines[q].M >= 0)
                    shared = true;
                gotos.Add(q);
            }

            if (shared)
                continue;

            var used = instrs.Where(i => i.Bank == 1014).Select(i => i.ID).ToHashSet();
            var free = Enumerable.Range(0, 21).FirstOrDefault(n => !used.Contains(n), -1);
            if (free < 0)
                continue;

            var ok = true;
            foreach (var q in gotos)
            {
                var arg = src[q].Decoded.Args.First(a => a.Offset == src[q].FlowArgOffset);
                if (!EmevdDecoded.EncodeInt(arg.Type, free, out var bytes))
                {
                    ok = false;
                    break;
                }
            }

            if (!ok)
                continue;

            instrs[p].ID = free;
            foreach (var q in gotos)
            {
                var arg = src[q].Decoded.Args.First(a => a.Offset == src[q].FlowArgOffset);
                EmevdDecoded.EncodeInt(arg.Type, free, out var bytes);
                bytes.CopyTo(instrs[q].ArgData, arg.Offset);
            }

            mineLabels.Add(free);
        }
    }

    /// <summary>The merged event starts the same event in the same slot more often than either side does</summary>
    private void WarnDuplicateInits(EmevdScript merged)
    {
        static Dictionary<string, int> Inits(EmevdScript s) => s.Lines
            .Where(l => l.Kind == EmevdBlockKind.Call && l.FlowArgOffset == 4 && !l.CallTargetIsParam && (l.Instr.ArgData?.Length ?? 0) >= 8)
            .GroupBy(l => Convert.ToHexString(l.Instr.ArgData, 0, 8))
            .ToDictionary(g => g.Key, g => g.Count());

        var mi = Inits(M.Script);
        var oi = Inits(O.Script);

        foreach (var (key, n) in Inits(merged))
        {
            mi.TryGetValue(key, out var a);
            oi.TryGetValue(key, out var b);
            if (n > 1 && n > Math.Max(a, b))
            {
                var w = $"Duplicate_Initialize:{key}";
                if (!Warnings.Contains(w))
                    Warnings.Add(w);
            }
        }
    }

    #endregion
}
