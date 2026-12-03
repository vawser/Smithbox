using Hexa.NET.ImGui;
using Microsoft.Extensions.Logging;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.ModelEditor;
using StudioCore.Logger;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;


namespace StudioCore.Editors.FileBrowser;

public class FileItemView
{
    public FileEditorView Parent;
    public ProjectEntry Project;

    private string InternalFileListFilter = "";
    private bool ExactInternalFileListFilter = false;

    private string TextureFileListFilter = "";
    private bool ExactTextureFileListFilter = false;

    private readonly FilePreview Preview;

    public FileItemView(FileEditorView view, ProjectEntry project)
    {
        Parent = view;
        Project = project;

        Preview = new FilePreview(view, project);
    }

    public void Display()
    {
        GUI.TitleHeader(
            LOC.Get("FILE_ItemViewer_Header"),
            LOC.Get("FILE_ItemViewer_Header_TT"));

        DisplayItemViewer();
    }

    private void DisplayItemViewer()
    {
        if(Parent.Selection.SelectedVfsFile != null)
        {
            DisplayVfsItem();
        }
    }

    /// <summary>
    /// The container's entries as a tree. Nested binders open like folders. Click selects one entry, Ctrl-click
    /// adds or removes it from the selection used by Export Selected Internal Files.
    /// </summary>
    private void DrawInternalNodes(List<InternalNode> nodes)
    {
        var selection = Parent.Selection;
        var filtering = !string.IsNullOrWhiteSpace(InternalFileListFilter);

        foreach (var node in nodes)
        {
            var matches = EditorFilters.IsMatch(InternalFileListFilter, node.Name, ExactInternalFileListFilter);
            var childMatches = filtering && node.Children.Count > 0 && AnyChildMatches(node);

            if (!matches && !childMatches)
                continue;

            var flags = ImGuiTreeNodeFlags.SpanFullWidth | ImGuiTreeNodeFlags.OpenOnArrow;

            if (node.Children.Count == 0)
                flags |= ImGuiTreeNodeFlags.Leaf | ImGuiTreeNodeFlags.NoTreePushOnOpen;

            if (selection.SelectedInternalKeys.Contains(node.Key))
                flags |= ImGuiTreeNodeFlags.Selected;

            if (childMatches)
                ImGui.SetNextItemOpen(true, ImGuiCond.Always);

            var open = ImGui.TreeNodeEx($"{node.Name}##internal_{node.Key.GetHashCode()}", flags);

            if (ImGui.IsItemClicked(ImGuiMouseButton.Left) && !ImGui.IsItemToggledOpen())
            {
                if (ImGui.GetIO().KeyCtrl)
                {
                    if (!selection.SelectedInternalKeys.Remove(node.Key))
                    {
                        selection.SelectedInternalKeys.Add(node.Key);
                        selection.SelectedInternalFile = node.Key;
                    }
                    else if (selection.SelectedInternalFile == node.Key)
                    {
                        selection.SelectedInternalFile = "";
                    }
                }
                else
                {
                    selection.SelectedInternalKeys.Clear();
                    selection.SelectedInternalKeys.Add(node.Key);
                    selection.SelectedInternalFile = node.Key;
                }

                selection.SelectedInternalTexFile = "";
            }

            if (open && node.Children.Count > 0)
            {
                DrawInternalNodes(node.Children);
                ImGui.TreePop();
            }
        }
    }

    private bool AnyChildMatches(InternalNode node)
    {
        foreach (var child in node.Children)
        {
            if (EditorFilters.IsMatch(InternalFileListFilter, child.Name, ExactInternalFileListFilter) || AnyChildMatches(child))
                return true;
        }

        return false;
    }

    private void DisplayDetails(FileDetails details)
    {
        if (details == null)
            return;

        // Source, coloured as in the File List
        switch (details.Source)
        {
            case FileSource.ProjectOverride:
                ImGui.TextColored(UI.Current.ImGui_Vanilla_Modified_Text, LOC.Get("FILE_ItemViewer_Source_Override"));
                break;
            case FileSource.ProjectOnly:
                ImGui.TextColored(UI.Current.ImGui_Vanilla_Added_Text, LOC.Get("FILE_ItemViewer_Source_Project_Only"));
                break;
            default:
                ImGui.Text(LOC.Get("FILE_ItemViewer_Source_Vanilla"));
                break;
        }

        if (details.StoredIn != "")
            ImGui.Text(LOC.Get("FILE_ItemViewer_Stored_In", details.StoredIn));

        if (details.Size >= 0)
            ImGui.Text(LOC.Get("FILE_ItemViewer_Size", FormatSize(details.Size), details.Size.ToString("N0")));

        if (details.Format != "")
        {
            ImGui.Text(LOC.Get("FILE_ItemViewer_Format", details.Format,
                details.Compression is "" or "None" ? LOC.Get("FILE_ItemViewer_Uncompressed") : details.Compression));
        }

        if (details.EntryCount >= 0)
            ImGui.Text(LOC.Get("FILE_ItemViewer_Entry_Count", details.EntryCount));
    }

    private static string FormatSize(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB"];
        double value = bytes;
        var unit = 0;

        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        return unit == 0 ? $"{bytes} B" : $"{value:0.##} {units[unit]}";
    }

    public void DisplayVfsItem()
    {
        // Window height is already in scaled pixels, so no extra DPI factor here
        var sectionHeight = ImGui.GetWindowHeight() * 0.3f;
        var sectionSize = new Vector2(0, sectionHeight);

        var entry = Parent.Selection.SelectedVfsFile;

        // Main Container
        GUI.SimpleHeader(
            LOC.Get("FILE_ItemViewer_Main_File_Header"),
            LOC.Get("FILE_ItemViewer_Main_File_Header_TT"));

        ImGui.BeginChild("MainFileSection", new Vector2(0, 0), ImGuiChildFlags.Borders | ImGuiChildFlags.AutoResizeY);

        ImGui.Text($"{LOC.Get("FILE_ItemViewer_MainFile_Name", entry.Filename)}");
        ImGui.Text($"{LOC.Get("FILE_ItemViewer_MainFile_Path", entry.Path)}");

        DisplayDetails(Parent.Selection.Details);

        // Open in Editor, with the selected texture when there is one
        var actions = Parent.Editor.Actions;
        if (actions.GetOpenCommand(entry, Parent.Selection.SelectedInternalTexFile, out var editorName) != null)
        {
            if (ImGui.Button($"{LOC.Get("FILE_Actions_Open_In_Editor", editorName)}##itemOpenInEditor"))
            {
                actions.OpenInEditor(entry, Parent.Selection.SelectedInternalTexFile);
            }
            GUI.Tooltip(LOC.Get("FILE_Actions_Open_In_Editor_TT"));
        }

        ImGui.EndChild();

        if (Parent.Selection.IsLoading)
        {
            ImGui.Text(LOC.Get("FILE_ItemViewer_Loading"));
            return;
        }

        // Binder Entries: only for binders, so loose files don't get an empty filter and list
        if (Parent.Selection.HasInternalFiles)
        {
            GUI.SimpleHeader(
                LOC.Get("FILE_ItemViewer_Binder_File_Header"),
                LOC.Get("FILE_ItemViewer_Binder_File_Header_TT"));

            DisplayBinderHeader();

            ImGui.BeginChild("internalFileSection", sectionSize, ImGuiChildFlags.Borders);

            DrawInternalNodes(Parent.Selection.InternalNodes);

            ImGui.EndChild();
        }

        // TPF Entries
        if (Parent.Selection.InternalTextureList.Count > 0)
        {
            GUI.SimpleHeader(
                LOC.Get("FILE_ItemViewer_Texture_File_Header"),
                LOC.Get("FILE_ItemViewer_Texture_File_Header_TT"));

            DisplayTextureHeader();

            ImGui.BeginChild("internalTexFileSection", sectionSize, ImGuiChildFlags.Borders);

            foreach (var texEntry in Parent.Selection.InternalTextureList)
            {
                var containerFile = texEntry.Key;
                var texNames = texEntry.Value;

                if (!LocatorUtils.IsTPF(Parent.Selection.SelectedVfsFile.Path))
                {
                    if (containerFile != Parent.Selection.SelectedInternalFile)
                        continue;
                }

                foreach (var tex in texNames)
                {
                    var isMatch = EditorFilters.IsMatch(TextureFileListFilter, tex, ExactTextureFileListFilter);

                    if (!isMatch)
                        continue;

                    var selected = false;
                    if (tex == Parent.Selection.SelectedInternalTexFile)
                    {
                        selected = true;
                    }

                    if (ImGui.Selectable($"{tex}##fileTexEntry_{tex.GetHashCode()}", selected))
                    {
                        Parent.Selection.SelectedInternalTexFile = tex;
                    }
                }
            }

            ImGui.EndChild();
        }

        // Preview of the texture, inner file or file selected above
        Preview.Display();
    }

    // Binder Entries header: cog menu, search and quick action bar

    private void DisplayBinderHeader()
    {
        EditorQuickBar.BeginHeader("fileBrowser_InternalFileList");

        BinderCogMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar("fileBrowser_InternalFileList", ref InternalFileListFilter, ref ExactInternalFileListFilter);
        ImGui.SameLine();

        EditorQuickBar.ClearSearch("internalFileSearchClear", ref InternalFileListFilter);
        ImGui.SameLine();

        BinderQuickActionBar();

        EditorQuickBar.EndHeader();
    }

    private void BinderCogMenu()
    {
        if (!EditorQuickBar.CogMenu("internalFileCogMenu"))
            return;

        var exporter = Parent.ToolView.ExtractTool;
        var selection = Parent.Selection;

        // Actions: on the selected entries or the whole container
        if (EditorQuickBar.MenuItem("FILE_FileExporter_Export_Internal_File", "internalCogExportEntry",
            LOC.Get("FILE_FileExporter_Export_Internal_File_TT"), !string.IsNullOrEmpty(selection.SelectedInternalFile)))
            exporter.ExportInternalFile();

        var selectedCount = selection.SelectedInternalKeys.Count;
        if (ImGui.MenuItem($"{LOC.Get("FILE_FileExporter_Export_Selected_Internal", selectedCount)}##internalCogExportSelected",
            "", false, selectedCount > 0))
            exporter.ExportSelectedInternalFiles();
        TooltipWhenDisabled(LOC.Get("FILE_FileExporter_Export_Selected_Internal_TT"));

        if (EditorQuickBar.MenuItem("FILE_FileExporter_Export_Unpacked", "internalCogExportUnpacked",
            LOC.Get("FILE_FileExporter_Export_Unpacked_TT")))
            exporter.ExportContainerUnpacked();

        ImGui.Separator();

        // Submenus
        exporter.DisplayOptionsMenu("internalCog");

        ImGui.EndPopup();
    }

    private void BinderQuickActionBar()
    {
        var exporter = Parent.ToolView.ExtractTool;
        var selectedCount = Parent.Selection.SelectedInternalKeys.Count;

        // Export Selected Entries
        if (EditorQuickBar.Button(Icons.Download, "internalQuickExportSelected",
            $"{LOC.Get("FILE_FileExporter_Export_Selected_Internal", selectedCount)}\n{LOC.Get("FILE_FileExporter_Export_Selected_Internal_TT")}",
            selectedCount > 0))
            exporter.ExportSelectedInternalFiles();
        ImGui.SameLine();

        // Export Container Unpacked
        if (EditorQuickBar.Button(Icons.Archive, "internalQuickExportUnpacked",
            $"{LOC.Get("FILE_FileExporter_Export_Unpacked")}\n{LOC.Get("FILE_FileExporter_Export_Unpacked_TT")}"))
            exporter.ExportContainerUnpacked();
    }

    // Textures header: cog menu, search and quick action bar

    private void DisplayTextureHeader()
    {
        EditorQuickBar.BeginHeader("fileBrowser_TextureFileList");

        TextureCogMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar("fileBrowser_TextureFileList", ref TextureFileListFilter, ref ExactTextureFileListFilter);
        ImGui.SameLine();

        EditorQuickBar.ClearSearch("textureFileSearchClear", ref TextureFileListFilter);
        ImGui.SameLine();

        TextureQuickActionBar();

        EditorQuickBar.EndHeader();
    }

    private void TextureCogMenu()
    {
        if (!EditorQuickBar.CogMenu("textureFileCogMenu"))
            return;

        var exporter = Parent.ToolView.ExtractTool;
        var hasTexture = !string.IsNullOrEmpty(Parent.Selection.SelectedInternalTexFile);

        // Actions: on the selected texture
        if (EditorQuickBar.MenuItem("FILE_FileExporter_Export_Texture_File", "textureCogExport",
            LOC.Get("FILE_FileExporter_Export_Texture_File_TT"), hasTexture))
            exporter.ExportTextureFile();

        if (ImGui.MenuItem($"{LOC.Get("FILE_Actions_Open_In_Editor", LOC.Get("FILE_Actions_Editor_Texture"))}##textureCogOpen",
            "", false, CanOpenTexture()))
            OpenTexture();
        TooltipWhenDisabled(LOC.Get("FILE_Cog_Open_Texture_TT"));

        ImGui.Separator();

        // Submenus
        exporter.DisplayOptionsMenu("textureCog");

        ImGui.EndPopup();
    }

    private void TextureQuickActionBar()
    {
        var exporter = Parent.ToolView.ExtractTool;

        // Export Texture
        if (EditorQuickBar.Button(Icons.Download, "textureQuickExport",
            $"{LOC.Get("FILE_FileExporter_Export_Texture_File")}\n{LOC.Get("FILE_FileExporter_Export_Texture_File_TT")}",
            !string.IsNullOrEmpty(Parent.Selection.SelectedInternalTexFile)))
            exporter.ExportTextureFile();
        ImGui.SameLine();

        // Open in Texture Viewer
        if (EditorQuickBar.Button(Icons.ExternalLink, "textureQuickOpen",
            $"{LOC.Get("FILE_Actions_Open_In_Editor", LOC.Get("FILE_Actions_Editor_Texture"))}\n{LOC.Get("FILE_Cog_Open_Texture_TT")}",
            CanOpenTexture()))
            OpenTexture();
    }

    /// <summary>
    /// Whether the selected texture can open in the Texture Viewer: a texture is selected and the Texture Viewer
    /// takes its file (a texture inside a model or map binder has no Texture Viewer command)
    /// </summary>
    private bool CanOpenTexture()
    {
        var selection = Parent.Selection;

        if (selection.SelectedVfsFile == null || string.IsNullOrEmpty(selection.SelectedInternalTexFile))
            return false;

        var command = Parent.Editor.Actions.GetOpenCommand(selection.SelectedVfsFile, selection.SelectedInternalTexFile, out _);

        return command != null && command.StartsWith("texture/");
    }

    private void OpenTexture() =>
        Parent.Editor.Actions.OpenInEditor(Parent.Selection.SelectedVfsFile, Parent.Selection.SelectedInternalTexFile);

    /// <summary>A menu item's tooltip, also shown while it is disabled</summary>
    private static void TooltipWhenDisabled(string tooltip)
    {
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(tooltip);
    }

}
