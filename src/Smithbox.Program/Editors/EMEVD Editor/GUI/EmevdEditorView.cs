using Hexa.NET.ImGui;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// The editor's windows: Files, Events, Script (the block view), Code (the file as a script) and Properties
/// </summary>
public class EmevdEditorView
{
    public EmevdEditorScreen Editor;
    public ProjectEntry Project;

    public EmevdSelection Selection;

    public EmevdFileList FileList;
    public EmevdEventList EventList;
    public EmevdBlockView BlockView;
    public EmevdCodeView CodeView;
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
        CodeView = new(this);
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

    /// <summary>
    /// The first time this view's dockspace is shown: the Files over the Events on the left, the Script in the
    /// middle with the Properties beside it, and the Tools window on the right. Once the layout exists it is left
    /// alone. Call right before ImGui.DockSpace. The windows are named "&lt;label&gt;###&lt;id&gt;_&lt;view&gt;"
    /// (see Window), so they dock by the part from ###.
    /// </summary>
    public void BuildDefaultLayout(uint dockspaceId)
    {
        if (!DockLayout.TryBegin(dockspaceId))
            return;

        DockLayout.Split(dockspaceId, ImGuiDir.Right, 0.18f, out var toolsId, out var restId);
        DockLayout.Split(restId, ImGuiDir.Left, 0.26f, out var leftId, out var middleId);
        DockLayout.Split(leftId, ImGuiDir.Up, 0.23f, out var filesId, out var eventsId);
        DockLayout.Split(middleId, ImGuiDir.Right, 0.39f, out var propertiesId, out var scriptId);

        DockLayout.Dock($"###emevdEditor_Files_{ViewIndex}", filesId);
        DockLayout.Dock($"###emevdEditor_Events_{ViewIndex}", eventsId);
        DockLayout.Dock($"###emevdEditor_Script_{ViewIndex}", scriptId);
        DockLayout.Dock($"###emevdEditor_CodeWindow_{ViewIndex}", scriptId);
        DockLayout.Dock($"###emevdEditor_Properties_{ViewIndex}", propertiesId);
        DockLayout.Dock($"###emevdEditor_Tools_{ViewIndex}", toolsId);

        DockLayout.Finish(dockspaceId);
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
        if (CFG.Current.Interface.Interface_EmevdEditor_CodeWindow)
            Window("EMEVD_Window_Code", "emevdEditor_CodeWindow", EditorFocusContext.EmevdEditor_Code, ScriptDockId != 0 ? ScriptDockId : dockspaceId, CodeView.Draw);
        Window("EMEVD_Window_Properties", "emevdEditor_Properties", EditorFocusContext.EmevdEditor_Properties, dockspaceId, Properties.Draw);
        if (CFG.Current.Interface.Interface_EmevdEditor_ToolWindow)
            Window("EMEVD_Window_Tools", "emevdEditor_Tools", EditorFocusContext.EmevdEditor_Tools, dockspaceId, ToolWindow.Draw, GUI.GetInnerWindowFlags());

        EventCommands.DisplayPopups();

        // Structural edits change the tree the windows draw from, so they run once every window is drawn
        Structure.Flush();

        // A script apply from the Code window, likewise
        CodeView.Flush();
    }

    /// <summary>
    /// The dock node the Script window is in (0 when it floats), as of this frame: the Code window docks there, as a
    /// tab beside it, the first time it is shown (also in layouts made before the Code window existed).
    /// </summary>
    private uint ScriptDockId;

    private void Window(string titleKey, string id, EditorFocusContext focus, uint dockspaceId, Action draw, ImGuiWindowFlags? flags = null)
    {
        // Only when the window has no saved place yet
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_EmevdEditorView);

        var open = ImGui.Begin($"{LOC.Get(titleKey)}###{id}_{ViewIndex}", flags ?? GUI.GetInnerWindowFlags());
        if (id == "emevdEditor_Script")
            ScriptDockId = ImGui.GetWindowDockID();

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
