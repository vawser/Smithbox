using Hexa.NET.ImGui;
using StudioCore.Application;
using System.Numerics;
using System.Text;

namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// A multi-line code editor drawn with the window draw list, over a <see cref="CodeEditorState"/>. It has line
/// numbers, several cursors, word and line selection, an undo that lasts while the widget lives, and no size limit.
///
/// Focus works like RtlTextInput's: a click in the editor makes it active, and a click anywhere else (or
/// <see cref="DeactivateAll"/>, used by the Save keybind) leaves it. <see cref="Committed"/> is true on the frame it is left
/// after its text changed, so callers apply the edit then, as they do with <c>GUI.InputCommitted()</c> for an InputText.
/// Escape never reverts: it drops extra cursors, then the selection, then leaves the editor
/// (Claude/Documentation/Code Editor.md, decision A).
///
/// Keys go to the editor only while it is active. <see cref="UpdateFrameState"/>, called once a frame after NewFrame,
/// then sets io.WantTextInput so editor shortcuts that check it leave the keys alone.
/// </summary>
public sealed partial class CodeEditorWidget
{
    private enum DragMode
    {
        None,
        Character,
        Word,
        Line
    }

    private static readonly List<WeakReference<CodeEditorWidget>> Instances = new();
    private static readonly Dictionary<int, float> WidthCache = new();
    private static float WidthCacheFontSize = -1f;

    public CodeEditorState State { get; } = new();

    public CodeHighlighter Highlighter { get; }

    /// <summary>
    /// The language for highlighting and Toggle Comment, or null for plain text.
    /// </summary>
    public CodeLanguage Language
    {
        get => Highlighter.Language;
        set
        {
            Highlighter.Language = value;
            State.LineCommentPrefix = value?.LineCommentPrefix;
        }
    }

    public bool ShowLineNumbers { get; set; } = true;

    /// <summary>
    /// Draws a faint dot for each space and an arrow for each tab. Set from the preferences each frame.
    /// </summary>
    public bool ShowWhitespace { get; set; }

    public bool ReadOnly
    {
        get => State.ReadOnly;
        set => State.ReadOnly = value;
    }

    /// <summary>
    /// Keeps the caret's line marked while the editor isn't active, so the line a jump or click went to stays visible
    /// (script views). Off: only an active editor marks its line.
    /// </summary>
    public bool ShowCurrentLine { get; set; }

    /// <summary>
    /// Wraps lines at the editor's width, at spaces where it can (a word wider than the editor is split), instead of
    /// scrolling sideways. Up, Down, Home and End then move by wrapped row. Line numbers are shown on a line's first
    /// row.
    /// </summary>
    public bool WordWrap { get; set; }

    /// <summary>
    /// Shows the text with its markup applied (tags hidden, their colours and styles drawn). The text itself stays raw.
    /// Null for the raw text.
    /// </summary>
    public CodeDisplay Display
    {
        get => State.Display;
        set
        {
            if (State.Display == value)
                return;
            State.Display = value;
            Search.Display = value;
            MaskLine = null;
            RowBreaks.Clear();
            RowsDirty = true;
            ResetLineWidths();
        }
    }

    // Which characters of the line last measured are hidden (null: none)
    private string MaskLine;
    private bool[] Mask;

    private bool IsMasked(string line, int i)
    {
        if (State.Display == null)
            return false;

        if (!ReferenceEquals(line, MaskLine))
        {
            MaskLine = line;
            Mask = null;
            foreach (var (s, e) in State.Display.HiddenRanges(line))
                Array.Fill(Mask ??= new bool[line.Length], true, s, e - s);
        }

        return Mask != null && Mask[i];
    }

    /// <summary>
    /// Looks like ImGui's own text boxes: the input background (FrameBg), frame rounding, frame border and frame padding,
    /// instead of a bordered panel.
    /// </summary>
    public bool InputStyle { get; set; }

    /// <summary>
    /// Lets the last line scroll up near the top of the view (as in a code editor). Off: the scroll ends at the last line,
    /// so a box sized by <see cref="FitHeight"/> needs no scrollbar.
    /// </summary>
    public bool ScrollPastEnd { get; set; } = true;

    /// <summary>
    /// Tab types a tab (or spaces). Off: Tab leaves the editor, applying the edit, as in a plain text box.
    /// </summary>
    public bool TabTypesTab { get; set; } = true;

    /// <summary>
    /// Escape puts back the text the editor had when it became active and leaves without committing (as ImGui's text box
    /// does). Off: Escape keeps the typing (Claude/Documentation/Code Editor.md, decision A). The find bar still closes first.
    /// </summary>
    public bool EscapeReverts { get; set; }

    /// <summary>
    /// Whether a word can be Ctrl+clicked (it is then underlined under a Ctrl+hover). Null: no links.
    /// </summary>
    public Func<CodeWordHit, bool> IsLink { get; set; }

    /// <summary>
    /// Called when a link (see <see cref="IsLink"/>) is Ctrl+clicked.
    /// </summary>
    public Action<CodeWordHit> LinkClicked { get; set; }

    /// <summary>
    /// Draws extra items at the top of the right-click menu, given the word that was right-clicked (null over empty
    /// space). Items are drawn with MenuItem or Selectable; a separator follows them.
    /// </summary>
    public Action<CodeWordHit?> ContextMenuItems { get; set; }

    /// <summary>
    /// True while the editor has the keyboard.
    /// </summary>
    public bool IsActive => Active;

    /// <summary>
    /// The mouse is over the editor (its scrollbars and find bar included), as of its last Draw.
    /// </summary>
    public bool IsHovered => Hovered;

    /// <summary>
    /// True on the frame the editor is left (by a click elsewhere, Escape, Save or no longer being drawn) when its text
    /// differs from the text it had when it became active. Read it right after <see cref="Draw"/>.
    /// </summary>
    public bool Committed { get; private set; }

    private bool Active;
    private bool PendingLeave;
    private bool Hovered;
    private int LastDrawFrame = -10;
    private string TextAtActivation;
    private double CaretTime;
    private bool ScrollToCaret;
    private bool CenterCaret;

    private DragMode Drag;
    private CodePosition DragStart;
    private CodePosition DragEnd;

    /// <summary>
    /// The find / replace query and options. The bar is opened by Ctrl+F (find) or Ctrl+H (replace).
    /// </summary>
    public CodeSearch Search { get; } = new();

    private bool FindOpen;
    private bool ReplaceOpen;
    private bool FocusFindInput;
    private bool FocusReplaceInput;
    private bool FindInputActive;
    private bool BarHovered;
    private float BarHeight;
    private string FindText = "";
    private string ReplaceText = "";
    private string FindStatus;
    private CodePosition SearchOrigin;

    // Width of each line in pixels; -1 = not measured since it changed
    private readonly List<float> LineWidths = new();
    private float MaxLineWidth;
    private bool MaxLineWidthDirty = true;

    public CodeEditorWidget(CodeLanguage language = null)
    {
        Highlighter = new CodeHighlighter(State.Document);
        Language = language;
        State.Document.Changed += OnDocumentChanged;
        ResetLineWidths();

        lock (Instances)
        {
            Instances.RemoveAll(w => !w.TryGetTarget(out _));
            Instances.Add(new WeakReference<CodeEditorWidget>(this));
        }
    }

    /// <summary>
    /// Replaces the text and clears the undo history. Leaves the editor if it was active, without committing.
    /// keepFolds: the folded lines stay folded where the same line text is found again (the same file written
    /// again); else nothing is folded.
    /// </summary>
    public void SetText(string text, bool keepFolds = false)
    {
        var folds = keepFolds && FoldsModel != null ? FoldsModel.Keys() : null;
        State.SetText(text);
        if (FoldsModel != null)
            FoldsModel.Restore(folds);
        MarkerList.Clear();
        Active = false;
        PendingLeave = false;
        TextAtActivation = null;
        CloseCompletion();
    }

    public string GetText() => State.GetText();

    // ------------------------------------------------------------------
    // Markers
    // ------------------------------------------------------------------

    private readonly List<CodeMarker> MarkerList = new();

    /// <summary>
    /// The problems shown in the text (see <see cref="CodeMarker"/>). They move with lines inserted or removed above
    /// them; an edit on a marked line keeps the marker there. SetText clears them.
    /// </summary>
    public IReadOnlyList<CodeMarker> Markers => MarkerList;

    /// <summary>Replaces the shown problems (none for null)</summary>
    public void SetMarkers(IEnumerable<CodeMarker> markers)
    {
        MarkerList.Clear();
        if (markers != null)
            MarkerList.AddRange(markers);
    }

    /// <summary>Moves markers with a document change: below it by the lines it added or removed, inside it to its first line</summary>
    private void ShiftMarkers(CodeChange change)
    {
        if (MarkerList.Count == 0)
            return;
        var removedEnd = change.FirstLine + change.RemovedLines;
        var delta = change.InsertedLines - change.RemovedLines;
        for (var i = 0; i < MarkerList.Count; i++)
        {
            var mk = MarkerList[i];
            if (mk.Line >= removedEnd)
                MarkerList[i] = mk with { Line = mk.Line + delta };
            else if (mk.Line >= change.FirstLine && mk.Line - change.FirstLine >= change.InsertedLines)
                MarkerList[i] = mk with { Line = change.FirstLine + Math.Max(0, change.InsertedLines - 1) };
        }
    }

    /// <summary>A marker's range in the current text: its columns clamped, an empty one widened to the word there</summary>
    private (CodePosition Start, CodePosition End) MarkerRange(CodeMarker mk)
    {
        var doc = State.Document;
        var line = Math.Clamp(mk.Line, 0, doc.LineCount - 1);
        var length = doc.GetLineLength(line);
        var start = Math.Clamp(mk.StartColumn, 0, length);
        var end = Math.Clamp(mk.EndColumn, 0, length);
        if (end <= start && start < length)
        {
            var (ws, we) = State.WordRangeAt(new CodePosition(line, start));
            end = we.Line == line && we.Column > start ? we.Column : Math.Min(length, start + 1);
        }
        return (new CodePosition(line, start), new CodePosition(line, Math.Max(start, end)));
    }

    private static uint MarkerColor(CodeMarkerKind kind, float alpha = 1f)
    {
        var ui = StudioCore.Application.UI.Current;
        var c = kind == CodeMarkerKind.Error ? ui.ImGui_Invalid_Text_Color : ui.ImGui_Warning_Text_Color;
        return ImGui.GetColorU32(new Vector4(c.X, c.Y, c.Z, c.W * alpha));
    }

    /// <summary>
    /// Calls segment with the row and x range (from the text's left) of each piece of a marker's underline; past the
    /// end of the text, one character's width there
    /// </summary>
    private void ForEachMarkerPiece(CodeMarker mk, int first, int last, float lineHeight, Action<int, int, float, float> segment)
    {
        var (s, e) = MarkerRange(mk);
        if (s.Line < first || s.Line > last)
            return;
        if (e.Column > s.Column)
        {
            ForEachRowPiece(s, e, first, last, 0f, segment);
            return;
        }
        var x = PointOf(s, lineHeight).X;
        segment(s.Line, SubRowOf(s), x, x + CodepointWidth('0'));
    }

    /// <summary>A wavy line from x0 to x1 just under a row</summary>
    private static void DrawSquiggle(ImDrawListPtr draw, float x0, float x1, float y, uint color)
    {
        var step = MathF.Max(2f, MathF.Round(ImGui.GetFontSize() / 6f));
        var amp = step * 0.6f;
        var x = x0;
        var up = true;
        while (x < x1)
        {
            var nx = MathF.Min(x1, x + step);
            draw.AddLine(new Vector2(x, y + (up ? 0 : amp)), new Vector2(nx, y + (up ? amp : 0)), color, 1f);
            x = nx;
            up = !up;
        }
    }

    /// <summary>
    /// The messages of the markers under the mouse (on their underline, or anywhere on their line in the gutter), or null.
    /// Drawn by <see cref="DrawHoverTooltip"/>.
    /// </summary>
    private List<string> MarkerMessages(Metrics m, float gutterWidth)
    {
        if (MarkerList.Count == 0)
            return null;
        var mouse = ImGui.GetMousePos();
        var row = (int)MathF.Floor((mouse.Y - m.Origin.Y) / m.LineHeight);
        if (row < 0 || row >= RowCount)
            return null;
        var (line, sub) = LineOfRow(row);
        var inGutter = mouse.X - (m.Origin.X + ImGui.GetScrollX()) < gutterWidth;
        var x = mouse.X - (m.Origin.X + m.TextLeft);

        List<string> messages = null;
        foreach (var mk in MarkerList)
        {
            if (Math.Clamp(mk.Line, 0, State.Document.LineCount - 1) != line || string.IsNullOrEmpty(mk.Message))
                continue;
            var hit = inGutter;
            if (!hit)
            {
                ForEachMarkerPiece(mk, line, line, m.LineHeight, (l, s, x0, x1) =>
                {
                    if (s == sub && x >= x0 - 2f && x <= x1 + 2f)
                        hit = true;
                });
            }
            if (hit)
                (messages ??= new()).Add(mk.Message);
        }
        return messages;
    }

    /// <summary>
    /// The height that shows every row without a vertical scrollbar (as laid out last frame, so at the last width), the
    /// find bar included. Pass it, capped, as the height to <see cref="Draw"/>.
    /// </summary>
    public float FitHeight()
    {
        var style = ImGui.GetStyle();
        var padding = InputStyle ? style.FramePadding.Y : style.WindowPadding.Y;
        var height = Math.Max(1, RowCount) * ImGui.GetTextLineHeightWithSpacing() + padding * 2 + 1f;
        if (HadHorizontalScrollbar)
            height += style.ScrollbarSize;
        if (FindOpen)
            height += BarHeight;
        return height;
    }

    private bool HadHorizontalScrollbar;
    private Vector2 ChildPadding;

    /// <summary>
    /// Gives up the keyboard without committing (another box takes the edit over from here).
    /// </summary>
    public void Release()
    {
        CloseCompletion();
        Active = false;
        PendingLeave = false;
        Drag = DragMode.None;
        TextAtActivation = null;
        State.UndoStack.Seal();
    }

    /// <summary>
    /// Puts the caret at the start of a line's text (0-based) and scrolls it into the middle of the view. Does not
    /// take the keyboard: a jump from another window leaves the focus there.
    /// </summary>
    public void GoToLine(int line)
    {
        line = Math.Clamp(line, 0, State.Document.LineCount - 1);
        var indent = CodeText.LeadingWhitespace(State.Document.GetLine(line)).Length;
        State.SetCursor(new CodePosition(line, indent));
        ScrollToCaret = true;
        CenterCaret = true;
    }

    /// <summary>
    /// Gives the editor the keyboard (for example after a "go to line" command).
    /// </summary>
    public void Focus()
    {
        if (!Active)
            Activate();
        ScrollToCaret = true;
    }

    // ------------------------------------------------------------------
    // Shared state
    // ------------------------------------------------------------------

    /// <summary>
    /// Whether any code editor drawn in the last two frames is being edited.
    /// </summary>
    public static bool AnyActive
    {
        get
        {
            var frame = ImGui.GetFrameCount();
            foreach (var w in LiveInstances())
            {
                if (w.Active && frame - w.LastDrawFrame <= 2)
                    return true;
            }
            return false;
        }
    }

    /// <summary>
    /// Called once a frame after ImGui's NewFrame. While a code editor is active, reports text input as ImGui does for
    /// its own text boxes, so shortcuts that check WantTextInput leave the keys to it.
    /// </summary>
    public static void UpdateFrameState()
    {
        if (AnyActive)
            ImGui.GetIO().WantTextInput = true;
    }

    /// <summary>
    /// Leaves every active code editor without a click (the Save keybind), so their edits are committed by the next frame.
    /// </summary>
    public static void DeactivateAll()
    {
        foreach (var w in LiveInstances())
        {
            if (w.Active)
                w.PendingLeave = true;
        }
    }

    private static List<CodeEditorWidget> LiveInstances()
    {
        var list = new List<CodeEditorWidget>();
        lock (Instances)
        {
            foreach (var r in Instances)
            {
                if (r.TryGetTarget(out var w))
                    list.Add(w);
            }
        }
        return list;
    }

    // ------------------------------------------------------------------
    // Drawing
    // ------------------------------------------------------------------

    /// <summary>
    /// Draws the editor in a bordered child of the given size (as for BeginChild: 0 or less fills the space available).
    /// </summary>
    public void Draw(string id, Vector2 size)
    {
        Committed = false;
        var frame = ImGui.GetFrameCount();

        // Not drawn last frame while active (its tab was hidden, say): leave it, keeping the edit
        if (Active && frame - LastDrawFrame > 1)
            Deactivate();

        if (PendingLeave)
        {
            PendingLeave = false;
            if (Active)
                Deactivate();
        }

        LastDrawFrame = frame;

        // Preferences > Interface > Script Editor
        var settings = CFG.Current.Interface;
        State.TabSize = Math.Clamp(settings.Interface_CodeEditor_TabSize, 1, 16);
        State.InsertSpaces = settings.Interface_CodeEditor_InsertSpaces;
        ShowWhitespace = settings.Interface_CodeEditor_ShowWhitespace;

        var fontSize = ImGui.GetFontSize();
        if (fontSize != WidthCacheFontSize)
        {
            WidthCache.Clear();
            WidthCacheFontSize = fontSize;
        }

        ImGui.PushID(id);

        BarHovered = false;
        FindInputActive = false;
        if (FindOpen)
            DrawFindBar();

        // A fixed height includes the find bar
        var childSize = size;
        if (FindOpen && size.Y > 0)
            childSize.Y = Math.Max(ImGui.GetTextLineHeightWithSpacing() * 3, size.Y - BarHeight);

        // As an input box: what ImGui pushes for InputTextMultiline's child. Read by BeginChild only, so popped right
        // after it (the right-click menu keeps the usual padding).
        var style = ImGui.GetStyle();
        ChildPadding = InputStyle ? style.FramePadding : style.WindowPadding;
        if (InputStyle)
        {
            ImGui.PushStyleColor(ImGuiCol.ChildBg, ImGui.GetColorU32(ImGuiCol.FrameBg));
            ImGui.PushStyleVar(ImGuiStyleVar.ChildRounding, style.FrameRounding);
            ImGui.PushStyleVar(ImGuiStyleVar.ChildBorderSize, style.FrameBorderSize);
            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, style.FramePadding);
        }

        // NoNavInputs: the arrow keys move the caret, not ImGui's keyboard navigation
        // Wrapped text never scrolls sideways
        ImGui.BeginChild("##codeEditor", childSize, ImGuiChildFlags.Borders,
            ImGuiWindowFlags.NoNavInputs | (WordWrap ? ImGuiWindowFlags.None : ImGuiWindowFlags.HorizontalScrollbar));

        if (InputStyle)
        {
            ImGui.PopStyleVar(3);
            ImGui.PopStyleColor();
        }

        // Anywhere over the editor, its scrollbars included (even while one is being dragged), or over its find bar
        Hovered = ImGui.IsWindowHovered(ImGuiHoveredFlags.AllowWhenBlockedByActiveItem) || BarHovered || CompletionHovered;

        DrawContents();

        HadHorizontalScrollbar = ImGui.GetScrollMaxX() > 0f;

        ImGui.EndChild();
        ImGui.PopID();
    }

    private void DrawContents()
    {
        var doc = State.Document;
        var lineHeight = ImGui.GetTextLineHeightWithSpacing();
        var charWidth = CodepointWidth('0');
        var pad = MathF.Round(charWidth * 0.75f);

        var foldWidth = FoldColumnWidth(charWidth);
        var gutterWidth = (ShowLineNumbers ? charWidth * Math.Max(3, Digits(doc.LineCount)) + pad * 2 : 0f) + foldWidth;
        GutterWidthNow = gutterWidth;
        FoldWidthNow = foldWidth;

        // A jump or Find since the last frame may have put a caret in a folded line
        RevealCarets();
        var textLeft = gutterWidth + pad;

        var view = ImGui.GetContentRegionAvail();

        // Wrapping: the rows fit the width left of a vertical scrollbar whether or not one is shown, so it appearing
        // doesn't re-wrap the text (which could hide it again)
        float contentWidth;
        if (WordWrap)
        {
            var style = ImGui.GetStyle();
            var inner = ImGui.GetWindowWidth() - ChildPadding.X * 2 - style.ScrollbarSize;
            UpdateRows(MathF.Max(charWidth * 4, inner - textLeft - pad));
            contentWidth = view.X;
        }
        else
        {
            UpdateRows(0f);
            UpdateLineWidths();
            contentWidth = textLeft + MaxLineWidth + charWidth * 4;
        }
        var contentHeight = RowCount * lineHeight + (ScrollPastEnd ? Math.Max(0f, view.Y - lineHeight * 2) : 0f);

        // An item over the whole text: it sizes the scroll area and takes the mouse, so a drag selects text
        ImGui.PushItemFlag(ImGuiItemFlags.NoNav | ImGuiItemFlags.NoTabStop, true);
        ImGui.InvisibleButton("##codeArea", new Vector2(Math.Max(contentWidth, view.X), Math.Max(contentHeight, view.Y)));
        ImGui.PopItemFlag();

        var pressed = ImGui.IsItemActivated();
        var held = ImGui.IsItemActive();
        var origin = ImGui.GetItemRectMin();

        var metrics = new Metrics(origin, textLeft, lineHeight, view);

        // The word under a Ctrl+hover, when it is a link
        HoverLink = null;
        var areaHovered = ImGui.IsItemHovered();
        if (areaHovered)
        {
            var io = ImGui.GetIO();
            if (IsLink != null && io.KeyCtrl && !io.KeyAlt && WordAt(metrics, ImGui.GetMousePos()) is { } word && IsLink(word))
            {
                HoverLink = word;
                ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
            }
            else
            {
                ImGui.SetMouseCursor(ImGuiMouseCursor.TextInput);
            }
        }

        // The word a right-click opens the menu on
        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
        {
            MenuLine = HitTest(metrics, ImGui.GetMousePos()).Line;
            if (ContextMenuItems != null)
                MenuWord = WordAt(metrics, ImGui.GetMousePos());
        }

        var contextOpen = DrawContextMenu();

        // While the menu is open its own fields have the keyboard, and the Escape that closes it is not for the text
        var menuHasKeys = contextOpen || ContextWasOpen;
        ContextWasOpen = contextOpen;

        HandleMouse(metrics, pressed, held, contextOpen);

        // While a find bar field has the keyboard, the keys are its own
        if (Active && !FindInputActive && !menuHasKeys)
            HandleKeyboard(metrics);

        State.LeaveHidden();

        RevealCarets();

        UpdateCompletion();

        if (ScrollToCaret)
        {
            ScrollCaretIntoView(metrics, charWidth);
            ScrollToCaret = false;
        }

        DrawText(metrics, gutterWidth, pad);
        DrawCompletion(metrics);

        // The hovered word's description, and any marker's message over its underline or its line number
        if (areaHovered && HoverLink == null && !contextOpen)
            DrawHoverTooltip(metrics, gutterWidth);
        else
            ClearHover();

        // A Ctrl+hovered link is underlined (on each row it covers)
        if (HoverLink is { } link)
        {
            var draw = ImGui.GetWindowDrawList();
            var color = ImGui.GetColorU32(ImGuiCol.Text);
            var lift = MathF.Max(1f, lineHeight * 0.12f);
            ForEachRowPiece(link.Start, link.End, link.Start.Line, link.End.Line, 0f, (l, sub, x0, x1) =>
            {
                var y = origin.Y + (FirstRow(l) + sub + 1) * lineHeight - lift;
                draw.AddLine(new Vector2(origin.X + textLeft + x0, y), new Vector2(origin.X + textLeft + x1, y), color);
            });
        }
    }

    private bool ContextWasOpen;
    private CodeWordHit? HoverLink;
    private CodeWordHit? MenuWord;

    /// <summary>
    /// The word or token under the mouse (see <see cref="CodeWordHit"/>), or null over space past a line's end or over
    /// whitespace.
    /// </summary>
    private CodeWordHit? WordAt(Metrics m, Vector2 mouse)
    {
        var doc = State.Document;
        var row = (int)MathF.Floor((mouse.Y - m.Origin.Y) / m.LineHeight);
        if (row < 0 || row >= RowCount)
            return null;
        var (line, sub) = LineOfRow(row);

        // The character under the mouse (not the nearest caret position)
        var text = doc.GetLine(line);
        var target = mouse.X - (m.Origin.X + m.TextLeft);
        if (target < 0)
            return null;
        var x = 0f;
        var index = -1;
        var rowEnd = RowEnd(line, sub);
        for (var i = RowStart(line, sub); i < rowEnd; i++)
        {
            var next = text[i] == '\t' ? NextTabStop(x) : x + WidthAt(text, i);
            if (target < next)
            {
                index = i;
                break;
            }
            x = next;
        }
        if (index < 0 || char.IsWhiteSpace(text[index]))
            return null;

        var kind = CodeTokenKind.Default;
        foreach (var token in Highlighter.GetTokens(line))
        {
            if (index < token.Start || index >= token.End)
                continue;
            kind = token.Kind;
            if (kind is CodeTokenKind.String or CodeTokenKind.Number)
                return new CodeWordHit(new CodePosition(line, token.Start), new CodePosition(line, token.End),
                    text.Substring(token.Start, token.Length), kind);
            break;
        }

        var (start, end) = State.WordRangeAt(new CodePosition(line, index));
        if (end.Column <= start.Column)
            return null;
        return new CodeWordHit(start, end, text.Substring(start.Column, end.Column - start.Column), kind);
    }

    private readonly record struct Metrics(Vector2 Origin, float TextLeft, float LineHeight, Vector2 View);

    private void DrawText(Metrics m, float gutterWidth, float pad)
    {
        var doc = State.Document;
        var draw = ImGui.GetWindowDrawList();
        var scrollX = ImGui.GetScrollX();
        var scrollY = ImGui.GetScrollY();

        // The visible rows, and the lines they belong to
        var rowCount = RowCount;
        var firstRow = Math.Clamp((int)(scrollY / m.LineHeight), 0, Math.Max(0, rowCount - 1));
        var lastRow = Math.Min(rowCount - 1, (int)((scrollY + m.View.Y) / m.LineHeight) + 1);
        var first = LineOfRow(firstRow).Line;
        var last = LineOfRow(Math.Max(firstRow, lastRow)).Line;

        var textColor = ImGui.GetColorU32(ImGuiCol.Text);
        var selectColor = ImGui.GetColorU32(ImGuiCol.TextSelectedBg);
        var currentLineColor = ImGui.GetColorU32(ImGuiCol.Header, 0.25f);
        var newlineWidth = CodepointWidth(' ') * 0.5f;
        var textX = m.Origin.X + m.TextLeft;
        var rightEdge = m.Origin.X + scrollX + m.View.X;

        float RowTop(int line, int sub) => m.Origin.Y + (FirstRow(line) + sub) * m.LineHeight;

        // Current row of each caret, when it has no selection (of the primary caret only while inactive, when kept)
        if (Active || ShowCurrentLine)
        {
            foreach (var c in State.Cursors)
            {
                if (!Active && c != State.Primary)
                    continue;
                if (c.HasSelection || c.Caret.Line < first || c.Caret.Line > last)
                    continue;
                var y = RowTop(c.Caret.Line, SubRowOf(c.Caret));
                draw.AddRectFilled(new Vector2(m.Origin.X + scrollX, y), new Vector2(rightEdge, y + m.LineHeight), currentLineColor);
            }
        }

        // Marked lines: a light wash of the marker's colour (errors over warnings)
        foreach (var mk in MarkerList.OrderBy(k => k.Kind == CodeMarkerKind.Error))
        {
            var l = Math.Clamp(mk.Line, 0, doc.LineCount - 1);
            if (l < first || l > last || IsHidden(l))
                continue;
            var y0 = RowTop(l, 0);
            var y1 = RowTop(l, RowsIn(l));
            draw.AddRectFilled(new Vector2(m.Origin.X + scrollX, y0), new Vector2(rightEdge, y1), MarkerColor(mk.Kind, 0.10f));
        }

        // Find matches: a wash with an outline, under the selections (the current match is the selection)
        if (FindOpen)
        {
            var matches = Search.GetMatches(doc);
            var matchColor = ImGui.GetColorU32(ImGuiCol.TextSelectedBg, 0.45f);
            var outlineColor = ImGui.GetColorU32(ImGuiCol.Text, 0.35f);
            for (var k = CodeSearch.LowerBound(matches, new CodePosition(first, 0)); k < matches.Count && matches[k].Start.Line <= last; k++)
            {
                var match = matches[k];
                ForEachRowPiece(match.Start, match.End, first, last, 0f, (l, sub, x0, x1) =>
                {
                    var y = RowTop(l, sub);
                    var a = new Vector2(textX + x0, y);
                    var b = new Vector2(textX + x1, y + m.LineHeight);
                    draw.AddRectFilled(a, b, matchColor);
                    draw.AddRect(a, b, outlineColor);
                });
            }
        }

        // Selections
        foreach (var c in State.Cursors)
        {
            if (!c.HasSelection || c.End.Line < first || c.Start.Line > last)
                continue;
            ForEachRowPiece(c.Start, c.End, first, last, newlineWidth, (l, sub, x0, x1) =>
            {
                var y = RowTop(l, sub);
                draw.AddRectFilled(new Vector2(textX + x0, y), new Vector2(textX + x1, y + m.LineHeight), selectColor);
            });
        }

        // Text, in runs of one colour. Tabs split runs too: they are placed on tab stops here, as ImGui draws a tab as
        // a fixed-width glyph.
        var textOffsetY = (m.LineHeight - ImGui.GetFontSize()) * 0.5f;
        var tokenColors = TokenColors(textColor);
        for (var row = firstRow; row <= lastRow; row++)
        {
            var (l, sub) = LineOfRow(row);
            var line = doc.GetLine(l);
            var start = RowStart(l, sub);
            var end = RowEnd(l, sub);
            if (end <= start)
                continue;

            if (Display != null)
            {
                DrawStyledRow(draw, l, line, start, end, textX, m.Origin.Y + row * m.LineHeight + textOffsetY, rightEdge, tokenColors, textColor);
                continue;
            }

            var tokens = Highlighter.GetTokens(l);
            var tokenIndex = 0;
            uint ColorAt(int index)
            {
                while (tokenIndex < tokens.Count && tokens[tokenIndex].End <= index)
                    tokenIndex++;
                return tokenIndex < tokens.Count && tokens[tokenIndex].Start <= index
                    ? tokenColors[(int)tokens[tokenIndex].Kind]
                    : textColor;
            }

            var y = m.Origin.Y + row * m.LineHeight + textOffsetY;
            var x = 0f;
            var runStart = start;
            var runX = 0f;
            var runColor = ColorAt(start);
            for (var i = start; i <= end; i++)
            {
                var atEnd = i == end;
                var isTab = !atEnd && line[i] == '\t';
                var color = atEnd || isTab ? runColor : ColorAt(i);

                if (atEnd || isTab || color != runColor)
                {
                    if (i > runStart)
                        draw.AddText(new Vector2(textX + runX, y), runColor, line.Substring(runStart, i - runStart));

                    // Nothing further on this row is visible
                    if (atEnd || textX + x > rightEdge)
                        break;

                    if (isTab)
                    {
                        x = NextTabStop(x);
                        runStart = i + 1;
                        runX = x;
                        if (i + 1 < end)
                            runColor = ColorAt(i + 1);
                        continue;
                    }

                    runStart = i;
                    runX = x;
                    runColor = color;
                }

                x += WidthAt(line, i);
            }
        }

        // Spaces and tabs, when shown: a dot for a space, an arrow for a tab
        if (ShowWhitespace)
        {
            var markColor = ImGui.GetColorU32(ImGuiCol.TextDisabled, 0.6f);
            var dot = MathF.Max(1f, MathF.Round(ImGui.GetFontSize() / 12f));
            for (var row = firstRow; row <= lastRow; row++)
            {
                var (l, sub) = LineOfRow(row);
                var line = doc.GetLine(l);
                var end = RowEnd(l, sub);
                var midY = m.Origin.Y + row * m.LineHeight + m.LineHeight * 0.5f;
                var x = 0f;
                for (var i = RowStart(l, sub); i < end; i++)
                {
                    if (IsMasked(line, i))
                        continue;
                    var c = line[i];
                    if (c == '\t')
                    {
                        var next = NextTabStop(x);
                        var x0 = textX + x + dot * 2;
                        var x1 = textX + next - dot * 2;
                        if (x1 > x0)
                        {
                            draw.AddLine(new Vector2(x0, midY), new Vector2(x1, midY), markColor, dot);
                            draw.AddLine(new Vector2(x1 - dot * 3, midY - dot * 3), new Vector2(x1, midY), markColor, dot);
                            draw.AddLine(new Vector2(x1 - dot * 3, midY + dot * 3), new Vector2(x1, midY), markColor, dot);
                        }
                        x = next;
                    }
                    else
                    {
                        var w = WidthAt(line, i);
                        if (c == ' ')
                        {
                            var cx = textX + x + w * 0.5f;
                            draw.AddRectFilled(new Vector2(cx - dot * 0.5f, midY - dot * 0.5f), new Vector2(cx + dot * 0.5f, midY + dot * 0.5f), markColor);
                        }
                        x += w;
                    }

                    if (textX + x > rightEdge)
                        break;
                }
            }
        }

        // Markers' wavy underlines
        foreach (var mk in MarkerList)
        {
            var color = MarkerColor(mk.Kind);
            var drop = MathF.Max(2f, MathF.Round(ImGui.GetFontSize() / 6f)) * 0.6f + 1f;
            ForEachMarkerPiece(mk, first, last, m.LineHeight, (l, sub, x0, x1) =>
                DrawSquiggle(draw, textX + x0, textX + x1, RowTop(l, sub) + m.LineHeight - drop, color));
        }

        // Folded lines' "..." boxes
        DrawFoldBoxes(draw, m, first, last, textOffsetY);

        // The bracket pair at the caret
        DrawBrackets(draw, m);

        // Carets
        if (Active && (ImGui.GetTime() - CaretTime) % 1.0 < 0.55)
        {
            var caretWidth = MathF.Max(1f, MathF.Round(ImGui.GetFontSize() / 14f));
            foreach (var c in State.Cursors)
            {
                if (c.Caret.Line < first || c.Caret.Line > last)
                    continue;
                var p = PointOf(c.Caret, m.LineHeight);
                var x = textX + p.X;
                var y = m.Origin.Y + p.Y;
                draw.AddRectFilled(new Vector2(x, y), new Vector2(x + caretWidth, y + m.LineHeight), textColor);
            }
        }

        // Gutter, drawn last so text scrolled sideways passes under it. A wrapped line is numbered on its first row.
        // The fold toggles are in its right-hand column.
        if (gutterWidth > 0f)
        {
            var gx = m.Origin.X + scrollX;
            var top = m.Origin.Y + scrollY;
            var bgWindow = ImGui.GetColorU32(ImGuiCol.WindowBg);
            var bgChild = ImGui.GetColorU32(ImGuiCol.ChildBg);
            draw.AddRectFilled(new Vector2(gx, top), new Vector2(gx + gutterWidth, top + m.View.Y), bgWindow);
            draw.AddRectFilled(new Vector2(gx, top), new Vector2(gx + gutterWidth, top + m.View.Y), bgChild);

            var numberColor = ImGui.GetColorU32(ImGuiCol.TextDisabled);
            var caretLines = Active ? State.Cursors.Select(c => c.Caret.Line).ToHashSet() : null;
            var bar = MathF.Max(2f, MathF.Round(ImGui.GetFontSize() / 7f));
            for (var l = first; l <= last && ShowLineNumbers; l++)
            {
                if (IsHidden(l))
                    continue;
                var label = (l + 1).ToString();
                var w = ImGui.CalcTextSize(label).X;
                var y = RowTop(l, 0) + textOffsetY;
                var color = caretLines != null && caretLines.Contains(l) ? textColor : numberColor;

                // A marked line: its number in the marker's colour, with a bar at the gutter's edge
                CodeMarkerKind? marked = null;
                foreach (var mk in MarkerList)
                    if (Math.Clamp(mk.Line, 0, doc.LineCount - 1) == l && (marked == null || mk.Kind == CodeMarkerKind.Error))
                        marked = mk.Kind;
                if (marked is { } kind)
                {
                    color = MarkerColor(kind);
                    draw.AddRectFilled(new Vector2(gx, RowTop(l, 0)), new Vector2(gx + bar, RowTop(l, RowsIn(l))), color);
                }

                draw.AddText(new Vector2(gx + gutterWidth - FoldWidthNow - pad - w, y), color, label);
            }

            DrawFolds(draw, m, first, last, gx + gutterWidth, textOffsetY);
        }
    }

    /// <summary>
    /// One row with its markup applied (see <see cref="Display"/>): hidden characters are left out, and the rest is drawn
    /// in runs of one style. Tags that aren't hidden (images, placeholders) keep their highlighting.
    /// </summary>
    private void DrawStyledRow(ImDrawListPtr draw, int l, string line, int start, int end, float left, float y,
        float rightEdge, uint[] tokenColors, uint textColor)
    {
        var tokens = Highlighter.GetTokens(l);
        var styles = Display.StyleRuns(State.Document, l);
        var tokenIndex = 0;
        var styleIndex = 0;

        (uint Color, bool Bold, bool Italic, bool Underline) StyleAt(int i)
        {
            while (tokenIndex < tokens.Count && tokens[tokenIndex].End <= i)
                tokenIndex++;
            while (styleIndex < styles.Count && styles[styleIndex].End <= i)
                styleIndex++;

            CodeStyleRun style = styleIndex < styles.Count && styles[styleIndex].Start <= i ? styles[styleIndex] : default;
            var color = textColor;
            if (tokenIndex < tokens.Count && tokens[tokenIndex].Start <= i && tokens[tokenIndex].Kind != CodeTokenKind.Default)
                color = tokenColors[(int)tokens[tokenIndex].Kind];
            else if (style.Color is { } rgb)
                color = (textColor & 0xFF000000) | ((rgb & 0xFF) << 16) | (rgb & 0xFF00) | ((rgb >> 16) & 0xFF);
            return (color, style.Bold, style.Italic, style.Underline);
        }

        var x = 0f;
        var runStart = -1;
        var runX = 0f;
        (uint Color, bool Bold, bool Italic, bool Underline) run = default;

        void Flush(int to)
        {
            if (runStart < 0 || to <= runStart)
                return;
            var text = line.Substring(runStart, to - runStart);
            var vertices = draw.VtxBuffer.Size;
            var at = new Vector2(left + runX, y);
            draw.AddText(at, run.Color, text);
            // The interface font has no bold or italic: draw it twice, and slant it
            if (run.Bold)
                draw.AddText(at + new Vector2(MathF.Max(1f, ImGui.GetFontSize() / 16f), 0f), run.Color, text);
            if (run.Italic)
            {
                var bottom = y + ImGui.GetFontSize();
                var buffer = draw.VtxBuffer;
                for (var v = vertices; v < buffer.Size; v++)
                {
                    var vertex = buffer[v];
                    vertex.Pos.X += (bottom - vertex.Pos.Y) * 0.2f;
                    buffer[v] = vertex;
                }
            }
            if (run.Underline)
            {
                var lineY = y + ImGui.GetFontSize();
                draw.AddLine(new Vector2(left + runX, lineY), new Vector2(left + x, lineY), run.Color);
            }
        }

        for (var i = start; i < end; i++)
        {
            if (IsMasked(line, i) || line[i] == '\t')
            {
                Flush(i);
                runStart = -1;
                if (line[i] == '\t' && !IsMasked(line, i))
                    x = NextTabStop(x);
                continue;
            }

            var style = StyleAt(i);
            if (runStart < 0 || style != run)
            {
                Flush(i);
                // Nothing further on this row is visible
                if (left + x > rightEdge)
                    return;
                runStart = i;
                runX = x;
                run = style;
            }

            x += WidthAt(line, i);
        }

        Flush(end);
    }

    /// <summary>
    /// The theme's colour for each <see cref="CodeTokenKind"/>, indexed by the kind.
    /// </summary>
    private static uint[] TokenColors(uint textColor)
    {
        var ui = StudioCore.Application.UI.Current;
        var colors = new uint[Enum.GetValues<CodeTokenKind>().Length];
        colors[(int)CodeTokenKind.Default] = textColor;
        colors[(int)CodeTokenKind.Keyword] = ImGui.GetColorU32(ui.ImGui_Code_Keyword);
        colors[(int)CodeTokenKind.Builtin] = ImGui.GetColorU32(ui.ImGui_Code_Builtin);
        colors[(int)CodeTokenKind.Function] = ImGui.GetColorU32(ui.ImGui_Code_Function);
        colors[(int)CodeTokenKind.Constant] = ImGui.GetColorU32(ui.ImGui_Code_Constant);
        colors[(int)CodeTokenKind.Number] = ImGui.GetColorU32(ui.ImGui_Code_Number);
        colors[(int)CodeTokenKind.String] = ImGui.GetColorU32(ui.ImGui_Code_String);
        colors[(int)CodeTokenKind.Comment] = ImGui.GetColorU32(ui.ImGui_Code_Comment);
        colors[(int)CodeTokenKind.Operator] = ImGui.GetColorU32(ui.ImGui_Code_Operator);
        return colors;
    }

    /// <summary>
    /// Right-click menu. Returns whether it is open, so the click on one of its items doesn't leave the editor.
    /// </summary>
    private bool DrawContextMenu()
    {
        if (!ImGui.BeginPopupContextItem("##codeContext"))
            return false;

        if (!Active)
            Activate();

        // The caller's items for the right-clicked word
        if (ContextMenuItems != null)
        {
            ContextMenuItems(MenuWord);
            ImGui.Separator();
        }

        var canEdit = !State.ReadOnly;
        // A read-only editor (a script being read) shows only what it can do
        if (canEdit)
        {
            if (ImGui.MenuItem(LOC.Get("CODE_Menu_Undo"), "Ctrl+Z", false, State.CanUndo))
                Run(State.Undo);
            if (ImGui.MenuItem(LOC.Get("CODE_Menu_Redo"), "Ctrl+Y", false, State.CanRedo))
                Run(State.Redo);
            ImGui.Separator();
            if (ImGui.MenuItem(LOC.Get("CODE_Menu_Cut"), "Ctrl+X"))
                Run(() => SetClipboard(State.Cut()));
        }
        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Copy"), "Ctrl+C"))
            SetClipboard(State.Copy());
        if (canEdit && ImGui.MenuItem(LOC.Get("CODE_Menu_Paste"), "Ctrl+V"))
            Run(PasteFromClipboard);
        ImGui.Separator();
        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Select_All"), "Ctrl+A"))
            Run(State.SelectAll);
        if (canEdit && !string.IsNullOrEmpty(State.LineCommentPrefix) && ImGui.MenuItem(LOC.Get("CODE_Menu_Toggle_Comment"), "Ctrl+/"))
            Run(State.ToggleLineComment);
        ImGui.Separator();
        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Find"), "Ctrl+F"))
            OpenFind(false);
        if (canEdit && ImGui.MenuItem(LOC.Get("CODE_Menu_Replace"), "Ctrl+H"))
            OpenFind(true);
        DrawBracketMenuItem();
        DrawFoldMenuItems();

        ImGui.EndPopup();
        return true;
    }

    // ------------------------------------------------------------------
    // Find and replace
    // ------------------------------------------------------------------

    /// <summary>
    /// Opens the find bar (with the replace row for Ctrl+H) and gives it the keyboard. A selection within one line
    /// becomes the query.
    /// </summary>
    public void OpenFind(bool replace)
    {
        FindOpen = true;
        ReplaceOpen = replace && !State.ReadOnly;
        FocusFindInput = true;
        FindStatus = null;

        var p = State.Primary;
        if (p.HasSelection && p.Start.Line == p.End.Line)
        {
            FindText = State.Document.GetText(p.Start, p.End);
            Search.Query = FindText;
        }
        SearchOrigin = p.Start;
    }

    public void CloseFind()
    {
        FindOpen = false;
        ReplaceOpen = false;
        FindStatus = null;
        if (!Active)
            Activate();
        CaretTime = ImGui.GetTime();
    }

    private void DrawFindBar()
    {
        var startY = ImGui.GetCursorPosY();
        var doc = State.Document;
        var io = ImGui.GetIO();
        var spacing = ImGui.GetStyle().ItemSpacing.X;
        var buttonWidth = ImGui.GetFrameHeight();
        var statusWidth = ImGui.CalcTextSize("00000 of 00000").X;
        var findButtons = 3 * buttonWidth + 3 * buttonWidth + 2 * spacing * 6;
        var inputWidth = Math.Max(120f, ImGui.GetContentRegionAvail().X - findButtons - statusWidth - spacing);

        ImGui.BeginGroup();

        // Find row
        if (FocusFindInput)
        {
            ImGui.SetKeyboardFocusHere();
            FocusFindInput = false;
        }

        var error = Search.TimedOut ? LOC.Get("CODE_Find_Too_Slow") : Search.Error;
        if (error != null)
            ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ImGui_ErrorInput_Background);
        ImGui.SetNextItemWidth(inputWidth);
        if (ImGui.InputTextWithHint("##findQuery", LOC.Get("CODE_Find_Hint"), ref FindText, 1024))
        {
            Search.Query = FindText;
            FindStatus = null;
            FindFromOrigin();
        }
        if (error != null)
        {
            ImGui.PopStyleColor();
            if (ImGui.IsItemHovered())
            {
                // Not SetTooltip: that formats its text like printf, and the message may hold a %
                ImGui.BeginTooltip();
                ImGui.TextUnformatted(error);
                ImGui.EndTooltip();
            }
        }
        var findActive = ImGui.IsItemActive();
        var findLeft = ImGui.IsItemDeactivated();

        ImGui.SameLine();
        if (ToggleButton("Aa##findCase", Search.MatchCase, LOC.Get("CODE_Find_Match_Case_TT")))
            SetOption(() => Search.MatchCase = !Search.MatchCase);
        ImGui.SameLine();
        if (ToggleButton("W##findWord", Search.WholeWord, LOC.Get("CODE_Find_Whole_Word_TT")))
            SetOption(() => Search.WholeWord = !Search.WholeWord);
        ImGui.SameLine();
        if (ToggleButton(".*##findRegex", Search.UseRegex, LOC.Get("CODE_Find_Regex_TT")))
            SetOption(() => Search.UseRegex = !Search.UseRegex);

        ImGui.SameLine();
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(FindStatusText());

        ImGui.SameLine();
        if (IconButton($"{Icons.ArrowUp}##findPrevious", LOC.Get("CODE_Find_Previous_TT")))
            FindNext(false);
        ImGui.SameLine();
        if (IconButton($"{Icons.ArrowDown}##findNext", LOC.Get("CODE_Find_Next_TT")))
            FindNext(true);
        ImGui.SameLine();
        if (IconButton($"{Icons.Times}##findClose", LOC.Get("CODE_Find_Close_TT")))
            CloseFind();

        // Replace row
        var replaceActive = false;
        var replaceLeft = false;
        if (ReplaceOpen)
        {
            if (FocusReplaceInput)
            {
                ImGui.SetKeyboardFocusHere();
                FocusReplaceInput = false;
            }

            ImGui.SetNextItemWidth(inputWidth);
            ImGui.InputTextWithHint("##findReplace", LOC.Get("CODE_Replace_Hint"), ref ReplaceText, 1024);
            replaceActive = ImGui.IsItemActive();
            replaceLeft = ImGui.IsItemDeactivated();

            ImGui.SameLine();
            if (ImGui.Button($"{LOC.Get("CODE_Replace_One")}##findReplaceOne"))
                ReplaceCurrent();
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(LOC.Get("CODE_Replace_One_TT"));
            ImGui.SameLine();
            if (ImGui.Button($"{LOC.Get("CODE_Replace_All")}##findReplaceAll"))
                ReplaceAll();
        }

        ImGui.EndGroup();
        BarHovered = ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenBlockedByActiveItem);
        // A field left this frame (by Enter or Escape) still owns that key press, not the editor
        FindInputActive = findActive || replaceActive || findLeft || replaceLeft;
        BarHeight = ImGui.GetCursorPosY() - startY;

        // Enter in a field leaves it (ImGui ends a one-line edit on Enter), so act and put the keyboard back
        var enter = ImGui.IsKeyPressed(ImGuiKey.Enter, false) || ImGui.IsKeyPressed(ImGuiKey.KeypadEnter, false);
        if (enter && (findActive || findLeft))
        {
            FindNext(!io.KeyShift);
            FocusFindInput = true;
        }
        else if (enter && (replaceActive || replaceLeft))
        {
            ReplaceCurrent();
            FocusReplaceInput = true;
        }

        // Escape in a field (which also leaves it) closes the bar
        if ((findActive || findLeft || replaceActive || replaceLeft) && ImGui.IsKeyPressed(ImGuiKey.Escape, false))
            CloseFind();

        if (FindInputActive && ImGui.IsKeyPressed(ImGuiKey.F3, true))
            FindNext(!io.KeyShift);
    }

    private string FindStatusText()
    {
        if (FindStatus != null)
            return FindStatus;
        if (string.IsNullOrEmpty(Search.Query))
            return "";

        var matches = Search.GetMatches(State.Document);
        if (Search.Error != null)
            return LOC.Get("CODE_Find_Status_Invalid");
        if (matches.Count == 0)
            return LOC.Get("CODE_Find_Status_None");

        var p = State.Primary;
        var i = Search.IndexOf(State.Document, p.Start, p.End);
        return i >= 0 ? LOC.Get("CODE_Find_Status_Current", i + 1, matches.Count) : LOC.Get("CODE_Find_Status_Found", matches.Count);
    }

    private void SetOption(Action change)
    {
        change();
        FindStatus = null;
        FindFromOrigin();
    }

    /// <summary>
    /// Find as you type: the first match at or after where the search started.
    /// </summary>
    private void FindFromOrigin()
    {
        var i = Search.NextFrom(State.Document, SearchOrigin);
        if (i >= 0)
            SelectMatch(i);
    }

    /// <summary>
    /// F3 / Enter: the next match after the selection, or the previous one before it. Wraps around.
    /// </summary>
    public void FindNext(bool forward)
    {
        if (!FindOpen && string.IsNullOrEmpty(Search.Query))
        {
            OpenFind(false);
            return;
        }

        var p = State.Primary;
        var i = forward ? Search.NextFrom(State.Document, p.End) : Search.PreviousFrom(State.Document, p.Start);
        if (i < 0)
            return;

        SelectMatch(i);
        SearchOrigin = Search.GetMatches(State.Document)[i].Start;
        FindStatus = null;
    }

    private void SelectMatch(int index)
    {
        var match = Search.GetMatches(State.Document)[index];
        State.SetSelection(match.Start, match.End);
        ScrollToCaret = true;
        CaretTime = ImGui.GetTime();
    }

    /// <summary>
    /// Replaces the selected match and selects the next. When the selection isn't a match, only finds the next.
    /// </summary>
    private void ReplaceCurrent()
    {
        if (State.ReadOnly)
            return;

        var doc = State.Document;
        var p = State.Primary;
        var i = Search.IndexOf(doc, p.Start, p.End);
        if (i < 0)
        {
            FindNext(true);
            return;
        }

        // An edit from the bar counts as editing in the editor, so leaving it commits
        if (!Active)
            Activate();

        var match = Search.GetMatches(doc)[i];
        var text = Search.ReplacementFor(doc, match, ReplaceText);
        var ends = State.ReplaceRanges(new[] { (match.Start, match.End, text) });
        State.SetCursor(ends[0]);

        var next = Search.NextFrom(doc, ends[0]);
        if (next >= 0)
            SelectMatch(next);
        SearchOrigin = State.Primary.Start;
        FindStatus = null;
        ScrollToCaret = true;
    }

    private void ReplaceAll()
    {
        if (State.ReadOnly)
            return;

        var doc = State.Document;
        var matches = Search.GetMatches(doc);
        if (matches.Count == 0)
            return;

        if (!Active)
            Activate();

        var edits = matches.Select(m => (m.Start, m.End, Search.ReplacementFor(doc, m, ReplaceText))).ToList();
        State.ReplaceRanges(edits);
        FindStatus = LOC.Get("CODE_Find_Status_Replaced", edits.Count);
        ScrollToCaret = true;
    }

    private static bool ToggleButton(string label, bool on, string tooltip)
    {
        if (on)
            ImGui.PushStyleColor(ImGuiCol.Button, ImGui.GetColorU32(ImGuiCol.ButtonActive));
        var clicked = ImGui.Button(label, new Vector2(ImGui.GetFrameHeight() * 1.25f, 0));
        if (on)
            ImGui.PopStyleColor();
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(tooltip);
        return clicked;
    }

    private static bool IconButton(string label, string tooltip)
    {
        var clicked = ImGui.Button(label, new Vector2(ImGui.GetFrameHeight(), 0));
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(tooltip);
        return clicked;
    }

    // ------------------------------------------------------------------
    // Input
    // ------------------------------------------------------------------

    private void HandleMouse(Metrics m, bool pressed, bool held, bool contextOpen)
    {
        var io = ImGui.GetIO();
        var mouse = ImGui.GetMousePos();

        if (pressed && HandleFoldClick(m, mouse))
            return;

        if (pressed)
        {
            var wasActive = Active;
            CloseCompletion();
            if (!Active)
                Activate();

            var pos = HitTest(m, mouse);
            var clicks = ImGui.GetMouseClickedCount(ImGuiMouseButton.Left);

            if (clicks >= 3)
            {
                State.SelectLine(pos.Line);
                Drag = DragMode.Line;
                DragStart = State.Primary.Start;
                DragEnd = State.Primary.End;
            }
            else if (clicks == 2)
            {
                State.SelectWordAt(pos);
                Drag = DragMode.Word;
                DragStart = State.Primary.Start;
                DragEnd = State.Primary.End;
            }
            else if (HoverLink is { } link && LinkClicked != null)
            {
                // Ctrl+click on a link: the caret goes there too, then the link is followed
                State.SetCursor(pos);
                Drag = DragMode.None;
                LinkClicked(link);
            }
            else if (io.KeyAlt && !io.KeyCtrl && wasActive)
            {
                State.AddCursor(pos, pos);
                Drag = DragMode.Character;
            }
            else if (io.KeyShift && wasActive)
            {
                State.ExtendSelection(pos);
                Drag = DragMode.Character;
            }
            else
            {
                State.SetCursor(pos);
                Drag = DragMode.Character;
            }

            CaretTime = ImGui.GetTime();
        }
        else if (held && Active && Drag != DragMode.None)
        {
            var pos = HitTest(m, mouse);
            switch (Drag)
            {
                case DragMode.Character:
                    if (pos != State.Primary.Caret)
                        State.SetPrimarySelection(State.Primary.Anchor, pos);
                    break;
                case DragMode.Word:
                {
                    var (s, e) = State.WordRangeAt(pos);
                    if (pos < DragStart)
                        State.SetPrimarySelection(DragEnd, s);
                    else
                        State.SetPrimarySelection(DragStart, CodePosition.Max(e, DragEnd));
                    break;
                }
                case DragMode.Line:
                {
                    var lineStart = new CodePosition(pos.Line, 0);
                    var lineEnd = pos.Line + 1 < State.Document.LineCount
                        ? new CodePosition(pos.Line + 1, 0)
                        : new CodePosition(pos.Line, State.Document.GetLineLength(pos.Line));
                    if (pos.Line < DragStart.Line)
                        State.SetPrimarySelection(DragEnd, lineStart);
                    else
                        State.SetPrimarySelection(DragStart, CodePosition.Max(lineEnd, DragEnd));
                    break;
                }
            }

            AutoScrollWhileDragging(m, mouse);
            CaretTime = ImGui.GetTime();
        }
        else
        {
            if (!held)
                Drag = DragMode.None;

            // A click anywhere else leaves the editor (a click on its own scrollbar doesn't)
            if (Active && !contextOpen && ImGui.IsMouseClicked(ImGuiMouseButton.Left) && !Hovered)
                Deactivate();
        }
    }

    private void AutoScrollWhileDragging(Metrics m, Vector2 mouse)
    {
        var windowPos = ImGui.GetWindowPos();
        var scrollY = ImGui.GetScrollY();
        var scrollX = ImGui.GetScrollX();
        var top = m.Origin.Y + scrollY;
        var left = m.Origin.X + scrollX + m.TextLeft;

        if (mouse.Y < top)
            ImGui.SetScrollY(Math.Max(0f, scrollY - m.LineHeight));
        else if (mouse.Y > top + m.View.Y)
            ImGui.SetScrollY(Math.Min(ImGui.GetScrollMaxY(), scrollY + m.LineHeight));

        var step = CodepointWidth(' ') * 2;
        if (mouse.X < left && scrollX > 0)
            ImGui.SetScrollX(Math.Max(0f, scrollX - step));
        else if (mouse.X > windowPos.X + ImGui.GetWindowSize().X)
            ImGui.SetScrollX(Math.Min(ImGui.GetScrollMaxX(), scrollX + step));
    }

    private void HandleKeyboard(Metrics m)
    {
        var io = ImGui.GetIO();
        var shift = io.KeyShift;

        // Ctrl without Alt: AltGr arrives as Ctrl+Alt, and it types characters (@, {, €, ...)
        var ctrl = io.KeyCtrl && !io.KeyAlt;

        // The suggestion list has the arrows, Tab, Enter and Escape while it is shown
        if (!ctrl && HandleCompletionKeys())
        {
            Touched();
            return;
        }

        if (ImGui.IsKeyPressed(ImGuiKey.Escape, false))
        {
            if (FindOpen)
                CloseFind();
            else if (EscapeReverts)
            {
                RevertAndLeave();
                return;
            }
            else if (State.Cursors.Count > 1)
                State.ClearSecondaryCursors();
            else if (State.HasSelection)
                State.SetCursor(State.Primary.Caret);
            else
            {
                Deactivate();
                return;
            }
            Touched();
        }

        if (ctrl)
        {
            ref var ctrlQueue = ref io.InputQueueCharacters;
            ctrlQueue.Clear();
            HandleShortcuts(m, shift);
            return;
        }

        TypeQueuedCharacters(io);

        if (Pressed(ImGuiKey.F3))
            FindNext(!shift);

        var pageLines = Math.Max(1, (int)(m.View.Y / m.LineHeight) - 1);

        if (Pressed(ImGuiKey.Backspace)) Run(() => State.Backspace(false));
        if (Pressed(ImGuiKey.Delete)) Run(() => State.Delete(false));
        if (Pressed(ImGuiKey.Enter) || Pressed(ImGuiKey.KeypadEnter)) Run(State.NewLine);
        if (Pressed(ImGuiKey.Tab))
        {
            // As in a plain text box, Tab can leave the editor instead (applying the edit)
            if (!TabTypesTab)
            {
                Deactivate();
                return;
            }
            Run(() => State.Tab(shift));
        }
        if (Pressed(ImGuiKey.LeftArrow)) Run(() => { State.MoveLeft(shift, false); StepOverFolds(false); });
        if (Pressed(ImGuiKey.RightArrow)) Run(() => { State.MoveRight(shift, false); StepOverFolds(true); });
        // Wrapped, these move by row
        void Vertical(int n) => Run(() =>
        {
            if (RowMapped || Display != null)
                MoveRows(n, shift, m.LineHeight);
            else
                State.MoveVertical(n, shift);
        });

        if (Pressed(ImGuiKey.UpArrow)) Vertical(-1);
        if (Pressed(ImGuiKey.DownArrow)) Vertical(1);
        if (Pressed(ImGuiKey.Home)) Run(() => { if (Wrapping) MoveRowEdge(false, shift); else State.MoveHome(shift); });
        if (Pressed(ImGuiKey.End)) Run(() => { if (Wrapping) MoveRowEdge(true, shift); else State.MoveEnd(shift); });
        if (Pressed(ImGuiKey.PageUp))
        {
            Vertical(-pageLines);
            ImGui.SetScrollY(Math.Max(0f, ImGui.GetScrollY() - pageLines * m.LineHeight));
        }
        if (Pressed(ImGuiKey.PageDown))
        {
            Vertical(pageLines);
            ImGui.SetScrollY(Math.Min(ImGui.GetScrollMaxY(), ImGui.GetScrollY() + pageLines * m.LineHeight));
        }
    }

    private void HandleShortcuts(Metrics m, bool shift)
    {
        if (Pressed(ImGuiKey.Space, false) && CompletionEnabled)
            RefreshCompletion(allowOpen: true, force: true);
        if (Pressed(ImGuiKey.F, false)) OpenFind(false);
        if (Pressed(ImGuiKey.H, false)) OpenFind(true);
        if (Pressed(ImGuiKey.A, false)) Run(State.SelectAll);
        if (Pressed(ImGuiKey.C, false)) SetClipboard(State.Copy());
        if (Pressed(ImGuiKey.X, false)) Run(() => SetClipboard(State.Cut()));
        if (Pressed(ImGuiKey.V, false)) Run(PasteFromClipboard);
        if (Pressed(ImGuiKey.Z)) Run(shift ? (Action)State.Redo : State.Undo);
        if (Pressed(ImGuiKey.Y)) Run(State.Redo);
        if (Pressed(ImGuiKey.D)) Run(State.DuplicateLines);
        if (shift && Pressed(ImGuiKey.K)) Run(State.DeleteLines);
        if (Pressed(ImGuiKey.Slash, false) || Pressed(ImGuiKey.KeypadDivide, false)) Run(State.ToggleLineComment);
        if (Pressed(ImGuiKey.Backspace)) Run(() => State.Backspace(true));
        if (Pressed(ImGuiKey.Delete)) Run(() => State.Delete(true));
        if (Pressed(ImGuiKey.LeftArrow)) Run(() => { State.MoveLeft(shift, true); StepOverFolds(false); });
        if (Pressed(ImGuiKey.RightArrow)) Run(() => { State.MoveRight(shift, true); StepOverFolds(true); });
        if (shift && Pressed(ImGuiKey.LeftBracket, false)) FoldAt(State.Primary.Caret.Line);
        if (shift && Pressed(ImGuiKey.RightBracket, false)) UnfoldAt(State.Primary.Caret.Line);
        if (shift && Pressed(ImGuiKey.Backslash, false)) GoToMatchingBracket();
        if (Pressed(ImGuiKey.Home)) Run(() => State.MoveDocumentStart(shift));
        if (Pressed(ImGuiKey.End)) Run(() => State.MoveDocumentEnd(shift));

        // Ctrl+Up/Down scroll without moving the caret
        if (Pressed(ImGuiKey.UpArrow))
            ImGui.SetScrollY(Math.Max(0f, ImGui.GetScrollY() - m.LineHeight));
        if (Pressed(ImGuiKey.DownArrow))
            ImGui.SetScrollY(Math.Min(ImGui.GetScrollMaxY(), ImGui.GetScrollY() + m.LineHeight));
    }

    private void TypeQueuedCharacters(ImGuiIOPtr io)
    {
        ref var queue = ref io.InputQueueCharacters;
        if (queue.Size == 0)
            return;

        var typed = new StringBuilder(queue.Size);
        for (var i = 0; i < queue.Size; i++)
        {
            var codepoint = (int)queue[i];

            // Control characters (Enter and Tab come through as keys)
            if (codepoint < 0x20 || codepoint == 0x7F)
                continue;

            // A lone surrogate can't be converted on its own
            if (codepoint is >= 0xD800 and <= 0xDFFF)
                typed.Append((char)codepoint);
            else
                typed.Append(char.ConvertFromUtf32(codepoint));
        }
        queue.Clear();

        if (typed.Length > 0)
        {
            var text = typed.ToString();
            Run(() => State.InsertText(text));
            CompletionAfterTyping(text);
        }
    }

    private static bool Pressed(ImGuiKey key, bool repeat = true) => ImGui.IsKeyPressed(key, repeat);

    /// <summary>
    /// The primary selection as offsets into <see cref="GetText"/>.
    /// </summary>
    public (int Start, int End) GetSelection() => (OffsetOf(State.Primary.Start), OffsetOf(State.Primary.End));

    private int OffsetOf(CodePosition p)
    {
        var offset = p.Column;
        for (var l = 0; l < p.Line; l++)
            offset += State.Document.GetLineLength(l) + State.Document.LineEnding.Length;
        return offset;
    }

    private CodePosition PositionAt(int offset)
    {
        var doc = State.Document;
        var line = 0;
        while (line + 1 < doc.LineCount && offset >= doc.GetLineLength(line) + doc.LineEnding.Length)
        {
            offset -= doc.GetLineLength(line) + doc.LineEnding.Length;
            line++;
        }
        return doc.Clamp(new CodePosition(line, offset));
    }

    /// <summary>
    /// Changes the text to an edited copy of it as one undo step, and selects a range of the new text (offsets into it).
    /// </summary>
    public void ReplaceAllText(string text, int selectStart, int selectEnd)
    {
        var current = GetText();
        var prefix = 0;
        while (prefix < current.Length && prefix < text.Length && current[prefix] == text[prefix])
            prefix++;
        var suffix = 0;
        while (suffix < current.Length - prefix && suffix < text.Length - prefix && current[^(suffix + 1)] == text[^(suffix + 1)])
            suffix++;

        if (current.Length != text.Length || prefix < text.Length)
        {
            State.ReplaceRanges(new[]
            {
                (PositionAt(prefix), PositionAt(current.Length - suffix), text.Substring(prefix, text.Length - suffix - prefix))
            });
        }

        State.SetSelection(PositionAt(selectStart), PositionAt(selectEnd));
        Touched();
    }

    /// <summary>
    /// Runs a command, then keeps the caret in view and visible.
    /// </summary>
    private void Run(Action command)
    {
        command();
        Touched();
    }

    private void Touched()
    {
        ScrollToCaret = true;
        CaretTime = ImGui.GetTime();
    }

    private void PasteFromClipboard()
    {
        var text = ImGui.GetClipboardTextS();
        if (!string.IsNullOrEmpty(text))
            State.Paste(text);
    }

    private static void SetClipboard(string text)
    {
        if (!string.IsNullOrEmpty(text))
            ImGui.SetClipboardText(text);
    }

    private void Activate()
    {
        Active = true;
        TextAtActivation = State.GetText();
        CaretTime = ImGui.GetTime();

        // Drop characters typed while the editor wasn't focused
        ImGui.GetIO().InputQueueCharacters.Clear();
    }

    /// <summary>
    /// Escape with <see cref="EscapeReverts"/>: back to the text from when the editor became active, then leave without
    /// committing. The caret stays where it was (clamped), and the undo history starts again.
    /// </summary>
    private void RevertAndLeave()
    {
        CloseCompletion();
        var original = TextAtActivation;
        if (original != null && State.GetText() != original)
        {
            var caret = State.Primary.Caret;
            State.SetText(original);
            State.SetCursor(State.Document.Clamp(caret));
        }

        Active = false;
        Drag = DragMode.None;
        TextAtActivation = null;
        State.UndoStack.Seal();
    }

    private void Deactivate()
    {
        CloseCompletion();
        Active = false;
        Drag = DragMode.None;
        State.UndoStack.Seal();

        if (TextAtActivation != null && State.GetText() != TextAtActivation)
            Committed = true;
        TextAtActivation = null;
    }

    private void ScrollCaretIntoView(Metrics m, float charWidth)
    {
        var caret = State.Primary.Caret;
        var scrollY = ImGui.GetScrollY();
        var scrollX = ImGui.GetScrollX();

        var point = PointOf(caret, m.LineHeight);
        var top = point.Y;
        if (CenterCaret)
        {
            ImGui.SetScrollY(Math.Max(0f, top - m.View.Y * 0.4f));
            CenterCaret = false;
        }
        else if (top < scrollY)
            ImGui.SetScrollY(top);
        else if (top + m.LineHeight > scrollY + m.View.Y)
            ImGui.SetScrollY(top + m.LineHeight - m.View.Y);

        if (Wrapping)
            return;

        var x = m.TextLeft + point.X;
        var margin = charWidth * 4;
        if (x - margin < scrollX + m.TextLeft)
            ImGui.SetScrollX(Math.Max(0f, x - m.TextLeft - margin));
        else if (x + margin > scrollX + m.View.X)
            ImGui.SetScrollX(x + margin - m.View.X);
    }

    private CodePosition HitTest(Metrics m, Vector2 mouse)
    {
        var doc = State.Document;
        var row = (int)MathF.Floor((mouse.Y - m.Origin.Y) / m.LineHeight);
        if (row < 0)
            return doc.Start;
        if (row >= RowCount)
            return doc.End;

        var (line, sub) = LineOfRow(row);
        return ColumnAtX(line, sub, mouse.X - (m.Origin.X + m.TextLeft));
    }

    // ------------------------------------------------------------------
    // Measuring
    // ------------------------------------------------------------------

    /// <summary>
    /// The x offset of a column within its line, from the start of the text.
    /// </summary>
    private float XOf(int line, int column)
    {
        var text = State.Document.GetLine(line);
        var end = Math.Min(column, text.Length);
        var x = 0f;
        for (var i = 0; i < end; i++)
            x = text[i] == '\t' ? NextTabStop(x) : x + WidthAt(text, i);
        return x;
    }

    private float NextTabStop(float x)
    {
        var tab = CodepointWidth(' ') * Math.Max(1, State.TabSize);
        return (MathF.Floor(x / tab + 0.001f) + 1) * tab;
    }

    /// <summary>
    /// The width of the character at <paramref name="i"/>. A surrogate pair is measured as one character: its first
    /// half carries the width and its second half is zero.
    /// </summary>
    private float WidthAt(string s, int i)
    {
        if (IsMasked(s, i))
            return 0f;

        var c = s[i];
        if (char.IsHighSurrogate(c) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1]))
            return CodepointWidth(char.ConvertToUtf32(c, s[i + 1]));
        if (char.IsLowSurrogate(c) && i > 0 && char.IsHighSurrogate(s[i - 1]))
            return 0f;
        return CodepointWidth(c);
    }

    private static float CodepointWidth(int codepoint)
    {
        if (WidthCache.TryGetValue(codepoint, out var width))
            return width;

        // A lone surrogate has no codepoint of its own: ImGui draws it as the replacement character
        var shown = codepoint is >= 0xD800 and <= 0xDFFF ? "\uFFFD" : char.ConvertFromUtf32(codepoint);
        width = ImGui.CalcTextSize(shown).X;
        WidthCache[codepoint] = width;
        return width;
    }

    private static int Digits(int n)
    {
        var d = 1;
        while (n >= 10)
        {
            n /= 10;
            d++;
        }
        return d;
    }

    // ------------------------------------------------------------------
    // Rows: each line is one row, or several when wrapped
    // ------------------------------------------------------------------

    // The width rows wrap at (0: no wrapping), and for each line the columns its second and later rows start at (null:
    // not measured yet). LineFirstRow[l] is the row line l starts on; LineFirstRow[LineCount] is the row count.
    private float WrapWidth;
    private readonly List<int[]> RowBreaks = new();
    private int[] LineFirstRow = Array.Empty<int>();
    private bool RowsDirty = true;
    private float RowsFontSize = -1f;
    private int RowsTabSize = -1;
    private static readonly int[] NoBreaks = Array.Empty<int>();

    private bool Wrapping => WrapWidth > 0f;

    /// <summary>
    /// Brings the wrapped rows up to date for a wrap width (0 for none). Called once a frame before anything is laid out.
    /// </summary>
    private void UpdateRows(float wrapWidth)
    {
        var fontSize = ImGui.GetFontSize();
        var lineCount = State.Document.LineCount;
        if (wrapWidth != WrapWidth || fontSize != RowsFontSize || State.TabSize != RowsTabSize || RowBreaks.Count != lineCount)
        {
            WrapWidth = wrapWidth;
            RowsFontSize = fontSize;
            RowsTabSize = State.TabSize;
            RowBreaks.Clear();
            RowBreaks.AddRange(Enumerable.Repeat<int[]>(null, lineCount));
            RowsDirty = true;
        }

        if (FoldsChanged)
            RowsDirty = true;

        if (!RowsDirty)
            return;

        UpdateHidden();

        if (LineFirstRow.Length != lineCount + 1)
            LineFirstRow = new int[lineCount + 1];

        var row = 0;
        for (var l = 0; l < lineCount; l++)
        {
            LineFirstRow[l] = row;
            if (Hidden != null && Hidden[l])
            {
                // A folded line takes no rows
            }
            else if (Wrapping)
            {
                RowBreaks[l] ??= ComputeBreaks(State.Document.GetLine(l), WrapWidth);
                row += RowBreaks[l].Length + 1;
            }
            else
            {
                row++;
            }
        }
        LineFirstRow[lineCount] = row;
        RowsDirty = false;
    }

    /// <summary>
    /// Where a line wraps: a row ends after the last space that fits, or (a word wider than the row) before the
    /// character that doesn't fit. Spaces at the end of a row may run past the edge, so a row never starts with the space
    /// it broke at.
    /// </summary>
    private int[] ComputeBreaks(string text, float width)
    {
        List<int> breaks = null;
        var x = 0f;
        var rowStart = 0;
        var lastBreak = -1;
        var i = 0;
        while (i < text.Length)
        {
            // Hidden tags take no room, and the spaces in them are no place to wrap
            if (IsMasked(text, i))
            {
                i++;
                continue;
            }

            var c = text[i];
            var step = char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]) ? 2 : 1;
            var next = c == '\t' ? NextTabStop(x) : x + WidthAt(text, i);

            if (next > width && i > rowStart && !char.IsWhiteSpace(c))
            {
                var brk = lastBreak > rowStart ? lastBreak : i;
                (breaks ??= new List<int>()).Add(brk);
                rowStart = brk;
                lastBreak = -1;
                x = MeasureRange(text, brk, i);
                continue;
            }

            if (char.IsWhiteSpace(c))
                lastBreak = i + step;
            x = next;
            i += step;
        }
        return breaks == null ? NoBreaks : breaks.ToArray();
    }

    /// <summary>
    /// The width of text[from..to), with tab stops counted from <paramref name="from"/> (a row's start).
    /// </summary>
    private float MeasureRange(string text, int from, int to)
    {
        var x = 0f;
        to = Math.Min(to, text.Length);
        for (var i = from; i < to; i++)
            x = text[i] == '\t' ? NextTabStop(x) : x + WidthAt(text, i);
        return x;
    }

    /// <summary>
    /// Re-measures after an edit made earlier this frame (a key typed before an arrow key, say).
    /// </summary>
    private void EnsureRows()
    {
        if (RowsDirty || FoldsChanged || RowBreaks.Count != State.Document.LineCount)
            UpdateRows(WrapWidth);
    }

    private int RowCount
    {
        get
        {
            EnsureRows();
            return LineFirstRow[^1];
        }
    }

    private int RowsIn(int line)
    {
        EnsureRows();
        if (IsHidden(line))
            return 0;
        if (!Wrapping)
            return 1;
        return RowBreaks[line].Length + 1;
    }

    private int FirstRow(int line)
    {
        EnsureRows();
        if (!RowMapped)
            return line;
        return LineFirstRow[line];
    }

    private int RowStart(int line, int sub) => sub == 0 ? 0 : RowsBreaksOf(line)[sub - 1];

    private int[] RowsBreaksOf(int line)
    {
        EnsureRows();
        return RowBreaks[line];
    }

    private int RowEnd(int line, int sub) =>
        sub + 1 < RowsIn(line) ? RowsBreaksOf(line)[sub] : State.Document.GetLineLength(line);

    /// <summary>
    /// The line a row belongs to, and which of the line's rows it is.
    /// </summary>
    private (int Line, int Sub) LineOfRow(int row)
    {
        EnsureRows();
        if (!RowMapped)
            return (row, 0);

        // The last line whose first row is at or before the row
        int lo = 0, hi = State.Document.LineCount - 1;
        while (lo < hi)
        {
            var mid = (lo + hi + 1) / 2;
            if (LineFirstRow[mid] <= row)
                lo = mid;
            else
                hi = mid - 1;
        }
        return (lo, Math.Min(row - LineFirstRow[lo], RowsIn(lo) - 1));
    }

    /// <summary>
    /// Which of its line's rows a position is on. A position at a wrap point is at the start of the next row.
    /// </summary>
    private int SubRowOf(CodePosition p)
    {
        if (!Wrapping)
            return 0;
        var breaks = RowsBreaksOf(p.Line);
        var sub = 0;
        while (sub < breaks.Length && breaks[sub] <= p.Column)
            sub++;
        return sub;
    }

    /// <summary>
    /// A position's place relative to the text's top left: the x within its row, and the top of its row.
    /// </summary>
    private Vector2 PointOf(CodePosition p, float lineHeight)
    {
        var sub = SubRowOf(p);
        var x = MeasureRange(State.Document.GetLine(p.Line), RowStart(p.Line, sub), p.Column);
        return new Vector2(x, (FirstRow(p.Line) + sub) * lineHeight);
    }

    /// <summary>
    /// The caret position nearest an x within a row. On a row that wraps, the caret stays before the wrap point (else it
    /// would be shown at the start of the next row).
    /// </summary>
    private CodePosition ColumnAtX(int line, int sub, float target)
    {
        var text = State.Document.GetLine(line);
        var start = RowStart(line, sub);
        var end = RowEnd(line, sub);
        var wraps = sub + 1 < RowsIn(line);
        var last = wraps ? Math.Max(start, end - 1) : end;
        if (wraps && last > start && char.IsLowSurrogate(text[last]) && char.IsHighSurrogate(text[last - 1]))
            last--;

        var x = 0f;
        var i = start;
        while (i < end)
        {
            var step = char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]) ? 2 : 1;
            var next = text[i] == '\t' ? NextTabStop(x) : x + WidthAt(text, i);
            if (next > target)
                return new CodePosition(line, Math.Min(target - x < next - target ? i : i + step, last));
            x = next;
            i += step;
        }
        return new CodePosition(line, Math.Min(end, last));
    }

    /// <summary>
    /// Calls <paramref name="segment"/> with the line, row, and x range of each row piece a text range covers, for the
    /// lines in [firstLine, lastLine]. A range that goes on past a line's end gets a little extra width there (its line
    /// break).
    /// </summary>
    private void ForEachRowPiece(CodePosition start, CodePosition end, int firstLine, int lastLine, float newlineWidth,
        Action<int, int, float, float> segment)
    {
        var doc = State.Document;
        var from = Math.Max(start.Line, firstLine);
        var to = Math.Min(end.Line, lastLine);
        for (var l = from; l <= to; l++)
        {
            var text = doc.GetLine(l);
            var lineStart = l == start.Line ? start.Column : 0;
            var lineEnd = l == end.Line ? end.Column : text.Length;
            var rows = RowsIn(l);
            for (var sub = 0; sub < rows; sub++)
            {
                var rs = RowStart(l, sub);
                var re = RowEnd(l, sub);
                var s = Math.Max(rs, lineStart);
                var e = Math.Min(re, lineEnd);
                if (s > e || (s == e && s == re && sub + 1 < rows))
                    continue;

                var x0 = MeasureRange(text, rs, s);
                var x1 = MeasureRange(text, rs, e);
                if (l != end.Line && sub == rows - 1)
                    x1 += newlineWidth;
                if (x1 > x0)
                    segment(l, sub, x0, x1);
            }
        }
    }

    /// <summary>
    /// Up and Down by wrapped row: each caret keeps its x (held in PreferredColumn, in pixels while wrapping).
    /// </summary>
    private void MoveRows(int rows, bool extend, float lineHeight)
    {
        var doc = State.Document;
        State.MoveCursors(c =>
        {
            var from = !extend && c.HasSelection ? (rows < 0 ? c.Start : c.End) : c.Caret;
            var x = c.PreferredColumn >= 0 ? c.PreferredColumn : (int)MathF.Round(PointOf(from, lineHeight).X);
            var target = FirstRow(from.Line) + SubRowOf(from) + rows;

            CodePosition p;
            if (target < 0)
                p = doc.Start;
            else if (target >= RowCount)
                p = doc.End;
            else
            {
                var (line, sub) = LineOfRow(target);
                p = ColumnAtX(line, sub, x);
            }

            return extend ? new CodeCursor(c.Anchor, p, x) : new CodeCursor(p, p, x);
        });
    }

    /// <summary>
    /// Home and End on a wrapped row: to the row's start or end. Home on a line's first row is the usual smart home.
    /// </summary>
    private void MoveRowEdge(bool end, bool extend)
    {
        var doc = State.Document;
        State.MoveCursors(c =>
        {
            var line = c.Caret.Line;
            var sub = SubRowOf(c.Caret);

            int col;
            if (!end && sub == 0)
            {
                // Smart home, as without wrapping: to the indent, or to column 0 from there
                var indent = CodeText.LeadingWhitespace(doc.GetLine(line)).Length;
                col = c.Caret.Column == indent ? 0 : indent;
            }
            else if (end)
            {
                col = RowEnd(line, sub);
                // Before the space a wrapped row ends with, so the caret stays on this row
                if (sub + 1 < RowsIn(line) && col > RowStart(line, sub) && char.IsWhiteSpace(doc.GetLine(line)[col - 1]))
                    col--;
            }
            else
            {
                col = RowStart(line, sub);
            }

            var p = new CodePosition(line, col);
            return extend ? new CodeCursor(c.Anchor, p) : new CodeCursor(p);
        });
    }

    private void OnDocumentChanged(CodeChange change)
    {
        ShiftMarkers(change);
        RowsDirty = true;
        if (change.FirstLine + change.RemovedLines <= RowBreaks.Count)
        {
            RowBreaks.RemoveRange(change.FirstLine, change.RemovedLines);
            RowBreaks.InsertRange(change.FirstLine, Enumerable.Repeat<int[]>(null, change.InsertedLines));
        }
        else
        {
            RowBreaks.Clear();
        }

        MaxLineWidthDirty = true;
        if (change.FirstLine + change.RemovedLines > LineWidths.Count)
        {
            ResetLineWidths();
            return;
        }

        LineWidths.RemoveRange(change.FirstLine, change.RemovedLines);
        LineWidths.InsertRange(change.FirstLine, Enumerable.Repeat(-1f, change.InsertedLines));
    }

    private void ResetLineWidths()
    {
        LineWidths.Clear();
        LineWidths.AddRange(Enumerable.Repeat(-1f, State.Document.LineCount));
        MaxLineWidthDirty = true;
    }

    private float LineWidthsFontSize = -1f;
    private int LineWidthsTabSize = -1;

    /// <summary>
    /// Measures the lines that changed and updates the widest line, which sizes the horizontal scroll.
    /// </summary>
    private void UpdateLineWidths()
    {
        var fontSize = ImGui.GetFontSize();
        if (fontSize != LineWidthsFontSize || State.TabSize != LineWidthsTabSize || LineWidths.Count != State.Document.LineCount)
        {
            LineWidthsFontSize = fontSize;
            LineWidthsTabSize = State.TabSize;
            ResetLineWidths();
        }

        if (!MaxLineWidthDirty)
            return;

        var max = 0f;
        for (var l = 0; l < LineWidths.Count; l++)
        {
            if (LineWidths[l] < 0)
                LineWidths[l] = XOf(l, State.Document.GetLineLength(l));
            max = Math.Max(max, LineWidths[l]);
        }
        MaxLineWidth = max;
        MaxLineWidthDirty = false;
    }
}
