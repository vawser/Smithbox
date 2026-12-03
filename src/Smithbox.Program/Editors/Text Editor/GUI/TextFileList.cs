using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System.Collections.Generic;
using System.Numerics;

namespace StudioCore.Editors.TextEditor;

/// <summary>
/// Handles the fmg selection, viewing and editing.
/// </summary>
public class TextFileList
{
    private TextEditorView View;
    private ProjectEntry Project;

    public string FmgListFilter = "";
    public bool ExactFmgListFilter = false;

    public TextFileList(TextEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    /// <summary>
    /// The main UI for the fmg view
    /// </summary>
    public void Display(float width, float height)
    {
        GUI.TitleHeader(
            LOC.Get("TEXT_FileList_Header_Files"),
            LOC.Get("TEXT_FileList_Header_Files_TT"));

        ImGui.BeginChild($"textEditor_FileList_Header", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);

        CogMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar("textEditor_FmgList",
            ref FmgListFilter, ref ExactFmgListFilter);

        ImGui.SameLine();
        QuickActionBar();

        ImGui.EndChild();

        ImGui.BeginChild("FmgFileList", new Vector2(width, height), ImGuiChildFlags.Borders);

        DisplayFmgList();

        ImGui.EndChild();
    }

    private void CogMenu()
    {
        if (!TextCogMenu.Begin("textFileCogMenu"))
            return;

        TextCogMenu.FilterModifiedItem(ref FmgListFilter);

        ImGui.Separator();

        TextCogMenu.NameDisplayMenu(ref CFG.Current.TextEditor.TextEditor_Text_File_List_Display_Community_Names);

        // File List
        if (ImGui.BeginMenu($"{LOC.Get("TEXT_CogMenu_File_List")}##fileListMenu"))
        {
            ImGui.Checkbox($"{LOC.Get("PREF_TextEditor_Text_File_List_Grouped_Display")}##groupedDisplayToggle",
                ref CFG.Current.TextEditor.TextEditor_Text_File_List_Grouped_Display);
            GUI.Tooltip(LOC.Get("PREF_TextEditor_Text_File_List_Grouped_Display_TT"));

            ImGui.Checkbox($"{LOC.Get("PREF_TextEditor_Text_File_List_Display_ID")}##displayIdToggle",
                ref CFG.Current.TextEditor.TextEditor_Text_File_List_Display_ID);
            GUI.Tooltip(LOC.Get("PREF_TextEditor_Text_File_List_Display_ID_TT"));

            ImGui.EndMenu();
        }

        ImGui.EndPopup();
    }

    private void QuickActionBar()
    {
        TextCogMenu.FilterModifiedButton("textFileList", ref FmgListFilter);
    }

    public void DisplayFmgList()
    {
        if (View.Selection.SelectedContainerWrapper != null && View.Selection.SelectedContainerWrapper.FmgWrappers != null)
        {
            // Ignore the grouping stuff for DS2 as it happens on the FMG Container level
            if (Project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S)
            {
                foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                {
                    HandleFmgView(fmgInfo);
                }
            }
            else
            {
                DisplayFmgListEntries();
            }
        }
    }

    public void DisplayFmgListEntries()
    {
        // If not in Simple mode, display all FMG files fully
        if (!CFG.Current.TextEditor.TextEditor_Text_File_List_Grouped_Display)
        {
            var info = View.Selection.SelectedContainerWrapper;

            // Common
            if (TextUtils.HasGroupEntries(Project, info, "Common"))
            {
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("TEXT_FileList_ListHeader_General")}##generalSection", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                    {
                        var id = fmgInfo.ID;
                        var fmgName = fmgInfo.Name;
                        var displayGroup = TextUtils.GetFmgGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

                        if (displayGroup == "Common")
                        {
                            HandleFmgView(fmgInfo);
                        }
                    }
                }
            }

            // Menu
            if (TextUtils.HasGroupEntries(Project, info, "Menu"))
            {
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("TEXT_FileList_ListHeader_Menu")}##menuSection", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                    {
                        var id = fmgInfo.ID;
                        var fmgName = fmgInfo.Name;
                        var displayGroup = TextUtils.GetFmgGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

                        if (displayGroup == "Menu")
                        {
                            HandleFmgView(fmgInfo);
                        }
                    }
                }
            }

            // Title
            if (TextUtils.HasGroupEntries(Project, info, "Title"))
            {
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("TEXT_FileList_ListHeader_Title")}##titleSection", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                    {
                        var id = fmgInfo.ID;
                        var fmgName = fmgInfo.Name;
                        var displayGroup = TextUtils.GetFmgGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

                        if (displayGroup == "Title")
                        {
                            HandleFmgView(fmgInfo);
                        }
                    }
                }
            }

            // Summary
            if (TextUtils.HasGroupEntries(Project, info, "Summary"))
            {
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("TEXT_FileList_ListHeader_Summary")}##summarySection", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                    {
                        var id = fmgInfo.ID;
                        var fmgName = fmgInfo.Name;
                        var displayGroup = TextUtils.GetFmgGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

                        if (displayGroup == "Summary")
                        {
                            HandleFmgView(fmgInfo);
                        }
                    }
                }
            }

            // Description
            if (TextUtils.HasGroupEntries(Project, info, "Description"))
            {
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("TEXT_FileList_ListHeader_Description")}##descriptionSection", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                    {
                        var id = fmgInfo.ID;
                        var fmgName = fmgInfo.Name;
                        var displayGroup = TextUtils.GetFmgGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

                        if (displayGroup == "Description")
                        {
                            HandleFmgView(fmgInfo);
                        }
                    }
                }
            }

            // Effect
            if (TextUtils.HasGroupEntries(Project, info, "Effect"))
            {
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("TEXT_FileList_ListHeader_Effect")}##effectSection", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                    {
                        var id = fmgInfo.ID;
                        var fmgName = fmgInfo.Name;
                        var displayGroup = TextUtils.GetFmgGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

                        if (displayGroup == "Effect")
                        {
                            HandleFmgView(fmgInfo);
                        }
                    }
                }
            }

            // Unknown - Fallback group
            if (TextUtils.HasGroupEntries(Project, info, "Unknown"))
            {
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("TEXT_FileList_ListHeader_Unsorted")}##unsortedSection", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                    {
                        var id = fmgInfo.ID;
                        var fmgName = fmgInfo.Name;
                        var displayGroup = TextUtils.GetFmgGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

                        if (displayGroup == "Unknown")
                        {
                            HandleFmgView(fmgInfo);
                        }
                    }
                }
            }
        }
        // Otherwise, display only the Title FMG files and ungrouped FMG files, split by Base/DLC1/DLC2
        else
        {
            var info = View.Selection.SelectedContainerWrapper;

            // Base
            if (TextUtils.HasDLCEntries(Project, info, ""))
            {
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("TEXT_FileList_ListHeader_Base")}##baseSection", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                    {
                        var id = fmgInfo.ID;
                        var fmgName = fmgInfo.Name;
                        var displayGroup = TextUtils.GetFmgGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);
                        var dlcGroup = TextUtils.GetFmgDlcGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

                        if (TextUtils.IsSimpleFmg(displayGroup) && dlcGroup == "")
                        {
                            // Only attach the tooltip to a row that was drawn; a filtered-out
                            // row would otherwise put it on the previous item
                            var drawn = HandleFmgView(fmgInfo);
                            if (drawn && Project.Descriptor.ProjectType is ProjectType.DS3 or ProjectType.ER)
                            {
                                GUI.Tooltip(LOC.Get("TEXT_FileList_Base_Priority_TT"));
                            }
                        }
                    }
                }
            }
            // DLC 1
            if (TextUtils.HasDLCEntries(Project, info, "DLC 1"))
            {
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("TEXT_FileList_ListHeader_DLC1")}##dlc1Section", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                    {
                        var id = fmgInfo.ID;
                        var fmgName = fmgInfo.Name;
                        var displayGroup = TextUtils.GetFmgGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);
                        var dlcGroup = TextUtils.GetFmgDlcGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

                        if (TextUtils.IsSimpleFmg(displayGroup) && dlcGroup == "DLC 1")
                        {
                            // Only attach the tooltip to a row that was drawn; a filtered-out
                            // row would otherwise put it on the previous item
                            var drawn = HandleFmgView(fmgInfo);
                            if (drawn && Project.Descriptor.ProjectType is ProjectType.DS3 or ProjectType.ER)
                            {
                                GUI.Tooltip(LOC.Get("TEXT_FileList_DLC1_Priority_TT"));
                            }
                        }
                    }
                }
            }
            // DLC 2
            if (TextUtils.HasDLCEntries(Project, info, "DLC 2"))
            {
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("TEXT_FileList_ListHeader_DLC2")}##dlc2section", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    foreach (var fmgInfo in View.Selection.SelectedContainerWrapper.FmgWrappers)
                    {
                        var id = fmgInfo.ID;
                        var fmgName = fmgInfo.Name;
                        var displayGroup = TextUtils.GetFmgGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);
                        var dlcGroup = TextUtils.GetFmgDlcGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

                        if (TextUtils.IsSimpleFmg(displayGroup) && dlcGroup == "DLC 2")
                        {
                            // Only attach the tooltip to a row that was drawn; a filtered-out
                            // row would otherwise put it on the previous item
                            var drawn = HandleFmgView(fmgInfo);
                            if (drawn && Project.Descriptor.ProjectType is ProjectType.DS3 or ProjectType.ER)
                            {
                                GUI.Tooltip(LOC.Get("TEXT_FileList_DLC2_Priority_TT"));
                            }
                        }
                    }
                }
            }
        }
    }

    /// <returns>True if the row was drawn (it matched the filter).</returns>
    private bool HandleFmgView(TextFmgWrapper info)
    {
        var id = info.ID;
        var fmgName = info.Name;
        var displayName = TextUtils.GetFmgDisplayName(Project, View.Selection.SelectedContainerWrapper, id, fmgName);
        var dlcGroupingName = TextUtils.GetFmgDlcGrouping(Project, View.Selection.SelectedContainerWrapper, id, fmgName);

        var isMatch = EditorFilters.IsMatch(
            FmgListFilter, fmgName, ExactFmgListFilter,
            () => View.DifferenceManager.FmgStatus(View.Selection.SelectedContainerWrapper, info),
            displayName, false, false, id.ToString());

        if (isMatch)
        {
            var selectableName = $"{displayName}";

            if (!CFG.Current.TextEditor.TextEditor_Text_File_List_Display_Community_Names)
            {
                selectableName = $"{fmgName}";
            }

            if (CFG.Current.TextEditor.TextEditor_Text_File_List_Display_ID)
            {
                selectableName = $"[{id}] {selectableName}";
            }

            // Only show DLC markers in non Simple mode
            if(!CFG.Current.TextEditor.TextEditor_Text_File_List_Grouped_Display && dlcGroupingName != "")
            {
                selectableName = $"{selectableName} [{dlcGroupingName}]";
            }

            // Mark files with unsaved changes
            var labelName = selectableName;

            if (info.IsDirty)
            {
                labelName = $"{labelName}*";
            }

            // Modified / added against the game's FMG of the same ID
            var status = View.DifferenceManager.FmgStatus(View.Selection.SelectedContainerWrapper, info);
            var coloured = VanillaMarkers.PushColour(status);

            // Script row
            var clicked = ImGui.Selectable($"{labelName}##{id}{selectableName}", View.Selection.SelectedFmgWrapper == info);

            VanillaMarkers.PopColour(coloured);
            if (coloured)
                VanillaMarkers.Tooltip(status);

            if (clicked)
            {
                View.Selection.SelectFmg(info);
            }

            // Arrow Selection
            if (ImGui.IsItemHovered() && View.Selection.SelectNextFmg)
            {
                View.Selection.SelectNextFmg = false;
                View.Selection.SelectFmg(info);
            }

            if (ImGui.IsItemFocused())
            {
                if (InputManager.HasArrowSelection())
                {
                    View.Selection.SelectNextFmg = true;
                }
            }

            // Only apply to selection
            // Compare wrappers, not IDs: loose DS2 FMGs all have ID -1, the same value as
            // 'nothing selected', so they never got a context menu.
            if (View.Selection.SelectedFmgWrapper != null)
            {
                if (View.Selection.SelectedFmgWrapper == info)
                {
                    ContextMenu(info);
                }

                if (View.Selection.FocusFmgSelection && View.Selection.SelectedFmgWrapper == info)
                {
                    View.Selection.FocusFmgSelection = false;
                    ImGui.SetScrollHereY();
                }
            }

            return true;
        }

        return false;
    }

    public void ContextMenu(TextFmgWrapper fmgInfo)
    {
        if (ImGui.BeginPopupContextItem($"##FmgContext{fmgInfo.ID}"))
        {
            if (ImGui.BeginMenu($"{LOC.Get("TEXT_FileList_Context_Header_Information")}##infoMenuHEader"))
            {
                if (ImGui.Selectable($"{LOC.Get("TEXT_ContainerList_Context_ID", fmgInfo.ID)}##copyID"))
                {
                    ImGui.SetClipboardText(fmgInfo.ID.ToString());
                }

                if (ImGui.Selectable($"{LOC.Get("TEXT_ContainerList_Context_Name", fmgInfo.ID)}##copyName"))
                {
                    ImGui.SetClipboardText(fmgInfo.Name);
                }

                ImGui.EndMenu();
            }

            // Syncs this FMG and, with grouping on, its associated title/summary/description/effect FMGs
            View.ToolView.LanguageSyncTool.DisplaySyncOptions(View.Selection.SelectedFmgKey);

            View.FmgImporter.TextFileDropdownOptions();
            View.FmgExporter.TextFileDropdownOptions();

            ImGui.EndPopup();
        }
    }
}
