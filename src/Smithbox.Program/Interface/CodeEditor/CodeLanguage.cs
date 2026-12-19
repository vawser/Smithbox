namespace StudioCore.Interface.CodeEditor;

public enum CodeTokenKind
{
    Default,
    Keyword,
    Builtin,
    Function,
    Constant,
    Number,
    String,
    Comment,
    Operator
}

/// <summary>
/// A coloured run within one line. Characters no token covers are drawn in the default text colour.
/// </summary>
public readonly record struct CodeToken(int Start, int Length, CodeTokenKind Kind)
{
    public int End => Start + Length;
}

/// <summary>
/// A language definition for the code editor: how to split one line into tokens, given the state the previous line
/// ended in (0 = normal; other values are the language's own, such as "inside a block comment").
/// </summary>
public abstract class CodeLanguage
{
    public abstract string Name { get; }

    /// <summary>
    /// The line comment marker for Toggle Comment, or null when the language has none.
    /// </summary>
    public virtual string LineCommentPrefix => null;

    /// <summary>
    /// Words autocomplete always offers (keywords, standard library names), or null.
    /// </summary>
    public virtual IReadOnlyList<CodeCompletionItem> CompletionItems => null;

    /// <summary>
    /// The text's fold regions, header line to the last line its fold hides, or null to fold by indentation
    /// (CodeFolds). Called once per document revision while folding is on.
    /// </summary>
    public virtual IReadOnlyDictionary<int, int> FoldRegions(CodeDocument doc, CodeHighlighter highlighter) => null;

    /// <summary>
    /// Adds the line's tokens, in order and not overlapping, to <paramref name="tokens"/> and returns the state the line
    /// ends in. Must not depend on anything but the line and the start state, so cached results stay valid.
    /// </summary>
    public abstract int Tokenize(string line, int state, List<CodeToken> tokens);
}

/// <summary>
/// A word or token under the mouse (for links and the right-click menu): its range within one line, its text, and its
/// token kind. A string or number is the whole token, quotes included; anything else is the word around the position
/// (Default kind for a name the language left uncoloured).
/// </summary>
public readonly record struct CodeWordHit(CodePosition Start, CodePosition End, string Text, CodeTokenKind Kind)
{
    /// <summary>
    /// A word made of letters, digits and '_' (not punctuation or space).
    /// </summary>
    public bool IsWord => Text.Length > 0 && CodeText.ClassOf(Text[0]) == CodeText.CharClass.Word;
}
