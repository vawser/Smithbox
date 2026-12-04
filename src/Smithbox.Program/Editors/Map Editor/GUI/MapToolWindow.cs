using Hexa.NET.ImGui;
using StudioCore.Editors.Viewport;
using StudioCore.Keybinds;

namespace StudioCore.Editors.MapEditor;

public class MapToolWindow
{
    private MapEditorView View;
    private ProjectEntry Project;

    public PropertiesActionTool PropertiesActionTool;
    public SelectActionTool SelectActionTool;
    public MapDataTransferTool DataTransferTool;

    private ToolSections Sections = new();

    public MapToolWindow(MapEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;

        PropertiesActionTool = new(view, project);
        SelectActionTool = new(view, project);
        DataTransferTool = new(view, project);
    }

    public void DisplayDropdown()
    {
        if (View.Editor.Project.Descriptor.ProjectType is ProjectType.AC6)
        {
            if (ImGui.BeginMenu("Tools"))
            {
                if (View.Editor.Project.Descriptor.ProjectType is ProjectType.AC6)
                {
                    View.EntityRenameAction.OnToolMenu();
                }

                ImGui.EndMenu();
            }
        }
    }

    public void Display()
    {
        // The action popups are drawn by MapEditorView every frame, so they also open with this window hidden

        Sections.Begin();

        //*****************************
        // General
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_General"));

        if (ToolSections.Header($"{LOC.Get("MAP_Ruler_Header")}##rulerToolHeader"))
        {
            View.RulerTool.OnToolWindow();
        }

        View.HistoryTool.OnToolWindow();

        ActionSection("MAP_ToolWindow_Viewport_Filters", "mapViewportFiltersSection", View.ViewportFiltersAction.OnToolWindow);

        ActionSection("MAP_ToolWindow_Low_Detail", "mapLowDetailSection", View.LowDetailVisibilityAction.OnToolWindow);

        ActionSection("MAP_ToolWindow_Editor_Visibility", "mapEditorVisibilitySection", View.EditorVisibilityAction.OnToolWindow);

        ActionSection("MAP_DisplayGroups_Header", "mapDisplayGroupsSection", View.DisplayGroupTool.OnToolWindow);

        ActionSection(View.SessionPreviewTool.CanUse, "MAP_ToolWindow_Session_Preview", "mapSessionPreviewSection", View.SessionPreviewTool.OnToolWindow);

        //*****************************
        // Search & Edit
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Search"));

        // Each draws its own header and section
        View.LocalSearchTool.OnToolWindow();

        View.GlobalSearchTool.OnToolWindow();

        View.MassEditTool.OnToolWindow();

        //*****************************
        // Authoring
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Authoring"));

        if (View.CollisionEditorTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MAP_CollisionEditor_Header")}##collisionEditorHeader"))
            {
                View.CollisionEditorTool.OnToolWindow();
            }
        }

        if (View.NavigationTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MAP_Navigation_Header")}##navigationToolHeader"))
            {
                View.NavigationTool.OnToolWindow();
            }
        }

        if (View.LightShellTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MAP_LightShell_Header")}##lightShellToolHeader"))
            {
                View.LightShellTool.OnToolWindow();
            }
        }

        if (View.DestructionGenerationTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MAP_DestructableAssets_Header")}##destructableAssetsHeader"))
            {
                View.DestructionGenerationTool.OnToolWindow();
            }
        }

        if (View.Project.Descriptor.ProjectType is ProjectType.SDT)
        {
            if (ToolSections.Header($"{LOC.Get("MAP_WallEditor_Header")}##wallEditorHeader"))
            {
                View.WallPaintTool.OnToolWindow();
            }
        }

        if (View.EdgeEditorTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MAP_EdgeEditor_Header")}##edgeEditorHeader"))
            {
                View.EdgeEditorTool.OnToolWindow();
            }
        }

        if (View.MfrEditorTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MAP_MfrEditor_Header")}##mfrEditorHeader"))
            {
                View.MfrEditorTool.OnToolWindow();
            }
        }

        if (View.EntryFileListTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MAP_EntryFileLists_Header")}##entryFileListsHeader"))
            {
                View.EntryFileListTool.OnToolWindow();
            }
        }

        if (ToolSections.Header($"{LOC.Get("MAP_LoadLists_Header")}##loadListsHeader"))
        {
            View.LoadListTool.OnToolWindow();
        }

        if (View.PartsTokenIdListTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MAP_PartTokenLists_Header")}##partTokenListsHeader"))
            {
                View.PartsTokenIdListTool.OnToolWindow();
            }
        }

        if (View.AiThreadInfoTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MAP_AiThreadInfo_Header")}##aiThreadInfoHeader"))
            {
                View.AiThreadInfoTool.OnToolWindow();
            }
        }

        if (View.VariantTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MODEL_VariantTool_Header")}##mapVariantToolHeader"))
            {
                View.VariantTool.OnToolWindow();
            }
        }

        ActionSection(View.ConnectionsTool.CanUse(), "MAP_Connections_Header", "mapConnectionsSection", View.ConnectionsTool.OnToolWindow);

        ActionSection("MAP_ToolWindow_Property_Actions", "mapPropertyActionsSection", PropertiesActionTool.Display);

        //*****************************
        // Creation
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Creation"));

        ActionSection("MAP_ToolWindow_Create", "mapCreateSection", View.CreateAction.OnToolWindow);
        ActionSection("MAP_ToolWindow_Duplicate", "mapDuplicateSection", View.DuplicateAction.OnToolWindow);
        ActionSection("MAP_ToolWindow_Duplicate_To_Map", "mapDuplicateToMapSection", View.DuplicateToMapAction.OnToolWindow);
        ActionSection("MAP_ToolWindow_Replicate", "mapReplicateSection", View.ReplicateAction.OnToolWindow);

        if (ToolSections.Header($"{LOC.Get("MAP_Prefabs_Header")}##prefabsToolHeader"))
        {
            View.PrefabTool.OnToolWindow();
        }

        //*****************************
        // Transform
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Transform"));

        ActionSection("MAP_ToolWindow_Translate", "mapTranslateSection", View.TranslateAction.OnToolWindow);
        ActionSection("MAP_ToolWindow_Rotate", "mapRotateSection", View.RotateAction.OnToolWindow);
        ActionSection("MAP_ToolWindow_Pull_To_Camera", "mapPullToCameraSection", View.PullToCameraAction.OnToolWindow);
        ActionSection("MAP_ToolWindow_Snap_To_Floor", "mapSnapToFloorSection", View.SnapToFloorAction.OnToolWindow);
        ActionSection("MAP_ToolWindow_Scramble", "mapScrambleSection", View.ScrambleAction.OnToolWindow);
        ActionSection("MAP_ToolWindow_Reset_Transform", "mapResetTransformSection", PropertiesActionTool.DisplayResetTransform);

        //*****************************
        // Selection
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Selection"));

        ActionSection("MAP_ToolWindow_Selection", "mapSelectionSection", SelectActionTool.Display);

        // Draws its own header and section
        View.SelectionGroupsTool.OnToolWindow();

        //*****************************
        // Preview
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Preview"));

        if (ToolSections.Header($"{LOC.Get("MAP_AnimationBrowser_Header")}##animationBrowserHeader"))
        {
            View.MapAnimationTool.OnToolWindow();
        }

        if (ToolSections.Header($"{LOC.Get("MAP_ModelBrowser_Header")}##modelBrowserHeader"))
        {
            View.ModelBrowserTool.OnToolWindow();
        }

        if (View.FirstPersonTool.CanUse())
        {
            if (ToolSections.Header($"{LOC.Get("MAP_FirstPerson_Header")}##firstPersonToolHeader"))
            {
                View.FirstPersonTool.OnToolWindow();
            }
        }

        // A viewport overlay, so it is listed with the previews rather than the checks
        if (ToolSections.Header($"{LOC.Get("MAP_AI_Visualization_Header")}##aiVisToolHeader"))
        {
            View.EnemyAIVisualizationTool.OnToolWindow();
        }

        //*****************************
        // Data
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        // Draws its own header and section
        View.MapExtractionTool.OnToolWindow();

        // Draws its own header and section
        if (View.PartTransferTool.CanUse())
        {
            View.PartTransferTool.OnToolWindow();
        }

        // Draws its own header and section
        if (View.TextureTransferTool.CanUse())
        {
            View.TextureTransferTool.OnToolWindow();
        }

        // Draws its own header and section
        if (View.MapPortTool.CanUse())
        {
            View.MapPortTool.OnToolWindow();
        }

        //*****************************
        // Validation
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Validation"));

        // Save Check does this now
        //ActionSection("MAP_ToolWindow_Msb_Validation", "mapMsbValidationSection", View.MapValidatorTool.OnToolWindow);

        ActionSection("MAP_ToolWindow_Vanilla_Compare", "mapVanillaCompareSection", View.VanillaCompareTool.OnToolWindow);

        ActionSection(!(View.Project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S),
            "MAP_ToolWindow_Entity_Ids", "mapEntityIdsSection", View.EntityIdentifierTool.OnToolWindow);

        //if (View.IrradianceVolumeBank.CanUse())
        //{
        //    // The Viewport Rendering section's Global Illumination tab asks for this tool
        //    if (View.IrradianceVolumeIdTool.FocusRequested)
        //    {
        //        ToolSections.Focus();
        //        View.IrradianceVolumeIdTool.FocusRequested = false;
        //    }

        //    ActionSection("MAP_GI_Tool_Tab", "mapIrradianceVolumeIdsSection", View.IrradianceVolumeIdTool.OnToolWindow);
        //}

        //*****************************
        // Game Memory
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Game_Memory"));

        ActionSection(View.WorldReloaderTool.CanUse(),
            "MAP_WorldReloader_Header", "mapWorldReloaderSection", View.WorldReloaderTool.OnToolWindow);

        //*****************************
        // Viewport
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Viewport"));


        View.GridTool.OnToolWindow();

        View.ResourceListTool.Display("mapEditor", View.Universe);

        //*****************************
        // Rendering
        //*****************************
        View.RenderingTool.OnToolWindow();

        Sections.End();
    }

    /// <summary>
    /// Registers one tool in the list and, while it is the selected tool, draws it in its own bordered child.
    /// </summary>
    private static void ActionSection(string locKey, string childId, Action draw)
    {
        if (!ToolSections.Header($"{LOC.Get(locKey)}##{childId}Header"))
            return;

        ImGui.BeginChild(childId, ImGuiChildFlags.Borders);

        draw();

        ImGui.EndChild();
    }

    /// <summary>
    /// As <see cref="ActionSection(string, string, Action)"/>, for a tool only some projects can use.
    /// </summary>
    private static void ActionSection(bool canUse, string locKey, string childId, Action draw)
    {
        if (canUse)
            ActionSection(locKey, childId, draw);
    }
}
