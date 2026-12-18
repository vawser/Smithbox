namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// HTML-style markup, as in game text (FMG): tags such as &lt;font color="#C0C0C0"&gt;, &lt;img src='img://...'&gt; and
/// &lt;?keyicon@31?&gt;, entities (&amp;amp;) and &lt;!-- comments --&gt;. Text between tags keeps the default colour.
///
/// Colours: tag names as keywords, attribute names as builtins, attribute values as strings, entities as constants,
/// and the brackets, '/', '=' and '?' as operators.
///
/// States (a tag or comment can run over several lines): 0 = text, 1 = inside a tag, 2 = inside a comment,
/// 3 / 4 = inside a "double" / 'single' quoted attribute value. A '&lt;' only opens a tag when a name, '/', '!' or '?'
/// follows it, so "a &lt; b" in plain text stays text.
/// </summary>
public sealed class HtmlLanguage : CodeLanguage
{
    public static HtmlLanguage Instance { get; } = new();

    public override string Name => "HTML";

    private const int Text = 0;
    private const int InTag = 1;
    private const int InComment = 2;
    private const int InDoubleQuote = 3;
    private const int InSingleQuote = 4;

    public override int Tokenize(string line, int state, List<CodeToken> tokens)
    {
        var i = 0;
        var n = line.Length;

        while (i < n)
        {
            switch (state)
            {
                case InComment:
                {
                    var close = line.IndexOf("-->", i, StringComparison.Ordinal);
                    var end = close < 0 ? n : close + 3;
                    tokens.Add(new CodeToken(i, end - i, CodeTokenKind.Comment));
                    i = end;
                    if (close >= 0)
                        state = Text;
                    break;
                }

                case InDoubleQuote:
                case InSingleQuote:
                {
                    var quote = state == InDoubleQuote ? '"' : '\'';
                    var close = line.IndexOf(quote, i);
                    var end = close < 0 ? n : close + 1;
                    tokens.Add(new CodeToken(i, end - i, CodeTokenKind.String));
                    i = end;
                    if (close >= 0)
                        state = InTag;
                    break;
                }

                case InTag:
                {
                    var c = line[i];
                    if (char.IsWhiteSpace(c))
                    {
                        i++;
                    }
                    else if (c == '>' || (c is '/' or '?' && i + 1 < n && line[i + 1] == '>'))
                    {
                        var len = c == '>' ? 1 : 2;
                        tokens.Add(new CodeToken(i, len, CodeTokenKind.Operator));
                        i += len;
                        state = Text;
                    }
                    else if (c is '"' or '\'')
                    {
                        state = c == '"' ? InDoubleQuote : InSingleQuote;
                        var close = line.IndexOf(c, i + 1);
                        var end = close < 0 ? n : close + 1;
                        tokens.Add(new CodeToken(i, end - i, CodeTokenKind.String));
                        i = end;
                        if (close >= 0)
                            state = InTag;
                    }
                    else if (c is '=' or '/' or '?')
                    {
                        tokens.Add(new CodeToken(i, 1, CodeTokenKind.Operator));
                        i++;
                    }
                    else
                    {
                        // An attribute name, or an unquoted value after '='
                        var start = i;
                        while (i < n && !char.IsWhiteSpace(line[i]) && line[i] is not ('=' or '>' or '"' or '\'')
                               && !(line[i] is '/' or '?' && i + 1 < n && line[i + 1] == '>'))
                            i++;
                        var afterEquals = PreviousNonSpace(line, start) == '=';
                        tokens.Add(new CodeToken(start, i - start, afterEquals ? CodeTokenKind.String : CodeTokenKind.Builtin));
                    }
                    break;
                }

                default:
                {
                    var c = line[i];
                    if (c == '<' && i + 4 <= n && string.CompareOrdinal(line, i, "<!--", 0, 4) == 0)
                    {
                        var close = line.IndexOf("-->", i + 4, StringComparison.Ordinal);
                        var end = close < 0 ? n : close + 3;
                        tokens.Add(new CodeToken(i, end - i, CodeTokenKind.Comment));
                        i = end;
                        if (close < 0)
                            state = InComment;
                    }
                    else if (c == '<' && i + 1 < n && OpensTag(line[i + 1]))
                    {
                        // '<', '</', '<?' or '<!', then the tag name
                        var start = i;
                        i++;
                        if (line[i] is '/' or '?' or '!')
                            i++;
                        tokens.Add(new CodeToken(start, i - start, CodeTokenKind.Operator));

                        var nameStart = i;
                        while (i < n && IsNameChar(line[i]))
                            i++;
                        if (i > nameStart)
                            tokens.Add(new CodeToken(nameStart, i - nameStart, CodeTokenKind.Keyword));
                        state = InTag;
                    }
                    else if (c == '&' && EntityLength(line, i) is var len && len > 0)
                    {
                        tokens.Add(new CodeToken(i, len, CodeTokenKind.Constant));
                        i += len;
                    }
                    else
                    {
                        i++;
                    }
                    break;
                }
            }
        }

        return state;
    }

    private static bool OpensTag(char c) => char.IsLetter(c) || c is '/' or '?' or '!';

    // Tag names: letters, digits and - _ : . @ (as in <?keyicon@31?>)
    private static bool IsNameChar(char c) => char.IsLetterOrDigit(c) || c is '-' or '_' or ':' or '.' or '@';

    private static char PreviousNonSpace(string line, int before)
    {
        for (var k = before - 1; k >= 0; k--)
        {
            if (!char.IsWhiteSpace(line[k]))
                return line[k];
        }
        return '\0';
    }

    /// <summary>
    /// The length of an entity at <paramref name="i"/> (&amp;name; &amp;#123; &amp;#x1F;), or 0 when there is none.
    /// </summary>
    private static int EntityLength(string line, int i)
    {
        var k = i + 1;
        if (k < line.Length && line[k] == '#')
        {
            k++;
            var hex = k < line.Length && line[k] is 'x' or 'X';
            if (hex)
                k++;
            var digitsStart = k;
            while (k < line.Length && (hex ? Uri.IsHexDigit(line[k]) : char.IsAsciiDigit(line[k])))
                k++;
            if (k == digitsStart)
                return 0;
        }
        else
        {
            var nameStart = k;
            while (k < line.Length && char.IsAsciiLetterOrDigit(line[k]))
                k++;
            if (k == nameStart)
                return 0;
        }

        return k < line.Length && line[k] == ';' ? k + 1 - i : 0;
    }
}
