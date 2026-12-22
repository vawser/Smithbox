using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.AnimationEditor;
using StudioCore.Editors.Common;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Keybinds;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Text;

namespace StudioCore.Editors.TimeActEditor;

public class TimeActSelectionWindow
{
    public TimeActEditorView View;
    public ProjectEntry Project;

    private string TimeActListFilter = "";
    private bool ExactTimeActFilter = false;

    private bool _arrowKeyPressed = false;

    // Rebuilt only when the filter or the time acts change, as the aliases are matched as well
    private List<TimeActEntry> CachedFilteredTimeActs;
    private List<TimeActEntry> CachedTimeActs;
    private int CachedTimeActsVersion;
    private string CachedFilter = "";
    private bool CachedExactFilter = false;

    // The time act whose rename menu is open, and the name being typed for it
    private TimeActEntry RenameTarget;
    private string RenameBuffer = "";

    // The time act to bring into view the next time the list is drawn, such as one jumped to from a search
    private TimeActEntry ScrollTarget;

    public TimeActSelectionWindow(TimeActEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    public void Display(float width, float height)
    {
        GUI.TitleHeader(
            LOC.Get("TAE_SelectionWindow_List_Header"),
            LOC.Get("TAE_SelectionWindow_List_Header_TT"));

        DisplayHeader();

        // Edits to it would have no effect in game (GitHub issue 578)
        if (View.Selection.SelectedTimeActContainerWrapper is { } source && View.Selection.SelectedTimeAct is { } selected
            && source.IsIgnoredByGame(selected))
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("TAE_SelectionWindow_Not_Loaded",
                selected.Name, source.FormatTimeActName(source.LoadedTimeActCount - 1)));
        }

        ImGui.BeginChild($"SelectionListSection", new Vector2(0, 0), ImGuiChildFlags.Borders);

        DisplaySelectionList();

        ImGui.EndChild();
    }

    /// <summary>
    /// The cog menu, the search and the quick action bar, as the Map Editor's lists have them
    /// </summary>
    private void DisplayHeader()
    {
        const string id = "timeActEditor_SelectionList_Filter";

        AnimationQuickBar.BeginHeader(id);

        CogMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar(id, ref TimeActListFilter, ref ExactTimeActFilter);

        ImGui.SameLine();
        AnimationQuickBar.ClearSearch("timeActListSearchClear", ref TimeActListFilter);

        ImGui.SameLine();
        QuickActionBar();

        AnimationQuickBar.EndHeader();
    }

    private void CogMenu()
    {
        if (!AnimationQuickBar.CogMenu("timeActListCogMenu"))
            return;

        // Scroll to Selected
        if (ImGui.MenuItem($"{LOC.Get("TAE_Header_Scroll_To_Selected")}##timeActListScrollMenu", "", false,
            View.Selection.SelectedTimeAct != null))
        {
            ScrollTo(View.Selection.SelectedTimeAct);
        }
        GUI.Tooltip(LOC.Get("TAE_SelectionWindow_Scroll_To_Selected_TT"));

        ImGui.Separator();

        // Vanilla Markers: the setting the Filters tool has too
        AnimationQuickBar.Checkbox("TAE_Editor_Options_Vanilla_Markers", "timeActListVanillaMarkers",
            ref CFG.Current.TimeActEditor.TimeActEditor_Display_Vanilla_Markers, "TAE_Editor_Options_Vanilla_Markers_TT");

        // Aliases: shown, cut short at the window's edge, else wrapped (the setting the Model Editor's source list
        // uses too)
        EditorQuickBar.AliasToggles("timeActList",
            ref CFG.Current.TimeActEditor.TimeActEditor_TimeAct_List_Display_Aliases,
            ref CFG.Current.TimeActEditor.TimeActEditor_TimeAct_List_Truncate_Aliases);

        ImGui.BeginDisabled(!CFG.Current.TimeActEditor.TimeActEditor_TimeAct_List_Display_Aliases
            || CFG.Current.TimeActEditor.TimeActEditor_TimeAct_List_Truncate_Aliases);
        AnimationQuickBar.Checkbox("TAE_SourceWindow_Wrap_Aliases", "timeActListWrapAliases",
            ref CFG.Current.Interface.Interface_Alias_Wordwrap_Model_Editor, "TAE_SourceWindow_Wrap_Aliases_TT");
        ImGui.EndDisabled();

        ImGui.Separator();

        // Export Folder
        if (ImGui.BeginMenu($"{LOC.Get("TAE_Header_Export_Folder_Menu")}##timeActListExportFolderMenu"))
        {
            if (ImGui.MenuItem($"{LOC.Get("TAE_SelectionWindow_Context_Set_Export_Folder")}##timeActListSetExportFolder"))
            {
                SelectExportFolder();
            }
            GUI.Tooltip(LOC.Get("TAE_SelectionWindow_Context_Set_Export_Folder_TT", GetExportFolderLabel()));

            if (ImGui.MenuItem($"{LOC.Get("TAE_SelectionWindow_Context_Open_Export_Folder")}##timeActListOpenExportFolder", "",
                false, Directory.Exists(CFG.Current.TimeActEditor.TimeActEditor_Export_Directory)))
            {
                StudioCore.Platforms.PlatformServices.Current.OpenFolder(CFG.Current.TimeActEditor.TimeActEditor_Export_Directory);
            }

            ImGui.EndMenu();
        }

        ImGui.EndPopup();
    }

    private void QuickActionBar()
    {
        AnimationQuickBar.Toggle(Icons.Flag, "timeActListVanillaMarkersToggle",
            ref CFG.Current.TimeActEditor.TimeActEditor_Display_Vanilla_Markers, LOC.Get("TAE_Editor_Options_Vanilla_Markers_TT"));

        ImGui.SameLine();

        if (AnimationQuickBar.Button(Icons.Crosshairs, "timeActListScroll", LOC.Get("TAE_SelectionWindow_Scroll_To_Selected_TT"),
                View.Selection.SelectedTimeAct != null))
        {
            ScrollTo(View.Selection.SelectedTimeAct);
        }
    }

    public void DisplaySelectionList()
    {
        var source = View.Selection.SelectedTimeActContainerWrapper;

        if (source == null)
            return;

        var filteredTimeActs = GetFilteredTimeActs(source);

        if (InputManager.HasArrowSelection())
        {
            _arrowKeyPressed = true;
        }

        var clipper = new ImGuiListClipper();
        clipper.Begin(filteredTimeActs.Count);

        var scrollIndex = ScrollTarget != null ? filteredTimeActs.IndexOf(ScrollTarget) : -1;

        // A hidden time act can't be brought into view
        if (scrollIndex < 0)
        {
            ScrollTarget = null;
        }
        else
        {
            clipper.IncludeItemByIndex(scrollIndex);
        }

        while (clipper.Step())
        {
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var entry = filteredTimeActs[i];

                var selected = View.Selection.SelectedTimeAct == entry;

                var alias = GetTimeActAlias(source, entry);

                var labelName = entry.IsDirty ? $"{entry.Name}*" : entry.Name;

                var vanillaStatus = TimeActVanillaDisplay.Enabled
                    ? source.Vanilla.GetEntryDiff(entry).Status
                    : TimeActVanillaStatus.Unknown;

                var colored = TimeActVanillaDisplay.PushColor(vanillaStatus);

                if (ImGui.Selectable($"{labelName}##timeActEntry{entry.BinderID}", selected))
                {
                    SelectTimeAct(entry);
                }

                if (colored)
                {
                    ImGui.PopStyleColor();
                }

                if (entry == ScrollTarget)
                {
                    ImGui.SetScrollHereY();
                    ScrollTarget = null;
                }

                // The animation count isn't known until the time act has been read
                if (entry.TimeAct != null)
                {
                    GUI.Tooltip(TimeActVanillaDisplay.Enabled
                        ? LOC.Get("TAE_SelectionWindow_Entry_Details_Vanilla", entry.Name, entry.TimeAct.Animations.Count,
                            TimeActVanillaDisplay.GetStatusText(vanillaStatus, source.Vanilla.IsReading))
                        : LOC.Get("TAE_SelectionWindow_Entry_Details", entry.Name, entry.TimeAct.Animations.Count));
                }
                else if (TimeActVanillaDisplay.Enabled)
                {
                    GUI.Tooltip(TimeActVanillaDisplay.GetStatusText(vanillaStatus, source.Vanilla.IsReading));
                }

                if (_arrowKeyPressed && ImGui.IsItemFocused() && !selected)
                {
                    SelectTimeAct(entry);

                    _arrowKeyPressed = false;
                }

                ContextMenu(source, entry);

                GUI.DisplaySectionAlias(alias,
                    CFG.Current.TimeActEditor.TimeActEditor_TimeAct_List_Display_Aliases,
                    CFG.Current.TimeActEditor.TimeActEditor_TimeAct_List_Truncate_Aliases,
                    CFG.Current.Interface.Interface_Alias_Wordwrap_Model_Editor);
            }
        }

        clipper.End();
    }

    private List<TimeActEntry> GetFilteredTimeActs(TimeActContainerWrapper source)
    {
        if (CachedFilteredTimeActs != null &&
            CachedTimeActs == source.TimeActs &&
            CachedTimeActsVersion == source.TimeActsVersion &&
            CachedFilter == TimeActListFilter &&
            CachedExactFilter == ExactTimeActFilter)
        {
            return CachedFilteredTimeActs;
        }

        CachedTimeActs = source.TimeActs;
        CachedTimeActsVersion = source.TimeActsVersion;
        CachedFilter = TimeActListFilter;
        CachedExactFilter = ExactTimeActFilter;

        CachedFilteredTimeActs = source.TimeActs
            .Where(e => EditorFilters.IsMatch(TimeActListFilter, e.Name, ExactTimeActFilter,
                GetTimeActAlias(source, e), true, true))
            .ToList();

        return CachedFilteredTimeActs;
    }

    /// <summary>
    /// Time act aliases are stored per character: a000 of c0000 is stored as c0000_000.
    /// </summary>
    private string GetTimeActAlias(TimeActContainerWrapper source, TimeActEntry entry)
    {
        return Project.GetAliasName(ProjectAliasType.TimeActs, $"{source.Name}_{entry.Name.Substring(1)}");
    }

    private void ContextMenu(TimeActContainerWrapper source, TimeActEntry entry)
    {
        if (!ImGui.BeginPopupContextItem($"##timeActEntryContext{entry.BinderID}"))
            return;

        var canEdit = Project.Handler.TimeActData.CanSaveTimeActs;

        // An action source holds its one time act under a fixed ID and name, which the game looks for
        var canEditStructure = canEdit && !source.IsActionSource;

        // Duplicate
        if (ImGui.MenuItem($"{LOC.Get("TAE_SelectionWindow_Context_Duplicate")}##duplicateTimeAct", "", false, canEditStructure))
        {
            DuplicateTimeAct(source, entry);
        }
        ActionSourceTooltip(source, "TAE_SelectionWindow_Context_Duplicate_TT");

        // Delete
        if (ImGui.MenuItem($"{LOC.Get("TAE_SelectionWindow_Context_Delete")}##deleteTimeAct", "", false, canEditStructure))
        {
            View.ViewportActionManager.ExecuteAction(new TimeActAddEntryAction(View, source, entry, true));
        }
        ActionSourceTooltip(source, "TAE_SelectionWindow_Context_Delete_TT");

        // Rename
        if (ImGui.BeginMenu($"{LOC.Get("TAE_SelectionWindow_Context_Rename")}##renameTimeAct", canEditStructure))
        {
            RenameMenu(source, entry);

            ImGui.EndMenu();
        }
        else if (RenameTarget == entry)
        {
            RenameTarget = null;
        }

        ImGui.Separator();

        // Revert to Vanilla
        if (ImGui.MenuItem($"{LOC.Get("TAE_Vanilla_Revert_TimeAct")}##revertTimeAct", "", false,
            canEdit && TimeActRevert.CanRevertTimeAct(source, entry)))
        {
            TimeActRevert.RevertTimeAct(View, source, entry);
        }
        GUI.Tooltip(LOC.Get("TAE_Vanilla_Revert_TimeAct_TT"));

        // Restore Removed Animations: needs the time act read, to know which are missing
        var removed = TimeActRevert.GetRemovedAnimations(source, entry).Count;

        if (ImGui.MenuItem($"{LOC.Get("TAE_Vanilla_Restore_Animations", removed)}##restoreAnimations", "", false,
            canEdit && removed > 0))
        {
            TimeActRevert.RestoreRemovedAnimations(View, source, entry);
        }
        GUI.Tooltip(LOC.Get("TAE_Vanilla_Restore_Animations_TT"));

        ImGui.Separator();

        // Register in Behavior: every animation of the time act. Action IDs have no clips to register.
        var canRegister = TimeActBehaviorRegistration.CanRegister(Project, source, out var registerReason);

        if (source.IsActionSource)
        {
            canRegister = false;
            registerReason = LOC.Get("TAE_SelectionWindow_Action_Source_Disabled_TT");
        }

        if (ImGui.MenuItem($"{LOC.Get("TAE_SelectionWindow_Context_Register")}##registerTimeAct", "", false, canRegister))
        {
            TimeActBehaviorRegistration.Register(source, entry);
        }
        // Also shown while disabled, to say why
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(canRegister ? LOC.Get("TAE_SelectionWindow_Context_Register_TT") : registerReason);

        ImGui.Separator();

        // Import
        if (ImGui.MenuItem($"{LOC.Get("TAE_SelectionWindow_Context_Import")}##importTimeAct", "", false, canEditStructure))
        {
            ImportTimeAct(source, entry);
        }
        ActionSourceTooltip(source, "TAE_SelectionWindow_Context_Import_TT");

        // Export
        if (ImGui.MenuItem($"{LOC.Get("TAE_SelectionWindow_Context_Export")}##exportTimeAct"))
        {
            ExportTimeAct(source, entry);
        }
        GUI.Tooltip(LOC.Get("TAE_SelectionWindow_Context_Export_TT", GetExportFolderLabel()));

        // Set Export Folder
        if (ImGui.MenuItem($"{LOC.Get("TAE_SelectionWindow_Context_Set_Export_Folder")}##setTimeActExportFolder"))
        {
            SelectExportFolder();
        }
        GUI.Tooltip(LOC.Get("TAE_SelectionWindow_Context_Set_Export_Folder_TT", GetExportFolderLabel()));

        // Open Export Folder
        if (ImGui.MenuItem($"{LOC.Get("TAE_SelectionWindow_Context_Open_Export_Folder")}##openTimeActExportFolder", "",
            false, Directory.Exists(CFG.Current.TimeActEditor.TimeActEditor_Export_Directory)))
        {
            StudioCore.Platforms.PlatformServices.Current.OpenFolder(CFG.Current.TimeActEditor.TimeActEditor_Export_Directory);
        }

        ImGui.EndPopup();
    }

    /// <summary>
    /// The item's tooltip, or for an action source (where the item is disabled) why it can't be used. Shown while
    /// disabled too, so the reason can be read.
    /// </summary>
    private static void ActionSourceTooltip(TimeActContainerWrapper source, string tooltipKey)
    {
        if (!source.IsActionSource)
        {
            GUI.Tooltip(LOC.Get(tooltipKey));
            return;
        }

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(LOC.Get("TAE_SelectionWindow_Action_Source_Disabled_TT"));
    }

    /// <summary>
    /// The name is checked as it is typed, so it can only be applied once it fits the mask and is free
    /// </summary>
    private void RenameMenu(TimeActContainerWrapper source, TimeActEntry entry)
    {
        // Filled in with the current name each time the menu is opened
        if (RenameTarget != entry)
        {
            RenameTarget = entry;
            RenameBuffer = entry.Name;
        }

        // The buffer is updated as it is typed, so the name is checked live and applied once the field is left
        ImGui.InputText("##timeActRenameInput", ref RenameBuffer, 32);
        var confirmed = ImGui.IsItemDeactivatedAfterEdit();
        GUI.Tooltip(LOC.Get("TAE_SelectionWindow_Context_Rename_TT", $"a{new string('X', source.NameDigits)}"));

        var unchanged = RenameBuffer == entry.Name;
        var error = unchanged ? null : source.ValidateTimeActName(RenameBuffer, entry);

        if (error != null)
        {
            ImGui.TextColored(UI.Current.ImGui_Invalid_Text_Color, error);
        }

        var canApply = !unchanged && error == null;

        if (confirmed && canApply && source.TryParseTimeActName(RenameBuffer, out var bindIndex))
        {
            var oldName = entry.Name;

            View.ViewportActionManager.ExecuteAction(new TimeActRenameEntryAction(View, source, entry, RenameBuffer, bindIndex));

            Smithbox.Log(this, LOC.Get("TAE_SelectionWindow_Renamed", oldName, entry.Name));

            RenameTarget = null;

            ImGui.CloseCurrentPopup();
        }
    }

    /// <summary>
    /// Adds a .tae file to the source. It takes the name of the file if that fits the mask,
    /// and can replace the time act of that name. Otherwise it goes in the next free category.
    /// </summary>
    private void ImportTimeAct(TimeActContainerWrapper source, TimeActEntry entry)
    {
        if (!PlatformUtils.Instance.OpenFileDialog(LOC.Get("TAE_SelectionWindow_Dialog_Select_Import_File"),
            ["tae"], out var path))
            return;

        byte[] bytes;
        TAE imported;

        try
        {
            bytes = File.ReadAllBytes(path);
            imported = TAE.Read(bytes);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("TAE_SelectionWindow_Import_Failed", path), e);
            return;
        }

        // A time act of another game wouldn't be read by this one
        entry.Load();

        if (entry.TimeAct != null &&
            (entry.TimeAct.Format != imported.Format || entry.TimeAct.BigEndian != imported.BigEndian))
        {
            Smithbox.LogError(this, LOC.Get("TAE_SelectionWindow_Import_Wrong_Format", path,
                imported.Format, entry.TimeAct.Format));
            return;
        }

        var name = Path.GetFileNameWithoutExtension(path).ToLower();

        if (source.TryParseTimeActName(name, out var bindIndex))
        {
            var existing = source.TimeActs.FirstOrDefault(e => e.BindIndex == bindIndex);

            if (existing != null)
            {
                var result = PlatformUtils.Instance.MessageBox(
                    LOC.Get("TAE_SelectionWindow_Dialog_Import_Replace", existing.Name),
                    LOC.Get("SYS_Warning_Header"),
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                if (result == DialogResult.Cancel)
                    return;

                if (result == DialogResult.Yes)
                {
                    var replacement = existing.CreateSibling(existing.Name, existing.BindIndex, bytes);

                    View.ViewportActionManager.ExecuteAction(new TimeActReplaceEntryAction(View, source, existing, replacement));

                    Smithbox.Log(this, LOC.Get("TAE_SelectionWindow_Imported", path, replacement.Name));
                    return;
                }

                // Added alongside it instead
                bindIndex = source.GetFreeBindIndex(existing);
            }
        }
        else
        {
            bindIndex = source.GetFreeBindIndex(entry);
        }

        var added = entry.CreateSibling(source.FormatTimeActName(bindIndex), bindIndex, bytes);

        View.ViewportActionManager.ExecuteAction(new TimeActAddEntryAction(View, source, added));

        Smithbox.Log(this, LOC.Get("TAE_SelectionWindow_Imported", path, added.Name));
    }

    private void DuplicateTimeAct(TimeActContainerWrapper source, TimeActEntry entry)
    {
        var bindIndex = source.GetFreeBindIndex(entry);

        var copy = entry.Duplicate(source.FormatTimeActName(bindIndex), bindIndex);

        // The animation files it uses go with it, renamed to its category, so it has animations of its own
        TimeActDuplicateAnimationFiles.Result files;

        try
        {
            files = TimeActDuplicateAnimationFiles.Prepare(source, entry, copy);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("TAE_AnimationWindow_Read_Failed", source.Name), e);
            files = new TimeActDuplicateAnimationFiles.Result();
        }

        var add = new TimeActAddEntryAction(View, source, copy);

        if (files.Actions.Count == 0)
        {
            View.ViewportActionManager.ExecuteAction(add);
        }
        else
        {
            // One undo takes back the time act and its files
            var actions = new List<ViewportAction> { add };
            actions.AddRange(files.Actions);

            View.ViewportActionManager.ExecuteAction(new TimeActCompoundAction(actions,
                LOC.Get("TAE_History_Duplicate_TimeAct_Files", entry.Name, copy.Name, files.Copied)));
        }

        Smithbox.Log(this, LOC.Get("TAE_SelectionWindow_Duplicated", entry.Name, copy.Name));

        if (files.Copied + files.Kept + files.Missing + files.Retargeted > 0)
        {
            Smithbox.Log(this, LOC.Get("TAE_Duplicate_Files_Done", copy.Name, files.Copied, files.Retargeted, files.Kept, files.Missing));
        }
    }

    public static string GetExportFolderLabel()
    {
        var folder = CFG.Current.TimeActEditor.TimeActEditor_Export_Directory;

        return string.IsNullOrEmpty(folder) ? LOC.Get("TAE_SelectionWindow_Export_Folder_Unset") : folder;
    }

    public static bool SelectExportFolder()
    {
        if (!PlatformUtils.Instance.OpenFolderDialog(LOC.Get("TAE_SelectionWindow_Dialog_Select_Export_Folder"), out var folder))
            return false;

        CFG.Current.TimeActEditor.TimeActEditor_Export_Directory = folder;

        return true;
    }

    /// <summary>
    /// Writes the time act as a .tae file, under a folder named after its source, as every character has an a00.
    /// Unsaved changes are included.
    /// </summary>
    private void ExportTimeAct(TimeActContainerWrapper source, TimeActEntry entry)
    {
        if (!Directory.Exists(CFG.Current.TimeActEditor.TimeActEditor_Export_Directory) && !SelectExportFolder())
            return;

        var exportPath = Path.Join(CFG.Current.TimeActEditor.TimeActEditor_Export_Directory, source.Name, $"{entry.Name}.tae");

        if (File.Exists(exportPath))
        {
            var result = PlatformUtils.Instance.MessageBox(
                LOC.Get("TAE_SelectionWindow_Dialog_Overwrite_File", exportPath),
                LOC.Get("SYS_Warning_Header"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.No)
                return;
        }

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(exportPath));

            File.WriteAllBytes(exportPath, entry.GetBytes());

            Smithbox.Log(this, LOC.Get("TAE_SelectionWindow_Exported", exportPath));
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("TAE_SelectionWindow_Export_Failed", exportPath), e);
        }
    }

    public void ClearSelection()
    {
        View.Selection.SelectedTimeAct = null;
        View.Selection.SelectedAnimation = null;
        View.Selection.SelectedEvent = null;

        View.Playback.OnAnimationChanged();
    }

    /// <summary>
    /// Brings a time act into view in the list, once it is next drawn
    /// </summary>
    public void ScrollTo(TimeActEntry entry)
    {
        ScrollTarget = entry;
    }

    public void SelectTimeAct(TimeActEntry entry)
    {
        entry.Load();

        View.Selection.SelectedTimeAct = entry;
        View.Selection.SelectedAnimation = null;
        View.Selection.SelectedEvent = null;

        var firstAnimation = entry.TimeAct?.Animations.FirstOrDefault();

        if (firstAnimation != null)
        {
            View.AnimationSelectionWindow.SelectAnimation(firstAnimation);
        }
        else
        {
            View.Playback.OnAnimationChanged();
        }
    }
}
