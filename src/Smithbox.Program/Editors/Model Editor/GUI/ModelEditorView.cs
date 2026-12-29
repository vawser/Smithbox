using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.TextEditor;
using StudioCore.Editors.Viewport;
using StudioCore.Renderer;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Editors.ModelEditor;

public class ModelEditorView : IEditorView, IActionEventHandler
{
    public ModelEditorScreen Editor;
    public ProjectEntry Project;

    public Sdl2Window Window;
    public GraphicsDevice Device;
    public RenderScene RenderScene;

    public ViewportActionManager ViewportActionManager = new();
    public ActionManager ActionManager = new();

    public int ViewIndex;

    public ModelSelection Selection = new();
    public ViewportSelection ViewportSelection = new();
    public ModelPropertyCache ModelPropertyCache = new();
    public ModelEntityTypeCache EntityTypeCache;

    public ModelViewportFilters ViewportFilters;
    public ModelUniverse Universe;

    public ModelViewportWindow ViewportWindow;
    public ModelContainerList SourceList;
    public ModelFileList FileList;
    public ModelContentsView Contents;
    public ModelPropertyView Properties;
    public ModelToolWindow ToolView;

    /// <summary>Create mode's windows and draft (Model Creation Plan.md)</summary>
    public ModelCreateView CreateView;

    /// <summary>What the view does, picked at the top of the Source List: edit a model, or make a new one</summary>
    public enum EditorMode { Edit, Create }

    private EditorMode ModeValue = EditorMode.Edit;

    /// <summary>The model loaded when the view entered Create mode, parked until the view goes back to Edit mode</summary>
    private ModelWrapper _modelBeforeCreate;

    /// <summary>The project's game has Create mode (the first pass: Elden Ring)</summary>
    public bool SupportsCreate => Project.Descriptor.ProjectType is ProjectType.ER;

    /// <summary>
    /// The view's mode. Entering Create mode parks the loaded model, with its history and selection; going back to
    /// Edit mode loads it again. The draft is kept either way.
    /// </summary>
    public EditorMode Mode
    {
        get => SupportsCreate ? ModeValue : EditorMode.Edit;
        set
        {
            if (value == Mode)
                return;

            if (value == EditorMode.Create)
                EnterCreateMode();
            else
                LeaveCreateMode();
        }
    }

    private void EnterCreateMode()
    {
        if (!SupportsCreate)
            return;

        // The model's objects are built once its files are read, so it can't be parked before then
        if (IsLoadingModel)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Mode_Wait_For_Load"));
            return;
        }

        var current = Selection.SelectedModelWrapper;

        if (current?.Container?.View == this)
        {
            // Parked whatever the park limit, so the history survives the trip to Create mode
            ParkModel(current);
            _modelBeforeCreate = current;
        }

        ViewportSelection.ClearSelection();
        ActionManager.Clear();

        ModeValue = EditorMode.Create;

        CreateView.OnEnter();
    }

    private void LeaveCreateMode()
    {
        // The draft's drawing goes first, with anything the viewport did to it
        CreateView.OnLeave();
        ViewportActionManager.Clear();

        ModeValue = EditorMode.Edit;

        var wrapper = _modelBeforeCreate;
        _modelBeforeCreate = null;

        // Dropped meanwhile (the project closed, or the model was loaded in another view): nothing to restore
        if (wrapper?.Parked?.View == this)
            LoadModel(wrapper);
    }

    // Tools
    public ViewportGridTool GridTool;
    public ViewportRenderingTool RenderingTool;
    //public ModelInsightView ModelInsightMenu;
    public ModelInstanceFinder ModelInstanceFinder;

    /// <summary>Make Variant on an asset's root (no map parts to switch here)</summary>
    public AssetVariantTool AssetVariantTool;

    /// <summary>Scale Character on a character's root (Character Scale.md)</summary>
    public CharacterScaleTool CharacterScaleTool;

    /// <summary>Tint, colour shift and collision pointer for a model made with Make Variant</summary>
    public ModelVariantTool VariantTool;
    public ModelMaskToggler ModelMaskToggler;
    public ModelAnimationTool ModelAnimationTool;
    public ModelCharacterPreview ModelCharacterPreview;
    public ModelDisplayRotationTool ModelDisplayRotationTool;
    public ResourceListTool ResourceListTool;
    public ModelExportTool ModelExportTool;
    public AssetBrowserTool AssetBrowserTool;
    public ModelHistoryTool HistoryTool;
    public ModelVanillaCompareTool VanillaCompareTool;
    public ModelRenderSnapshotTool RenderSnapshotTool;
    public MaterialOracleTool MaterialOracleTool;
    public ModelDummyTool DummyTool;
    public ModelEdgeEditorTool EdgeEditorTool;
    public ModelCollisionTool CollisionTool;
    public ModelGrassBuilderTool GrassBuilderTool;
    public ModelSearchTool LocalSearchTool;
    public ModelSearchTool GlobalSearchTool;
    public ModelMassEditTool MassEditTool;

    // The loaded model against the game's own
    public ModelVanillaCompare VanillaCompare;

    // Actions
    public DuplicateAction DuplicateAction;
    public DeleteAction DeleteAction;
    public FrameAction FrameAction;
    public GotoAction GotoAction;
    public PullToCameraAction PullToCameraAction;
    public ReorderAction ReorderAction;
    public AddAction AddAction;

    public ModelEditorView(ModelEditorScreen editor, ProjectEntry project, int imguiId)
    {
        Editor = editor;
        Project = project;

        Window = Smithbox.Instance._context.Window;
        Device = Smithbox.Instance._context.Device;
        RenderScene = new();

        ViewIndex = imguiId;

        EntityTypeCache = new(this, project);

        // The history always belongs to the loaded model: switching models parks it with the model it belongs to
        // (or clears it), so every action applies to the loaded model
        ViewportActionManager.ActionPerformed += OnViewportActionPerformed;
        ActionManager.ActionPerformed += MarkLoadedModelDirty;

        ViewportActionManager.AddEventHandler(this);
        ActionManager.AddEventHandler(this);

        // While a model's files are read for a load, edits, undo and redo wait for it, as the Map Editor's do while
        // a map loads
        ViewportActionManager.EditLockReason = () => IsLoadingModel ? LOC.Get("MODEL_View_Edit_While_Loading") : null;

        Universe = new ModelUniverse(this, project);

        ViewportWindow = new(this, project);

        ViewportFilters = new(this, project);

        SourceList = new(this, project);
        FileList = new(this, project);
        Contents = new(this, project);
        Properties = new(this, project);
        ToolView = new(this, project);
        CreateView = new(this, project);

        // Tools
        GridTool = new ViewportGridTool(ViewportGridEditor.Model, () => ViewportWindow?.Viewport as VulkanViewport);
        RenderingTool = new ViewportRenderingTool(() => ViewportWindow?.Viewport as VulkanViewport);
        //ModelInsightMenu = new ModelInsightView(this, Project);
        ModelInstanceFinder = new ModelInstanceFinder(this, Project);
        AssetVariantTool = new AssetVariantTool(null, Project);
        CharacterScaleTool = new CharacterScaleTool(this, Project);
        VariantTool = new ModelVariantTool(this, Project);
        ModelMaskToggler = new ModelMaskToggler(Project, GetModelMaskTarget);
        ModelAnimationTool = new ModelAnimationTool(this, Project);
        ModelCharacterPreview = new ModelCharacterPreview(Project, GetCharacterPreviewTarget);
        ModelDisplayRotationTool = new ModelDisplayRotationTool(this, Project);
        ResourceListTool = new ResourceListTool();
        ModelExportTool = new ModelExportTool(this, Project);
        AssetBrowserTool = new AssetBrowserTool(Project, LOC.Get("MODEL_AssetBrowser_Hint"),
            e => SourceList.SelectAndLoadModel(e.ID));
        HistoryTool = new ModelHistoryTool(this, Project);
        VanillaCompare = new ModelVanillaCompare(this, Project);
        VanillaCompareTool = new ModelVanillaCompareTool(this, Project);
        RenderSnapshotTool = new ModelRenderSnapshotTool(this, Project);
        MaterialOracleTool = new MaterialOracleTool(this, Project);
        DummyTool = new ModelDummyTool(this, Project);
        EdgeEditorTool = new ModelEdgeEditorTool(this, Project);
        CollisionTool = new ModelCollisionTool(this, Project);
        GrassBuilderTool = new ModelGrassBuilderTool(this, Project);
        LocalSearchTool = new ModelSearchTool(this, Project, ModelSearchMode.Local);
        GlobalSearchTool = new ModelSearchTool(this, Project, ModelSearchMode.Global);
        MassEditTool = new ModelMassEditTool(this, Project);

        // Actions
        DuplicateAction = new DuplicateAction(this, Project);
        DeleteAction = new DeleteAction(this, Project);
        FrameAction = new FrameAction(this, Project);
        GotoAction = new GotoAction(this, Project);
        PullToCameraAction = new PullToCameraAction(this, Project);
        ReorderAction = new ReorderAction(this, Project);
        AddAction = new AddAction(this, Project);
    }

    private ModelMaskTarget GetModelMaskTarget()
    {
        ModelWrapper wrapper = Selection.SelectedModelWrapper;

        return wrapper?.Container != null
            ? new ModelMaskTarget(wrapper.Name, wrapper.FLVER, wrapper.Container.Meshes)
            : null;
    }

    private CharacterPreviewTarget GetCharacterPreviewTarget()
    {
        ModelWrapper wrapper = Selection.SelectedModelWrapper;
        ModelContainer container = wrapper?.Container;

        if (container == null)
            return null;

        return new CharacterPreviewTarget(wrapper.Name, container.CharacterAppearance, appearance =>
        {
            container.AssignCharacterParts(appearance);

            Universe.ScheduleTextureRefresh();
        });
    }

    /// <summary>
    /// A step of the viewport history: the model is edited, except by a variant's tint or colour shift, which change
    /// material or texture files, not the model (so no unsaved mark and no preview rebuild).
    /// </summary>
    private void OnViewportActionPerformed()
    {
        if (ViewportActionManager.LastPerformed is IAssetVariantFileAction)
            return;

        MarkLoadedModelDirty();
    }

    private void MarkLoadedModelDirty()
    {
        var wrapper = Selection.SelectedModelWrapper;

        if (wrapper != null)
        {
            wrapper.IsDirty = true;

            // Any edit may have changed vertices, so the meshes work out their pivots again
            if (wrapper.Container?.View == this)
            {
                foreach (var mesh in wrapper.Container.Meshes.OfType<ModelEntity>())
                {
                    mesh.InvalidateMeshPivot();
                }
            }

            // Redraw the model from its edits once they pause
            if (CFG.Current.ModelEditor.ModelEditor_Viewport_Live_Preview && wrapper.Container?.View == this)
            {
                wrapper.Container.MarkPreviewStale();
            }
        }
    }

    /// <summary>
    /// Redraws the loaded model from its edited data now, whether or not the live preview is on
    /// </summary>
    public void RefreshViewportFromEdits()
    {
        var wrapper = Selection.SelectedModelWrapper;

        if (wrapper?.Container?.View == this)
        {
            wrapper.Container.MarkPreviewStale(immediate: true);
        }
    }

    /// <summary>
    /// Keeps the FLVER's material, node, dummy and mesh lists in step with the objects after they are added, removed
    /// or moved (and when that is undone or redone). The tools that read the FLVER (the Mask Toggler, Export) would
    /// otherwise see the lists as they were when the model was last saved.
    /// </summary>
    public void OnActionEvent(ActionEvent evt)
    {
        if (!evt.HasFlag(ActionEvent.ObjectAddedRemoved))
            return;

        var wrapper = Selection.SelectedModelWrapper;

        if (wrapper?.Container != null && wrapper.Container.View == this && wrapper.FLVER != null)
        {
            wrapper.UpdateFLVER();
        }
    }

    /// <summary>
    /// Loads a model into this view in place of the one it has loaded. A model can only be loaded in one view at a
    /// time, as its objects wrap the FLVER held by the shared model bank.
    /// Returns false if the model is loaded in another view.
    /// </summary>
    /// <param name="onLoaded">Run once the model's objects are built (a frame or more later, as its files are read
    /// on a pool thread), unless another model is loaded in the view meanwhile</param>
    public bool LoadModel(ModelWrapper wrapper, Action onLoaded = null)
    {
        if (wrapper == null)
            return false;

        // A model opened from elsewhere (the Asset Browser, another editor) while in Create mode: back to Edit mode,
        // with this model in place of the one parked on entering Create, which stays parked
        if (ModeValue == EditorMode.Create)
        {
            CreateView.OnLeave();
            ViewportActionManager.Clear();

            ModeValue = EditorMode.Edit;
            _modelBeforeCreate = null;
        }

        // Being loaded in another view counts as loaded there
        var ownerView = wrapper.Container?.View ??
                        Editor?.ViewHandler?.Views.FirstOrDefault(v => v != null && v != this && v.PendingLoad == wrapper);

        if (ownerView != null && ownerView != this)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_View_Model_Open_In_Other_View", wrapper.Name, ownerView.ViewIndex));
            return false;
        }

        // A model parked in another view gives up its history there, as its objects belong to that view
        if (wrapper.Parked != null && wrapper.Parked.View != this)
        {
            Smithbox.Log(this, LOC.Get("MODEL_History_Dropped_Other_View", wrapper.Name, wrapper.Parked.History.Count,
                wrapper.Parked.View.ViewIndex));

            wrapper.Parked.View.DiscardParked(wrapper);
        }

        var current = Selection.SelectedModelWrapper;

        // Switching to another model keeps this one's history when it has any; loading the same model again is a
        // reload, which drops it
        if (current != null && current != wrapper && CanPark(current))
        {
            ParkModel(current);
        }
        else
        {
            current?.Unload();
        }

        Selection.SelectedModelWrapper = wrapper;

        ActionManager.Clear();

        if (wrapper.Parked != null)
        {
            // A load still reading another model is replaced by this one, so its edit lock goes with it
            QueueModelLoad(null, null, null);

            UnparkModel(wrapper);
            onLoaded?.Invoke();
        }
        else
        {
            ViewportActionManager.Clear();

            wrapper.Load(this, onLoaded);
        }

        EnforceParkLimit();

        return true;
    }

    /// <summary>
    /// Replaces the model's FLVER with the given vanilla one and loads it again in this view. The model is marked
    /// unsaved and drawn from the new FLVER by the live preview; its undo history is cleared, as its objects are
    /// replaced. The other files (cloth, collision) are kept.
    /// </summary>
    public void RevertModelToVanilla(ModelWrapper wrapper, FLVER2 vanilla)
    {
        if (RefuseWhileReading(wrapper))
            return;

        // Unloading first, as unloading writes the objects back into the FLVER
        UnloadModel(wrapper);

        wrapper.FLVER = vanilla;
        wrapper.IsDirty = true;

        // None of the new meshes is in the stored file, so they are drawn once the preview arrives
        wrapper.MeshSourceIndices.Clear();

        LoadModel(wrapper);
    }

    /// <summary>
    /// Throws away the model's unsaved edits and history and loads it again from the stored file (the project's copy,
    /// else the game's), with its cloth, collision and other files.
    /// </summary>
    public void ReloadModelFromDisk(ModelWrapper wrapper)
    {
        if (RefuseWhileReading(wrapper))
            return;

        UnloadModel(wrapper);

        // A load reads the stored file when the model isn't dirty or has no FLVER
        wrapper.IsDirty = false;
        wrapper.FLVER = null;

        LoadModel(wrapper);

        Smithbox.Log(this, LOC.Get("MODEL_Root_Reload_Done", wrapper.Name));
    }

    #region Background load
    /// <summary>
    /// The model whose files are being read on a pool thread to be loaded in this view, or null. Its objects are
    /// built by <see cref="ProcessPendingLoad"/> once the read ends.
    /// </summary>
    public ModelWrapper PendingLoad { get; private set; }

    private Task _pendingRead;
    private Action _pendingOnLoaded;

    /// <summary>Whether a model is being loaded in this view (its files are still being read)</summary>
    public bool IsLoadingModel => PendingLoad != null;

    /// <summary>
    /// Has the view build the model once its files are read. Called by <see cref="ModelWrapper.Load"/>; a model
    /// loaded meanwhile replaces it.
    /// </summary>
    public void QueueModelLoad(ModelWrapper wrapper, Task read, Action onLoaded)
    {
        PendingLoad = wrapper;
        _pendingRead = read;
        _pendingOnLoaded = onLoaded;
    }

    /// <summary>
    /// Builds the model whose files were read, once the read ends. Called every frame on the UI thread, whichever
    /// editor is shown (ModelEditorScreen.ProcessLoadQueues), so a load goes on while another editor is open.
    /// </summary>
    public void ProcessPendingLoad()
    {
        if (PendingLoad == null || _pendingRead is { IsCompleted: false })
            return;

        var wrapper = PendingLoad;
        var onLoaded = _pendingOnLoaded;

        PendingLoad = null;
        _pendingRead = null;
        _pendingOnLoaded = null;

        // Another model was loaded, or this one unloaded, while it was read
        if (Selection.SelectedModelWrapper != wrapper)
            return;

        wrapper.FinishLoad(this);

        if (wrapper.Container != null)
            onLoaded?.Invoke();
    }

    /// <summary>Logs and returns true if the model's files are still being read for a load</summary>
    private bool RefuseWhileReading(ModelWrapper wrapper)
    {
        if (wrapper?.IsReading != true)
            return false;

        Smithbox.LogError(this, LOC.Get("MODEL_View_Wait_For_Load", wrapper.Name));
        return true;
    }
    #endregion

    #region Parking
    /// <summary>
    /// Whether switching away from the model keeps it, with its history: it is loaded here, has undo or redo steps,
    /// and models are kept at all
    /// </summary>
    private bool CanPark(ModelWrapper wrapper)
    {
        return CFG.Current.ModelEditor.ModelEditor_History_Parked_Limit > 0 &&
               wrapper.Container?.View == this &&
               (ViewportActionManager.CanUndo() || ViewportActionManager.CanRedo());
    }

    /// <summary>
    /// Takes the loaded model out of the view, keeping its objects, history and selection for when it is loaded again
    /// </summary>
    private void ParkModel(ModelWrapper wrapper)
    {
        var container = wrapper.Container;

        ModelAnimationTool.StopAll();

        // The FLVER is what a save or the save check reads while the objects are parked
        if (wrapper.FLVER != null)
        {
            wrapper.UpdateFLVER();
        }

        var selection = ViewportSelection.GetSelection().OfType<Entity>().ToList();

        wrapper.Parked = new ParkedModel
        {
            View = this,
            Container = container,
            History = ViewportActionManager.TakeHistory(),
            Selection = selection,
            ParkedAt = System.Diagnostics.Stopwatch.GetTimestamp()
        };

        Universe.ParkModel(container);

        wrapper.Container = null;

        if (Selection.SelectedModelWrapper == wrapper)
        {
            Selection.SelectedModelWrapper = null;
        }
    }

    /// <summary>
    /// Puts a model parked in this view back, with its history and selection
    /// </summary>
    private void UnparkModel(ModelWrapper wrapper)
    {
        var parked = wrapper.Parked;
        wrapper.Parked = null;

        wrapper.Container = parked.Container;

        Universe.RestoreParkedModel(wrapper, parked.Container);

        ViewportActionManager.RestoreHistory(parked.History);

        ViewportSelection.ClearSelection();

        foreach (var entity in parked.Selection.Where(e => parked.Container.Objects.Contains(e) ||
                                                           e == parked.Container.RootObject))
        {
            ViewportSelection.AddSelection(entity);
        }

        Smithbox.Log(this, LOC.Get("MODEL_History_Restored", wrapper.Name, parked.History.Count));
    }

    /// <summary>
    /// Drops a model parked in this view: its objects are released and its history is lost. Its edits stay in the
    /// FLVER, so nothing unsaved is lost.
    /// </summary>
    public void DiscardParked(ModelWrapper wrapper)
    {
        var parked = wrapper.Parked;

        if (parked == null || parked.View != this)
            return;

        wrapper.Parked = null;

        Universe.DiscardParkedModel(parked.Container);
    }

    /// <summary>
    /// The models parked in this view, oldest first
    /// </summary>
    public List<ModelWrapper> GetParkedModels()
    {
        return Project.Handler.ModelData?.PrimaryBank?.Models.Values
            .SelectMany(e => e.Models)
            .Where(m => m.Parked?.View == this)
            .OrderBy(m => m.Parked.ParkedAt)
            .ToList() ?? new();
    }

    /// <summary>
    /// Keeps the number of parked models within the limit, dropping saved models before unsaved ones, oldest first.
    /// Dropping an unsaved one only loses its history: its edits are in the FLVER.
    /// </summary>
    private void EnforceParkLimit()
    {
        var parked = GetParkedModels();
        var excess = parked.Count - Math.Max(0, CFG.Current.ModelEditor.ModelEditor_History_Parked_Limit);

        if (excess <= 0)
            return;

        foreach (var wrapper in parked.OrderBy(m => m.IsDirty).ThenBy(m => m.Parked.ParkedAt).Take(excess))
        {
            Smithbox.Log(this, LOC.Get("MODEL_History_Dropped_Limit", wrapper.Name, wrapper.Parked.History.Count));

            DiscardParked(wrapper);
        }
    }
    #endregion

    /// <summary>
    /// How many selected objects the editing actions can act on: the model root is not one of them
    /// </summary>
    public int GetEditableSelectionCount()
    {
        var container = Selection.SelectedModelWrapper?.Container;

        return container != null ? ModelIndexRemapper.GetEditableSelection(this, container).Count : 0;
    }

    /// <summary>
    /// Unloads a model loaded in this view. Models loaded in other views are left alone.
    /// </summary>
    public void UnloadModel(ModelWrapper wrapper)
    {
        if (wrapper == null)
            return;

        var ownerView = wrapper.Container?.View;

        if (ownerView != null && ownerView != this)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_View_Model_Open_In_Other_View", wrapper.Name, ownerView.ViewIndex));
            return;
        }

        if (Selection.SelectedModelWrapper == wrapper)
        {
            Selection.SelectedModelWrapper = null;
        }

        wrapper.Unload();
    }

    /// <summary>
    /// Unloads every model loaded in this view, for when the view is closed. Unsaved changes are kept in the bank.
    /// </summary>
    /// <summary>
    /// Releases the view's viewport (its render pipeline's GPU targets, passes and queues, gizmos and grids), with its
    /// selection and history, once the view has been closed and its models unloaded. Also called when the project
    /// closes. The view must not be displayed or updated afterwards.
    /// </summary>
    public void Dispose()
    {
        ViewportSelection.ClearSelection();
        ViewportActionManager.Clear();

        (ViewportWindow?.Viewport as VulkanViewport)?.Dispose();
    }

    public void UnloadAllModels()
    {
        ModelAnimationTool.StopAll();

        // Create mode's draft is drawn by a model of its own, outside the bank
        CreateView.OnLeave();

        var bank = Project.Handler.ModelData?.PrimaryBank;

        if (bank != null)
        {
            var ownedModels = bank.Models.Values
                .SelectMany(e => e.Models)
                .Where(e => e.Container?.View == this)
                .ToList();

            foreach (var model in ownedModels)
            {
                UnloadModel(model);
            }

            foreach (var model in GetParkedModels())
            {
                DiscardParked(model);
            }
        }

        Selection.SelectedModelWrapper = null;
        Selection.SelectedModelContainerWrapper = null;
    }

    public void Display(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        ViewportFilters.Update();

        // Done before the panels are drawn, as the File List that requests it may not be visible
        FileList.ProcessPendingLoad();

        // Makes and swaps in the preview of the edited model
        var loadedWrapper = Selection.SelectedModelWrapper;

        if (loadedWrapper?.Container?.View == this)
        {
            loadedWrapper.Container.UpdatePreview(loadedWrapper);
        }

        // An output that finished while the view was in Edit mode still registers its files
        CreateView.DrainOutput();

        // Create mode draws its draft the same way
        if (Mode == EditorMode.Create)
        {
            CreateView.Update();
        }

        if (CFG.Current.Interface.Interface_ModelEditor_EditorDisplayType is EditorDisplayType.Windows)
        {
            DisplayWindows(dockspaceId, viewIndex, doFocus, isActiveView);
        }

        if (CFG.Current.Interface.Interface_ModelEditor_EditorDisplayType is EditorDisplayType.TabbedPanels)
        {
            DisplayTabbedPanels(dockspaceId, viewIndex, doFocus, isActiveView);
        }

        ViewportSelection.ClearGotoTarget();

        // Before the animation, which places the bone and dummy markers on top of the rotation
        ModelDisplayRotationTool.Update();

        ModelAnimationTool.Update();

        // A render snapshot run carries on whether its tool is shown or not
        RenderSnapshotTool.Update();
        MaterialOracleTool.Update();

        // Make Variant's prompt and result, opened from the model root's menu
        AssetVariantTool.OnGui();

        // Scale Character's prompt, progress and result
        CharacterScaleTool.OnGui();

        // A colour shift finished in the background, whether the Tools window is shown or not
        VariantTool.Update();

        ToolView.View.ModelExportTool.DetectFlverSelectionMenu();
        ToolView.View.ModelExportTool.DisplayFlverSelectionMenu();
    }


    // The window names, shared by ImGui.Begin and the default layout, which docks windows by name
    private static string SourceListWindowName(int viewIndex) => $@"{LOC.Get("MODEL_Window_Source_List")}##modelEditor_SourceList_{viewIndex}";
    private static string FileListWindowName(int viewIndex) => $@"{LOC.Get("MODEL_Window_File_List")}##modelEditor_FileList_{viewIndex}";
    private static string ContentsWindowName(int viewIndex) => $@"{LOC.Get("MODEL_Window_Model_Contents")}##modelEditor_Contents_{viewIndex}";
    private static string ToolWindowName(int viewIndex) => $@"{LOC.Get("MODEL_Window_Tools")}##modelEditor_ToolWindow_{viewIndex}";
    private static string PropertiesWindowName(int viewIndex) => $@"{LOC.Get("MODEL_Window_Properties")}##modelEditor_Properties_{viewIndex}";
    private static string LeftPanelWindowName(int viewIndex) => $@"{LOC.Get("EDITOR_Window_LeftPanel")}##modelEditor_LeftPanel_{viewIndex}";
    private static string RightPanelWindowName(int viewIndex) => $@"{LOC.Get("EDITOR_Window_RightPanel")}##modelEditor_RightPanel_{viewIndex}";

    // VulkanViewport and NullViewport name their window "<label>###<ID>", with the ID ModelViewportView gives
    private static string ViewportWindowName(int viewIndex) => $"###ModelViewport_{viewIndex}";

    // The display type the view's layout was last seen with this session; null until the first frame
    private EditorDisplayType? _layoutDisplayType;

    /// <summary>
    /// The first time this view's dockspace is shown: the Source List over the File List over the Model Contents on
    /// the left, the Properties and Tools windows as tabs on the right, and the viewport between them (in Tabbed
    /// Panels mode, the left and right panels). Once the layout exists it is left alone, until the display type is
    /// changed, which shows a different set of windows: then it is built again. Call right before ImGui.DockSpace.
    /// </summary>
    public void BuildDefaultLayout(uint dockspaceId, int viewIndex)
    {
        var displayType = CFG.Current.Interface.Interface_ModelEditor_EditorDisplayType;

        if (_layoutDisplayType is { } last && last != displayType)
            DockLayout.Reset(dockspaceId);

        _layoutDisplayType = displayType;

        if (!DockLayout.TryBegin(dockspaceId))
            return;

        var tabbed = displayType is EditorDisplayType.TabbedPanels;

        DockLayout.Split(dockspaceId, ImGuiDir.Left, 0.18f, out var leftId, out var restId);
        DockLayout.Split(restId, ImGuiDir.Right, 0.26f, out var rightId, out var centerId);

        if (tabbed)
        {
            DockLayout.Dock(LeftPanelWindowName(viewIndex), leftId);
            DockLayout.Dock(RightPanelWindowName(viewIndex), rightId);
        }
        else
        {
            DockLayout.Split(leftId, ImGuiDir.Up, 0.3f, out var sourceListId, out var leftRestId);
            DockLayout.Split(leftRestId, ImGuiDir.Up, 0.3f, out var fileListId, out var contentsId);

            DockLayout.Dock(SourceListWindowName(viewIndex), sourceListId);
            DockLayout.Dock(FileListWindowName(viewIndex), fileListId);
            DockLayout.Dock(ContentsWindowName(viewIndex), contentsId);
            DockLayout.Dock(PropertiesWindowName(viewIndex), rightId);
            DockLayout.Dock(ToolWindowName(viewIndex), rightId);
        }

        DockLayout.Dock(ViewportWindowName(viewIndex), centerId);

        DockLayout.Finish(dockspaceId);

        // The tab shown first, where windows share a node
        if (!tabbed)
            DockLayout.Select(PropertiesWindowName(viewIndex), rightId);
    }

    /// <summary>
    /// Edit or Create, at the top of the Source List, for games that have Create mode (left out for the rest)
    /// </summary>
    private void DisplayModeCombo()
    {
        if (!SupportsCreate)
            return;

        var mode = Mode;

        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo("##modelEditorMode", ModeName(mode)))
        {
            foreach (var option in Enum.GetValues<EditorMode>())
            {
                if (ImGui.Selectable($"{ModeName(option)}##modelEditorMode{option}", option == mode))
                    Mode = option;
                GUI.Tooltip(LOC.Get(option == EditorMode.Create ? "MODEL_Mode_Create_TT" : "MODEL_Mode_Edit_TT"));
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("MODEL_Mode_TT"));
    }

    private static string ModeName(EditorMode mode) =>
        LOC.Get(mode == EditorMode.Create ? "MODEL_Mode_Create" : "MODEL_Mode_Edit");

    /// <summary>The Source List's body: the mode combo, then the model lists, or Create mode's target</summary>
    private void DisplaySourceListBody()
    {
        DisplayModeCombo();

        if (Mode == EditorMode.Create)
        {
            CreateView.DisplayTarget();
            return;
        }

        SourceList.Display(ImGui.GetContentRegionAvail().X, ImGui.GetContentRegionAvail().Y);
    }

    private void DisplayFileListBody(float width, float height)
    {
        if (Mode == EditorMode.Create)
            CreateView.DisplaySources();
        else
            FileList.Display(width, height);
    }

    private void DisplayContentsBody(float width, float height)
    {
        if (Mode == EditorMode.Create)
            CreateView.DisplayDraft();
        else
            Contents.Display(width, height);
    }

    private void DisplayPropertiesBody()
    {
        if (Mode == EditorMode.Create)
            CreateView.DisplayProperties();
        else
            Properties.Display();
    }

    private void DisplayToolsBody()
    {
        if (Mode == EditorMode.Create)
            CreateView.DisplaySteps();
        else
            ToolView.Display();
    }

    private void DisplayWindows(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_ModelEditorView);
        if (ImGui.Begin(SourceListWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.ModelEditor_FileList);
                Editor.ViewHandler.ActiveView = this;
            }

            DisplaySourceListBody();
        }

        ImGui.End();

        // File List
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_ModelEditorView);
        if (ImGui.Begin(FileListWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.ModelEditor_FileList);
                Editor.ViewHandler.ActiveView = this;
            }

            DisplayFileListBody(width, height);
        }

        ImGui.End();

        // Contents
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_ModelEditorView);
        if (ImGui.Begin(ContentsWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.ModelEditor_FileList);
                Editor.ViewHandler.ActiveView = this;
            }

            DisplayContentsBody(width, height);
        }

        ImGui.End();

        if (CFG.Current.Interface.Interface_ModelEditor_ToolWindow)
        {
            // Tools
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref GUI.DockGroup_ModelEditorView);
            if (ImGui.Begin(ToolWindowName(viewIndex), GUI.GetInnerWindowFlags()))
            {
                var width = ImGui.GetContentRegionAvail().X;
                var height = ImGui.GetContentRegionAvail().Y;

                if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
                {
                    FocusManager.SetFocus(EditorFocusContext.ModelEditor_Tools);
                    Editor.ViewHandler.ActiveView = this;
                }

                DisplayToolsBody();
            }

            ImGui.End();
        }

        // Viewport
        ViewportWindow.Display(dockspaceId);

        // Properties
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_ModelEditorView);
        if (ImGui.Begin(PropertiesWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.ModelEditor_Properties);
                Editor.ViewHandler.ActiveView = this;
            }

            DisplayPropertiesBody();
        }

        ImGui.End();
    }


    private void DisplayTabbedPanels(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        // Left Panel
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_ModelEditorView);
        if (ImGui.Begin(LeftPanelWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            ImGui.BeginTabBar("leftPanelTabs");

            if (ImGui.BeginTabItem(LOC.Get("MODEL_Window_Source_List")))
            {
                FocusManager.SetFocus(EditorFocusContext.ModelEditor_FileList);
                Editor.ViewHandler.ActiveView = this;

                DisplaySourceListBody();

                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem(LOC.Get("MODEL_Window_File_List")))
            {
                FocusManager.SetFocus(EditorFocusContext.ModelEditor_FileList);
                Editor.ViewHandler.ActiveView = this;

                DisplayFileListBody(width, height);

                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem(LOC.Get("MODEL_Window_Model_Contents")))
            {
                FocusManager.SetFocus(EditorFocusContext.ModelEditor_FileList);
                Editor.ViewHandler.ActiveView = this;

                DisplayContentsBody(width, height);

                ImGui.EndTabItem();
            }

            ImGui.EndTabBar();
        }

        ImGui.End();

        // Viewport
        ViewportWindow.Display(dockspaceId);

        // Right Panel
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_ModelEditorView);
        if (ImGui.Begin(RightPanelWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            ImGui.BeginTabBar("rightPanelTabs");

            if (ImGui.BeginTabItem(LOC.Get("MODEL_Window_Properties")))
            {
                FocusManager.SetFocus(EditorFocusContext.ModelEditor_Properties);
                Editor.ViewHandler.ActiveView = this;

                DisplayPropertiesBody();

                ImGui.EndTabItem();
            }

            if (CFG.Current.Interface.Interface_ModelEditor_ToolWindow)
            {
                if (ImGui.BeginTabItem(LOC.Get("MODEL_Window_Tools")))
                {
                    FocusManager.SetFocus(EditorFocusContext.ModelEditor_Tools);
                    Editor.ViewHandler.ActiveView = this;

                    DisplayToolsBody();

                    ImGui.EndTabItem();
                }
            }

            ImGui.EndTabBar();
        }

        ImGui.End();
    }
}
