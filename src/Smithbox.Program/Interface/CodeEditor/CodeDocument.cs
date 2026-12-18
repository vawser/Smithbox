using System.Text;

namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// The text model of the code editor: a list of lines without their line breaks. Has no ImGui dependency.
/// The line ending found by <see cref="SetText"/> is used again by <see cref="GetText()"/>, so a file keeps its LF or
/// CRLF endings on a round trip. A file with mixed endings comes back with the first ending it had throughout.
/// </summary>
public sealed class CodeDocument
{
    private readonly List<string> Lines = new() { "" };

    /// <summary>
    /// The line break used by <see cref="GetText()"/>: "\n", "\r\n" or "\r".
    /// </summary>
    public string LineEnding { get; set; } = "\n";

    /// <summary>
    /// Goes up by one on every change. Lets views and callers notice edits without comparing text.
    /// </summary>
    public int Revision { get; private set; }

    /// <summary>
    /// Raised after every change, with the lines that changed.
    /// </summary>
    public event Action<CodeChange> Changed;

    public int LineCount => Lines.Count;

    public string GetLine(int line) => Lines[line];

    public int GetLineLength(int line) => Lines[line].Length;

    public CodePosition Start => default;

    public CodePosition End => new(Lines.Count - 1, Lines[^1].Length);

    public void SetText(string text)
    {
        var removed = Lines.Count;
        LineEnding = CodeText.DetectLineEnding(text);
        Lines.Clear();
        Lines.AddRange(CodeText.SplitLines(text));
        Revision++;
        Changed?.Invoke(new CodeChange(0, removed, Lines.Count));
    }

    public string GetText()
    {
        return string.Join(LineEnding, Lines);
    }

    /// <summary>
    /// The text between two positions, with "\n" line breaks.
    /// </summary>
    public string GetText(CodePosition start, CodePosition end)
    {
        start = Clamp(start);
        end = Clamp(end);
        if (end < start)
            (start, end) = (end, start);

        if (start.Line == end.Line)
            return Lines[start.Line].Substring(start.Column, end.Column - start.Column);

        var sb = new StringBuilder();
        sb.Append(Lines[start.Line], start.Column, Lines[start.Line].Length - start.Column);
        for (var l = start.Line + 1; l < end.Line; l++)
        {
            sb.Append('\n');
            sb.Append(Lines[l]);
        }
        sb.Append('\n');
        sb.Append(Lines[end.Line], 0, end.Column);
        return sb.ToString();
    }

    /// <summary>
    /// Moves a position inside the document. A column inside a surrogate pair moves to the start of the pair.
    /// </summary>
    public CodePosition Clamp(CodePosition p)
    {
        if (p.Line < 0)
            return Start;
        if (p.Line >= Lines.Count)
            return End;

        var line = Lines[p.Line];
        var col = Math.Clamp(p.Column, 0, line.Length);
        if (col > 0 && col < line.Length && char.IsLowSurrogate(line[col]) && char.IsHighSurrogate(line[col - 1]))
            col--;
        return new CodePosition(p.Line, col);
    }

    /// <summary>
    /// Replaces the text between two positions (in either order) with <paramref name="text"/>, which may hold any
    /// line breaks. Returns the position just after the inserted text. This is the only primitive that changes the
    /// document: undo and every editing command go through it.
    /// </summary>
    public CodePosition Replace(CodePosition start, CodePosition end, string text)
    {
        start = Clamp(start);
        end = Clamp(end);
        if (end < start)
            (start, end) = (end, start);

        var prefix = Lines[start.Line].Substring(0, start.Column);
        var suffix = Lines[end.Line].Substring(end.Column);

        var parts = CodeText.SplitLines(text);
        parts[0] = prefix + parts[0];
        var endColumn = parts[^1].Length;
        parts[^1] += suffix;

        var removed = end.Line - start.Line + 1;
        if (removed == 1 && parts.Count == 1)
        {
            Lines[start.Line] = parts[0];
        }
        else
        {
            Lines.RemoveRange(start.Line, removed);
            Lines.InsertRange(start.Line, parts);
        }

        Revision++;
        Changed?.Invoke(new CodeChange(start.Line, removed, parts.Count));
        return new CodePosition(start.Line + parts.Count - 1, endColumn);
    }
}
