using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.Viewport;
using StudioCore.Renderer;
using System;
using System.Collections.Generic;
using System.Text;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Editors.TimeActEditor;

public class TimeActEditorView : IEditorView
{
    public TimeActEditorScreen Editor;
    public ProjectEntry Project;

    public Sdl2Window Window;
    public GraphicsDevice Device;
    public RenderScene RenderScene;

    public ViewportActionManager ViewportActionManager = new();
    public ActionManager ActionManager = new();

    /// <summary>
    /// Undo and redo go through this, so they first go to what they change
    /// </summary>
    public TimeActHistory History;

    public int ViewIndex;

    /// <summary>
    /// Set to bring the view's window to the front the next time it is drawn
    /// </summary>
    public bool RequestFocus;

    public TimeActSelection Selection = new();
    public ViewportSelection ViewportSelection = new();

    public TimeActViewportFilters ViewportFilters;
    public TimeActUniverse Universe;
    public TimeActPlayback Playback;

    public TimeActSourceWindow SourceWindow;
    public TimeActSelectionWindow SelectionWindow;
    public TimeActAnimationSelectionWindow AnimationSelectionWindow;
    public TimeActGraphWindow GraphWindow;
    public TimeActViewportWindow ViewportWindow;
    public TimeActPropertiesWindow PropertiesWindow;
    public TimeActToolWindow ToolWindow;

    // Tools
    public ViewportGridTool GridTool;
    public ViewportRenderingTool RenderingTool;
    public ResourceListTool ResourceListTool;
    public ModelCharacterPreview CharacterPreview;
    public ModelMaskToggler MaskToggler;
    public TimeActSearchTool LocalSearchTool;
    public TimeActSearchTool GlobalSearchTool;
    public TimeActMassEditTool MassEditTool;
    public TimeActMergeAnalyser MergeAnalyser;
    public TimeActMergeTool MergeTool;
    public TimeActComboBuilderTool ComboBuilderTool;
    public TimeActHistoryTool HistoryTool;
    public TimeActFiltersTool FiltersTool;
    public TimeActSimulationTool SimulationTool;
    public CharacterReloaderTool CharacterReloader;

    public TimeActEditorView(TimeActEditorScreen editor, ProjectEntry project, int imguiId)
    {
        Editor = editor;
        Project = project;

        Window = Smithbox.Instance._context.Window;
        Device = Smithbox.Instance._context.Device;
        RenderScene = new();

        ViewIndex = imguiId;

        // The actions edit the time acts, not the model, so the model in the viewport is never marked as modified:
        // that would keep its FLVER in memory and stop it being read again (and so show Model Editor saves)
        History = new TimeActHistory(this, project);

        Universe = new TimeActUniverse(this, project);
        Playback = new TimeActPlayback(this, project);

        // Editing the parameters of an event can change what it displays
        ViewportActionManager.ActionPerformed += Playback.EventDisplay.Invalidate;
        ViewportActionManager.ActionPerformed += Playback.Effects.Invalidate;

        ViewportWindow = new(this, project);
        ViewportFilters = new(this, project);

        SourceWindow = new(this, project);
        SelectionWindow = new(this, project);
        AnimationSelectionWindow = new(this, project);
        GraphWindow = new(this, project);
        PropertiesWindow = new(this, project);
        ToolWindow = new(this, project);

        // Tools
        GridTool = new ViewportGridTool(ViewportGridEditor.TimeAct, () => ViewportWindow?.Viewport as VulkanViewport);
        RenderingTool = new ViewportRenderingTool(() => ViewportWindow?.Viewport as VulkanViewport);
        ResourceListTool = new ResourceListTool();
        CharacterPreview = new ModelCharacterPreview(project, GetCharacterPreviewTarget);
        MaskToggler = new ModelMaskToggler(project, GetModelMaskTarget);
        LocalSearchTool = new TimeActSearchTool(this, project, TimeActSearchMode.Local);
        GlobalSearchTool = new TimeActSearchTool(this, project, TimeActSearchMode.Global);
        MassEditTool = new TimeActMassEditTool(this, project);
        MergeAnalyser = new TimeActMergeAnalyser(this, project);
        MergeTool = new TimeActMergeTool(this, project);
        ComboBuilderTool = new TimeActComboBuilderTool(this, project);
        HistoryTool = new TimeActHistoryTool(this, project);
        FiltersTool = new TimeActFiltersTool(this, project);
        SimulationTool = new TimeActSimulationTool(this, project);
        CharacterReloader = new CharacterReloaderTool(project);
    }

    private ModelMaskTarget GetModelMaskTarget()
    {
        TimeActModelWrapper wrapper = Selection.SelectedTimeActModelWrapper;

        return wrapper?.Container != null
            ? new ModelMaskTarget(wrapper.Name, wrapper.FLVER, wrapper.Container.Meshes)
            : null;
    }

    private CharacterPreviewTarget GetCharacterPreviewTarget()
    {
        TimeActModelWrapper wrapper = Selection.SelectedTimeActModelWrapper;
        TimeActContainer container = wrapper?.Container;

        if (container == null)
            return null;

        return new CharacterPreviewTarget(wrapper.Name, container.CharacterAppearance, appearance =>
        {
            container.AssignCharacterParts(appearance);

            Universe.ScheduleTextureRefresh();

            Playback.OnPartsChanged();
        });
    }

    /// <summary>
    /// The model whose files are being read on a pool thread to be loaded in this view, or null. Its objects are
    /// built by <see cref="ProcessPendingLoad"/> once the read ends.
    /// </summary>
    public TimeActModelWrapper PendingLoad { get; private set; }

    private Task _pendingRead;

    /// <summary>
    /// Has the view build the model once its files are read. Called by <see cref="TimeActModelWrapper.Load"/>; a
    /// model loaded meanwhile replaces it.
    /// </summary>
    public void QueueModelLoad(TimeActModelWrapper wrapper, Task read)
    {
        PendingLoad = wrapper;
        _pendingRead = read;
    }

    /// <summary>
    /// Builds the model whose files were read, once the read ends. Called every frame on the UI thread, whichever
    /// editor is shown (TimeActEditorScreen.ProcessLoadQueues), so a load goes on while another editor is open.
    /// </summary>
    public void ProcessPendingLoad()
    {
        if (PendingLoad == null || _pendingRead is { IsCompleted: false })
            return;

        var wrapper = PendingLoad;

        PendingLoad = null;
        _pendingRead = null;

        // Another source was opened, or this one released, while it was read
        if (Selection.SelectedTimeActModelWrapper != wrapper)
            return;

        wrapper.FinishLoad(this);
    }

    /// <summary>
    /// Releases the view's viewport (its render pipeline's GPU targets, passes and queues, gizmos and grids), with its
    /// selection and history, once the view has been closed and its source released. Also called when the project
    /// closes. The view must not be displayed or updated afterwards.
    /// </summary>
    public void Dispose()
    {
        ViewportSelection.ClearSelection();
        ViewportActionManager.Clear();

        // Its file watchers
        CharacterReloader.Dispose();

        // A merge source's file system
        MergeAnalyser.Clear();

        // Before the viewport, as its drawables are in the view's scene
        Playback.Effects.Dispose();

        (ViewportWindow?.Viewport as VulkanViewport)?.Dispose();
    }

    public void Display(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        ViewportFilters.Update();

        // A merge analysis that finished on its worker
        MergeAnalyser.ProcessPending();

        // Before anything reads the selection, so every window only sees events of the animation on show
        Selection.PruneEvents();

        Playback.Update();

        // After the playback, so it sees where the clock got to this frame
        ComboBuilderTool.Update();

        // After the combo, which moves the playback on to its next step, so the pose drawn is the one it set up
        Playback.LateUpdate();

        DisplayWindows(dockspaceId, viewIndex, doFocus, isActiveView);

        ViewportSelection.ClearGotoTarget();
    }

    // The window names, shared by ImGui.Begin and the default layout, which docks windows by name
    private static string SourceWindowName(int viewIndex) => $@"{LOC.Get("TAE_Editor_Source_Window")}##timeActEditor_SourceWindow_{viewIndex}";
    private static string SelectionWindowName(int viewIndex) => $@"{LOC.Get("TAE_Editor_Selection_Window")}##timeActEditor_SelectionWindow_{viewIndex}";
    private static string AnimationSelectionWindowName(int viewIndex) => $@"{LOC.Get("TAE_Editor_Animation_Selection_Window")}##timeActEditor_AnimationSelectionWindow_{viewIndex}";
    private static string GraphWindowName(int viewIndex) => $@"{LOC.Get("TAE_Editor_Graph_Window")}##timeActEditor_GraphWindow_{viewIndex}";
    private static string PropertiesWindowName(int viewIndex) => $@"{LOC.Get("TAE_Editor_Properties_Window")}##timeActEditor_PropertiesWindow_{viewIndex}";
    private static string ToolWindowName(int viewIndex) => $@"{LOC.Get("TAE_Editor_Tool_Window")}##timeActEditor_ToolWindow_{viewIndex}";

    // VulkanViewport and NullViewport name their window "<label>###<ID>", with the ID TimeActViewportWindow gives
    private static string ViewportWindowName(int viewIndex) => $"###TimeActViewport_{viewIndex}";

    /// <summary>
    /// The first time this view's dockspace is shown: the Source window over the Selection window in a narrow left
    /// column, then the Animation Selection and the Graph as columns, the viewport over the Properties window, and the
    /// Tools window on the right. Once the layout exists it is left alone. Call right before ImGui.DockSpace.
    /// </summary>
    public void BuildDefaultLayout(uint dockspaceId, int viewIndex)
    {
        if (!DockLayout.TryBegin(dockspaceId))
            return;

        DockLayout.Split(dockspaceId, ImGuiDir.Right, 0.22f, out var toolsId, out var restId);
        DockLayout.Split(restId, ImGuiDir.Left, 0.14f, out var leftId, out var middleId);
        DockLayout.Split(leftId, ImGuiDir.Up, 0.42f, out var sourceId, out var selectionId);
        DockLayout.Split(middleId, ImGuiDir.Right, 0.42f, out var viewportPropertiesId, out var animationsGraphId);
        DockLayout.Split(viewportPropertiesId, ImGuiDir.Up, 0.5f, out var viewportId, out var propertiesId);
        DockLayout.Split(animationsGraphId, ImGuiDir.Left, 0.3f, out var animationsId, out var graphId);

        DockLayout.Dock(SourceWindowName(viewIndex), sourceId);
        DockLayout.Dock(SelectionWindowName(viewIndex), selectionId);
        DockLayout.Dock(AnimationSelectionWindowName(viewIndex), animationsId);
        DockLayout.Dock(GraphWindowName(viewIndex), graphId);
        DockLayout.Dock(ViewportWindowName(viewIndex), viewportId);
        DockLayout.Dock(PropertiesWindowName(viewIndex), propertiesId);
        DockLayout.Dock(ToolWindowName(viewIndex), toolsId);

        DockLayout.Finish(dockspaceId);
    }

    private void DisplayWindows(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        // Source Window
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_TimeActEditorView);
        if (ImGui.Begin(SourceWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.TimeActEditor_SourceWindow);
                Editor.ViewHandler.ActiveView = this;
            }

            SourceWindow.Display(width, height);
        }

        ImGui.End();

        // Selection Window
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_TimeActEditorView);
        if (ImGui.Begin(SelectionWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.TimeActEditor_SelectionWindow);
                Editor.ViewHandler.ActiveView = this;
            }

            SelectionWindow.Display(width, height);
        }

        ImGui.End();

        // Animation Selection Window
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_TimeActEditorView);
        if (ImGui.Begin(AnimationSelectionWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.TimeActEditor_AnimationSelectionWindow);
                Editor.ViewHandler.ActiveView = this;
            }

            AnimationSelectionWindow.Display(width, height);
        }

        ImGui.End();

        // Graph Window
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_TimeActEditorView);
        if (ImGui.Begin(GraphWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.TimeActEditor_GraphWindow);
                Editor.ViewHandler.ActiveView = this;
            }

            GraphWindow.Display(width, height);
        }

        ImGui.End();

        // Viewport
        ViewportWindow.Display(dockspaceId);

        // Properties Window
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_TimeActEditorView);
        if (ImGui.Begin(PropertiesWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.TimeActEditor_PropertiesWindow);
                Editor.ViewHandler.ActiveView = this;
            }

            PropertiesWindow.Display(width, height);
        }

        ImGui.End();

        if (CFG.Current.Interface.Interface_TimeActEditor_ToolWindow)
        {
            // Tool Window
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref GUI.DockGroup_TimeActEditorView);
            if (ImGui.Begin(ToolWindowName(viewIndex), GUI.GetInnerWindowFlags()))
            {
                var width = ImGui.GetContentRegionAvail().X;
                var height = ImGui.GetContentRegionAvail().Y;

                if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
                {
                    FocusManager.SetFocus(EditorFocusContext.TimeActEditor_ToolWindow);
                    Editor.ViewHandler.ActiveView = this;
                }

                ToolWindow.Display(width, height);
            }

            ImGui.End();
        }
    }
}
