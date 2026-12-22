using Havok.Shared;
using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using SoulsFormats;
using StudioCore.Utilities;
using static StudioCore.Editors.HavokEditor.HavokFileView.FileAction;

namespace StudioCore.Editors.HavokEditor;

public partial class HavokFileView
{
    public HavokEditorView View;
    public ProjectEntry Project;

    public string FileFilter = "";
    public bool ExactFileFilter = false;

    private bool IsFileActionQueued = false;
    private FileAction QueuedFileAction = null;
    private string RenameFileInput = "";
    public string CopyClipboard = null;

    /// <summary>
    /// Compression types offered by the 'Change Compression' action.
    /// </summary>
    private static readonly DCX.Type[] SelectableDCXTypes = new[]
    {
        DCX.Type.DCX_EDGE,
        DCX.Type.DCX_DFLT_10000_24_9,
        DCX.Type.DCX_DFLT_10000_44_9,
        DCX.Type.DCX_DFLT_11000_44_8,
        DCX.Type.DCX_DFLT_11000_44_9,
        DCX.Type.DCX_DFLT_11000_44_9_15,
        DCX.Type.DCX_KRAK,
        DCX.Type.DCX_KRAK_MAX
    };

    public bool AllowPaste = false;
    public List<string> SoftSelectEntries = new();

    private FileDictionaryEntry ClipboardBinder;

    /// <summary>
    /// The folder the last export went to, offered as the start folder for the next one
    /// </summary>
    private string LastExportFolder = null;
    private List<string> ClipboardFileList = new();

    public HavokFileView(HavokEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    public void Draw()
    {
        GUI.TitleHeader(
            LOC.Get("HAVOK_FileView_Header"),
            LOC.Get("HAVOK_FileView_Header_TT"));

        var data = View.HavokBank;

        // The Behavior Editor lists the behbnds' files themselves, not one binder's
        if (View.Editor.BehaviorMode)
        {
            DisplayBehaviorFileList(data.BehaviorBank);
            return;
        }

        if (View.Selection.CategoryMode is HavokCategoryMode.Animation)
        {
            DisplayFileList(data.AnimationBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Behavior)
        {
            DisplayFileList(data.BehaviorBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Character)
        {
            DisplayFileList(data.CharacterBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Map_Collision)
        {
            DisplayFileList(data.MapCollisionBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Asset_Collision)
        {
            DisplayFileList(data.AssetCollisionBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Navmesh)
        {
            DisplayFileList(data.NavmeshBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Cutscene)
        {
            DisplayFileList(data.CutsceneBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Part_Collidable)
        {
            DisplayFileList(data.PartBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Rumble)
        {
            DisplayFileList(data.RumbleBank);
        }
        else
        {
            ImGui.BeginChild("havokFileSection", ImGuiChildFlags.Borders);

            GUI.WrappedText(LOC.Get("HAVOK_FileView_No_Source_File_Selected"));

            ImGui.EndChild();
        }
    }

    public void DisplayFileList(Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict)
    {
        if (View.Selection.BinderFileEntry == null)
        {
            ImGui.BeginChild("havokFileSection", ImGuiChildFlags.Borders);

            GUI.WrappedText(LOC.Get("HAVOK_FileView_No_Source_File_Selected"));

            ImGui.EndChild();
            return;
        }

        if (!bankDict.ContainsKey(View.Selection.BinderFileEntry))
        {
            ImGui.BeginChild("havokFileSection", ImGuiChildFlags.Borders);

            GUI.WrappedText(LOC.Get("HAVOK_FileView_Bank_Missing_Source_File", View.Selection.BinderFileEntry.Path));

            ImGui.EndChild();

            return;
        }

        var curBinder = bankDict[View.Selection.BinderFileEntry];

        DisplayHeader(bankDict);

        ImGui.BeginChild("havokFileSection", ImGuiChildFlags.Borders);

        if (!IsFileActionQueued)
        {
            var hiddenFileCount = 0;

            foreach (var entry in curBinder)
            {
                var filepath = entry.Key;
                var selected = SoftSelectEntries.Contains(filepath);
                var displayName = Path.GetFileNameWithoutExtension(entry.Key);

                if (entry.Key.Contains(".dcx"))
                {
                    displayName = Path.GetFileNameWithoutExtension(displayName);
                }

                // Aliases are keyed by the bare name, before any prefix or full path is applied
                View.Selection.FileAliasCache.TryGetValue(displayName, out var alias);

                // Only .hkx files are listed; the others (such as the compendium) are counted below the list
                if (!IsHavokFile(filepath))
                {
                    hiddenFileCount++;
                    continue;
                }

                if (CFG.Current.HavokEditor.HavokEditor_FileList_Display_Full_Path)
                {
                    displayName = entry.Key;
                }
                else
                {
                    // Add some prefixes to make it clearer which files are which in short name mode for Behaviors
                    if (View.Selection.CategoryMode is HavokCategoryMode.Behavior)
                    {
                        if (filepath.Contains("Character"))
                        {
                            displayName = $"Character Data: {displayName}";
                        }
                        else if (filepath.Contains("Behavior"))
                        {
                            displayName = $"Behavior Data: {displayName}";
                        }
                        else
                        {
                            displayName = $"Project Data: {displayName}";
                        }
                    }
                }

                // Normal filter (also matches the alias)
                var isMatch = EditorFilters.IsMatch(FileFilter, displayName, ExactFileFilter,
                    () => View.HavokBank.EntryStatus(View.Selection.BinderFileEntry, View.HavokBank.IsCombinedCategory(View.Selection.CategoryMode), filepath),
                    alias ?? "");

                if (!isMatch)
                    continue;

                {
                    // Mark files with unsaved changes
                    var labelName = displayName;

                    if (entry.Value.IsDirty)
                    {
                        labelName = $"{labelName}*";
                    }

                    // The saved file against the game's entry of the same name in the game's binder
                    var vanillaStatus = View.HavokBank.EntryStatus(View.Selection.BinderFileEntry,
                        View.HavokBank.IsCombinedCategory(View.Selection.CategoryMode), filepath);
                    var coloured = VanillaMarkers.PushColour(vanillaStatus);

                    var clicked = ImGui.Selectable($"{labelName}##fileEntry_{filepath}", selected);

                    if (ScrollToSelection && filepath == View.Selection.FilePath)
                    {
                        ImGui.SetScrollHereY();
                        ScrollToSelection = false;
                    }

                    VanillaMarkers.PopColour(coloured);
                    if (coloured)
                        VanillaMarkers.Tooltip(vanillaStatus);

                    if (clicked)
                    {
                        // 'Soft' select used for multi-selecting for the binder actions
                        if (InputManager.HasCtrlDown())
                        {
                            // Toggle, so a second Ctrl+click deselects instead of adding a duplicate
                            if (!SoftSelectEntries.Remove(filepath))
                            {
                                SoftSelectEntries.Add(filepath);
                            }
                        }
                        else
                        {
                            SelectFile(filepath);
                        }

                    }

                    // Right-clicking a file that isn't selected selects it, so its context menu opens
                    if (!selected && ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        SelectFile(filepath);
                        selected = true;
                    }

                    if (selected)
                    {
                        DisplayContextMenu(bankDict, View.Selection.BinderFileEntry, filepath, displayName);
                    }

                    GUI.DisplaySectionAlias(alias,
                        CFG.Current.HavokEditor.HavokEditor_FileList_Display_Aliases,
                        CFG.Current.HavokEditor.HavokEditor_FileList_Truncate_Aliases,
                        CFG.Current.Interface.Interface_Alias_Wordwrap_General);
                }
            }

            // The selected file is filtered out: nothing to scroll to
            ScrollToSelection = false;

            if (hiddenFileCount > 0)
            {
                ImGui.TextDisabled(LOC.Get("HAVOK_FileView_Hidden_Files", hiddenFileCount));
                GUI.Tooltip(LOC.Get("HAVOK_FileView_Hidden_Files_TT"));

                // AC6 behbnds hold .bhv state machines, which the Behavior Editor edits
                if (View.Selection.CategoryMode is HavokCategoryMode.Behavior
                    && Project.Descriptor.ProjectType is ProjectType.AC6)
                {
                    ImGui.TextWrapped(LOC.Get("BHV_HavokNote_AC6"));
                }
            }

            // Right-clicking empty space offers Paste, so files can be pasted without selecting one first
            if (ImGui.BeginPopupContextWindow("havokFileListBackground",
                ImGuiPopupFlags.MouseButtonRight | ImGuiPopupFlags.NoOpenOverItems))
            {
                if (ImGui.Selectable($"{LOC.Get("HAVOK_FileView_ContextAction_Paste")}##pasteBackgroundAction",
                    false, ClipboardFileList.Count > 0 ? ImGuiSelectableFlags.None : ImGuiSelectableFlags.Disabled))
                {
                    QueuePaste(bankDict);
                }
                GUI.Tooltip(LOC.Get("HAVOK_FileView_ContextAction_Paste_TT", InputManager.GetHint(KeybindID.Paste)));

                ImGui.EndPopup();
            }
        }
        else
        {
            ProcessFileAction();

            IsFileActionQueued = false;
        }

        ImGui.EndChild();
    }

    /// <summary>
    /// Make the file the primary selection (and the only multi-select entry), and load it
    /// </summary>
    public void SelectFile(string filepath)
    {
        View.Selection.ClearFileSelection();

        View.Selection.FilePath = filepath;
        LoadHavokFile();

        SetRenameInput(filepath);

        SoftSelectEntries = new()
        {
            filepath
        };
    }

    /// <summary>
    /// Queue a paste of the clipboard files into the selected binder
    /// </summary>
    private void QueuePaste(Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict)
    {
        if (View.Selection.BinderFileEntry == null || ClipboardFileList.Count == 0)
            return;

        QueuedFileAction = new FileAction
        {
            BankDict = bankDict,
            BinderEntry = View.Selection.BinderFileEntry,
            FilePath = View.Selection.FilePath,
            MultipleFilePaths = SoftSelectEntries,
            ClipboardBinder = ClipboardBinder,
            ClipboardFiles = ClipboardFileList,
            ActionType = FileAction.FileActionType.Paste
        };

        IsFileActionQueued = true;
    }

    /// <summary>
    /// Whether the binder file is a Havok file the editor lists (.hkx or .hkx.dcx, any case)
    /// </summary>
    private static bool IsHavokFile(string path)
    {
        return path.EndsWith(".hkx", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(".hkx.dcx", StringComparison.OrdinalIgnoreCase);
    }

    // ScrollToSelection (declared in HavokFileView_BehaviorList.cs) is shared: only one of the two lists is drawn

    public void DisplayHeader(Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict)
    {
        var cfg = CFG.Current.HavokEditor;
        var hasSelection = View.Selection.FilePath != null;
        var canPaste = ClipboardFileList.Count > 0;

        EditorQuickBar.BeginHeader("HavokFileList");

        if (EditorQuickBar.CogMenu("havokFileListCogMenu"))
        {
            if (EditorQuickBar.MenuItem("BHV_Cog_Jump_To_Selection", "fileJumpMenu", LOC.Get("BHV_FileList_Jump_TT"), hasSelection))
                ScrollToSelection = true;

            ImGui.Separator();

            if (EditorQuickBar.MenuItem("HAVOK_FileView_ContextAction_Copy", "fileCopyMenu",
                    LOC.Get("HAVOK_FileView_ContextAction_Copy_TT", InputManager.GetHint(KeybindID.Copy)), hasSelection))
                CopyFile();

            if (EditorQuickBar.MenuItem("HAVOK_FileView_ContextAction_Paste", "filePasteMenu",
                    LOC.Get("HAVOK_FileView_ContextAction_Paste_TT", InputManager.GetHint(KeybindID.Paste)), canPaste))
                QueuePaste(bankDict);

            if (EditorQuickBar.MenuItem("HAVOK_FileView_ContextAction_Delete", "fileDeleteMenu",
                    LOC.Get("HAVOK_FileView_ContextAction_Delete_TT", InputManager.GetHint(KeybindID.Delete)), hasSelection))
                QueueDelete(bankDict);

            ImGui.Separator();

            EditorQuickBar.Checkbox("HAVOK_Cog_Full_Paths", "fileFullPathMenu",
                ref cfg.HavokEditor_FileList_Display_Full_Path, "HAVOK_Cog_Full_Paths_TT");

            EditorQuickBar.Checkbox("HAVOK_Cog_Show_Aliases", "fileAliasMenu",
                ref cfg.HavokEditor_FileList_Display_Aliases, "HAVOK_Cog_Show_Aliases_TT");

            EditorQuickBar.AliasTruncateToggle("havokFileList",
                ref cfg.HavokEditor_FileList_Truncate_Aliases, cfg.HavokEditor_FileList_Display_Aliases);

            ImGui.EndPopup();
        }

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("havokFileSearch", ref FileFilter, ref ExactFileFilter);

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("havokFileSearchClear", ref FileFilter);

        // Quick action bar: jump, copy, paste, delete
        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Crosshairs, "fileJumpQuick", LOC.Get("BHV_FileList_Jump_TT"), hasSelection))
            ScrollToSelection = true;

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.FilesO, "fileCopyQuick",
                LOC.Get("HAVOK_FileView_ContextAction_Copy_TT", InputManager.GetHint(KeybindID.Copy)), hasSelection))
            CopyFile();

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Clipboard, "filePasteQuick",
                LOC.Get("HAVOK_FileView_ContextAction_Paste_TT", InputManager.GetHint(KeybindID.Paste)), canPaste))
            QueuePaste(bankDict);

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Trash, "fileDeleteQuick",
                LOC.Get("HAVOK_FileView_ContextAction_Delete_TT", InputManager.GetHint(KeybindID.Delete)), hasSelection))
            QueueDelete(bankDict);

        // How many files the context actions (Delete, Export, Compress...) will act on
        if (SoftSelectEntries.Count > 1)
        {
            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            ImGui.TextDisabled(LOC.Get("HAVOK_FileView_Selection_Count", SoftSelectEntries.Count));
            GUI.Tooltip(LOC.Get("HAVOK_FileView_Selection_Count_TT"));
        }

        EditorQuickBar.EndHeader();
    }

    /// <summary>
    /// Queue a delete of the selected files (the multi-selection, or the primary selection)
    /// </summary>
    private void QueueDelete(Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict)
    {
        if (View.Selection.BinderFileEntry == null || View.Selection.FilePath == null)
            return;

        QueuedFileAction = new FileAction
        {
            BankDict = bankDict,
            BinderEntry = View.Selection.BinderFileEntry,
            FilePath = View.Selection.FilePath,
            MultipleFilePaths = SoftSelectEntries,
            ActionType = FileAction.FileActionType.Delete
        };

        IsFileActionQueued = true;
    }

    public void Shortcuts()
    {
        // Copy and Delete also need a selected file; that's checked per shortcut
        if (View.Selection.BinderFileEntry == null)
            return;

        var data = View.HavokBank;

        if (View.Selection.CategoryMode is HavokCategoryMode.Animation)
        {
            HandleShortcuts(data.AnimationBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Behavior)
        {
            HandleShortcuts(data.BehaviorBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Character)
        {
            HandleShortcuts(data.CharacterBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Map_Collision)
        {
            HandleShortcuts(data.MapCollisionBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Asset_Collision)
        {
            HandleShortcuts(data.AssetCollisionBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Navmesh)
        {
            HandleShortcuts(data.NavmeshBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Cutscene)
        {
            HandleShortcuts(data.CutsceneBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Part_Collidable)
        {
            HandleShortcuts(data.PartBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Rumble)
        {
            HandleShortcuts(data.RumbleBank);
        }
    }

    public void HandleShortcuts(Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict)
    {
        var curBinderEntry = View.Selection.BinderFileEntry;
        var filepath = View.Selection.FilePath;

        // Copy
        if (filepath != null && InputManager.IsPressed(KeybindID.Copy))
        {
            CopyFile();
        }

        // Paste (only needs a binder, not a selected file)
        if (InputManager.IsPressed(KeybindID.Paste))
        {
            QueuePaste(bankDict);
        }

        // Delete
        if (filepath != null && InputManager.IsPressed(KeybindID.Delete))
        {
            QueuedFileAction = new FileAction
            {
                BankDict = bankDict,
                BinderEntry = curBinderEntry,
                FilePath = filepath,
                MultipleFilePaths = SoftSelectEntries,
                ActionType = FileAction.FileActionType.Delete
            };

            IsFileActionQueued = true;
        }
    }

    public void DisplayContextMenu(
        Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict,
        FileDictionaryEntry curBinderEntry,
        string filepath,
        string displayName)
    {
        if (ImGui.BeginPopupContextItem($"Actions##HavokFileViewContextMenu_{filepath}"))
        {
            // Copy Name
            if (ImGui.Selectable($"{LOC.Get("HAVOK_FileView_ContextAction_CopyName")}##copyNameAction"))
            {
                PlatformUtils.Instance.SetClipboardText(displayName);
            }
            GUI.Tooltip(LOC.Get("HAVOK_FileView_ContextAction_CopyName_TT"));

            // Compress (DCX)
            // Disabled if every selected file is already DCX compressed
            var allCompressed = SoftSelectEntries.Count > 0 &&
                SoftSelectEntries.All(e => e.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase));

            var compressFlags = allCompressed ? ImGuiSelectableFlags.Disabled : ImGuiSelectableFlags.None;

            if (ImGui.Selectable($"{LOC.Get("HAVOK_FileView_ContextAction_Compress")}##compressAction", false, compressFlags))
            {
                QueuedFileAction = new FileAction
                {
                    BankDict = bankDict,
                    BinderEntry = curBinderEntry,
                    FilePath = filepath,
                    MultipleFilePaths = SoftSelectEntries,
                    ActionType = FileAction.FileActionType.Compress
                };

                IsFileActionQueued = true;
            }
            GUI.Tooltip(LOC.Get("HAVOK_FileView_ContextAction_Compress_TT"));

            // Change Compression Type (DCX)
            // Disabled unless at least one selected file is DCX compressed
            var anyCompressed = SoftSelectEntries.Any(e => e.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase));

            if (ImGui.BeginMenu($"{LOC.Get("HAVOK_FileView_ContextAction_ChangeCompression")}##changeCompressionMenu", anyCompressed))
            {
                foreach (var dcxType in SelectableDCXTypes)
                {
                    if (!StudioCore.Editors.ParamEditor.ParamSaveCompression.IsReadBy(Project.Descriptor.ProjectType, dcxType))
                        continue;

                    if (ImGui.Selectable($"{dcxType}##changeCompression_{dcxType}"))
                    {
                        QueuedFileAction = new FileAction
                        {
                            BankDict = bankDict,
                            BinderEntry = curBinderEntry,
                            FilePath = filepath,
                            MultipleFilePaths = SoftSelectEntries,
                            NewCompressionType = dcxType,
                            ActionType = FileAction.FileActionType.ChangeCompression
                        };

                        IsFileActionQueued = true;
                    }
                }

                ImGui.EndMenu();
            }
            GUI.Tooltip(LOC.Get("HAVOK_FileView_ContextAction_ChangeCompression_TT"));

            ImGui.Separator();

            // Copy
            if (ImGui.Selectable($"{LOC.Get("HAVOK_FileView_ContextAction_Copy")}##copyAction"))
            {
                CopyFile();
            }
            GUI.Tooltip(LOC.Get("HAVOK_FileView_ContextAction_Copy_TT", InputManager.GetHint(KeybindID.Copy)));

            // Paste
            if (ImGui.Selectable($"{LOC.Get("HAVOK_FileView_ContextAction_Paste")}##pasteAction"))
            {
                QueuedFileAction = new FileAction
                {
                    BankDict = bankDict,
                    BinderEntry = curBinderEntry,
                    FilePath = filepath,
                    MultipleFilePaths = SoftSelectEntries,
                    ClipboardBinder = ClipboardBinder,
                    ClipboardFiles = ClipboardFileList,
                    ActionType = FileAction.FileActionType.Paste
                };

                IsFileActionQueued = true;
            }
            GUI.Tooltip(LOC.Get("HAVOK_FileView_ContextAction_Paste_TT", InputManager.GetHint(KeybindID.Paste)));

            // Delete
            if (ImGui.Selectable($"{LOC.Get("HAVOK_FileView_ContextAction_Delete")}##deleteAction"))
            {
                QueuedFileAction = new FileAction
                {
                    BankDict = bankDict,
                    BinderEntry = curBinderEntry,
                    FilePath = filepath,
                    MultipleFilePaths = SoftSelectEntries,
                    ActionType = FileAction.FileActionType.Delete
                };

                IsFileActionQueued = true;
            }
            GUI.Tooltip(LOC.Get("HAVOK_FileView_ContextAction_Delete_TT", InputManager.GetHint(KeybindID.Delete)));

            // Rename
            if (ImGui.BeginMenu($"{LOC.Get("HAVOK_FileView_ContextAction_Rename")}##renameMenuHeader"))
            {
                ImGui.InputText("##renameInput", ref RenameFileInput, 255);

                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    QueuedFileAction = new FileAction
                    {
                        BankDict = bankDict,
                        BinderEntry = curBinderEntry,
                        FilePath = filepath,
                        NewFilename = RenameFileInput,
                        ActionType = FileAction.FileActionType.Rename
                    };

                    IsFileActionQueued = true;
                }

                ImGui.EndMenu();
            }
            GUI.Tooltip(LOC.Get("HAVOK_FileView_ContextAction_Rename_TT"));

            // Insert
            if (ImGui.Selectable($"{LOC.Get("HAVOK_FileView_ContextAction_Insert")}##insertAction"))
            {
                if (PlatformUtils.Instance.OpenMultiFileDialog
                    (LOC.Get("HAVOK_FileView_ContextAction_Insert_Select_HKX_Files"),
                    new[] { "hkx", "dcx" }, out var paths))
                {
                    var inserts = new List<NewFileInsert>();

                    foreach (var curFilePath in paths)
                    {
                        var data = File.ReadAllBytes(curFilePath);
                        var newInsert = new NewFileInsert
                        {
                            FilePath = curFilePath,
                            FileData = data
                        };

                        inserts.Add(newInsert);
                    }

                    QueuedFileAction = new FileAction
                    {
                        BankDict = bankDict,
                        BinderEntry = curBinderEntry,
                        FilePath = filepath,
                        Inserts = inserts,
                        ActionType = FileAction.FileActionType.Insert
                    };

                    IsFileActionQueued = true;
                }
            }
            GUI.Tooltip(LOC.Get("HAVOK_FileView_ContextAction_Insert_TT"));

            // Export
            if (ImGui.Selectable($"{LOC.Get("HAVOK_FileView_ContextAction_Export")}##exportAction"))
            {
                // Ask for the destination each time, starting from the last one used (or the project folder)
                var defaultFolder = LastExportFolder ?? Project.Descriptor.ProjectPath;

                if (PlatformUtils.Instance.OpenFolderDialog(
                    LOC.Get("HAVOK_FileView_ContextAction_Export_Select_Folder"), out var exportFolder, defaultFolder))
                {
                    LastExportFolder = exportFolder;

                    QueuedFileAction = new FileAction
                    {
                        BankDict = bankDict,
                        BinderEntry = curBinderEntry,
                        FilePath = filepath,
                        MultipleFilePaths = SoftSelectEntries,
                        ExportFolder = exportFolder,
                        ActionType = FileAction.FileActionType.Export
                    };

                    IsFileActionQueued = true;
                }
            }
            GUI.Tooltip(LOC.Get("HAVOK_FileView_ContextAction_Export_TT"));

            ImGui.EndPopup();
        }
    }
    public void LoadHavokFile()
    {
        var data = View.HavokBank;
        var fileEntry = View.Selection.BinderFileEntry;
        var filePath = View.Selection.FilePath;

        if (View.Selection.CategoryMode is HavokCategoryMode.Animation)
        {
            data.LoadAnimationFile(fileEntry, filePath);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Behavior)
        {
            data.LoadBehaviorFile(fileEntry, filePath);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Character)
        {
            data.LoadCharacterFile(fileEntry, filePath);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Map_Collision)
        {
            data.LoadMapCollisionFile(fileEntry, filePath);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Asset_Collision)
        {
            data.LoadAssetCollisionFile(fileEntry, filePath);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Navmesh)
        {
            data.LoadNavmeshFile(fileEntry, filePath);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Cutscene)
        {
            data.LoadCutsceneFile(fileEntry, filePath);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Part_Collidable)
        {
            data.LoadPartFile(fileEntry, filePath);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Rumble)
        {
            data.LoadRumbleFile(fileEntry, filePath);
        }
    }


    public void ProcessFileAction()
    {
        if (QueuedFileAction == null)
            return;

        if (QueuedFileAction.ActionType is FileAction.FileActionType.Paste)
        {
            PasteFile(QueuedFileAction);
        }
        else if (QueuedFileAction.ActionType is FileAction.FileActionType.Delete)
        {
            DeleteFile(QueuedFileAction);
        }
        else if (QueuedFileAction.ActionType is FileAction.FileActionType.Rename)
        {
            RenameFile(QueuedFileAction);
        }
        else if (QueuedFileAction.ActionType is FileAction.FileActionType.Insert)
        {
            InsertFile(QueuedFileAction);
        }
        else if (QueuedFileAction.ActionType is FileAction.FileActionType.Export)
        {
            ExportFile(QueuedFileAction);
        }
        else if (QueuedFileAction.ActionType is FileAction.FileActionType.Compress)
        {
            CompressFile(QueuedFileAction);
        }
        else if (QueuedFileAction.ActionType is FileAction.FileActionType.ChangeCompression)
        {
            ChangeCompressionFile(QueuedFileAction);
        }

        QueuedFileAction = null;
    }

    public void CopyFile()
    {
        var data = View.HavokBank;

        if (View.Selection.CategoryMode is HavokCategoryMode.Animation)
        {
            CopyFileInternal(data.AnimationBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Behavior)
        {
            CopyFileInternal(data.BehaviorBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Character)
        {
            CopyFileInternal(data.CharacterBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Map_Collision)
        {
            CopyFileInternal(data.MapCollisionBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Asset_Collision)
        {
            CopyFileInternal(data.AssetCollisionBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Navmesh)
        {
            CopyFileInternal(data.NavmeshBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Cutscene)
        {
            CopyFileInternal(data.CutsceneBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Part_Collidable)
        {
            CopyFileInternal(data.PartBank);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Rumble)
        {
            CopyFileInternal(data.RumbleBank);
        }
    }

    public void CopyFileInternal(Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict)
    {
        var curBinder = bankDict[View.Selection.BinderFileEntry];

        ClipboardBinder = View.Selection.BinderFileEntry.Clone();
        ClipboardFileList.Clear();

        foreach (var entry in curBinder)
        {
            if (SoftSelectEntries.Contains(entry.Key))
            {
                ClipboardFileList.Add(entry.Key);
            }
        }
    }

    // File actions are staged: the bank returns an undoable action that changes the binder's in-memory copy,
    // and the view's action manager runs it. The binder is written on Save. The bank keeps every view's
    // selection on the same files while the change (or its undo/redo) runs.
    private bool IsCombinedCategory => View.HavokBank.IsCombinedCategory(View.Selection.CategoryMode);

    private void ExecuteBinderAction(HavokBinderAction action)
    {
        if (action != null)
        {
            View.ActionManager.ExecuteAction(action);
        }
    }

    public void PasteFile(FileAction fileAction)
    {
        var data = View.HavokBank;

        ExecuteBinderAction(IsCombinedCategory
            ? data.PasteCombinedHavokFile(fileAction)
            : data.PasteHavokFile(fileAction));
    }

    public void DeleteFile(FileAction fileAction)
    {
        var data = View.HavokBank;

        ExecuteBinderAction(IsCombinedCategory
            ? data.DeleteCombinedHavokFile(fileAction)
            : data.DeleteHavokFile(fileAction));
    }

    public void RenameFile(FileAction fileAction)
    {
        var data = View.HavokBank;

        ExecuteBinderAction(IsCombinedCategory
            ? data.RenameCombinedHavokFile(fileAction)
            : data.RenameHavokFile(fileAction));
    }

    public void SetRenameInput(string filepath)
    {
        if (filepath.Contains(".dcx"))
        {
            RenameFileInput = Path.GetFileNameWithoutExtension(
                Path.GetFileNameWithoutExtension(filepath));
        }
        else
        {
            RenameFileInput = Path.GetFileNameWithoutExtension(filepath);
        }
    }

    public void InsertFile(FileAction fileAction)
    {
        var data = View.HavokBank;

        ExecuteBinderAction(IsCombinedCategory
            ? data.InsertCombinedHavokFile(fileAction)
            : data.InsertHavokFile(fileAction));
    }

    public void ExportFile(FileAction fileAction)
    {
        var data = View.HavokBank;

        // Export writes straight to the chosen folder; it doesn't change the binder
        if (IsCombinedCategory)
        {
            data.ExportCombinedHavokFile(fileAction);
        }
        else
        {
            data.ExportHavokFile(fileAction);
        }
    }

    public void CompressFile(FileAction fileAction)
    {
        var data = View.HavokBank;

        // Compressing renames the entries (.hkx -> .hkx.dcx); the selection follows the new names
        ExecuteBinderAction(IsCombinedCategory
            ? data.CompressCombinedHavokFile(fileAction)
            : data.CompressHavokFile(fileAction));
    }

    public void ChangeCompressionFile(FileAction fileAction)
    {
        var data = View.HavokBank;

        ExecuteBinderAction(IsCombinedCategory
            ? data.ChangeCompressionCombinedHavokFile(fileAction)
            : data.ChangeCompressionHavokFile(fileAction));
    }

    public class FileAction
    {
        public FileActionType ActionType;

        public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> BankDict = new();

        public FileDictionaryEntry BinderEntry;

        public string FilePath;
        public List<string> MultipleFilePaths = new();
        public string NewFilename;
        public DCX.Type NewCompressionType = DCX.Type.Unknown;

        /// <summary>
        /// Where Export writes the files
        /// </summary>
        public string ExportFolder;

        public List<NewFileInsert> Inserts = new();

        public FileDictionaryEntry ClipboardBinder = new();

        public List<string> ClipboardFiles = new();

        public enum FileActionType
        {
            Paste,
            Delete,
            Rename,
            Insert,
            Export,
            Compress,
            ChangeCompression
        }

        public class NewFileInsert
        {
            public string FilePath;
            public byte[] FileData;
        }
    }
}