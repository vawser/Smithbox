using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.MaterialEditor;

/// <summary>
/// The list of each discrete material entry (.MTD or .MATBIN), in binder order, with the actions that add,
/// rename and remove them
/// </summary>
public class MaterialFileList
{
    public MaterialEditorView Parent;
    public ProjectEntry Project;

    private string FileListFilter = "";
    private bool ExactFileListFilter = false;

    // The kinds a material must all be to be listed (none: every material)
    private MaterialKind KindFilter = MaterialKind.None;

    // File actions: chosen in a row's context menu, opened as a popup outside the list, run after the list
    private enum FileOperation { None, Duplicate, Rename, Delete }

    private FileOperation PendingOperation = FileOperation.None;
    private FileOperation OpenOperation = FileOperation.None;
    private MaterialFileWrapper OperationFile;
    private IMaterialBinder OperationBinder;
    private string NameText = "";
    private Action DeferredAction;

    private const string NamePopupId = "###materialFileNamePopup";
    private const string DeletePopupId = "###materialFileDeletePopup";

    public MaterialFileList(MaterialEditorView view, ProjectEntry project)
    {
        Parent = view;
        Project = project;
    }

    private MaterialBank Bank => Project.Handler.MaterialData.PrimaryBank;

    public void Draw(float width, float height)
    {
        DisplayTitle();
        DisplayHeader();
        DisplayFileList(width, height);
        DisplayPopups();

        // Structure changes wait until the list is drawn, as they change the collections it walks
        if (DeferredAction != null)
        {
            var action = DeferredAction;
            DeferredAction = null;
            action();
        }
    }

    public void DisplayTitle()
    {
        // File List
        GUI.TitleHeader(
            LOC.Get("MAT_FileList_Header_File_List"),
            LOC.Get("MAT_FileList_Header_File_List_TT"));
    }

    public void DisplayHeader()
    {
        EditorQuickBar.BeginHeader("MaterialFileListHeaderSection");

        CogMenu();

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("materialEditor_FileList",
            ref FileListFilter, ref ExactFileListFilter);

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("materialFileSearchClear", ref FileListFilter);

        QuickActionBar();

        EditorQuickBar.EndHeader();
    }

    /// <summary>
    /// The selected material and its binder, for the header's actions; null when none is selected
    /// </summary>
    private (IMaterialBinder binder, MaterialFileWrapper file) SelectedMaterial()
    {
        var binder = Parent.Selection.SelectedBinder;
        var file = Parent.Selection.SelectedFileWrapper;

        return binder != null && file != null ? (binder, file) : (null, null);
    }

    private void CogMenu()
    {
        if (!EditorQuickBar.CogMenu("materialFileCogMenu"))
            return;

        var (binder, file) = SelectedMaterial();
        var hasFile = file != null;

        // Actions on the selected material, as its context menu
        if (EditorQuickBar.MenuItem("MAT_FileList_Action_Duplicate", "materialFileCogDuplicate",
            LOC.Get("MAT_FileList_Action_Duplicate_TT"), hasFile))
        {
            StartOperation(FileOperation.Duplicate, binder, file, UniqueName(file, "_copy"));
        }

        if (EditorQuickBar.MenuItem("MAT_FileList_Action_Rename", "materialFileCogRename",
            LOC.Get("MAT_FileList_Action_Rename_TT"), hasFile))
        {
            StartOperation(FileOperation.Rename, binder, file, MaterialBank.ShortNameOf(file.Key));
        }

        if (EditorQuickBar.MenuItem("MAT_Transfer_Copy", "materialFileCogCopy",
            LOC.Get("MAT_Transfer_Copy_TT"), hasFile))
        {
            MatDataTransfer.CopyToClipboard(file);
        }

        if (EditorQuickBar.MenuItem("MAT_Transfer_Paste", "materialFileCogPaste",
            LOC.Get("MAT_Transfer_Paste_TT"), hasFile))
        {
            DeferredAction = () => MatDataTransfer.PasteOver(Parent, binder, file);
        }

        if (EditorQuickBar.MenuItem("MAT_Transfer_Export", "materialFileCogExport",
            LOC.Get("MAT_Transfer_Export_TT"), hasFile))
        {
            DeferredAction = () => MatDataTransfer.Export(Project, file);
        }

        if (EditorQuickBar.MenuItem("MAT_Transfer_Import", "materialFileCogImport",
            LOC.Get("MAT_Transfer_Import_TT"), hasFile))
        {
            DeferredAction = () => MatDataTransfer.ImportNew(Parent, binder, file);
        }

        if (EditorQuickBar.MenuItem("MAT_FileList_Action_Delete", "materialFileCogDelete",
            LOC.Get("MAT_FileList_Action_Delete_TT"), hasFile))
        {
            StartOperation(FileOperation.Delete, binder, file, "");
        }

        ImGui.Separator();

        // Display Path
        EditorQuickBar.Checkbox("MAT_Cog_Full_Paths", "materialFileCogFullPaths",
            ref CFG.Current.MaterialEditor.MaterialEditor_FileList_DisplayFullPath, "MAT_Cog_Full_Paths_TT");

        // Modified Only: hide the materials that are the same as the game's
        EditorQuickBar.Checkbox("MAT_Cog_Modified_Only", "materialFileCogModifiedOnly",
            ref CFG.Current.MaterialEditor.MaterialEditor_FileList_Modified_Only, "MAT_FileList_Modified_Only_Off_TT");

        // Kinds: show only materials of the ticked kinds
        DisplayKindFilter();

        ImGui.EndPopup();
    }

    private void QuickActionBar()
    {
        var (binder, file) = SelectedMaterial();
        var hasFile = file != null;

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Clone, "materialFileDuplicateQuick",
            LOC.Get("MAT_FileList_Action_Duplicate_TT"), hasFile))
        {
            StartOperation(FileOperation.Duplicate, binder, file, UniqueName(file, "_copy"));
        }

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Pencil, "materialFileRenameQuick",
            LOC.Get("MAT_FileList_Action_Rename_TT"), hasFile))
        {
            StartOperation(FileOperation.Rename, binder, file, MaterialBank.ShortNameOf(file.Key));
        }

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Upload, "materialFileExportQuick",
            LOC.Get("MAT_Transfer_Export_TT"), hasFile))
        {
            DeferredAction = () => MatDataTransfer.Export(Project, file);
        }

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Download, "materialFileImportQuick",
            LOC.Get("MAT_Transfer_Import_TT"), hasFile))
        {
            DeferredAction = () => MatDataTransfer.ImportNew(Parent, binder, file);
        }

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Trash, "materialFileDeleteQuick",
            LOC.Get("MAT_FileList_Action_Delete_TT"), hasFile))
        {
            StartOperation(FileOperation.Delete, binder, file, "");
        }
    }

    /// <summary>
    /// The Kinds submenu of the cog: a checkbox per kind. Its label counts the ticked kinds, so a kind filter
    /// shows without opening it.
    /// </summary>
    private void DisplayKindFilter()
    {
        var activeCount = MaterialKinds.All.Count(k => KindFilter.HasFlag(k));
        var label = activeCount > 0 ? LOC.Get("MAT_Cog_Kinds_Active", activeCount) : LOC.Get("MAT_Cog_Kinds");

        var open = ImGui.BeginMenu($"{label}###materialFileCogKinds");

        if (activeCount > 0)
        {
            var names = MaterialKinds.All.Where(k => KindFilter.HasFlag(k)).Select(k => LOC.Get($"MAT_Kind_{k}"));
            GUI.Tooltip(LOC.Get("MAT_FileList_Kind_Filter_On_TT", string.Join(", ", names)));
        }
        else
        {
            GUI.Tooltip(LOC.Get("MAT_FileList_Kind_Filter_Off_TT"));
        }

        if (!open)
            return;

        foreach (var kind in MaterialKinds.All)
        {
            var ticked = KindFilter.HasFlag(kind);

            if (ImGui.Checkbox($"{LOC.Get($"MAT_Kind_{kind}")}##kindFilter_{kind}", ref ticked))
            {
                KindFilter = ticked ? KindFilter | kind : KindFilter & ~kind;
            }
            GUI.Tooltip(LOC.Get($"MAT_Kind_{kind}_TT"));
        }

        ImGui.Separator();

        ImGui.BeginDisabled(KindFilter == MaterialKind.None);
        if (ImGui.Button($"{LOC.Get("MAT_FileList_Kind_Filter_Clear")}##kindFilterClear"))
        {
            KindFilter = MaterialKind.None;
        }
        ImGui.EndDisabled();

        ImGui.EndMenu();
    }

    public void DisplayFileList(float width, float height)
    {
        ImGui.BeginChild("FileList", new Vector2(width, height), ImGuiChildFlags.Borders);

        var binder = Parent.Selection.SelectedBinder;

        if (binder != null && (Parent.Selection.SourceType is MaterialSourceType.MTD || MaterialUtils.SupportsMATBIN(Project)))
        {
            // Binder order, unreadable files included where they are
            var modifiedOnly = CFG.Current.MaterialEditor.MaterialEditor_FileList_Modified_Only;
            var vanilla = Parent.Editor.Vanilla;

            var filteredEntries = new List<string>();
            foreach (var key in binder.FileOrder)
            {
                if (!EditorFilters.IsMatch(FileListFilter, key, ExactFileListFilter, () => binder.GetFile(key) is { } f ? vanilla.StateOf(binder, f) switch { VanillaState.Added => VanillaStatus.Added, VanillaState.Modified => VanillaStatus.Modified, _ => VanillaStatus.None } : VanillaStatus.None))
                    continue;

                // Modified Only keeps added and changed materials, and everything while vanilla is loading
                if (modifiedOnly)
                {
                    var file = binder.GetFile(key);
                    if (file == null || vanilla.StateOf(binder, file) == VanillaState.Same)
                        continue;
                }

                // Kinds keep materials that are every ticked kind; unreadable files have no kind
                if (KindFilter != MaterialKind.None)
                {
                    var file = binder.GetFile(key);
                    if (file == null || (MaterialKinds.Of(file) & KindFilter) != KindFilter)
                        continue;
                }

                filteredEntries.Add(key);
            }

            if (Parent.Selection.ScrollToFile && Parent.Selection.SelectedFileWrapper != null)
            {
                Parent.Selection.ScrollToFile = false;
                MaterialUtils.ScrollToIndex(filteredEntries.IndexOf(Parent.Selection.SelectedFileKey));
            }

            var clipper = new ImGuiListClipper();
            clipper.Begin(filteredEntries.Count);

            while (clipper.Step())
            {
                for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                {
                    DisplayFileRow(binder, filteredEntries[i], i);
                }
            }

            clipper.End();
        }

        ImGui.EndChild();
    }

    private void DisplayFileRow(IMaterialBinder binder, string key, int index)
    {
        var curFile = binder.GetFile(key);

        // Files that failed to read: shown, greyed, so they don't look missing
        if (curFile == null)
        {
            ImGui.TextDisabled($"{GetPrettyName(key)} {Icons.ExclamationTriangle}");
            GUI.Tooltip(LOC.Get("MAT_FileList_Unreadable_File_TT"));
            return;
        }

        var displayName = GetPrettyName(key);

        // Mark files with unsaved changes
        if (curFile.IsDirty)
        {
            displayName = $"{displayName}*";
        }

        // Against the game's file (F7): modified and added files take the shared colour (no icons)
        var vanillaState = Parent.Editor.Vanilla.StateOf(binder, curFile);
        var coloured = VanillaMarkers.PushColour(vanillaState switch
        {
            VanillaState.Added => VanillaStatus.Added,
            VanillaState.Modified => VanillaStatus.Modified,
            _ => VanillaStatus.None
        });

        var clicked = ImGui.Selectable($"{displayName}##materialFileEntry_{key}", key == Parent.Selection.SelectedFileKey, ImGuiSelectableFlags.AllowDoubleClick | ImGuiSelectableFlags.AllowOverlap);

        VanillaMarkers.PopColour(coloured);
        if (vanillaState == VanillaState.Modified)
            GUI.Tooltip(LOC.Get("MAT_Vanilla_Modified"));
        else if (vanillaState == VanillaState.Added)
            GUI.Tooltip(LOC.Get("MAT_Vanilla_Added_TT"));

        if (clicked)
        {
            Parent.Selection.SelectFile(curFile);
            Parent.Selection.ScrollToFile = false;
        }

        // Arrow Selection, on the row's selectable
        if (ImGui.IsItemHovered() && Parent.Selection.SelectFileListEntry)
        {
            Parent.Selection.SelectFileListEntry = false;
            Parent.Selection.SelectFile(curFile);
            Parent.Selection.ScrollToFile = false;
        }

        if (ImGui.IsItemFocused())
        {
            if (InputManager.HasArrowSelection())
            {
                Parent.Selection.SelectFileListEntry = true;
            }
        }

        DisplayContextMenu(binder, curFile, index);
    }

    private void DisplayContextMenu(IMaterialBinder binder, MaterialFileWrapper file, int index)
    {
        if (!ImGui.BeginPopupContextItem($"materialFileContext_{index}"))
            return;

        // Duplicate
        if (ImGui.Selectable($"{LOC.Get("MAT_FileList_Action_Duplicate")}##duplicateFile"))
        {
            StartOperation(FileOperation.Duplicate, binder, file, UniqueName(file, "_copy"));
        }
        GUI.Tooltip(LOC.Get("MAT_FileList_Action_Duplicate_TT"));

        // Rename
        if (ImGui.Selectable($"{LOC.Get("MAT_FileList_Action_Rename")}##renameFile"))
        {
            StartOperation(FileOperation.Rename, binder, file, MaterialBank.ShortNameOf(file.Key));
        }
        GUI.Tooltip(LOC.Get("MAT_FileList_Action_Rename_TT"));

        ImGui.Separator();

        // Data transfer (F9): the material as JSON. Done after the list is drawn, as they change it or open dialogs
        if (ImGui.Selectable($"{LOC.Get("MAT_Transfer_Copy")}##copyMaterialJson"))
        {
            MatDataTransfer.CopyToClipboard(file);
        }
        GUI.Tooltip(LOC.Get("MAT_Transfer_Copy_TT"));

        if (ImGui.Selectable($"{LOC.Get("MAT_Transfer_Paste")}##pasteMaterialJson"))
        {
            DeferredAction = () => MatDataTransfer.PasteOver(Parent, binder, file);
        }
        GUI.Tooltip(LOC.Get("MAT_Transfer_Paste_TT"));

        if (ImGui.Selectable($"{LOC.Get("MAT_Transfer_Export")}##exportMaterialJson"))
        {
            DeferredAction = () => MatDataTransfer.Export(Project, file);
        }
        GUI.Tooltip(LOC.Get("MAT_Transfer_Export_TT"));

        if (ImGui.Selectable($"{LOC.Get("MAT_Transfer_Import")}##importMaterialJson"))
        {
            DeferredAction = () => MatDataTransfer.ImportNew(Parent, binder, file);
        }
        GUI.Tooltip(LOC.Get("MAT_Transfer_Import_TT"));

        // The models using the material (from the Used By scan, once one has run)
        RefFindUsagesMenu.Item(Project, RefTarget.Material(MaterialBank.ShortNameOf(file.Key)), $"materialFile_{index}", separatorBefore: true);

        ImGui.Separator();

        // Delete
        if (ImGui.Selectable($"{LOC.Get("MAT_FileList_Action_Delete")}##deleteFile"))
        {
            StartOperation(FileOperation.Delete, binder, file, "");
        }
        GUI.Tooltip(LOC.Get("MAT_FileList_Action_Delete_TT"));

        ImGui.EndPopup();
    }

    private void StartOperation(FileOperation operation, IMaterialBinder binder, MaterialFileWrapper file, string name)
    {
        PendingOperation = operation;
        OperationBinder = binder;
        OperationFile = file;
        NameText = name;
    }

    /// <summary>
    /// The short name plus a suffix, numbered until no material of this kind has it
    /// </summary>
    private string UniqueName(MaterialFileWrapper file, string suffix)
    {
        var stem = MaterialBank.ShortNameOf(file.Key);
        var candidate = $"{stem}{suffix}";

        for (var n = 2; Bank.IsShortNameTaken(Parent.Selection.SourceType, candidate); n++)
        {
            candidate = $"{stem}{suffix}{n}";
        }

        return candidate;
    }

    #region Popups
    private void DisplayPopups()
    {
        if (PendingOperation != FileOperation.None)
        {
            OpenOperation = PendingOperation;
            PendingOperation = FileOperation.None;
            ImGui.OpenPopup(OpenOperation == FileOperation.Delete ? DeletePopupId : NamePopupId);
        }

        DisplayNamePopup();
        DisplayDeletePopup();
    }

    /// <summary>
    /// Why a short name can't be used, or null if it can
    /// </summary>
    private string NameProblem(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return LOC.Get("MAT_FileList_Name_Empty");

        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.Contains('/') || name.Contains('\\'))
            return LOC.Get("MAT_FileList_Name_Invalid");

        var isOwnName = OpenOperation == FileOperation.Rename &&
            string.Equals(MaterialBank.ShortNameOf(OperationFile.Key), name, StringComparison.Ordinal);

        if (isOwnName)
            return "";

        // A case-only rename of the file itself is allowed
        var isOwnNameOtherCase = OpenOperation == FileOperation.Rename &&
            string.Equals(MaterialBank.ShortNameOf(OperationFile.Key), name, StringComparison.OrdinalIgnoreCase);

        if (!isOwnNameOtherCase && Bank.IsShortNameTaken(Parent.Selection.SourceType, name))
            return LOC.Get("MAT_FileList_Name_Taken", name);

        return null;
    }

    private void DisplayNamePopup()
    {
        var title = OpenOperation == FileOperation.Rename
            ? LOC.Get("MAT_FileList_Rename_Title")
            : LOC.Get("MAT_FileList_Duplicate_Title");

        ImGui.SetNextWindowSize(new Vector2(460, 0) * DPI.UIScale(), ImGuiCond.Always);

        var open = true;
        if (!ImGui.BeginPopupModal($"{title}{NamePopupId}", ref open, ImGuiWindowFlags.AlwaysAutoResize))
            return;

        if (OperationFile == null || OperationBinder?.GetFile(OperationFile.Key) != OperationFile)
        {
            ImGui.CloseCurrentPopup();
            ImGui.EndPopup();
            return;
        }

        GUI.WrappedText(LOC.Get(OpenOperation == FileOperation.Rename ? "MAT_FileList_Rename_Hint" : "MAT_FileList_Duplicate_Hint",
            MaterialBank.ShortNameOf(OperationFile.Key), OperationBinder.Name));

        if (OpenOperation == FileOperation.Rename)
            DisplayUsedByWarning(OperationFile);

        // Name
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("MAT_FileList_Name_Header"), LOC.Get("MAT_FileList_Name_Header_TT"));

        if (ImGui.IsWindowAppearing())
            ImGui.SetKeyboardFocusHere();

        ImGui.SetNextItemWidth(-1);
        ImGui.InputText("##materialFileName", ref NameText, 255);
        GUI.Tooltip(LOC.Get("MAT_FileList_Name_Header_TT"));
        var entered = ImGui.IsItemDeactivatedAfterEdit() && ImGui.IsKeyPressed(ImGuiKey.Enter);

        var name = NameText.Trim();
        var problem = NameProblem(name);

        if (!string.IsNullOrEmpty(problem))
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, problem);
        }
        else if (problem == null)
        {
            GUI.WrappedText(LOC.Get("MAT_FileList_Name_Result", MaterialBank.WithShortName(OperationFile.Key, name)));
        }

        GUI.Spacer();

        var canApply = problem == null;

        ImGui.BeginDisabled(!canApply);
        if (ImGui.Button($"{LOC.Get(OpenOperation == FileOperation.Rename ? "MAT_FileList_Action_Rename" : "MAT_FileList_Action_Duplicate")}##materialFileNameApply")
            || entered && canApply)
        {
            var operation = OpenOperation;
            var binder = OperationBinder;
            var file = OperationFile;

            DeferredAction = () => Apply(operation, binder, file, name);
            ImGui.CloseCurrentPopup();
        }
        ImGui.EndDisabled();

        ImGui.SameLine();
        if (ImGui.Button($"{LOC.Get("MAT_FileList_Cancel")}##materialFileNameCancel"))
        {
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    private void DisplayDeletePopup()
    {
        ImGui.SetNextWindowSize(new Vector2(460, 0) * DPI.UIScale(), ImGuiCond.Always);

        var open = true;
        if (!ImGui.BeginPopupModal($"{LOC.Get("MAT_FileList_Delete_Title")}{DeletePopupId}", ref open, ImGuiWindowFlags.AlwaysAutoResize))
            return;

        if (OperationFile == null || OperationBinder?.GetFile(OperationFile.Key) != OperationFile)
        {
            ImGui.CloseCurrentPopup();
            ImGui.EndPopup();
            return;
        }

        GUI.WrappedText(LOC.Get("MAT_FileList_Delete_Confirm", MaterialBank.ShortNameOf(OperationFile.Key), OperationBinder.Name));
        GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("MAT_FileList_Delete_Warning"));
        DisplayUsedByWarning(OperationFile);

        GUI.Spacer();

        if (ImGui.Button($"{LOC.Get("MAT_FileList_Action_Delete")}##materialFileDeleteApply"))
        {
            var binder = OperationBinder;
            var file = OperationFile;

            DeferredAction = () => Apply(FileOperation.Delete, binder, file, "");
            ImGui.CloseCurrentPopup();
        }

        ImGui.SameLine();
        if (ImGui.Button($"{LOC.Get("MAT_FileList_Cancel")}##materialFileDeleteCancel"))
        {
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    /// <summary>
    /// How many models the last Used By scan found using this material, for rename and delete
    /// </summary>
    private void DisplayUsedByWarning(MaterialFileWrapper file)
    {
        var usage = Parent.Editor.Usage;

        if (!usage.HasScan)
        {
            GUI.WrappedText(LOC.Get("MAT_FileList_Used_By_Unknown"));
            return;
        }

        var count = usage.UsesOf(MaterialBank.ShortNameOf(file.Key)).Count;

        if (count > 0)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("MAT_FileList_Used_By_Warning", count));
        else
            GUI.WrappedText(LOC.Get("MAT_FileList_Used_By_None"));
    }

    private void Apply(FileOperation operation, IMaterialBinder binder, MaterialFileWrapper file, string name)
    {
        var editor = Parent.Editor;

        switch (operation)
        {
            case FileOperation.Duplicate:
                var duplicate = new MatDuplicateFile(editor, Bank, binder, file, name);
                Parent.ActionManager.ExecuteAction(duplicate);
                Parent.Selection.SelectFile(duplicate.NewFile);
                break;

            case FileOperation.Rename:
                Parent.ActionManager.ExecuteAction(new MatRenameFile(editor, Bank, binder, file, name));
                Parent.Selection.ScrollToFile = true;
                break;

            case FileOperation.Delete:
                Parent.ActionManager.ExecuteAction(new MatDeleteFile(editor, Bank, binder, file));
                break;
        }
    }
    #endregion

    public string GetPrettyName(string path)
    {
        var newName = path;

        if(!CFG.Current.MaterialEditor.MaterialEditor_FileList_DisplayFullPath)
        {
            newName = Path.GetFileNameWithoutExtension(newName);
        }

        return newName;
    }
}
