using SoulsFormats;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>A problem in the script text: 0-based line and column, a localisation key and its args</summary>
public record EmevdCodeError(int Line, int Column, string Key, params object[] Args);

/// <summary>A file written as a script, with where each event and instruction landed</summary>
public class EmevdCodeText
{
    public string Text = "";

    /// <summary>Event → the line of its header</summary>
    public Dictionary<EMEVD.Event, int> EventLines = new(ReferenceEqualityComparer.Instance);

    /// <summary>(event, instruction index) → its line</summary>
    public Dictionary<(EMEVD.Event Event, int Index), int> InstructionLines = new();

    /// <summary>Line → the event and instruction written on it (header lines: index -1)</summary>
    public Dictionary<int, (EMEVD.Event Event, int Index)> LineBlocks = new();
}

/// <summary>An event's content: what a script apply sets on an event object it keeps</summary>
public class EmevdEventContent
{
    public EMEVD.Event Event;
    public long Id;
    public EMEVD.Event.RestBehaviorType Rest;
    public List<EMEVD.Instruction> Instructions;
    public List<EMEVD.Parameter> Parameters;

    public static EmevdEventContent Of(EMEVD.Event ev) => new()
    {
        Event = ev,
        Id = ev.ID,
        Rest = ev.RestBehavior,
        Instructions = ev.Instructions,
        Parameters = ev.Parameters,
    };

    public void Apply()
    {
        Event.ID = Id;
        Event.RestBehavior = Rest;
        Event.Instructions = Instructions;
        Event.Parameters = Parameters;
    }
}

/// <summary>A script read back: the file's new event list, or the first error</summary>
public class EmevdCodeResult
{
    public EmevdCodeError Error;
    public List<EmevdCodeError> Warnings = new();

    /// <summary>The file's events in script order: kept objects, and new ones</summary>
    public List<EMEVD.Event> Events = new();

    /// <summary>Kept event objects whose content changes: old and new content</summary>
    public List<(EmevdEventContent Old, EmevdEventContent New)> Changes = new();

    public int Rebuilt, Added, Removed;
    public bool OrderChanged;
    public bool Changed => Rebuilt + Added + Removed > 0 || OrderChanged;

    /// <summary>Blocks (EMEVD.Event, EMEVD.Instruction) whose comment the script changes; "" clears one</summary>
    public List<(object Block, string Text)> Comments = new();
}

/// <summary>
/// The script names of a game's instructions and enum values (from its layouts): PascalCase identifiers made from the
/// English names, e.g. "SKIP IF Event Flag" → SkipIfEventFlag. A name two instructions would share is given to
/// neither; every instruction can also be written i&lt;bank&gt;_&lt;id&gt;.
/// </summary>
public sealed class EmevdCodeNames
{
    private static readonly ConditionalWeakTable<EmevdCatalog, EmevdCodeNames> Cache = new();
    private static readonly EmevdCodeNames Empty = new(null);

    private readonly Dictionary<(int Bank, int Id), string> NameOf = new();
    private readonly Dictionary<string, EmevdInstrDef> DefOf = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (Dictionary<long, string> Names, Dictionary<string, long> Values)> EnumNames = new();
    private readonly EmevdCatalog Catalog;

    public static EmevdCodeNames For(EmevdCatalog catalog) => catalog == null ? Empty : Cache.GetValue(catalog, c => new EmevdCodeNames(c));

    private EmevdCodeNames(EmevdCatalog catalog)
    {
        Catalog = catalog;
        if (catalog == null)
            return;

        var taken = new Dictionary<string, List<EmevdInstrDef>>(StringComparer.Ordinal);
        foreach (var cls in catalog.Classes.Values)
        {
            foreach (var def in cls.Instructions.Values)
            {
                var name = def.HasName ? Ident(def.Name) : null;
                if (name == null || IsReserved(name))
                    continue;
                if (!taken.TryGetValue(name, out var list))
                    taken[name] = list = new();
                list.Add(def);
            }
        }

        foreach (var (name, defs) in taken)
        {
            if (defs.Count != 1)
                continue;
            NameOf[(defs[0].Bank, defs[0].ID)] = name;
            DefOf[name] = defs[0];
        }

        foreach (var (key, e) in catalog.Enums)
        {
            var names = new Dictionary<long, string>();
            var values = new Dictionary<string, long>(StringComparer.Ordinal);
            var seen = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var (value, text) in e.Values)
            {
                var id = Ident(text);
                if (id != null)
                    seen[id] = seen.GetValueOrDefault(id) + 1;
            }
            foreach (var (value, text) in e.Values)
            {
                var id = Ident(text);
                if (id == null || seen[id] != 1 || IsReserved(id) || IsSlot(id))
                    continue;
                names[value] = id;
                values[id] = value;
            }
            EnumNames[key] = (names, values);
        }
    }

    /// <summary>Words the script itself uses</summary>
    public static bool IsReserved(string word) => word is "event" or "else" or "switch" or "default" or "case" or "pass"
        or "break" or "layer" or "raw" || ParseFallback(word) != null;

    /// <summary>X&lt;source&gt;_&lt;size&gt;: an event parameter slot</summary>
    public static bool IsSlot(string word) => ParseSlot(word) != null;

    public static (long Source, int Size)? ParseSlot(string word)
    {
        if (word.Length < 4 || word[0] != 'X')
            return null;
        var us = word.IndexOf('_');
        if (us < 2 || us == word.Length - 1)
            return null;
        if (!long.TryParse(word.AsSpan(1, us - 1), NumberStyles.None, CultureInfo.InvariantCulture, out var source)
            || !int.TryParse(word.AsSpan(us + 1), NumberStyles.None, CultureInfo.InvariantCulture, out var size) || size <= 0)
            return null;
        return (source, size);
    }

    public static string Fallback(int bank, int id) => $"i{bank}_{id}";

    public static (int Bank, int Id)? ParseFallback(string word)
    {
        if (word.Length < 4 || word[0] != 'i')
            return null;
        var us = word.IndexOf('_');
        if (us < 2 || us == word.Length - 1)
            return null;
        if (!int.TryParse(word.AsSpan(1, us - 1), NumberStyles.None, CultureInfo.InvariantCulture, out var bank)
            || !int.TryParse(word.AsSpan(us + 1), NumberStyles.None, CultureInfo.InvariantCulture, out var id))
            return null;
        return (bank, id);
    }

    /// <summary>
    /// A PascalCase identifier from an English name: words split at anything but ASCII letters and digits, an
    /// all-capitals word (SKIP, IF, AND) written as a word (Skip, If, And). Null when nothing usable is left, or the
    /// name has letters that aren't ASCII (an untranslated name).
    /// </summary>
    public static string Ident(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        var sb = new StringBuilder(text.Length);
        var i = 0;
        while (i < text.Length)
        {
            var c = text[i];
            if (char.IsLetter(c) && !char.IsAscii(c))
                return null;
            if (!char.IsAsciiLetterOrDigit(c))
            {
                i++;
                continue;
            }

            var j = i;
            while (j < text.Length && char.IsAsciiLetterOrDigit(text[j]))
                j++;
            var word = text[i..j];
            var letters = word.Where(char.IsAsciiLetter).ToList();
            if (letters.Count > 1 && letters.All(char.IsAsciiLetterUpper))
                word = word[0] + word[1..].ToLowerInvariant();
            sb.Append(char.ToUpperInvariant(word[0]));
            sb.Append(word, 1, word.Length - 1);
            i = j;
        }

        if (sb.Length == 0 || !char.IsAsciiLetter(sb[0]))
            return null;
        return sb.ToString();
    }

    /// <summary>The script name of an instruction: its own name when unique, else i&lt;bank&gt;_&lt;id&gt;</summary>
    public string Name(int bank, int id) => NameOf.TryGetValue((bank, id), out var name) ? name : Fallback(bank, id);

    /// <summary>The layout a script name stands for (null: unknown), and its bank and ID (also when it has no layout)</summary>
    public (int Bank, int Id)? Key(string name, out EmevdInstrDef def)
    {
        if (DefOf.TryGetValue(name, out def))
            return (def.Bank, def.ID);
        if (ParseFallback(name) is { } key)
        {
            def = Catalog?.Find(key.Bank, key.Id);
            return key;
        }
        def = null;
        return null;
    }

    /// <summary>Every named instruction, for autocomplete</summary>
    public IEnumerable<(string Name, EmevdInstrDef Def)> Named => DefOf.Select(p => (p.Key, p.Value));

    /// <summary>Every enum value name, for autocomplete and highlighting</summary>
    public IEnumerable<(string Name, string Enum)> EnumValues =>
        EnumNames.SelectMany(e => e.Value.Values.Keys.Select(n => (n, e.Key)));

    public string EnumValueName(string enumKey, long value) =>
        enumKey != null && EnumNames.TryGetValue(enumKey, out var e) && e.Names.TryGetValue(value, out var name) ? name : null;

    public long? EnumValue(string enumKey, string name) =>
        enumKey != null && EnumNames.TryGetValue(enumKey, out var e) && e.Values.TryGetValue(name, out var value) ? value : null;
}

/// <summary>
/// An EMEVD file as a script, and the script read back (Claude/Documentation/EMEVD and ESD.md §1.5). Pure: the gate
/// tool (Claude/Tools/EmevdEditorCheck code) runs it over every vanilla file.
///
/// <code>
/// # the event's comment
/// event 11002800 restart:                       # its name (show only)
///     IfEventFlag(Main, On, EventFlag, X0_4)    # X&lt;source&gt;_&lt;size&gt;: an event parameter
///     SkipIfConditionGroupStateUncompiled(Pass, And01):   # a skip C-block: the count is left out
///         SetEventFlag(X4_4, On)
///         SkipIfEventFlag(break, On, ...)       # a skip to the end of the block it is in (break 2: two blocks)
///     else:                                     # 1000[03] Skip Unconditionally over the else part
///         WaitFixedTimeSeconds(1.5)
///     GotoIfEventFlag(3, On, ...):              # a goto C-block, up to its label
///         ...
///     Label3()
///     switch:                                   # a dispatch table: gotos, default part, one case per label
///         GotoIf...(5, ...)
///         GotoIf...(6, ...)
///     default:
///         ...
///     case:
///         Label5()
///         ...
///     raw(2003, 66, "01000000", X0_4@0)         # bytes as stored, with the parameters writing them
///     EndUnconditionally(End) layer 3           # an instruction's layer
/// </code>
/// Skip counts of C-blocks, else parts and breaks are worked out on reading (EmevdStructure.Compile); other skips keep
/// the count written. Instruction names are EmevdCodeNames'; enum args can be written by value name.
/// </summary>
public static partial class EmevdCode
{
    public const string Indent = "    ";

    public static string RestName(EMEVD.Event.RestBehaviorType rest) => rest.ToString().ToLowerInvariant();

    // ---------------------------------------------------------------- arg values

    /// <summary>One arg as the script holds it</summary>
    private struct ArgValue
    {
        public bool IsFloat;
        public long Int;
        public float Float;
    }

    /// <summary>The arg layout of an instruction used with n args, as EmevdDecoded.Decode would read it, or null</summary>
    private static List<EmevdArgDef> FormFor(EmevdInstrDef def, int n)
    {
        if (def == null)
            return null;

        if (def.RepeatLastArg && def.Args.Count > 0)
        {
            if (n < def.Args.Count)
                return null;
            var list = def.Args.ToList();
            while (list.Count < n)
                list.Add(def.Args[^1]);
            return list;
        }

        var required = def.Args.TakeWhile(a => !a.Optional).Count();
        if (n < required || n > def.Args.Count)
            return null;
        return def.Args.Take(n).ToList();
    }

    /// <summary>Packs values into arg bytes (padding zero). -1, or the index of a value out of its type's range.</summary>
    private static byte[] Pack(List<EmevdArgType> types, List<ArgValue> values, out int bad)
    {
        bad = -1;
        var (offsets, size) = EmevdDecoded.Offsets(types);
        var data = new byte[size];

        for (var i = 0; i < types.Count; i++)
        {
            byte[] bytes;
            if (types[i] == EmevdArgType.F32)
            {
                bytes = EmevdDecoded.EncodeFloat(values[i].IsFloat ? values[i].Float : values[i].Int);
            }
            else if (values[i].IsFloat || !EmevdDecoded.EncodeInt(types[i], values[i].Int, out bytes))
            {
                bad = i;
                return null;
            }
            bytes.CopyTo(data, offsets[i]);
        }

        return data;
    }

    private static string FloatText(float f)
    {
        var s = f.ToString("R", CultureInfo.InvariantCulture);
        if (s.IndexOfAny(new[] { '.', 'E', 'e' }) < 0)
            s += ".0";
        return s;
    }

    private static string HexText(byte[] data) => data == null || data.Length == 0 ? "" : Convert.ToHexString(data);

    // ---------------------------------------------------------------- writing

    /// <summary>
    /// The whole file as a script. comment gives a block's comment (null: none); eventNote an event's name, written
    /// after its header as a comment for show.
    /// </summary>
    public static EmevdCodeText Write(EMEVD emevd, EmevdCatalog catalog, Func<object, string> comment = null, Func<EMEVD.Event, string> eventNote = null)
    {
        var w = new Writer
        {
            Catalog = catalog,
            Names = EmevdCodeNames.For(catalog),
            Comment = comment,
            EventNote = eventNote,
        };

        var first = true;
        foreach (var ev in emevd.Events)
        {
            if (!first)
                w.Blank();
            first = false;
            w.Event(ev);
        }

        w.Result.Text = w.Sb.ToString();
        return w.Result;
    }

    /// <summary>How an instruction's flow arg is written</summary>
    private enum FlowArg { Shown, Omitted, Break }

    private class Writer
    {
        public EmevdCatalog Catalog;
        public EmevdCodeNames Names;
        public Func<object, string> Comment;
        public Func<EMEVD.Event, string> EventNote;

        public readonly StringBuilder Sb = new();
        public readonly EmevdCodeText Result = new();
        private int LineNo;

        private EMEVD.Event Ev;
        private EmevdScript Script;
        private List<EMEVD.Parameter>[] ParamsOf;

        public void Blank()
        {
            Sb.Append('\n');
            LineNo++;
        }

        private void Line(int depth, string text)
        {
            for (var i = 0; i < depth; i++)
                Sb.Append(Indent);
            Sb.Append(text);
            Sb.Append('\n');
            LineNo++;
        }

        private void CommentLines(int depth, object block)
        {
            var text = Comment?.Invoke(block);
            if (text == null)
                return;
            foreach (var l in text.Replace("\r", "").Split('\n'))
                Line(depth, l.Length > 0 ? "# " + l : "#");
        }

        public void Event(EMEVD.Event ev)
        {
            Ev = ev;
            Script = EmevdScript.Build(Catalog, ev);
            ParamsOf = new List<EMEVD.Parameter>[ev.Instructions.Count];
            for (var i = 0; i < ParamsOf.Length; i++)
                ParamsOf[i] = new();
            foreach (var p in ev.Parameters)
            {
                // A parameter pointing at no instruction can't be written: the fill's read-back check reports it
                if (p.InstructionIndex >= 0 && p.InstructionIndex < ParamsOf.Length)
                    ParamsOf[p.InstructionIndex].Add(p);
            }

            CommentLines(0, ev);
            var header = $"event {ev.ID.ToString(CultureInfo.InvariantCulture)} {RestName(ev.RestBehavior)}:";
            var note = EventNote?.Invoke(ev);
            if (!string.IsNullOrWhiteSpace(note))
                header += "  # " + note.Replace("\r", " ").Replace("\n", " ");
            Result.EventLines[ev] = LineNo;
            Result.LineBlocks[LineNo] = (ev, -1);
            Line(0, header);

            Nodes(EmevdStructure.Decompile(Script), 1);
        }

        private void Nodes(List<EmevdNode> nodes, int depth)
        {
            if (nodes.Count == 0)
            {
                Line(depth, "pass");
                return;
            }
            foreach (var n in nodes)
                Node(n, depth);
        }

        private void Node(EmevdNode n, int depth)
        {
            foreach (var c in n.Conditions)
                Instr(c, depth, FlowArg.Shown, 0, "", "");

            switch (n.Kind)
            {
                case EmevdNodeKind.Line:
                {
                    var exit = n.ExitLevel >= 0 && Script.Lines[n.Line].Kind == EmevdBlockKind.Skip;
                    Instr(n.Line, depth, exit ? FlowArg.Break : FlowArg.Shown, n.ExitLevel, "", "");
                    break;
                }
                case EmevdNodeKind.Skip:
                    Instr(n.Line, depth, FlowArg.Omitted, 0, "", ":");
                    Nodes(n.Body, depth + 1);
                    if (n.ElseLine >= 0)
                    {
                        Instr(n.ElseLine, depth, FlowArg.Omitted, 0, "else ", ":", skipElse: true);
                        Nodes(n.Else, depth + 1);
                    }
                    break;
                case EmevdNodeKind.Goto:
                    Instr(n.Line, depth, FlowArg.Shown, 0, "", ":");
                    Nodes(n.Body, depth + 1);
                    if (n.ElseLine >= 0)
                    {
                        Instr(n.ElseLine, depth, FlowArg.Shown, 0, "else ", ":");
                        Nodes(n.Else, depth + 1);
                    }
                    break;
                case EmevdNodeKind.Switch:
                    Line(depth, "switch:");
                    Instr(n.Line, depth + 1, FlowArg.Shown, 0, "", "");
                    foreach (var b in n.Body)
                        Node(b, depth + 1);
                    if (n.Default.Count > 0)
                    {
                        Line(depth, "default:");
                        Nodes(n.Default, depth + 1);
                    }
                    foreach (var part in n.Cases)
                    {
                        Line(depth, "case:");
                        Nodes(part, depth + 1);
                    }
                    break;
            }
        }

        /// <summary>
        /// One instruction line. A skip-else whose instruction is the plain Skip Unconditionally (no other args, no
        /// layer) is written "else:".
        /// </summary>
        private void Instr(int index, int depth, FlowArg flow, int exitLevel, string prefix, string suffix, bool skipElse = false)
        {
            var line = Script.Lines[index];
            CommentLines(depth, line.Instr);
            Result.InstructionLines[(Ev, index)] = LineNo;
            Result.LineBlocks[LineNo] = (Ev, index);

            var text = InstrText(line, ParamsOf[index], flow, exitLevel, out _);
            if (skipElse && text == $"{Names.Name(line.Instr.Bank, line.Instr.ID)}()")
                text = "";
            Line(depth, prefix.Length > 0 && text.Length == 0 ? prefix.TrimEnd() + suffix : prefix + text + suffix);
        }

        /// <summary>
        /// Name(args) with its layer, or raw(bank, id, "hex", parameters) when the named form wouldn't give the exact
        /// bytes and parameters back (no layout, bytes that fit no form, a parameter off an arg, two on one arg, a
        /// float that isn't a plain number, nonzero padding).
        /// </summary>
        public string InstrText(EmevdLine line, List<EMEVD.Parameter> parameters, FlowArg flow, int exitLevel, out bool raw)
        {
            var instr = line.Instr;
            var layer = instr.Layer is uint l ? $" layer {l.ToString(CultureInfo.InvariantCulture)}" : "";
            var named = Named(line, parameters, flow, exitLevel);
            raw = named == null;
            if (named != null)
                return named + layer;

            var sb = new StringBuilder();
            sb.Append($"raw({instr.Bank}, {instr.ID}, \"{HexText(instr.ArgData)}\"");
            foreach (var p in parameters)
                sb.Append($", {EmevdScript.SlotName(p.SourceStartByte, p.ByteCount)}@{p.TargetStartByte}");
            sb.Append(')');
            return sb + layer;
        }

        private string Named(EmevdLine line, List<EMEVD.Parameter> parameters, FlowArg flow, int exitLevel)
        {
            var d = line.Decoded;
            if (d?.Def == null || !d.Fits)
                return null;

            var byOffset = new Dictionary<long, EMEVD.Parameter>();
            foreach (var p in parameters)
            {
                if (!d.Args.Any(a => a.Offset == p.TargetStartByte) || !byOffset.TryAdd(p.TargetStartByte, p))
                    return null;
            }

            // The named form must pack back to the very bytes
            var form = FormFor(d.Def, d.Args.Count);
            if (form == null)
                return null;
            var values = d.Args.Select(a => new ArgValue { IsFloat = a.IsFloat, Int = a.Int, Float = a.Float }).ToList();
            var packed = Pack(d.Args.Select(a => a.Type).ToList(), values, out _);
            if (packed == null || !packed.AsSpan().SequenceEqual(line.Instr.ArgData ?? Array.Empty<byte>()))
                return null;

            var parts = new List<string>(d.Args.Count);
            foreach (var a in d.Args)
            {
                var isFlow = a.Offset == line.FlowArgOffset;
                if (isFlow && flow == FlowArg.Omitted)
                    continue;
                if (isFlow && flow == FlowArg.Break)
                {
                    parts.Add(exitLevel > 0 ? $"break {exitLevel + 1}" : "break");
                    continue;
                }

                string value;
                if (a.IsFloat)
                {
                    if (!float.IsFinite(a.Float))
                        return null;
                    value = FloatText(a.Float);
                    if (BitConverter.SingleToInt32Bits(float.Parse(value, CultureInfo.InvariantCulture)) != BitConverter.SingleToInt32Bits(a.Float))
                        return null;
                }
                else
                {
                    value = Names.EnumValueName(a.Def.EnumKey, a.Int) ?? a.Int.ToString(CultureInfo.InvariantCulture);
                }

                if (byOffset.TryGetValue(a.Offset, out var p))
                {
                    var slot = EmevdScript.SlotName(p.SourceStartByte, p.ByteCount);
                    var zero = a.IsFloat ? BitConverter.SingleToInt32Bits(a.Float) == 0 : a.Int == 0;
                    value = zero ? slot : $"{slot}={value}";
                }

                parts.Add(value);
            }

            return $"{Names.Name(line.Instr.Bank, line.Instr.ID)}({string.Join(", ", parts)})";
        }
    }
}
