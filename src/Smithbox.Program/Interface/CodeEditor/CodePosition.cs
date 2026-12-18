namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// A place in a <see cref="CodeDocument"/>: zero-based line and UTF-16 column. Column == line length is the end of the line.
/// </summary>
public readonly record struct CodePosition(int Line, int Column) : IComparable<CodePosition>
{
    public int CompareTo(CodePosition other)
    {
        return Line != other.Line ? Line.CompareTo(other.Line) : Column.CompareTo(other.Column);
    }

    public static bool operator <(CodePosition a, CodePosition b) => a.CompareTo(b) < 0;
    public static bool operator >(CodePosition a, CodePosition b) => a.CompareTo(b) > 0;
    public static bool operator <=(CodePosition a, CodePosition b) => a.CompareTo(b) <= 0;
    public static bool operator >=(CodePosition a, CodePosition b) => a.CompareTo(b) >= 0;

    public static CodePosition Min(CodePosition a, CodePosition b) => a <= b ? a : b;
    public static CodePosition Max(CodePosition a, CodePosition b) => a >= b ? a : b;

    public override string ToString() => $"{Line + 1}:{Column + 1}";
}

/// <summary>
/// A change to the document's lines, raised after each edit: lines [FirstLine, FirstLine + RemovedLines) were replaced by
/// lines [FirstLine, FirstLine + InsertedLines). Used to invalidate per-line caches (highlighting, glyph advances).
/// </summary>
public readonly record struct CodeChange(int FirstLine, int RemovedLines, int InsertedLines);
