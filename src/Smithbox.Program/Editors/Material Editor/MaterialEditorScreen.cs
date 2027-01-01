using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System.Numerics;

namespace StudioCore.Editors.MaterialEditor;

public class MaterialEditorScreen : EditorScreen
{
    private ProjectEntry Project;

    public MaterialViewHandler ViewHandler;

    public MaterialCommandQueue CommandQueue;
    public MaterialShortcuts Shortcuts;

    /// <summary>Which models use each material (F5), scanned when asked</summary>
    public MaterialUsage Usage;

    /// <summary>The game's own materials, for the vanilla compare (F7), loaded on first use</summary>
    public MaterialVanilla Vanilla;

    /// <summary>Every texture name in the project (F4), scanned when asked</summary>
    public MaterialTextureIndex Textures;

    /// <summary>Textures loaded only for the Textures window's previews, when no viewport has them</summary>
    public MaterialTexturePreviews TexturePreviews;

    /// <summary>The Material Reloader (ER, NR, AC6) over the project's GameLink, shared by every view and by Save</summary>
    public MatReloader Reloader;

    public MaterialEditorScreen(ProjectEntry project)
    {
        Project = project;

        Reloader = new MatReloader(project);

        Usage = new MaterialUsage(project);
        Vanilla = new MaterialVanilla(project);
        Textures = new MaterialTextureIndex(project);
        TexturePreviews = new MaterialTexturePreviews(project, Textures);

        ViewHandler = new MaterialViewHandler(this, project);

        CommandQueue = new(this, project);
        Shortcuts = new(this, project);
    }

    public string EditorName => "Material Editor##MaterialEditor";
    public string CommandEndpoint => "material";
    public string SaveType => "Material";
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

            var activeView = ViewHandler.ActiveView;
            if(activeView != null)
            {
                activeView.ToolView.ToolMenu();
            }

            //OptionsMenu();

            ImGui.EndMenuBar();
        }

        var dsid = ImGui.GetID("DockSpace_MaterialEditor");
        GUI.KeepDockRatios(dsid);
        ViewHandler.Docking.Apply(dsid, ViewHandler.MaterialViews.Where(e => e != null).Select(e => e.ViewIndex));
        ImGui.DockSpace(dsid, new Vector2(0, 0), ImGuiDockNodeFlags.None, ref GUI.DockGroup_MaterialEditor);

        ViewHandler.HandleViews(dsid);

        // Live preview: reload the models of edited materials once editing settles
        MaterialPreview.Update(Project);

        // A finished Used By or texture scan
        Usage.Update();
        Textures.Update();
        TexturePreviews.Update();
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

            ImGui.Separator();

            // Allow Unmodified Save
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Allow_Unmodified_Save")}##allowUnmodifiedSave"))
            {
                CFG.Current.MaterialEditor.MaterialEditor_Allow_Unmodified_Save = !CFG.Current.MaterialEditor.MaterialEditor_Allow_Unmodified_Save;
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Allow_Unmodified_Save_TT"));
            GUI.ShowActiveStatus(CFG.Current.MaterialEditor.MaterialEditor_Allow_Unmodified_Save);

            // Allow Automatic Save
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Allow_Automatic_Save")}##allowAutomaticSave"))
            {
                CFG.Current.MaterialEditor.MaterialEditor_Allow_Automatic_Save = !CFG.Current.MaterialEditor.MaterialEditor_Allow_Automatic_Save;
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Allow_Automatic_Save_TT"));
            GUI.ShowActiveStatus(CFG.Current.MaterialEditor.MaterialEditor_Allow_Automatic_Save);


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
            if (ImGui.MenuItem($"{LOC.Get("MAT_View_Toggle_Tools")}##toolsToggle"))
            {
                CFG.Current.Interface.Interface_MaterialEditor_ToolWindow = !CFG.Current.Interface.Interface_MaterialEditor_ToolWindow;
            }
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_MaterialEditor_ToolWindow);

            // Live Preview
            if (ImGui.MenuItem($"{LOC.Get("MAT_View_Toggle_Live_Preview")}##livePreviewToggle"))
            {
                CFG.Current.MaterialEditor.MaterialEditor_Live_Preview = !CFG.Current.MaterialEditor.MaterialEditor_Live_Preview;
            }
            GUI.Tooltip(LOC.Get("MAT_View_Toggle_Live_Preview_TT"));
            GUI.ShowActiveStatus(CFG.Current.MaterialEditor.MaterialEditor_Live_Preview);

            ImGui.Separator();

            ViewHandler.DisplayMenu();

            ImGui.EndMenu();
        }
    }

    public BackgroundSave Saves => Project.Handler.MaterialData?.PrimaryBank?.Saves;

    public List<string> GetUnsavedFiles()
    {
        // A save that has just been written still lists its binders until it is completed
        Saves?.Poll();
        return Project.Handler.MaterialData?.PrimaryBank?.GetDirtyFiles() ?? new();
    }

    public void SaveUnsaved()
    {
        Project.Handler.MaterialData?.PrimaryBank?.SaveAllDirty(wait: true);

        // Save the configuration JSONs
        Smithbox.Instance.SaveConfiguration();
    }

    /// <summary>
    /// Saves every material with unsaved changes, whichever is selected. With Allow Unmodified Save,
    /// the selected material is written even if it has none.
    /// </summary>
    /// <param name="wait">Return once the files are written, rather than writing them in the background</param>
    public void Save(bool autoSave = false, bool wait = false)
    {
        // An automatic save can wait for the next one
        if (autoSave && Saves?.IsWriting == true)
            return;

        var bank = Project.Handler.MaterialData?.PrimaryBank;

        if (bank != null && (!autoSave || CFG.Current.MaterialEditor.MaterialEditor_Allow_Automatic_Save))
        {
            bank.Saves.Finish();

            var selected = ViewHandler.ActiveView?.Selection.SelectedFileWrapper;

            if (!autoSave && selected != null && !selected.IsDirty && CFG.Current.MaterialEditor.MaterialEditor_Allow_Unmodified_Save)
            {
                selected.IsDirty = true;
            }

            if (bank.GetDirtyFiles().Count == 0)
            {
                if (!autoSave)
                    Smithbox.Log(this, LOC.Get("EDITOR_Data_Skip_File_Save", selected?.Key ?? LOC.Get("MAT_Editor_Stub")));
            }
            else
            {
                // Material Reloader: what this save writes also goes to the running game, if asked
                var toGame = !autoSave && CFG.Current.MaterialEditor.MaterialEditor_InGame_SendOnSave
                    && Reloader.IsReady
                    ? MatReloadSource.Dirty(bank, this)
                    : null;

                bank.SaveAllDirty(wait, () =>
                {
                    if (toGame?.Count > 0)
                        Reloader.RequestReloadMany(toGame, (MatReloader.AfterReload)CFG.Current.MaterialEditor.MaterialEditor_InGame_AfterReload, MatReloader.SendSource.Save, Usage);
                });
            }

            // With live preview off, saving is when the viewports catch up
            MaterialPreview.Flush(Project);
        }

        // Save the configuration JSONs
        Smithbox.Instance.SaveConfiguration();
    }

    public void OnDefocus()
    {
    }

    /// <summary>
    /// Back / Forward: the active view's material file (material/select/{file}/{MTD|MATBIN}). The command finds it
    /// by name, so of two binders holding a material of the same name it returns to the one the bank lists.
    /// </summary>
    public EditorLocation CurrentLocation()
    {
        var selection = ViewHandler?.ActiveView?.Selection;
        var key = selection?.SelectedFileKey;
        if (string.IsNullOrEmpty(key))
            return null;

        var name = System.IO.Path.GetFileNameWithoutExtension(key.Replace('\\', '/'));
        if (string.IsNullOrEmpty(name))
            return null;

        return new EditorLocation(["material", "select", key, selection.SourceType.ToString()], name);
    }
}
