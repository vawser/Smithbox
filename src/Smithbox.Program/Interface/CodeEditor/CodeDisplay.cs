namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// How a run of characters is drawn when a <see cref="CodeDisplay"/> formats the text. Color is 0xRRGGBB, or null for the
/// usual colour.
/// </summary>
public readonly record struct CodeStyleRun(int Start, int End, uint? Color, bool Bold, bool Italic, bool Underline);

/// <summary>
/// What a deletion becomes once its hidden markup is accounted for: the range to replace (it can grow to take in an
/// element left empty) and the hidden tags to put back.
/// </summary>
public readonly record struct CodeRemoval(CodePosition Start, CodePosition End, string Kept);

/// <summary>
/// Shows text with its markup applied instead of written out: the tags are hidden (zero width, stepped over by the caret)
/// and style the text between them. The document keeps the raw text. Set on the editor's state; null shows the raw text.
/// </summary>
public abstract class CodeDisplay
{
    /// <summary>
    /// The hidden parts of a line, in order, neither empty nor touching (neighbouring tags are one range).
    /// </summary>
    public abstract IReadOnlyList<(int Start, int End)> HiddenRanges(string line);

    /// <summary>
    /// The styled runs of a line, in order. Text no run covers is drawn as usual.
    /// </summary>
    public abstract IReadOnlyList<CodeStyleRun> StyleRuns(CodeDocument document, int line);

    /// <summary>
    /// Deleting text must not leave half a pair of tags behind that can't be seen. Given a range about to be replaced,
    /// returns the tags in it that have their other half outside, which stay.
    /// </summary>
    public abstract CodeRemoval Removal(CodeDocument document, CodePosition start, CodePosition end, bool inserting);

    /// <summary>
    /// The text to copy for a selection: without the tags whose other half isn't selected.
    /// </summary>
    public abstract string CopyText(string selected);
}
