using System.Text.RegularExpressions;

namespace StudioCore.Interface.CodeEditor;

public readonly record struct CodeMatch(CodePosition Start, CodePosition End);

/// <summary>
/// Find / replace over a <see cref="CodeDocument"/>, line by line (a match never spans lines). Plain text or a .NET
/// regular expression, with match case and whole word options. The matches are cached until the document or the
/// options change, so the widget can highlight every match each frame. Has no ImGui dependency.
/// </summary>
public sealed class CodeSearch
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(200);

    private readonly List<CodeMatch> Matches = new();
    private CodeDocument CachedDocument;
    private int CachedRevision = -1;
    private string CachedKey;
    private Regex CachedRegex;

    public string Query { get; set; } = "";
    public bool MatchCase { get; set; }
    public bool WholeWord { get; set; }
    public bool UseRegex { get; set; }

    /// <summary>
    /// Hidden tags aren't searched: a match that touches one is left out, so Replace All can't break them.
    /// </summary>
    public CodeDisplay Display { get; set; }

    /// <summary>
    /// Why the regular expression could not be used, or null. When it ran too long this is set too, and <see cref="TimedOut"/>.
    /// </summary>
    public string Error { get; private set; }

    public bool TimedOut { get; private set; }

    /// <summary>
    /// Every match in the document, in order.
    /// </summary>
    public IReadOnlyList<CodeMatch> GetMatches(CodeDocument document)
    {
        var key = $"{Query}\u0001{MatchCase}\u0001{WholeWord}\u0001{UseRegex}\u0001{Display != null}";
        if (document == CachedDocument && document.Revision == CachedRevision && key == CachedKey)
            return Matches;

        CachedDocument = document;
        CachedRevision = document.Revision;
        CachedKey = key;
        Matches.Clear();
        Error = null;
        TimedOut = false;
        CachedRegex = null;

        if (string.IsNullOrEmpty(Query))
            return Matches;

        if (UseRegex)
        {
            try
            {
                var options = RegexOptions.CultureInvariant | (MatchCase ? RegexOptions.None : RegexOptions.IgnoreCase);
                CachedRegex = new Regex(Query, options, RegexTimeout);
            }
            catch (ArgumentException e)
            {
                Error = e.Message;
                return Matches;
            }
        }

        try
        {
            for (var l = 0; l < document.LineCount; l++)
                FindInLine(document.GetLine(l), l);

            if (Display != null)
                Matches.RemoveAll(m => Display.HiddenRanges(document.GetLine(m.Start.Line)).Any(h => h.Start < m.End.Column && m.Start.Column < h.End));
        }
        catch (RegexMatchTimeoutException)
        {
            Error = "Timeout";
            TimedOut = true;
            Matches.Clear();
        }

        return Matches;
    }

    private void FindInLine(string line, int lineIndex)
    {
        if (CachedRegex != null)
        {
            foreach (Match m in CachedRegex.Matches(line))
            {
                // Empty matches (^, \b, a*) can't be selected or replaced usefully
                if (m.Length == 0)
                    continue;
                if (WholeWord && !IsWholeWord(line, m.Index, m.Length))
                    continue;
                Matches.Add(new CodeMatch(new CodePosition(lineIndex, m.Index), new CodePosition(lineIndex, m.Index + m.Length)));
            }
            return;
        }

        var comparison = MatchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        var from = 0;
        while (from <= line.Length - Query.Length)
        {
            var idx = line.IndexOf(Query, from, comparison);
            if (idx < 0)
                break;
            if (!WholeWord || IsWholeWord(line, idx, Query.Length))
            {
                Matches.Add(new CodeMatch(new CodePosition(lineIndex, idx), new CodePosition(lineIndex, idx + Query.Length)));
                from = idx + Query.Length;
            }
            else
            {
                from = idx + 1;
            }
        }
    }

    /// <summary>
    /// Not preceded or followed by a word character (letter, digit, underscore).
    /// </summary>
    private static bool IsWholeWord(string line, int start, int length)
    {
        var end = start + length;
        if (start > 0 && CodeText.ClassOf(line[start - 1]) == CodeText.CharClass.Word && CodeText.ClassOf(line[start]) == CodeText.CharClass.Word)
            return false;
        if (end < line.Length && CodeText.ClassOf(line[end]) == CodeText.CharClass.Word && CodeText.ClassOf(line[end - 1]) == CodeText.CharClass.Word)
            return false;
        return true;
    }

    /// <summary>
    /// The index of the match exactly covering a range, or -1.
    /// </summary>
    public int IndexOf(CodeDocument document, CodePosition start, CodePosition end)
    {
        var matches = GetMatches(document);
        var i = LowerBound(matches, start);
        return i < matches.Count && matches[i].Start == start && matches[i].End == end ? i : -1;
    }

    /// <summary>
    /// The first match starting at or after <paramref name="from"/>, wrapping to the first match. -1 when there are none.
    /// </summary>
    public int NextFrom(CodeDocument document, CodePosition from)
    {
        var matches = GetMatches(document);
        if (matches.Count == 0)
            return -1;
        var i = LowerBound(matches, from);
        return i < matches.Count ? i : 0;
    }

    /// <summary>
    /// The last match ending at or before <paramref name="from"/>, wrapping to the last match. -1 when there are none.
    /// </summary>
    public int PreviousFrom(CodeDocument document, CodePosition from)
    {
        var matches = GetMatches(document);
        if (matches.Count == 0)
            return -1;
        for (var i = LowerBound(matches, from); i >= 0; i--)
        {
            if (i < matches.Count && matches[i].End <= from)
                return i;
        }
        return matches.Count - 1;
    }

    /// <summary>
    /// The index of the first match starting at or after a position (matches.Count when none does).
    /// </summary>
    public static int LowerBound(IReadOnlyList<CodeMatch> matches, CodePosition p)
    {
        int lo = 0, hi = matches.Count;
        while (lo < hi)
        {
            var mid = (lo + hi) / 2;
            if (matches[mid].Start < p)
                lo = mid + 1;
            else
                hi = mid;
        }
        return lo;
    }

    /// <summary>
    /// The text a match is replaced with. With a regular expression, $1, ${name} and $$ are expanded.
    /// </summary>
    public string ReplacementFor(CodeDocument document, CodeMatch match, string replacement)
    {
        replacement ??= "";
        if (!UseRegex)
            return replacement;

        GetMatches(document);
        if (CachedRegex == null)
            return replacement;

        var line = document.GetLine(match.Start.Line);
        var m = CachedRegex.Match(line, match.Start.Column);
        while (m.Success && m.Index < match.Start.Column)
            m = m.NextMatch();
        return m.Success && m.Index == match.Start.Column ? m.Result(replacement) : replacement;
    }
}
