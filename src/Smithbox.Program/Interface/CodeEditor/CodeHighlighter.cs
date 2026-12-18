namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// Caches each line's tokens for a <see cref="CodeDocument"/>, tokenizing lazily: a line is only tokenized when it is
/// asked for (it is drawn), together with the lines above it that are not known yet.
///
/// Each line keeps the state it started in and the state it ended in. After an edit, only the changed lines lose their
/// tokens. When a later line is asked for, lines between are checked: one whose start state is unchanged keeps its
/// tokens, so typing on a line re-tokenizes just that line, while opening a block comment re-tokenizes the lines it
/// now covers (as they are drawn). There is no size limit: the cost follows what is drawn and what changed.
/// </summary>
public sealed class CodeHighlighter
{
    private static readonly CodeToken[] NoTokens = Array.Empty<CodeToken>();

    private readonly CodeDocument Document;
    private readonly List<CodeToken[]> Tokens = new();
    private readonly List<int> StartStates = new();
    private readonly List<int> EndStates = new();
    private readonly List<CodeToken> Scratch = new();
    private CodeLanguage LanguageValue;

    // Lines [0, ValidUpTo) are known to be tokenized from the right start state
    private int ValidUpTo;

    /// <summary>
    /// How many lines have been tokenized in all. Lets the check tool confirm edits stay incremental.
    /// </summary>
    public int TokenizeCount { get; private set; }

    public CodeHighlighter(CodeDocument document)
    {
        Document = document;
        Document.Changed += OnChanged;
        Reset();
    }

    /// <summary>
    /// The language, or null for plain text (no tokens).
    /// </summary>
    public CodeLanguage Language
    {
        get => LanguageValue;
        set
        {
            if (LanguageValue == value)
                return;
            LanguageValue = value;
            Reset();
        }
    }

    /// <summary>
    /// The tokens of a line, in order. Empty for plain text.
    /// </summary>
    public IReadOnlyList<CodeToken> GetTokens(int line)
    {
        if (LanguageValue == null || line < 0 || line >= Document.LineCount)
            return NoTokens;

        EnsureValid(line);
        return Tokens[line];
    }

    /// <summary>
    /// The state a line ends in (0 = normal), for example whether it leaves a block comment open.
    /// </summary>
    public int GetEndState(int line)
    {
        if (LanguageValue == null || line < 0 || line >= Document.LineCount)
            return 0;

        EnsureValid(line);
        return EndStates[line];
    }

    private void EnsureValid(int line)
    {
        if (Tokens.Count != Document.LineCount)
            Reset();

        for (var k = ValidUpTo; k <= line; k++)
        {
            var start = k == 0 ? 0 : EndStates[k - 1];
            if (Tokens[k] != null && StartStates[k] == start)
                continue;

            Scratch.Clear();
            var end = LanguageValue.Tokenize(Document.GetLine(k), start, Scratch);
            Tokens[k] = Scratch.Count == 0 ? NoTokens : Scratch.ToArray();
            StartStates[k] = start;
            EndStates[k] = end;
            TokenizeCount++;
        }

        ValidUpTo = Math.Max(ValidUpTo, line + 1);
    }

    private void OnChanged(CodeChange change)
    {
        if (change.FirstLine + change.RemovedLines > Tokens.Count)
        {
            Reset();
            return;
        }

        Tokens.RemoveRange(change.FirstLine, change.RemovedLines);
        StartStates.RemoveRange(change.FirstLine, change.RemovedLines);
        EndStates.RemoveRange(change.FirstLine, change.RemovedLines);

        Tokens.InsertRange(change.FirstLine, Enumerable.Repeat<CodeToken[]>(null, change.InsertedLines));
        StartStates.InsertRange(change.FirstLine, Enumerable.Repeat(0, change.InsertedLines));
        EndStates.InsertRange(change.FirstLine, Enumerable.Repeat(0, change.InsertedLines));

        ValidUpTo = Math.Min(ValidUpTo, change.FirstLine);
    }

    private void Reset()
    {
        Tokens.Clear();
        StartStates.Clear();
        EndStates.Clear();
        for (var i = 0; i < Document.LineCount; i++)
        {
            Tokens.Add(null);
            StartStates.Add(0);
            EndStates.Add(0);
        }
        ValidUpTo = 0;
    }
}
