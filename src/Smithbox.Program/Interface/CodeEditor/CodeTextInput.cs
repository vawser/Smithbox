using Hexa.NET.ImGui;
using System.Numerics;

namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// Options for <see cref="CodeTextInput.Draw"/>. Read each frame, so they can change between frames.
/// </summary>
public readonly record struct CodeTextOptions
{
    public CodeTextOptions() { }

    /// <summary>
    /// Highlighting (null: plain text).
    /// </summary>
    public CodeLanguage Language { get; init; }

    /// <summary>
    /// Select, copy and find only.
    /// </summary>
    public bool ReadOnly { get; init; }

    public bool LineNumbers { get; init; } = true;

    public bool WordWrap { get; init; }

    /// <summary>
    /// Looks like ImGui's text boxes (input background, frame padding) rather than a bordered panel.
    /// </summary>
    public bool InputStyle { get; init; } = true;
}

/// <summary>
/// A code editor (CodeEditorWidget) bound to a string, used like ImGui's InputTextMultiline: pass the text each frame;
/// when it is edited, the new text is handed back through <c>ref</c> and Draw returns true. <see cref="Deactivated"/>
/// is true on the frame the box is left after an edit, for callers that apply on leaving (as GUI.InputCommitted does
/// for an InputText).
///
/// Boxes are kept by ImGui ID (the id within the current ID stack), so the same id in two windows is two boxes. While a
/// box isn't in use, a changed text (another item selected, an outside edit) is adopted and its undo starts again.
/// Unlike ImGui's box it has no buffer limit and draws only the visible lines, so very long text (a CSV export, a
/// report) stays fast. Escape puts back the text from when the box was entered, as in ImGui's box; Tab leaves it.
/// </summary>
public static class CodeTextInput
{
    private sealed class Box
    {
        public CodeEditorWidget Widget;
        public string Text;          // the text the box was last filled with or handed back
        public int Revision = -1;    // the document revision that text matches
        public bool Deactivated;
    }

    private static readonly Dictionary<uint, Box> Boxes = new();

    /// <summary>
    /// Draws the box at <paramref name="size"/> (as for BeginChild: 0 or less fills the space available). Returns true
    /// when the text was edited this frame (the new text is then in <paramref name="text"/>).
    /// </summary>
    public static bool Draw(string id, ref string text, Vector2 size, CodeTextOptions? options = null)
    {
        var box = GetBox(id, options ?? new CodeTextOptions());
        var incoming = text ?? "";
        var widget = box.Widget;

        // Adopt a changed text while the box isn't in use. Same instance as last frame: no comparison needed.
        if (!widget.IsActive && !ReferenceEquals(incoming, box.Text) && incoming != box.Text)
        {
            widget.SetText(incoming);
            box.Text = incoming;
            box.Revision = widget.State.Document.Revision;
        }

        widget.Draw(id, size);
        box.Deactivated = widget.Committed;

        // Only join the text when the document changed
        var revision = widget.State.Document.Revision;
        if (revision == box.Revision)
            return false;

        box.Revision = revision;
        var value = widget.GetText();
        box.Text = value;
        if (value == incoming)
            return false;

        text = value;
        return true;
    }

    /// <summary>
    /// True on the frame the box drawn with this id was left after its text changed (call right after Draw).
    /// </summary>
    public static bool Deactivated(string id) =>
        Boxes.TryGetValue(ImGui.GetID(id), out var box) && box.Deactivated;

    private static Box GetBox(string id, CodeTextOptions options)
    {
        var key = ImGui.GetID(id);
        if (!Boxes.TryGetValue(key, out var box))
        {
            box = new Box
            {
                Widget = new CodeEditorWidget(options.Language)
                {
                    TabTypesTab = false,
                    EscapeReverts = true,
                },
            };
            Boxes[key] = box;
        }

        var widget = box.Widget;
        if (widget.Language != options.Language)
            widget.Language = options.Language;
        widget.ReadOnly = options.ReadOnly;
        widget.ShowLineNumbers = options.LineNumbers;
        widget.WordWrap = options.WordWrap;
        widget.InputStyle = options.InputStyle;
        widget.ScrollPastEnd = false;
        return box;
    }
}
