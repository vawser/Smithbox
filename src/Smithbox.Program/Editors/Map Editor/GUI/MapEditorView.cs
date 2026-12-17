using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using StudioCore.Keybinds;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Editors.MapEditor;

public class MapEditorView : IEditorView
{
    public MapEditorScreen Editor;
    public ProjectEntry Project;

    public Sdl2Window Window;
    public GraphicsDevice Device;

    public MapViewportHandler ViewportHandler;

    public ViewportActionManager ViewportActionManager = new();
    public ActionManager ActionManager = new();

    public int ViewIndex;

    public MapUniverse Universe;

    // Project-level banks, shared by all views
    public AutoInvadeBank AutoInvadeBank => Project.Handler.MapData.AutoInvadeBank;
    public MultiPlayerWallBank MultiPlayerWallBank => Project.Handler.MapData.MultiPlayerWallBank;
    public FogVolumeBank FogVolumeBank => Project.Handler.MapData.FogVolumeBank;
    public IrradianceVolumeBank IrradianceVolumeBank => Project.Handler.MapData.IrradianceVolumeBank;
    public GparamLightingBank GparamLightingBank => Project.Handler.MapData.GparamLightingBank;
    public DrawParamLightingBank DrawParamLightingBank => Project.Handler.MapData.DrawParamLightingBank;
    public MapLimitBank MapLimitBank => Project.Handler.MapData.MapLimitBank;
    public HavokCollisionBank HavokCollisionBank => Project.Handler.MapData.HavokCollisionBank;
    public GrassBank GrassBank => Project.Handler.MapData.GrassBank;
    public EdgeBank EdgeBank => Project.Handler.MapData.EdgeBank;
    public WallBank WallBank => Project.Handler.MapData.WallBank;
    public HavokNavmeshBank HavokNavmeshBank => Project.Handler.MapData.HavokNavmeshBank;
    public NavigationBank NavigationBank => Project.Handler.MapData.NavigationBank;
    public NvmBank NvmBank => Project.Handler.MapData.NvmBank;
    public NgpBank NgpBank => Project.Handler.MapData.NgpBank;
    public LightAtlasBank LightAtlasBank => Project.Handler.MapData.LightAtlasBank;
    public LightProbeBank LightProbeBank => Project.Handler.MapData.LightProbeBank;
    public AssetConfigurationBank AssetConfigurationBank => Project.Handler.MapData.AssetConfigurationBank;


    public MapSelection Selection;
    public ViewportSelection ViewportSelection = new();

    public MapActionHandler ActionHandler;
    public MapEntityTypeCache EntityTypeCache;
    public MapPropertyCache MapPropertyCache = new();

    public MapViewportView ViewportWindow;
    public MapListView MapListView;
    public MapContentView MapContentView;
    public SelectionGroupsTool SelectionGroupsTool;
    public MapPropertyView MapPropertyView;
    public MapToolWindow ToolView;
    public MapDataView MapDataView;

    /// <summary>
    /// When true, the Map Data window is open: its own window, docked with the viewport by default.
    /// </summary>
    public bool ShowMapData { get; private set; } = false;

    /// <summary>
    /// True when the active viewport's window isn't shown this frame, as when another tab of its dock node
    /// (Map Data, Map Information) is in front of it.
    /// </summary>
    public bool IsViewportHidden => GetCurrentViewport() is { Visible: false };

    /// <summary>
    /// Set by Go To: the Map Contents window (or tab) is brought forward on the next frame
    /// </summary>
    public bool FocusMapContents;

    private bool _focusMapData = false;

    public BasicFilters BasicFilters;
    public RegionFilters RegionFilters;
    public MapContentTreeSearch MapContentFilter;

    // Actions
    public CreateAction CreateAction;
    public DuplicateAction DuplicateAction;
    public DeleteAction DeleteAction;
    public DuplicateToMapAction DuplicateToMapAction;
    public MoveToMapAction MoveToMapAction;
    public ReorderAction ReorderAction;
    public GotoAction GotoAction;
    public FrameAction FrameAction;
    public PullToCameraAction PullToCameraAction;
    public SnapToFloorAction SnapToFloorAction;
    public TranslateAction TranslateAction;
    public RotateAction RotateAction;
    public ScrambleAction ScrambleAction;
    public ReplicateAction ReplicateAction;
    public SelectAllAction SelectAllAction;
    public EditorVisibilityAction EditorVisibilityAction;
    public GameVisibilityAction GameVisibilityAction;
    public LowDetailVisibilityAction LowDetailVisibilityAction;
    public SessionPreviewTool SessionPreviewTool;
    public NrSmallBasePlacement SmallBasePlacement;
    public SelectionOutlineAction SelectionOutlineAction;
    public AdjustToGridAction AdjustToGridAction;
    public EntityInfoAction EntityInfoAction;
    public EntityIdCheckAction EntityIdCheckAction;
    public EntityRenameAction EntityRenameAction;
    public SelectCollisionRefAction SelectCollisionRefAction;
    public AssignCollisionBelowAction AssignCollisionBelowAction;
    public ViewportFiltersAction ViewportFiltersAction;
    public BoxSelectionAction BoxSelectionAction;

    // Tools
    public MsbMassEditTool MassEditTool;
    public ModelSelectorTool ModelBrowserTool;
    public AssetBrowserTool AssetBrowserTool;
    public DisplayGroupTool DisplayGroupTool;
    public ConnectionsTool ConnectionsTool;
    public PrefabTool PrefabTool;
    public MsbSearchTool LocalSearchTool;
    public MsbSearchTool GlobalSearchTool;
    public WorldMapTool WorldMapTool;
    public EntityIdentifierTool EntityIdentifierTool;
    public ViewportGridTool GridTool;
    public ViewportRenderingTool RenderingTool;
    public MapAnimationTool MapAnimationTool;
    public WorldMapLayoutTool WorldMapLayoutTool;
    public MapListFilterTool MapListFilterTool;
    public MapValidatorTool MapValidatorTool;
    public VanillaCompareTool VanillaCompareTool;
    public MapHistoryTool HistoryTool;
    public IrradianceVolumeIdTool IrradianceVolumeIdTool;
    public MapModelInsightView MapModelInsightTool;
    public MapModelInsightHelper ModelInsightTool;
    public AutomaticPreviewTool AutomaticPreviewTool;
    public PatrolDrawManager PatrolDrawManager;
    public MapEffectPlayback EffectPlayback;
    public CompassTool CompassTool;
    public EnemyAIVisualizationTool EnemyAIVisualizationTool;
    public WallPaintTool WallPaintTool;
    public EdgeEditorTool EdgeEditorTool;
    public CollisionEditorTool CollisionEditorTool;
    public NavigationTool NavigationTool;
    public MapRulerTool RulerTool;
    public LightShellTool LightShellTool;
    public RegionIconTool RegionIconTool;
    public MapTileOutlineTool TileOutlineTool;
    public MapForbiddenRegionTool ForbiddenRegionTool;
    public MfrBank MfrBank;
    public MfrEditorTool MfrEditorTool;
    public FirstPersonCollisionWorld FirstPersonCollision;
    public FirstPersonTool FirstPersonTool;
    public CameraRecordTool CameraRecordTool;
    public MapExtractionTool MapExtractionTool;
    public MapPortTool MapPortTool;
    public MapTextureTransferTool TextureTransferTool;
    public MapPartTransferTool PartTransferTool;
    public AssetVariantTool AssetVariantTool;
    public MapVariantTool VariantTool;
    public DestructionGenerationTool DestructionGenerationTool;
    public LoadListTool LoadListTool;
    public EntryFileListTool EntryFileListTool;
    public PartsTokenIdListTool PartsTokenIdListTool;
    public AiThreadInfoTool AiThreadInfoTool;
    public WorldReloaderTool WorldReloaderTool;

    public ResourceListTool ResourceListTool;

    public MapEditorView(MapEditorScreen editor, ProjectEntry project, int imguiId)
    {
        Editor = editor;
        Project = project;
        MapPropertyCache.HavokProfile = StudioCore.Editors.HavokEditor.HavokTypeUtils.GetProfile(project);

        Window = Smithbox.Instance._context.Window;
        Device = Smithbox.Instance._context.Device;

        ViewIndex = imguiId;

        Universe = new MapUniverse(this, project);

        ViewportHandler = new(this);

        EntityTypeCache = new MapEntityTypeCache(this, project);

        Selection = new(this, project);

        ViewportWindow = new MapViewportView(this, project);

        // Core Views
        MapListView = new MapListView(this, project);
        MapContentView = new MapContentView(this, project);
        SelectionGroupsTool = new SelectionGroupsTool(this, project);
        MapPropertyView = new MapPropertyView(this, project);
        ToolView = new MapToolWindow(this, project);
        MapDataView = new MapDataView(this, project);

        // Optional Views
        BasicFilters = new BasicFilters(this);
        RegionFilters = new RegionFilters(this);
        MapContentFilter = new MapContentTreeSearch(this);

        // Framework
        ActionHandler = new MapActionHandler(this, project);

        // Actions
        CreateAction = new CreateAction(this, project);
        DuplicateAction = new DuplicateAction(this, project);
        DeleteAction = new DeleteAction(this, project);
        DuplicateToMapAction = new DuplicateToMapAction(this, project);
        MoveToMapAction = new MoveToMapAction(this, project);
        ReorderAction = new ReorderAction(this, project);
        GotoAction = new GotoAction(this, project);
        FrameAction = new FrameAction(this, project);
        PullToCameraAction = new PullToCameraAction(this, project);
        SnapToFloorAction = new SnapToFloorAction(this, project);
        TranslateAction = new TranslateAction(this, project);
        RotateAction = new RotateAction(this, project);
        ScrambleAction = new ScrambleAction(this, project);
        ReplicateAction = new ReplicateAction(this, project);
        SelectAllAction = new SelectAllAction(this, project);
        EditorVisibilityAction = new EditorVisibilityAction(this, project);
        GameVisibilityAction = new GameVisibilityAction(this, project);
        LowDetailVisibilityAction = new LowDetailVisibilityAction(this, project);
        SessionPreviewTool = new SessionPreviewTool(this, project);
        SmallBasePlacement = new NrSmallBasePlacement(this);
        SelectionOutlineAction = new SelectionOutlineAction(this, project);
        AdjustToGridAction = new AdjustToGridAction(this, project);
        EntityInfoAction = new EntityInfoAction(this, project);
        EntityIdCheckAction = new EntityIdCheckAction(this, project);
        EntityRenameAction = new EntityRenameAction(this, project);
        SelectCollisionRefAction = new SelectCollisionRefAction(this, project);
        AssignCollisionBelowAction = new AssignCollisionBelowAction(this, project);
        ViewportFiltersAction = new ViewportFiltersAction(this, project);
        BoxSelectionAction = new BoxSelectionAction(this, project);

        // Tools
        MassEditTool = new MsbMassEditTool(this, project);
        AutomaticPreviewTool = new AutomaticPreviewTool(this, project);
        DisplayGroupTool = new DisplayGroupTool(this, project);
        ConnectionsTool = new ConnectionsTool(this, project);
        GlobalSearchTool = new MsbSearchTool(this, project, MsbSearchMode.Global);
        LocalSearchTool = new MsbSearchTool(this, project, MsbSearchMode.Local);
        ModelBrowserTool = new ModelSelectorTool(this, project);
        AssetBrowserTool = new AssetBrowserTool(project,
            "Double-click an asset to switch the selected map objects to it.",
            e => ModelBrowserTool.ApplyMapAssetSelection(e.ID, FileSelectionType.Asset));
        PrefabTool = new PrefabTool(this, project);
        EntityIdentifierTool = new EntityIdentifierTool(this, project);
        GridTool = new ViewportGridTool(ViewportGridEditor.Map, GetCurrentViewport);
        RenderingTool = new ViewportRenderingTool(GetCurrentViewport);
        MapAnimationTool = new MapAnimationTool(this, project);
        WorldMapTool = new WorldMapTool(this, project);
        WorldMapLayoutTool = new WorldMapLayoutTool(this, project);
        MapListFilterTool = new MapListFilterTool(this, project);
        MapValidatorTool = new MapValidatorTool(this, project);
        VanillaCompareTool = new VanillaCompareTool(this, project);
        HistoryTool = new MapHistoryTool(this, project);
        IrradianceVolumeIdTool = new IrradianceVolumeIdTool(this, project);
        MapModelInsightTool = new MapModelInsightView(this, project);
        ModelInsightTool = new MapModelInsightHelper(this, project);
        PatrolDrawManager = new PatrolDrawManager(this);
        EffectPlayback = new MapEffectPlayback(this, project);
        CompassTool = new CompassTool(this, project);
        EnemyAIVisualizationTool = new EnemyAIVisualizationTool(this, project);
        WallPaintTool = new WallPaintTool(this, project);
        EdgeEditorTool = new EdgeEditorTool(this, project);
        CollisionEditorTool = new CollisionEditorTool(this, project);
        NavigationTool = new NavigationTool(this, project);
        RulerTool = new MapRulerTool(this, project);
        LightShellTool = new LightShellTool(this, project);
        RegionIconTool = new RegionIconTool(this, project);
        TileOutlineTool = new MapTileOutlineTool(this, project);
        ForbiddenRegionTool = new MapForbiddenRegionTool(this, project);
        MfrBank = new MfrBank(project);
        MfrEditorTool = new MfrEditorTool(this, project);
        FirstPersonCollision = new FirstPersonCollisionWorld(this, project);
        FirstPersonTool = new FirstPersonTool(this, project);
        CameraRecordTool = new CameraRecordTool(this, project);
        MapExtractionTool = new MapExtractionTool(this, project);
        MapPortTool = new MapPortTool(this, project);
        TextureTransferTool = new MapTextureTransferTool(this, project);
        PartTransferTool = new MapPartTransferTool(this, project);
        AssetVariantTool = new AssetVariantTool(this, project);
        VariantTool = new MapVariantTool(this, project);
        DestructionGenerationTool = new DestructionGenerationTool(this, project);
        LoadListTool = new LoadListTool(this, project);
        EntryFileListTool = new EntryFileListTool(this, project);
        PartsTokenIdListTool = new PartsTokenIdListTool(this, project);
        AiThreadInfoTool = new AiThreadInfoTool(this, project);
        WorldReloaderTool = new WorldReloaderTool(this, project);

        ResourceListTool = new ResourceListTool();

        ViewportActionManager.AddEventHandler(MapListView);

        // A loading map is built on the pool after it is published, so every map edit, undo and redo waits for every
        // view's loads to end (edits can reach any loaded map, whichever view holds it)
        ViewportActionManager.EditLockReason = () => IsAnyMapLoading() ? LOC.Get("MAP_Universe_Log_Edit_While_Loading") : null;
    }

    /// <summary>Whether any view of the Map Editor is loading a map</summary>
    public bool IsAnyMapLoading()
    {
        var views = Editor?.ViewHandler?.Views;

        if (views == null)
            return Universe?.IsLoading == true;

        return views.Any(v => v?.Universe?.IsLoading == true);
    }

    public void Display(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        if (CFG.Current.Interface.Interface_MapEditor_EditorDisplayType is EditorDisplayType.Windows)
        {
            DisplayWindows(dockspaceId, viewIndex, doFocus, isActiveView);
        }

        if (CFG.Current.Interface.Interface_MapEditor_EditorDisplayType is EditorDisplayType.TabbedPanels)
        {
            DisplayTabbedPanels(dockspaceId, viewIndex, doFocus, isActiveView);
        }

        // Universe.ProcessLoadQueue runs from MapEditorScreen.ProcessLoadQueues every frame, whichever editor is shown,
        // so queued loads go on while another editor is open

        SyncActiveMapToSelection();

        MapListFilterTool.Update();
        MapAnimationTool.Update();
        SessionPreviewTool.Update();
        EffectPlayback.Update();

        // Group shortcuts, so they work while the Tools window section is hidden
        SelectionGroupsTool.Update();

        // After the Tools window, which marks the frames the Snap to Floor section is shown
        SnapToFloorAction.Update();

        WorldMapTool.Update();

        // Picks up a finished first person collision build, and checks the walk is still where it can run
        FirstPersonCollision.Update();
        FirstPersonTool.UpdateSession();

        // Record Camera: its shortcut, sampling the camera while recording, and playing a clip back
        CameraRecordTool.Update(isActiveView);

        // The popups that context menus, shortcuts and the Tools window open. Drawn here rather than in the
        // Tools window so they don't depend on it being shown.
        DuplicateToMapAction.OnGui();
        MoveToMapAction.OnGui();
        SelectAllAction.OnGui();
        AdjustToGridAction.OnGui();
        AssetVariantTool.OnGui();
        VariantTool.Update();

        ViewportSelection.ClearGotoTarget();
    }

    // The window names, shared by ImGui.Begin and the default layout, which docks windows by name
    private static string MapListWindowName(int viewIndex) => $@"{LOC.Get("MAP_Window_Map_List")}##mapEditor_MapList_{viewIndex}";
    private static string MapContentsWindowName(int viewIndex) => $@"{LOC.Get("MAP_Window_Map_Contents")}##mapEditor_MapContents_{viewIndex}";
    private static string PropertiesWindowName(int viewIndex) => $@"{LOC.Get("MAP_Window_Properties")}##mapEditor_Properties_{viewIndex}";
    private static string ToolWindowName(int viewIndex) => $@"{LOC.Get("MAP_Window_Tools")}##mapEditor_ToolWindow_{viewIndex}";
    private static string LeftPanelWindowName(int viewIndex) => $@"{LOC.Get("MAP_Window_Left_Panel")}##mapEditor_LeftPanel_{viewIndex}";
    private static string RightPanelWindowName(int viewIndex) => $@"{LOC.Get("MAP_Window_Right_Panel")}##mapEditor_RightPanel_{viewIndex}";
    private static string MapDataWindowName(int viewIndex) => $@"{LOC.Get("MAP_Window_Map_Data")}##mapEditor_MapData_{viewIndex}";

    // The display type the view's layout was last seen with this session; null until the first frame
    private EditorDisplayType? _layoutDisplayType;

    /// <summary>
    /// The first time this view's dockspace is shown: the Map List and Map Contents side by side on the left, the
    /// Properties and Tools windows as tabs on the right, and the viewport between them (in Tabbed Panels mode, the
    /// left and right panels). Once the layout exists it is left alone, until the display type is changed, which
    /// shows a different set of windows: then it is built again. Call right before ImGui.DockSpace.
    /// </summary>
    public void BuildDefaultLayout(uint dockspaceId, int viewIndex)
    {
        var displayType = CFG.Current.Interface.Interface_MapEditor_EditorDisplayType;

        if (_layoutDisplayType is { } last && last != displayType)
            DockLayout.Reset(dockspaceId);

        _layoutDisplayType = displayType;

        if (!DockLayout.TryBegin(dockspaceId))
            return;

        var tabbed = displayType is EditorDisplayType.TabbedPanels;

        DockLayout.Split(dockspaceId, ImGuiDir.Left, tabbed ? 0.17f : 0.27f, out var leftId, out var restId);
        DockLayout.Split(restId, ImGuiDir.Right, tabbed ? 0.33f : 0.25f, out var rightId, out var centerId);

        if (tabbed)
        {
            DockLayout.Dock(LeftPanelWindowName(viewIndex), leftId);
            DockLayout.Dock(RightPanelWindowName(viewIndex), rightId);
        }
        else
        {
            DockLayout.Split(leftId, ImGuiDir.Left, 0.5f, out var listId, out var contentsId);

            DockLayout.Dock(MapListWindowName(viewIndex), listId);
            DockLayout.Dock(MapContentsWindowName(viewIndex), contentsId);
            DockLayout.Dock(PropertiesWindowName(viewIndex), rightId);
            DockLayout.Dock(ToolWindowName(viewIndex), rightId);
        }

        // VulkanViewport and NullViewport name their window "<label>###<ID>", with the ID ViewportWrapper.Setup gives
        string firstViewport = null;

        foreach (var viewport in ViewportHandler.Viewports)
        {
            if (viewport == null)
                continue;

            var name = $"###MapViewport_{viewIndex}_{viewport.ID}";
            firstViewport ??= name;

            DockLayout.Dock(name, centerId);
        }

        // Tabs beside the viewport
        DockLayout.Dock(MapDataWindowName(viewIndex), centerId);
        DockLayout.Dock(WorldMapTool.WindowName(viewIndex), centerId);

        DockLayout.Finish(dockspaceId);

        // The tabs shown first, where windows share a node
        if (firstViewport != null)
            DockLayout.Select(firstViewport, centerId);

        if (!tabbed)
            DockLayout.Select(PropertiesWindowName(viewIndex), rightId);
    }

    private void DisplayWindows(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        // Map List
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_MapEditorView);
        if (ImGui.Begin(MapListWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.MapEditor_FileList);
                Editor.ViewHandler.ActiveView = this;
            }

            MapListView.Display(width, height);
        }

        ImGui.End();

        // Map Contents
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_MapEditorView);

        // Brought forward (out from behind another tab of its dock) by Go To
        if (FocusMapContents)
        {
            ImGui.SetNextWindowFocus();
            FocusMapContents = false;
        }

        if (ImGui.Begin(MapContentsWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.MapEditor_ContentTree);
                Editor.ViewHandler.ActiveView = this;
            }

            MapContentView.Display(width, height);
        }

        ImGui.End();

        // Viewport, and Map Data when open
        DisplayCenterWindow(dockspaceId, viewIndex);

        // Properties
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_MapEditorView);
        if (ImGui.Begin(PropertiesWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.MapEditor_Properties);
                Editor.ViewHandler.ActiveView = this;
            }

            MapPropertyView.Display();
        }

        ImGui.End();

        if (CFG.Current.Interface.Interface_MapEditor_ToolWindow)
        {
            // Tools
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref GUI.DockGroup_MapEditorView);
            if (ImGui.Begin(ToolWindowName(viewIndex), GUI.GetInnerWindowFlags()))
            {
                var width = ImGui.GetContentRegionAvail().X;
                var height = ImGui.GetContentRegionAvail().Y;

                if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
                {
                    FocusManager.SetFocus(EditorFocusContext.MapEditor_Tools);
                    Editor.ViewHandler.ActiveView = this;
                }

                ToolView.Display();
            }

            ImGui.End();
        }

        // Map Information
        WorldMapTool.Display(dockspaceId, viewIndex, GetCurrentViewport()?.LastDockId ?? 0);
    }


    private void DisplayTabbedPanels(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        // Left Panel
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_MapEditorView);
        if (ImGui.Begin(LeftPanelWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            // Only the hovered panel takes the active view, as in Windows mode; otherwise every open view
            // claims it each frame and the last one drawn always wins
            var hovered = ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows);

            ImGui.BeginTabBar("leftPanelTabs");

            if(ImGui.BeginTabItem(LOC.Get("MAP_Window_Map_List")))
            {
                FocusManager.SetFocus(EditorFocusContext.MapEditor_FileList);

                if (hovered)
                    Editor.ViewHandler.ActiveView = this;

                MapListView.Display(width, height);

                ImGui.EndTabItem();
            }

            // Switched to by Go To
            var contentsTabFlags = FocusMapContents ? ImGuiTabItemFlags.SetSelected : ImGuiTabItemFlags.None;
            FocusMapContents = false;

            if (ImGui.BeginTabItem(LOC.Get("MAP_Window_Map_Contents"), contentsTabFlags))
            {
                FocusManager.SetFocus(EditorFocusContext.MapEditor_ContentTree);

                if (hovered)
                    Editor.ViewHandler.ActiveView = this;

                MapContentView.Display(width, height);

                ImGui.EndTabItem();
            }

            ImGui.EndTabBar();
        }

        ImGui.End();

        // Viewport, and Map Data when open
        DisplayCenterWindow(dockspaceId, viewIndex);

        // Right Panel
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_MapEditorView);
        if (ImGui.Begin(RightPanelWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            var hovered = ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows);

            ImGui.BeginTabBar("rightPanelTabs");

            if (ImGui.BeginTabItem(LOC.Get("MAP_Window_Properties")))
            {
                FocusManager.SetFocus(EditorFocusContext.MapEditor_Properties);

                if (hovered)
                    Editor.ViewHandler.ActiveView = this;

                MapPropertyView.Display();

                ImGui.EndTabItem();
            }

            if (CFG.Current.Interface.Interface_MapEditor_ToolWindow)
            {
                if (ImGui.BeginTabItem(LOC.Get("MAP_Window_Tools")))
                {
                    FocusManager.SetFocus(EditorFocusContext.MapEditor_Tools);

                    if (hovered)
                        Editor.ViewHandler.ActiveView = this;

                    ToolView.Display();

                    ImGui.EndTabItem();
                }
            }

            ImGui.EndTabBar();
        }

        ImGui.End();

        // Map Information: its own window here too, as it needs the room of a viewport
        WorldMapTool.Display(dockspaceId, viewIndex, GetCurrentViewport()?.LastDockId ?? 0);
    }

    private Entity _lastSyncedSelection;

    /// <summary>
    /// Makes the map of a newly selected object the active map (the one the content tree shows and the
    /// tools default to). Only done when the selection changes, so picking another map in the Map List
    /// while an object is still selected isn't undone on the next frame.
    /// </summary>
    private void SyncActiveMapToSelection()
    {
        var first = ViewportSelection.GetSelection().OfType<Entity>().FirstOrDefault();

        if (first == _lastSyncedSelection)
            return;

        _lastSyncedSelection = first;

        if (first?.Container is MapContainer map &&
            map.LoadState is MapListType.Loaded &&
            map != Selection.SelectedMapContainer)
        {
            Selection.SelectedMapID = map.Name;
            Selection.SelectedMapContainer = map;
        }
    }

    /// <summary>
    /// Releases what the view holds once it has been closed and its maps unloaded: its viewports' render
    /// pipelines (GPU targets, passes and queues), the placement orb, its patrol routes, selection and history.
    /// The view must not be displayed or updated afterwards.
    /// </summary>
    /// <summary>Set by <see cref="Dispose"/>. A map load still running for this view stops publishing when set.</summary>
    public volatile bool IsDisposed;

    public void Dispose()
    {
        IsDisposed = true;

        ViewportSelection.ClearSelection();
        ViewportActionManager.Clear();

        PatrolDrawManager.Clear();
        EffectPlayback.Dispose();

        ViewportWindow.PlacementOrb?.Dispose();
        ViewportWindow.PlacementOrb = null;

        WorldMapTool?.Dispose();

        ViewportHandler.Dispose();
    }

    public void ToggleMapData()
    {
        ShowMapData = !ShowMapData;
        _focusMapData = ShowMapData;
    }

    /// <summary>
    /// The viewport, and the Map Data window when it is open. Map Data is its own window: the first time it is
    /// shown it docks as a tab beside the viewport, and after that it stays wherever the user puts it.
    /// </summary>
    private void DisplayCenterWindow(uint dockspaceId, int viewIndex)
    {
        ViewportWindow.Display(dockspaceId);

        if (!ShowMapData)
            return;

        var viewportDockId = GetCurrentViewport()?.LastDockId ?? 0;
        ImGui.SetNextWindowDockID(viewportDockId != 0 ? viewportDockId : dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_MapEditorView);

        // Brought to the front of its dock node when opened
        if (_focusMapData)
        {
            _focusMapData = false;
            ImGui.SetNextWindowFocus();
        }

        var open = true;

        if (ImGui.Begin(MapDataWindowName(viewIndex), ref open, GUI.GetInnerWindowFlags()))
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.MapEditor_MapData);
                Editor.ViewHandler.ActiveView = this;
            }

            MapDataView.Display();
        }

        ImGui.End();

        // Closed with the tab's close button
        if (!open)
            ShowMapData = false;
    }

    public VulkanViewport GetCurrentViewport()
    {
        if (ViewportHandler.ActiveViewport.Viewport is VulkanViewport vulkanViewport)
        {
            return vulkanViewport;
        }

        return null;
    }

    public void DelayPicking()
    {
        // Delay picking since the menu can be over the viewport,
        // so a user might click the menu action, and then the click registers in the viewport,
        // wiping the select all selection.
        if (ViewportHandler.ActiveViewport.Viewport is VulkanViewport vulkanViewport)
        {
            vulkanViewport.ClickSelection.TriggerCooldown();
        }
    }
}
