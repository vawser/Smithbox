using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.TextureViewer;

public class TexInternalFileList
{
    public TexEditorView View;
    public ProjectEntry Project;

    private string TpfFileListFilter = "";
    private bool ExactTpfFileListFilter = false;

    public TexInternalFileList(TexEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    /// <summary>
    /// The main UI for the file container list view
    /// </summary>
    public void Display(float width, float height)
    {
        GUI.TitleHeader(
            LOC.Get("TEXVIEW_InternalFileList_Header_Files"),
            LOC.Get("TEXVIEW_InternalFileList_Header_Files_TT"));

        DisplayHeader();

        ImGui.BeginChild("TpfList", new Vector2(0, 0), ImGuiChildFlags.Borders);

        if (View.Selection.SelectedBinder != null)
        {
            int index = 0;

            // Binder order; a snapshot, as a context menu command can add or remove TPFs during the loop
            var container = View.Selection.SelectedBinder;
            var entries = container.OrderedFiles()
                .Select(f => new KeyValuePair<BinderFile, TPF>(f, container.Files[f]))
                .ToList();

            foreach (var entry in entries)
            {
                var file = entry.Key;
                var tpfEntry = entry.Value;

                var isMatch = EditorFilters.IsMatch(
                    TpfFileListFilter, file.Name, ExactTpfFileListFilter,
                    () => Project.Handler.TextureData.PrimaryBank.Vanilla.TpfStatus(View.Selection.SelectedFileEntry, container.Loose, file.Name),
                    "", true);

                if (isMatch)
                {
                    var displayName = file.Name;

                    var isSelected = false;
                    if(View.Selection.SelectedTpfKey == file.Name)
                    {
                        isSelected = true;
                    }

                    // Unsaved changes are yellow; otherwise the saved TPF takes the vanilla colour
                    var isModified = View.Selection.SelectedBinder.ModifiedFiles.Contains(file);
                    var status = isModified ? VanillaStatus.None
                        : Project.Handler.TextureData.PrimaryBank.Vanilla.TpfStatus(View.Selection.SelectedFileEntry, container.Loose, file.Name);

                    var pushed = false;
                    if (isModified)
                    {
                        displayName = $"{displayName} *";
                        ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_TextureEditor_ModifiedFile_Text);
                        pushed = true;
                    }
                    else
                    {
                        pushed = VanillaMarkers.PushColour(status);
                    }

                    // Texture row (the id stays the file name, so the row keeps its state when the marker appears)
                    var clicked = ImGui.Selectable($@"{displayName}###{file.Name}{index}", isSelected);

                    VanillaMarkers.PopColour(pushed);

                    if (isModified)
                        GUI.Tooltip(LOC.Get("TEXVIEW_FileList_Modified_TT"));
                    else if (pushed)
                        VanillaMarkers.Tooltip(status);

                    if (clicked)
                    {
                        View.Selection.SelectTpfFile(entry.Key, entry.Value);
                        View.Editor.ViewHandler.ActiveView = View;
                        View.Selection.AutoSelectTexture = true;
                    }

                    // Arrow Selection
                    if (ImGui.IsItemHovered() && View.Selection.SelectTpf)
                    {
                        View.Selection.SelectTpf = false;
                        View.Selection.SelectTpfFile(entry.Key, entry.Value);
                        View.Selection.AutoSelectTexture = true;
                    }

                    if (ImGui.IsItemFocused())
                    {
                        if (InputManager.HasArrowSelection())
                        {
                            View.Selection.SelectTpf = true;
                        }
                    }

                    if (index == 0 && View.Selection.AutoSelectTpf)
                    {
                        View.Selection.AutoSelectTpf = false;
                        View.Selection.SelectTpfFile(entry.Key, entry.Value);
                        View.Editor.ViewHandler.ActiveView = View;
                        View.Selection.AutoSelectTexture = true;
                    }
                }

                ContextMenu(file, tpfEntry, index);

                index++;
            }
        }

        ImGui.EndChild();
    }

    /// <summary>The list's header: cog, search, clear, then the quick actions for the selected TPF</summary>
    private void DisplayHeader()
    {
        EditorQuickBar.BeginHeader("textureViewer_TpfList");

        CogMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar("textureViewer_TpfList", ref TpfFileListFilter, ref ExactTpfFileListFilter);
        ImGui.SameLine();

        EditorQuickBar.ClearSearch("texTpfListClear", ref TpfFileListFilter);
        ImGui.SameLine();

        QuickActionBar();

        EditorQuickBar.EndHeader();
    }

    /// <summary>The TPFs of the selected container can be added, removed and renamed (a binder of PC TPFs)</summary>
    private bool CanEditTpfs => View.GetEditableContainer() != null;

    /// <summary>A TPF is selected in a container whose TPFs can be edited</summary>
    private bool CanEditSelectedTpf => CanEditTpfs && View.Selection.SelectedTpfBinderFile != null;

    /// <summary>The selected TPF's textures can be edited (a PC TPF), and no import is running</summary>
    private bool CanImport => View.GetEditTarget() != null && !View.TextureImport.IsRunning;

    private void CogMenu()
    {
        if (!EditorQuickBar.CogMenu("texTpfListCogMenu"))
            return;

        var file = View.Selection.SelectedTpfBinderFile;
        var tpf = View.Selection.SelectedTpf;
        var exportFolder = CFG.Current.TextureViewer.TextureViewerToolbar_ExportTextureLocation;

        // Actions: TPFs
        if (EditorQuickBar.MenuItem("TEXVIEW_InternalFileList_Context_Add_TPF", "texTpfCogAdd",
            LOC.Get("TEXVIEW_InternalFileList_Context_Add_TPF_TT"), CanEditTpfs))
            View.Commands.AddEmptyTpf();

        if (EditorQuickBar.MenuItem("TEXVIEW_InternalFileList_Context_Duplicate_TPF", "texTpfCogDuplicate",
            LOC.Get("TEXVIEW_InternalFileList_Context_Duplicate_TPF_TT"), CanEditSelectedTpf, InputManager.GetHint(KeybindID.Duplicate)))
            View.Commands.DuplicateTpf(file);

        if (EditorQuickBar.MenuItem("TEXVIEW_InternalFileList_Context_Rename_TPF", "texTpfCogRename",
            LOC.Get("TEXVIEW_InternalFileList_Context_Rename_TPF_TT"), CanEditSelectedTpf))
            View.Commands.RenameTpf(file);

        if (EditorQuickBar.MenuItem("TEXVIEW_InternalFileList_Context_Delete_TPF", "texTpfCogDelete",
            LOC.Get("TEXVIEW_InternalFileList_Context_Delete_TPF_TT"), CanEditSelectedTpf, InputManager.GetHint(KeybindID.Delete)))
            View.Commands.DeleteTpf(file);

        ImGui.Separator();

        // Actions: the selected TPF's textures
        if (EditorQuickBar.MenuItem("TEXVIEW_InternalFileList_Context_Add_Texture", "texTpfCogAddTexture",
            LOC.Get("TEXVIEW_InternalFileList_Context_Add_Texture_TT"), CanImport))
            View.TextureImport.AddFromDialog();

        if (EditorQuickBar.MenuItem("TEXVIEW_InternalFileList_Context_Replace_Folder", "texTpfCogReplaceFolder",
            LOC.Get("TEXVIEW_TexImport_Replace_Folder_TT"), CanImport))
            View.TextureImport.ReplaceMatchingFromFolderDialog();

        if (EditorQuickBar.MenuItem("TEXVIEW_InternalFileList_Context_Paste_Textures", "texTpfCogPaste",
            LOC.Get("TEXVIEW_InternalFileList_Context_Paste_Textures_TT"), View.Commands.CanPaste, InputManager.GetHint(KeybindID.Paste)))
            View.Commands.PasteTextures();

        ImGui.Separator();

        // Actions: export
        if (EditorQuickBar.MenuItem("TEXVIEW_Cog_Tpf_Export_TPF", "texTpfCogExport",
            LOC.Get("TEXVIEW_InternalFileList_Context_TPF_TT", exportFolder), tpf != null))
            _ = View.ToolView.TextureExport.ExportTPFAsync(tpf, Path.GetFileName(file.Name));

        if (EditorQuickBar.MenuItem("TEXVIEW_Cog_Tpf_Export_Textures", "texTpfCogExportTextures",
            LOC.Get("TEXVIEW_InternalFileList_Context_All_Textures_TT", exportFolder), tpf != null))
            _ = View.ToolView.TextureExport.ExportTexturesFromTPFAsync(tpf);

        ImGui.EndPopup();
    }

    private void QuickActionBar()
    {
        var file = View.Selection.SelectedTpfBinderFile;
        var tpf = View.Selection.SelectedTpf;

        // Add TPF
        if (EditorQuickBar.Button(Icons.Plus, "texTpfQuickAdd", LOC.Get("TEXVIEW_InternalFileList_Context_Add_TPF_TT"), CanEditTpfs))
            View.Commands.AddEmptyTpf();
        ImGui.SameLine();

        // Duplicate TPF
        if (EditorQuickBar.Button(Icons.Clone, "texTpfQuickDuplicate", LOC.Get("TEXVIEW_InternalFileList_Context_Duplicate_TPF_TT"), CanEditSelectedTpf))
            View.Commands.DuplicateTpf(file);
        ImGui.SameLine();

        // Rename TPF
        if (EditorQuickBar.Button(Icons.Pencil, "texTpfQuickRename", LOC.Get("TEXVIEW_InternalFileList_Context_Rename_TPF_TT"), CanEditSelectedTpf))
            View.Commands.RenameTpf(file);
        ImGui.SameLine();

        // Delete TPF
        if (EditorQuickBar.Button(Icons.Trash, "texTpfQuickDelete", LOC.Get("TEXVIEW_InternalFileList_Context_Delete_TPF_TT"), CanEditSelectedTpf))
            View.Commands.DeleteTpf(file);
        ImGui.SameLine();

        // Export TPF
        if (EditorQuickBar.Button(Icons.Download, "texTpfQuickExport",
            LOC.Get("TEXVIEW_InternalFileList_Context_TPF_TT", CFG.Current.TextureViewer.TextureViewerToolbar_ExportTextureLocation), tpf != null))
            _ = View.ToolView.TextureExport.ExportTPFAsync(tpf, Path.GetFileName(file.Name));
    }

    private void ContextMenu(BinderFile entry, TPF tpf, int index)
    {
        var filename = Path.GetFileName(entry.Name);

        if (ImGui.BeginPopupContextItem($"context_{entry.Name}{index}"))
        {
            if(ImGui.BeginMenu($"{LOC.Get("TEXVIEW_InternalFileList_Context_Header_Export")}##exportMenuHeader"))
            {
                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_TPF")}##tpfAction"))
                {
                    _ = View.ToolView.TextureExport.ExportTPFAsync(tpf, filename);
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_InternalFileList_Context_TPF_TT", CFG.Current.TextureViewer.TextureViewerToolbar_ExportTextureLocation));

                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_All_Textures")}##allTexturesAction"))
                {
                    _ = View.ToolView.TextureExport.ExportTexturesFromTPFAsync(tpf);
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_InternalFileList_Context_All_Textures_TT", CFG.Current.TextureViewer.TextureViewerToolbar_ExportTextureLocation));

                ImGui.EndMenu();
            }

            ImGui.Separator();

            if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_Copy_Path")}##copyPath"))
            {
                ImGui.SetClipboardText(entry.Name);
            }
            GUI.Tooltip(LOC.Get("TEXVIEW_InternalFileList_Context_Copy_Path_TT"));

            if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_Copy_Filename")}##copyFilename"))
            {
                ImGui.SetClipboardText(filename);
            }
            GUI.Tooltip(LOC.Get("TEXVIEW_InternalFileList_Context_Copy_Filename_TT"));

            // Textures of the selected TPF, PC only
            var target = View.GetEditTarget();
            if (target != null && target.Tpf == tpf)
            {
                ImGui.Separator();

                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_Add_Texture")}##addTexture", "", false, !View.TextureImport.IsRunning))
                {
                    View.TextureImport.AddFromDialog();
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_InternalFileList_Context_Add_Texture_TT"));

                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_Replace_Folder")}##replaceFolder", "", false, !View.TextureImport.IsRunning))
                {
                    View.TextureImport.ReplaceMatchingFromFolderDialog();
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_TexImport_Replace_Folder_TT"));

                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_Paste_Textures")}##pasteTextures", InputManager.GetHint(KeybindID.Paste), false, View.Commands.CanPaste))
                {
                    View.Commands.PasteTextures();
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_InternalFileList_Context_Paste_Textures_TT"));
            }

            // TPFs of the container: real binders of PC TPFs only
            if (View.GetEditableContainer() == View.Selection.SelectedBinder && View.Selection.SelectedBinder != null && View.Selection.SelectedBinder.Files.ContainsKey(entry))
            {
                ImGui.Separator();

                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_Add_TPF")}##addTpf"))
                {
                    View.Selection.SelectTpfFile(entry, tpf);
                    View.Commands.AddEmptyTpf();
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_InternalFileList_Context_Add_TPF_TT"));

                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_Duplicate_TPF")}##duplicateTpf", InputManager.GetHint(KeybindID.Duplicate)))
                {
                    View.Commands.DuplicateTpf(entry);
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_InternalFileList_Context_Duplicate_TPF_TT"));

                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_Rename_TPF")}##renameTpf"))
                {
                    View.Commands.RenameTpf(entry);
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_InternalFileList_Context_Rename_TPF_TT"));

                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_InternalFileList_Context_Delete_TPF")}##deleteTpf", InputManager.GetHint(KeybindID.Delete)))
                {
                    View.Commands.DeleteTpf(entry);
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_InternalFileList_Context_Delete_TPF_TT"));
            }

            ImGui.EndPopup();
        }
    }
}
