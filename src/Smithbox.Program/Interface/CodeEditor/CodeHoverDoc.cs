namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// What the hover tooltip shows for a word in the code editor (see <see cref="CodeEditorWidget.HoverDoc"/>): a
/// signature line, what the function does, its parameters and what it returns.
/// </summary>
public sealed class CodeHoverDoc
{
    /// <summary>The first line, drawn in the function colour, such as <c>ai:GetDist(target) → number</c>.</summary>
    public string Signature { get; init; }

    /// <summary>What the element does. Paragraphs are separated by blank lines. Null or empty: none.</summary>
    public string Description { get; init; }

    public IReadOnlyList<CodeHoverParam> Params { get; init; } = Array.Empty<CodeHoverParam>();

    /// <summary>What it returns, or null.</summary>
    public string Returns { get; init; }

    /// <summary>Faint lines at the bottom (ID, source, official name). Null or empty: none.</summary>
    public IReadOnlyList<string> Notes { get; init; } = Array.Empty<string>();

    /// <summary>True when the description has not been confirmed against the game, so the tooltip says so.</summary>
    public bool Unverified { get; init; }
}

/// <summary>One parameter in a <see cref="CodeHoverDoc"/>.</summary>
/// <param name="Name">The parameter's name.</param>
/// <param name="Format">The form the value takes: a type, a range, an enum name, a unit. Null: not known.</param>
/// <param name="Description">What the value means. Null: not known.</param>
/// <param name="Optional">Whether it may be left out.</param>
public sealed record CodeHoverParam(string Name, string Format, string Description, bool Optional = false);
