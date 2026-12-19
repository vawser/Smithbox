namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// Folding, by the language's regions (CodeLanguage.FoldRegions, through Highlighter) or else by indentation: a line folds the lines after it that are indented more than it (blank lines among them
/// included, blank lines after them not), so a block's closing line at the header's own indent ("end") stays shown.
/// Holds which headers are folded, keeps them with edits, and works out the hidden lines. No ImGui.
/// </summary>
public class CodeFolds
{
    private readonly CodeDocument Doc;

    /// <summary>
    /// The highlighter whose language may give the fold regions (CodeLanguage.FoldRegions); else, or when it gives
    /// none, lines fold by indentation
    /// </summary>
    public CodeHighlighter Highlighter { get; set; }

    // The language's regions for a document revision (null: by indentation)
    private IReadOnlyDictionary<int, int> RegionMap;
    private int RegionRevision = -1;
    private CodeLanguage RegionLanguage;

    private IReadOnlyDictionary<int, int> Regions()
    {
        var language = Highlighter?.Language;
        if (language == null)
            return null;
        if (RegionRevision != Doc.Revision || !ReferenceEquals(RegionLanguage, language))
        {
            RegionMap = language.FoldRegions(Doc, Highlighter);
            RegionRevision = Doc.Revision;
            RegionLanguage = language;
        }
        return RegionMap;
    }

    /// <summary>The innermost language region holding a line, with its header before <paramref name="before"/> (-1 if none)</summary>
    private static int Innermost(IReadOnlyDictionary<int, int> map, int line, int before)
    {
        var best = -1;
        foreach (var (h, e) in map)
            if (h <= line && h < before && e >= line && h > best)
                best = h;
        return best;
    }
    private readonly SortedSet<int> Folded = new();

    public CodeFolds(CodeDocument doc)
    {
        Doc = doc;
        Doc.Changed += Shift;
    }

    public int TabSize { get; set; } = 4;

    /// <summary>Bumped on every change to what is folded (not on edits that only move folds)</summary>
    public int Version { get; private set; }

    public int Count => Folded.Count;

    public IEnumerable<int> Headers => Folded;

    public bool IsFolded(int line) => Folded.Contains(line);

    /// <summary>A line's indent in columns (tabs to tab stops), or -1 for a blank line</summary>
    public int IndentOf(int line)
    {
        var text = Doc.GetLine(line);
        var indent = 0;
        foreach (var c in text)
        {
            if (c == ' ')
                indent++;
            else if (c == '\t')
                indent = (indent / TabSize + 1) * TabSize;
            else if (c == '\r')
                continue;
            else
                return indent;
        }
        return -1;
    }

    /// <summary>Whether a line starts a fold: the next non-blank line is indented more</summary>
    public bool CanFold(int line)
    {
        if (Regions() is { } map)
            return map.ContainsKey(line);
        var indent = IndentOf(line);
        if (indent < 0)
            return false;
        for (var l = line + 1; l < Doc.LineCount; l++)
        {
            var next = IndentOf(l);
            if (next >= 0)
                return next > indent;
        }
        return false;
    }

    /// <summary>The last line a header's fold hides, or -1 if the line starts no fold</summary>
    public int FoldEnd(int line)
    {
        if (Regions() is { } map)
            return map.TryGetValue(line, out var e) ? e : -1;
        var indent = IndentOf(line);
        if (indent < 0)
            return -1;
        var end = -1;
        for (var l = line + 1; l < Doc.LineCount; l++)
        {
            var i = IndentOf(l);
            if (i < 0)
                continue;
            if (i <= indent)
                break;
            end = l;
        }
        return end;
    }

    /// <summary>The innermost fold that holds a line: the line itself if it starts one, else the nearest header above whose fold reaches it; -1 if none</summary>
    public int HeaderFor(int line)
    {
        if (line < 0 || line >= Doc.LineCount)
            return -1;
        if (Regions() is { } map)
            return Innermost(map, line, int.MaxValue);
        if (CanFold(line))
            return line;

        // A blank line counts as indented like the next non-blank line after it
        var indent = IndentOf(line);
        for (var l = line + 1; indent < 0 && l < Doc.LineCount; l++)
            indent = IndentOf(l);
        if (indent <= 0)
            return -1;

        for (var l = line - 1; l >= 0; l--)
        {
            var i = IndentOf(l);
            if (i >= 0 && i < indent)
                return FoldEnd(l) >= line ? l : -1;
        }
        return -1;
    }

    /// <summary>The fold around a fold's header: the nearest line above indented less than it; -1 if none</summary>
    public int Enclosing(int header)
    {
        if (header <= 0 || header >= Doc.LineCount)
            return -1;
        if (Regions() is { } map)
            return Innermost(map, header, header);
        var indent = IndentOf(header);
        if (indent <= 0)
            return -1;
        for (var l = header - 1; l >= 0; l--)
        {
            var i = IndentOf(l);
            if (i >= 0 && i < indent)
                return l;
        }
        return -1;
    }

    public bool Fold(int line)
    {
        if (line < 0 || line >= Doc.LineCount || Folded.Contains(line) || !CanFold(line))
            return false;
        Folded.Add(line);
        Version++;
        return true;
    }

    public bool Unfold(int line)
    {
        if (!Folded.Remove(line))
            return false;
        Version++;
        return true;
    }

    public bool Toggle(int line) => Folded.Contains(line) ? Unfold(line) : Fold(line);

    /// <summary>Folds every line that starts a fold</summary>
    public void FoldAll()
    {
        for (var l = 0; l < Doc.LineCount; l++)
            if (CanFold(l))
                Folded.Add(l);
        Version++;
    }

    public void Clear()
    {
        if (Folded.Count == 0)
            return;
        Folded.Clear();
        Version++;
    }

    /// <summary>Unfolds every fold that hides a line, so it is shown. Returns whether any was unfolded.</summary>
    public bool Reveal(int line)
    {
        var any = false;
        foreach (var h in Folded.GetViewBetween(int.MinValue, line - 1).Reverse().ToList())
        {
            if (FoldEnd(h) >= line)
            {
                Folded.Remove(h);
                any = true;
            }
        }
        if (any)
            Version++;
        return any;
    }

    /// <summary>
    /// The lines folds hide (null when none). A fold inside a hidden one stays folded but hides nothing more; a fold
    /// whose line no longer starts one is dropped.
    /// </summary>
    public bool[] HiddenLines()
    {
        if (Folded.Count == 0)
            return null;
        var hidden = new bool[Doc.LineCount];
        var hideUntil = -1;
        List<int> stale = null;
        foreach (var h in Folded)
        {
            if (h >= Doc.LineCount)
            {
                (stale ??= new()).Add(h);
                continue;
            }
            if (h <= hideUntil)
                continue;
            var end = FoldEnd(h);
            if (end < 0)
            {
                (stale ??= new()).Add(h);
                continue;
            }
            for (var l = h + 1; l <= end; l++)
                hidden[l] = true;
            hideUntil = end;
        }
        if (stale != null)
            foreach (var h in stale)
                Folded.Remove(h);
        return Folded.Count == 0 ? null : hidden;
    }

    /// <summary>
    /// Moves folds with an edit: those below it by the lines it added or removed; one on a line the edit changed (or
    /// split) stays; others inside the replaced lines are dropped.
    /// </summary>
    public void Shift(CodeChange change)
    {
        if (Folded.Count == 0)
            return;
        var removedEnd = change.FirstLine + change.RemovedLines;
        var delta = change.InsertedLines - change.RemovedLines;
        var moved = new List<int>();
        foreach (var h in Folded)
        {
            if (h >= removedEnd)
                moved.Add(h + delta);
            else if (h < change.FirstLine || h == change.FirstLine && change.RemovedLines == 1 && change.InsertedLines > 0)
                moved.Add(h);
        }
        Folded.Clear();
        foreach (var h in moved)
            if (h >= 0)
                Folded.Add(h);
    }

    /// <summary>
    /// Calls found with each non-blank line and its path: the texts of the lines enclosing it (less indented, above it)
    /// and its own, joined by newlines. The path is built only for lines whose own text is in <paramref name="texts"/>.
    /// </summary>
    private void ForEachPath(HashSet<string> texts, Action<int, string> found)
    {
        var stack = new List<(int Indent, string Text)>();
        for (var l = 0; l < Doc.LineCount; l++)
        {
            var indent = IndentOf(l);
            if (indent < 0)
                continue;
            while (stack.Count > 0 && stack[^1].Indent >= indent)
                stack.RemoveAt(stack.Count - 1);
            var text = Doc.GetLine(l);
            if (texts.Contains(text))
                found(l, string.Join("\n", stack.Select(s => s.Text).Append(text)));
            stack.Add((indent, text));
        }
    }

    /// <summary>
    /// The folded headers by their path (their text and the lines enclosing them) and which same-path line each is, to
    /// find them again in a new text
    /// </summary>
    public List<(string Path, int Occurrence)> Keys()
    {
        var keys = new List<(string, int)>();
        if (Folded.Count == 0)
            return keys;
        var texts = Folded.Where(h => h < Doc.LineCount).Select(h => Doc.GetLine(h)).ToHashSet();
        var counts = new Dictionary<string, int>();
        ForEachPath(texts, (l, path) =>
        {
            counts.TryGetValue(path, out var n);
            counts[path] = n + 1;
            if (Folded.Contains(l))
                keys.Add((path, n));
        });
        return keys;
    }

    /// <summary>Folds the lines Keys() named, in the document as it now is (a header no longer there is skipped)</summary>
    public void Restore(List<(string Path, int Occurrence)> keys)
    {
        Folded.Clear();
        Version++;
        if (keys == null || keys.Count == 0)
            return;
        var wanted = keys.ToHashSet();
        var texts = keys.Select(k => k.Path[(k.Path.LastIndexOf('\n') + 1)..]).ToHashSet();
        var counts = new Dictionary<string, int>();
        ForEachPath(texts, (l, path) =>
        {
            counts.TryGetValue(path, out var n);
            counts[path] = n + 1;
            if (wanted.Contains((path, n)) && CanFold(l))
                Folded.Add(l);
        });
    }
}
