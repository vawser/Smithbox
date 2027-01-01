using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Interface.CodeEditor;
using StudioCore.Keybinds;
using System.Numerics;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// The ESD Editor: EzState machines (NPC talk, character, menu, DS2 AI/event scripts) as blocks, with names from
/// Smithbox's catalogue (Assets/ESD/Catalogues, from ESDLang's documentation, used with permission). P2: the state
/// view edits values, targets, commands, transitions and states, with undo and save; see
/// Claude/Documentation/EMEVD and ESD.md (ESD Editor) for the phases.
/// </summary>
public class EsdEditorScreen : EditorScreen
{
    private ProjectEntry Project;

    public EsdViewHandler ViewHandler;

    /// <summary>The view the menus, shortcuts and commands act on</summary>
    public EsdEditorView View => ViewHandler.ActiveView;

    public EsdEditorScreen(ProjectEntry project)
    {
        Project = project;
        ViewHandler = new EsdViewHandler(this, project);
    }

    public string EditorName => "ESD Editor##EsdEditor";
    public string CommandEndpoint => "esd";
    public string SaveType => "ESD";
    public string WindowName => "";
    public bool HasDocked { get; set; }

    private EsdBank Bank => Project.Handler.EsdData?.PrimaryBank;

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

        var dsid = ImGui.GetID("DockSpace_EsdEditor");
        GUI.KeepDockRatios(dsid);
        ViewHandler.Docking.Apply(dsid, ViewHandler.Views.Where(e => e != null).Select(e => e.ViewIndex));
        ImGui.DockSpace(dsid, new Vector2(0, 0), ImGuiDockNodeFlags.None, ref GUI.DockGroup_EsdEditor);

        ViewHandler.HandleViews(dsid);
    }

    /// <summary>
    /// esd/select/&lt;container&gt;[/&lt;esd&gt;[/&lt;machine id&gt;]], e.g.
    /// esd/select/m10_00_00_00.talkesdbnd/t100000/1 or esd/select/c0000//1 for a loose file
    /// </summary>
    private void ParseCommands(string[] commands)
    {
        // esd/search/<value>: every ESD use of an event flag (from the EMEVD Editor's flag links)
        if (commands != null && commands.Length >= 2 && commands[0] == "search" && Bank != null && View != null && long.TryParse(commands[1], out var flag))
        {
            View.ToolWindow.SearchTool.SearchValue(flag, true);
            return;
        }

        if (commands == null || commands.Length < 2 || commands[0] != "select" || Bank == null || View == null)
            return;

        var container = Bank.FindContainer(commands[1]);
        if (container == null || !container.EnsureLoaded())
            return;

        View.Selection.SelectContainer(container);
        View.FileList.ScrollToSelection = true;

        if (commands.Length > 2 && !string.IsNullOrEmpty(commands[2]))
        {
            var file = container.Files.FirstOrDefault(f => f.Name.Equals(commands[2], StringComparison.OrdinalIgnoreCase));
            if (file != null)
                View.Selection.SelectFile(file);
        }

        if (commands.Length > 3 && long.TryParse(commands[3], out var machine))
            View.Selection.SelectMachine(machine);
    }

    private void MonitorShortcuts()
    {
        if (!FocusManager.IsInEsdEditor())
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

        // Block edits: from the States window, and not while typing in a box (Delete edits the text)
        if (FocusManager.Focus != EditorFocusContext.EsdEditor_States || ImGui.GetIO().WantTextInput)
            return;

        if (InputManager.IsPressed(KeybindID.Delete))
            View.Commands.Delete();
        if (InputManager.IsPressed(KeybindID.Duplicate))
            View.Commands.Duplicate();
        if (InputManager.IsPressed(KeybindID.Reorder_Up))
            View.Commands.Move(-1);
        if (InputManager.IsPressed(KeybindID.Reorder_Down))
            View.Commands.Move(1);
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
            var dirty = Bank?.GetDirtyFiles().Count ?? 0;
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Save")}##saveAction", $"{InputManager.GetHint(KeybindID.Save)}", false, dirty > 0))
                Save();
            GUI.Tooltip(LOC.Get("ESD_Menubar_Save_TT", dirty));

            ImGui.Separator();

            if (ImGui.MenuItem($"{LOC.Get("ESD_Merge_From_File_Action")}##esdMergeFromFile", "", false, View != null && Bank != null))
                View?.ToolWindow.MergeTool.MergeFromFile();
            GUI.Tooltip(LOC.Get("ESD_Merge_From_File_Action_TT"));

            ImGui.EndMenu();
        }
    }

    public void EditMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_Edit")}##editMenuHeader"))
        {
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Undo")}##undoAction", $"{InputManager.GetHint(KeybindID.Undo)}", false, View.ActionManager.CanUndo()))
                Undo();

            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Redo")}##redoAction", $"{InputManager.GetHint(KeybindID.Redo)}", false, View.ActionManager.CanRedo()))
                Redo();

            ImGui.Separator();

            // The selected block's own menu (the same as right-clicking it)
            var row = View.Commands.SelectedRow;
            if (row != null)
                View.Commands.ContextMenu(row);
            else
                ImGui.TextDisabled(LOC.Get("ESD_Edit_Select_Block"));

            ImGui.EndMenu();
        }
    }

    public void ViewMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_View")}##viewMenuHeader"))
        {
            DockLayout.ResetLayoutMenuItem();

            // Structured view (the States window as if / else blocks)
            if (ImGui.MenuItem($"{LOC.Get("ESD_Code_Toggle")}##esdCodeViewToggle"))
                CFG.Current.EsdEditor.EsdEditor_Code_View = !CFG.Current.EsdEditor.EsdEditor_Code_View;
            GUI.Tooltip(LOC.Get("ESD_Code_Toggle_TT"));
            GUI.ShowActiveStatus(CFG.Current.EsdEditor.EsdEditor_Code_View);

            // Code window: the file as a script
            if (ImGui.MenuItem($"{LOC.Get("ESD_View_Toggle_Code")}##esdCodeWindowToggle"))
                CFG.Current.Interface.Interface_EsdEditor_CodeWindow = !CFG.Current.Interface.Interface_EsdEditor_CodeWindow;
            GUI.Tooltip(LOC.Get("ESD_View_Toggle_Code_TT"));
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_EsdEditor_CodeWindow);

            // Tools window
            if (ImGui.MenuItem($"{LOC.Get("ESD_View_Toggle_Tools")}##esdToolWindowToggle"))
                CFG.Current.Interface.Interface_EsdEditor_ToolWindow = !CFG.Current.Interface.Interface_EsdEditor_ToolWindow;
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_EsdEditor_ToolWindow);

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
        SaveBank(Bank, wait: true);
        Smithbox.Instance.SaveConfiguration();
    }

    /// <summary>
    /// Saves the bank. A save that moves files into the backup folder (deleted binders or loose ESDs) also clears the
    /// undo history: undoing those deletes afterwards would bring back containers whose files are gone.
    /// </summary>
    private void SaveBank(EsdBank bank, bool wait)
    {
        if (bank == null)
            return;
        var removals = bank.HasFileRemovals;

        // Comments are anchored by block place, so they're written once the containers they're on match the saved files
        bank.SaveAllDirty(wait, () => Project.Handler.EsdData?.Comments?.OnSaved());

        if (removals)
        {
            foreach (var view in ViewHandler.OpenViews)
                view.ActionManager.Clear();
        }
    }

    public void SaveAll()
    {
        Save();
    }

    /// <summary>Saves every ESD file with unsaved changes into the project</summary>
    /// <param name="wait">Return once the files are written, rather than writing them in the background</param>
    public void Save(bool wait = false)
    {
        CommitScripts();

        var bank = Bank;
        if (bank == null)
            return;

        bank.Saves.Finish();

        if (bank.GetDirtyFiles().Count == 0)
        {
            Smithbox.Log(this, LOC.Get("EDITOR_Data_Skip_File_Save", View.Selection.SelectedContainer?.Name ?? LOC.Get("ESD_Editor_Stub")));
            // An undo back to the saved state leaves a comment change waiting with nothing to save
            Project.Handler.EsdData?.Comments?.OnSaved();
        }
        else
            SaveBank(bank, wait);

        Smithbox.Instance.SaveConfiguration();
    }

    public void OnDefocus()
    {
    }

    /// <summary>
    /// Back / Forward: the active view's container, ESD and machine (esd/select/{container}[/{esd}[/{machineId}]])
    /// </summary>
    public EditorLocation CurrentLocation()
    {
        var selection = ViewHandler?.ActiveView?.Selection;
        var container = selection?.SelectedContainer;
        if (container?.Name == null)
            return null;

        var file = selection.SelectedFile;
        if (file?.Name == null)
            return new EditorLocation(["esd", "select", container.Name], container.Name);

        if (selection.SelectedMachine is long machine)
        {
            return new EditorLocation(
                ["esd", "select", container.Name, file.Name, $"{machine}"],
                LOC.Get("NAV_DAT_Esd_Machine", container.Name, file.Name, machine));
        }

        return new EditorLocation(["esd", "select", container.Name, file.Name], $"{container.Name} · {file.Name}");
    }
}
