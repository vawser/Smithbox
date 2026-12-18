using System.Text;

namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// Text helpers shared by the code editor model. Inside the model, line breaks are always "\n".
/// </summary>
public static class CodeText
{
    public enum CharClass
    {
        Whitespace,
        Word,
        Punctuation
    }

    /// <summary>
    /// Splits on "\r\n", "\r" and "\n". Always returns at least one (possibly empty) line.
    /// </summary>
    public static List<string> SplitLines(string text)
    {
        var lines = new List<string>();
        if (string.IsNullOrEmpty(text))
        {
            lines.Add("");
            return lines;
        }

        var start = 0;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (c != '\n' && c != '\r')
                continue;

            lines.Add(text.Substring(start, i - start));
            if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                i++;
            start = i + 1;
        }

        lines.Add(text.Substring(start));
        return lines;
    }

    /// <summary>
    /// Converts every line break to "\n".
    /// </summary>
    public static string NormalizeNewlines(string text)
    {
        if (string.IsNullOrEmpty(text) || text.IndexOf('\r') < 0)
            return text ?? "";

        return string.Join("\n", SplitLines(text));
    }

    /// <summary>
    /// The first line break in the text ("\r\n", "\n" or "\r"), or "\n" when there is none.
    /// </summary>
    public static string DetectLineEnding(string text)
    {
        if (string.IsNullOrEmpty(text))
            return "\n";

        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '\n')
                return "\n";
            if (text[i] == '\r')
                return i + 1 < text.Length && text[i + 1] == '\n' ? "\r\n" : "\r";
        }

        return "\n";
    }

    /// <summary>
    /// The position just after <paramref name="text"/> once it is inserted at <paramref name="start"/>.
    /// </summary>
    public static CodePosition EndOf(CodePosition start, string text)
    {
        if (string.IsNullOrEmpty(text))
            return start;

        var lines = SplitLines(text);
        if (lines.Count == 1)
            return new CodePosition(start.Line, start.Column + lines[0].Length);

        return new CodePosition(start.Line + lines.Count - 1, lines[^1].Length);
    }

    public static CharClass ClassOf(char c)
    {
        if (char.IsWhiteSpace(c))
            return CharClass.Whitespace;
        if (char.IsLetterOrDigit(c) || c == '_' || char.IsSurrogate(c))
            return CharClass.Word;
        return CharClass.Punctuation;
    }

    /// <summary>
    /// The leading spaces and tabs of a line.
    /// </summary>
    public static string LeadingWhitespace(string line)
    {
        var i = 0;
        while (i < line.Length && (line[i] == ' ' || line[i] == '\t'))
            i++;
        return line.Substring(0, i);
    }

    public static string Repeat(char c, int count)
    {
        return count <= 0 ? "" : new string(c, count);
    }

    /// <summary>
    /// The on-screen column of a character index, with tabs expanded to the next multiple of <paramref name="tabSize"/>.
    /// A surrogate pair counts as one column.
    /// </summary>
    public static int VisualColumn(string line, int column, int tabSize)
    {
        var v = 0;
        var end = Math.Min(column, line.Length);
        for (var i = 0; i < end; i++)
        {
            var c = line[i];
            if (c == '\t')
                v += tabSize - v % tabSize;
            else if (!char.IsLowSurrogate(c))
                v++;
        }
        return v;
    }

    /// <summary>
    /// The character index nearest to an on-screen column (the inverse of <see cref="VisualColumn"/>).
    /// </summary>
    public static int ColumnFromVisual(string line, int visual, int tabSize)
    {
        var v = 0;
        var i = 0;
        while (i < line.Length)
        {
            var c = line[i];
            var width = c == '\t' ? tabSize - v % tabSize : 1;
            var step = char.IsHighSurrogate(c) && i + 1 < line.Length && char.IsLowSurrogate(line[i + 1]) ? 2 : 1;
            if (v + width > visual)
            {
                // Past the middle of a wide tab: the caret goes after it
                return visual - v > width / 2 && width > 1 ? i + step : i;
            }
            v += width;
            i += step;
        }
        return line.Length;
    }

    public static string Join(IEnumerable<string> parts)
    {
        var sb = new StringBuilder();
        var first = true;
        foreach (var p in parts)
        {
            if (!first)
                sb.Append('\n');
            sb.Append(p);
            first = false;
        }
        return sb.ToString();
    }
}
