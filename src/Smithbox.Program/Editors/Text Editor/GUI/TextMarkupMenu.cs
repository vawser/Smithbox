using Hexa.NET.ImGui;
using StudioCore.Application;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace StudioCore.Editors.TextEditor;

/// <summary>
/// The formatting part of a text box's right-click menu: applies the game's own tags (TextMarkup) to the selected text,
/// and switches between raw and formatted display. Only what the game supports is shown.
/// </summary>
public static class TextMarkupMenu
{
    private static readonly List<Vector3> RecentColors = new();
    private const int MaxRecentColors = 8;

    private static Vector3 PickedColor = new(0.8f, 0.7f, 0.4f);
    private static int PickedSize = 24;

    /// <summary>
    /// Draws the items into an open popup. <paramref name="apply"/> receives the changed text and its new selection.
    /// </summary>
    public static void Draw(TextMarkup markup, string text, int start, int end, Action<TextMarkup.Result> apply)
    {
        var hasSelection = start != end;

        ColorMenu(markup, text, start, end, hasSelection, apply);

        if (markup.Supports(TextFormatKind.Size))
            SizeMenu(markup, text, start, end, hasSelection, apply);

        ToggleItem(TextFormatKind.Bold, "TEXT_Markup_Menu_Bold");
        ToggleItem(TextFormatKind.Italic, "TEXT_Markup_Menu_Italic");
        ToggleItem(TextFormatKind.Underline, "TEXT_Markup_Menu_Underline");

        if (markup.Supports(TextFormatKind.Align) && ImGui.BeginMenu($"{LOC.Get("TEXT_Markup_Menu_Align")}##markupAlign", hasSelection))
        {
            AlignItem("left", "TEXT_Markup_Menu_Align_Left");
            AlignItem("center", "TEXT_Markup_Menu_Align_Center");
            AlignItem("right", "TEXT_Markup_Menu_Align_Right");
            ImGui.EndMenu();
        }

        if (ImGui.MenuItem($"{LOC.Get("TEXT_Markup_Menu_Clear")}##markupClear", "", false, hasSelection))
            apply(markup.Clear(text, start, end));

        ImGui.Separator();

        ImGui.MenuItem($"{LOC.Get("TEXT_CogMenu_Show_Raw_Text")}##markupRaw", "",
            ref CFG.Current.TextEditor.TextEditor_Contents_Show_Raw_Text);
        GUI.Tooltip(LOC.Get("TEXT_CogMenu_Show_Raw_Text_TT"));

        void ToggleItem(TextFormatKind kind, string key)
        {
            if (!markup.Supports(kind))
                return;

            var applied = hasSelection && markup.IsApplied(text, start, end, kind);

            if (ImGui.MenuItem($"{LOC.Get(key)}##markup{kind}", "", applied, hasSelection))
                apply(markup.Apply(text, start, end, kind));

            if (kind != TextFormatKind.Underline)
                GUI.Tooltip(LOC.Get("TEXT_Markup_Menu_Font_Style_TT"));
        }

        void AlignItem(string value, string key)
        {
            if (ImGui.MenuItem($"{LOC.Get(key)}##markupAlign{value}"))
                apply(markup.Apply(text, start, end, TextFormatKind.Align, value));
        }
    }

    private static void ColorMenu(TextMarkup markup, string text, int start, int end, bool hasSelection,
        Action<TextMarkup.Result> apply)
    {
        if (!ImGui.BeginMenu($"{LOC.Get("TEXT_Markup_Menu_Color")}##markupColor", hasSelection))
            return;

        // Starts on the colour the text has now
        if (ImGui.IsWindowAppearing() && markup.GetColor(text, start, end) is { } current)
            PickedColor = new Vector3((current >> 16) & 0xFF, (current >> 8) & 0xFF, current & 0xFF) / 255f;

        ImGui.SetNextItemWidth(220f * DPI.UIScale());
        ImGui.ColorPicker3("##markupColorPicker", ref PickedColor, ImGuiColorEditFlags.NoSidePreview | ImGuiColorEditFlags.DisplayHex);

        for (var i = 0; i < RecentColors.Count; i++)
        {
            if (i > 0)
                ImGui.SameLine();

            var color = RecentColors[i];

            if (ImGui.ColorButton($"##markupRecent{i}", new Vector4(color, 1f)))
                PickedColor = color;
        }

        if (ImGui.Button($"{LOC.Get("TEXT_Markup_Menu_Apply")}##markupColorApply"))
        {
            RecentColors.Remove(PickedColor);
            RecentColors.Insert(0, PickedColor);

            if (RecentColors.Count > MaxRecentColors)
                RecentColors.RemoveAt(MaxRecentColors);

            apply(markup.Apply(text, start, end, TextFormatKind.Color, ToHex(PickedColor)));
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndMenu();
    }

    private static void SizeMenu(TextMarkup markup, string text, int start, int end, bool hasSelection,
        Action<TextMarkup.Result> apply)
    {
        if (!ImGui.BeginMenu($"{LOC.Get("TEXT_Markup_Menu_Size")}##markupSize", hasSelection))
            return;

        ImGui.SetNextItemWidth(120f * DPI.UIScale());

        if (ImGui.InputInt("##markupSizeInput", ref PickedSize))
            PickedSize = Math.Clamp(PickedSize, 1, 200);

        ImGui.SameLine();

        if (ImGui.Button($"{LOC.Get("TEXT_Markup_Menu_Apply")}##markupSizeApply"))
        {
            apply(markup.Apply(text, start, end, TextFormatKind.Size, PickedSize.ToString()));
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndMenu();
    }

    private static string ToHex(Vector3 color)
    {
        static int Channel(float v) => (int)MathF.Round(Math.Clamp(v, 0f, 1f) * 255f);

        return $"{Channel(color.X):X2}{Channel(color.Y):X2}{Channel(color.Z):X2}";
    }
}
