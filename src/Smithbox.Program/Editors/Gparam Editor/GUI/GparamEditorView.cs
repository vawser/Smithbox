using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using StudioCore.Renderer;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Editors.GparamEditor;

public class GparamEditorView : IEditorView
{
    public GparamEditorScreen Editor;
    public ProjectEntry Project;

    public ActionManager ActionManager = new();

    /// <summary>The open files' groups and fields against the game's copies, for the list colours</summary>
    public GparamVanillaCompare VanillaCompare;

    public Sdl2Window Window;
    public GraphicsDevice Device;
    public RenderScene RenderScene;

    public ViewportActionManager ViewportActionManager = new();
    public ViewportSelection ViewportSelection = new();

    public GparamUniverse Universe;
    public GparamViewportWindow ViewportWindow;

    // Viewport tools
    public GparamViewportPreviewTool ViewportPreviewTool;
    public ViewportRenderingTool RenderingTool;
    public ViewportGridTool GridTool;

    public int ViewIndex;

    public GparamSelection Selection;

    public GparamPropertyEditor PropertyEditor;

    public GparamFileList FileListView;
    public GparamGroupList GroupListView;
    public GparamFieldList FieldListView;
    public GparamValueList FieldValueListView;
    public GparamToolView ToolView;

    public GparamEditorView(GparamEditorScreen editor, ProjectEntry project, int imguiId)
    {
        Editor = editor;
        Project = project;

        ViewIndex = imguiId;

        Window = Smithbox.Instance._context.Window;
        Device = Smithbox.Instance._context.Device;
        RenderScene = new();

        Selection = new GparamSelection(this, Project);

        PropertyEditor = new GparamPropertyEditor(this, Project);

        FileListView = new GparamFileList(this, Project);
        GroupListView = new GparamGroupList(this, Project);
        FieldListView = new GparamFieldList(this, Project);
        FieldValueListView = new GparamValueList(this, Project);
        Universe = new GparamUniverse(this, Project);
        ViewportWindow = new GparamViewportWindow(this, Project);

        // An edit, or its undo, changes the lighting the viewport shows
        ActionManager.ActionPerformed += ViewportWindow.MarkLightingDirty;

        // So a list drawn later in the same frame as an edit doesn't act on stale indices
        ActionManager.ActionPerformed += Selection.Reconcile;

        // Group and field colours against the game's file, worked out again after every edit, undo and redo
        VanillaCompare = new GparamVanillaCompare(Project);
        ActionManager.ActionPerformed += VanillaCompare.Invalidate;

        ViewportPreviewTool = new GparamViewportPreviewTool(this, Project);
        RenderingTool = new ViewportRenderingTool(() => ViewportWindow?.Viewport as VulkanViewport);
        GridTool = new ViewportGridTool(ViewportGridEditor.Gparam, () => ViewportWindow?.Viewport as VulkanViewport);

        ToolView = new GparamToolView(this, Project);
    }

    /// <summary>
    /// Releases the view's viewport (its render pipeline's GPU targets, passes and queues, gizmos and grids), with its
    /// selection and history, once the view has been closed and its map unloaded. Also called when the project
    /// closes. The view must not be displayed or updated afterwards.
    /// </summary>
    public void Dispose()
    {
        ViewportSelection.ClearSelection();
        ViewportActionManager.Clear();

        (ViewportWindow?.Viewport as VulkanViewport)?.Dispose();
    }

    // The Tools window's name, shared by ImGui.Begin and the default layout, which docks windows by name. The list
    // windows are named "<label>###gparamEditor_...", so they dock by the part from ###.
    private static string ToolWindowName(int viewIndex) => $@"{LOC.Get("GPARAM_Editor_Tools")}##gparamEditor_ToolWindow_{viewIndex}";

    /// <summary>
    /// The first time this view's dockspace is shown: the File, Group and Field lists as columns on the left, the
    /// Value list in the middle, and the viewport over the Tools window on the right. Once the layout exists it is
    /// left alone. Call right before ImGui.DockSpace.
    /// </summary>
    public void BuildDefaultLayout(uint dockspaceId, int viewIndex)
    {
        if (!DockLayout.TryBegin(dockspaceId))
            return;

        DockLayout.Split(dockspaceId, ImGuiDir.Right, 0.3f, out var rightId, out var restId);
        DockLayout.Split(rightId, ImGuiDir.Up, 0.5f, out var viewportId, out var toolsId);
        DockLayout.Split(restId, ImGuiDir.Left, 0.55f, out var listsId, out var valuesId);
        DockLayout.Split(listsId, ImGuiDir.Left, 0.33f, out var filesId, out var groupsFieldsId);
        DockLayout.Split(groupsFieldsId, ImGuiDir.Left, 0.5f, out var groupsId, out var fieldsId);

        DockLayout.Dock($"###gparamEditor_FileList_{viewIndex}", filesId);
        DockLayout.Dock($"###gparamEditor_GroupList_{viewIndex}", groupsId);
        DockLayout.Dock($"###gparamEditor_FieldList_{viewIndex}", fieldsId);
        DockLayout.Dock($"###gparamEditor_FieldValueList_{viewIndex}", valuesId);

        // VulkanViewport and NullViewport name their window "<label>###<ID>", with the ID GparamViewportWindow gives
        DockLayout.Dock($"###GparamViewport_{viewIndex}", viewportId);
        DockLayout.Dock(ToolWindowName(viewIndex), toolsId);

        DockLayout.Finish(dockspaceId);
    }

    public void Display(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        // Re-find the selection's indices from its keys before anything draws. Done every frame rather than on this
        // view's ActionPerformed, as edits from another view, the quick edit or an import change the data too.
        Selection.Reconcile();

        // Files
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_GparamEditorView);
        if (ImGui.Begin($@"{LOC.Get("GPARAM_Editor_File_List")}###gparamEditor_FileList_{viewIndex}", GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.GparamEditor_FileList);
                Editor.ViewHandler.ActiveView = this;
            }

            FileListView.Display();
        }

        ImGui.End();

        // Groups
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_GparamEditorView);
        if (ImGui.Begin($@"{LOC.Get("GPARAM_Editor_Group_List")}###gparamEditor_GroupList_{viewIndex}", GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.GparamEditor_GroupList);
                Editor.ViewHandler.ActiveView = this;
            }

            GroupListView.Display();
        }

        ImGui.End();

        // Fields
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_GparamEditorView);
        if (ImGui.Begin($@"{LOC.Get("GPARAM_Editor_Field_List")}###gparamEditor_FieldList_{viewIndex}", GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.GparamEditor_FieldList);
                Editor.ViewHandler.ActiveView = this;
            }

            FieldListView.Display();
        }

        ImGui.End();

        // Field Values
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_GparamEditorView);
        if (ImGui.Begin($@"{LOC.Get("GPARAM_Editor_Value_List")}###gparamEditor_FieldValueList_{viewIndex}", GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.GparamEditor_Properties);
                Editor.ViewHandler.ActiveView = this;
            }

            FieldValueListView.Display();
        }

        ImGui.End();

        // Viewport
        ViewportWindow.Display(dockspaceId);

        if (CFG.Current.Interface.Interface_GparamEditor_ToolWindow)
        {
            // Tools
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref GUI.DockGroup_GparamEditorView);
            if (ImGui.Begin(ToolWindowName(viewIndex), GUI.GetInnerWindowFlags()))
            {
                var width = ImGui.GetContentRegionAvail().X;
                var height = ImGui.GetContentRegionAvail().Y;

                if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
                {
                    FocusManager.SetFocus(EditorFocusContext.GparamEditor_Tools);
                    Editor.ViewHandler.ActiveView = this;
                }

                ToolView.Display();
            }

            ImGui.End();
        }

        // Paste Special and the Replace All confirmation: drawn here, outside the list windows, as any list's menu,
        // the Edit menu or a key can open them
        ToolView.DataTransferTool.Commands.DisplayPopups();

        // A finished merge analysis arrives even while the Tools window or its Merge section is closed
        ToolView.MergeTool.ProcessPending();
    }
}
