using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text;
using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Interface.CodeEditor;

namespace StudioCore.Editors.TextEditor;

/// <summary>
/// A multiline text box that can show and edit Arabic-script text.
///
/// Text without Arabic script is edited in the code editor (CodeEditorWidget: undo, find and
/// replace, tags coloured as HTML). Only when the text holds Arabic script (or the first such
/// character is typed) does the shaped box take over: the code editor and ImGui's InputText draw
/// codepoints left to right with no shaping, so Persian text there reads as isolated letters in
/// reverse order.
///
/// The shaped box keeps the logical string as its text (so what is written to the FMG never
/// changes) and does its own layout: each line is shaped by TextShaper into visual order, then
/// wrapped and drawn with the window draw list. The caret, the selection, mouse picking and the
/// arrow keys all translate between the logical text and that visual layout.
///
/// Given the game's TextMarkup, the right-click menu can format the selection, and the code editor shows the text with
/// its tags applied unless Show Raw Text is on. The shaped box always shows the raw text.
/// </summary>
public static class RtlTextInput
{
    /// <summary>
    /// Draws the box and returns true when the text changed this frame. The caller commits on
    /// <see cref="Deactivated"/>, which fires on the frame the box is left.
    /// </summary>
    /// <summary>
    /// The height of a box showing <paramref name="rows"/> rows (for a box's smallest height).
    /// </summary>
    public static float RowsHeight(int rows) =>
        rows * ImGui.GetTextLineHeightWithSpacing() + ImGui.GetStyle().FramePadding.Y * 2 + 1f;

    /// <summary>
    /// The most a box grows to fit its text: half the window (at least 150px), so a long description doesn't push the
    /// other fields off screen. The box scrolls inside past that.
    /// </summary>
    public static float MaxFitHeight() => Math.Max(150f * DPI.UIScale(), ImGui.GetWindowHeight() * 0.5f);

    /// <summary>
    /// Draws the box at the height that shows all of its text without a vertical scrollbar, kept between
    /// <paramref name="minHeight"/> and <paramref name="maxHeight"/> (past that it scrolls). A width of 0 or less fills the
    /// space available. Otherwise as <see cref="Draw"/>.
    /// </summary>
    /// <param name="markup">The formatting the game's text supports (TextMarkup.For), or null for none.</param>
    public static bool DrawFit(string id, ref string text, float width, float minHeight, float maxHeight, TextMarkup markup = null)
    {
        var state = GetState(id);
        state.Markup = markup;
        var incoming = text ?? "";

        float fit;
        if (!state.Active && !state.PendingCommit && !TextShaper.ContainsRtl(incoming))
        {
            // The code editor: its own rows (adopting a newly selected entry first, so it is measured this frame)
            fit = PreparePlainBox(state, incoming).FitHeight();
        }
        else
        {
            // The shaped box wraps too; estimate from the wrapped text
            fit = TextHeight(incoming) + ImGui.GetStyle().WindowPadding.Y * 2;
        }

        var height = Math.Clamp(fit, minHeight, Math.Max(minHeight, maxHeight));
        return Draw(id, ref text, new Vector2(width > 0 ? width : -1, height), markup);
    }

    public static bool Draw(string id, ref string text, Vector2 size, TextMarkup markup = null)
    {
        var state = GetState(id);
        state.Markup = markup;
        var frame = ImGui.GetFrameCount();
        var requested = state.PendingCommit;

        state.PendingCommit = false;
        state.Deactivated = false;
        state.Hovered = false;
        state.Changed = false;

        // A box that stopped being drawn while in use (the editor was switched by a key) drops its
        // edit, as ImGui does for its own text boxes: the entry it was editing may no longer be shown.
        if (state.Active && frame - state.LastDrawFrame > 1)
        {
            state.Active = false;
        }

        state.LastDrawFrame = frame;

        var incoming = text ?? "";

        // Text without Arabic script is edited in the code editor
        if (!state.Active && !requested && !TextShaper.ContainsRtl(incoming))
            return DrawPlain(id, state, ref text, size);

        // Another entry was selected: adopt its text while the box isn't in use
        if (!state.Active && !requested && state.Text != incoming)
        {
            state.Text = incoming;
            state.Cursor = Math.Min(state.Cursor, state.Text.Length);
            state.Anchor = Math.Min(state.Anchor, state.Text.Length);
        }

        var width = size.X > 0 ? size.X : ImGui.GetContentRegionAvail().X;

        // NoNavInputs: the arrow keys move the caret, not ImGui's keyboard navigation
        ImGui.BeginChild($"##{id}", new Vector2(width, size.Y), ImGuiChildFlags.Borders, ImGuiWindowFlags.NoNavInputs);

        // Anywhere over the box, its scrollbar included (even while that is being dragged)
        state.Hovered = ImGui.IsWindowHovered(ImGuiHoveredFlags.AllowWhenBlockedByActiveItem);

        DrawContents(state);

        ImGui.EndChild();

        // Hand our text back when it changed, and also when the box was left by a Save
        if (state.Changed || requested)
            text = state.Text;

        if (requested)
            state.Deactivated = true;

        return state.Changed;
    }

    /// <summary>True on the frame the box is left; the caller commits then.</summary>
    public static bool Deactivated(string id)
    {
        var state = GetState(id);

        if (!state.Deactivated)
            return false;

        state.Deactivated = false;

        return true;
    }

    /// <summary>
    /// The height a text takes in a box (for sizing the box): its rows, wrapped at the width available when Wrap Text
    /// is on, at the code editor's row height.
    /// </summary>
    public static float TextHeight(string text)
    {
        text ??= "";
        var style = ImGui.GetStyle();
        var size = CFG.Current.TextEditor.TextEditor_Contents_Wrap_Text
            ? ImGui.CalcTextSize(text, false, MathF.Max(1f, ImGui.GetContentRegionAvail().X - style.ScrollbarSize - style.WindowPadding.X * 2))
            : ImGui.CalcTextSize(text);
        var rows = MathF.Max(1f, MathF.Round(size.Y / ImGui.GetFontSize()));
        return rows * ImGui.GetTextLineHeightWithSpacing();
    }

    /// <summary>Whether the mouse is over the box, for tooltips.</summary>
    public static bool IsHovered(string id)
    {
        return GetState(id).Hovered;
    }

    /// <summary>Whether a shaped box is being edited, so editor shortcuts leave the keys to it.</summary>
    public static bool AnyActive
    {
        get
        {
            var frame = ImGui.GetFrameCount();

            foreach (var state in States.Values)
            {
                if (state.Active && frame - state.LastDrawFrame <= 2)
                    return true;
            }

            return false;
        }
    }

    /// <summary>
    /// Called once a frame, after ImGui's NewFrame. While a shaped box is being edited, report text
    /// input as ImGui does for its own text boxes, so every shortcut that checks WantTextInput
    /// leaves the keys to the box.
    /// </summary>
    public static void UpdateFrameState()
    {
        if (AnyActive)
            ImGui.GetIO().WantTextInput = true;
    }

    /// <summary>
    /// Leaves the box being edited without a mouse click (the Save keybind), so its edit is
    /// committed by the frame that follows.
    /// </summary>
    public static void DeactivateAll()
    {
        // The plain boxes (code editors) leave on their next draw, which commits their edits
        CodeEditorWidget.DeactivateAll();

        foreach (var state in States.Values)
        {
            if (!state.Active)
                continue;

            state.Active = false;
            state.PendingCommit = true;
        }
    }

    #region State

    private sealed class State
    {
        public string Text = "";
        public string Original = "";
        public CodeEditorWidget Box;      // the plain text box (text without Arabic script)
        public string BoxText;            // the text the box was last filled with or handed back
        public int BoxRevision = -1;
        public TextMarkup Markup;
        public Action<CodeWordHit?> MenuItems;
        public bool MenuWasOpen;
        public int Cursor;
        public int Anchor;
        public bool Active;
        public bool Hovered;
        public bool Changed;
        public bool Deactivated;
        public bool PendingCommit;
        public int LastDrawFrame = -10;
        public bool WordSelect;
        public int ScrolledCaret = -1;
        public double CaretTime;
        public readonly List<(string Text, int Cursor, int Anchor)> Undo = new();
        public readonly List<(string Text, int Cursor, int Anchor)> Redo = new();

        public Layout Layout;
        public string LayoutText;
        public float LayoutWidth;
        public float LayoutFontSize;
    }

    private static readonly Dictionary<string, State> States = new();

    private static State GetState(string id)
    {
        if (!States.TryGetValue(id, out var state))
        {
            state = new State();
            States[id] = state;
        }

        return state;
    }

    #endregion

    #region Plain text box

    /// <summary>
    /// The code editor (CodeEditorWidget, with game text markup coloured as HTML), for text without Arabic script.
    /// When the first Arabic-script character is typed, the edit carries on in the shaped box. Tab leaves the box and Escape
    /// cancels the edit, as in ImGui's text box. Ctrl+Z undoes while in the box.
    /// </summary>
    private static bool DrawPlain(string id, State state, ref string text, Vector2 size)
    {
        var before = text ?? "";
        var box = PreparePlainBox(state, before);

        var wasActive = box.IsActive;
        box.Draw(id, size);

        if (box.IsActive && !wasActive)
            state.Original = before;

        state.Hovered = box.IsHovered;
        state.Deactivated = box.Committed;
        state.Text = state.BoxText;

        // Only join the text when the box's document changed
        var revision = box.State.Document.Revision;
        if (revision == state.BoxRevision)
            return false;

        var previous = state.BoxText;
        var value = box.GetText();
        state.BoxRevision = revision;
        state.BoxText = value;
        state.Text = value;

        if (value == before)
            return false;

        text = value;
        state.Changed = true;

        if (box.IsActive && TextShaper.ContainsRtl(value))
        {
            // Carry on in the shaped box, with the caret where the edit happened. Original stays the text from before
            // the box was entered.
            var caret = EditEnd(previous, value);

            box.Release();

            state.Active = true;
            state.Cursor = caret;
            state.Anchor = caret;
            state.CaretTime = ImGui.GetTime();
            state.ScrolledCaret = -1;
            state.Undo.Clear();
            state.Redo.Clear();
            state.Undo.Add((previous, Math.Min(caret, previous.Length), Math.Min(caret, previous.Length)));
        }

        return true;
    }

    /// <summary>
    /// The code editor for a box (made on first use), set up as an input box, with the caller's text adopted while it isn't
    /// in use: another entry was selected, or the text changed outside the box (undo, a tool).
    /// </summary>
    private static CodeEditorWidget PreparePlainBox(State state, string text)
    {
        var box = state.Box ??= new CodeEditorWidget(HtmlLanguage.Instance)
        {
            ShowLineNumbers = false,
            TabTypesTab = false,
            EscapeReverts = true,
            InputStyle = true,
            ScrollPastEnd = false,
        };
        box.WordWrap = CFG.Current.TextEditor.TextEditor_Contents_Wrap_Text;
        box.Display = CFG.Current.TextEditor.TextEditor_Contents_Show_Raw_Text ? null : state.Markup;
        box.ContextMenuItems = state.Markup == null ? null : state.MenuItems ??= _ =>
        {
            var (start, end) = box.GetSelection();
            TextMarkupMenu.Draw(state.Markup, box.GetText(), start, end, r => box.ReplaceAllText(r.Text, r.Start, r.End));
        };

        if (!box.IsActive && text != state.BoxText)
        {
            box.SetText(text);
            state.BoxText = text;
            state.BoxRevision = box.State.Document.Revision;
        }
        return box;
    }

    /// <summary>Where an edit ended: the end of what differs between the two texts.</summary>
    private static int EditEnd(string previous, string current)
    {
        var prefix = 0;

        while (prefix < previous.Length && prefix < current.Length && previous[prefix] == current[prefix])
            prefix++;

        var suffix = 0;

        while (suffix < previous.Length - prefix && suffix < current.Length - prefix &&
               previous[previous.Length - 1 - suffix] == current[current.Length - 1 - suffix])
            suffix++;

        return current.Length - suffix;
    }

    #endregion

    #region Layout

    private sealed class LineInfo
    {
        public int Start;          // index of the line's first character in the whole text
        public string Source;      // the line as stored, logical order
        public string Visual;      // shaped and reordered for drawing
        public int[] Map;          // visual index -> index within Source
        public bool Rtl;
    }

    private sealed class Row
    {
        public LineInfo Line;
        public int VisStart;       // first visual character on this row (index within Line.Visual)
        public int VisEnd;         // one past the last
        public float X;            // left of the drawn text, within the content region
        public float Top;
    }

    private sealed class Layout
    {
        /// <summary>Rows in drawing order, top to bottom.</summary>
        public readonly List<Row> Rows = new();
        public readonly List<LineInfo> Lines = new();
        public float LineHeight;

        public int LineAt(int index)
        {
            for (int i = Lines.Count - 1; i >= 0; i--)
            {
                if (index >= Lines[i].Start)
                    return i;
            }

            return 0;
        }

        /// <summary>Where a logical caret position sits in the visual order of its line.</summary>
        public int VisualIndexForLogical(LineInfo line, int local)
        {
            if (!line.Rtl)
                return Math.Clamp(local, 0, line.Visual.Length);

            // The caret is left of every visual character whose logical index is after it
            var count = 0;

            for (int v = 0; v < line.Map.Length; v++)
            {
                if (line.Map[v] >= local)
                    count++;
            }

            return count;
        }

        /// <summary>The logical caret position of a visual position within its line.</summary>
        public int LogicalIndexForVisual(LineInfo line, int visual)
        {
            if (!line.Rtl)
                return Math.Clamp(visual, 0, line.Source.Length);

            if (visual >= line.Map.Length)
                return 0;

            var max = -1;

            for (int v = visual; v < line.Map.Length; v++)
            {
                if (line.Map[v] > max)
                    max = line.Map[v];
            }

            return Math.Clamp(max + 1, 0, line.Source.Length);
        }

        /// <summary>The row of the line that holds the given visual position.</summary>
        public Row RowForVisual(LineInfo line, int visual)
        {
            Row last = null;

            foreach (var row in Rows)
            {
                if (row.Line != line)
                    continue;

                if (row.VisStart <= visual && visual < row.VisEnd)
                    return row;

                if (row.VisEnd == line.Visual.Length && row.VisEnd > row.VisStart)
                {
                    if (visual >= row.VisEnd)
                        last = row;
                }
            }

            // The caret at the very end of the line belongs to the last row of that line
            if (last != null)
                return last;

            foreach (var row in Rows)
            {
                if (row.Line == line)
                    last = row;
            }

            return last;
        }
    }

    /// <summary>The layout of the box's text, rebuilt only when the text, width or font size changes.</summary>
    private static Layout GetLayout(State state, float width)
    {
        var fontSize = ImGui.GetFontSize();

        if (state.Layout != null && state.LayoutWidth == width && state.LayoutFontSize == fontSize &&
            string.Equals(state.LayoutText, state.Text, StringComparison.Ordinal))
        {
            return state.Layout;
        }

        state.Layout = BuildLayout(state.Text, width);
        state.LayoutText = state.Text;
        state.LayoutWidth = width;
        state.LayoutFontSize = fontSize;

        return state.Layout;
    }

    private static Layout BuildLayout(string text, float width)
    {
        var layout = new Layout
        {
            LineHeight = ImGui.GetTextLineHeight(),
        };

        var start = 0;

        while (true)
        {
            var end = text.IndexOf('\n', start);

            var line = new LineInfo
            {
                Start = start,
                Source = end < 0 ? text[start..] : text[start..end],
            };

            line.Visual = TextShaper.ShapeLineWithMap(line.Source, out var map);
            line.Map = map;
            line.Rtl = TextShaper.ContainsRtl(line.Source);

            layout.Lines.Add(line);

            if (end < 0)
                break;

            start = end + 1;
        }

        var top = 0f;

        foreach (var line in layout.Lines)
        {
            top = WrapLine(layout, line, width, top);
        }

        return layout;
    }

    /// <summary>
    /// Split one logical line into the rows it needs, and return the top of the next line.
    /// A right-to-left line starts at the right, so its rows are cut from the end of the visual
    /// string: reading top to bottom is reading the text. Surrogate pairs are never split.
    /// </summary>
    private static float WrapLine(Layout layout, LineInfo line, float width, float top)
    {
        var visual = line.Visual;
        var chunks = new List<(int Start, int End)>();

        if (!line.Rtl)
        {
            var start = 0;

            while (start < visual.Length)
            {
                var end = start;
                var rowWidth = 0f;
                var lastSpace = -1;

                while (end < visual.Length)
                {
                    var charWidth = WidthAt(visual, end);

                    if (end > start && rowWidth + charWidth > width)
                        break;

                    rowWidth += charWidth;

                    if (visual[end] == ' ')
                        lastSpace = end;

                    end += UnitForward(visual, end);
                }

                if (end < visual.Length && lastSpace >= start)
                    end = lastSpace + 1;

                if (end <= start)
                    end = start + UnitForward(visual, start);

                chunks.Add((start, end));
                start = end;
            }
        }
        else
        {
            var end = visual.Length;

            while (end > 0)
            {
                var start = end;
                var rowWidth = 0f;
                var lastSpace = -1;

                while (start > 0)
                {
                    var unit = UnitBackward(visual, start);
                    var charWidth = WidthAt(visual, start - unit);

                    if (start < end && rowWidth + charWidth > width)
                        break;

                    rowWidth += charWidth;
                    start -= unit;

                    if (visual[start] == ' ')
                        lastSpace = start;
                }

                if (start > 0 && lastSpace >= start)
                    start = lastSpace;

                if (start >= end)
                    start = end - UnitBackward(visual, end);

                chunks.Add((start, end));
                end = start;
            }
        }

        if (chunks.Count == 0)
            chunks.Add((0, 0));

        // Right-to-left chunks were collected from the end of the visual string, which is already
        // the drawing order (the text starts at the top right); left-to-right ones were collected
        // from the start.
        foreach (var (start, end) in chunks)
        {
            var rowWidth = 0f;

            for (int v = start; v < end; v++)
            {
                rowWidth += WidthAt(visual, v);
            }

            layout.Rows.Add(new Row
            {
                Line = line,
                VisStart = start,
                VisEnd = end,
                X = line.Rtl ? Math.Max(0f, width - rowWidth) : 0f,
                Top = top,
            });

            top += layout.LineHeight;
        }

        return top;
    }

    private static bool IsPairStart(string s, int i)
    {
        return i + 1 < s.Length && char.IsHighSurrogate(s[i]) && char.IsLowSurrogate(s[i + 1]);
    }

    private static bool IsInsidePair(string s, int i)
    {
        return i > 0 && i < s.Length && char.IsLowSurrogate(s[i]) && char.IsHighSurrogate(s[i - 1]);
    }

    /// <summary>The length of the character that starts at <paramref name="i"/>.</summary>
    private static int UnitForward(string s, int i)
    {
        return IsPairStart(s, i) ? 2 : 1;
    }

    /// <summary>The length of the character that ends just before <paramref name="i"/>.</summary>
    private static int UnitBackward(string s, int i)
    {
        return i >= 2 && IsPairStart(s, i - 2) ? 2 : 1;
    }

    private static readonly Dictionary<int, float> WidthCache = new();
    private static float _widthFontSize = -1f;

    /// <summary>
    /// The width of the character at <paramref name="i"/>. A surrogate pair is measured as one
    /// character: its first half carries the width and its second half is zero.
    /// </summary>
    private static float WidthAt(string s, int i)
    {
        var c = s[i];

        if (IsPairStart(s, i))
            return CodepointWidth(char.ConvertToUtf32(c, s[i + 1]));

        if (IsInsidePair(s, i))
            return 0f;

        return CodepointWidth(c);
    }

    private static float CodepointWidth(int codepoint)
    {
        var size = ImGui.GetFontSize();

        if (size != _widthFontSize)
        {
            WidthCache.Clear();
            _widthFontSize = size;
        }

        if (WidthCache.TryGetValue(codepoint, out var width))
            return width;

        if (codepoint == '\r')
        {
            width = 0f;
        }
        else
        {
            // A lone surrogate has no codepoint of its own: ImGui draws it as the replacement character
            var shown = codepoint is >= 0xD800 and <= 0xDFFF ? "�" : char.ConvertFromUtf32(codepoint);
            width = ImGui.CalcTextSize(shown).X;
        }

        WidthCache[codepoint] = width;

        return width;
    }

    private static float WidthRange(LineInfo line, int from, int to)
    {
        var width = 0f;

        for (int v = from; v < to && v < line.Visual.Length; v++)
        {
            width += WidthAt(line.Visual, v);
        }

        return width;
    }

    private static float CaretX(Layout layout, Row row, int visual)
    {
        var clamped = Math.Clamp(visual, row.VisStart, row.VisEnd);

        return row.X + WidthRange(row.Line, row.VisStart, clamped);
    }

    #endregion

    #region Drawing

    private static void DrawContents(State state)
    {
        var width = Math.Max(40f, ImGui.GetContentRegionAvail().X);
        var viewHeight = Math.Max(1f, ImGui.GetContentRegionAvail().Y);
        var layout = GetLayout(state, width);

        var caret = Math.Clamp(state.Cursor, 0, state.Text.Length);
        var lineIndex = layout.LineAt(caret);
        var line = layout.Lines[lineIndex];
        var local = caret - line.Start;
        var caretVisual = layout.VisualIndexForLogical(line, local);
        var caretRow = layout.RowForVisual(line, caretVisual);
        var caretX = CaretX(layout, caretRow, caretVisual);

        // Keep the caret in view when it moves, but leave the mouse wheel free otherwise
        if (state.Active && state.ScrolledCaret != caret)
        {
            var scrollY = ImGui.GetScrollY();
            var caretTop = caretRow.Top;
            var caretBottom = caretTop + layout.LineHeight;

            if (caretTop < scrollY)
                ImGui.SetScrollY(caretTop);
            else if (caretBottom > scrollY + viewHeight - 4f)
                ImGui.SetScrollY(caretBottom - viewHeight + 8f);

            state.ScrolledCaret = caret;
        }

        // An item over the whole text: it reserves the content (so the scrollbar appears) and takes
        // the mouse, so a drag selects text instead of moving the window (a popup, say).
        var contentHeight = layout.Rows[^1].Top + layout.LineHeight + 4f;

        ImGui.PushItemFlag(ImGuiItemFlags.NoNav, true);
        ImGui.InvisibleButton("##textArea", new Vector2(width, Math.Max(contentHeight, viewHeight)));
        ImGui.PopItemFlag();

        var pressed = ImGui.IsItemActivated();
        var held = ImGui.IsItemActive();
        var origin = ImGui.GetItemRectMin();

        var menuOpen = DrawContextMenu(state);

        var draw = ImGui.GetWindowDrawList();
        var textColor = ImGui.GetColorU32(ImGuiCol.Text);
        var selectColor = ImGui.GetColorU32(ImGuiCol.TextSelectedBg);

        var selStart = Math.Min(state.Cursor, state.Anchor);
        var selEnd = Math.Max(state.Cursor, state.Anchor);

        foreach (var row in layout.Rows)
        {
            var y = origin.Y + row.Top;
            var baseX = origin.X + row.X;

            if (selEnd > selStart)
                DrawSelection(draw, row, selStart, selEnd, baseX, y, selectColor, layout.LineHeight);

            if (row.VisEnd > row.VisStart)
            {
                draw.AddText(new Vector2(baseX, y), textColor, row.Line.Visual[row.VisStart..row.VisEnd]);
            }
        }

        if (state.Active && (ImGui.GetTime() - state.CaretTime) % 1.0 < 0.55)
        {
            var x = origin.X + caretX;
            var y = origin.Y + caretRow.Top;

            draw.AddRectFilled(new Vector2(x, y), new Vector2(x + 1f, y + layout.LineHeight), textColor);
        }

        // While the menu is open the keyboard and clicks are its own, as is the Escape that closes it
        if (!menuOpen && !state.MenuWasOpen)
            HandleInput(state, layout, origin, pressed, held, viewHeight);

        state.MenuWasOpen = menuOpen;
    }

    /// <summary>
    /// The shaped box's right-click menu (the code editor has its own). Returns whether it is open.
    /// </summary>
    private static bool DrawContextMenu(State state)
    {
        if (!ImGui.BeginPopupContextItem("##shapedContext"))
            return false;

        if (!state.Active)
            Activate(state);

        var start = Math.Min(state.Cursor, state.Anchor);
        var end = Math.Max(state.Cursor, state.Anchor);

        if (state.Markup != null)
        {
            TextMarkupMenu.Draw(state.Markup, state.Text, start, end, r =>
            {
                Replace(state, 0, state.Text.Length, r.Text);
                state.Anchor = r.Start;
                state.Cursor = r.End;
            });
            ImGui.Separator();
        }

        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Undo"), "Ctrl+Z", false, state.Undo.Count > 0))
            Undo(state);

        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Redo"), "Ctrl+Y", false, state.Redo.Count > 0))
            Redo(state);

        ImGui.Separator();

        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Cut"), "Ctrl+X", false, start != end))
            Copy(state, true);

        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Copy"), "Ctrl+C", false, start != end))
            Copy(state, false);

        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Paste"), "Ctrl+V"))
            Paste(state);

        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Select_All"), "Ctrl+A"))
        {
            state.Anchor = 0;
            state.Cursor = state.Text.Length;
        }

        ImGui.EndPopup();
        return true;
    }

    private static void DrawSelection(ImDrawListPtr draw, Row row, int selStart, int selEnd, float baseX,
        float y, uint color, float lineHeight)
    {
        var runStart = -1;

        for (int v = row.VisStart; v <= row.VisEnd; v++)
        {
            var selected = false;

            if (v < row.VisEnd)
            {
                var logical = row.Line.Start + row.Line.Map[v];
                selected = logical >= selStart && logical < selEnd;
            }

            if (selected)
            {
                if (runStart < 0)
                    runStart = v;

                continue;
            }

            if (runStart >= 0)
            {
                var x1 = baseX + WidthRange(row.Line, row.VisStart, runStart);
                var x2 = baseX + WidthRange(row.Line, row.VisStart, v);

                draw.AddRectFilled(new Vector2(x1, y), new Vector2(x2, y + lineHeight), color);
                runStart = -1;
            }
        }
    }

    #endregion

    #region Input

    private static void HandleInput(State state, Layout layout, Vector2 origin, bool pressed, bool held,
        float viewHeight)
    {
        var io = ImGui.GetIO();
        var mouse = ImGui.GetMousePos();
        var shift = io.KeyShift;

        if (pressed)
        {
            var wasActive = state.Active;

            if (!state.Active)
                Activate(state);

            var position = HitTest(layout, origin, mouse);

            state.WordSelect = ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left);

            if (state.WordSelect)
            {
                SelectWord(state, position);
            }
            else
            {
                // Shift+click extends the selection of a box already in use
                SetCursor(state, position, shift && wasActive);
            }
        }
        else if (held && state.Active && !state.WordSelect)
        {
            var position = HitTest(layout, origin, mouse);

            if (position != state.Cursor)
                SetCursor(state, position, true);
        }
        else if (state.Active && ImGui.IsMouseClicked(ImGuiMouseButton.Left) && !state.Hovered)
        {
            // A click anywhere else leaves the box (a click on its own scrollbar doesn't)
            Deactivate(state);
            return;
        }

        if (!state.Active)
            return;

        if (ImGui.IsKeyPressed(ImGuiKey.Escape))
        {
            state.Text = state.Original;
            state.Cursor = Math.Min(state.Cursor, state.Text.Length);
            state.Anchor = state.Cursor;
            state.Changed = true;
            Deactivate(state);
            return;
        }

        // Tab leaves the box as well, so the edit is committed like any other deactivation
        if (ImGui.IsKeyPressed(ImGuiKey.Tab))
        {
            Deactivate(state);
            return;
        }

        // Ctrl without Alt: AltGr arrives as Ctrl+Alt, and it types characters (@, {, €, ...)
        if (io.KeyCtrl && !io.KeyAlt)
        {
            HandleShortcuts(state, layout, shift);
            return;
        }

        // Characters typed this frame
        ref var queue = ref io.InputQueueCharacters;

        if (queue.Size > 0)
        {
            var typed = new StringBuilder(queue.Size);

            for (int i = 0; i < queue.Size; i++)
            {
                var codepoint = (int)queue[i];

                // A lone surrogate can't be converted on its own
                if (codepoint is >= 0xD800 and <= 0xDFFF)
                    typed.Append((char)codepoint);
                else
                    typed.Append(char.ConvertFromUtf32(codepoint));
            }

            queue.Clear();

            var insert = typed.ToString().Replace("\r\n", "\n").Replace('\r', '\n');

            if (insert.Length > 0)
                Insert(state, insert);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.Backspace, true))
        {
            DeleteBackward(state);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.Delete, true))
        {
            DeleteForward(state);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.Enter, true) || ImGui.IsKeyPressed(ImGuiKey.KeypadEnter, true))
        {
            Insert(state, "\n");
        }

        if (ImGui.IsKeyPressed(ImGuiKey.LeftArrow, true))
        {
            MoveHorizontal(state, layout, -1, shift);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.RightArrow, true))
        {
            MoveHorizontal(state, layout, 1, shift);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.UpArrow, true))
        {
            MoveVertical(state, layout, -1, shift);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.DownArrow, true))
        {
            MoveVertical(state, layout, 1, shift);
        }

        var pageRows = Math.Max(1, (int)(viewHeight / Math.Max(1f, layout.LineHeight)) - 1);

        if (ImGui.IsKeyPressed(ImGuiKey.PageUp, true))
        {
            MoveVertical(state, layout, -pageRows, shift);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.PageDown, true))
        {
            MoveVertical(state, layout, pageRows, shift);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.Home))
        {
            var atLine = layout.Lines[layout.LineAt(state.Cursor)];
            SetCursor(state, atLine.Start, shift);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.End))
        {
            var atLine = layout.Lines[layout.LineAt(state.Cursor)];
            SetCursor(state, atLine.Start + atLine.Source.Length, shift);
        }
    }

    private static void HandleShortcuts(State state, Layout layout, bool shift)
    {
        if (ImGui.IsKeyPressed(ImGuiKey.A))
        {
            state.Anchor = 0;
            state.Cursor = state.Text.Length;
        }
        else if (ImGui.IsKeyPressed(ImGuiKey.C))
        {
            Copy(state, false);
        }
        else if (ImGui.IsKeyPressed(ImGuiKey.X))
        {
            Copy(state, true);
        }
        else if (ImGui.IsKeyPressed(ImGuiKey.V))
        {
            Paste(state);
        }
        else if (ImGui.IsKeyPressed(ImGuiKey.Z))
        {
            if (shift)
                Redo(state);
            else
                Undo(state);
        }
        else if (ImGui.IsKeyPressed(ImGuiKey.Y))
        {
            Redo(state);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.Backspace, true))
        {
            if (state.Cursor != state.Anchor)
                DeleteBackward(state);
            else
                Replace(state, PreviousWordStart(state.Text, state.Cursor), state.Cursor, "");
        }

        if (ImGui.IsKeyPressed(ImGuiKey.Delete, true))
        {
            if (state.Cursor != state.Anchor)
                DeleteForward(state);
            else
                Replace(state, state.Cursor, NextWordEnd(state.Text, state.Cursor), "");
        }

        if (ImGui.IsKeyPressed(ImGuiKey.LeftArrow, true))
        {
            MoveWord(state, layout, -1, shift);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.RightArrow, true))
        {
            MoveWord(state, layout, 1, shift);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.Home))
        {
            SetCursor(state, 0, shift);
        }

        if (ImGui.IsKeyPressed(ImGuiKey.End))
        {
            SetCursor(state, state.Text.Length, shift);
        }
    }

    private static void Activate(State state)
    {
        state.Active = true;
        state.Original = state.Text;
        state.CaretTime = ImGui.GetTime();
        state.ScrolledCaret = -1;

        // The undo steps belong to the text that was being edited, which may be another entry's
        state.Undo.Clear();
        state.Redo.Clear();

        // Drop characters typed while the box wasn't focused
        ImGui.GetIO().InputQueueCharacters.Clear();
    }

    private static void Deactivate(State state)
    {
        state.Active = false;
        state.WordSelect = false;
        state.Deactivated = true;
    }

    private static int HitTest(Layout layout, Vector2 origin, Vector2 mouse)
    {
        var rowIndex = (int)MathF.Floor((mouse.Y - origin.Y) / Math.Max(1f, layout.LineHeight));
        rowIndex = Math.Clamp(rowIndex, 0, layout.Rows.Count - 1);

        var row = layout.Rows[rowIndex];
        var x = mouse.X - origin.X - row.X;

        var best = row.VisStart;
        var bestDistance = float.MaxValue;

        for (int v = row.VisStart; v <= row.VisEnd; v++)
        {
            // Not between the halves of a surrogate pair
            if (v < row.VisEnd && IsInsidePair(row.Line.Visual, v))
                continue;

            var position = WidthRange(row.Line, row.VisStart, v);
            var distance = MathF.Abs(position - x);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = v;
            }
        }

        return row.Line.Start + layout.LogicalIndexForVisual(row.Line, best);
    }

    /// <summary>
    /// Moves the caret, keeping the selection anchor when <paramref name="extend"/> is set. A
    /// position between the halves of a surrogate pair moves past the pair in the direction given.
    /// </summary>
    private static void SetCursor(State state, int position, bool extend, int direction = -1)
    {
        position = Math.Clamp(position, 0, state.Text.Length);

        if (IsInsidePair(state.Text, position))
            position += direction > 0 ? 1 : -1;

        state.Cursor = position;

        if (!extend)
            state.Anchor = state.Cursor;

        state.CaretTime = ImGui.GetTime();
    }

    private static void MoveHorizontal(State state, Layout layout, int direction, bool extend)
    {
        var index = Math.Clamp(state.Cursor, 0, state.Text.Length);
        var line = layout.Lines[layout.LineAt(index)];
        var local = index - line.Start;
        var visual = layout.VisualIndexForLogical(line, local);

        var target = Math.Clamp(visual + direction, 0, line.Visual.Length);

        SetCursor(state, line.Start + layout.LogicalIndexForVisual(line, target), extend, direction);
    }

    /// <summary>
    /// Ctrl+Left/Right: to the next word in the direction pressed. On a right-to-left line the
    /// text runs leftwards, so Left goes forward in the text.
    /// </summary>
    private static void MoveWord(State state, Layout layout, int direction, bool extend)
    {
        var index = Math.Clamp(state.Cursor, 0, state.Text.Length);
        var line = layout.Lines[layout.LineAt(index)];
        var forward = (direction > 0) != line.Rtl;

        var target = forward ? NextWordEnd(state.Text, index) : PreviousWordStart(state.Text, index);

        SetCursor(state, target, extend, forward ? 1 : -1);
    }

    private static void MoveVertical(State state, Layout layout, int rows, bool extend)
    {
        var index = Math.Clamp(state.Cursor, 0, state.Text.Length);
        var lineIndex = layout.LineAt(index);
        var line = layout.Lines[lineIndex];
        var visual = layout.VisualIndexForLogical(line, index - line.Start);
        var row = layout.RowForVisual(line, visual);
        var rowIndex = layout.Rows.IndexOf(row);
        var target = layout.Rows[Math.Clamp(rowIndex + rows, 0, layout.Rows.Count - 1)];

        var x = CaretX(layout, row, visual);
        var best = target.VisStart;
        var bestDistance = float.MaxValue;

        for (int v = target.VisStart; v <= target.VisEnd; v++)
        {
            var distance = MathF.Abs(CaretX(layout, target, v) - x);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = v;
            }
        }

        SetCursor(state, target.Line.Start + layout.LogicalIndexForVisual(target.Line, best), extend);
    }

    /// <summary>Double-click: select the word under the mouse.</summary>
    private static void SelectWord(State state, int position)
    {
        var text = state.Text;
        var start = Math.Clamp(position, 0, text.Length);
        var end = start;

        while (start > 0 && IsWordChar(text[start - 1]))
            start--;

        while (end < text.Length && IsWordChar(text[end]))
            end++;

        state.Anchor = start;
        state.Cursor = end;
        state.CaretTime = ImGui.GetTime();
    }

    /// <summary>
    /// Letters, digits and the marks and joiners inside Arabic-script words, so a word with
    /// harakat or a ZWNJ is still one word.
    /// </summary>
    private static bool IsWordChar(char c)
    {
        if (char.IsLetterOrDigit(c) || c == '_' || c == '‌' || c == '‍' || char.IsSurrogate(c))
            return true;

        var category = char.GetUnicodeCategory(c);

        return category is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark;
    }

    private static int NextWordEnd(string text, int index)
    {
        while (index < text.Length && !IsWordChar(text[index]))
            index++;

        while (index < text.Length && IsWordChar(text[index]))
            index++;

        return index;
    }

    private static int PreviousWordStart(string text, int index)
    {
        while (index > 0 && !IsWordChar(text[index - 1]))
            index--;

        while (index > 0 && IsWordChar(text[index - 1]))
            index--;

        return index;
    }

    #endregion

    #region Editing

    private static void Insert(State state, string insert)
    {
        var start = Math.Min(state.Cursor, state.Anchor);
        var end = Math.Max(state.Cursor, state.Anchor);

        Replace(state, start, end, insert);
    }

    private static void DeleteBackward(State state)
    {
        var start = Math.Min(state.Cursor, state.Anchor);
        var end = Math.Max(state.Cursor, state.Anchor);

        if (start == end)
        {
            if (start == 0)
                return;

            start--;

            // Keep surrogate pairs together
            if (start > 0 && char.IsLowSurrogate(state.Text[start]) && char.IsHighSurrogate(state.Text[start - 1]))
                start--;
        }

        Replace(state, start, end, "");
    }

    private static void DeleteForward(State state)
    {
        var start = Math.Min(state.Cursor, state.Anchor);
        var end = Math.Max(state.Cursor, state.Anchor);

        if (start == end)
        {
            if (end >= state.Text.Length)
                return;

            end++;

            if (end < state.Text.Length && char.IsLowSurrogate(state.Text[end]) && char.IsHighSurrogate(state.Text[end - 1]))
                end++;
        }

        Replace(state, start, end, "");
    }

    private static void Replace(State state, int start, int end, string insert)
    {
        start = Math.Clamp(start, 0, state.Text.Length);
        end = Math.Clamp(end, start, state.Text.Length);

        if (start == end && insert.Length == 0)
            return;

        PushUndo(state);

        state.Text = string.Concat(state.Text.AsSpan(0, start), insert, state.Text.AsSpan(end));
        state.Cursor = start + insert.Length;
        state.Anchor = state.Cursor;
        state.Changed = true;
        state.CaretTime = ImGui.GetTime();
    }

    private static void PushUndo(State state)
    {
        state.Undo.Add((state.Text, state.Cursor, state.Anchor));

        if (state.Undo.Count > 200)
            state.Undo.RemoveAt(0);

        state.Redo.Clear();
    }

    private static void Undo(State state)
    {
        if (state.Undo.Count == 0)
            return;

        state.Redo.Add((state.Text, state.Cursor, state.Anchor));

        var (text, cursor, anchor) = state.Undo[^1];
        state.Undo.RemoveAt(state.Undo.Count - 1);

        state.Text = text;
        state.Cursor = Math.Clamp(cursor, 0, text.Length);
        state.Anchor = Math.Clamp(anchor, 0, text.Length);
        state.Changed = true;
    }

    private static void Redo(State state)
    {
        if (state.Redo.Count == 0)
            return;

        state.Undo.Add((state.Text, state.Cursor, state.Anchor));

        var (text, cursor, anchor) = state.Redo[^1];
        state.Redo.RemoveAt(state.Redo.Count - 1);

        state.Text = text;
        state.Cursor = Math.Clamp(cursor, 0, text.Length);
        state.Anchor = Math.Clamp(anchor, 0, text.Length);
        state.Changed = true;
    }

    private static void Copy(State state, bool cut)
    {
        var start = Math.Min(state.Cursor, state.Anchor);
        var end = Math.Max(state.Cursor, state.Anchor);

        if (start == end)
            return;

        ImGui.SetClipboardText(state.Text[start..end]);

        if (cut)
            Replace(state, start, end, "");
    }

    private static void Paste(State state)
    {
        var clipboard = ImGui.GetClipboardTextS();

        if (string.IsNullOrEmpty(clipboard))
            return;

        var text = clipboard.Replace("\r\n", "\n").Replace('\r', '\n');

        Insert(state, text);
    }

    #endregion
}
