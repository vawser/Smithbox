using Hexa.NET.ImGui;
using StudioCore.Application;
using System.Numerics;

namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// Folding by indentation (CodeFolds): a toggle in the gutter beside each line that starts a fold (a folded one always
/// shown, the others while the mouse is over the gutter), a "..." box after a folded line (a click unfolds it),
/// Ctrl+Shift+[ and Ctrl+Shift+] at the caret, and Fold all / Unfold all in the right-click menu. Hidden lines take no
/// rows; a caret that reaches one (Find, a jump, typing) unfolds what hides it, and Left / Right step over a fold.
/// </summary>
public sealed partial class CodeEditorWidget
{
    /// <summary>Lets the text be folded (script views). Off: no fold column, and nothing is folded.</summary>
    public bool Folding
    {
        get => FoldingOn;
        set
        {
            if (FoldingOn == value)
                return;
            FoldingOn = value;
            if (!value)
                Folds.Clear();
            RowsDirty = true;
        }
    }

    private bool FoldingOn;

    private CodeFolds FoldsModel;

    /// <summary>Which lines are folded</summary>
    public CodeFolds Folds => FoldsModel ??= new CodeFolds(State.Document) { Highlighter = Highlighter };

    // The lines folds hide (null: none), as of the rows' last update, and the folds' version then
    private bool[] Hidden;
    private int RowsFoldVersion = -1;

    // This frame's gutter and fold column widths, and last frame's "..." boxes (line, rectangle)
    private float GutterWidthNow;
    private float FoldWidthNow;
    private readonly List<(int Line, Vector2 Min, Vector2 Max)> FoldBoxes = new();
    private int MenuLine = -1;

    /// <summary>Rows are laid out per line (wrapping, or hidden lines): else row = line</summary>
    private bool RowMapped => Wrapping || Hidden != null;

    private bool IsHidden(int line) => Hidden != null && line >= 0 && line < Hidden.Length && Hidden[line];

    private float FoldColumnWidth(float charWidth) => FoldingOn ? MathF.Round(charWidth * 1.8f) : 0f;

    /// <summary>The hidden lines, worked out again with the rows (UpdateRows)</summary>
    private void UpdateHidden()
    {
        Folds.TabSize = Math.Max(1, State.TabSize);
        Hidden = FoldingOn ? Folds.HiddenLines() : null;
        RowsFoldVersion = Folds.Version;
    }

    private bool FoldsChanged => FoldsModel != null && FoldsModel.Version != RowsFoldVersion;

    /// <summary>Unfolds whatever hides a caret (after a jump, Find, or an edit that reached a hidden line)</summary>
    private void RevealCarets()
    {
        if (FoldsModel == null || FoldsModel.Count == 0)
            return;
        foreach (var c in State.Cursors)
            FoldsModel.Reveal(c.Caret.Line);
    }

    /// <summary>After folding: a caret now hidden goes to the end of the shown line above it (the fold's header)</summary>
    private void MoveCaretsOutOfFolds()
    {
        RowsDirty = true;
        EnsureRows();
        if (Hidden == null)
            return;
        var doc = State.Document;
        State.MoveCursors(c =>
        {
            if (!IsHidden(c.Caret.Line))
                return c;
            var l = c.Caret.Line;
            while (l > 0 && IsHidden(l))
                l--;
            return new CodeCursor(new CodePosition(l, doc.GetLineLength(l)));
        });
    }

    /// <summary>Left / Right into a hidden line: on to the shown line past the fold (or back to its header)</summary>
    private void StepOverFolds(bool forward)
    {
        if (Hidden == null)
            return;
        var doc = State.Document;
        State.MoveCursors(c =>
        {
            if (!IsHidden(c.Caret.Line))
                return c;
            var l = c.Caret.Line;
            CodePosition p;
            if (forward)
            {
                while (l < doc.LineCount - 1 && IsHidden(l))
                    l++;
                p = IsHidden(l) ? doc.End : new CodePosition(l, 0);
            }
            else
            {
                while (l > 0 && IsHidden(l))
                    l--;
                p = new CodePosition(l, doc.GetLineLength(l));
            }
            return c.HasSelection || c.Anchor != c.Caret ? new CodeCursor(c.Anchor, p) : new CodeCursor(p);
        });
    }

    /// <summary>Folds the innermost fold holding a line (the caret's, by default)</summary>
    public void FoldAt(int line)
    {
        if (!FoldingOn)
            return;
        var header = Folds.HeaderFor(line);
        // Already folded there: the next fold out
        while (header >= 0 && Folds.IsFolded(header))
            header = Folds.Enclosing(header);
        if (header >= 0 && Folds.Fold(header))
            MoveCaretsOutOfFolds();
    }

    /// <summary>Unfolds a folded line, or the innermost folded fold that holds it</summary>
    public void UnfoldAt(int line)
    {
        if (!FoldingOn || Folds.Unfold(line))
            return;
        for (var h = Folds.HeaderFor(line); h >= 0; h = Folds.Enclosing(h))
            if (Folds.Unfold(h))
                return;
    }

    public void FoldAll()
    {
        if (!FoldingOn)
            return;
        Folds.FoldAll();
        MoveCaretsOutOfFolds();
    }

    public void UnfoldAll() => Folds.Clear();

    private void ToggleFold(int line)
    {
        if (Folds.IsFolded(line))
            Folds.Unfold(line);
        else if (Folds.Fold(line))
            MoveCaretsOutOfFolds();
    }

    /// <summary>A click on a fold toggle in the gutter, or on a "..." box: folds or unfolds, and the caret stays</summary>
    private bool HandleFoldClick(Metrics m, Vector2 mouse)
    {
        if (!FoldingOn)
            return false;

        foreach (var (line, min, max) in FoldBoxes)
        {
            if (mouse.X >= min.X && mouse.X <= max.X && mouse.Y >= min.Y && mouse.Y <= max.Y)
            {
                Folds.Unfold(line);
                return true;
            }
        }

        var gx = m.Origin.X + ImGui.GetScrollX();
        if (mouse.X < gx + GutterWidthNow - FoldWidthNow || mouse.X >= gx + GutterWidthNow)
            return false;
        var row = (int)MathF.Floor((mouse.Y - m.Origin.Y) / m.LineHeight);
        if (row < 0 || row >= RowCount)
            return false;
        var (l, sub) = LineOfRow(row);
        if (sub != 0 || !(Folds.IsFolded(l) || Folds.CanFold(l)))
            return false;
        ToggleFold(l);
        return true;
    }

    /// <summary>The fold toggles in the gutter (drawn with it) and the "..." box after each folded line</summary>
    private void DrawFolds(ImDrawListPtr draw, Metrics m, int first, int last, float gutterRight, float textOffsetY)
    {
        if (!FoldingOn)
            return;

        var doc = State.Document;
        var mouse = ImGui.GetMousePos();
        var gx = m.Origin.X + ImGui.GetScrollX();
        var overGutter = Hovered && mouse.X >= gx && mouse.X < gx + GutterWidthNow;
        var shown = ImGui.GetColorU32(ImGuiCol.TextDisabled);
        var strong = ImGui.GetColorU32(ImGuiCol.Text);
        var size = MathF.Round(ImGui.GetFontSize() * 0.32f);
        var cx = gutterRight - FoldWidthNow * 0.5f;

        for (var l = first; l <= last; l++)
        {
            if (IsHidden(l))
                continue;
            var folded = Folds.IsFolded(l);
            if (!folded && (!overGutter || !Folds.CanFold(l)))
                continue;

            var top = m.Origin.Y + FirstRow(l) * m.LineHeight;
            var cy = top + m.LineHeight * 0.5f;
            var rowHovered = overGutter && mouse.Y >= top && mouse.Y < top + m.LineHeight && mouse.X >= gutterRight - FoldWidthNow;
            var color = folded || rowHovered ? strong : shown;
            if (folded)
                draw.AddTriangleFilled(new Vector2(cx - size * 0.5f, cy - size), new Vector2(cx - size * 0.5f, cy + size), new Vector2(cx + size * 0.6f, cy), color);
            else
                draw.AddTriangleFilled(new Vector2(cx - size, cy - size * 0.5f), new Vector2(cx + size, cy - size * 0.5f), new Vector2(cx, cy + size * 0.6f), color);
        }
    }

    /// <summary>The "..." box after each folded line's text (coloured like the worst marker it hides)</summary>
    private void DrawFoldBoxes(ImDrawListPtr draw, Metrics m, int first, int last, float textOffsetY)
    {
        FoldBoxes.Clear();
        if (!FoldingOn || Hidden == null)
            return;
        var doc = State.Document;
        var label = "...";
        var labelSize = ImGui.CalcTextSize(label);
        var padX = MathF.Round(CodepointWidth(' ') * 0.5f);
        var bg = ImGui.GetColorU32(ImGuiCol.FrameBg);
        var bgHover = ImGui.GetColorU32(ImGuiCol.FrameBgHovered);
        var textColor = ImGui.GetColorU32(ImGuiCol.TextDisabled);
        var rounding = ImGui.GetStyle().FrameRounding;
        var mouse = ImGui.GetMousePos();

        foreach (var h in Folds.Headers)
        {
            if (h < first || h > last || h >= doc.LineCount || IsHidden(h))
                continue;
            var end = Folds.FoldEnd(h);
            if (end <= h)
                continue;

            var sub = RowsIn(h) - 1;
            var rowTop = m.Origin.Y + (FirstRow(h) + sub) * m.LineHeight;
            var x = m.Origin.X + m.TextLeft + MeasureRange(doc.GetLine(h), RowStart(h, sub), doc.GetLineLength(h)) + CodepointWidth(' ');
            var min = new Vector2(x, rowTop + 1f);
            var max = new Vector2(x + labelSize.X + padX * 2, rowTop + m.LineHeight - 1f);
            var hovered = Hovered && mouse.X >= min.X && mouse.X <= max.X && mouse.Y >= min.Y && mouse.Y <= max.Y;
            draw.AddRectFilled(min, max, hovered ? bgHover : bg, rounding);

            // A marker in the hidden lines shows on the box
            CodeMarkerKind? worst = null;
            foreach (var mk in MarkerList)
                if (mk.Line > h && mk.Line <= end && (worst == null || mk.Kind == CodeMarkerKind.Error))
                    worst = mk.Kind;
            if (worst is { } kind)
                draw.AddRect(min, max, MarkerColor(kind), rounding);

            draw.AddText(new Vector2(x + padX, rowTop + textOffsetY), textColor, label);
            FoldBoxes.Add((h, min, max));
            if (hovered)
                ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
    }

    /// <summary>Fold items in the right-click menu, for the line that was right-clicked</summary>
    private void DrawFoldMenuItems()
    {
        if (!FoldingOn)
            return;
        var line = MenuLine >= 0 ? MenuLine : State.Primary.Caret.Line;
        ImGui.Separator();
        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Fold"), "Ctrl+Shift+[", false, Folds.HeaderFor(line) >= 0))
            FoldAt(line);
        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Unfold"), "Ctrl+Shift+]", false, Folds.Count > 0))
            UnfoldAt(line);
        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Fold_All")))
            FoldAll();
        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Unfold_All"), "", false, Folds.Count > 0))
            UnfoldAll();
    }
}
