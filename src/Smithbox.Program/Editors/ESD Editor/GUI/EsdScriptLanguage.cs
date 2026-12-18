using StudioCore.Interface.CodeEditor;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// Highlighting for the ESD script (Framework/EsdScript.cs): # comments to the line end, "strings", numbers (12, 0x1F,
/// 1.5f), the script's keywords, its built-in names (argN, rN, CallStatus, CallDone, call) and calls (a name followed
/// by "("). No state carries over between lines.
/// </summary>
public sealed class EsdScriptLanguage : CodeLanguage
{
    public static EsdScriptLanguage Instance { get; } = new();

    public override string Name => "ESD";

    public override string LineCommentPrefix => "#";

    public static readonly string[] Keywords =
    {
        "def", "state", "if", "elif", "else", "always", "goto", "stop", "pass", "return", "while", "exit"
    };

    private static readonly HashSet<string> KeywordSet = new(Keywords, StringComparer.Ordinal);

    private IReadOnlyList<CodeCompletionItem> Completions;

    public override IReadOnlyList<CodeCompletionItem> CompletionItems => Completions ??=
        Keywords.Select(k => new CodeCompletionItem(k, CodeCompletionKind.Keyword))
            .Concat(new[] { "CallStatus", "CallDone" }.Select(b => new CodeCompletionItem(b, CodeCompletionKind.Builtin)))
            .ToList();

    public static bool IsBuiltin(string word) =>
        word is "CallStatus" or "CallDone" or "call"
        || word.Length > 3 && word.StartsWith("arg") && word.Skip(3).All(char.IsAsciiDigit)
        || word.Length == 2 && word[0] == 'r' && word[1] is >= '0' and <= '7';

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
                    j += line[j] == '\\' ? 2 : 1;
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
                else if (IsBuiltin(word))
                    kind = CodeTokenKind.Builtin;
                else
                {
                    var k = j;
                    while (k < len && line[k] is ' ' or '\t')
                        k++;
                    if (k < len && line[k] == '(')
                        kind = CodeTokenKind.Function;
                }
                if (kind != CodeTokenKind.Default)
                    tokens.Add(new CodeToken(i, j - i, kind));
                i = j;
                continue;
            }

            if (c is '+' or '-' or '*' or '/' or '=' or '!' or '<' or '>' or '&' or '|' or '(' or ')' or '[' or ']' or ',' or ':' or '.')
            {
                var j = i + 1;
                while (j < len && line[j] is '=' or '&' or '|' or '<' or '>')
                    j++;
                tokens.Add(new CodeToken(i, j - i, CodeTokenKind.Operator));
                i = j;
                continue;
            }

            i++;
        }
        return 0;
    }
}
