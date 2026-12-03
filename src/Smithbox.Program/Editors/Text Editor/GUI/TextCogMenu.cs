using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System;

namespace StudioCore.Editors.TextEditor;

/// <summary>
/// Pieces shared by the Text Editor panels' cog menus and quick action bars (laid out as in the Param Editor:
/// actions in the quick action bar and at the top of the cog menu, toggles only in the cog menu)
/// </summary>
public static class TextCogMenu
{
    /// <summary>
    /// The cog button; returns true while its popup is open (end it with ImGui.EndPopup)
    /// </summary>
    public static bool Begin(string popupId)
    {
        if (ImGui.Button($"{Icons.Cogs}##{popupId}_button", DPI.IconButtonSize))
        {
            ImGui.OpenPopup(popupId);
        }
        GUI.Tooltip(LOC.Get("TEXT_CogMenu_TT"));

        return ImGui.BeginPopupContextItem(popupId);
    }

    /// <summary>
    /// Switches a panel's search between a single search term (modified, added, deleted) and empty
    /// </summary>
    public static void ToggleSearchTerm(ref string filter, string term)
    {
        filter = string.Equals(filter?.Trim(), term, StringComparison.OrdinalIgnoreCase) ? "" : term;
    }

    /// <summary>
    /// The Filter by Modified quick action button
    /// </summary>
    public static void FilterModifiedButton(string id, ref string filter)
    {
        if (ImGui.Button($"{Icons.Filter}##{id}_filterModified", DPI.IconButtonSize))
        {
            ToggleSearchTerm(ref filter, EditorFilters.ModifiedTerm);
        }
        GUI.Tooltip(LOC.Get("TEXT_CogMenu_Filter_Modified_TT"));
    }

    /// <summary>
    /// The Filter by Modified cog menu item
    /// </summary>
    public static void FilterModifiedItem(ref string filter)
    {
        if (ImGui.MenuItem($"{LOC.Get("TEXT_CogMenu_Filter_Modified")}##filterModifiedAction"))
        {
            ToggleSearchTerm(ref filter, EditorFilters.ModifiedTerm);
        }
        GUI.Tooltip(LOC.Get("TEXT_CogMenu_Filter_Modified_TT"));
    }

    /// <summary>
    /// The Name Display submenu: Internal or Community, a pick-one pair as in the Param Editor
    /// </summary>
    public static void NameDisplayMenu(ref bool communityNames)
    {
        if (ImGui.BeginMenu($"{LOC.Get("TEXT_CogMenu_Name_Display")}##nameDisplayMenu"))
        {
            var internalNaming = !communityNames;
            var communityNaming = communityNames;

            ImGui.Checkbox($"{LOC.Get("TEXT_CogMenu_Name_Display_Internal")}##internalToggle", ref internalNaming);
            if (ImGui.IsItemDeactivatedAfterEdit())
            {
                communityNames = false;
            }
            GUI.Tooltip(LOC.Get("TEXT_CogMenu_Name_Display_Internal_TT"));

            ImGui.Checkbox($"{LOC.Get("TEXT_CogMenu_Name_Display_Community")}##communityToggle", ref communityNaming);
            if (ImGui.IsItemDeactivatedAfterEdit())
            {
                communityNames = true;
            }
            GUI.Tooltip(LOC.Get("TEXT_CogMenu_Name_Display_Community_TT"));

            ImGui.EndMenu();
        }
    }
}
