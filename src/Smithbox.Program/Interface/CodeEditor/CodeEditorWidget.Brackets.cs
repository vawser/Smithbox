using Hexa.NET.ImGui;
using StudioCore.Application;
using System.Numerics;

namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// Bracket matching (CodeBrackets): while the editor is active, the bracket beside the primary caret and its match are
/// boxed (an unmatched one in the error colour). Ctrl+Shift+\ (and the right-click menu) moves the caret to the match.
/// </summary>
public sealed partial class CodeEditorWidget
{
    // The pair as last worked out, for the document revision and caret it was worked out at
    private CodeBracketPair? BracketPair;
    private int BracketRevision = -1;
    private CodePosition BracketCaret = new(-1, -1);

    private CodeBracketPair? CurrentBracketPair()
    {
        // In formatted text a bracket can be part of a hidden tag
        if (Display != null)
            return null;

        var caret = State.Primary.Caret;
        var revision = State.Document.Revision;
        if (revision != BracketRevision || caret != BracketCaret)
        {
            BracketRevision = revision;
            BracketCaret = caret;
            BracketPair = CodeBrackets.Find(State.Document, Highlighter, caret);
        }
        return BracketPair;
    }

    /// <summary>
    /// Moves the caret to the bracket matching the one beside it: past the match when the caret was past its bracket,
    /// else before it, so pressing again comes back
    /// </summary>
    public void GoToMatchingBracket()
    {
        if (CurrentBracketPair() is not { Match: { } match } pair)
            return;
        var caret = State.Primary.Caret;
        var after = pair.Bracket.Column == caret.Column - 1 && pair.Bracket.Line == caret.Line;
        State.SetCursor(new CodePosition(match.Line, after ? match.Column + 1 : match.Column));
        ScrollToCaret = true;
        CaretTime = ImGui.GetTime();
    }

    private void DrawBrackets(ImDrawListPtr draw, Metrics m)
    {
        if (!Active || State.Primary.HasSelection || CurrentBracketPair() is not { } pair)
            return;

        var rounding = MathF.Max(1f, ImGui.GetStyle().FrameRounding * 0.5f);
        void Box(CodePosition p, uint fill, uint outline)
        {
            if (p.Line >= State.Document.LineCount || IsHidden(p.Line))
                return;
            var text = State.Document.GetLine(p.Line);
            if (p.Column >= text.Length)
                return;
            var point = PointOf(p, m.LineHeight);
            var min = new Vector2(m.Origin.X + m.TextLeft + point.X, m.Origin.Y + point.Y);
            var max = new Vector2(min.X + WidthAt(text, p.Column), min.Y + m.LineHeight);
            if (fill != 0)
                draw.AddRectFilled(min, max, fill, rounding);
            draw.AddRect(min, max, outline, rounding);
        }

        if (pair.Match is { } match)
        {
            var fill = ImGui.GetColorU32(ImGuiCol.Text, 0.10f);
            var outline = ImGui.GetColorU32(ImGuiCol.Text, 0.45f);
            Box(pair.Bracket, fill, outline);
            Box(match, fill, outline);
        }
        else
        {
            var c = UI.Current.ImGui_Invalid_Text_Color;
            Box(pair.Bracket, 0, ImGui.GetColorU32(new Vector4(c.X, c.Y, c.Z, c.W * 0.8f)));
        }
    }

    private void DrawBracketMenuItem()
    {
        var enabled = CurrentBracketPair() is { Match: not null };
        if (ImGui.MenuItem(LOC.Get("CODE_Menu_Go_To_Bracket"), "Ctrl+Shift+\\", false, enabled))
            GoToMatchingBracket();
    }
}
