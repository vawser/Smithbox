namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// Lua 5.1, as used by FromSoftware AI scripts and Havok Script (HKS).
///
/// Line states: 0 = normal; n &gt; 0 = inside a long string <c>[==[</c> of level n - 1; n &lt; 0 = inside a long comment
/// <c>--[==[</c> of level -n - 1. Ordinary strings end at the line end when they are not closed.
///
/// Identifiers are coloured as keywords, standard library names, function calls (followed by "("), or constants
/// (ALL_CAPS names such as TARGET_ENE_0, which the AI scripts use for their many enum values).
/// </summary>
public sealed class LuaLanguage : CodeLanguage
{
    public static LuaLanguage Instance { get; } = new();

    public override string Name => "Lua";

    public override string LineCommentPrefix => "--";

    /// <summary>
    /// Folds by blocks: function, if, for, while, do and repeat to their end or until, and { to }. An if folds in parts
    /// (if to else / elseif, else to end). The closing line stays shown. Words and braces in strings and comments don't
    /// count. When the blocks don't balance (an end too many, or one missing: mid-typing, say) this returns null, and the
    /// text folds by indentation until they do.
    /// </summary>
    public override IReadOnlyDictionary<int, int> FoldRegions(CodeDocument doc, CodeHighlighter highlighter)
    {
        var regions = new Dictionary<int, int>();
        var stack = new List<(string Kind, int Line)>();
        var loopsWaitingForDo = 0;

        void Add(int header, int last)
        {
            if (last > header && (!regions.TryGetValue(header, out var end) || end < last))
                regions[header] = last;
        }

        bool Close(int line, Func<string, bool> opens)
        {
            if (stack.Count == 0 || !opens(stack[^1].Kind))
                return false;
            Add(stack[^1].Line, line - 1);
            stack.RemoveAt(stack.Count - 1);
            return true;
        }

        for (var l = 0; l < doc.LineCount; l++)
        {
            var text = doc.GetLine(l);
            foreach (var t in highlighter.GetTokens(l))
            {
                if (t.Kind == CodeTokenKind.Keyword)
                {
                    switch (text.Substring(t.Start, t.Length))
                    {
                        case "function":
                        case "if":
                        case "repeat":
                            stack.Add((text.Substring(t.Start, t.Length), l));
                            break;
                        case "for":
                        case "while":
                            stack.Add((text.Substring(t.Start, t.Length), l));
                            loopsWaitingForDo++;
                            break;
                        case "do":
                            // The do of a for or while opens nothing more; a do on its own is a block
                            if (loopsWaitingForDo > 0)
                                loopsWaitingForDo--;
                            else
                                stack.Add(("do", l));
                            break;
                        case "else":
                        case "elseif":
                            if (stack.Count == 0 || stack[^1].Kind != "if")
                                return null;
                            Add(stack[^1].Line, l - 1);
                            stack[^1] = ("if", l);
                            break;
                        case "end":
                            if (!Close(l, k => k is "function" or "if" or "for" or "while" or "do"))
                                return null;
                            break;
                        case "until":
                            if (!Close(l, k => k == "repeat"))
                                return null;
                            break;
                    }
                }
                else if (t.Kind == CodeTokenKind.Operator)
                {
                    for (var i = t.Start; i < t.End; i++)
                    {
                        if (text[i] == '{')
                            stack.Add(("{", l));
                        else if (text[i] == '}' && !Close(l, k => k == "{"))
                            return null;
                    }
                }
            }
        }
        return stack.Count == 0 ? regions : null;
    }

    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "and", "break", "do", "else", "elseif", "end", "false", "for", "function", "if", "in", "local", "nil", "not",
        "or", "repeat", "return", "then", "true", "until", "while"
    };

    private static readonly HashSet<string> Builtins = new(StringComparer.Ordinal)
    {
        "self", "_G", "_VERSION",
        "assert", "collectgarbage", "dofile", "error", "getfenv", "getmetatable", "ipairs", "load", "loadfile",
        "loadstring", "module", "next", "pairs", "pcall", "print", "rawequal", "rawget", "rawset", "require",
        "select", "setfenv", "setmetatable", "tonumber", "tostring", "type", "unpack", "xpcall",
        "coroutine", "debug", "io", "math", "os", "package", "string", "table"
    };

    private IReadOnlyList<CodeCompletionItem> Completions;

    public override IReadOnlyList<CodeCompletionItem> CompletionItems => Completions ??=
        Keywords.Select(k => new CodeCompletionItem(k, CodeCompletionKind.Keyword))
            .Concat(Builtins.Select(b => new CodeCompletionItem(b, CodeCompletionKind.Builtin)))
            .ToList();

    public override int Tokenize(string line, int state, List<CodeToken> tokens)
    {
        var len = line.Length;
        var i = 0;

        // Continue a long string or comment from the previous line
        if (state != 0)
        {
            var kind = state < 0 ? CodeTokenKind.Comment : CodeTokenKind.String;
            var level = Math.Abs(state) - 1;
            var end = FindLongClose(line, 0, level);
            if (end < 0)
            {
                if (len > 0)
                    tokens.Add(new CodeToken(0, len, kind));
                return state;
            }
            tokens.Add(new CodeToken(0, end, kind));
            i = end;
        }

        while (i < len)
        {
            var c = line[i];

            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            // Comments: --[[ long ]] or to the end of the line
            if (c == '-' && i + 1 < len && line[i + 1] == '-')
            {
                if (i + 2 < len && TryLongOpen(line, i + 2, out var level, out var openLength))
                {
                    var end = FindLongClose(line, i + 2 + openLength, level);
                    if (end < 0)
                    {
                        tokens.Add(new CodeToken(i, len - i, CodeTokenKind.Comment));
                        return -(level + 1);
                    }
                    tokens.Add(new CodeToken(i, end - i, CodeTokenKind.Comment));
                    i = end;
                    continue;
                }

                tokens.Add(new CodeToken(i, len - i, CodeTokenKind.Comment));
                return 0;
            }

            // Long strings: [[ ... ]], [==[ ... ]==]
            if (c == '[' && TryLongOpen(line, i, out var strLevel, out var strOpen))
            {
                var end = FindLongClose(line, i + strOpen, strLevel);
                if (end < 0)
                {
                    tokens.Add(new CodeToken(i, len - i, CodeTokenKind.String));
                    return strLevel + 1;
                }
                tokens.Add(new CodeToken(i, end - i, CodeTokenKind.String));
                i = end;
                continue;
            }

            // Quoted strings, with backslash escapes
            if (c == '"' || c == '\'')
            {
                var j = i + 1;
                while (j < len)
                {
                    if (line[j] == '\\')
                    {
                        j += 2;
                        continue;
                    }
                    if (line[j] == c)
                    {
                        j++;
                        break;
                    }
                    j++;
                }
                j = Math.Min(j, len);
                tokens.Add(new CodeToken(i, j - i, CodeTokenKind.String));
                i = j;
                continue;
            }

            // Numbers: 12, 3.5, .5, 1e-3, 0x1F
            if (char.IsAsciiDigit(c) || (c == '.' && i + 1 < len && char.IsAsciiDigit(line[i + 1])))
            {
                var j = ScanNumber(line, i);
                tokens.Add(new CodeToken(i, j - i, CodeTokenKind.Number));
                i = j;
                continue;
            }

            // Names
            if (char.IsAsciiLetter(c) || c == '_')
            {
                var j = i + 1;
                while (j < len && (char.IsAsciiLetterOrDigit(line[j]) || line[j] == '_'))
                    j++;

                var word = line.Substring(i, j - i);
                var kind = Classify(word, line, j);
                if (kind != CodeTokenKind.Default)
                    tokens.Add(new CodeToken(i, j - i, kind));
                i = j;
                continue;
            }

            // Anything else outside strings and comments (a stray non-ASCII letter, say) keeps the default colour
            if (!IsOperatorChar(c))
            {
                i++;
                continue;
            }

            // Operators and punctuation, as one run up to anything that starts another token
            {
                var j = i + 1;
                while (j < len && IsOperatorChar(line[j]) && !StartsToken(line, j))
                    j++;
                tokens.Add(new CodeToken(i, j - i, CodeTokenKind.Operator));
                i = j;
            }
        }

        return 0;
    }

    private static CodeTokenKind Classify(string word, string line, int after)
    {
        if (Keywords.Contains(word))
            return CodeTokenKind.Keyword;
        if (Builtins.Contains(word))
            return CodeTokenKind.Builtin;

        var k = after;
        while (k < line.Length && (line[k] == ' ' || line[k] == '\t'))
            k++;
        if (k < line.Length && line[k] == '(')
            return CodeTokenKind.Function;

        if (IsConstantName(word))
            return CodeTokenKind.Constant;

        return CodeTokenKind.Default;
    }

    /// <summary>
    /// ALL_CAPS (with digits and underscores) and at least two characters, one of them a letter.
    /// </summary>
    private static bool IsConstantName(string word)
    {
        if (word.Length < 2)
            return false;

        var letter = false;
        foreach (var ch in word)
        {
            if (char.IsAsciiLetterLower(ch))
                return false;
            if (char.IsAsciiLetterUpper(ch))
                letter = true;
        }
        return letter;
    }

    private static bool IsOperatorChar(char c)
    {
        return c is '+' or '-' or '*' or '/' or '%' or '^' or '#' or '=' or '~' or '<' or '>' or '(' or ')' or '{'
            or '}' or '[' or ']' or ';' or ':' or ',' or '.' or '&' or '|' or '!';
    }

    /// <summary>
    /// An operator character that begins a comment, long string or number instead.
    /// </summary>
    private static bool StartsToken(string line, int j)
    {
        var c = line[j];
        if (c == '-' && j + 1 < line.Length && line[j + 1] == '-')
            return true;
        if (c == '[' && TryLongOpen(line, j, out _, out _))
            return true;
        // ".5" is a number, but "..5" is the concatenation operator then 5
        if (c == '.' && j + 1 < line.Length && char.IsAsciiDigit(line[j + 1]) && line[j - 1] != '.')
            return true;
        return false;
    }

    private static int ScanNumber(string line, int i)
    {
        var len = line.Length;
        var j = i;

        if (line[j] == '0' && j + 1 < len && (line[j + 1] == 'x' || line[j + 1] == 'X'))
        {
            j += 2;
            while (j < len && (char.IsAsciiHexDigit(line[j]) || line[j] == '.'))
                j++;
            if (j < len && (line[j] == 'p' || line[j] == 'P'))
                j = ScanExponent(line, j);
            return j;
        }

        while (j < len && (char.IsAsciiDigit(line[j]) || line[j] == '.'))
            j++;
        if (j < len && (line[j] == 'e' || line[j] == 'E'))
            j = ScanExponent(line, j);
        return j;
    }

    private static int ScanExponent(string line, int j)
    {
        var k = j + 1;
        if (k < line.Length && (line[k] == '+' || line[k] == '-'))
            k++;
        if (k >= line.Length || !char.IsAsciiDigit(line[k]))
            return j;
        while (k < line.Length && char.IsAsciiDigit(line[k]))
            k++;
        return k;
    }

    /// <summary>
    /// A long bracket opening at <paramref name="at"/>: '[', any number of '=', '['.
    /// </summary>
    private static bool TryLongOpen(string line, int at, out int level, out int length)
    {
        level = 0;
        length = 0;
        if (at >= line.Length || line[at] != '[')
            return false;

        var j = at + 1;
        while (j < line.Length && line[j] == '=')
            j++;
        if (j >= line.Length || line[j] != '[')
            return false;

        level = j - at - 1;
        length = j - at + 1;
        return true;
    }

    /// <summary>
    /// The index just after the closing long bracket of the given level, searching from <paramref name="from"/>,
    /// or -1 when the line doesn't close it.
    /// </summary>
    private static int FindLongClose(string line, int from, int level)
    {
        var close = "]" + new string('=', level) + "]";
        var idx = line.IndexOf(close, Math.Min(from, line.Length), StringComparison.Ordinal);
        return idx < 0 ? -1 : idx + close.Length;
    }
}
