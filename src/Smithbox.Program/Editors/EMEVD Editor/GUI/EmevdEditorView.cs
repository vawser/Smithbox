using Hexa.NET.ImGui;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// The editor's windows: Files, Events, Script (the block view) and Properties
/// </summary>
public class EmevdEditorView
{
    public EmevdEditorScreen Editor;
    public ProjectEntry Project;

    public EmevdSelection Selection;

    public EmevdFileList FileList;
    public EmevdEventList EventList;
    public EmevdBlockView BlockView;
    public EmevdProperties Properties;

    public ActionManager ActionManager = new();
    public EmevdInput Input = new();
    public EmevdArgEditor ArgEditor;
    public EmevdStructureEditor Structure;
    public EmevdToolWindow ToolWindow;
    public EmevdEventCommands EventCommands;
    public EmevdRoleLinks RoleLinks;
    public EmevdTemplateLibrary Templates;

    /// <summary>EMEVD Merge's analysis (Claude/Documentation/EMEVD Merge Plan.md §7); drained every frame</summary>
    public EmevdMergeAnalyser MergeAnalyser;

    public int ViewIndex;

    public EmevdEditorView(EmevdEditorScreen editor, ProjectEntry project, int viewIndex)
    {
        Editor = editor;
        Project = project;
        ViewIndex = viewIndex;

        Selection = new(this);

        FileList = new(this);
        EventList = new(this);
        BlockView = new(this);
        Properties = new(this);
        ArgEditor = new(this);
        Structure = new(this);

        // Before the Tools window: its Merge tool listens for results
        MergeAnalyser = new(project);
        ToolWindow = new(this);
        EventCommands = new(this);
        RoleLinks = new(this);
        Templates = new(this);

        // Undo/redo of a structural edit can shorten the event under the selection, in this view or in another one
        // showing the same event (the views share the files)
        ActionManager.ActionPerformed += () =>
        {
            foreach (var view in Editor.ViewHandler?.OpenViews ?? [this])
                view.Selection.Validate();
        };
    }

    /// <summary>Runs an edit through the undo stack, unless it would change nothing</summary>
    public void Edit(EditorAction action)
    {
        if (action is IEmevdEdit { HasEffect: false })
            return;

        ActionManager.ExecuteAction(action);
    }

    public void Display(uint dockspaceId)
    {
        if (Project.Handler.EmevdData?.PrimaryBank == null)
            return;

        // Merge results arrive while the panel is closed too
        MergeAnalyser.ProcessPending();

        Window("EMEVD_Window_Files", "emevdEditor_Files", EditorFocusContext.EmevdEditor_FileList, dockspaceId, FileList.Draw);
        Window("EMEVD_Window_Events", "emevdEditor_Events", EditorFocusContext.EmevdEditor_EventList, dockspaceId, EventList.Draw);
        Window("EMEVD_Window_Script", "emevdEditor_Script", EditorFocusContext.EmevdEditor_Script, dockspaceId, BlockView.Draw);
        Window("EMEVD_Window_Properties", "emevdEditor_Properties", EditorFocusContext.EmevdEditor_Properties, dockspaceId, Properties.Draw);
        if (CFG.Current.Interface.Interface_EmevdEditor_ToolWindow)
            Window("EMEVD_Window_Tools", "emevdEditor_Tools", EditorFocusContext.EmevdEditor_Tools, dockspaceId, ToolWindow.Draw, GUI.GetInnerWindowFlags());

        EventCommands.DisplayPopups();

        // Structural edits change the tree the windows draw from, so they run once every window is drawn
        Structure.Flush();
    }

    private void Window(string titleKey, string id, EditorFocusContext focus, uint dockspaceId, Action draw, ImGuiWindowFlags? flags = null)
    {
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_EmevdEditorView);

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
