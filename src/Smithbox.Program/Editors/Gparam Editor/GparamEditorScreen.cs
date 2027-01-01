using Hexa.NET.ImGui;
using Microsoft.AspNetCore.Components.Forms;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using StudioCore.Keybinds;
using StudioCore.Utilities;
using System.IO;
using System.Linq;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Editors.GparamEditor;

public class GparamEditorScreen : EditorScreen
{
    public ProjectEntry Project;

    public ActionManager EditorActionManager = new();

    public GparamViewHandler ViewHandler;

    public GparamShortcuts Shortcuts;
    public GparamCommandQueue CommandQueue;

    /// <summary>The Gparam Reloader (ER, NR, AC6) over the project's GameLink, shared by every view</summary>
    public GparamReloader Reloader;

    /// <summary>The Gparam Reloader for DS2: writes edited values into the game's live values</summary>
    public GparamLiveReloader LiveReloader;

    public GparamEditorScreen(ProjectEntry project)
    {
        Project = project;

        Reloader = new GparamReloader(project);
        LiveReloader = new GparamLiveReloader(project);

        ViewHandler = new GparamViewHandler(this, project);

        Shortcuts = new GparamShortcuts(this, project);
        CommandQueue = new GparamCommandQueue(this, Project);
    }

    public string EditorName => "Graphics Param Editor";
    public string CommandEndpoint => "gparam";
    public string SaveType => "Gparam";
    public string WindowName => "";
    public bool HasDocked { get; set; }

    public void OnGUI(string[] commands)
    {
        var scale = DPI.UIScale();

        Shortcuts.Monitor();

        CommandQueue.Parse(commands);

        if (ImGui.BeginMenuBar())
        {
            FileMenu();
            EditMenu();
            ViewMenu();

            if (Smithbox.Instance.CurrentBackend is RenderingBackend.OpenGL)
            {
                ImGui.Separator();

                ImGui.Text(LOC.Get("SYS_OpenGL_Viewport_Blocked"));
            }

            ImGui.EndMenuBar();
        }

        var dsid = ImGui.GetID("DockSpace_GparamEditor");
        GUI.KeepDockRatios(dsid);
        ViewHandler.Docking.Apply(dsid, ViewHandler.TexViews.Where(e => e != null).Select(e => e.ViewIndex));
        ImGui.DockSpace(dsid, new Vector2(0, 0), ImGuiDockNodeFlags.None, ref GUI.DockGroup_GparamEditor);

        ViewHandler.HandleViews(dsid);
    }

    public void FileMenu()
    {
        // File
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_File")}##fileMenuHeader"))
        {
            // Save
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Save")}##saveAction", $"{InputManager.GetHint(KeybindID.Save)}"))
            {
                Save();
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Action_Save_TT"));

            // Save All
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_SaveAll")}##saveAllAction"))
            {
                SaveAll();
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Action_SaveAll_TT"));

            ImGui.Separator();

            var activeView = ViewHandler.ActiveView;

            if (activeView != null)
            {
                var transfer = activeView.ToolView.DataTransferTool.Commands;

                // Import from File
                transfer.ImportMenuItem();

                // Export GPARAM to File
                if (ImGui.MenuItem($"{LOC.Get("GPARAM_Transfer_Export_Action_Gparam")}##exportGparamAction", "", false,
                    transfer.CanCopy(GparamTransferKind.Gparam)))
                {
                    transfer.ExportToFile(GparamTransferKind.Gparam);
                }
                GUI.Tooltip(LOC.Get("GPARAM_Transfer_Export_Action_TT"));

                ImGui.Separator();
            }

            // Allow Unmodified Save
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Allow_Unmodified_Save")}##allowUnmodifiedSave"))
            {
                CFG.Current.GparamEditor.GparamEditor_Allow_Unmodified_Save = !CFG.Current.GparamEditor.GparamEditor_Allow_Unmodified_Save;
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Allow_Unmodified_Save_TT"));
            GUI.ShowActiveStatus(CFG.Current.GparamEditor.GparamEditor_Allow_Unmodified_Save);

            // Allow Automatic Save
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Allow_Automatic_Save")}##allowAutomaticSave"))
            {
                CFG.Current.GparamEditor.GparamEditor_Allow_Automatic_Save = !CFG.Current.GparamEditor.GparamEditor_Allow_Automatic_Save;
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Allow_Automatic_Save_TT"));
            GUI.ShowActiveStatus(CFG.Current.GparamEditor.GparamEditor_Allow_Automatic_Save);

            ImGui.EndMenu();
        }
    }

    public void EditMenu()
    {
        var activeView = ViewHandler.ActiveView;

        // Edit
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_Edit")}##editMenuHeader"))
        {
            if (activeView != null)
            {
                // Undo
                if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Undo")}##undoAction", $"{InputManager.GetHint(KeybindID.Undo)} / {InputManager.GetHint(KeybindID.Undo_Repeat)}"))
                {
                    if (activeView.ActionManager.CanUndo())
                    {
                        activeView.ActionManager.UndoAction();
                    }
                }

                // Undo All
                if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Undo_All")}##undoAllAction"))
                {
                    if (activeView.ActionManager.CanUndo())
                    {
                        activeView.ActionManager.UndoAllAction();
                    }
                }

                // Redo
                if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Redo")}##redoAction", $"{InputManager.GetHint(KeybindID.Redo)} / {InputManager.GetHint(KeybindID.Redo_Repeat)}"))
                {
                    if (activeView.ActionManager.CanRedo())
                    {
                        activeView.ActionManager.RedoAction();
                    }
                }

                ImGui.Separator();

                var transfer = activeView.ToolView.DataTransferTool.Commands;

                // Copy GPARAM
                if (ImGui.MenuItem($"{LOC.Get("GPARAM_Transfer_Copy_Action_Gparam")}##copyGparamAction",
                    "", false, transfer.CanCopy(GparamTransferKind.Gparam)))
                {
                    transfer.Copy(GparamTransferKind.Gparam);
                }
                GUI.Tooltip(LOC.Get("GPARAM_Transfer_Copy_Action_TT"));

                // Paste, Paste Special (Import from File is in the File menu)
                transfer.PasteMenuItems(false);

                ImGui.Separator();

                // Groups
                if (ImGui.BeginMenu($"{LOC.Get("GPARAM_Groups_Header")}##groupsHeader"))
                {
                    // Copy Group
                    if (ImGui.MenuItem($"{LOC.Get("GPARAM_Transfer_Copy_Action_Group")}##copyGroupAction",
                        InputManager.GetHint(KeybindID.Copy), false, transfer.CanCopy(GparamTransferKind.Group)))
                    {
                        transfer.Copy(GparamTransferKind.Group);
                    }
                    GUI.Tooltip(LOC.Get("GPARAM_Transfer_Copy_Action_TT"));

                    // Add All Missing Groups
                    if (ImGui.MenuItem($"{LOC.Get("GPARAM_Groups_Add_All_Missing")}##addAllMissingAction", "", false, activeView.GroupListView.CanAddGroups()))
                    {
                        activeView.GroupListView.AddGroupsShortcut();
                    }
                    GUI.Tooltip(LOC.Get("GPARAM_Groups_Add_All_Missing_TT"));

                    // Delete Selected Group
                    if (ImGui.MenuItem($"{LOC.Get("GPARAM_Groups_Delete")}##deleteGroupAction", InputManager.GetHint(KeybindID.Delete), false, activeView.GroupListView.CanDeleteGroups()))
                    {
                        activeView.GroupListView.DeleteGroupsShortcut();
                    }
                    GUI.Tooltip(LOC.Get("GPARAM_Groups_Delete_TT"));

                    ImGui.EndMenu();
                }

                // Fields
                if (ImGui.BeginMenu($"{LOC.Get("GPARAM_Fields_Header")}##fieldsHeader"))
                {
                    // Copy Field
                    if (ImGui.MenuItem($"{LOC.Get("GPARAM_Transfer_Copy_Action_Field")}##copyFieldAction",
                        InputManager.GetHint(KeybindID.Copy), false, transfer.CanCopy(GparamTransferKind.Field)))
                    {
                        transfer.Copy(GparamTransferKind.Field);
                    }
                    GUI.Tooltip(LOC.Get("GPARAM_Transfer_Copy_Action_TT"));

                    // Add All Missing Fields
                    // No shortcut hint: the Add key opens the field list's add menu, to pick which to add
                    if (ImGui.MenuItem($"{LOC.Get("GPARAM_Fields_Add_All_Missing")}##addAllMissingFieldsAction", "", false, activeView.FieldListView.CanAddFields()))
                    {
                        activeView.FieldListView.AddFieldsShortcut();
                    }
                    GUI.Tooltip(LOC.Get("GPARAM_Fields_Add_All_Missing_TT"));

                    // Delete
                    if (ImGui.MenuItem($"{LOC.Get("GPARAM_Fields_Delete")}##deleteAction", InputManager.GetHint(KeybindID.Delete), false, activeView.FieldListView.CanDeleteFields()))
                    {
                        activeView.FieldListView.DeleteFieldsShortcut();
                    }
                    GUI.Tooltip(LOC.Get("GPARAM_Fields_Delete_TT"));

                    ImGui.EndMenu();
                }

                // Values
                if (ImGui.BeginMenu($"{LOC.Get("GPARAM_Values_Header")}##valuesHeader"))
                {
                    // Copy Values
                    if (ImGui.MenuItem($"{LOC.Get("GPARAM_Transfer_Copy_Action_Values")}##copyValuesAction",
                        InputManager.GetHint(KeybindID.Copy), false, transfer.CanCopy(GparamTransferKind.Values)))
                    {
                        transfer.Copy(GparamTransferKind.Values);
                    }
                    GUI.Tooltip(LOC.Get("GPARAM_Transfer_Copy_Action_TT"));

                    if (ImGui.MenuItem($"{LOC.Get("GPARAM_Values_Duplicate")}##duplicateAction", InputManager.GetHint(KeybindID.Duplicate), false, activeView.FieldValueListView.CanAffectValues()))
                    {
                        activeView.FieldValueListView.AddValuesShortcut();
                    }
                    GUI.Tooltip(LOC.Get("GPARAM_Values_Duplicate_TT"));

                    if (ImGui.MenuItem($"{LOC.Get("GPARAM_Values_Delete")}##deleteAction", InputManager.GetHint(KeybindID.Delete), false, activeView.FieldValueListView.CanAffectValues()))
                    {
                        activeView.FieldValueListView.DeleteValuesShortcut();
                    }
                    GUI.Tooltip(LOC.Get("GPARAM_Values_Delete_TT"));

                    ImGui.EndMenu();
                }
            }

            ImGui.EndMenu();
        }
    }

    public void ViewMenu()
    {
        // View
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_View")}##viewMenuHeader"))
        {
            DockLayout.ResetLayoutMenuItem();

            // Tools
            if (ImGui.MenuItem($"{LOC.Get("GPARAM_View_Toggle_Tools")}##toggleTools"))
            {
                CFG.Current.Interface.Interface_GparamEditor_ToolWindow = !CFG.Current.Interface.Interface_GparamEditor_ToolWindow;
            }
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_GparamEditor_ToolWindow);

            ImGui.Separator();

            ViewHandler.DisplayMenu();

            ImGui.EndMenu();
        }
    }

    public void Draw(GraphicsDevice device, CommandList cl)
    {
        foreach (var view in ViewHandler.TexViews)
        {
            if (view == null || view == ViewHandler.ViewToClose)
                continue;

            if (view.ViewportWindow.Viewport is VulkanViewport vulkanViewport && vulkanViewport.Visible)
            {
                view.ViewportWindow.Draw(device, cl);
            }
        }
    }

    public void Update(float dt)
    {
        var activeView = ViewHandler.ActiveView;

        if (activeView == null)
            return;

        activeView.ViewportWindow.Update(dt);
    }

    public void EditorResized(Sdl2Window window, GraphicsDevice device)
    {
        foreach (var view in ViewHandler.TexViews)
        {
            view?.ViewportWindow.EditorResized(window, device);
        }
    }

    public bool InputCaptured()
    {
        var activeView = ViewHandler.ActiveView;

        return activeView != null && activeView.ViewportWindow.InputCaptured();
    }

    public async void Save(bool autoSave = false)
    {
        var activeView = ViewHandler.ActiveView;

        if (activeView == null)
            return;

        // No file is selected until one is picked, and auto-save calls this without the user doing anything
        if ((autoSave && CFG.Current.GparamEditor.GparamEditor_Allow_Automatic_Save || !autoSave) &&
            activeView.Selection.SelectedFileEntry is { } selectedEntry)
        {
            var targetScript = Project.Handler.GparamData.PrimaryBank.Entries.FirstOrDefault(e => e.Key.Filename == selectedEntry.Filename && e.Key.Extension == selectedEntry.Extension);

            if (targetScript.Key != null)
            {
                // async void: an exception after the await would end the program without the crash save
                try
                {
                    await Project.Handler.GparamData.PrimaryBank.SaveGraphicsParam(targetScript.Key, targetScript.Value);
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("GPARAM_Data_Save_Failed"), e);
                }
            }
        }

        // Save the configuration JSONs
        Smithbox.Instance.SaveConfiguration();
    }

    // Matches what SaveAllGraphicsParams writes, so a file it skips can't keep the prompt open
    public List<string> GetUnsavedFiles()
    {
        var bank = Project.Handler.GparamData?.PrimaryBank;

        if (bank?.Entries == null)
            return new();

        return bank.Entries
            .Where(e => e.Value != null && e.Value.IsLoaded() && e.Value.IsDirty)
            .Select(e => e.Key.Path)
            .OrderBy(e => e)
            .ToList();
    }

    private Task _unsavedSave;

    public void SaveUnsaved()
    {
        var bank = Project.Handler.GparamData?.PrimaryBank;

        if (bank == null)
            return;

        // On the main thread, before the files are written on a worker thread
        Smithbox.Instance.SaveConfiguration();

        _unsavedSave = SaveUnsavedCore(bank);
    }

    private async Task SaveUnsavedCore(GparamBank bank)
    {
        try
        {
            await bank.SaveAllGraphicsParams();
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, e.Message, e);
        }
    }

    // Also a save started with Ctrl+S or by autosave
    public bool IsSavingUnsaved => _unsavedSave is { IsCompleted: false }
        || Project.Handler.GparamData?.PrimaryBank?.IsSaving == true;

    public async void SaveAll(bool autoSave = false)
    {
        if (autoSave && CFG.Current.GparamEditor.GparamEditor_Allow_Automatic_Save || !autoSave)
        {
            // async void: an exception after the await would end the program without the crash save
            try
            {
                await Project.Handler.GparamData.PrimaryBank.SaveAllGraphicsParams();
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("GPARAM_Data_Save_Failed"), e);
            }
        }

        // Save the configuration JSONs
        Smithbox.Instance.SaveConfiguration();
    }

    /// <summary>
    /// Back / Forward: the active view's file, group, field and value (gparam/view/{file}[/{group}[/{field}[/{id}]]])
    /// </summary>
    public EditorLocation CurrentLocation()
    {
        var selection = ViewHandler?.ActiveView?.Selection;
        var file = selection?.SelectedFileEntry?.Filename;
        if (string.IsNullOrEmpty(file) || selection._selectedGparam == null)
            return null;

        var group = selection._selectedParamGroupIndex >= 0 ? selection._selectedParamGroupKey : null;
        if (string.IsNullOrEmpty(group))
            return new EditorLocation(["gparam", "view", file], file);

        var field = selection._selectedParamFieldIndex >= 0 ? selection._selectedParamFieldKey : null;
        if (string.IsNullOrEmpty(field))
            return new EditorLocation(["gparam", "view", file, group], $"{file} · {group}");

        if (selection._selectedFieldValueIndex >= 0 && selection._selectedFieldValueKey >= 0)
        {
            var id = selection._selectedFieldValueKey;
            return new EditorLocation(["gparam", "view", file, group, field, $"{id}"], $"{file} · {group} · {field} [{id}]");
        }

        return new EditorLocation(["gparam", "view", file, group, field], $"{file} · {group} · {field}");
    }
}
