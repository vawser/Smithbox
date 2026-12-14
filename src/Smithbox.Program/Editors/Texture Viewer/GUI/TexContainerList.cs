using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace StudioCore.Editors.TextureViewer;

public class TexContainerList
{
    public TexEditorView View;
    public ProjectEntry Project;

    private string FileListFilter = "";
    private bool ExactFileListFilter = false;

    public TexContainerList(TexEditorView view, ProjectEntry project)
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
            LOC.Get("TEXVIEW_ContainerList_Header_Containers"),
            LOC.Get("TEXVIEW_ContainerList_Header_Containers_TT"));

        // Texture or GFX mode, for projects with menu movies
        if (View.HasMovies)
        {
            var mode = View.Mode;
            ImGui.SetNextItemWidth(-1);
            if (ImGui.BeginCombo("##textureViewerMode", ModeName(mode)))
            {
                foreach (var option in Enum.GetValues<TexEditorView.EditorMode>())
                {
                    if (ImGui.Selectable($"{ModeName(option)}##mode{option}", option == mode))
                        View.Mode = option;
                    GUI.Tooltip(LOC.Get(option == TexEditorView.EditorMode.Gfx ? "TEXVIEW_Mode_GFX_TT" : "TEXVIEW_Mode_Texture_TT"));
                }
                ImGui.EndCombo();
            }
            GUI.Tooltip(LOC.Get("TEXVIEW_Mode_TT"));
        }

        DisplayHeader();

        ImGui.BeginChild("ContainerList", new Vector2(0, 0), ImGuiChildFlags.Borders);

        // GFX mode: the menu movies, one list
        if (View.Mode == TexEditorView.EditorMode.Gfx)
        {
            DisplayMovieList();
            ImGui.EndChild();
            return;
        }

        ImGui.BeginTabBar("sourceTabs");

        //DisplayDebugSection();
        DisplayFileCategories_DES();
        DisplayFileCategories_DS1();
        DisplayFileCategories_DS2();
        DisplayFileCategories_DS3();
        DisplayFileCategories_BB();
        DisplayFileCategories_SDT();
        DisplayFileCategories_ER();
        DisplayFileCategories_AC6();
        DisplayFileCategories_NR();
        DisplayFileCategories_DB();

        ImGui.EndTabBar();

        ImGui.EndChild();
    }

    public Dictionary<string, string> AliasCache = new();

    /// <summary>
    /// The UI for each container category type
    /// </summary>
    private void DisplayFileSection(string title, string imguiKey, TextureViewCategory displayCategory, List<string> pathFilter, Dictionary<FileDictionaryEntry, BinderContents> dict)
    {
        if (ImGui.BeginTabItem($"{title}###tab_{imguiKey}"))
        {
            ImGui.BeginChild($"texSourceList_{imguiKey}#");

            var filteredEntries = new Dictionary<FileDictionaryEntry, BinderContents>();

            // Helper to get alias with caching
            string GetAlias(string rawName)
            {
                string cacheKey = $"{displayCategory}:{rawName}";
                if (!AliasCache.TryGetValue(cacheKey, out var alias))
                {
                    alias = displayCategory switch
                    {
                        TextureViewCategory.Characters => AliasHelper.GetCharacterAlias(Project, rawName),
                        TextureViewCategory.Assets => AliasHelper.GetAssetAlias(Project, rawName),
                        TextureViewCategory.Parts => AliasHelper.GetPartAlias(Project, rawName),
                        _ => ""
                    };
                    AliasCache[cacheKey] = alias;
                }
                return alias;
            }

            // Build pre-filtered list
            foreach (var entry in dict)
            {
                var isValidCategory = false;
                var addEntry = false;

                foreach (var fileType in pathFilter)
                {
                    if (entry.Key.Path.Contains(fileType))
                    {
                        if (!filteredEntries.ContainsKey(entry.Key))
                        {
                            isValidCategory = true;
                        }
                    }
                }

                if (isValidCategory)
                {
                    var rawName = entry.Key.Filename.ToLower();
                    var aliasName = GetAlias(rawName);

                    var isMatch = EditorFilters.IsMatch(
                        FileListFilter, entry.Key.Path, ExactFileListFilter,
                        () => Project.Handler.TextureData.PrimaryBank.Vanilla.ContainerStatus(entry.Key), aliasName, true, true);

                    if (isMatch)
                    {
                        if (!CFG.Current.TextureViewer.TextureViewer_File_List_Display_Low_Detail_Entries)
                        {
                            if (entry.Key.Filename.Contains("_l"))
                            {
                                continue;
                            }
                        }

                        addEntry = true;
                    }
                }

                if (addEntry)
                {
                    filteredEntries.Add(entry.Key, entry.Value);
                }
            }

            var clipper = new ImGuiListClipper();
            clipper.Begin(filteredEntries.Count);

            while (clipper.Step())
            {
                for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                {
                    var entry = filteredEntries.ElementAt(i);
                    var rawName = entry.Key.Filename.ToLower();
                    var aliasName = GetAlias(rawName);

                    ImGui.BeginGroup();

                    var displayName = entry.Key.Path;

                    var isSelected = false;
                    if (View.Selection.SelectedFileEntry != null)
                    {
                        if (View.Selection.SelectedFileEntry.Path == entry.Key.Path)
                        {
                            isSelected = true;
                        }
                    }

                    // Unsaved changes are yellow; otherwise a project copy takes the shared vanilla colour (modified
                    // or added). Game data files and byte-identical copies keep the default colour.
                    var isModified = entry.Value != null && entry.Value.IsModified;
                    var status = !isModified && Project.Handler.TextureData.PrimaryBank.IsProjectFile(entry.Key)
                        ? Project.VFS.FileStatus(entry.Key.Path)
                        : VanillaStatus.None;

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

                    // File row
                    // ### so the id doesn't change when the marker is added
                    var clicked = ImGui.Selectable($@"{displayName}###{entry.Key.Path}{i}", isSelected);

                    VanillaMarkers.PopColour(pushed);

                    if (isModified)
                        GUI.Tooltip(LOC.Get("TEXVIEW_FileList_Modified_TT"));
                    else if (pushed)
                        VanillaMarkers.Tooltip(status);

                    if (clicked)
                    {
                        LoadTextureBinder = true;
                        TargetDict = dict;
                        TargetTextureBinderEntry = entry.Key;

                        View.Editor.ViewHandler.ActiveView = View;
                    }

                    // Arrow Selection
                    if (ImGui.IsItemHovered() && View.Selection.SelectFile)
                    {
                        View.Selection.SelectFile = false;
                        TargetDict = dict;
                        LoadTextureBinder = true;
                        TargetTextureBinderEntry = entry.Key;
                    }

                    if (ImGui.IsItemFocused())
                    {
                        if (InputManager.HasArrowSelection())
                        {
                            View.Selection.SelectFile = true;
                        }
                    }

                    if (ImGui.IsItemVisible())
                    {
                        var alias = AliasHelper.GetTextureContainerAliasName(Project, entry.Key.Filename, displayCategory);
                        GUI.DisplaySectionAlias(alias, true,
                            CFG.Current.TextureViewer.TextureViewer_File_List_Truncate_Aliases,
                            CFG.Current.Interface.Interface_Alias_Wordwrap_General);
                    }

                    ImGui.EndGroup();

                    ContextMenu(entry, i, displayCategory);
                }
            }

            clipper.End();

            ImGui.EndChild();
            ImGui.EndTabItem();
        }
    }

    private void ContextMenu(KeyValuePair<FileDictionaryEntry, BinderContents> entry, int index, TextureViewCategory displayCategory)
    {
        if (ImGui.BeginPopupContextItem($"context_{entry.Key.Path}{index}"))
        {
            var bank = Project.Handler.TextureData.PrimaryBank;

            // Game data only: a project file is already where the game reads it
            if (CanCopyToProject(entry.Key))
            {
                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_ContainerList_Context_Copy_to_Project")}##copyToProjectAction"))
                {
                    bank.CopyToProject(entry.Key);
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_ContainerList_Context_Copy_to_Project_TT"));
            }

            // Packed map textures (tpfbhd) are named by their map and can't be copied
            if (CanCopyAs(entry.Key))
            {
                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_ContainerList_Context_Copy_As")}##copyAsAction"))
                {
                    CopyAs(entry.Key);
                }
                GUI.Tooltip(LOC.Get("TEXVIEW_ContainerList_Context_Copy_As_TT"));
            }

            ImGui.Separator();

            if (ImGui.BeginMenu($"{LOC.Get("TEXVIEW_ContainerList_Context_Header_Export")}##exportMenuHeader"))
            {
                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_ContainerList_Context_All_TPFs")}##allTpfsAction"))
                {
                    _ = View.ToolView.TextureExport.ExportTPFsFromContainerAsync(entry.Value);
                }
                GUI.Tooltip(
                    LOC.Get("TEXVIEW_ContainerList_Context_All_TPFs_TT", CFG.Current.TextureViewer.TextureViewerToolbar_ExportTextureLocation));

                if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_ContainerList_Context_All_Textures")}##allTexturesAction"))
                {
                    _ = View.ToolView.TextureExport.ExportTexturesFromContainerAsync(entry.Value);
                }
                GUI.Tooltip(
                    LOC.Get("TEXVIEW_ContainerList_Context_All_Textures_TT", CFG.Current.TextureViewer.TextureViewerToolbar_ExportTextureLocation));

                ImGui.EndMenu();
            }

            ImGui.Separator();

            if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_ContainerList_Context_Copy_Path")}##copyPath"))
            {
                ImGui.SetClipboardText(entry.Key.Path);
            }
            GUI.Tooltip(LOC.Get("TEXVIEW_ContainerList_Context_Copy_Path_TT"));

            if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_ContainerList_Context_Copy_Filename")}##copyFilename"))
            {
                ImGui.SetClipboardText(entry.Key.Filename);
            }
            GUI.Tooltip(LOC.Get("TEXVIEW_ContainerList_Context_Copy_Filename_TT"));

            if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_ContainerList_Context_Copy_Alias")}##copyAlias"))
            {
                var alias = AliasHelper.GetTextureContainerAliasName(Project, entry.Key.Filename, displayCategory);
                ImGui.SetClipboardText(alias);
            }
            GUI.Tooltip(LOC.Get("TEXVIEW_ContainerList_Context_Copy_Alias_TT"));

            ImGui.EndPopup();
        }
    }

    /// <summary>The list's header: cog, search, clear, then the quick actions for the selected container</summary>
    private void DisplayHeader()
    {
        EditorQuickBar.BeginHeader("textureViewer_ContainerList");

        CogMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar("textureViewer_ContainerList", ref FileListFilter, ref ExactFileListFilter);
        ImGui.SameLine();

        EditorQuickBar.ClearSearch("texContainerListClear", ref FileListFilter);
        ImGui.SameLine();

        QuickActionBar();

        EditorQuickBar.EndHeader();
    }

    private void CogMenu()
    {
        if (!EditorQuickBar.CogMenu("texContainerListCogMenu"))
            return;

        var file = View.Selection.SelectedFileEntry;
        var container = View.Selection.SelectedBinder;
        var exportFolder = CFG.Current.TextureViewer.TextureViewerToolbar_ExportTextureLocation;

        // Actions: on the selected container
        if (EditorQuickBar.MenuItem("TEXVIEW_ContainerList_Context_Copy_to_Project", "texContainerCogCopyToProject",
            LOC.Get("TEXVIEW_ContainerList_Context_Copy_to_Project_TT"), CanCopyToProject(file)))
            Project.Handler.TextureData.PrimaryBank.CopyToProject(file);

        if (EditorQuickBar.MenuItem("TEXVIEW_Cog_Container_Copy_As", "texContainerCogCopyAs",
            LOC.Get("TEXVIEW_ContainerList_Context_Copy_As_TT"), CanCopyAs(file)))
            CopyAs(file);

        if (EditorQuickBar.MenuItem("TEXVIEW_Cog_Container_Export_TPFs", "texContainerCogExportTpfs",
            LOC.Get("TEXVIEW_ContainerList_Context_All_TPFs_TT", exportFolder), container != null))
            _ = View.ToolView.TextureExport.ExportTPFsFromContainerAsync(container);

        if (EditorQuickBar.MenuItem("TEXVIEW_Cog_Container_Export_Textures", "texContainerCogExportTextures",
            LOC.Get("TEXVIEW_ContainerList_Context_All_Textures_TT", exportFolder), container != null))
            _ = View.ToolView.TextureExport.ExportTexturesFromContainerAsync(container);

        ImGui.Separator();

        // Toggles
        EditorQuickBar.Checkbox("TEXVIEW_Cog_Container_Show_Low_Detail", "texContainerCogLowDetail",
            ref CFG.Current.TextureViewer.TextureViewer_File_List_Display_Low_Detail_Entries, "TEXVIEW_Cog_Container_Show_Low_Detail_TT");

        // Aliases
        if (ImGui.BeginMenu($"{LOC.Get("TEXVIEW_Cog_Container_Aliases")}##texContainerCogAliases"))
        {
            EditorQuickBar.Checkbox("TEXVIEW_Cog_Container_Aliases_Characters", "texContainerCogCharAliases",
                ref CFG.Current.TextureViewer.TextureViewer_File_List_Display_Character_Aliases, "TEXVIEW_Cog_Container_Aliases_Characters_TT");

            EditorQuickBar.Checkbox("TEXVIEW_Cog_Container_Aliases_Assets", "texContainerCogAssetAliases",
                ref CFG.Current.TextureViewer.TextureViewer_File_List_Display_Asset_Aliases, "TEXVIEW_Cog_Container_Aliases_Assets_TT");

            EditorQuickBar.Checkbox("TEXVIEW_Cog_Container_Aliases_Parts", "texContainerCogPartAliases",
                ref CFG.Current.TextureViewer.TextureViewer_File_List_Display_Part_Aliases, "TEXVIEW_Cog_Container_Aliases_Parts_TT");

            ImGui.Separator();

            EditorQuickBar.AliasTruncateToggle("texContainerList",
                ref CFG.Current.TextureViewer.TextureViewer_File_List_Truncate_Aliases);

            ImGui.EndMenu();
        }

        ImGui.EndPopup();
    }

    private void QuickActionBar()
    {
        var file = View.Selection.SelectedFileEntry;
        var container = View.Selection.SelectedBinder;

        // Copy to Project
        if (EditorQuickBar.Button(Icons.SignIn, "texContainerQuickCopyToProject",
            LOC.Get("TEXVIEW_ContainerList_Context_Copy_to_Project_TT"), CanCopyToProject(file)))
            Project.Handler.TextureData.PrimaryBank.CopyToProject(file);
        ImGui.SameLine();

        // Export All Textures
        if (EditorQuickBar.Button(Icons.Download, "texContainerQuickExportTextures",
            LOC.Get("TEXVIEW_ContainerList_Context_All_Textures_TT", CFG.Current.TextureViewer.TextureViewerToolbar_ExportTextureLocation),
            container != null))
            _ = View.ToolView.TextureExport.ExportTexturesFromContainerAsync(container);
    }

    /// <summary>A game data container: a project file is already where the game reads it</summary>
    private bool CanCopyToProject(FileDictionaryEntry file) =>
        file != null && !Project.Handler.TextureData.PrimaryBank.IsProjectFile(file);

    /// <summary>Packed map textures (tpfbhd) are named by their map and can't be copied</summary>
    private static bool CanCopyAs(FileDictionaryEntry file) =>
        file != null && file.Extension != "tpfbhd";

    private void CopyAs(FileDictionaryEntry source)
    {
        var bank = Project.Handler.TextureData.PrimaryBank;

        View.NamePrompt.Open(LOC.Get("TEXVIEW_ContainerList_Copy_As_Title"),
            LOC.Get("TEXVIEW_ContainerList_Copy_As_Hint", source.Path), source.Filename,
            s => bank.ValidateCopyAs(source, s),
            s => bank.CopyAs(source, s));
    }

    private static string ModeName(TexEditorView.EditorMode mode)
    {
        return LOC.Get(mode == TexEditorView.EditorMode.Gfx ? "TEXVIEW_Mode_GFX" : "TEXVIEW_Mode_Texture");
    }

    /// <summary>
    /// The GFX mode's container list: the menu movies (.gfx), one list. Selecting one opens it in this view.
    /// </summary>
    private void DisplayMovieList()
    {
        var movies = Project.Handler?.TextureData?.PrimaryBank?.Movies;
        if (movies?.Entries == null || movies.Entries.Count == 0)
            return;

        var entries = movies.Entries
            .Where(e => EditorFilters.IsMatch(FileListFilter, e.Key.Path, ExactFileListFilter, () => Project.VFS.FileStatus(e.Key.Path), "", true, true))
            .OrderBy(e => e.Key.Path, System.StringComparer.OrdinalIgnoreCase)
            .ToList();

        var clipper = new ImGuiListClipper();
        clipper.Begin(entries.Count);

        while (clipper.Step())
        {
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var (entry, contents) = entries[i];
                var isSelected = View.Movie.Entry != null && View.Movie.Entry.Path == entry.Path;
                var isModified = contents != null && contents.IsModified;
                var status = !isModified && movies.IsProjectFile(entry)
                    ? Project.VFS.FileStatus(entry.Path)
                    : VanillaStatus.None;
                var displayName = isModified ? $"{entry.Path} *" : entry.Path;

                var pushed = false;
                if (isModified)
                {
                    ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_TextureEditor_ModifiedFile_Text);
                    pushed = true;
                }
                else
                {
                    pushed = VanillaMarkers.PushColour(status);
                }

                var clicked = ImGui.Selectable($"{displayName}###movie_{entry.Path}", isSelected);

                VanillaMarkers.PopColour(pushed);

                if (isModified)
                    GUI.Tooltip(LOC.Get("TEXVIEW_FileList_Modified_TT"));
                else if (pushed)
                    VanillaMarkers.Tooltip(status);

                if (clicked)
                {
                    View.Movie.Open(entry);
                    View.Editor.ViewHandler.ActiveView = View;
                }

                if (ImGui.BeginPopupContextItem($"context_movie_{entry.Path}"))
                {
                    if (ImGui.MenuItem($"{LOC.Get("TEXVIEW_ContainerList_Context_Copy_Path")}##copyMoviePath"))
                        ImGui.SetClipboardText(entry.Path);
                    ImGui.EndPopup();
                }
            }
        }

        clipper.End();
    }

    private FileDictionaryEntry TargetTextureBinderEntry;
    private Dictionary<FileDictionaryEntry, BinderContents> TargetDict;
    private bool LoadTextureBinder = false;

    public void Update()
    {
        if (TargetTextureBinderEntry == null)
            return;

        if (TargetDict == null)
            return;

        // The container is read on a pool thread; it used to be waited for here, which froze the program while a
        // large texbnd or packed tpfbhd was read. Its selection is made once the read finishes.
        if (_loadTask != null)
        {
            if (!_loadTask.IsCompleted)
                return;

            FinishLoad();
        }

        if (LoadTextureBinder)
        {
            // A texture container leaves the GFx mode
            View.Movie.Close();
            View.Selection.ResetSelection();

            // One load at a time: the bank's loads write its entry dictionaries, which aren't safe to write from two
            // threads. A request made meanwhile (another click, or arrow keys held down) waits here, and only the
            // latest one is loaded.
            _loadingEntry = TargetTextureBinderEntry;
            _loadingDict = TargetDict;
            _loadTask = TargetTextureBinderEntry.Extension == "tpfbhd"
                ? Project.Handler.TextureData.PrimaryBank.LoadPackedTextureBinder(TargetTextureBinderEntry)
                : Project.Handler.TextureData.PrimaryBank.LoadTextureBinder(TargetTextureBinderEntry);

            LoadTextureBinder = false;
        }
    }

    private Task<bool> _loadTask;
    private FileDictionaryEntry _loadingEntry;
    private Dictionary<FileDictionaryEntry, BinderContents> _loadingDict;

    /// <summary>
    /// Selects the container a finished load read, unless another has been asked for since (that one is loaded next).
    /// </summary>
    private void FinishLoad()
    {
        var task = _loadTask;
        var entry = _loadingEntry;
        var dict = _loadingDict;

        _loadTask = null;
        _loadingEntry = null;
        _loadingDict = null;

        // The loads log their own read errors and return false; a fault here would be a bug in them
        if (task.IsFaulted)
        {
            Smithbox.LogError(this, task.Exception?.GetBaseException().Message ?? "", task.Exception);
            return;
        }

        if (LoadTextureBinder || entry != TargetTextureBinderEntry)
            return;

        var targetBinder = dict.FirstOrDefault(e => e.Key.Path == entry.Path);

        if (targetBinder.Key != null)
        {
            View.Selection.SelectTextureFile(targetBinder.Key, targetBinder.Value);
        }

        View.Selection.AutoSelectTpf = true;
    }

    public void DisplayFileCategories_DES()
    {
        if (Project.Descriptor.ProjectType is ProjectType.DES)
        {
            // Chr
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Characters"),
                "Characters",
                TextureViewCategory.Characters,
                new List<string>() { "/chr" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Object
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Objects"),
                "Objects",
                TextureViewCategory.Assets,
                new List<string>() { "/obj" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Parts
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Parts"),
                "Parts",
                TextureViewCategory.Parts,
                new List<string>() { "/parts" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map"),
                "Map",
                TextureViewCategory.Map,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Other
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Other"),
                "Other",
                TextureViewCategory.Other,
                new List<string>() { "/other" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Menu
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Menu"),
                "Menu",
                TextureViewCategory.Menu,
                new List<string>() { "/menu" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // SFX
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Particles"),
                "Particles",
                TextureViewCategory.Particles,
                new List<string>() { "/sfx" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Font
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Fonts"),
                "Fonts",
                TextureViewCategory.Particles,
                new List<string>() { "/font" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Facegen
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Facegen"),
                "Facegen",
                TextureViewCategory.Particles,
                new List<string>() { "/facegen" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Item
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Items"),
                "Items",
                TextureViewCategory.Particles,
                new List<string>() { "/item" },
                Project.Handler.TextureData.PrimaryBank.Entries);
        }
    }

    public void DisplayFileCategories_DS1()
    {
        if (Project.Descriptor.ProjectType is ProjectType.DS1 or ProjectType.DS1R)
        {
            // Chr
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Characters"),
                "Characters",
                TextureViewCategory.Characters,
                new List<string>() { "/chr" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Object
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Objects"),
                "Objects",
                TextureViewCategory.Assets,
                new List<string>() { "/obj" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Parts
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Parts"),
                "Parts",
                TextureViewCategory.Parts,
                new List<string>() { "/parts" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map"),
                "Map",
                TextureViewCategory.Map,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Other
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Other"),
                "Other",
                TextureViewCategory.Other,
                new List<string>() { "/other" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Menu
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Menu"),
                "Menu",
                TextureViewCategory.Menu,
                new List<string>() { "/menu" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // SFX
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Particles"),
                "Particles",
                TextureViewCategory.Particles,
                new List<string>() { "/sfx" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Font
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Fonts"),
                "Fonts",
                TextureViewCategory.Particles,
                new List<string>() { "/font" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Packed: Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map_Textures"),
                "Map Textures",
                TextureViewCategory.MapTextures,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);
        }
    }

    public void DisplayFileCategories_DS2()
    {
        if (Project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S)
        {
            // Chr
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Characters"),
                "Characters",
                TextureViewCategory.Characters,
                new List<string>() { "/model/chr", "/model_lq/chr" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Object (model/object)
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Objects"),
                "Objects",
                TextureViewCategory.Objects,
                new List<string>() { "/model/object", "/model_lq/object" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Parts (model/parts)
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Parts"),
                "Parts",
                TextureViewCategory.Parts,
                new List<string>() { "/model/parts", "/model_lq/parts" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Menu (menu)
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Menu"),
                "Menu",
                TextureViewCategory.Map,
                new List<string>() { "/menu" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // SFX (sfx)
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Particles"),
                "Particles",
                TextureViewCategory.Map,
                new List<string>() { "/sfx" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Packed: Map (model/map)
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map_Textures"),
                "Map Textures",
                TextureViewCategory.MapTextures,
                new List<string>() { "/model/map", "/model_lq/map" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);
        }
    }

    public void DisplayFileCategories_DS3()
    {
        if (Project.Descriptor.ProjectType is ProjectType.DS3)
        {
            // Chr
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Characters"),
                "Characters",
                TextureViewCategory.Characters,
                new List<string>() { "/chr" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Object
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Objects"),
                "Objects",
                TextureViewCategory.Assets,
                new List<string>() { "/obj" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Parts
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Parts"),
                "Parts",
                TextureViewCategory.Parts,
                new List<string>() { "/parts" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map"),
                "Map",
                TextureViewCategory.Map,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Other
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Other"),
                "Other",
                TextureViewCategory.Other,
                new List<string>() { "/other" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Menu
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Menu"),
                "Menu",
                TextureViewCategory.Menu,
                new List<string>() { "/menu" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // SFX
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Particles"),
                "Particles",
                TextureViewCategory.Particles,
                new List<string>() { "/sfx" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Font
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Fonts"),
                "Fonts",
                TextureViewCategory.Particles,
                new List<string>() { "/font" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Adhoc
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Adhoc"),
                "Adhoc",
                TextureViewCategory.Adhoc,
                new List<string>() { "/adhoc" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Packed: Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map_Textures"),
                "Map Textures",
                TextureViewCategory.MapTextures,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);
        }
    }

    public void DisplayFileCategories_BB()
    {
        if (Project.Descriptor.ProjectType is ProjectType.BB)
        {
            // Chr
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Characters"),
                "Characters",
                TextureViewCategory.Characters,
                new List<string>() { "/chr" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Object
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Objects"),
                "Objects",
                TextureViewCategory.Assets,
                new List<string>() { "/obj" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Parts
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Parts"),
                "Parts",
                TextureViewCategory.Parts,
                new List<string>() { "/parts" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Menu
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Menu"),
                "Menu",
                TextureViewCategory.Menu,
                new List<string>() { "/menu" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // SFX
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Particles"),
                "Particles",
                TextureViewCategory.Particles,
                new List<string>() { "/sfx" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Packed: Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map_Textures"),
                "Map Textures",
                TextureViewCategory.MapTextures,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);
        }
    }

    public void DisplayFileCategories_SDT()
    {
        if (Project.Descriptor.ProjectType is ProjectType.SDT)
        {
            // Chr
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Characters"),
                "Characters",
                TextureViewCategory.Characters,
                new List<string>() { "/chr" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Object
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Objects"),
                "Objects",
                TextureViewCategory.Assets,
                new List<string>() { "/obj" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Parts
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Parts"),
                "Parts",
                TextureViewCategory.Parts,
                new List<string>() { "/parts" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map"),
                "Map",
                TextureViewCategory.Map,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Menu
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Menu"),
                "Menu",
                TextureViewCategory.Menu,
                new List<string>() { "/menu" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // SFX
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Particles"),
                "Particles",
                TextureViewCategory.Particles,
                new List<string>() { "/sfx" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Font
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Fonts"),
                "Fonts",
                TextureViewCategory.Particles,
                new List<string>() { "/font" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Packed: Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map_Textures"),
                "Map Textures",
                TextureViewCategory.MapTextures,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);
        }
    }

    public void DisplayFileCategories_ER()
    {
        if (Project.Descriptor.ProjectType is ProjectType.ER)
        {
            // Chr
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Characters"),
                "Characters",
                TextureViewCategory.Characters,
                new List<string>() { "/chr" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Assets
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Assets"),
                "Asset",
                TextureViewCategory.Assets,
                new List<string>() { "/asset" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Parts
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Parts"),
                "Parts",
                TextureViewCategory.Parts,
                new List<string>() { "/parts" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map"),
                "Map",
                TextureViewCategory.Map,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Menu
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Menu"),
                "Menu",
                TextureViewCategory.Menu,
                new List<string>() { "/menu" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Other
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Other"),
                "Other",
                TextureViewCategory.Other,
                new List<string>() { "/other" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // SFX
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Particles"),
                "Particles",
                TextureViewCategory.Particles,
                new List<string>() { "/sfx" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // High Definition Icons
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_HD_Icons"),
                "HD Icons",
                TextureViewCategory.HighDefinitionIcons,
                new List<string>() { "solo" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);

            // Map Tiles
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map_Tiles"),
                "Map Tiles",
                TextureViewCategory.MapTiles,
                new List<string>() { "maptile" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);
        }
    }

    public void DisplayFileCategories_AC6()
    {
        if (Project.Descriptor.ProjectType is ProjectType.AC6)
        {
            // Chr
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Characters"),
                "Characters",
                TextureViewCategory.Characters,
                new List<string>() { "/chr" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Assets
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Assets"),
                "Asset",
                TextureViewCategory.Assets,
                new List<string>() { "/asset" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            /// Parts
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Parts"),
                "Parts",
                TextureViewCategory.Parts,
                new List<string>() { "/parts" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map"),
                "Map",
                TextureViewCategory.Map,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Menu
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Menu"),
                "Menu",
                TextureViewCategory.Menu,
                new List<string>() { "/menu" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Other
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Other"),
                "Other",
                TextureViewCategory.Other,
                new List<string>() { "/other" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            /// SFX
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Particles"),
                "Particles",
                TextureViewCategory.Particles,
                new List<string>() { "/sfx" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Map Textures
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map_Textures"),
                "Map Textures",
                TextureViewCategory.MapTextures,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);

            // High Definition Icons
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_HD_Icons"),
                "HD Icons",
                TextureViewCategory.HighDefinitionIcons,
                new List<string>() { "solo" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);

            // Terms of Service
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_TOS"),
                "Terms of Service",
                TextureViewCategory.TOS,
                new List<string>() { "_tos_" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);
        }
    }

    public void DisplayFileCategories_NR()
    {
        if (Project.Descriptor.ProjectType is ProjectType.NR)
        {
            // Chr
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Characters"),
                "Characters",
                TextureViewCategory.Characters,
                new List<string>() { "/chr" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Assets
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Assets"),
                "Asset",
                TextureViewCategory.Assets,
                new List<string>() { "/asset" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Parts
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Parts"),
                "Parts",
                TextureViewCategory.Parts,
                new List<string>() { "/parts" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map"),
                "Map",
                TextureViewCategory.Map,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Menu
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Menu"),
                "Menu",
                TextureViewCategory.Menu,
                new List<string>() { "/menu" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Other
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Other"),
                "Other",
                TextureViewCategory.Other,
                new List<string>() { "/other" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // SFX
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Particles"),
                "Particles",
                TextureViewCategory.Particles,
                new List<string>() { "/sfx" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // High Definition Icons
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_HD_Icons"),
                "HD Icons",
                TextureViewCategory.HighDefinitionIcons,
                new List<string>() { "solo" },
                Project.Handler.TextureData.PrimaryBank.PackedEntries);
        }
    }

    public void DisplayFileCategories_DB()
    {
        if (Project.Descriptor.ProjectType is ProjectType.DB or ProjectType.DB_NT)
        {
            // Chr
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Characters"),
                "Characters",
                TextureViewCategory.Characters,
                new List<string>() { "/chr" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Assets
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Assets"),
                "Asset",
                TextureViewCategory.Assets,
                new List<string>() { "/asset" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Parts
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Parts"),
                "Parts",
                TextureViewCategory.Parts,
                new List<string>() { "/parts" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Map
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Map"),
                "Map",
                TextureViewCategory.Map,
                new List<string>() { "/map" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Menu
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Menu"),
                "Menu",
                TextureViewCategory.Menu,
                new List<string>() { "/menugf" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // Other
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Other"),
                "Other",
                TextureViewCategory.Other,
                new List<string>() { "/other" },
                Project.Handler.TextureData.PrimaryBank.Entries);

            // SFX
            DisplayFileSection(
                LOC.Get("TEXVIEW_Category_Particles"),
                "Particles",
                TextureViewCategory.Particles,
                new List<string>() { "/sfx" },
                Project.Handler.TextureData.PrimaryBank.Entries);
        }
    }
}
