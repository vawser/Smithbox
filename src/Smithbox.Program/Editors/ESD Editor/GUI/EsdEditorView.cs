using Hexa.NET.ImGui;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// The editor's windows: Files, Machines, States (the block view) and Properties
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
        Links = new(this);
        // Before the Tools window: its Merge tool (P5) subscribes to the analyser
        MergeAnalyser = new(project);
        ToolWindow = new(this);
    }

    /// <summary>ESD Merge's analysis, run off the UI thread and drained here every frame</summary>
    public EsdMergeAnalyser MergeAnalyser;

    // The selected ESD's machines as last drawn: a merge (or its undo) swaps them, so a selected item may be gone
    private object LastStateGroups;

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
        Window("ESD_Window_Properties", "esdEditor_Properties", EditorFocusContext.EsdEditor_Properties, dockspaceId, Properties.Draw);
        if (CFG.Current.Interface.Interface_EsdEditor_ToolWindow)
            Window("ESD_Window_Tools", "esdEditor_Tools", EditorFocusContext.EsdEditor_Tools, dockspaceId, ToolWindow.Draw, GUI.GetInnerWindowFlags());

        // Edits change the lists the windows draw from, so they run once every window is drawn
        Commands.Flush();
    }

    private void Window(string titleKey, string id, EditorFocusContext focus, uint dockspaceId, Action draw, ImGuiWindowFlags? flags = null)
    {
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_EsdEditorView);

        if (ImGui.Begin($"{LOC.Get(titleKey)}###{id}_{ViewIndex}", flags ?? GUI.GetInnerWindowFlags()))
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
