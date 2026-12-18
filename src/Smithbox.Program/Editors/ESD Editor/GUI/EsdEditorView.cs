using Hexa.NET.ImGui;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// The editor's windows: Files, Machines, States (the block view), Code (the file as a script) and Properties
/// </summary>
public class EsdEditorView
{
    public EsdEditorScreen Editor;
    public ProjectEntry Project;

    public EsdSelection Selection;

    public EsdFileList FileList;
    public EsdMachineList MachineList;
    public EsdStateView StateView;
    public EsdProperties Properties;
    public EsdToolWindow ToolWindow;
    public EsdCodeView CodeView;
    public EsdRoleLinks Links;

    public ActionManager ActionManager = new();
    public EsdEditCommands Commands;

    public int ViewIndex;

    public EsdEditorView(EsdEditorScreen editor, ProjectEntry project, int viewIndex)
    {
        Editor = editor;
        Project = project;
        ViewIndex = viewIndex;

        Selection = new(this);

        FileList = new(this);
        MachineList = new(this);
        StateView = new(this);
        Properties = new(this);
        Commands = new(this);
        CodeView = new(this);
        Links = new(this);
        // Before the Tools window: its Merge tool (P5) subscribes to the analyser
        MergeAnalyser = new(project);
        ToolWindow = new(this);
    }

    /// <summary>ESD Merge's analysis, run off the UI thread and drained here every frame</summary>
    public EsdMergeAnalyser MergeAnalyser;

    // The selected ESD's machines as last drawn: a merge (or its undo) swaps them, so a selected item may be gone
    private object LastStateGroups;

    /// <summary>
    /// The first time this view's dockspace is shown: the Files over the Machines on the left, the States in the
    /// middle, the Properties beside them, and the Tools window on the right. Once the layout exists it is left alone.
    /// Call right before ImGui.DockSpace. The windows are named "&lt;label&gt;###&lt;id&gt;_&lt;view&gt;" (see
    /// Window), so they dock by the part from ###.
    /// </summary>
    public void BuildDefaultLayout(uint dockspaceId)
    {
        if (!DockLayout.TryBegin(dockspaceId))
            return;

        DockLayout.Split(dockspaceId, ImGuiDir.Right, 0.23f, out var toolsId, out var restId);
        DockLayout.Split(restId, ImGuiDir.Right, 0.26f, out var propertiesId, out var middleId);
        DockLayout.Split(middleId, ImGuiDir.Left, 0.35f, out var leftId, out var statesId);
        DockLayout.Split(leftId, ImGuiDir.Up, 0.3f, out var filesId, out var machinesId);

        DockLayout.Dock($"###esdEditor_Files_{ViewIndex}", filesId);
        DockLayout.Dock($"###esdEditor_Machines_{ViewIndex}", machinesId);
        DockLayout.Dock($"###esdEditor_States_{ViewIndex}", statesId);
        DockLayout.Dock($"###esdEditor_CodeWindow_{ViewIndex}", statesId);
        DockLayout.Dock($"###esdEditor_Properties_{ViewIndex}", propertiesId);
        DockLayout.Dock($"###esdEditor_Tools_{ViewIndex}", toolsId);

        DockLayout.Finish(dockspaceId);
    }

    public void Display(uint dockspaceId)
    {
        if (Project.Handler.EsdData?.PrimaryBank == null)
            return;

        MergeAnalyser.ProcessPending();

        var groups = Selection.SelectedFile?.Esd?.StateGroups;
        if (!ReferenceEquals(groups, LastStateGroups))
        {
            if (LastStateGroups != null && groups != null)
                Selection.ClearItem();
            LastStateGroups = groups;
        }

        // An undo or redo can take the selected ESD out of its binder, or the binder / loose file out of the list (a
        // duplicate undone, a delete redone)
        if (Selection.SelectedContainer is { } container && !Project.Handler.EsdData.PrimaryBank.Containers.Contains(container))
            Selection.SelectContainer(null);
        if (Selection.SelectedFile is { } selected && !selected.Container.Files.Contains(selected))
            Selection.SelectFile(null);

        Window("ESD_Window_Files", "esdEditor_Files", EditorFocusContext.EsdEditor_FileList, dockspaceId, FileList.Draw);
        Window("ESD_Window_Machines", "esdEditor_Machines", EditorFocusContext.EsdEditor_MachineList, dockspaceId, MachineList.Draw);
        Window("ESD_Window_States", "esdEditor_States", EditorFocusContext.EsdEditor_States, dockspaceId, StateView.Draw);
        if (CFG.Current.Interface.Interface_EsdEditor_CodeWindow)
            Window("ESD_Window_Code", "esdEditor_CodeWindow", EditorFocusContext.EsdEditor_Code, StatesDockId != 0 ? StatesDockId : dockspaceId, CodeView.Draw);
        Window("ESD_Window_Properties", "esdEditor_Properties", EditorFocusContext.EsdEditor_Properties, dockspaceId, Properties.Draw);
        if (CFG.Current.Interface.Interface_EsdEditor_ToolWindow)
            Window("ESD_Window_Tools", "esdEditor_Tools", EditorFocusContext.EsdEditor_Tools, dockspaceId, ToolWindow.Draw, GUI.GetInnerWindowFlags());

        // Edits change the lists the windows draw from, so they run once every window is drawn
        Commands.Flush();
    }

    /// <summary>
    /// The dock node the States window is in (0 when it floats), as of this frame: the Code window docks there, as a
    /// tab beside it, the first time it is shown (also when the layout was made before the Code window existed). Its id
    /// is esdEditor_CodeWindow, not esdEditor_Code, so a first build's saved position for it (in the dockspace root) is
    /// not reused.
    /// </summary>
    private uint StatesDockId;

    private void Window(string titleKey, string id, EditorFocusContext focus, uint dockId, Action draw, ImGuiWindowFlags? flags = null)
    {
        // Only when the window has no saved place yet
        ImGui.SetNextWindowDockID(dockId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_EsdEditorView);

        var open = ImGui.Begin($"{LOC.Get(titleKey)}###{id}_{ViewIndex}", flags ?? GUI.GetInnerWindowFlags());
        if (id == "esdEditor_States")
            StatesDockId = ImGui.GetWindowDockID();

        if (open)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(focus);
                Editor.ViewHandler.ActiveView = this;
            }

            draw();
        }

        ImGui.End();
    }
}
