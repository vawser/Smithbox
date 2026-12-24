namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// The editing model behind the code editor widget: document, cursors, undo history and every editing and navigation
/// command. Has no ImGui dependency, so it can be checked without the app (Claude/Tools/CodeEditorCheck); the widget
/// only maps keys and mouse to these commands and draws the result.
///
/// Several cursors are supported throughout. Edits are applied from the last cursor to the first, and every edit
/// moves the other cursors with the text (<see cref="ApplyEdit"/>), so each cursor's positions stay valid.
/// </summary>
public sealed class CodeEditorState
{
    private readonly List<CodeCursor> CursorList = new() { new CodeCursor(default) };
    private int PrimaryIndex;
    private CodeUndoGroup Pending;

    public CodeDocument Document { get; } = new();

    public CodeUndoStack UndoStack { get; } = new();

    public IReadOnlyList<CodeCursor> Cursors => CursorList;

    /// <summary>
    /// The cursor the view follows when scrolling (the one placed last).
    /// </summary>
    public CodeCursor Primary => CursorList[PrimaryIndex];

    public bool ReadOnly { get; set; }

    /// <summary>
    /// Shows the text with its markup applied: the caret steps over the hidden tags, and deleting keeps them paired.
    /// Null for the raw text.
    /// </summary>
    public CodeDisplay Display { get; set; }

    private static readonly (int Start, int End)[] NothingHidden = Array.Empty<(int, int)>();

    private IReadOnlyList<(int Start, int End)> HiddenIn(string line) => Display?.HiddenRanges(line) ?? NothingHidden;

    /// <summary>
    /// Moves any caret or anchor that is inside a hidden tag to its end.
    /// </summary>
    public void LeaveHidden()
    {
        if (Display == null)
            return;

        CodePosition Out(CodePosition p)
        {
            foreach (var (s, e) in HiddenIn(Document.GetLine(p.Line)))
            {
                if (s < p.Column && p.Column < e)
                    return p with { Column = e };
            }
            return p;
        }

        for (var i = 0; i < CursorList.Count; i++)
        {
            var c = CursorList[i];
            var (anchor, caret) = (Out(c.Anchor), Out(c.Caret));
            if (anchor != c.Anchor || caret != c.Caret)
                CursorList[i] = new CodeCursor(anchor, caret, c.PreferredColumn);
        }
    }

    public int TabSize { get; set; } = 4;

    /// <summary>
    /// Tab inserts spaces up to the next tab stop instead of a tab character.
    /// </summary>
    public bool InsertSpaces { get; set; }

    /// <summary>
    /// The line comment marker used by <see cref="ToggleLineComment"/>, or null when the language has none.
    /// </summary>
    public string LineCommentPrefix { get; set; } = "--";

    /// <summary>
    /// Milliseconds clock used for undo merging. Replaced by the check tool to make merging deterministic.
    /// </summary>
    public Func<long> Clock { get; set; } = () => Environment.TickCount64;

    public string IndentUnit => InsertSpaces ? CodeText.Repeat(' ', TabSize) : "\t";

    // ------------------------------------------------------------------
    // Text and cursors
    // ------------------------------------------------------------------

    /// <summary>
    /// Replaces the whole text, puts the caret at the start and clears the undo history.
    /// </summary>
    public void SetText(string text)
    {
        Document.SetText(text ?? "");
        UndoStack.Clear();
        CursorList.Clear();
        CursorList.Add(new CodeCursor(default));
        PrimaryIndex = 0;
    }

    public string GetText() => Document.GetText();

    /// <summary>
    /// Replaces all cursors with one.
    /// </summary>
    public void SetCursor(CodePosition at)
    {
        SetSelection(at, at);
    }

    /// <summary>
    /// Replaces all cursors with one selection from <paramref name="anchor"/> to <paramref name="caret"/>.
    /// </summary>
    public void SetSelection(CodePosition anchor, CodePosition caret)
    {
        CursorList.Clear();
        CursorList.Add(new CodeCursor(Document.Clamp(anchor), Document.Clamp(caret)));
        PrimaryIndex = 0;
        UndoStack.Seal();
    }

    /// <summary>
    /// Moves the primary caret, keeping its anchor (shift+click), and drops the other cursors.
    /// </summary>
    public void ExtendSelection(CodePosition caret)
    {
        SetSelection(Primary.Anchor, caret);
    }

    /// <summary>
    /// Changes only the primary cursor (a mouse drag after Alt+click keeps the other cursors). Cursors that come to
    /// overlap are merged.
    /// </summary>
    public void SetPrimarySelection(CodePosition anchor, CodePosition caret)
    {
        CursorList[PrimaryIndex] = new CodeCursor(Document.Clamp(anchor), Document.Clamp(caret));
        Normalize();
        UndoStack.Seal();
    }

    /// <summary>
    /// Adds a cursor and makes it the primary one. Cursors that overlap are merged.
    /// </summary>
    public void AddCursor(CodePosition anchor, CodePosition caret)
    {
        CursorList.Add(new CodeCursor(Document.Clamp(anchor), Document.Clamp(caret)));
        PrimaryIndex = CursorList.Count - 1;
        Normalize();
        UndoStack.Seal();
    }

    /// <summary>
    /// Drops every cursor but the primary one.
    /// </summary>
    public void ClearSecondaryCursors()
    {
        var p = Primary;
        CursorList.Clear();
        CursorList.Add(p);
        PrimaryIndex = 0;
    }

    public bool HasSelection => CursorList.Any(c => c.HasSelection);

    public void SelectAll()
    {
        SetSelection(Document.Start, Document.End);
    }

    /// <summary>
    /// Selects the word (or run of punctuation or whitespace) at a position (double-click).
    /// </summary>
    public void SelectWordAt(CodePosition at)
    {
        var (start, end) = WordRangeAt(Document.Clamp(at));
        SetSelection(start, end);
    }

    /// <summary>
    /// Selects a whole line including its line break (triple-click).
    /// </summary>
    public void SelectLine(int line)
    {
        line = Math.Clamp(line, 0, Document.LineCount - 1);
        var end = line + 1 < Document.LineCount ? new CodePosition(line + 1, 0) : new CodePosition(line, Document.GetLineLength(line));
        SetSelection(new CodePosition(line, 0), end);
    }

    /// <summary>
    /// The start and end of the word, punctuation or whitespace run around a position. The character at the position
    /// decides the class; at the end of a line, the character before it does.
    /// </summary>
    public (CodePosition Start, CodePosition End) WordRangeAt(CodePosition at)
    {
        var line = Document.GetLine(at.Line);
        if (line.Length == 0)
            return (at, at);

        var i = at.Column < line.Length ? at.Column : at.Column - 1;
        var cls = CodeText.ClassOf(line[i]);
        var s = i;
        var e = i + 1;
        while (s > 0 && CodeText.ClassOf(line[s - 1]) == cls)
            s--;
        while (e < line.Length && CodeText.ClassOf(line[e]) == cls)
            e++;
        return (new CodePosition(at.Line, s), new CodePosition(at.Line, e));
    }

    /// <summary>
    /// The selected text of every cursor in document order, joined by "\n". Empty when nothing is selected.
    /// </summary>
    public string GetSelectedText()
    {
        return CodeText.Join(CursorList.Where(c => c.HasSelection).Select(c => Document.GetText(c.Start, c.End)));
    }

    // ------------------------------------------------------------------
    // Navigation
    // ------------------------------------------------------------------

    public void MoveLeft(bool extend, bool word)
    {
        MoveEach(c =>
        {
            if (!extend && c.HasSelection)
                return new CodeCursor(c.Start);
            var p = word ? WordLeft(c.Caret) : PrevCharPos(c.Caret);
            return extend ? new CodeCursor(c.Anchor, p) : new CodeCursor(p);
        });
    }

    public void MoveRight(bool extend, bool word)
    {
        MoveEach(c =>
        {
            if (!extend && c.HasSelection)
                return new CodeCursor(c.End);
            var p = word ? WordRight(c.Caret) : NextCharPos(c.Caret);
            return extend ? new CodeCursor(c.Anchor, p) : new CodeCursor(p);
        });
    }

    /// <summary>
    /// Moves up (negative) or down (positive) by a number of lines, aiming for the cursor's preferred column.
    /// Moving up from the first line goes to its start; moving down from the last line goes to its end.
    /// </summary>
    public void MoveVertical(int lines, bool extend)
    {
        MoveEach(c =>
        {
            var from = !extend && c.HasSelection ? (lines < 0 ? c.Start : c.End) : c.Caret;
            var visual = c.PreferredColumn >= 0 ? c.PreferredColumn : CodeText.VisualColumn(Document.GetLine(from.Line), from.Column, TabSize);
            var targetLine = from.Line + lines;

            CodePosition p;
            if (targetLine < 0)
                p = Document.Start;
            else if (targetLine >= Document.LineCount)
                p = Document.End;
            else
                p = new CodePosition(targetLine, CodeText.ColumnFromVisual(Document.GetLine(targetLine), visual, TabSize));

            return extend ? new CodeCursor(c.Anchor, p, visual) : new CodeCursor(p, p, visual);
        });
    }

    /// <summary>
    /// Smart home: to the first non-whitespace character, or to column 0 when already there.
    /// </summary>
    public void MoveHome(bool extend)
    {
        MoveEach(c =>
        {
            var line = Document.GetLine(c.Caret.Line);
            var indent = CodeText.LeadingWhitespace(line).Length;
            var col = c.Caret.Column == indent ? 0 : indent;
            var p = new CodePosition(c.Caret.Line, col);
            return extend ? new CodeCursor(c.Anchor, p) : new CodeCursor(p);
        });
    }

    public void MoveEnd(bool extend)
    {
        MoveEach(c =>
        {
            var p = new CodePosition(c.Caret.Line, Document.GetLineLength(c.Caret.Line));
            return extend ? new CodeCursor(c.Anchor, p) : new CodeCursor(p);
        });
    }

    public void MoveDocumentStart(bool extend)
    {
        SetSelection(extend ? Primary.Anchor : Document.Start, Document.Start);
    }

    public void MoveDocumentEnd(bool extend)
    {
        SetSelection(extend ? Primary.Anchor : Document.End, Document.End);
    }

    public CodePosition PrevCharPos(CodePosition p)
    {
        // Past any hidden tag to the character before it
        var from = p;
        foreach (var (s, e) in HiddenIn(Document.GetLine(p.Line)).Reverse())
        {
            if (s < p.Column && p.Column <= e)
                p = p with { Column = s };
        }
        if (p is { Line: 0, Column: 0 })
            return from.Column > 0 && Display != null ? from : p;

        if (p.Column > 0)
        {
            var line = Document.GetLine(p.Line);
            var col = p.Column - 1;
            if (col > 0 && char.IsLowSurrogate(line[col]) && char.IsHighSurrogate(line[col - 1]))
                col--;
            return new CodePosition(p.Line, col);
        }
        if (p.Line > 0)
            return new CodePosition(p.Line - 1, Document.GetLineLength(p.Line - 1));
        return p;
    }

    public CodePosition NextCharPos(CodePosition p)
    {
        var line = Document.GetLine(p.Line);

        // Past any hidden tag to the character after it
        var from = p;
        foreach (var (s, e) in HiddenIn(line))
        {
            if (s <= p.Column && p.Column < e)
                p = p with { Column = e };
        }
        if (p.Column >= line.Length && p.Line + 1 >= Document.LineCount)
            return from;

        if (p.Column < line.Length)
        {
            var col = p.Column + 1;
            if (col < line.Length && char.IsLowSurrogate(line[col]) && char.IsHighSurrogate(line[col - 1]))
                col++;
            return new CodePosition(p.Line, col);
        }
        if (p.Line + 1 < Document.LineCount)
            return new CodePosition(p.Line + 1, 0);
        return p;
    }

    /// <summary>
    /// Ctrl+Left: skip whitespace, then the run of word or punctuation characters before it. At column 0, the end of
    /// the previous line.
    /// </summary>
    public CodePosition WordLeft(CodePosition p)
    {
        if (p.Column == 0)
            return PrevCharPos(p);

        var line = Document.GetLine(p.Line);
        if (VisibleColumns(line) is { } visible)
        {
            // The same, over the text without its hidden tags
            var v = visible.Count(c => c < p.Column);
            if (v == 0)
                return PrevCharPos(p);
            var target = WordLeftIn(string.Concat(visible.Select(c => line[c])), v);
            return new CodePosition(p.Line, visible[target]);
        }

        return new CodePosition(p.Line, WordLeftIn(line, p.Column));
    }

    /// <summary>
    /// The columns of a line's visible characters, or null when none are hidden.
    /// </summary>
    private List<int> VisibleColumns(string line)
    {
        var hidden = HiddenIn(line);
        return hidden.Count == 0
            ? null
            : Enumerable.Range(0, line.Length).Where(c => !hidden.Any(h => h.Start <= c && c < h.End)).ToList();
    }

    private static int WordLeftIn(string line, int i)
    {
        while (i > 0 && CodeText.ClassOf(line[i - 1]) == CodeText.CharClass.Whitespace)
            i--;
        if (i > 0)
        {
            var cls = CodeText.ClassOf(line[i - 1]);
            while (i > 0 && CodeText.ClassOf(line[i - 1]) == cls)
                i--;
        }
        return i;
    }

    /// <summary>
    /// Ctrl+Right: skip whitespace, then the run of word or punctuation characters after it. At the end of a line,
    /// the start of the next line.
    /// </summary>
    public CodePosition WordRight(CodePosition p)
    {
        var line = Document.GetLine(p.Line);
        if (p.Column >= line.Length)
            return NextCharPos(p);

        if (VisibleColumns(line) is { } visible)
        {
            var v = visible.Count(c => c < p.Column);
            if (v == visible.Count)
                return NextCharPos(p);
            var target = WordRightIn(string.Concat(visible.Select(c => line[c])), v);
            return new CodePosition(p.Line, visible[target - 1] + 1);
        }

        return new CodePosition(p.Line, WordRightIn(line, p.Column));
    }

    private static int WordRightIn(string line, int i)
    {
        while (i < line.Length && CodeText.ClassOf(line[i]) == CodeText.CharClass.Whitespace)
            i++;
        if (i < line.Length)
        {
            var cls = CodeText.ClassOf(line[i]);
            while (i < line.Length && CodeText.ClassOf(line[i]) == cls)
                i++;
        }
        return i;
    }

    /// <summary>
    /// Moves every cursor with <paramref name="move"/>, then merges cursors that meet (the view's own moves, such as by
    /// wrapped row, use this).
    /// </summary>
    public void MoveCursors(Func<CodeCursor, CodeCursor> move) => MoveEach(move);

    private void MoveEach(Func<CodeCursor, CodeCursor> move)
    {
        for (var i = 0; i < CursorList.Count; i++)
            CursorList[i] = move(CursorList[i]);
        Normalize();
        UndoStack.Seal();
    }

    // ------------------------------------------------------------------
    // Editing
    // ------------------------------------------------------------------

    /// <summary>
    /// Types or pastes text at every cursor, replacing selections. When pasting several lines with the same number of
    /// cursors, each cursor gets one line.
    /// </summary>
    public void InsertText(string text, CodeEditKind kind = CodeEditKind.Typing)
    {
        text = CodeText.NormalizeNewlines(text);
        if (!Begin(kind))
            return;

        List<string> perCursor = null;
        if (CursorList.Count > 1 && kind == CodeEditKind.Paste)
        {
            var lines = CodeText.SplitLines(text);
            if (lines.Count == CursorList.Count)
                perCursor = lines;
        }

        for (var i = CursorList.Count - 1; i >= 0; i--)
        {
            var c = CursorList[i];
            var end = ApplyEdit(c.Start, c.End, perCursor != null ? perCursor[i] : text);
            CursorList[i] = new CodeCursor(end);
        }

        End();
    }

    public void Paste(string text) => InsertText(text, CodeEditKind.Paste);

    /// <summary>
    /// Enter: a line break followed by the current line's indentation (up to the caret).
    /// </summary>
    public void NewLine()
    {
        if (!Begin(CodeEditKind.Typing))
            return;

        for (var i = CursorList.Count - 1; i >= 0; i--)
        {
            var c = CursorList[i];
            var line = Document.GetLine(c.Start.Line);
            var indent = CodeText.LeadingWhitespace(line);
            if (indent.Length > c.Start.Column)
                indent = indent.Substring(0, c.Start.Column);
            var end = ApplyEdit(c.Start, c.End, "\n" + indent);
            CursorList[i] = new CodeCursor(end);
        }

        End();
    }

    /// <summary>
    /// Backspace: deletes the selection, or the character (or word) before the caret. With <see cref="InsertSpaces"/>,
    /// in leading spaces it deletes back to the previous tab stop.
    /// </summary>
    public void Backspace(bool word)
    {
        if (!Begin(CodeEditKind.Backspace))
            return;

        for (var i = CursorList.Count - 1; i >= 0; i--)
        {
            var c = CursorList[i];
            if (c.HasSelection)
            {
                CursorList[i] = new CodeCursor(ApplyEdit(c.Start, c.End, ""));
                continue;
            }

            var p = c.Caret;
            CodePosition from;
            if (word)
            {
                from = WordLeft(p);
            }
            else
            {
                var before = Document.GetLine(p.Line).Substring(0, p.Column);
                if (InsertSpaces && before.Length > 0 && before.All(ch => ch == ' '))
                {
                    var n = before.Length % TabSize;
                    from = new CodePosition(p.Line, p.Column - (n == 0 ? TabSize : n));
                }
                else
                {
                    from = PrevCharPos(p);
                }
            }

            if (from != p)
                CursorList[i] = new CodeCursor(ApplyEdit(from, p, "", caretAfterKept: true));
        }

        End();
    }

    /// <summary>
    /// Delete: deletes the selection, or the character (or word) after the caret.
    /// </summary>
    public void Delete(bool word)
    {
        if (!Begin(CodeEditKind.Delete))
            return;

        for (var i = CursorList.Count - 1; i >= 0; i--)
        {
            var c = CursorList[i];
            if (c.HasSelection)
            {
                CursorList[i] = new CodeCursor(ApplyEdit(c.Start, c.End, ""));
                continue;
            }

            var p = c.Caret;
            var to = word ? WordRight(p) : NextCharPos(p);
            if (to != p)
                CursorList[i] = new CodeCursor(ApplyEdit(p, to, ""));
        }

        End();
    }

    /// <summary>
    /// Tab: indents the selected lines when a selection spans lines, otherwise inserts a tab (or spaces to the next tab
    /// stop). Shift+Tab outdents.
    /// </summary>
    public void Tab(bool shift)
    {
        if (shift)
        {
            Outdent();
            return;
        }

        if (CursorList.Any(c => c.Start.Line != c.End.Line))
        {
            Indent();
            return;
        }

        if (!Begin(CodeEditKind.Typing))
            return;

        for (var i = CursorList.Count - 1; i >= 0; i--)
        {
            var c = CursorList[i];
            var text = "\t";
            if (InsertSpaces)
            {
                var visual = CodeText.VisualColumn(Document.GetLine(c.Start.Line), c.Start.Column, TabSize);
                text = CodeText.Repeat(' ', TabSize - visual % TabSize);
            }
            CursorList[i] = new CodeCursor(ApplyEdit(c.Start, c.End, text));
        }

        End();
    }

    /// <summary>
    /// Adds one indent unit to the start of every non-empty line the cursors cover.
    /// </summary>
    public void Indent()
    {
        if (!Begin(CodeEditKind.Indent))
            return;

        var unit = IndentUnit;
        foreach (var line in CoveredLines().OrderByDescending(l => l))
        {
            if (Document.GetLineLength(line) > 0)
                ApplyEdit(new CodePosition(line, 0), new CodePosition(line, 0), unit);
        }

        End();
    }

    /// <summary>
    /// Removes one tab, or up to <see cref="TabSize"/> spaces, from the start of every line the cursors cover.
    /// </summary>
    public void Outdent()
    {
        if (!Begin(CodeEditKind.Outdent))
            return;

        foreach (var line in CoveredLines().OrderByDescending(l => l))
        {
            var text = Document.GetLine(line);
            var n = 0;
            if (text.Length > 0 && text[0] == '\t')
                n = 1;
            else
                while (n < TabSize && n < text.Length && text[n] == ' ')
                    n++;

            if (n > 0)
                ApplyEdit(new CodePosition(line, 0), new CodePosition(line, n), "");
        }

        End();
    }

    /// <summary>
    /// Ctrl+/: when every non-blank covered line is commented, removes the markers (and one space after each);
    /// otherwise adds "marker " at the smallest indentation of those lines.
    /// </summary>
    public void ToggleLineComment()
    {
        if (string.IsNullOrEmpty(LineCommentPrefix))
            return;
        if (!Begin(CodeEditKind.Comment))
            return;

        var prefix = LineCommentPrefix;
        var lines = CoveredLines().Where(l => Document.GetLine(l).Trim().Length > 0).OrderByDescending(l => l).ToList();
        if (lines.Count > 0)
        {
            var allCommented = lines.All(l => Document.GetLine(l).TrimStart(' ', '\t').StartsWith(prefix, StringComparison.Ordinal));
            if (allCommented)
            {
                foreach (var l in lines)
                {
                    var text = Document.GetLine(l);
                    var at = CodeText.LeadingWhitespace(text).Length;
                    var len = prefix.Length;
                    if (at + len < text.Length && text[at + len] == ' ')
                        len++;
                    ApplyEdit(new CodePosition(l, at), new CodePosition(l, at + len), "");
                }
            }
            else
            {
                var column = lines.Min(l => CodeText.LeadingWhitespace(Document.GetLine(l)).Length);
                foreach (var l in lines)
                    ApplyEdit(new CodePosition(l, column), new CodePosition(l, column), prefix + " ");
            }
        }

        End();
    }

    /// <summary>
    /// Copies the lines the cursors cover below themselves and moves the cursors onto the copy.
    /// </summary>
    public void DuplicateLines()
    {
        if (!Begin(CodeEditKind.DuplicateLines))
            return;

        foreach (var (first, last) in LineBlocks().OrderByDescending(b => b.First))
        {
            var text = Document.GetText(new CodePosition(first, 0), new CodePosition(last, Document.GetLineLength(last)));
            // Cursors of this block, as they were before the copy is inserted
            var inBlock = Enumerable.Range(0, CursorList.Count)
                .Where(i => CursorList[i].Start.Line >= first && CursorList[i].Start.Line <= last)
                .Select(i => (Index: i, Cursor: CursorList[i]))
                .ToList();
            ApplyEdit(new CodePosition(last, Document.GetLineLength(last)), new CodePosition(last, Document.GetLineLength(last)), "\n" + text);

            var shift = last - first + 1;
            foreach (var (i, c) in inBlock)
            {
                CursorList[i] = new CodeCursor(
                    new CodePosition(c.Anchor.Line + shift, c.Anchor.Column),
                    new CodePosition(c.Caret.Line + shift, c.Caret.Column));
            }
        }

        End();
    }

    /// <summary>
    /// Replaces several ranges (which must not overlap) as one undo step, for Replace and Replace All. The cursors move
    /// with the text. Returns the end of each replacement, in the order given, as positions in the changed document.
    /// </summary>
    public List<CodePosition> ReplaceRanges(IReadOnlyList<(CodePosition Start, CodePosition End, string Text)> edits)
    {
        var ends = new List<CodePosition>();
        if (edits.Count == 0 || !Begin(CodeEditKind.Replace))
            return ends;

        // The ranges and their text are exact: hidden tags in them are replaced like any other text
        var display = Display;
        Display = null;

        // Last first, so earlier positions stay valid; each later end then shifts with the earlier edits
        var order = Enumerable.Range(0, edits.Count).OrderByDescending(i => edits[i].Start).ToList();
        var result = new CodePosition[edits.Count];
        var done = new List<int>();
        foreach (var i in order)
        {
            var e = edits[i];
            var end = ApplyEdit(e.Start, e.End, CodeText.NormalizeNewlines(e.Text));

            // Ends already found lie after this edit: they shift as the cursors do
            foreach (var k in done)
                result[k] = Map(result[k], e.Start, e.End, end);

            result[i] = end;
            done.Add(i);
        }

        Display = display;
        End();
        ends.AddRange(result);
        return ends;
    }

    /// <summary>
    /// Ctrl+Shift+K: deletes the lines the cursors cover. The caret stays in its column on the line that moves up.
    /// </summary>
    public void DeleteLines()
    {
        DeleteLines(CodeEditKind.DeleteLines);
    }

    /// <summary>
    /// Ctrl+X. With a selection, cuts it; with none, cuts the cursors' whole lines. Returns the text for the clipboard.
    /// </summary>
    public string Cut()
    {
        var text = Copy();
        if (ReadOnly || text.Length == 0)
            return text;

        if (HasSelection)
        {
            if (!Begin(CodeEditKind.Cut))
                return text;
            for (var i = CursorList.Count - 1; i >= 0; i--)
            {
                var c = CursorList[i];
                if (c.HasSelection)
                    CursorList[i] = new CodeCursor(ApplyEdit(c.Start, c.End, ""));
            }
            End();
        }
        else
        {
            DeleteLines(CodeEditKind.Cut);
        }

        return text;
    }

    /// <summary>
    /// Ctrl+C. With a selection, the selected text; with none, the cursors' whole lines, each ending with "\n".
    /// </summary>
    public string Copy()
    {
        if (HasSelection)
            return Display?.CopyText(GetSelectedText()) ?? GetSelectedText();

        var blocks = LineBlocks();
        return string.Concat(blocks.Select(b =>
            Document.GetText(new CodePosition(b.First, 0), new CodePosition(b.Last, Document.GetLineLength(b.Last))) + "\n"));
    }

    private void DeleteLines(CodeEditKind kind)
    {
        if (!Begin(kind))
            return;

        // Begin has sorted the cursors, so these line up with CursorList until End
        var preferred = CursorList.Select(c => c.Caret.Column).ToArray();
        foreach (var (first, last) in LineBlocks().OrderByDescending(b => b.First))
        {
            if (last + 1 < Document.LineCount)
                ApplyEdit(new CodePosition(first, 0), new CodePosition(last + 1, 0), "");
            else if (first > 0)
                ApplyEdit(new CodePosition(first - 1, Document.GetLineLength(first - 1)), new CodePosition(last, Document.GetLineLength(last)), "");
            else
                ApplyEdit(new CodePosition(0, 0), new CodePosition(last, Document.GetLineLength(last)), "");
        }

        for (var i = 0; i < CursorList.Count; i++)
        {
            var line = CursorList[i].Caret.Line;
            CursorList[i] = new CodeCursor(Document.Clamp(new CodePosition(line, preferred[i])));
        }

        End();
    }

    // ------------------------------------------------------------------
    // Undo
    // ------------------------------------------------------------------

    public bool CanUndo => !ReadOnly && UndoStack.CanUndo;

    public bool CanRedo => !ReadOnly && UndoStack.CanRedo;

    public void Undo()
    {
        if (ReadOnly || Pending != null)
            return;

        var group = UndoStack.PopUndo();
        if (group == null)
            return;

        for (var i = group.Edits.Count - 1; i >= 0; i--)
        {
            var e = group.Edits[i];
            Document.Replace(e.Start, e.InsertedEnd, e.Removed);
        }

        RestoreCursors(group.Before, group.PrimaryBefore);
    }

    public void Redo()
    {
        if (ReadOnly || Pending != null)
            return;

        var group = UndoStack.PopRedo();
        if (group == null)
            return;

        foreach (var e in group.Edits)
            Document.Replace(e.Start, e.RemovedEnd, e.Inserted);

        RestoreCursors(group.After, group.PrimaryAfter);
    }

    // ------------------------------------------------------------------
    // Internals
    // ------------------------------------------------------------------

    private bool Begin(CodeEditKind kind)
    {
        if (ReadOnly)
            return false;

        Normalize();
        Pending = new CodeUndoGroup(kind, CursorList.ToArray(), PrimaryIndex);
        return true;
    }

    private void End()
    {
        Normalize();
        var group = Pending;
        Pending = null;
        if (group == null || group.Edits.Count == 0)
            return;

        group.After = CursorList.ToArray();
        group.PrimaryAfter = PrimaryIndex;
        UndoStack.Push(group, Clock());
    }

    /// <summary>
    /// Replaces a range, records it for undo and moves every cursor with the text: positions before the range stay,
    /// positions after it shift, positions inside it go to the end of the new text.
    ///
    /// With a <see cref="Display"/>, hidden tags in the range whose other half is outside it are kept, after the new text
    /// (the caret goes between them, or after them with caretAfterKept).
    /// </summary>
    private CodePosition ApplyEdit(CodePosition start, CodePosition end, string text, bool caretAfterKept = false)
    {
        start = Document.Clamp(start);
        end = Document.Clamp(end);
        var kept = "";
        if (Display != null && start < end)
        {
            var removal = Display.Removal(Document, start, end, text.Length > 0);
            (start, end, kept) = (removal.Start, removal.End, removal.Kept);
        }
        var removed = Document.GetText(start, end);
        if (removed.Length == 0 && text.Length == 0)
            return start;

        if (kept.Length > 0 && removed == kept && text.Length == 0)
            return caretAfterKept ? end : start;

        var newEnd = Document.Replace(start, end, text + kept);
        Pending?.Edits.Add(new CodeEdit(start, removed, text + kept));

        var caret = kept.Length > 0 && !caretAfterKept ? CodeText.EndOf(start, text) : newEnd;
        CodePosition Moved(CodePosition p) => kept.Length > 0 && p > start && p <= end ? caret : Map(p, start, end, newEnd);

        for (var i = 0; i < CursorList.Count; i++)
        {
            var c = CursorList[i];
            CursorList[i] = new CodeCursor(Moved(c.Anchor), Moved(c.Caret), c.PreferredColumn);
        }

        return caret;
    }

    private static CodePosition Map(CodePosition p, CodePosition start, CodePosition end, CodePosition newEnd)
    {
        if (p <= start)
            return p;
        if (p < end)
            return newEnd;
        if (p.Line == end.Line)
            return new CodePosition(newEnd.Line, newEnd.Column + p.Column - end.Column);
        return new CodePosition(p.Line + newEnd.Line - end.Line, p.Column);
    }

    private void RestoreCursors(CodeCursor[] cursors, int primary)
    {
        CursorList.Clear();
        foreach (var c in cursors)
            CursorList.Add(new CodeCursor(Document.Clamp(c.Anchor), Document.Clamp(c.Caret)));
        PrimaryIndex = Math.Clamp(primary, 0, CursorList.Count - 1);
        Normalize();
    }

    /// <summary>
    /// The lines each cursor covers. A selection ending at column 0 of a later line does not cover that line.
    /// </summary>
    private IEnumerable<int> CoveredLines()
    {
        var set = new HashSet<int>();
        foreach (var c in CursorList)
        {
            var last = c.End.Line;
            if (c.End.Column == 0 && last > c.Start.Line)
                last--;
            for (var l = c.Start.Line; l <= last; l++)
                set.Add(l);
        }
        return set;
    }

    /// <summary>
    /// The covered lines grouped into runs of consecutive lines.
    /// </summary>
    private List<(int First, int Last)> LineBlocks()
    {
        var blocks = new List<(int First, int Last)>();
        foreach (var l in CoveredLines().OrderBy(l => l))
        {
            if (blocks.Count > 0 && blocks[^1].Last + 1 == l)
                blocks[^1] = (blocks[^1].First, l);
            else
                blocks.Add((l, l));
        }
        return blocks;
    }

    /// <summary>
    /// Sorts the cursors by position and merges overlapping ones, keeping track of the primary cursor.
    /// </summary>
    private void Normalize()
    {
        for (var i = 0; i < CursorList.Count; i++)
        {
            var c = CursorList[i];
            CursorList[i] = new CodeCursor(Document.Clamp(c.Anchor), Document.Clamp(c.Caret), c.PreferredColumn);
        }

        if (CursorList.Count == 1)
        {
            PrimaryIndex = 0;
            return;
        }

        var primaryCaret = CursorList[PrimaryIndex].Caret;
        var sorted = CursorList.OrderBy(c => c.Start).ThenBy(c => c.End).ToList();
        var merged = new List<CodeCursor>();
        foreach (var c in sorted)
        {
            if (merged.Count > 0)
            {
                var last = merged[^1];
                if (c.Start < last.End || c.Start == last.Start)
                {
                    var s = last.Start;
                    var e = CodePosition.Max(last.End, c.End);
                    merged[^1] = last.IsForward ? new CodeCursor(s, e) : new CodeCursor(e, s);
                    continue;
                }
            }
            merged.Add(c);
        }

        CursorList.Clear();
        CursorList.AddRange(merged);

        PrimaryIndex = CursorList.Count - 1;
        for (var i = 0; i < CursorList.Count; i++)
        {
            if (CursorList[i].Start <= primaryCaret && primaryCaret <= CursorList[i].End)
            {
                PrimaryIndex = i;
                break;
            }
        }
    }
}
