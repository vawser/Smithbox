namespace StudioCore.Interface.CodeEditor;

/// <summary>A bracket beside the caret, and the one that matches it (null: none within reach)</summary>
public readonly record struct CodeBracketPair(CodePosition Bracket, CodePosition? Match);

/// <summary>
/// Bracket matching: ( ) [ ] { }. Brackets inside strings and comments (by the highlighter's tokens) don't count, and a
/// bracket is matched with its own kind only, counting nesting of that kind. No ImGui.
/// </summary>
public static class CodeBrackets
{
    private const string Open = "([{";
    private const string Close = ")]}";

    /// <summary>How many lines a search goes past the bracket's line (each way), so a lone bracket in a huge file stays cheap</summary>
    public const int Reach = 3000;

    public static bool IsBracket(char c) => Open.IndexOf(c) >= 0 || Close.IndexOf(c) >= 0;

    /// <summary>Whether a column of a line is code: not in a string or comment token</summary>
    private static bool IsCode(IReadOnlyList<CodeToken> tokens, int column)
    {
        foreach (var t in tokens)
        {
            if (t.Start > column)
                break;
            if (column < t.End)
                return t.Kind is not (CodeTokenKind.String or CodeTokenKind.Comment);
        }
        return true;
    }

    /// <summary>
    /// The bracket beside a caret and its match: the character before the caret if it's a bracket, else the one after.
    /// Null when neither is a bracket in code.
    /// </summary>
    public static CodeBracketPair? Find(CodeDocument doc, CodeHighlighter highlighter, CodePosition caret, int reach = Reach)
    {
        if (caret.Line < 0 || caret.Line >= doc.LineCount)
            return null;
        var text = doc.GetLine(caret.Line);
        var tokens = highlighter?.GetTokens(caret.Line) ?? Array.Empty<CodeToken>();

        foreach (var column in new[] { caret.Column - 1, caret.Column })
        {
            if (column < 0 || column >= text.Length || !IsBracket(text[column]) || !IsCode(tokens, column))
                continue;
            var at = new CodePosition(caret.Line, column);
            return new CodeBracketPair(at, MatchOf(doc, highlighter, at, reach));
        }
        return null;
    }

    /// <summary>The bracket matching the one at a position (null if none within reach, or it isn't a bracket)</summary>
    public static CodePosition? MatchOf(CodeDocument doc, CodeHighlighter highlighter, CodePosition at, int reach = Reach)
    {
        var text = doc.GetLine(at.Line);
        if (at.Column < 0 || at.Column >= text.Length)
            return null;
        var c = text[at.Column];
        var open = Open.IndexOf(c);
        var close = Close.IndexOf(c);
        if (open < 0 && close < 0)
            return null;

        var forward = open >= 0;
        var self = c;
        var other = forward ? Close[open] : Open[close];
        var depth = 0;

        var line = at.Line;
        var lastLine = forward ? Math.Min(doc.LineCount - 1, at.Line + reach) : Math.Max(0, at.Line - reach);
        var column = at.Column + (forward ? 1 : -1);
        while (true)
        {
            var s = doc.GetLine(line);
            IReadOnlyList<CodeToken> tokens = null;
            for (; forward ? column < s.Length : column >= 0; column += forward ? 1 : -1)
            {
                var ch = s[column];
                if (ch != self && ch != other)
                    continue;
                tokens ??= highlighter?.GetTokens(line) ?? Array.Empty<CodeToken>();
                if (!IsCode(tokens, column))
                    continue;
                if (ch == self)
                    depth++;
                else if (depth == 0)
                    return new CodePosition(line, column);
                else
                    depth--;
            }

            if (line == lastLine)
                return null;
            line += forward ? 1 : -1;
            column = forward ? 0 : doc.GetLineLength(line) - 1;
        }
    }
}
