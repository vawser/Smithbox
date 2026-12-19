using Hexa.NET.ImGui;
using StudioCore.Application;
using System.Numerics;

namespace StudioCore.Interface.CodeEditor;

/// <summary>
/// The hover tooltip: when the mouse rests on a word, <see cref="HoverDoc"/> is asked what it is, and the answer is drawn
/// (with the messages of any marker under the mouse below it).
/// </summary>
public sealed partial class CodeEditorWidget
{
    /// <summary>
    /// What the tooltip shows for a word the mouse rests on (a name, or a whole string token, quotes included: never a
    /// number or comment), or null for none.
    /// Called once when the mouse settles on a word and again only when it moves to another, so it may do a lookup.
    /// </summary>
    public Func<CodeWordHit, CodeHoverDoc> HoverDoc { get; set; }

    /// <summary>Numbers are asked about too (off by default): for languages whose numbers refer to things, such as IDs.</summary>
    public bool HoverNumbers { get; set; }

    /// <summary>Seconds the mouse must rest on a word before its tooltip shows.</summary>
    private const double HoverDelay = 0.35;

    private CodeWordHit? HoverWord;
    private double HoverSince;
    private CodeHoverDoc HoverResult;
    private bool HoverAsked;

    /// <summary>
    /// The doc for the word under the mouse, once the mouse has rested on it for <see cref="HoverDelay"/>; null otherwise.
    /// </summary>
    private CodeHoverDoc UpdateHover(Metrics m)
    {
        // Not while selecting with the mouse or over the open completion list
        if (HoverDoc == null || !CFG.Current.Interface.Interface_CodeEditor_HoverDocs
            || ImGui.IsMouseDown(ImGuiMouseButton.Left) || CompletionHovered)
            return ClearHover();

        var word = WordAt(m, ImGui.GetMousePos());
        if (word is not { } w || w.Kind == CodeTokenKind.Comment || w.Kind == CodeTokenKind.Number && !HoverNumbers
            || (!w.IsWord && w.Kind != CodeTokenKind.String))
            return ClearHover();

        if (HoverWord is not { } last || last.Start != w.Start || last.End != w.End || last.Text != w.Text)
        {
            HoverWord = w;
            HoverSince = ImGui.GetTime();
            HoverAsked = false;
            HoverResult = null;
            return null;
        }
        if (ImGui.GetTime() - HoverSince < HoverDelay)
            return null;
        if (!HoverAsked)
        {
            HoverAsked = true;
            try
            {
                HoverResult = HoverDoc(w);
            }
            catch (Exception e)
            {
                // A lookup that fails shows nothing rather than breaking the editor
                HoverResult = null;
                Smithbox.LogError(this, LOC.Get("CODE_Hover_Failed", w.Text), e);
            }
        }
        return HoverResult;
    }

    private CodeHoverDoc ClearHover()
    {
        HoverWord = null;
        HoverResult = null;
        HoverAsked = false;
        return null;
    }

    /// <summary>
    /// One tooltip holding the hovered word's doc (if any) and the messages of the markers under the mouse (if any).
    /// </summary>
    private void DrawHoverTooltip(Metrics m, float gutterWidth)
    {
        var doc = UpdateHover(m);
        var messages = MarkerMessages(m, gutterWidth);
        if (doc == null && messages == null)
            return;

        // Not SetTooltip: that formats its text like printf, and the text may hold a %
        ImGui.BeginTooltip();
        ImGui.PushTextWrapPos(ImGui.GetFontSize() * 35f);
        if (doc != null)
            DrawDoc(doc);
        if (messages != null)
        {
            if (doc != null)
                ImGui.Separator();
            foreach (var msg in messages)
                ImGui.TextUnformatted(msg);
        }
        ImGui.PopTextWrapPos();
        ImGui.EndTooltip();
    }

    private static void DrawDoc(CodeHoverDoc doc)
    {
        var ui = UI.Current;
        if (!string.IsNullOrEmpty(doc.Signature))
        {
            ImGui.PushStyleColor(ImGuiCol.Text, ImGui.GetColorU32(ui.ImGui_Code_Function));
            ImGui.TextUnformatted(doc.Signature);
            ImGui.PopStyleColor();
        }

        if (!string.IsNullOrWhiteSpace(doc.Description))
        {
            ImGui.Separator();
            var first = true;
            foreach (var para in doc.Description.Replace("\r\n", "\n").Split("\n\n"))
            {
                if (!first)
                    ImGui.Spacing();
                ImGui.TextUnformatted(para.Trim());
                first = false;
            }
        }

        if (doc.Params.Count > 0)
        {
            ImGui.Spacing();
            Faint(LOC.Get("CODE_Hover_Parameters"));
            var indent = ImGui.GetFontSize() * 0.75f;
            ImGui.Indent(indent);
            foreach (var p in doc.Params)
                DrawParam(p, ui);
            ImGui.Unindent(indent);
        }

        if (!string.IsNullOrEmpty(doc.Returns))
        {
            ImGui.Spacing();
            ImGui.TextUnformatted(LOC.Get("CODE_Hover_Returns", doc.Returns));
        }

        if (doc.Notes.Count > 0 || doc.Unverified)
        {
            ImGui.Spacing();
            foreach (var note in doc.Notes)
                Faint(note);
            if (doc.Unverified)
                Faint(LOC.Get("CODE_Hover_Unverified"));
        }
    }

    /// <summary>TextDisabled without its printf formatting (the text may hold a %)</summary>
    private static void Faint(string text)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, ImGui.GetColorU32(ImGuiCol.TextDisabled));
        ImGui.TextUnformatted(text);
        ImGui.PopStyleColor();
    }

    private static void DrawParam(CodeHoverParam p, UI ui)
    {
        // name  [format, optional]
        ImGui.PushStyleColor(ImGuiCol.Text, ImGui.GetColorU32(ui.ImGui_Code_Constant));
        ImGui.TextUnformatted(p.Name);
        ImGui.PopStyleColor();

        var tag = p.Format;
        if (p.Optional)
            tag = string.IsNullOrEmpty(tag) ? LOC.Get("CODE_Hover_Optional") : $"{tag}, {LOC.Get("CODE_Hover_Optional")}";
        if (!string.IsNullOrEmpty(tag))
        {
            ImGui.SameLine();
            Faint(tag);
        }
        if (!string.IsNullOrWhiteSpace(p.Description))
        {
            ImGui.Indent(ImGui.GetFontSize() * 0.75f);
            ImGui.TextUnformatted(p.Description);
            ImGui.Unindent(ImGui.GetFontSize() * 0.75f);
        }
    }
}
