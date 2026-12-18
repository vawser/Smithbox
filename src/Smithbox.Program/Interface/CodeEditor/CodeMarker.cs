namespace StudioCore.Interface.CodeEditor;

public enum CodeMarkerKind
{
    Error,
    Warning
}

/// <summary>
/// A problem shown in the code editor (<see cref="CodeEditorWidget.SetMarkers"/>): a wavy underline under its range, a
/// tint on its line, its line number coloured with a bar in the gutter, and its message on hover. Lines and columns are
/// 0-based. An empty range (EndColumn at or before StartColumn) marks the word at StartColumn, or a character's width
/// there when it is past the text.
/// </summary>
public readonly record struct CodeMarker(int Line, int StartColumn, int EndColumn, CodeMarkerKind Kind, string Message);
