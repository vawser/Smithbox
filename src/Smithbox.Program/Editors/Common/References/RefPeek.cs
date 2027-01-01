using Hexa.NET.ImGui;

namespace StudioCore.Editors.Common;

/// <summary>
/// The details a link's hover card shows under its label, so the target can be read without going there (UI
/// Flexibility Plan.md §1, item 2): an FMG entry's whole text. Param rows show only their name (the label), not
/// their fields. Read from the Text Editor's loaded data each frame the card is shown; nothing for other kinds.
/// </summary>
public static class RefPeek
{
    /// <summary>The most characters of FMG text a card shows</summary>
    private const int MaxText = 600;

    /// <summary>A card's contents: a block of text</summary>
    public sealed record Card(string Text);

    /// <summary>The card for a target, or null when there is nothing to add to its label</summary>
    public static Card For(ProjectEntry project, RefTarget t)
    {
        if (project?.Handler == null || t.IsEmptyValue)
            return null;

        try
        {
            return t.Kind == RefKind.Text ? TextCard(project, t) : null;
        }
        catch (Exception e)
        {
            // Details that can't be read are left out; the label and actions still show
            Smithbox.LogError(typeof(RefPeek), LOC.Get("REF_Peek_Failed", t.Label), e);
            return null;
        }
    }

    /// <summary>Draws a card inside the tooltip that is open</summary>
    public static void Draw(Card card)
    {
        if (card == null)
            return;

        ImGui.Separator();
        ImGui.TextUnformatted(card.Text);
    }

    /// <summary>A card as lines of text, for code views' hover notes</summary>
    public static IEnumerable<string> Lines(Card card)
    {
        if (card != null)
            yield return card.Text;
    }

    private static Card TextCard(ProjectEntry project, RefTarget t)
    {
        var text = RefNames.FindText(project, t.Sub, t.Id)?.Entry?.Text;
        if (string.IsNullOrEmpty(text))
            return null;

        text = text.Replace("\r", "");

        // The label already shows a one-line text up to 60 characters
        if (text.Length <= 60 && !text.Contains('\n'))
            return null;

        if (text.Length > MaxText)
            text = text[..(MaxText - 3)] + "...";

        return new Card(text);
    }
}
