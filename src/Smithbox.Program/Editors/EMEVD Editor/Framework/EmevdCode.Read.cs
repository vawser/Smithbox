using SoulsFormats;
using System.Globalization;
using System.Text;

namespace StudioCore.Editors.EmevdEditor;

public static partial class EmevdCode
{
    /// <summary>
    /// Reads a script back against the file it was written from: all or nothing, the first error with its line and
    /// column. An event whose content reads back unchanged keeps its object untouched; an edited one keeps its object
    /// (matched by ID, in order) with new instructions and parameters, its parameters' UnkIDs and order taken from the
    /// old ones where they match. comment gives a block's current comment, so only changed comments are returned.
    /// </summary>
    public static EmevdCodeResult Read(string text, EMEVD emevd, EmevdCatalog catalog, Func<object, string> comment = null)
    {
        var result = new EmevdCodeResult();
        var reader = new Reader
        {
            Catalog = catalog,
            Names = EmevdCodeNames.For(catalog),
            Emevd = emevd,
            CurrentComment = comment,
            Result = result,
        };

        try
        {
            reader.File(text ?? "");
        }
        catch (CodeException e)
        {
            return new EmevdCodeResult { Error = e.Error };
        }

        return result;
    }

    /// <summary>
    /// One instruction line read on its own, as it would be in an event (for the Code window's hovers, on the text as
    /// typed): the decoded line (with its parameters) and each written arg's columns and byte offset. A header or else
    /// line (ending in :) leaves a skip's count out, as in a script. Null when the line isn't an instruction that reads.
    /// </summary>
    public static EmevdLine ReadLine(string text, EmevdCatalog catalog, out List<(int Start, int End, int Offset)> spans)
    {
        spans = new();
        var src = new Src { Column = text.Length - text.TrimStart().Length, Text = StripComment(text, 0).Trim() };
        var body = src.Text;
        var opens = body.EndsWith(':');
        if (opens)
            body = body[..^1].TrimEnd();
        if (IsWord(body, "else"))
            body = body[4..].Trim();
        if (body.Length == 0)
            return null;

        var reader = new Reader { Catalog = catalog, Names = EmevdCodeNames.For(catalog), Emevd = new EMEVD(), Result = new EmevdCodeResult(), ArgSpans = spans };
        reader.Begin();
        try
        {
            reader.Instruction(src, body, opens, int.MaxValue / 2, out _, out _);
        }
        catch (CodeException)
        {
            return null;
        }

        var ev = new EMEVD.Event
        {
            Instructions = reader.Instrs,
            Parameters = reader.Params.Select(p => new EMEVD.Parameter(p.Line, p.Target, p.Source, p.Size)).ToList(),
        };
        return EmevdScript.Build(catalog, ev).Lines[0];
    }

    private class CodeException : Exception
    {
        public readonly EmevdCodeError Error;
        public CodeException(EmevdCodeError error) : base(error.Key) { Error = error; }
    }

    private static CodeException Fail(int line, int column, string key, params object[] args) => new(new EmevdCodeError(line, column, key, args));

    /// <summary>A statement: its text without indent or trailing comment, and the lines indented under it</summary>
    private class Src
    {
        public int No;
        public int Indent;
        public int Column;
        public string Text;
        public string Comment;
        public List<Src> Children = new();

        public bool Opens => Text.EndsWith(':');
        public string Head => Opens ? Text[..^1].TrimEnd() : Text;
    }

    /// <summary>The text with a trailing # comment cut off (a # inside "..." is kept)</summary>
    private static string StripComment(string s, int from)
    {
        var quoted = false;
        for (var i = from; i < s.Length; i++)
        {
            if (s[i] == '"')
                quoted = !quoted;
            else if (s[i] == '#' && !quoted)
                return s[from..i];
        }
        return s[from..];
    }

    /// <summary>The statements by indentation. Full-line # comments go to the statement after them.</summary>
    private static List<Src> Statements(string text)
    {
        var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        var top = new List<Src>();
        var stack = new List<(int Indent, List<Src> List)> { (0, top) };
        StringBuilder pending = null;

        for (var no = 0; no < lines.Length; no++)
        {
            var s = lines[no];
            var indent = 0;
            var i = 0;
            for (; i < s.Length && s[i] is ' ' or '\t'; i++)
                indent = s[i] == '\t' ? (indent / 4 + 1) * 4 : indent + 1;

            if (i == s.Length)
                continue;

            if (s[i] == '#')
            {
                var c = s[(i + 1)..].TrimEnd();
                if (c.StartsWith(' '))
                    c = c[1..];
                if (pending == null)
                    pending = new StringBuilder(c);
                else
                    pending.Append('\n').Append(c);
                continue;
            }

            var src = new Src { No = no, Indent = indent, Column = i, Text = StripComment(s, i).TrimEnd(), Comment = pending?.ToString() };
            pending = null;

            if (indent > stack[^1].Indent)
            {
                var owner = stack[^1].List.LastOrDefault();
                if (owner == null || !owner.Opens || owner.Children.Count > 0)
                    throw Fail(no, i, "EMEVD_Code_Bad_Indent");
                stack.Add((indent, owner.Children));
            }
            else
            {
                while (stack.Count > 1 && indent < stack[^1].Indent)
                    stack.RemoveAt(stack.Count - 1);
                if (indent != stack[^1].Indent)
                    throw Fail(no, i, "EMEVD_Code_Bad_Indent");
            }

            stack[^1].List.Add(src);
        }

        CheckBlocks(top);
        return top;
    }

    private static void CheckBlocks(List<Src> list)
    {
        foreach (var s in list)
        {
            if (s.Opens && s.Children.Count == 0)
                throw Fail(s.No, s.Column + s.Text.Length - 1, "EMEVD_Code_Empty_Block");
            if (!s.Opens && s.Children.Count > 0)
                throw Fail(s.Children[0].No, s.Children[0].Column, "EMEVD_Code_Bad_Indent");
            CheckBlocks(s.Children);
        }
    }

    private static bool IsWord(string head, string word) =>
        head == word || head.Length > word.Length && head.StartsWith(word) && head[word.Length] is ' ' or '\t';

    private class Reader
    {
        public EmevdCatalog Catalog;
        public EmevdCodeNames Names;
        public EMEVD Emevd;
        public Func<object, string> CurrentComment;
        public EmevdCodeResult Result;

        private bool FileUsesUnkIds;

        // The event being read
        public List<EMEVD.Instruction> Instrs;
        private List<Src> InstrSrc;
        public List<(int Line, long Target, long Source, int Size)> Params;

        /// <summary>When set, each arg written in an instruction: its text's columns and the arg's byte offset</summary>
        public List<(int Start, int End, int Offset)> ArgSpans;

        /// <summary>Starts an event with nothing in it (for reading single lines)</summary>
        public void Begin()
        {
            Instrs = new();
            InstrSrc = new();
            Params = new();
            Headers = new();
            ElseLines = new();
            Switches = new();
            ExitLines = new();
        }
        private List<(EmevdNode Node, Src Src)> Headers;
        private List<(EmevdNode Node, Src Src)> ElseLines;
        private List<(EmevdNode Node, Src Src)> Switches;
        private List<int> ExitLines;

        public void File(string text)
        {
            var events = Statements(text);
            if (events.Count == 0 && Emevd.Events.Count > 0)
                throw Fail(0, 0, "EMEVD_Code_No_Events");

            FileUsesUnkIds = Emevd.Events.Any(e => e.Parameters.Any(p => p.UnkID != 0));

            var old = new Dictionary<long, Queue<EMEVD.Event>>();
            foreach (var ev in Emevd.Events)
            {
                if (!old.TryGetValue(ev.ID, out var q))
                    old[ev.ID] = q = new();
                q.Enqueue(ev);
            }

            var seen = new HashSet<long>();
            foreach (var s in events)
            {
                var id = Event(s, old);
                if (!seen.Add(id))
                    Result.Warnings.Add(new EmevdCodeError(s.No, s.Column, "EMEVD_Code_Duplicate_Event", id));
            }

            Result.Removed = old.Values.Sum(q => q.Count);
            Result.OrderChanged = Result.Events.Count != Emevd.Events.Count
                || Result.Events.Where((e, i) => !ReferenceEquals(e, Emevd.Events[i])).Any();
        }

        private long Event(Src s, Dictionary<long, Queue<EMEVD.Event>> old)
        {
            var parts = s.Head.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (!s.Opens || parts.Length != 3 || parts[0] != "event")
                throw Fail(s.No, s.Column, s.Indent == 0 && !IsWord(s.Head, "event") ? "EMEVD_Code_Expected_Event" : "EMEVD_Code_Bad_Event");
            if (!long.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var id))
                throw Fail(s.No, s.Text.IndexOf(parts[1], StringComparison.Ordinal) + s.Column, "EMEVD_Code_Bad_Number", parts[1]);
            if (!Enum.TryParse<EMEVD.Event.RestBehaviorType>(parts[2], true, out var rest) || !Enum.IsDefined(rest) || char.IsAsciiDigit(parts[2][0]))
                throw Fail(s.No, s.Text.LastIndexOf(parts[2], StringComparison.Ordinal) + s.Column, "EMEVD_Code_Bad_Rest", parts[2]);

            Instrs = new();
            InstrSrc = new();
            Params = new();
            Headers = new();
            ElseLines = new();
            Switches = new();
            ExitLines = new();

            var tree = Block(s.Children, 0);
            Finish(tree);

            var target = old.TryGetValue(id, out var q) && q.Count > 0 ? q.Dequeue() : null;
            var parameters = FinalParams(target);

            EMEVD.Event ev;
            List<EMEVD.Instruction> blocks;
            if (target != null && Same(target, rest, Instrs, Params))
            {
                ev = target;
                blocks = target.Instructions;
            }
            else if (target != null)
            {
                ev = target;
                blocks = Instrs;
                var now = new EmevdEventContent { Event = target, Id = id, Rest = rest, Instructions = Instrs, Parameters = parameters };
                Result.Changes.Add((EmevdEventContent.Of(target), now));
                Result.Rebuilt++;
            }
            else
            {
                ev = new EMEVD.Event(id, rest) { Instructions = Instrs, Parameters = parameters };
                blocks = Instrs;
                Result.Added++;
            }

            Result.Events.Add(ev);

            SetComment(ev, s.Comment);
            for (var i = 0; i < blocks.Count; i++)
                SetComment(blocks[i], InstrSrc[i].Comment);

            return id;
        }

        private void SetComment(object block, string text)
        {
            var current = CurrentComment?.Invoke(block);
            if (current == text || CurrentComment == null)
                return;
            if (text == null && string.IsNullOrEmpty(current))
                return;
            Result.Comments.Add((block, text ?? ""));
        }

        /// <summary>
        /// The kinds the lines turn out to be (from the built event), checked against the blocks they head; then the
        /// skip counts of C-blocks, else parts and breaks from EmevdStructure.Compile
        /// </summary>
        private void Finish(List<EmevdNode> tree)
        {
            var temp = new EMEVD.Event
            {
                Instructions = Instrs,
                Parameters = Params.Select(p => new EMEVD.Parameter(p.Line, p.Target, p.Source, p.Size)).ToList(),
            };
            var script = EmevdScript.Build(Catalog, temp);

            foreach (var (node, src) in Headers)
            {
                var line = script.Lines[node.Line];
                var flowIsParam = line.Params.ContainsKey(line.FlowArgOffset);
                if (node.Kind == EmevdNodeKind.Skip && (line.Kind != EmevdBlockKind.Skip || flowIsParam))
                    throw Fail(src.No, src.Column, "EMEVD_Code_Not_Skip", line.Name);
                if (node.Kind == EmevdNodeKind.Goto && (line.Kind != EmevdBlockKind.Goto || flowIsParam))
                    throw Fail(src.No, src.Column, "EMEVD_Code_Not_Block", line.Name);
            }

            foreach (var (node, src) in ElseLines)
            {
                var instr = Instrs[node.ElseLine];
                var want = node.Kind == EmevdNodeKind.Skip ? 3 : 103;
                if (instr.Bank != 1000 || instr.ID != want || script.Lines[node.ElseLine].Kind is not (EmevdBlockKind.Skip or EmevdBlockKind.Goto))
                    throw Fail(src.No, src.Column, node.Kind == EmevdNodeKind.Skip ? "EMEVD_Code_Bad_Skip_Else" : "EMEVD_Code_Bad_Goto_Else",
                        Names.Name(1000, want));
            }

            foreach (var (node, src) in Switches)
            {
                if (script.Lines[node.Line].Kind != EmevdBlockKind.Goto)
                    throw Fail(src.Children[0].No, src.Children[0].Column, "EMEVD_Code_Switch_Goto");
                foreach (var part in node.Cases)
                {
                    if (part.Count == 0 || part[0].Kind != EmevdNodeKind.Line || script.Lines[part[0].Line].Kind != EmevdBlockKind.Label)
                    {
                        var at = part.Count > 0 ? InstrSrc[part[0].Line] : src;
                        throw Fail(at.No, at.Column, "EMEVD_Code_Case_Label");
                    }
                }
            }

            foreach (var l in ExitLines)
            {
                if (script.Lines[l].Kind != EmevdBlockKind.Skip)
                    throw Fail(InstrSrc[l].No, InstrSrc[l].Column, "EMEVD_Code_Break_Here");
            }

            var (order, counts) = EmevdStructure.Compile(script, tree);
            for (var i = 0; i < order.Count; i++)
            {
                if (order[i] != i)
                    throw Fail(InstrSrc[Math.Min(i, InstrSrc.Count - 1)].No, 0, "EMEVD_Code_Internal");
            }

            foreach (var (l, count) in counts)
            {
                var line = script.Lines[l];
                var arg = line.Decoded.Args.FirstOrDefault(a => a.Offset == line.FlowArgOffset);
                if (arg.Def == null)
                    continue;
                if (!EmevdDecoded.EncodeInt(arg.Type, count, out var bytes))
                    throw Fail(InstrSrc[l].No, InstrSrc[l].Column, "EMEVD_Code_Skip_Overflow", count, EmevdDecoded.TypeName(arg.Type));
                bytes.CopyTo(Instrs[l].ArgData, arg.Offset);
            }

            // What reads but likely isn't meant: a goto with no label after it, a skip running past the event's end
            var after = EmevdScript.Build(Catalog, temp);
            foreach (var span in after.Spans.Where(sp => sp.Broken))
            {
                var src = InstrSrc[span.From];
                Result.Warnings.Add(span.IsGoto
                    ? new EmevdCodeError(src.No, src.Column, "EMEVD_Code_Goto_No_Label", after.Lines[span.From].GotoLabel)
                    : new EmevdCodeError(src.No, src.Column, "EMEVD_Code_Skip_Past_End"));
            }
        }

        /// <summary>The content equals the event's: instructions byte for byte, parameters in any order (UnkID aside)</summary>
        private static bool Same(EMEVD.Event ev, EMEVD.Event.RestBehaviorType rest, List<EMEVD.Instruction> instrs, List<(int Line, long Target, long Source, int Size)> parameters)
        {
            if (ev.RestBehavior != rest || ev.Instructions.Count != instrs.Count || ev.Parameters.Count != parameters.Count)
                return false;
            for (var i = 0; i < instrs.Count; i++)
            {
                var a = ev.Instructions[i];
                var b = instrs[i];
                if (a.Bank != b.Bank || a.ID != b.ID || a.Layer != b.Layer || !(a.ArgData ?? Array.Empty<byte>()).AsSpan().SequenceEqual(b.ArgData))
                    return false;
            }
            var x = ev.Parameters.Select(p => (p.InstructionIndex, p.TargetStartByte, p.SourceStartByte, p.ByteCount)).OrderBy(p => p).ToList();
            var y = parameters.Select(p => ((long)p.Line, p.Target, p.Source, p.Size)).OrderBy(p => p).ToList();
            return x.SequenceEqual(y);
        }

        /// <summary>
        /// The parameters as EMEVD.Parameter objects. One matching an old parameter (same instruction kind, target,
        /// source and size, the same line first) takes its UnkID and keeps its place in the old order; others follow
        /// the event's UnkID convention (SDT and later number from 1, earlier games leave 0), after the matched ones
        /// of their line.
        /// </summary>
        private List<EMEVD.Parameter> FinalParams(EMEVD.Event old)
        {
            var olds = old?.Parameters ?? new List<EMEVD.Parameter>();
            var used = new bool[olds.Count];
            var numbered = olds.Count > 0 ? olds.Any(p => p.UnkID != 0) : FileUsesUnkIds;
            var next = olds.Count > 0 ? olds.Max(p => p.UnkID) + 1 : 1;

            (int, int)? KeyOf(EMEVD.Event ev, long line) =>
                line >= 0 && line < ev.Instructions.Count ? (ev.Instructions[(int)line].Bank, ev.Instructions[(int)line].ID) : null;

            var list = new List<(EMEVD.Parameter P, int Line, int Order, long Target)>();
            foreach (var (line, target, source, size) in Params)
            {
                var kind = (Instrs[line].Bank, Instrs[line].ID);
                var match = -1;
                for (var pass = 0; pass < 2 && match < 0; pass++)
                {
                    for (var j = 0; j < olds.Count; j++)
                    {
                        var op = olds[j];
                        if (used[j] || op.TargetStartByte != target || op.SourceStartByte != source || op.ByteCount != size)
                            continue;
                        if (pass == 0 ? op.InstructionIndex != line : KeyOf(old, op.InstructionIndex) != kind)
                            continue;
                        match = j;
                        break;
                    }
                }

                int unk;
                if (match >= 0)
                {
                    used[match] = true;
                    unk = olds[match].UnkID;
                }
                else
                {
                    unk = numbered ? next++ : 0;
                }

                list.Add((new EMEVD.Parameter(line, target, source, size) { UnkID = unk }, line, match >= 0 ? match : int.MaxValue, target));
            }

            return list.OrderBy(p => p.Line).ThenBy(p => p.Order).ThenBy(p => p.Target).Select(p => p.P).ToList();
        }

        // ------------------------------------------------------------ statements

        /// <param name="depth">The blocks around these statements (the event's own lines: 0)</param>
        private List<EmevdNode> Block(List<Src> stmts, int depth)
        {
            var nodes = new List<EmevdNode>();

            for (var i = 0; i < stmts.Count; i++)
            {
                var s = stmts[i];
                var head = s.Head;

                if (head == "pass")
                {
                    if (s.Opens)
                        throw Fail(s.No, s.Column, "EMEVD_Code_Bad_Statement");
                    continue;
                }

                if (IsWord(head, "else") || head == "default" || head == "case")
                    throw Fail(s.No, s.Column, "EMEVD_Code_Stray", head.Split(' ')[0]);

                if (IsWord(head, "event"))
                    throw Fail(s.No, s.Column, "EMEVD_Code_Nested_Event");

                if (head == "switch")
                {
                    if (!s.Opens)
                        throw Fail(s.No, s.Column, "EMEVD_Code_Bad_Statement");
                    nodes.Add(Switch(stmts, ref i, depth));
                    continue;
                }

                if (s.Opens)
                {
                    var line = Instruction(s, head, true, depth, out _, out var flow);
                    if (flow is not (EmevdFlowKind.Skip or EmevdFlowKind.Goto))
                        throw Fail(s.No, s.Column, "EMEVD_Code_Not_Block", head.Split('(')[0].Trim());

                    var node = new EmevdNode { Kind = flow == EmevdFlowKind.Skip ? EmevdNodeKind.Skip : EmevdNodeKind.Goto, Line = line };
                    Headers.Add((node, s));
                    node.Body = Block(s.Children, depth + 1);

                    if (i + 1 < stmts.Count && IsWord(stmts[i + 1].Head, "else"))
                    {
                        var e = stmts[++i];
                        if (!e.Opens)
                            throw Fail(e.No, e.Column, "EMEVD_Code_Bad_Statement");
                        var rest = e.Head.Length > 4 ? e.Head[4..].Trim() : "";
                        if (rest.Length == 0)
                        {
                            if (node.Kind != EmevdNodeKind.Skip)
                                throw Fail(e.No, e.Column, "EMEVD_Code_Goto_Else_Jump", Names.Name(1000, 103));
                            rest = $"{Names.Name(1000, 3)}()";
                        }
                        node.ElseLine = Instruction(e, rest, true, depth, out _, out _);
                        ElseLines.Add((node, e));
                        node.Else = Block(e.Children, depth + 1);
                    }

                    nodes.Add(node);
                    continue;
                }

                var index = Instruction(s, head, false, depth, out var exit, out _);
                nodes.Add(new EmevdNode { Kind = EmevdNodeKind.Line, Line = index, ExitLevel = exit });
            }

            return nodes;
        }

        /// <summary>switch: its gotos (the first heads it), then an optional default: and one or more case:</summary>
        private EmevdNode Switch(List<Src> stmts, ref int i, int depth)
        {
            var s = stmts[i];
            var node = new EmevdNode { Kind = EmevdNodeKind.Switch, Line = -1 };

            foreach (var c in s.Children)
            {
                if (c.Opens || c.Head == "pass")
                    throw Fail(c.No, c.Column, "EMEVD_Code_Switch_Lines");
                var line = Instruction(c, c.Head, false, depth + 1, out var exit, out _);
                if (node.Line < 0)
                    node.Line = line;
                else
                    node.Body.Add(new EmevdNode { Kind = EmevdNodeKind.Line, Line = line, ExitLevel = exit });
            }

            if (i + 1 < stmts.Count && stmts[i + 1].Text == "default:")
                node.Default = Block(stmts[++i].Children, depth + 2);

            while (i + 1 < stmts.Count && stmts[i + 1].Text == "case:")
                node.Cases.Add(Block(stmts[++i].Children, depth + 2));

            if (node.Cases.Count == 0)
                throw Fail(s.No, s.Column, "EMEVD_Code_Switch_No_Case");

            Switches.Add((node, s));
            return node;
        }

        // ------------------------------------------------------------ instructions

        /// <summary>
        /// Reads one instruction and adds it to the event. opens: it heads a block (or is an else line), so a skip's
        /// count is left out. Returns its index.
        /// </summary>
        public int Instruction(Src s, string text, bool opens, int depth, out int exitLevel, out EmevdFlowKind flowKind)
        {
            exitLevel = -1;
            flowKind = EmevdFlowKind.None;

            // Where text starts in the source line (an else line's instruction comes after "else")
            var col = s.Column + Math.Max(0, s.Text.IndexOf(text, StringComparison.Ordinal));

            var open = text.IndexOf('(');
            var close = text.LastIndexOf(')');
            if (open <= 0 || close < open)
                throw Fail(s.No, col, "EMEVD_Code_Expected_Instruction");

            var name = text[..open].Trim();
            if (name.Length == 0 || !name.All(c => char.IsAsciiLetterOrDigit(c) || c == '_'))
                throw Fail(s.No, col, "EMEVD_Code_Expected_Instruction");

            uint? layer = null;
            var after = text[(close + 1)..].Trim();
            if (after.Length > 0)
            {
                var lp = after.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (lp.Length != 2 || lp[0] != "layer" || !uint.TryParse(lp[1], NumberStyles.None, CultureInfo.InvariantCulture, out var lv))
                    throw Fail(s.No, col + close + 1, "EMEVD_Code_Bad_Layer");
                layer = lv;
            }

            var args = SplitArgs(s, text[(open + 1)..close], col + open + 1);

            if (name == "raw")
                return Raw(s, col, args, layer, out flowKind);

            var key = Names.Key(name, out var def);
            if (key == null)
                throw Fail(s.No, col, "EMEVD_Code_Unknown_Instruction", name);
            if (def == null)
                throw Fail(s.No, col, "EMEVD_Code_No_Layout", name);

            var flow = EmevdControlFlow.Find(Catalog?.Game, def.Bank, def.ID);
            flowKind = flow.Kind;
            var omit = opens && flow.Kind == EmevdFlowKind.Skip;
            var n = args.Count + (omit ? 1 : 0);

            var form = FormFor(def, n);
            if (form == null)
            {
                var required = def.Args.TakeWhile(a => !a.Optional).Count() - (omit ? 1 : 0);
                var most = def.RepeatLastArg ? "…" : (def.Args.Count - (omit ? 1 : 0)).ToString(CultureInfo.InvariantCulture);
                throw Fail(s.No, col, "EMEVD_Code_Arg_Count", name, required == def.Args.Count - (omit ? 1 : 0) && !def.RepeatLastArg ? $"{required}" : $"{required}–{most}", args.Count);
            }

            var types = form.Select(a => a.Type).ToList();
            var (offsets, _) = EmevdDecoded.Offsets(types);
            var flowIndex = flow.ArgOffset >= 0 ? offsets.IndexOf(flow.ArgOffset) : -1;

            if (omit)
            {
                if (flowIndex < 0)
                    throw Fail(s.No, col, "EMEVD_Code_Not_Skip", name);
                args.Insert(flowIndex, ("", col));
            }

            var values = new List<ArgValue>(n);
            for (var k = 0; k < n; k++)
            {
                var (t, at) = args[k];
                if (omit && k == flowIndex)
                {
                    values.Add(default);
                    continue;
                }

                ArgSpans?.Add((at, at + t.Length, offsets[k]));

                if (t.Length == 0)
                    throw Fail(s.No, at, "EMEVD_Code_Empty_Arg");

                if (IsWord(t, "break") || t == "break")
                {
                    if (flow.Kind != EmevdFlowKind.Skip || k != flowIndex)
                        throw Fail(s.No, at, "EMEVD_Code_Break_Here");
                    var levelText = t[5..].Trim();
                    var blocks = 1;
                    if (levelText.Length > 0 && (!int.TryParse(levelText, NumberStyles.None, CultureInfo.InvariantCulture, out blocks) || blocks < 1))
                        throw Fail(s.No, at, "EMEVD_Code_Bad_Number", levelText);
                    if (blocks - 1 > depth)
                        throw Fail(s.No, at, "EMEVD_Code_Break_Too_Far", blocks, depth + 1);
                    exitLevel = blocks - 1;
                    values.Add(default);
                    continue;
                }

                // X<source>_<size>, optionally =<the value stored under it>
                var eq = t.IndexOf('=');
                var left = eq >= 0 ? t[..eq].Trim() : t;
                if (EmevdCodeNames.ParseSlot(left) is { } slot)
                {
                    Params.Add((Instrs.Count, offsets[k], slot.Source, slot.Size));
                    values.Add(eq >= 0 ? Value(s, t[(eq + 1)..].Trim(), at + eq + 1, form[k], types[k]) : default);
                    continue;
                }

                values.Add(Value(s, t, at, form[k], types[k]));
            }

            var data = Pack(types, values, out var bad);
            if (data == null)
            {
                var (t, at) = args[bad];
                var (min, max) = EmevdDecoded.Range(types[bad]);
                throw Fail(s.No, at, "EMEVD_Code_Out_Of_Range", t, EmevdDecoded.TypeName(types[bad]), min, max);
            }

            return Add(s, new EMEVD.Instruction(def.Bank, def.ID, data) { Layer = layer }, exitLevel);
        }

        private int Add(Src s, EMEVD.Instruction instr, int exitLevel)
        {
            var index = Instrs.Count;
            Instrs.Add(instr);
            InstrSrc.Add(s);
            if (exitLevel >= 0)
                ExitLines.Add(index);
            return index;
        }

        /// <summary>raw(bank, id, "hex", X&lt;source&gt;_&lt;size&gt;@&lt;target&gt;, ...)</summary>
        private int Raw(Src s, int col, List<(string Text, int Column)> args, uint? layer, out EmevdFlowKind flowKind)
        {
            flowKind = EmevdFlowKind.None;
            if (args.Count < 3)
                throw Fail(s.No, col, "EMEVD_Code_Raw_Form");
            if (!int.TryParse(args[0].Text, NumberStyles.None, CultureInfo.InvariantCulture, out var bank))
                throw Fail(s.No, args[0].Column, "EMEVD_Code_Bad_Number", args[0].Text);
            if (!int.TryParse(args[1].Text, NumberStyles.None, CultureInfo.InvariantCulture, out var id))
                throw Fail(s.No, args[1].Column, "EMEVD_Code_Bad_Number", args[1].Text);

            var hex = args[2].Text;
            if (hex.Length < 2 || hex[0] != '"' || hex[^1] != '"')
                throw Fail(s.No, args[2].Column, "EMEVD_Code_Raw_Form");
            byte[] data;
            try
            {
                data = Convert.FromHexString(hex[1..^1].Replace(" ", ""));
            }
            catch (FormatException)
            {
                throw Fail(s.No, args[2].Column, "EMEVD_Code_Bad_Hex");
            }

            foreach (var (t, at) in args.Skip(3))
            {
                var amp = t.IndexOf('@');
                if (amp < 0 || EmevdCodeNames.ParseSlot(t[..amp].Trim()) is not { } slot
                    || !long.TryParse(t[(amp + 1)..].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var target))
                    throw Fail(s.No, at, "EMEVD_Code_Raw_Param");
                Params.Add((Instrs.Count, target, slot.Source, slot.Size));
            }

            flowKind = EmevdControlFlow.Find(Catalog?.Game, bank, id).Kind;
            return Add(s, new EMEVD.Instruction(bank, id, data) { Layer = layer }, -1);
        }

        /// <summary>An arg value: a number (0x hex; a float for an f32 arg) or the name of one of the arg's enum values</summary>
        private ArgValue Value(Src s, string t, int at, EmevdArgDef def, EmevdArgType type)
        {
            if (t.Length == 0)
                throw Fail(s.No, at, "EMEVD_Code_Empty_Arg");

            if (type == EmevdArgType.F32)
            {
                var ft = t.EndsWith('f') || t.EndsWith('F') ? t[..^1] : t;
                if (float.TryParse(ft, NumberStyles.Float, CultureInfo.InvariantCulture, out var f))
                    return new ArgValue { IsFloat = true, Float = f };
                throw Fail(s.No, at, "EMEVD_Code_Bad_Number", t);
            }

            if (TryInt(t, out var v))
                return new ArgValue { Int = v };

            if (char.IsAsciiLetter(t[0]) || t[0] == '_')
            {
                if (Names.EnumValue(def?.EnumKey, t) is long ev)
                    return new ArgValue { Int = ev };
                var e = Catalog?.FindEnum(def?.EnumKey);
                throw e != null
                    ? Fail(s.No, at, "EMEVD_Code_Unknown_Value", t, e.DisplayName)
                    : Fail(s.No, at, "EMEVD_Code_No_Enum", t, def?.DisplayName ?? "");
            }

            throw Fail(s.No, at, double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out _) ? "EMEVD_Code_Not_Integer" : "EMEVD_Code_Bad_Number", t);
        }

        private static bool TryInt(string t, out long v)
        {
            var neg = t.StartsWith('-');
            var body = neg ? t[1..] : t;
            if (body.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                if (ulong.TryParse(body[2..], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var h) && h <= long.MaxValue)
                {
                    v = neg ? -(long)h : (long)h;
                    return true;
                }
                v = 0;
                return false;
            }
            return long.TryParse(t, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out v);
        }

        /// <summary>The args between the brackets, split at top-level commas (not inside "..."), with their columns</summary>
        private static List<(string Text, int Column)> SplitArgs(Src s, string text, int column)
        {
            var list = new List<(string, int)>();
            if (text.Trim().Length == 0)
                return list;

            var start = 0;
            var quoted = false;
            for (var i = 0; i <= text.Length; i++)
            {
                if (i < text.Length && text[i] == '"')
                    quoted = !quoted;
                if (i == text.Length || text[i] == ',' && !quoted)
                {
                    var part = text[start..i];
                    var lead = part.Length - part.TrimStart().Length;
                    list.Add((part.Trim(), column + start + lead));
                    start = i + 1;
                }
            }
            return list;
        }
    }
}
