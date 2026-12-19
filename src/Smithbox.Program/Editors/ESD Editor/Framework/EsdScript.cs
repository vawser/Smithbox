using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.EsdEditor;

/// <summary>A script problem: where (0-based line and column) and what (a LOC key and its args)</summary>
public record EsdScriptError(int Line, int Column, string Key, params object[] Args);

/// <summary>A file written as a script, with where each machine and state starts (0-based lines)</summary>
public class EsdScriptText
{
    public string Text = "";
    public Dictionary<long, int> MachineLines = new();
    public Dictionary<(long Machine, long State), int> StateLines = new();
}

/// <summary>A script read back: the file's machines as they now are, or the first error</summary>
public class EsdScriptResult
{
    public EsdScriptError Error;

    /// <summary>Things that read but are likely mistakes (a goto to a state the machine doesn't have)</summary>
    public List<EsdScriptError> Warnings = new();

    /// <summary>Every machine of the file, in its new order (the old order, then new machines in text order)</summary>
    public List<KeyValuePair<long, Dictionary<long, ESD.State>>> Machines = new();

    /// <summary>Any machine was rebuilt, added or removed</summary>
    public bool Changed => Rebuilt + Added + Removed > 0;

    public int Rebuilt, Added, Removed;

    /// <summary>Comments to set (null text removes one), on the blocks the file will hold</summary>
    public List<(object Block, string Text)> Comments = new();
}

/// <summary>
/// The ESD Editor's script: a whole ESD file as text, read and written by Smithbox (Claude/Documentation/EMEVD and
/// ESD.md §2.4). Its look follows ESDLang (one def per machine, if / elif / else), but it holds exactly what an ESD
/// holds, so it reads back to the same file:
///
///   def x11(arg0):                     a machine (x&lt;n&gt; sub-machine, m&lt;id&gt; any other)
///       state 0:                       a state; entry commands, then while: / exit: blocks, then transitions
///           ClearTalkListData()
///           if GetTalkListEntryResult() == 1:
///               OpenRegularShop(0, 99)  pass commands, then sub-transitions, then the target:
///               state 2:                a state drawn inside the one transition reaching it,
///                   ...
///           elif arg0 > 2: goto 0       or a jump
///           else:                       the "always" test
///               goto 5
///       state 5:                       a state with no transitions falls through to the next state at its
///           return 0                   level (else the enclosing one's next); "stop" ends one that has none
///           stop
///
/// Layout comes from EsdStructure (its gate: every vanilla machine rebuilds exactly). Reading keeps every unchanged
/// machine's objects, and an edited machine keeps the old bytes (markers, int encodings) of every expression and
/// command whose place and value it keeps. Full-line # comments above a state, command or transition are the
/// editor's block comments (EsdComments); comments elsewhere aren't kept.
/// Pure: no ImGui, no LOC (errors are keys).
/// </summary>
public static class EsdScript
{
    public const string Indent = "    ";

    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "def", "state", "if", "elif", "else", "always", "goto", "stop", "pass", "return", "while", "exit"
    };

    // --- names ---

    /// <summary>A machine's name in the script: x&lt;n&gt; for a sub-machine, m&lt;id&gt; for any other</summary>
    public static string MachineName(long id) => EsdLayout.IsSubMachine(id) ? $"x{EsdLayout.SubMachineTop - id}" : id >= 0 ? $"m{id}" : $"m_n{-id}";

    private static readonly Regex MachineNamePattern = new(@"^(x|m|m_n)(\d+)$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static long? MachineId(string name)
    {
        var m = MachineNamePattern.Match(name);
        if (!m.Success || !long.TryParse(m.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var n))
            return null;
        return m.Groups[1].Value switch
        {
            "x" => n < EsdLayout.SubMachineRange ? EsdLayout.SubMachineTop - n : null,
            "m" => n,
            _ => -n
        };
    }

    private static readonly Regex RawCommandPattern = new(@"^c(\d+)_(n?)(\d+)$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private class CommandNames
    {
        public Dictionary<string, (int Bank, int Id)> Unique = new(StringComparer.Ordinal);
        public HashSet<string> Ambiguous = new(StringComparer.Ordinal);
        public Dictionary<string, (int Bank, int Id)> Old = new(StringComparer.Ordinal);
    }

    private static readonly ConditionalWeakTable<EsdKindCatalog, CommandNames> NameCache = new();

    private static CommandNames NamesOf(EsdKindCatalog cat) => NameCache.GetValue(cat, c =>
    {
        var names = new CommandNames();
        foreach (var ((bank, id), def) in c.Commands)
        {
            var name = def.Name;
            if (string.IsNullOrEmpty(name) || !IsIdentifier(name) || Keywords.Contains(name)
                || MachineNamePattern.IsMatch(name) || RawCommandPattern.IsMatch(name))
                continue;
            if (!names.Unique.TryAdd(name, (bank, id)))
                names.Ambiguous.Add(name);
        }
        foreach (var a in names.Ambiguous)
            names.Unique.Remove(a);

        // Old names (from a rename) still resolve when typed, when they name one command and aren't a current name
        var oldAmbiguous = new HashSet<string>(StringComparer.Ordinal);
        foreach (var ((bank, id), def) in c.Commands)
            foreach (var old in def.OldNames)
            {
                if (string.IsNullOrEmpty(old) || !IsIdentifier(old) || Keywords.Contains(old) || MachineNamePattern.IsMatch(old)
                    || RawCommandPattern.IsMatch(old) || names.Unique.ContainsKey(old) || names.Ambiguous.Contains(old))
                    continue;
                if (!names.Old.TryAdd(old, (bank, id)) && names.Old[old] != (bank, id))
                    oldAmbiguous.Add(old);
            }
        foreach (var a in oldAmbiguous)
            names.Old.Remove(a);
        return names;
    });

    /// <summary>A command name: a current name, else an old name</summary>
    private static bool TryResolve(EsdKindCatalog cat, string name, out (int Bank, int Id) key)
    {
        var names = NamesOf(cat);
        return names.Unique.TryGetValue(name, out key) || names.Old.TryGetValue(name, out key);
    }

    private static bool IsIdentifier(string s) =>
        s.Length > 0 && (char.IsLetter(s[0]) || s[0] == '_') && s.All(ch => char.IsLetterOrDigit(ch) || ch == '_');

    /// <summary>A command's name in the script: its catalogue name when that names only it, else c&lt;bank&gt;_&lt;id&gt;</summary>
    public static string CommandName(EsdKindCatalog cat, int bank, int id)
    {
        var name = cat?.Command(bank, id)?.Name;
        if (name != null && NamesOf(cat).Unique.TryGetValue(name, out var back) && back == (bank, id))
            return name;
        return id < 0 ? $"c{bank}_n{-(long)id}" : $"c{bank}_{id}";
    }

    /// <summary>
    /// The command a script name stands for: c&lt;bank&gt;_&lt;id&gt; / c&lt;bank&gt;_n&lt;id&gt;, or a catalogue name that names only one
    /// command. Null for anything else (a machine name, an unknown or ambiguous name).
    /// </summary>
    public static (int Bank, int Id)? CommandKey(EsdKindCatalog cat, string name)
    {
        if (RawCommandPattern.Match(name) is { Success: true } raw)
        {
            if (!int.TryParse(raw.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var bank)
                || !long.TryParse(raw.Groups[3].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var rawId))
                return null;
            var signed = raw.Groups[2].Value == "n" ? -rawId : rawId;
            return signed is >= int.MinValue and <= int.MaxValue ? (bank, (int)signed) : null;
        }
        if (cat != null && TryResolve(cat, name, out var key))
            return key;
        return null;
    }

    /// <summary>The commands the script can name (for autocomplete)</summary>
    public static IEnumerable<(string Name, EsdCallDef Def)> NamedCommands(EsdKindCatalog cat)
    {
        if (cat == null)
            yield break;
        foreach (var (name, key) in NamesOf(cat).Unique)
            yield return (name, cat.Command(key.Bank, key.Id));
    }

    // --- expressions ---

    private const string CallDoneText = "call.Done()";
    private static readonly Regex RawPattern = new(@"^raw\(""([0-9A-Fa-f]*)""\)$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>
    /// An expression as script text: EsdExprText's form, call.Done() for a call's wait, or raw("hex") when the text
    /// wouldn't read back to these exact bytes (undecodable code)
    /// </summary>
    public static string ExpressionText(byte[] code, EsdKindCatalog cat, EsdArgDef argDef = null)
    {
        code ??= Array.Empty<byte>();
        if (EsdStructure.IsCallDone(code))
            return CallDoneText;

        var node = EsdExpr.Decode(code);
        if (node != null)
        {
            var text = EsdExprText.Format(node, cat, argDef);
            var back = EsdExprText.Parse(text, cat, argDef, out _);
            if (back != null && EsdExpr.Encode(EsdExprText.Merge(node, back)).AsSpan().SequenceEqual(code))
                return text;
        }
        return $"raw(\"{Convert.ToHexString(code)}\")";
    }

    // --- writing ---

    /// <summary>
    /// The whole file as a script. comment gives a block's comment (null for none); machineNote a machine's name (its
    /// alias), written as # lines above its def. Reading ignores those lines: they are for show. With a cache, a
    /// machine whose content, comments and note are as when the cache last wrote it keeps its text from then (only the
    /// machines an edit touched are written again).
    /// </summary>
    public static EsdScriptText Write(ESD esd, EsdKindCatalog cat, Func<object, string> comment = null, Func<long, string> machineNote = null,
        EsdScriptCache cache = null)
    {
        if (cache == null)
        {
            var w = new Writer { Cat = cat, Comment = comment, MachineNote = machineNote };
            var first = true;
            foreach (var (id, machine) in esd.StateGroups)
            {
                if (!first)
                    w.Blank();
                first = false;
                w.Machine(id, machine);
            }
            w.Result.Text = w.Sb.ToString();
            return w.Result;
        }

        cache.Use(cat);
        var result = new EsdScriptText();
        var sb = new StringBuilder();
        var line = 0;
        foreach (var (id, machine) in esd.StateGroups)
        {
            if (sb.Length > 0)
            {
                sb.Append('\n');
                line++;
            }

            var hash = Hash(machine, comment);
            var note = machineNote?.Invoke(id);
            if (!cache.Entries.TryGetValue(id, out var e) || e.Hash != hash || e.Note != note || e.Text == null)
            {
                var w = new Writer { Cat = cat, Comment = comment, MachineNote = _ => note };
                w.Machine(id, machine);
                e = new EsdScriptCache.Entry
                {
                    Hash = hash,
                    Note = note,
                    Text = w.Sb.ToString(),
                    Lines = w.LineCount,
                    DefLine = w.Result.MachineLines[id],
                    States = w.Result.StateLines.Select(kv => (kv.Key.State, kv.Value)).ToList(),
                };
                cache.Entries[id] = e;
            }

            sb.Append(e.Text);
            result.MachineLines[id] = line + e.DefLine;
            foreach (var (state, at) in e.States)
                result.StateLines[(id, state)] = line + at;
            line += e.Lines;
        }

        // Machines the file no longer has
        foreach (var id in cache.Entries.Keys.Where(k => !esd.StateGroups.ContainsKey(k)).ToList())
            cache.Entries.Remove(id);

        result.Text = sb.ToString();
        return result;
    }

    /// <summary>
    /// A fingerprint of everything a machine's text depends on but its id and note: its states, commands, conditions
    /// (targets, evaluator bytes, argument bytes) and every block's comment
    /// </summary>
    internal static ulong Hash(Dictionary<long, ESD.State> machine, Func<object, string> comment)
    {
        const ulong prime = 1099511628211;
        var h = 14695981039346656037;
        void Add(long v) => h = (h ^ (ulong)v) * prime;
        void Bytes(byte[] b)
        {
            Add(b?.Length ?? -1);
            if (b != null)
                foreach (var x in b)
                    h = (h ^ x) * prime;
        }
        void Str(string s)
        {
            Add(s?.Length ?? -1);
            if (s != null)
                foreach (var c in s)
                    h = (h ^ c) * prime;
        }
        void Cmds(List<ESD.CommandCall> list)
        {
            Add(list.Count);
            foreach (var c in list)
            {
                Add(c.CommandBank);
                Add(c.CommandID);
                Add(c.Arguments.Count);
                foreach (var a in c.Arguments)
                    Bytes(a);
                Str(comment?.Invoke(c));
            }
        }
        void Conds(List<ESD.Condition> list, int depth)
        {
            Add(list.Count);
            if (depth > 64)
                return;
            foreach (var c in list)
            {
                Add(c.TargetState.HasValue ? 1 : 0);
                Add(c.TargetState ?? 0);
                Bytes(c.Evaluator);
                Str(comment?.Invoke(c));
                Cmds(c.PassCommands);
                Conds(c.Subconditions, depth + 1);
            }
        }

        Add(machine.Count);
        foreach (var (id, s) in machine)
        {
            Add(id);
            Str(comment?.Invoke(s));
            Cmds(s.EntryCommands);
            Cmds(s.WhileCommands);
            Cmds(s.ExitCommands);
            Conds(s.Conditions, 0);
        }
        return h;
    }

    private class Writer
    {
        public EsdKindCatalog Cat;
        public Func<object, string> Comment;
        public Func<long, string> MachineNote;
        public readonly StringBuilder Sb = new();
        public readonly EsdScriptText Result = new();
        private int LineNo;
        private long MachineId;

        public void Blank()
        {
            Sb.Append('\n');
            LineNo++;
        }

        private void Line(int depth, string text)
        {
            for (int i = 0; i < depth; i++)
                Sb.Append(Indent);
            Sb.Append(text).Append('\n');
            LineNo++;
        }

        /// <summary>The line the next Line() writes</summary>
        private int NextLine => LineNo;

        public int LineCount => LineNo;

        private void CommentLines(int depth, object block)
        {
            var text = Comment?.Invoke(block);
            if (string.IsNullOrEmpty(text))
                return;
            foreach (var l in text.Replace("\r", "").Split('\n'))
                Line(depth, l.Length > 0 ? "# " + l : "#");
        }

        public void Machine(long id, Dictionary<long, ESD.State> machine)
        {
            MachineId = id;
            var code = EsdStructure.Decompile(machine);
            var args = string.Join(", ", Enumerable.Range(0, code.Args).Select(i => $"arg{i}"));
            var note = MachineNote?.Invoke(id);
            if (!string.IsNullOrWhiteSpace(note))
                foreach (var l in note.Replace("\r", "").Split('\n'))
                    Line(0, l.Length > 0 ? "# " + l : "#");
            Result.MachineLines[id] = NextLine;
            Line(0, $"def {MachineName(id)}({args}):");
            if (code.Top.Count == 0)
            {
                Line(1, "pass");
                return;
            }
            foreach (var s in code.Top)
                Step(s, 1);
        }

        private void Step(EsdCodeStep s, int depth)
        {
            var st = s.State;
            CommentLines(depth, st);
            Result.StateLines[(MachineId, s.StateId)] = NextLine;
            Line(depth, $"state {s.StateId}:");
            var before = LineNo;

            foreach (var c in st.EntryCommands)
                Command(depth + 1, c);
            Section(depth + 1, "while:", st.WhileCommands);
            Section(depth + 1, "exit:", st.ExitCommands);

            EsdCodeStep fall = null;
            foreach (var b in s.Branches)
            {
                if (b.Fallthrough)
                {
                    fall = b.Inlined;
                    continue;
                }
                Branch(b, depth + 1, true);
            }

            if (st.Conditions.Count == 0)
                Line(depth + 1, "stop");
            if (LineNo == before)
                Line(depth + 1, "pass");

            // A fallthrough's inlined target comes next at this depth, then the states this one dominates
            if (fall != null)
                Step(fall, depth);
            foreach (var a in s.After)
                Step(a, depth);
        }

        private void Section(int depth, string head, List<ESD.CommandCall> list)
        {
            if (list.Count == 0)
                return;
            Line(depth, head);
            foreach (var c in list)
                Command(depth + 1, c);
        }

        private void Branch(EsdCodeBranch b, int depth, bool stateList)
        {
            var c = b.Condition;
            CommentLines(depth, c);

            var always = EsdExpr.IsAlways(c.Evaluator);
            var empty = c.PassCommands.Count == 0 && b.Sub.Count == 0;
            var jump = empty && b.Flow is not (EsdFlow.None or EsdFlow.Inline);

            // A plain jump first in a state's list: goto on its own
            if (stateList && b.Index == 0 && always && jump)
            {
                Line(depth, $"goto {b.Target}");
                return;
            }

            var keyword = b.Index == 0 ? (always ? "always" : "if") : (always ? "else" : "elif");
            var head = always ? keyword : $"{keyword} {ExpressionText(c.Evaluator, Cat)}";

            if (jump)
            {
                Line(depth, $"{head}: goto {b.Target}");
                return;
            }
            if (empty && b.Flow == EsdFlow.None)
            {
                Line(depth, $"{head}: pass");
                return;
            }

            Line(depth, head + ":");
            foreach (var p in c.PassCommands)
                Command(depth + 1, p);
            foreach (var sub in b.Sub)
                Branch(sub, depth + 1, false);
            if (b.Flow == EsdFlow.Inline && b.Inlined != null)
                Step(b.Inlined, depth + 1);
            else if (b.Flow != EsdFlow.None)
                Line(depth + 1, $"goto {b.Target}");
        }

        private void Command(int depth, ESD.CommandCall c)
        {
            CommentLines(depth, c);
            Line(depth, CommandText(c));
        }

        private string CommandText(ESD.CommandCall c)
        {
            switch (EsdLayout.KindOf(c))
            {
                case EsdCommandKind.CallMachine when c.CommandID >= 0:
                    return $"{MachineName(c.CommandID)}({Args(c, null)})";
                case EsdCommandKind.Return when c.Arguments.Count == 0:
                    return "return";
                case EsdCommandKind.Return when c.Arguments.Count == 1:
                    return $"return {ExpressionText(c.Arguments[0], Cat)}";
                default:
                    return $"{CommandName(Cat, c.CommandBank, c.CommandID)}({Args(c, Cat?.Command(c.CommandBank, c.CommandID))})";
            }
        }

        private string Args(ESD.CommandCall c, EsdCallDef def)
        {
            var parts = new List<string>(c.Arguments.Count);
            for (int i = 0; i < c.Arguments.Count; i++)
                parts.Add(ExpressionText(c.Arguments[i], Cat, def != null && i < def.Args.Count ? def.Args[i] : null));
            return string.Join(", ", parts);
        }
    }

    // --- reading ---

    private class SourceLine
    {
        public int No;
        public int Indent;
        public int Column;      // where Text starts in the line
        public string Text;     // without indent or trailing comment
    }

    private class Node
    {
        public SourceLine L;
        public string Comment;
        public int ChildIndent = -1;
        public List<Node> Children = new();
        public string Text => L.Text;
        public bool Opens => L != null && L.Text.EndsWith(':');
    }

    private class ScriptException : Exception
    {
        public EsdScriptError Error;
        public ScriptException(EsdScriptError error) : base(error.Key) { Error = error; }
    }

    private static ScriptException Fail(SourceLine l, int offset, string key, params object[] args) =>
        new(new EsdScriptError(l.No, l.Column + Math.Max(0, offset), key, args));

    /// <summary>
    /// Reads a script back against the file it was written from: the file's machines as the script now has them, or
    /// the first error. Machines whose meaning is unchanged keep their old objects (and bytes). comment gives a
    /// block's current comment, to know which comments the script changes.
    /// With a cache (filled by Write and by earlier reads), a machine whose piece of the text, content and comments
    /// are as when it last read back exactly isn't parsed again.
    /// </summary>
    public static EsdScriptResult Read(string text, ESD esd, EsdKindCatalog cat, Func<object, string> comment = null,
        EsdScriptCache cache = null)
    {
        var result = new EsdScriptResult();
        try
        {
            if (cache != null && cache.Cat != cat)
                cache = null;
            var lines = (text ?? "").Split('\n');
            new Reader { Cat = cat, Esd = esd, CurrentComment = comment, Result = result, Cache = cache }.File(lines);
        }
        catch (ScriptException e)
        {
            result.Error = e.Error;
            result.Machines.Clear();
            result.Comments.Clear();
            result.Rebuilt = result.Added = result.Removed = 0;
        }
        return result;
    }

    /// <summary>The lines as a tree by indent: a line ending in ':' holds the more-indented lines after it</summary>
    private static Node Tree(string[] lines, int from, int to)
    {
        var root = new Node { L = new SourceLine { No = -1, Indent = -1, Text = "" } };
        var stack = new Stack<Node>();
        stack.Push(root);
        var pending = new List<string>();

        for (int no = from; no < to; no++)
        {
            var raw = lines[no].TrimEnd('\r');

            int indent = 0, i = 0;
            for (; i < raw.Length && raw[i] is ' ' or '\t'; i++)
                indent = raw[i] == '\t' ? (indent / 4 + 1) * 4 : indent + 1;
            var rest = raw[i..];

            if (rest.Trim().Length == 0)
                continue;

            if (rest.StartsWith('#'))
            {
                var c = rest[1..];
                pending.Add(c.StartsWith(' ') ? c[1..] : c);
                continue;
            }

            var line = new SourceLine { No = no, Indent = indent, Column = i, Text = StripComment(rest).TrimEnd() };

            while (stack.Peek().L.Indent >= indent)
                stack.Pop();
            var parent = stack.Peek();
            if (parent != root && !parent.Opens || parent.ChildIndent >= 0 && parent.ChildIndent != indent)
                throw Fail(line, 0, "ESD_Script_Bad_Indent");
            parent.ChildIndent = indent;

            var node = new Node { L = line, Comment = pending.Count > 0 ? string.Join("\n", pending) : null };
            pending.Clear();
            parent.Children.Add(node);
            if (node.Opens)
                stack.Push(node);
        }
        return root;
    }

    /// <summary>The line without a # comment (a # inside a string stays)</summary>
    private static string StripComment(string s)
    {
        var inString = false;
        for (int i = 0; i < s.Length; i++)
        {
            var ch = s[i];
            if (inString)
            {
                if (ch == '\\') i++;
                else if (ch == '"') inString = false;
            }
            else if (ch == '"') inString = true;
            else if (ch == '#') return s[..i];
        }
        return s;
    }

    /// <summary>The first ':' outside strings and brackets, or -1</summary>
    private static int TopLevelColon(string s)
    {
        int depth = 0;
        var inString = false;
        for (int i = 0; i < s.Length; i++)
        {
            var ch = s[i];
            if (inString)
            {
                if (ch == '\\') i++;
                else if (ch == '"') inString = false;
                continue;
            }
            switch (ch)
            {
                case '"': inString = true; break;
                case '(' or '[': depth++; break;
                case ')' or ']': depth--; break;
                case ':' when depth == 0: return i;
            }
        }
        return -1;
    }

    /// <summary>A call's args split at the top-level commas: each one's text and its offset</summary>
    private static List<(string Text, int Offset)> SplitArgs(string s, int offset, SourceLine l)
    {
        var list = new List<(string, int)>();
        if (s.Trim().Length == 0)
            return list;

        int depth = 0, start = 0;
        var inString = false;
        for (int i = 0; i <= s.Length; i++)
        {
            if (i == s.Length || !inString && depth == 0 && s[i] == ',')
            {
                var part = s[start..i];
                var lead = part.Length - part.TrimStart().Length;
                if (part.Trim().Length == 0)
                    throw Fail(l, offset + i, "ESD_Script_Empty_Arg");
                list.Add((part.Trim(), offset + start + lead));
                start = i + 1;
                continue;
            }
            var ch = s[i];
            if (inString)
            {
                if (ch == '\\') i++;
                else if (ch == '"') inString = false;
                continue;
            }
            if (ch == '"') inString = true;
            else if (ch is '(' or '[') depth++;
            else if (ch is ')' or ']') depth--;
        }
        return list;
    }

    /// <summary>The index of the ')' closing the '(' at open, or -1</summary>
    private static int Closing(string s, int open)
    {
        int depth = 0;
        var inString = false;
        for (int i = open; i < s.Length; i++)
        {
            var ch = s[i];
            if (inString)
            {
                if (ch == '\\') i++;
                else if (ch == '"') inString = false;
                continue;
            }
            if (ch == '"') inString = true;
            else if (ch is '(' or '[') depth++;
            else if (ch is ')' or ']' && --depth == 0) return i;
        }
        return -1;
    }

    private static readonly Regex DefPattern = new(@"^def\s+([A-Za-z_]\w*)\s*\(([^)]*)\)\s*:$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    // state N: or state: (no number: the reader gives it a free id)
    private static readonly Regex StatePattern = new(@"^state(?:\s+(-?\d+))?\s*:$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex GotoNumber = new(@"\bgoto\s+(-?\d+)", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex GotoPattern = new(@"^goto\s+(-?\d+)$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex CallPattern = new(@"^([A-Za-z_]\w*)\s*\(", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static bool IsState(Node n) => n.Text.StartsWith("state ") || n.Text.StartsWith("state\t") || n.Text.StartsWith("state:");
    private static bool IsGoto(Node n) => n.Text.StartsWith("goto ") || n.Text.StartsWith("goto\t");

    private static bool IsTransition(Node n)
    {
        var w = FirstWord(n.Text);
        return w is "if" or "elif" or "else" or "always" || IsGoto(n);
    }

    private static string FirstWord(string s)
    {
        int i = 0;
        while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '_'))
            i++;
        return s[..i];
    }

    private class Reader
    {
        public EsdKindCatalog Cat;
        public ESD Esd;
        public Func<object, string> CurrentComment;
        public EsdScriptResult Result;

        private HashSet<long> Defined;
        private readonly Dictionary<object, string> Comments = new(ReferenceEqualityComparer.Instance);

        // The machine being read
        private Dictionary<long, ESD.State> Machine;
        private Dictionary<long, ESD.State> Old;
        private List<(long Target, SourceLine At, int Offset)> Gotos;

        public EsdScriptCache Cache;

        // The machine being read: where its piece of the text starts, and the machines it calls
        private int PieceStart;
        private List<(long Machine, int Line, int Column, string Name)> Calls;

        /// <summary>
        /// The script's pieces: each starts at a line with no indent (a def, else an error) and runs to the next one.
        /// Lines before the first are a piece too. Comment lines at no indent don't start one: they go with the line
        /// after them, and comments above a def are ignored.
        /// </summary>
        private static List<(int Start, int End)> Pieces(string[] lines)
        {
            var pieces = new List<(int, int)>();
            var start = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                var l = lines[i];
                if (l.Length == 0 || l[0] is ' ' or '\t' or '#' || l.Trim().Length == 0)
                    continue;
                if (i > start)
                    pieces.Add((start, i));
                start = i;
            }
            if (lines.Length > start)
                pieces.Add((start, lines.Length));
            return pieces;
        }

        private static bool PieceIs(string[] lines, int start, int end, string text)
        {
            if (text == null)
                return false;
            var at = 0;
            for (int i = start; i < end; i++)
            {
                var l = lines[i];
                if (at + l.Length > text.Length || string.CompareOrdinal(text, at, l, 0, l.Length) != 0)
                    return false;
                at += l.Length;
                if (i + 1 < end)
                {
                    if (at >= text.Length || text[at] != '\n')
                        return false;
                    at++;
                }
            }
            return at == text.Length;
        }

        public void File(string[] lines)
        {
            // The machines, first by name so calls can be checked. With a cache, a piece that read back exactly
            // before, for a machine the file still holds as it was, is kept as read then.
            var defs = new List<(Node Node, long Id, EsdScriptCache.Entry Kept, int Start, int End)>();
            Defined = new();
            foreach (var (start, end) in Pieces(lines))
            {
                if (Cache != null && DefPattern.Match(lines[start].TrimEnd('\r')) is { Success: true } dm
                    && MachineId(dm.Groups[1].Value) is long kid
                    && Cache.Entries.TryGetValue(kid, out var e) && e.Piece != null
                    && Esd.StateGroups.TryGetValue(kid, out var held) && Hash(held, CurrentComment) == e.Hash
                    && PieceIs(lines, start, end, e.Piece))
                {
                    if (!Defined.Add(kid))
                        throw new ScriptException(new EsdScriptError(start, 4, "ESD_Script_Duplicate_Machine", dm.Groups[1].Value));
                    defs.Add((null, kid, e, start, end));
                    continue;
                }

                foreach (var n in Tree(lines, start, end).Children)
                {
                    var m = DefPattern.Match(n.Text);
                    if (!m.Success)
                        throw Fail(n.L, 0, n.Text.StartsWith("def") ? "ESD_Script_Bad_Def" : "ESD_Script_Expected_Def");
                    var id = MachineId(m.Groups[1].Value) ?? throw Fail(n.L, 4, "ESD_Script_Bad_Machine_Name", m.Groups[1].Value);
                    if (!Defined.Add(id))
                        throw Fail(n.L, 4, "ESD_Script_Duplicate_Machine", m.Groups[1].Value);
                    defs.Add((n, id, null, start, end));
                }
            }

            // An emptied script would delete every machine: almost surely a mistake
            if (defs.Count == 0 && Esd.StateGroups.Count > 0)
                throw new ScriptException(new EsdScriptError(0, 0, "ESD_Script_No_Machines"));

            var built = new Dictionary<long, Dictionary<long, ESD.State>>();
            var kept = new HashSet<long>();
            var read = new Dictionary<long, (int Start, int End, int FirstWarning, int Warnings, List<(long, int, int, string)> Calls)>();
            foreach (var (node, id, entry, start, end) in defs)
            {
                if (entry != null)
                {
                    // As read before: its calls checked again (a machine may be gone), its warnings where it now is
                    foreach (var (machine, line, column, name) in entry.Calls)
                        if (!Defined.Contains(machine))
                            throw new ScriptException(new EsdScriptError(start + line, column, "ESD_Script_Unknown_Machine", name));
                    foreach (var w in entry.Warnings)
                        Result.Warnings.Add(w with { Line = w.Line + start });
                    built[id] = Esd.StateGroups[id];
                    kept.Add(id);
                    continue;
                }

                PieceStart = start;
                Calls = new();
                var before = Result.Warnings.Count;
                built[id] = MachineBody(node, id);
                read[id] = (start, end, before, Result.Warnings.Count - before, Calls);
            }

            // The old order, then new machines in text order
            foreach (var (id, old) in Esd.StateGroups)
            {
                if (!built.TryGetValue(id, out var m))
                {
                    Result.Removed++;
                    continue;
                }
                if (kept.Contains(id))
                {
                    Result.Machines.Add(new(id, old));
                    continue;
                }
                if (EsdStructure.Canonical(m) == EsdStructure.Canonical(old))
                {
                    Result.Machines.Add(new(id, old));
                    var comments = Result.Comments.Count;
                    PairComments(m, old);

                    // It reads back to the file exactly: remember its piece, so the next read keeps it as is
                    if (Cache != null && Result.Comments.Count == comments && read.TryGetValue(id, out var r)
                        && Cache.Entries.TryGetValue(id, out var e) && e.Hash == Hash(old, CurrentComment))
                    {
                        e.Piece = string.Join("\n", lines, r.Start, r.End - r.Start);
                        e.Warnings = Result.Warnings.GetRange(r.FirstWarning, r.Warnings).Select(w => w with { Line = w.Line - r.Start }).ToList();
                        e.Calls = r.Calls;
                    }
                }
                else
                {
                    Result.Rebuilt++;
                    Result.Machines.Add(new(id, m));
                    NewComments(m);
                }
            }
            foreach (var (_, id, _, _, _) in defs)
            {
                if (Esd.StateGroups.ContainsKey(id))
                    continue;
                Result.Added++;
                Result.Machines.Add(new(id, built[id]));
                NewComments(built[id]);
            }
        }

        private Dictionary<long, ESD.State> MachineBody(Node def, long id)
        {
            Machine = new Dictionary<long, ESD.State>();
            Old = Esd.StateGroups.TryGetValue(id, out var old) ? old : null;
            Gotos = new();

            var body = def.Children.Where(c => c.Text != "pass").ToList();

            // Ids a state without a number mustn't take: every numbered state, and every goto's number (a goto to a
            // missing state stays a warning instead of quietly reaching a new one)
            Reserved = new();
            NextFresh = 0;
            Reserve(def);

            // A def that starts with commands or transitions: they are its first state, without a number
            if (body.Count > 0 && !IsState(body[0]))
            {
                var lead = body.TakeWhile(c => !IsState(c)).ToList();
                var first = lead[0].L;
                var start = new Node { L = new SourceLine { No = first.No, Indent = first.Indent, Column = first.Column, Text = "state:" } };
                start.Children.AddRange(lead);
                body = body.Skip(lead.Count).Prepend(start).ToList();
            }

            if (body.Count > 0)
            {
                var first = StateList(body, 0, null);
                var lowest = Machine.Keys.Min();
                if (first != lowest)
                    throw Fail(body[0].L, 0, "ESD_Script_Start_Not_Lowest", first, lowest);
            }

            foreach (var (target, at, offset) in Gotos)
                if (!Machine.ContainsKey(target))
                    Result.Warnings.Add(new EsdScriptError(at.No, at.Column + offset, "ESD_Script_Missing_State", target));

            // The old states' order, then new states as read
            var ordered = new Dictionary<long, ESD.State>();
            if (Old != null)
                foreach (var k in Old.Keys)
                    if (Machine.TryGetValue(k, out var s))
                        ordered[k] = s;
            foreach (var (k, s) in Machine)
                ordered.TryAdd(k, s);
            return ordered;
        }

        // Ids taken by numbered states and gotos in the machine, and where the search for a free one goes on from
        private HashSet<long> Reserved;
        private long NextFresh;

        private void Reserve(Node n)
        {
            foreach (var c in n.Children)
            {
                if (StatePattern.Match(c.Text) is { Success: true } sm && sm.Groups[1].Success
                    && long.TryParse(sm.Groups[1].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var sid))
                    Reserved.Add(sid);
                foreach (Match gm in GotoNumber.Matches(c.Text))
                    if (long.TryParse(gm.Groups[1].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var gid))
                        Reserved.Add(gid);
                Reserve(c);
            }
        }

        /// <summary>The lowest id no state or goto in the machine uses, for a state written without a number (in text order)</summary>
        private long Fresh()
        {
            while (Reserved.Contains(NextFresh) || Machine.ContainsKey(NextFresh))
                NextFresh++;
            return NextFresh++;
        }

        /// <summary>
        /// States from nodes[from] on (all must be states), each falling through to the next, the last to follow.
        /// Returns the first one's id.
        /// </summary>
        private long StateList(List<Node> nodes, int from, long? follow)
        {
            var ids = new List<long>();
            for (int i = from; i < nodes.Count; i++)
            {
                var m = StatePattern.Match(nodes[i].Text);
                if (!m.Success)
                    throw Fail(nodes[i].L, 0, IsState(nodes[i]) ? "ESD_Script_Bad_State" : "ESD_Script_Expected_State");
                if (!m.Groups[1].Success)
                {
                    ids.Add(Fresh());
                    continue;
                }
                if (!long.TryParse(m.Groups[1].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var sid))
                    throw Fail(nodes[i].L, 6, "ESD_Script_Bad_Number");
                ids.Add(sid);
            }
            for (int i = 0; i < ids.Count; i++)
                State(nodes[from + i], ids[i], i + 1 < ids.Count ? ids[i + 1] : follow);
            return ids[0];
        }

        private void State(Node node, long id, long? follow)
        {
            if (Machine.ContainsKey(id))
                throw Fail(node.L, 6, "ESD_Script_Duplicate_State", id);

            var old = Old != null && Old.TryGetValue(id, out var o) ? o : null;
            var state = new ESD.State();
            Machine[id] = state;
            Note(state, node.Comment);

            var transitions = false;
            var stop = false;
            foreach (var c in node.Children)
            {
                var t = c.Text;
                if (t == "pass")
                    continue;
                if (t == "stop")
                {
                    if (transitions)
                        throw Fail(c.L, 0, "ESD_Script_Stop_With_Transitions");
                    stop = true;
                    continue;
                }
                if (IsTransition(c))
                {
                    if (stop)
                        throw Fail(c.L, 0, "ESD_Script_Stop_With_Transitions");
                    transitions = true;
                    Transition(c, state.Conditions, old?.Conditions, follow, true);
                    continue;
                }
                if (transitions)
                    throw Fail(c.L, 0, IsState(c) ? "ESD_Script_State_In_State" : "ESD_Script_Commands_After_Transitions");
                if (t is "while:" or "exit:")
                {
                    var list = t == "while:" ? state.WhileCommands : state.ExitCommands;
                    var oldList = t == "while:" ? old?.WhileCommands : old?.ExitCommands;
                    foreach (var cmd in c.Children)
                        if (cmd.Text != "pass")
                            list.Add(Command(cmd, oldList, list.Count));
                    continue;
                }
                if (IsState(c))
                    throw Fail(c.L, 0, "ESD_Script_State_In_State");
                state.EntryCommands.Add(Command(c, old?.EntryCommands, state.EntryCommands.Count));
            }

            // Nothing to do next: on to the next state at this level (stop, or nothing next, ends here). The script
            // doesn't show this transition, so its comment (if any) is left alone.
            if (!transitions && !stop && follow is long next)
            {
                var fall = new ESD.Condition(next, EsdEdits.Always);
                Implicit.Add(fall);
                state.Conditions.Add(fall);
            }
        }

        private void Transition(Node node, List<ESD.Condition> list, List<ESD.Condition> oldList, long? follow, bool stateList)
        {
            var old = oldList != null && list.Count < oldList.Count ? oldList[list.Count] : null;
            var t = node.Text;
            var cond = new ESD.Condition();
            list.Add(cond);
            Note(cond, node.Comment);

            // goto N on its own: an "always" jump
            if (IsGoto(node))
            {
                if (!stateList)
                    throw Fail(node.L, 0, "ESD_Script_Goto_In_Transition");
                cond.Evaluator = EsdEdits.Always;
                cond.TargetState = Goto(node.L, t, 0);
                return;
            }

            var colon = TopLevelColon(t);
            if (colon < 0)
                throw Fail(node.L, t.Length, "ESD_Script_Expected_Colon");
            var head = t[..colon];
            var tail = t[(colon + 1)..].Trim();
            var keyword = FirstWord(head);

            if (keyword is "else" or "always")
            {
                if (head.Trim() != keyword)
                    throw Fail(node.L, keyword.Length, "ESD_Script_Else_Has_Test", keyword);
                cond.Evaluator = EsdEdits.Always;
            }
            else
            {
                var expr = head[keyword.Length..];
                if (expr.Trim().Length == 0)
                    throw Fail(node.L, keyword.Length, "ESD_Script_Expected_Test");
                var lead = expr.Length - expr.TrimStart().Length;
                cond.Evaluator = Expression(expr.Trim(), node.L, keyword.Length + lead, old?.Evaluator, null);
            }

            // On the same line: goto N or pass
            if (tail.Length > 0)
            {
                if (tail == "pass")
                    return;
                if (tail.StartsWith("goto"))
                {
                    cond.TargetState = Goto(node.L, tail, t.IndexOf(tail, colon, StringComparison.Ordinal));
                    return;
                }
                throw Fail(node.L, colon + 1, "ESD_Script_Expected_Block");
            }

            // The block: pass commands, then sub-transitions, then the target (states, or a goto)
            var phase = 0;
            var children = node.Children;
            for (int i = 0; i < children.Count; i++)
            {
                var c = children[i];
                if (c.Text == "pass")
                    continue;
                if (phase == 3)
                    throw Fail(c.L, 0, "ESD_Script_After_Target");
                if (IsGoto(c))
                {
                    cond.TargetState = Goto(c.L, c.Text, 0);
                    phase = 3;
                    continue;
                }
                if (IsState(c))
                {
                    cond.TargetState = StateList(children, i, follow);
                    break;
                }
                if (IsTransition(c))
                {
                    phase = 1;
                    Transition(c, cond.Subconditions, old?.Subconditions, follow, false);
                    continue;
                }
                if (c.Text is "stop" or "while:" or "exit:")
                    throw Fail(c.L, 0, "ESD_Script_Not_In_Transition", c.Text.TrimEnd(':'));
                if (phase > 0)
                    throw Fail(c.L, 0, "ESD_Script_Pass_Commands_First");
                cond.PassCommands.Add(Command(c, old?.PassCommands, cond.PassCommands.Count));
            }
        }

        private long Goto(SourceLine l, string text, int offset)
        {
            var m = GotoPattern.Match(text.Trim());
            if (!m.Success || !long.TryParse(m.Groups[1].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var target))
                throw Fail(l, offset, "ESD_Script_Bad_Goto");
            Gotos.Add((target, l, offset + 5));
            return target;
        }

        private ESD.CommandCall Command(Node node, List<ESD.CommandCall> oldList, int index)
        {
            var l = node.L;
            var t = node.Text;
            if (node.Opens)
                throw Fail(l, 0, "ESD_Script_Unknown_Block", t);

            var old = oldList != null && index < oldList.Count ? oldList[index] : null;
            int bank, id;
            EsdCallDef def = null;
            var args = new List<(string Text, int Offset)>();

            if (t == "return" || t.StartsWith("return ") || t.StartsWith("return\t"))
            {
                bank = 7;
                id = -1;
                var expr = t[6..];
                if (expr.Trim().Length > 0)
                    args.Add((expr.Trim(), 6 + expr.Length - expr.TrimStart().Length));
            }
            else
            {
                var m = CallPattern.Match(t);
                if (!m.Success)
                    throw Fail(l, 0, "ESD_Script_Expected_Command");
                var name = m.Groups[1].Value;
                var open = m.Length - 1;
                var close = Closing(t, open);
                if (close < 0)
                    throw Fail(l, open, "ESD_Text_Expected_Close");
                if (close != t.Length - 1)
                    throw Fail(l, close + 1, "ESD_Script_After_Command");
                args = SplitArgs(t[(open + 1)..close], open + 1, l);

                if (Keywords.Contains(name))
                    throw Fail(l, 0, "ESD_Script_Keyword_Call", name);

                if (MachineId(name) is long machine)
                {
                    Calls?.Add((machine, l.No - PieceStart, l.Column, name));
                    if (!Defined.Contains(machine))
                        throw Fail(l, 0, "ESD_Script_Unknown_Machine", name);
                    if (machine is < int.MinValue or > int.MaxValue)
                        throw Fail(l, 0, "ESD_Script_Bad_Machine_Name", name);
                    bank = 6;
                    id = (int)machine;
                }
                else if (RawCommandPattern.Match(name) is { Success: true } raw)
                {
                    var okBank = int.TryParse(raw.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out bank);
                    var okId = long.TryParse(raw.Groups[3].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var rawId);
                    var signed = raw.Groups[2].Value == "n" ? -rawId : rawId;
                    if (!okBank || !okId || signed < int.MinValue || signed > int.MaxValue)
                        throw Fail(l, 0, "ESD_Script_Bad_Number");
                    id = (int)signed;
                    def = Cat?.Command(bank, id);
                }
                else if (Cat != null && TryResolve(Cat, name, out var key))
                {
                    (bank, id) = key;
                    def = Cat.Command(bank, id);
                }
                else
                    throw Fail(l, 0, Cat != null && NamesOf(Cat).Ambiguous.Contains(name) ? "ESD_Script_Ambiguous_Command" : "ESD_Script_Unknown_Command", name);
            }

            var same = old != null && old.CommandBank == bank && old.CommandID == id;
            var bytes = new List<byte[]>(args.Count);
            for (int i = 0; i < args.Count; i++)
            {
                var oldArg = same && i < old.Arguments.Count ? old.Arguments[i] : null;
                bytes.Add(Expression(args[i].Text, l, args[i].Offset, oldArg, def != null && i < def.Args.Count ? def.Args[i] : null));
            }

            // Unchanged: the old command itself (its comment and identity stay)
            ESD.CommandCall cmd;
            if (same && old.Arguments.Count == bytes.Count && bytes.Select((b, i) => b.AsSpan().SequenceEqual(old.Arguments[i])).All(x => x))
                cmd = old;
            else
                cmd = new ESD.CommandCall { CommandBank = bank, CommandID = id, Arguments = bytes };
            Note(cmd, node.Comment);
            return cmd;
        }

        private byte[] Expression(string text, SourceLine l, int offset, byte[] old, EsdArgDef argDef)
        {
            if (text == CallDoneText)
                return (byte[])EsdStructure.CallDoneCode.Clone();

            var raw = RawPattern.Match(text);
            if (raw.Success)
                return Convert.FromHexString(raw.Groups[1].Value);

            var node = EsdExprText.Parse(text, Cat, argDef, out var error);
            if (node == null)
                throw Fail(l, offset + (error?.Position ?? 0), error?.Message ?? "ESD_Text_Unexpected");
            return EsdExpr.Encode(EsdExprText.Merge(old != null ? EsdExpr.Decode(old) : null, node));
        }

        // --- comments ---

        private void Note(object block, string text)
        {
            if (text != null)
                Comments[block] = text;
        }

        private readonly HashSet<object> Implicit = new(ReferenceEqualityComparer.Instance);

        private void Want(object block, object target)
        {
            if (Implicit.Contains(block))
                return;
            Comments.TryGetValue(block, out var want);
            var have = CurrentComment?.Invoke(target);
            if (string.IsNullOrEmpty(want)) want = null;
            if (string.IsNullOrEmpty(have)) have = null;
            if (want != have?.Replace("\r", ""))
                Result.Comments.Add((target, want));
        }

        /// <summary>A rebuilt or new machine: its blocks' comments as the script has them</summary>
        private void NewComments(Dictionary<long, ESD.State> m) => Walk(m, m);

        /// <summary>An unchanged machine kept as it was: the script's comments go onto its old blocks</summary>
        private void PairComments(Dictionary<long, ESD.State> read, Dictionary<long, ESD.State> old) => Walk(read, old);

        private void Walk(Dictionary<long, ESD.State> read, Dictionary<long, ESD.State> target)
        {
            void Cmds(List<ESD.CommandCall> a, List<ESD.CommandCall> b)
            {
                for (int i = 0; i < a.Count && i < b.Count; i++)
                    Want(a[i], b[i]);
            }

            void Conds(List<ESD.Condition> a, List<ESD.Condition> b, int depth)
            {
                if (depth > 64)
                    return;
                for (int i = 0; i < a.Count && i < b.Count; i++)
                {
                    Want(a[i], b[i]);
                    Cmds(a[i].PassCommands, b[i].PassCommands);
                    Conds(a[i].Subconditions, b[i].Subconditions, depth + 1);
                }
            }

            foreach (var (id, s) in read)
            {
                if (!target.TryGetValue(id, out var t))
                    continue;
                Want(s, t);
                Cmds(s.EntryCommands, t.EntryCommands);
                Cmds(s.WhileCommands, t.WhileCommands);
                Cmds(s.ExitCommands, t.ExitCommands);
                Conds(s.Conditions, t.Conditions, 0);
            }
        }
    }
}

/// <summary>
/// What EsdScript last wrote and read for each machine of one file, so a refill after an edit writes and checks only
/// the machines the edit touched. Entries are found by machine id and used only while the machine's fingerprint
/// (content and comments, EsdScript.Hash) and alias note match, so a stale or foreign entry is never used; Clear frees
/// them when the view moves to another file.
/// </summary>
public class EsdScriptCache
{
    internal class Entry
    {
        public ulong Hash;
        public string Note;

        // Its text as written (note lines, def, body; ends in a newline), its line count, and where its def and states are
        public string Text;
        public int Lines;
        public int DefLine;
        public List<(long State, int Line)> States;

        // Set once its piece of a whole script (EsdScript.Read's split) read back to it exactly: that piece, its
        // warnings and the machines it calls (lines from the piece's start)
        public string Piece;
        public List<EsdScriptError> Warnings;
        public List<(long Machine, int Line, int Column, string Name)> Calls;
    }

    internal EsdKindCatalog Cat;
    internal readonly Dictionary<long, Entry> Entries = new();

    /// <summary>Starts again when the catalogue (command names) changes</summary>
    internal void Use(EsdKindCatalog cat)
    {
        if (cat != Cat)
            Entries.Clear();
        Cat = cat;
    }

    public void Clear() => Entries.Clear();
}

/// <summary>Replaces a keyed dictionary's entries (a file's machines) in order, and puts the old ones back on undo</summary>
public class EsdDictContentOp<T> : IEsdOp
{
    private readonly Dictionary<long, T> Dict;
    private readonly List<KeyValuePair<long, T>> NewEntries;
    private List<KeyValuePair<long, T>> Old;

    public EsdDictContentOp(Dictionary<long, T> dict, IEnumerable<KeyValuePair<long, T>> entries)
    {
        Dict = dict;
        NewEntries = entries.ToList();
    }

    public void Do()
    {
        Old = Dict.ToList();
        Rebuild(NewEntries);
    }

    public void Undo() => Rebuild(Old);

    private void Rebuild(List<KeyValuePair<long, T>> entries)
    {
        Dict.Clear();
        Dict.TrimExcess();
        foreach (var kv in entries)
            Dict.Add(kv.Key, kv.Value);
    }
}
