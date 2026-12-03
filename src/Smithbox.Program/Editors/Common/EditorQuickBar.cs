#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Application;

namespace StudioCore.Editors.Common;

/// <summary>
/// The pieces of a window header in the Map Editor's style: a cog button opening a menu of the window's actions and
/// options, then the search, then a quick action bar of icon buttons for the same actions.
/// Toggle icons are drawn in the normal text colour when on, the viewport filters' off colour when off.
/// </summary>
public static class EditorQuickBar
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
    public static bool ClearSearch(string id, ref string filter, string? tooltip = null)
    {
        if (!Button(Icons.Times, id, tooltip ?? LOC.Get("EDITOR_Search_Clear_TT"), filter.Length > 0))
            return false;

        filter = "";
        return true;
    }

    /// <summary>A checkbox in a cog menu with its tooltip; true when it was changed</summary>
    public static bool Checkbox(string labelKey, string id, ref bool value, string? tooltipKey = null)
    {
        var changed = ImGui.Checkbox($"{LOC.Get(labelKey)}##{id}", ref value);

        if (tooltipKey != null)
            GUI.Tooltip(LOC.Get(tooltipKey));

        return changed;
    }

    /// <summary>
    /// The two alias toggles of a list section's cog menu: show the aliases, and cut them short at the window's edge.
    /// Drawn by <see cref="GUI.DisplaySectionAlias"/>.
    /// </summary>
    public static void AliasToggles(string id, ref bool display, ref bool truncate)
    {
        Checkbox("EDITOR_Alias_Display", $"{id}AliasDisplay", ref display, "EDITOR_Alias_Display_TT");

        AliasTruncateToggle(id, ref truncate, display);
    }

    /// <summary>
    /// The toggle that cuts a section's aliases short at the window's edge, for a section whose cog menu already has its
    /// own toggle for showing them: greyed out while they are hidden
    /// </summary>
    public static void AliasTruncateToggle(string id, ref bool truncate, bool enabled = true)
    {
        ImGui.BeginDisabled(!enabled);
        Checkbox("EDITOR_Alias_Truncate", $"{id}AliasTruncate", ref truncate, "EDITOR_Alias_Truncate_TT");
        ImGui.EndDisabled();
    }

    /// <summary>A menu item with its tooltip; true when it was clicked</summary>
    public static bool MenuItem(string labelKey, string id, string? tooltip = null, bool enabled = true, string shortcut = "")
    {
        var clicked = ImGui.MenuItem($"{LOC.Get(labelKey)}##{id}", shortcut, false, enabled);

        if (tooltip != null && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(tooltip);

        return clicked && enabled;
    }

    /// <summary>
    /// A toggle's tooltip that names its current mode, as <see cref="GUI.DisplayToggleButton"/>'s: the tooltip text
    /// with {0} filled by the on or off mode's text
    /// </summary>
    public static string ModeTooltip(string tooltipKey, bool value, string offKey, string onKey) =>
        LOC.Get(tooltipKey, LOC.Get(value ? onKey : offKey));

    /// <summary>The bordered header frame the cog, search and quick bar sit in</summary>
    public static void BeginHeader(string id) =>
        ImGui.BeginChild($"framedListFilter_{id}", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);

    public static void EndHeader() => ImGui.EndChild();
}
