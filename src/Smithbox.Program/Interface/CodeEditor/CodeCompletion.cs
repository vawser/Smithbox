namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// What a suggestion is: picks its colour in the list and orders ties.
/// </summary>
public enum CodeCompletionKind
{
    Method,
    Function,
    Constant,
    Variable,
    Keyword,
    Builtin,
    Word,
}

/// <summary>
/// One suggestion. <paramref name="Detail"/> is a short line shown for the selected item (a signature, a value, a
/// comment). <paramref name="InsertText"/> replaces the word being typed (null: the label).
/// </summary>
public readonly record struct CodeCompletionItem(string Label, CodeCompletionKind Kind, string Detail = null, string InsertText = null);

/// <summary>
/// Where suggestions are asked for: the word being typed (<see cref="Prefix"/>, from <see cref="PrefixStart"/> to the
/// caret), the rest of that word after the caret (to <see cref="WordEnd"/>, also replaced on accepting), and, for a
/// member such as <c>ai:Get</c>, the separator (':' or '.') and the name before it (<see cref="Receiver"/>).
/// </summary>
public readonly record struct CodeCompletionContext(
    CodeDocument Document,
    int Line,
    int PrefixStart,
    int Caret,
    int WordEnd,
    string Prefix,
    char Separator,
    string Receiver,
    bool InStringOrComment)
{
    public bool IsMember => Separator != '\0';
}

/// <summary>
/// The language-independent parts of autocomplete: reading the context at the caret, and matching and ranking
/// suggestions against the word being typed. No ImGui (tested by Claude/Tools/CodeEditorCheck).
/// </summary>
public static class CodeCompletion
{
    public static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c == '_';

    /// <summary>
    /// The context at a caret. <paramref name="tokens"/> (the line's highlighting, may be null) tells whether the caret
    /// is inside a string or comment.
    /// </summary>
    public static CodeCompletionContext ContextAt(CodeDocument doc, CodePosition caret, IReadOnlyList<CodeToken> tokens)
    {
        var text = doc.GetLine(caret.Line);
        var col = Math.Clamp(caret.Column, 0, text.Length);

        var start = col;
        while (start > 0 && IsWordChar(text[start - 1]))
            start--;
        var end = col;
        while (end < text.Length && IsWordChar(text[end]))
            end++;

        var separator = '\0';
        string receiver = null;
        if (start > 0 && text[start - 1] is '.' or ':')
        {
            // Not "..", Lua's concatenation
            if (!(text[start - 1] == '.' && start > 1 && text[start - 2] == '.'))
            {
                separator = text[start - 1];
                var r = start - 1;
                while (r > 0 && IsWordChar(text[r - 1]))
                    r--;
                if (r < start - 1)
                    receiver = text.Substring(r, start - 1 - r);

                // A decimal point (1.5), not a member
                if (receiver != null && char.IsDigit(receiver[0]))
                {
                    separator = '\0';
                    receiver = null;
                }
            }
        }

        var inString = false;
        if (tokens != null && col > 0)
        {
            // The character before the caret: inside a string or comment token (a string's closing quote counts as
            // inside only when the caret is before it)
            foreach (var t in tokens)
            {
                if (t.Kind is not (CodeTokenKind.String or CodeTokenKind.Comment))
                    continue;
                if (col > t.Start && col < t.End || col == t.End && t.Kind == CodeTokenKind.Comment)
                {
                    inString = true;
                    break;
                }
                if (col == t.End && t.Kind == CodeTokenKind.String && t.Length >= 1 && !ClosesString(text, t))
                {
                    inString = true;
                    break;
                }
            }
        }

        return new CodeCompletionContext(doc, caret.Line, start, col, end, text.Substring(start, col - start),
            separator, receiver, inString);
    }

    // A string token ends with its closing quote (an unclosed one runs to the line end)
    private static bool ClosesString(string text, CodeToken t)
    {
        if (t.Length < 2)
            return false;
        var open = text[t.Start];
        var close = text[t.End - 1];
        return open is '"' or '\'' ? close == open && !(t.End - 2 > t.Start && text[t.End - 2] == '\\') : close == ']';
    }

    /// <summary>
    /// How well a label matches the word being typed (lower is better), or -1 for no match:
    /// 0 starts with it (same case), 1 starts with it (any case), 2 a word part starts with it ("Dist" in GetDist,
    /// "ENE" in TARGET_ENE_0) or it is the parts' initials ("gd" for GetDist), 3 contains it. An empty prefix matches
    /// everything at 0.
    /// </summary>
    public static int Score(string label, string prefix)
    {
        if (string.IsNullOrEmpty(prefix))
            return 0;
        if (label.StartsWith(prefix, StringComparison.Ordinal))
            return 0;
        if (label.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            return 1;

        var parts = PartStarts(label);
        foreach (var p in parts)
        {
            if (p > 0 && string.Compare(label, p, prefix, 0, prefix.Length, StringComparison.OrdinalIgnoreCase) == 0
                && p + prefix.Length <= label.Length)
                return 2;
        }
        if (prefix.Length >= 2 && MatchesInitials(label, parts, prefix))
            return 2;

        return label.Contains(prefix, StringComparison.OrdinalIgnoreCase) ? 3 : -1;
    }

    /// <summary>
    /// Where a name's word parts start: after '_', at a lower-to-upper change (getDist), at an upper followed by lower
    /// after uppers (HTTPServer: S), and where digits begin.
    /// </summary>
    public static List<int> PartStarts(string s)
    {
        var starts = new List<int>();
        for (var i = 0; i < s.Length; i++)
        {
            var c = s[i];
            if (c == '_')
                continue;
            if (i == 0 || s[i - 1] == '_')
            {
                starts.Add(i);
                continue;
            }
            var prev = s[i - 1];
            if (char.IsUpper(c) && (char.IsLower(prev) || char.IsDigit(prev)) ||
                char.IsUpper(c) && char.IsUpper(prev) && i + 1 < s.Length && char.IsLower(s[i + 1]) ||
                char.IsDigit(c) && !char.IsDigit(prev))
                starts.Add(i);
        }
        return starts;
    }

    // Each prefix character starts the next part, in order (parts may be skipped)
    private static bool MatchesInitials(string label, List<int> parts, string prefix)
    {
        var k = 0;
        foreach (var p in parts)
        {
            if (k < prefix.Length && char.ToLowerInvariant(label[p]) == char.ToLowerInvariant(prefix[k]))
                k++;
        }
        return k == prefix.Length;
    }

    /// <summary>
    /// The suggestions that match <paramref name="prefix"/>, best first, without duplicate labels (the first one
    /// given wins, so sources should come most specific first), at most <paramref name="max"/>. Ties go by kind
    /// (methods and functions before words), then shorter labels, then alphabetically.
    /// </summary>
    public static List<CodeCompletionItem> Filter(IEnumerable<CodeCompletionItem> items, string prefix, int max = 200)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var scored = new List<(int Score, int Order, CodeCompletionItem Item)>();
        var order = 0;
        foreach (var item in items)
        {
            if (string.IsNullOrEmpty(item.Label) || !seen.Add(item.Label))
                continue;
            var score = Score(item.Label, prefix);
            if (score >= 0)
                scored.Add((score, order++, item));
        }

        scored.Sort((a, b) =>
        {
            var c = a.Score.CompareTo(b.Score);
            if (c != 0) return c;
            c = ((int)a.Item.Kind).CompareTo((int)b.Item.Kind);
            if (c != 0) return c;
            c = a.Item.Label.Length.CompareTo(b.Item.Label.Length);
            if (c != 0) return c;
            return string.Compare(a.Item.Label, b.Item.Label, StringComparison.OrdinalIgnoreCase);
        });

        var result = new List<CodeCompletionItem>(Math.Min(max, scored.Count));
        for (var i = 0; i < scored.Count && i < max; i++)
            result.Add(scored[i].Item);
        return result;
    }
}

/// <summary>
/// The identifiers in a document, kept up to date line by line as it is edited (so a large script isn't scanned again
/// on every key). Also records, for names used as members (<c>ai:GetDist</c>, <c>math.floor</c>), which names came
/// after which receiver.
/// </summary>
public sealed class CodeWordIndex
{
    private readonly CodeDocument Document;
    private readonly List<LineWords> Lines = new();
    private readonly Dictionary<string, int> Counts = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<string, int>> Members = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> AnyMembers = new(StringComparer.Ordinal);

    private readonly record struct Word(string Name, string Receiver, bool IsMember);
    private sealed class LineWords
    {
        public Word[] Words;
    }

    public CodeWordIndex(CodeDocument document)
    {
        Document = document;
        Document.Changed += OnChanged;
        for (var l = 0; l < document.LineCount; l++)
            Lines.Add(Add(Scan(document.GetLine(l))));
    }

    /// <summary>
    /// Every identifier and how many times it appears.
    /// </summary>
    public IReadOnlyDictionary<string, int> Words => Counts;

    /// <summary>
    /// The names seen after <paramref name="receiver"/> and a separator (<c>ai:</c> → GetDist, ...), or after any
    /// receiver when it is null.
    /// </summary>
    public IReadOnlyDictionary<string, int> MembersOf(string receiver) =>
        receiver == null ? AnyMembers : Members.TryGetValue(receiver, out var m) ? m : AnyMembers;

    public void Detach() => Document.Changed -= OnChanged;

    private void OnChanged(CodeChange change)
    {
        var removeEnd = Math.Min(Lines.Count, change.FirstLine + change.RemovedLines);
        for (var l = change.FirstLine; l < removeEnd; l++)
            Remove(Lines[l]);
        if (change.FirstLine < Lines.Count)
            Lines.RemoveRange(change.FirstLine, removeEnd - change.FirstLine);

        var added = new List<LineWords>(change.InsertedLines);
        for (var l = change.FirstLine; l < change.FirstLine + change.InsertedLines && l < Document.LineCount; l++)
            added.Add(Add(Scan(Document.GetLine(l))));
        Lines.InsertRange(Math.Min(change.FirstLine, Lines.Count), added);
    }

    /// <summary>
    /// Identifiers on a line (starting with a letter or '_', at least 2 characters), each with the receiver before it
    /// when it follows ':' or a single '.'.
    /// </summary>
    private static Word[] Scan(string text)
    {
        List<Word> words = null;
        var i = 0;
        while (i < text.Length)
        {
            var c = text[i];
            if (!CodeCompletion.IsWordChar(c))
            {
                i++;
                continue;
            }

            var start = i;
            while (i < text.Length && CodeCompletion.IsWordChar(text[i]))
                i++;
            if (char.IsDigit(c) || i - start < 2)
                continue;

            string receiver = null;
            var member = false;
            if (start > 0 && text[start - 1] is ':' or '.' && !(start > 1 && text[start - 1] == '.' && text[start - 2] == '.'))
            {
                member = true;
                var r = start - 1;
                while (r > 0 && CodeCompletion.IsWordChar(text[r - 1]))
                    r--;
                if (r < start - 1)
                    receiver = text.Substring(r, start - 1 - r);
            }
            (words ??= new List<Word>()).Add(new Word(text.Substring(start, i - start), receiver, member));
        }
        return words?.ToArray() ?? Array.Empty<Word>();
    }

    private LineWords Add(Word[] words)
    {
        foreach (var w in words)
        {
            Bump(Counts, w.Name, 1);
            if (!w.IsMember)
                continue;
            Bump(AnyMembers, w.Name, 1);
            if (w.Receiver != null)
            {
                if (!Members.TryGetValue(w.Receiver, out var m))
                    Members[w.Receiver] = m = new Dictionary<string, int>(StringComparer.Ordinal);
                Bump(m, w.Name, 1);
            }
        }
        return new LineWords { Words = words };
    }

    private void Remove(LineWords line)
    {
        foreach (var w in line.Words)
        {
            Bump(Counts, w.Name, -1);
            if (!w.IsMember)
                continue;
            Bump(AnyMembers, w.Name, -1);
            if (w.Receiver != null && Members.TryGetValue(w.Receiver, out var m))
            {
                Bump(m, w.Name, -1);
                if (m.Count == 0)
                    Members.Remove(w.Receiver);
            }
        }
    }

    private static void Bump(Dictionary<string, int> counts, string key, int by)
    {
        counts.TryGetValue(key, out var n);
        n += by;
        if (n <= 0)
            counts.Remove(key);
        else
            counts[key] = n;
    }
}
