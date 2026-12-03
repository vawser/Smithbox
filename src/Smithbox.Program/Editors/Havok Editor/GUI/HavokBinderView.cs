using Hexa.NET.ImGui;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.HavokEditor;

public class HavokBinderView
{
    public HavokEditorView View;
    public ProjectEntry Project;

    public string BinderFilter = "";
    public bool ExactBinderFilter = false;

    public HavokBinderView(HavokEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    public void Draw()
    {
        GUI.TitleHeader(
            LOC.Get("HAVOK_BinderView_Header"),
            LOC.Get("HAVOK_BinderView_Header_TT"));

        var data = Project.Handler.HavokData;

        if (View.Selection.CategoryMode is HavokCategoryMode.Animation)
        {
            DisplayBinderList(Project.Locator.HavokAnimationFiles.Entries);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Behavior)
        {
            DisplayBinderList(Project.Locator.HavokBehaviorFiles.Entries);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Character)
        {
            DisplayBinderList(Project.Locator.HavokCharacterFiles.Entries);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Map_Collision)
        {
            DisplayBinderList(Project.Locator.HavokCollisionFiles.Entries);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Asset_Collision)
        {
            DisplayBinderList(Project.Locator.HavokAssetFiles.Entries);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Navmesh)
        {
            DisplayBinderList(Project.Locator.HavokNavmeshFiles.Entries);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Cutscene)
        {
            DisplayBinderList(Project.Locator.HavokCutsceneFiles.Entries);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Part_Collidable)
        {
            DisplayBinderList(Project.Locator.HavokPartFiles.Entries);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Rumble)
        {
            DisplayBinderList(Project.Locator.HavokRumbleFiles.Entries);
        }
        else
        {
            ImGui.BeginChild("havokBinderSection", ImGuiChildFlags.Borders);

            GUI.WrappedText(LOC.Get("HAVOK_BinderView_No_Source_File_Selected"));

            ImGui.EndChild();
        }
    }

    // The filtered binder list, rebuilt only when something it depends on changes.
    // Asset collision alone has thousands of binders, so filtering every frame stalls the editor.
    private List<FileDictionaryEntry> FilteredEntries = new();
    private HashSet<FileDictionaryEntry> FilteredSource;
    private int FilteredSourceCount = -1;
    private string FilteredFilter;
    private bool FilteredExact;
    private bool FilteredFullPath;
    private int FilteredCollisionType = -1;
    private int FilteredAliasVersion = -1;

    private void UpdateFilteredEntries(HashSet<FileDictionaryEntry> entries)
    {
        var fullPath = CFG.Current.HavokEditor.HavokEditor_BinderList_Display_Full_Path;
        var collisionType = View.Selection.CategoryMode is HavokCategoryMode.Map_Collision
            ? CFG.Current.HavokEditor.HavokEditor_FileList_Collision_Type_Filter
            : 0;

        if (FilteredSource == entries
            && FilteredSourceCount == entries.Count
            && FilteredFilter == BinderFilter
            && FilteredExact == ExactBinderFilter
            && FilteredFullPath == fullPath
            && FilteredCollisionType == collisionType
            && FilteredAliasVersion == View.Selection.BinderAliasVersion
            && !EditorFilters.HasStatusTerm(BinderFilter)) // a vanilla-state search follows the background compares
            return;

        FilteredSource = entries;
        FilteredSourceCount = entries.Count;
        FilteredFilter = BinderFilter;
        FilteredExact = ExactBinderFilter;
        FilteredFullPath = fullPath;
        FilteredCollisionType = collisionType;
        FilteredAliasVersion = View.Selection.BinderAliasVersion;

        FilteredEntries.Clear();

        foreach (var entry in entries)
        {
            var displayName = fullPath ? entry.Path : entry.Filename;

            View.Selection.BinderAliasCache.TryGetValue(entry.Filename, out var binderAlias);

            if (!EditorFilters.IsMatch(BinderFilter, displayName, ExactBinderFilter,
                    () => View.HavokBank.BinderStatus(entry, View.HavokBank.IsCombinedCategory(View.Selection.CategoryMode)), binderAlias ?? ""))
                continue;

            if (collisionType == 1 && !entry.Filename.StartsWith("l"))
                continue;

            if (collisionType == 2 && !entry.Filename.StartsWith("h"))
                continue;

            if (collisionType == 3 && !entry.Filename.StartsWith("f"))
                continue;

            FilteredEntries.Add(entry);
        }
    }

    public void DisplayBinderList(HashSet<FileDictionaryEntry> entries)
    {
        DisplayHeader();

        ImGui.BeginChild("havokBinderSection", ImGuiChildFlags.Borders);

        UpdateFilteredEntries(entries);

        var bankDict = View.HavokBank.GetBank(View.Selection.CategoryMode);

        // The selected row may be outside the clipped range, so it's scrolled to by its position in the list
        if (ScrollToSelection)
        {
            ScrollToSelection = false;

            var selectedIndex = FilteredEntries.IndexOf(View.Selection.BinderFileEntry);

            if (selectedIndex >= 0)
            {
                var rowHeight = ImGui.GetTextLineHeightWithSpacing();
                ImGui.SetScrollY(Math.Max(0, selectedIndex * rowHeight - ImGui.GetWindowHeight() / 2));
            }
        }

        // Only the visible rows are drawn (rows are one line each, which the clipper relies on)
        var clipper = new ImGuiListClipper();
        clipper.Begin(FilteredEntries.Count);

        while (clipper.Step())
        {
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var entry = FilteredEntries[i];
                var selected = View.Selection.BinderFileEntry == entry;
                var displayName = FilteredFullPath ? entry.Path : entry.Filename;

                // Mark binders that contain files with unsaved changes
                if (bankDict != null && View.HavokBank.IsBinderDirty(bankDict, entry))
                {
                    displayName = $"{displayName}*";
                }

                // The saved binder against the game's
                var vanillaStatus = View.HavokBank.BinderStatus(entry, View.HavokBank.IsCombinedCategory(View.Selection.CategoryMode));
                var coloured = VanillaMarkers.PushColour(vanillaStatus);

                var clicked = ImGui.Selectable($"{displayName}##binderEntry_{entry.Filename}", selected);

                VanillaMarkers.PopColour(coloured);
                if (coloured)
                    VanillaMarkers.Tooltip(vanillaStatus);

                if (clicked)
                {
                    View.Selection.ClearFileSelection();
                    View.Selection.BinderFileEntry = entry;

                    View.Selection.ClearFileAliasCache();
                    PopulateFileList(true);
                }

                if (CFG.Current.HavokEditor.HavokEditor_BinderList_Display_Aliases
                    && View.Selection.BinderAliasCache.TryGetValue(entry.Filename, out var alias))
                {
                    // Not wrapped: a wrapped alias would make the row taller than the clipper expects
                    GUI.DisplaySectionAlias(alias, true, CFG.Current.HavokEditor.HavokEditor_BinderList_Truncate_Aliases);
                }
            }
        }

        clipper.End();

        ImGui.EndChild();
    }

    /// <summary>Scroll the list to the selected binder on the next draw</summary>
    public bool ScrollToSelection = false;

    private static readonly string[] CollisionTypeKeys =
    {
        "HAVOK_FileView_FilePath_Collision_Type_Filter_All",
        "HAVOK_FileView_FilePath_Collision_Type_Filter_Low",
        "HAVOK_FileView_FilePath_Collision_Type_Filter_High",
        "HAVOK_FileView_FilePath_Collision_Type_Filter_Fall"
    };

    public void DisplayHeader()
    {
        var cfg = CFG.Current.HavokEditor;
        var hasSelection = View.Selection.BinderFileEntry != null;

        EditorQuickBar.BeginHeader("HavokBinderList");

        if (EditorQuickBar.CogMenu("havokBinderListCogMenu"))
        {
            if (EditorQuickBar.MenuItem("BHV_Cog_Jump_To_Selection", "binderJumpMenu", LOC.Get("HAVOK_BinderView_Jump_TT"), hasSelection))
                ScrollToSelection = true;

            ImGui.Separator();

            EditorQuickBar.Checkbox("HAVOK_Cog_Full_Paths", "binderFullPathMenu",
                ref cfg.HavokEditor_BinderList_Display_Full_Path, "HAVOK_Cog_Full_Paths_TT");

            EditorQuickBar.Checkbox("HAVOK_Cog_Show_Aliases", "binderAliasMenu",
                ref cfg.HavokEditor_BinderList_Display_Aliases, "HAVOK_Cog_Show_Aliases_TT");

            EditorQuickBar.AliasTruncateToggle("havokBinderList",
                ref cfg.HavokEditor_BinderList_Truncate_Aliases, cfg.HavokEditor_BinderList_Display_Aliases);

            // Which map collision binders are listed: all, or one type (l / h / f)
            if (View.Selection.CategoryMode is HavokCategoryMode.Map_Collision)
            {
                if (ImGui.BeginMenu($"{LOC.Get("HAVOK_Cog_Collision_Type")}##binderCollisionTypeMenu"))
                {
                    for (var i = 0; i < CollisionTypeKeys.Length; i++)
                    {
                        if (ImGui.MenuItem($"{LOC.Get(CollisionTypeKeys[i])}##binderCollisionType_{i}", "",
                                cfg.HavokEditor_FileList_Collision_Type_Filter == i))
                            cfg.HavokEditor_FileList_Collision_Type_Filter = i;
                    }

                    ImGui.EndMenu();
                }
                GUI.Tooltip(LOC.Get("HAVOK_Cog_Collision_Type_TT"));
            }

            ImGui.EndPopup();
        }

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("havokBinderSearch", ref BinderFilter, ref ExactBinderFilter);

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("havokBinderSearchClear", ref BinderFilter);

        // Quick action bar
        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Crosshairs, "binderJumpQuick", LOC.Get("HAVOK_BinderView_Jump_TT"), hasSelection))
            ScrollToSelection = true;

        EditorQuickBar.EndHeader();
    }

    public void Shortcuts()
    {

    }

    public void PopulateFileList(bool clearCache = false)
    {
        if (View.Selection.CategoryMode is HavokCategoryMode.Animation)
        {
            View.HavokBank.PopulateAnimationBank(View.Selection.BinderFileEntry, clearCache);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Behavior)
        {
            View.HavokBank.PopulateBehaviorBank(View.Selection.BinderFileEntry, clearCache);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Character)
        {
            View.HavokBank.PopulateCharacterBank(View.Selection.BinderFileEntry, clearCache);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Map_Collision)
        {
            View.HavokBank.PopulateMapCollisionBank(View.Selection.BinderFileEntry, clearCache);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Asset_Collision)
        {
            View.HavokBank.PopulateAssetCollisionBank(View.Selection.BinderFileEntry, clearCache);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Navmesh)
        {
            View.HavokBank.PopulateNavmeshBank(View.Selection.BinderFileEntry, clearCache);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Cutscene)
        {
            View.HavokBank.PopulateCutsceneBank(View.Selection.BinderFileEntry, clearCache);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Part_Collidable)
        {
            View.HavokBank.PopulatePartBank(View.Selection.BinderFileEntry, clearCache);
        }
        else if (View.Selection.CategoryMode is HavokCategoryMode.Rumble)
        {
            View.HavokBank.PopulateRumbleBank(View.Selection.BinderFileEntry, clearCache);
        }

        RebuildFileAliasCache();
    }

    /// <summary>
    /// Rebuild this view's file aliases from the files in the selected binder
    /// </summary>
    public void RebuildFileAliasCache()
    {
        View.Selection.ClearFileAliasCache();

        // Map collision files have no aliases
        if (View.HavokBank.IsCombinedCategory(View.Selection.CategoryMode))
            return;

        var bankDict = View.HavokBank.GetBank(View.Selection.CategoryMode);

        if (bankDict == null || View.Selection.BinderFileEntry == null)
            return;

        if (!bankDict.TryGetValue(View.Selection.BinderFileEntry, out var files))
            return;

        foreach (var filename in files.Keys)
        {
            View.Selection.AddToFileAliasCache(filename);
        }
    }
}