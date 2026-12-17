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

        // Visibility: what the viewport shows
        ToolSections.TabbedTool(LOC.Get("MAP_ToolWindow_Visibility"), "mapVisibilityTool",
            new ToolTab(LOC.Get("MAP_ToolWindow_Viewport_Filters"), View.ViewportFiltersAction.OnToolWindow),
            new ToolTab(LOC.Get("MAP_ToolWindow_Low_Detail"), View.LowDetailVisibilityAction.OnToolWindow),
            new ToolTab(LOC.Get("MAP_ToolWindow_Editor_Visibility"), View.EditorVisibilityAction.OnToolWindow),
            new ToolTab(LOC.Get("MAP_DisplayGroups_Header"), View.DisplayGroupTool.OnToolWindow));

        ActionSection(View.SessionPreviewTool.CanUse, "MAP_ToolWindow_Session_Preview", "mapSessionPreviewSection", View.SessionPreviewTool.OnToolWindow);

        //*****************************
        // Search & Edit
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Search"));

        // Search: Local (what is open) and Global (the whole project) as tabs
        ToolSections.TabbedTool(LOC.Get("EDITOR_Tool_Search"), "mapSearchTool",
            new ToolTab(LOC.Get("EDITOR_Search_Tab_Local"), View.LocalSearchTool.Display, Select: View.LocalSearchTool.TakeFocusRequest()),
            new ToolTab(LOC.Get("EDITOR_Search_Tab_Global"), View.GlobalSearchTool.Display, Select: View.GlobalSearchTool.TakeFocusRequest()));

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

        // Map Lists: the small per-map list files
        ToolSections.TabbedTool(LOC.Get("MAP_ToolWindow_Map_Lists"), "mapListsTool",
            new ToolTab(LOC.Get("MAP_LoadLists_Header"), View.LoadListTool.OnToolWindow),
            new ToolTab(LOC.Get("MAP_EntryFileLists_Header"), View.EntryFileListTool.OnToolWindow, View.EntryFileListTool.CanUse()),
            new ToolTab(LOC.Get("MAP_PartTokenLists_Header"), View.PartsTokenIdListTool.OnToolWindow, View.PartsTokenIdListTool.CanUse()));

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
        // Placement: adding objects and moving them
        //*****************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Placement"));

        ActionSection("MAP_ToolWindow_Create", "mapCreateSection", View.CreateAction.OnToolWindow);

        // Duplicate: in place, into another map, or as a pattern of copies
        ToolSections.TabbedTool(LOC.Get("MAP_ToolWindow_Duplicate"), "mapDuplicateTool",
            new ToolTab(LOC.Get("MAP_ToolWindow_Tab_Here"), View.DuplicateAction.OnToolWindow),
            new ToolTab(LOC.Get("MAP_ToolWindow_Tab_To_Map"), View.DuplicateToMapAction.OnToolWindow),
            new ToolTab(LOC.Get("MAP_ToolWindow_Replicate"), View.ReplicateAction.OnToolWindow));

        if (ToolSections.Header($"{LOC.Get("MAP_Prefabs_Header")}##prefabsToolHeader"))
        {
            View.PrefabTool.OnToolWindow();
        }

        // Transform: every way of moving or turning the selection, one tab each
        ToolSections.TabbedTool(LOC.Get("MAP_ToolWindow_Transform"), "mapTransformTool",
            new ToolTab(LOC.Get("MAP_ToolWindow_Translate"), View.TranslateAction.OnToolWindow),
            new ToolTab(LOC.Get("MAP_ToolWindow_Rotate"), View.RotateAction.OnToolWindow),
            new ToolTab(LOC.Get("MAP_ToolWindow_Pull_To_Camera"), View.PullToCameraAction.OnToolWindow),
            new ToolTab(LOC.Get("MAP_ToolWindow_Snap_To_Floor"), View.SnapToFloorAction.OnToolWindow),
            new ToolTab(LOC.Get("MAP_ToolWindow_Scramble"), View.ScrambleAction.OnToolWindow),
            new ToolTab(LOC.Get("MAP_ToolWindow_Reset_Transform"), PropertiesActionTool.DisplayResetTransform));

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

        if (ToolSections.Header($"{LOC.Get("MAP_CameraRecord_Header")}##cameraRecordToolHeader"))
        {
            View.CameraRecordTool.OnToolWindow();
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

        // Transfer: parts and textures from another project
        ToolSections.TabbedTool(LOC.Get("MAP_ToolWindow_Transfer"), "mapTransferTool",
            new ToolTab(LOC.Get("MAP_ToolWindow_Tab_Parts"), View.PartTransferTool.Display, View.PartTransferTool.CanUse()),
            new ToolTab(LOC.Get("MAP_ToolWindow_Tab_Textures"), View.TextureTransferTool.Display, View.TextureTransferTool.CanUse()));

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

        // Resource Monitor: a developer tool, for the renderer's loaded resources
        if (CFG.Current.Developer.Developer_Enable_Tools)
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
