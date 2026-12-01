using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Editors.HavokEditor;
using StudioCore.Utilities;

namespace StudioCore.Editors.MapEditor;

public class MapPropertyView
{
    private MapEditorView View;
    private ProjectEntry Project;

    public MapMsbPropertyView MsbPropertyView;

    public string MapPropFilter = "";
    public bool ExactMapPropFilter = false;

    public MapPropertyView(MapEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;

        MsbPropertyView = new(view, project);
    }

    public void Display()
    {
        DisplayCommonHeader();

        // A collision part's collision file and a navmesh entry's navmesh file are edited in the Havok Editor
        // (the header's link button)
        MsbPropertyView.Display();
    }

    public void DisplayCommonHeader()
    {
        ImGui.BeginChild($"framedList_MapProperties", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);

        MapPropertyGearMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar("MapPropSearch", ref MapPropFilter, ref ExactMapPropFilter);

        ImGui.SameLine();

        MapPropertyQuickActions();

        ImGui.EndChild();
    }

    private void MapPropertyGearMenu()
    {
        if (ImGui.Button($"{Icons.Cogs}", DPI.IconButtonSize))
        {
            ImGui.OpenPopup("mapPropertyGearMenu");
        }

        if (ImGui.BeginPopupContextItem($@"mapPropertyGearMenu"))
        {
            // Go to in List
            var target = GetGoToTarget();

            ImGui.BeginDisabled(target == null);
            if (ImGui.MenuItem($"{LOC.Get("MAP_Properties_GearMenu_Go_to_in_List")}##gotoAction"))
            {
                View.MapContentView.RevealEntity(target);
            }
            GUI.Tooltip(LOC.Get("MAP_Properties_GearMenu_Go_to_in_List_TT"));

            // Frame
            if (ImGui.MenuItem($"{LOC.Get("MAP_Properties_GearMenu_Frame")}##frameAction"))
            {
                View.FrameAction.ApplyViewportFrame();
            }
            GUI.Tooltip(LOC.Get("MAP_Properties_GearMenu_Frame_TT"));

            ImGui.EndDisabled();

            // Show/Hide
            if (target != null && target.EditorVisible)
            {
                if (ImGui.MenuItem($"{LOC.Get("MAP_Properties_GearMenu_Hide")}##hideAction"))
                {
                    View.EditorVisibilityAction.ApplyEditorVisibilityChange(
                        EditorVisibilityType.Selected, EditorVisibilityState.Disable);
                }
                GUI.Tooltip(LOC.Get("MAP_Properties_GearMenu_Hide_TT"));
            }
            else if(target != null && !target.EditorVisible)
            {
                if (ImGui.MenuItem($"{LOC.Get("MAP_Properties_GearMenu_Show")}##showAction"))
                {
                    View.EditorVisibilityAction.ApplyEditorVisibilityChange(
                        EditorVisibilityType.Selected, EditorVisibilityState.Enable);
                }
                GUI.Tooltip(LOC.Get("MAP_Properties_GearMenu_Show_TT"));
            }

            ImGui.Separator();

            // Name Display
            if(ImGui.BeginMenu($"{LOC.Get("MAP_Properties_GearMenu_Name_Display")}##nameDisplayMenu"))
            {
                var internalNaming = CFG.Current.MapEditor.MapEditor_Properties_Enable_Commmunity_Names == false;
                var communityNaming = CFG.Current.MapEditor.MapEditor_Properties_Enable_Commmunity_Names == true;

                // Internal
                ImGui.Checkbox($"{LOC.Get("MAP_Properties_GearMenu_Name_Display_Internal")}##internalToggle", ref internalNaming);
                if(ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.MapEditor.MapEditor_Properties_Enable_Commmunity_Names = false;
                }
                GUI.Tooltip(LOC.Get("MAP_Properties_Toggle_Community_Names_Internal"));

                // Community
                ImGui.Checkbox($"{LOC.Get("MAP_Properties_GearMenu_Name_Display_Community")}##communityToggle", ref communityNaming);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.MapEditor.MapEditor_Properties_Enable_Commmunity_Names = true;
                }
                GUI.Tooltip(LOC.Get("MAP_Properties_Toggle_Community_Names_Community"));

                ImGui.EndMenu();
            }

            // Properties List
            if (ImGui.BeginMenu($"{LOC.Get("MAP_Properties_GearMenu_Properties_List")}##propertiesListMenu"))
            {
                // Display Unknown Properties
                ImGui.Checkbox($"{LOC.Get("MAP_Properties_GearMenu_Display_Unknown_Properties")}##displayUnknownPropertiesToggle", ref CFG.Current.MapEditor.MapEditor_Properties_Display_Unknown_Properties);
                GUI.Tooltip(LOC.Get("MAP_Properties_GearMenu_Display_Unknown_Properties_TT"));

                // Display Padding Properties
                ImGui.Checkbox($"{LOC.Get("MAP_Properties_GearMenu_Display_Padding_Properties")}##displayPaddingPropertiesToggle", ref CFG.Current.MapEditor.MapEditor_Field_List_Display_Padding);
                GUI.Tooltip(LOC.Get("MAP_Properties_GearMenu_Display_Padding_Properties_TT"));

                ImGui.EndMenu();
            }

            ImGui.EndPopup();
        }
    }

    private void MapPropertyQuickActions()
    {
        // Go to in List
        var target = GetGoToTarget();

        ImGui.BeginDisabled(target == null);
        if (ImGui.Button($"{Icons.AngleDoubleLeft}##gotoAction", DPI.IconButtonSize))
        {
            View.MapContentView.RevealEntity(target);
        }
        GUI.Tooltip(LOC.Get("MAP_Properties_GearMenu_Go_to_in_List_TT"));

        ImGui.SameLine();

        // Frame
        if (ImGui.Button($"{Icons.ObjectGroup}##frameAction", DPI.IconButtonSize))
        {
            View.FrameAction.ApplyViewportFrame();
        }
        GUI.Tooltip(LOC.Get("MAP_Properties_GearMenu_Frame_TT"));

        ImGui.EndDisabled();

        ImGui.SameLine();

        // Show/Hide
        if (target != null && target.EditorVisible)
        {
            if (ImGui.Button($"{Icons.EyeSlash}##hideAction", DPI.IconButtonSize))
            {
                View.EditorVisibilityAction.ApplyEditorVisibilityChange(
                    EditorVisibilityType.Selected, EditorVisibilityState.Disable);
            }
            GUI.Tooltip(LOC.Get("MAP_Properties_GearMenu_Hide_TT"));
        }
        else if(target != null && !target.EditorVisible)
        {
            if (ImGui.Button($"{Icons.Eye}##showAction", DPI.IconButtonSize))
            {
                View.EditorVisibilityAction.ApplyEditorVisibilityChange(
                    EditorVisibilityType.Selected, EditorVisibilityState.Enable);
            }
            GUI.Tooltip(LOC.Get("MAP_Properties_GearMenu_Show_TT"));
        }
    }

    /// <summary>
    /// The first selected entity that belongs to a loaded map, as the selection orders it
    /// </summary>
    private Entity GetGoToTarget()
    {
        if (!View.Universe.HasProcessedMapLoad)
            return null;

        foreach (var ent in View.ViewportSelection.GetFilteredSelection<Entity>())
        {
            if (ent.Container is MapContainer { LoadState: MapListType.Loaded })
                return ent;
        }

        return null;
    }
}
