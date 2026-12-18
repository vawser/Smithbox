namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// A caret plus the anchor of its selection. The selection is empty when the two are equal. The caret is the end
/// that moves; the anchor is where the selection started.
/// </summary>
/// <param name="PreferredColumn">
/// The on-screen column that up/down movement aims for, kept across vertical moves so the caret returns to its
/// column after passing a short line. -1 when not set.
/// </param>
public readonly record struct CodeCursor(CodePosition Anchor, CodePosition Caret, int PreferredColumn = -1)
{
    public CodeCursor(CodePosition at) : this(at, at)
    {
    }

    public bool HasSelection => Anchor != Caret;

    public CodePosition Start => CodePosition.Min(Anchor, Caret);

    public CodePosition End => CodePosition.Max(Anchor, Caret);

    /// <summary>
    /// True when the caret is at the end of the selection (it was made left to right).
    /// </summary>
    public bool IsForward => Caret >= Anchor;

    /// <summary>
    /// Same anchor and caret; the preferred column is ignored.
    /// </summary>
    public bool SamePlace(CodeCursor other) => Anchor == other.Anchor && Caret == other.Caret;
}
