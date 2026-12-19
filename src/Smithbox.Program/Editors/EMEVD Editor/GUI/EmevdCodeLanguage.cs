using StudioCore.Interface.CodeEditor;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// Highlighting for the EMEVD script (Framework/EmevdCode.cs): # comments to the line end, "strings" (raw bytes),
/// numbers (12, 0x1F, 1.5), the script's keywords, parameter slots (X0_4) as built-ins, and instruction calls (a name
/// followed by "("). No state carries over between lines.
/// </summary>
public sealed class EmevdCodeLanguage : CodeLanguage
{
    public static EmevdCodeLanguage Instance { get; } = new();

    public override string Name => "EMEVD";

    public override string LineCommentPrefix => "#";

    public static readonly string[] Keywords =
    {
        "event", "else", "switch", "default", "case", "pass", "break", "layer", "raw",
        "restart", "end"
    };

    private static readonly HashSet<string> KeywordSet = new(Keywords, StringComparer.Ordinal);

    private IReadOnlyList<CodeCompletionItem> Completions;

    public override IReadOnlyList<CodeCompletionItem> CompletionItems => Completions ??=
        Keywords.Select(k => new CodeCompletionItem(k, CodeCompletionKind.Keyword)).ToList();

    public override int Tokenize(string line, int state, List<CodeToken> tokens)
    {
        var len = line.Length;
        var i = 0;
        while (i < len)
        {
            var c = line[i];

            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            if (c == '#')
            {
                tokens.Add(new CodeToken(i, len - i, CodeTokenKind.Comment));
                return 0;
            }

            if (c == '"')
            {
                var j = i + 1;
                while (j < len && line[j] != '"')
                    j++;
                j = Math.Min(j + 1, len);
                tokens.Add(new CodeToken(i, j - i, CodeTokenKind.String));
                i = j;
                continue;
            }

            if (char.IsAsciiDigit(c) || c == '.' && i + 1 < len && char.IsAsciiDigit(line[i + 1]))
            {
                var j = i;
                if (c == '0' && j + 1 < len && line[j + 1] is 'x' or 'X')
                {
                    j += 2;
                    while (j < len && char.IsAsciiHexDigit(line[j]))
                        j++;
                }
                else
                {
                    while (j < len && (char.IsAsciiDigit(line[j]) || line[j] == '.'))
                        j++;
                    if (j < len && line[j] is 'e' or 'E')
                    {
                        j++;
                        if (j < len && line[j] is '+' or '-')
                            j++;
                        while (j < len && char.IsAsciiDigit(line[j]))
                            j++;
                    }
                    if (j < len && line[j] is 'f' or 'F')
                        j++;
                }
                tokens.Add(new CodeToken(i, j - i, CodeTokenKind.Number));
                i = j;
                continue;
            }

            if (char.IsLetter(c) || c == '_')
            {
                var j = i + 1;
                while (j < len && (char.IsLetterOrDigit(line[j]) || line[j] == '_'))
                    j++;
                var word = line.Substring(i, j - i);

                var kind = CodeTokenKind.Default;
                if (KeywordSet.Contains(word))
                    kind = CodeTokenKind.Keyword;
                else if (EmevdCodeNames.IsSlot(word))
                    kind = CodeTokenKind.Builtin;
                else
                {
                    var k = j;
                    while (k < len && line[k] is ' ' or '\t')
                        k++;
                    if (k < len && line[k] == '(')
                        kind = CodeTokenKind.Function;
                    else if (i > 0 && IsArgPosition(line, i))
                        kind = CodeTokenKind.Constant;
                }
                if (kind != CodeTokenKind.Default)
                    tokens.Add(new CodeToken(i, j - i, kind));
                i = j;
                continue;
            }

            if (c is '-' or '=' or '(' or ')' or ',' or ':' or '@')
            {
                tokens.Add(new CodeToken(i, 1, CodeTokenKind.Operator));
                i++;
                continue;
            }

            i++;
        }
        return 0;
    }

    /// <summary>A word inside an instruction's brackets (an enum value name)</summary>
    private static bool IsArgPosition(string line, int at)
    {
        var depth = 0;
        for (var k = 0; k < at; k++)
        {
            if (line[k] == '(')
                depth++;
            else if (line[k] == ')')
                depth--;
        }
        return depth > 0;
    }
}
