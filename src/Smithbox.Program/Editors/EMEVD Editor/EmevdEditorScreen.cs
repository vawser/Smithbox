using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Interface.CodeEditor;
using StudioCore.Keybinds;
using System.Numerics;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// The EMEVD Editor: event scripts as Scratch-style blocks, using Smithbox's own instruction layouts
/// (Assets/EMEVD/Layouts). P1: read-only flat blocks; see Claude/Documentation/EMEVD and ESD.md (EMEVD Editor) for
/// the phases.
/// </summary>
public class EmevdEditorScreen : EditorScreen
{
    private ProjectEntry Project;

    public EmevdViewHandler ViewHandler;

    /// <summary>The view the menus, shortcuts and commands act on</summary>
    public EmevdEditorView View => ViewHandler.ActiveView;

    public EmevdEditorScreen(ProjectEntry project)
    {
        Project = project;
        ViewHandler = new EmevdViewHandler(this, project);
    }

    public string EditorName => "EMEVD Editor##EmevdEditor";
    public string CommandEndpoint => "emevd";
    public string SaveType => "EMEVD";
    public string WindowName => "";
    public bool HasDocked { get; set; }

    private EmevdBank Bank => Project.Handler.EmevdData?.PrimaryBank;

    public void OnGUI(string[] commands)
    {
        MonitorShortcuts();
        ParseCommands(commands);

        if (ImGui.BeginMenuBar())
        {
            FileMenu();
            EditMenu();
            ViewMenu();

            ImGui.EndMenuBar();
        }

        var dsid = ImGui.GetID("DockSpace_EmevdEditor");
        GUI.KeepDockRatios(dsid);
        ViewHandler.Docking.Apply(dsid, ViewHandler.Views.Where(e => e != null).Select(e => e.ViewIndex));
        ImGui.DockSpace(dsid, new Vector2(0, 0), ImGuiDockNodeFlags.None, ref GUI.DockGroup_EmevdEditor);

        ViewHandler.HandleViews(dsid);
    }

    /// <summary>
    /// emevd/select/&lt;file&gt;[/&lt;event id&gt;[/&lt;instruction index&gt;]], e.g. emevd/select/m10_00_00_00/10000/3
    /// </summary>
    private void ParseCommands(string[] commands)
    {
        // emevd/search/<value>: every event use of a value (from the ESD Editor's flag links)
        if (commands != null && commands.Length >= 2 && commands[0] == "search" && Bank != null && View != null && long.TryParse(commands[1], out var value))
        {
            View.ToolWindow.SearchTool.SearchValue(value);
            return;
        }

        if (commands == null || commands.Length < 2 || commands[0] != "select" || Bank == null || View == null)
            return;

        var file = Bank.FindFile(commands[1]);
        if (file == null)
            return;

        View.Selection.SelectFile(file);
        View.FileList.ScrollToSelection = true;

        if (commands.Length > 2 && long.TryParse(commands[2], out var id) && file.EnsureLoaded())
        {
            var ev = file.FindEvent(id);
            var index = commands.Length > 3 && int.TryParse(commands[3], out var i) ? i : -1;

            if (ev != null)
                View.Selection.JumpTo(file, ev, index);
        }
    }

    private void MonitorShortcuts()
    {
        if (!FocusManager.IsInEmevdEditor())
            return;

        if (View == null)
            return;

        if (InputManager.IsPressed(KeybindID.Save))
            Save();

        // While typing in the Code window, Ctrl+Z / Ctrl+Y undo the typing
        if (!CodeEditorWidget.AnyActive)
        {
            if (View.ActionManager.CanUndo() && InputManager.IsPressed(KeybindID.Undo))
                Undo();

            if (View.ActionManager.CanRedo() && InputManager.IsPressed(KeybindID.Redo))
                Redo();
        }

        // Block edits: from the Script window, and not while typing in a box (Delete edits the text)
        if (FocusManager.Focus != EditorFocusContext.EmevdEditor_Script || ImGui.GetIO().WantTextInput)
            return;

        var s = View.Structure;

        if (InputManager.IsPressed(KeybindID.Delete))
            s.Delete();
        if (InputManager.IsPressed(KeybindID.Duplicate))
            s.Duplicate();
        if (InputManager.IsPressed(KeybindID.Copy))
            s.Copy();
        if (InputManager.IsPressed(KeybindID.Paste))
            s.Paste();
        if (InputManager.IsPressed(KeybindID.Reorder_Up))
            s.Step(false);
        if (InputManager.IsPressed(KeybindID.Reorder_Down))
            s.Step(true);
    }

    /// <summary>Applies text typed in any view's Code window and not yet applied (before a save, undo or redo)</summary>
    private void CommitScripts()
    {
        foreach (var view in ViewHandler.OpenViews)
            view.CodeView.CommitPending(true);
    }

    private void Undo()
    {
        CommitScripts();
        if (View.ActionManager.CanUndo())
            View.ActionManager.UndoAction();
    }

    private void Redo()
    {
        CommitScripts();
        if (View.ActionManager.CanRedo())
            View.ActionManager.RedoAction();
    }

    public void FileMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_File")}##fileMenuHeader"))
        {
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Save")}##saveAction", $"{InputManager.GetHint(KeybindID.Save)}"))
            {
                Save();
            }
            GUI.Tooltip(LOC.Get("EMEVD_Menubar_Save_TT"));

            ImGui.Separator();

            if (ImGui.MenuItem($"{LOC.Get("EMEVD_Merge_From_File_Action")}##emevdMergeFromFile"))
            {
                View.ToolWindow.MergeTool.MergeFromFile();
            }
            GUI.Tooltip(LOC.Get("EMEVD_Merge_From_File_Action_TT"));

            ImGui.Separator();

            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Allow_Unmodified_Save")}##allowUnmodifiedSave"))
            {
                CFG.Current.EmevdEditor.EmevdEditor_Allow_Unmodified_Save = !CFG.Current.EmevdEditor.EmevdEditor_Allow_Unmodified_Save;
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Allow_Unmodified_Save_TT"));
            GUI.ShowActiveStatus(CFG.Current.EmevdEditor.EmevdEditor_Allow_Unmodified_Save);

            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Allow_Automatic_Save")}##allowAutomaticSave"))
            {
                CFG.Current.EmevdEditor.EmevdEditor_Allow_Automatic_Save = !CFG.Current.EmevdEditor.EmevdEditor_Allow_Automatic_Save;
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Allow_Automatic_Save_TT"));
            GUI.ShowActiveStatus(CFG.Current.EmevdEditor.EmevdEditor_Allow_Automatic_Save);

            ImGui.EndMenu();
        }
    }

    public void EditMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_Edit")}##editMenuHeader"))
        {
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Undo")}##undoAction", $"{InputManager.GetHint(KeybindID.Undo)}", false, View.ActionManager.CanUndo()))
            {
                Undo();
            }

            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Redo")}##redoAction", $"{InputManager.GetHint(KeybindID.Redo)}", false, View.ActionManager.CanRedo()))
            {
                Redo();
            }

            ImGui.Separator();
            EmevdBlockView.EditItems(View.Structure);

            ImGui.Separator();
            if (ImGui.BeginMenu($"{LOC.Get("EMEVD_Event_Menu")}##emevdEventSubmenu"))
            {
                View.EventCommands.MenuItems();
                ImGui.EndMenu();
            }

            ImGui.EndMenu();
        }
    }

    public void ViewMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_View")}##viewMenuHeader"))
        {
            DockLayout.ResetLayoutMenuItem();

            if (ImGui.MenuItem($"{LOC.Get("EMEVD_View_Toggle_Structured")}##structuredToggle"))
            {
                CFG.Current.EmevdEditor.EmevdEditor_Structured_View = !CFG.Current.EmevdEditor.EmevdEditor_Structured_View;
            }
            GUI.Tooltip(LOC.Get("EMEVD_View_Toggle_Structured_TT"));
            GUI.ShowActiveStatus(CFG.Current.EmevdEditor.EmevdEditor_Structured_View);

            if (ImGui.MenuItem($"{LOC.Get("EMEVD_View_Toggle_Arg_Names")}##argNamesToggle"))
            {
                CFG.Current.EmevdEditor.EmevdEditor_Show_Arg_Names = !CFG.Current.EmevdEditor.EmevdEditor_Show_Arg_Names;
            }
            GUI.Tooltip(LOC.Get("EMEVD_View_Toggle_Arg_Names_TT"));
            GUI.ShowActiveStatus(CFG.Current.EmevdEditor.EmevdEditor_Show_Arg_Names);

            if (ImGui.MenuItem($"{LOC.Get("EMEVD_Comments_Toggle")}##commentsToggle"))
            {
                CFG.Current.EmevdEditor.EmevdEditor_Show_Comments = !CFG.Current.EmevdEditor.EmevdEditor_Show_Comments;
            }
            GUI.Tooltip(LOC.Get("EMEVD_Comments_Toggle_TT"));
            GUI.ShowActiveStatus(CFG.Current.EmevdEditor.EmevdEditor_Show_Comments);

            // DS2 / SotFS: MustSub calls shown as the SpEffectMustSub event they run
            if (Project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S)
            {
                if (ImGui.MenuItem($"{LOC.Get("EMEVD_View_Toggle_Inline_MustSub")}##inlineMustSubToggle"))
                {
                    CFG.Current.EmevdEditor.EmevdEditor_Inline_MustSub_Calls = !CFG.Current.EmevdEditor.EmevdEditor_Inline_MustSub_Calls;
                }
                GUI.Tooltip(LOC.Get("EMEVD_View_Toggle_Inline_MustSub_TT"));
                GUI.ShowActiveStatus(CFG.Current.EmevdEditor.EmevdEditor_Inline_MustSub_Calls);
            }

            ImGui.Separator();

            var structured = CFG.Current.EmevdEditor.EmevdEditor_Structured_View && View.BlockView.CurrentScript != null;
            if (ImGui.MenuItem($"{LOC.Get("EMEVD_View_Collapse_All")}##collapseAll", "", false, structured))
                View.BlockView.SetAllCollapsed(true);
            GUI.Tooltip(LOC.Get("EMEVD_View_Collapse_All_TT"));

            if (ImGui.MenuItem($"{LOC.Get("EMEVD_View_Expand_All")}##expandAll", "", false, structured))
                View.BlockView.SetAllCollapsed(false);
            GUI.Tooltip(LOC.Get("EMEVD_View_Expand_All_TT"));

            ImGui.Separator();

            if (ImGui.MenuItem($"{LOC.Get("EMEVD_View_Toggle_Tools")}##toolWindowToggle"))
            {
                CFG.Current.Interface.Interface_EmevdEditor_ToolWindow = !CFG.Current.Interface.Interface_EmevdEditor_ToolWindow;
            }
            GUI.Tooltip(LOC.Get("EMEVD_View_Toggle_Tools_TT"));
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_EmevdEditor_ToolWindow);

            // Code window: the file as a script
            if (ImGui.MenuItem($"{LOC.Get("EMEVD_View_Toggle_Code")}##codeWindowToggle"))
            {
                CFG.Current.Interface.Interface_EmevdEditor_CodeWindow = !CFG.Current.Interface.Interface_EmevdEditor_CodeWindow;
            }
            GUI.Tooltip(LOC.Get("EMEVD_View_Toggle_Code_TT"));
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_EmevdEditor_CodeWindow);

            ImGui.Separator();

            ViewHandler.DisplayMenu();

            ImGui.EndMenu();
        }
    }

    public BackgroundSave Saves => Bank?.Saves;

    public List<string> GetUnsavedFiles()
    {
        // A save that has just been written still lists its files until it is completed
        Saves?.Poll();
        return Bank?.GetDirtyFiles() ?? new();
    }

    public void SaveUnsaved()
    {
        CommitScripts();
        Bank?.SaveAllDirty(wait: true, OnSaved);
        Smithbox.Instance.SaveConfiguration();
    }

    // Comments are anchored by instruction index, so they're written once the files they're on match the saved ones
    private void OnSaved() => Project.Handler.EmevdData?.Comments?.OnSaved();

    public void Save()
    {
        Save(false);
    }

    /// <summary>
    /// Saves every .emevd with unsaved changes. With Allow Unmodified Save, the selected file is written even if it
    /// has none (useful to check a save reproduces the game's file).
    /// </summary>
    /// <param name="wait">Return once the files are written, rather than writing them in the background</param>
    public void Save(bool autoSave = false, bool wait = false)
    {
        // An automatic save can wait for the next one
        if (autoSave && Saves?.IsWriting == true)
            return;

        // An automatic save doesn't apply the script while it is being typed in
        if (!autoSave || !CodeEditorWidget.AnyActive)
            CommitScripts();

        var bank = Bank;

        if (bank != null && (!autoSave || CFG.Current.EmevdEditor.EmevdEditor_Allow_Automatic_Save))
        {
            bank.Saves.Finish();

            var selected = View?.Selection.SelectedFile;

            if (!autoSave && selected is { IsLoaded: true, IsDirty: false } && CFG.Current.EmevdEditor.EmevdEditor_Allow_Unmodified_Save)
                selected.IsDirty = true;

            if (bank.GetDirtyFiles().Count == 0)
            {
                if (!autoSave)
                    Smithbox.Log(this, LOC.Get("EDITOR_Data_Skip_File_Save", selected?.Name ?? LOC.Get("EMEVD_Editor_Stub")));

                // An undo back to the saved state leaves a comment change waiting with nothing to save
                OnSaved();
            }
            else
            {
                bank.SaveAllDirty(wait, OnSaved);
            }
        }

        Smithbox.Instance.SaveConfiguration();
    }

    public void OnDefocus()
    {
    }

    /// <summary>
    /// Back / Forward: the active view's file, event and instruction (emevd/select/{file}[/{eventId}[/{instrIndex}]])
    /// </summary>
    public EditorLocation CurrentLocation()
    {
        var selection = ViewHandler?.ActiveView?.Selection;
        var file = selection?.SelectedFile;
        if (file?.Name == null)
            return null;

        var ev = selection.SelectedEvent;
        if (ev == null)
            return new EditorLocation(["emevd", "select", file.Name], file.Name);

        if (selection.InstructionIndex >= 0)
        {
            return new EditorLocation(
                ["emevd", "select", file.Name, $"{ev.ID}", $"{selection.InstructionIndex}"],
                LOC.Get("NAV_DAT_Emevd_Instruction", ev.ID, selection.InstructionIndex, file.Name));
        }

        return new EditorLocation(["emevd", "select", file.Name, $"{ev.ID}"],
            LOC.Get("NAV_DAT_Emevd_Event", ev.ID, file.Name));
    }
}
