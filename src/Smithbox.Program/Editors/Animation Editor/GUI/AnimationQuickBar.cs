#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.AnimationEditor;

/// <summary>
/// The pieces of the Animation Editor's window headers, as the Map Editor's: a cog button opening a menu of the
/// window's actions and options, then the search, then a quick action bar of icon buttons for the same actions.
/// Toggle icons are drawn in the normal text colour when on, the viewport filters' off colour when off.
/// </summary>
public static class AnimationQuickBar
{
    /// <summary>The cog button; true while its menu is open (then EndPopup is owed)</summary>
    public static bool CogMenu(string popupId)
    {
        if (ImGui.Button($"{Icons.Cogs}##{popupId}Button", DPI.IconButtonSize))
            ImGui.OpenPopup(popupId);

        return ImGui.BeginPopupContextItem(popupId);
    }

    /// <summary>An icon button with its tooltip, also shown while it is disabled</summary>
    public static bool Button(string icon, string id, string tooltip, bool enabled = true)
    {
        ImGui.BeginDisabled(!enabled);
        var pressed = ImGui.Button($"{icon}##{id}", DPI.IconButtonSize);
        ImGui.EndDisabled();

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(tooltip);

        return pressed && enabled;
    }

    /// <summary>An on/off icon: flips the value when clicked; true when it was</summary>
    public static bool Toggle(string icon, string id, ref bool value, string tooltip, bool enabled = true)
    {
        ImGui.PushStyleColor(ImGuiCol.Text, value
            ? UI.Current.ImGui_Default_Text_Color
            : UI.Current.ImGui_Viewport_Filter_OFF_Text_Color);

        var pressed = Button(icon, id, tooltip, enabled);

        ImGui.PopStyleColor();

        if (pressed)
            value = !value;

        return pressed;
    }

    /// <summary>
    /// The button that clears a search, always drawn (disabled while it is empty) so the buttons after it don't shift
    /// as you type
    /// </summary>
    public static void ClearSearch(string id, ref string filter)
    {
        if (Button(Icons.Times, id, LOC.Get("ANIM_Search_Clear_TT"), filter.Length > 0))
            filter = "";
    }

    /// <summary>A checkbox in a cog menu with its tooltip</summary>
    public static void Checkbox(string labelKey, string id, ref bool value, string? tooltipKey = null)
    {
        ImGui.Checkbox($"{LOC.Get(labelKey)}##{id}", ref value);

        if (tooltipKey != null)
            GUI.Tooltip(LOC.Get(tooltipKey));
    }

    /// <summary>The bordered header frame the cog, search and quick bar sit in</summary>
    public static void BeginHeader(string id) =>
        ImGui.BeginChild($"framedListFilter_{id}", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);

    public static void EndHeader() => ImGui.EndChild();
}
