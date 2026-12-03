using Andre.Formats;
using Hexa.NET.ImGui;
using Microsoft.AspNetCore.Components.Forms;
using Org.BouncyCastle.Crypto;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.TimeActEditor;
using StudioCore.Keybinds;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Editors.ParamEditor;

public class ParamListWindow
{
    public ParamEditorScreen Editor;
    public ProjectEntry Project;

    public ParamEditorView ParentView;

    private string lastParamSearch = "";
    private string currentParamSearchString = "";

    public ParamListWindow(ParamEditorScreen editor, ProjectEntry project, ParamEditorView curView)
    {
        Editor = editor;
        Project = project;

        ParentView = curView;
    }

    public void Display(bool doFocus, bool isActiveView, float scrollTo)
    {
        DisplayTitle();
        DisplayHeader(isActiveView);

        if (CFG.Current.ParamEditor.ParamEditor_Param_List_Pinned_Stay_Visible)
        {
            DisplayPinnedParams();
        }

        ImGui.BeginChild("paramTypes");
        FocusManager.SetFocus(EditorFocusContext.ParamEditor_ParamList);

        if (!CFG.Current.ParamEditor.ParamEditor_Param_List_Pinned_Stay_Visible)
        {
            DisplayPinnedParams();
        }

        DisplayParams(doFocus, scrollTo);

        ImGui.EndChild();
    }

    private void DisplayTitle()
    {
        var paramListTitle = LOC.Get("PARAM_ParamWindow_Title");

        // Param Version
        if (Editor.Project.Handler.ParamData.PrimaryBank.ParamVersion != 0)
        {
            var version = ParamUtils.ParseParamVersion(Editor.Project.Handler.ParamData.PrimaryBank.ParamVersion);

            paramListTitle = LOC.Get("PARAM_ParamWindow_Title_Version", version);

            if (Editor.Project.Handler.ParamData.PrimaryBank.ParamVersion < Editor.Project.Handler.ParamData.VanillaBank.ParamVersion)
            {
                paramListTitle = LOC.Get("PARAM_ParamWindow_Title_Version_Out_of_Date", version);
            }
        }

        GUI.TitleHeader($"{paramListTitle}", "");
    }

    private void DisplayHeader(bool isActiveView)
    {
        ImGui.BeginChild("ParamFileHeaderSection", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);

        CogMenu();
        ImGui.SameLine();

        // Collapse / stretch toggle, shared with the other editors' search bars
        ImGui.AlignTextToFramePadding();
        EditorFilters.DisplaySearchbarSizeToggle();

        // Right before the input, so the focus keybind focuses the input
        if (isActiveView && InputManager.IsPressed(KeybindID.ParamEditor_Focus_Searchbar))
        {
            ImGui.SetKeyboardFocusHere();
        }

        // Search
        ImGui.AlignTextToFramePadding();
        EditorFilters.ApplySearchbarWidth();
        ImGui.InputTextWithHint($"##paramSearch", LOC.Get("PARAM_ParamWindow_Search_Hint"), ref currentParamSearchString, 256);

        GUI.Tooltip(LOC.Get("PARAM_ParamWindow_Search_Hint_TT",
            InputManager.GetHint(KeybindID.ParamEditor_Focus_Searchbar)));
        ParamFieldUtils.OutlineSearchBoxOnError(_paramSearchError);

        if (!currentParamSearchString.Equals(lastParamSearch))
        {
            // Only the Param Editor's cached lists depend on the search (this used to clear every editor's caches)
            CacheBank.RemoveCache(Editor);
            lastParamSearch = currentParamSearchString;
        }

        // Autofill, on the right of the search bar
        if (ParentView.MassEdit.AutoFill != null)
        {
            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            var resAutoParam = ParentView.MassEdit.AutoFill.ParamSearchBarAutoFill();

            if (resAutoParam != null &&
                Editor.ViewHandler.ActiveView.Selection.ActiveParamExists())
            {
                currentParamSearchString = resAutoParam;
            }
        }

        ImGui.SameLine();
        QuickActionBar();

        ParamFieldUtils.DisplaySearchError(_paramSearchError);

        ImGui.EndChild();
    }

    private void CogMenu()
    {
        if (ImGui.Button($"{Icons.Cogs}", DPI.IconButtonSize))
        {
            ImGui.OpenPopup("paramListCogMenu");
        }

        if (ImGui.BeginPopupContextItem($@"paramListCogMenu"))
        {
            // Filter by Modified
            if (ImGui.MenuItem($"{LOC.Get("PARAM_ParamWindow_CogMenu_Filter_Modified_Action")}##filterModifiedAction"))
            {
                if (currentParamSearchString == "modified")
                {
                    currentParamSearchString = "";
                }
                else
                {
                    currentParamSearchString = "modified";
                }
            }
            GUI.Tooltip(LOC.Get("PARAM_ParamWindow_CogMenu_Filter_Modified_Action_TT"));

            ImGui.Separator();

            // Name Display
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_ParamWindow_ParamList_Name_Display")}##nameDisplayMenu"))
            {
                var internalNaming = CFG.Current.ParamEditor.ParamEditor_Param_List_Display_Community_Names == false;
                var communityNaming = CFG.Current.ParamEditor.ParamEditor_Param_List_Display_Community_Names == true;

                // Internal
                ImGui.Checkbox($"{LOC.Get("PARAM_ParamWindow_NameDisplay_Internal")}##internalToggle", ref internalNaming);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.ParamEditor.ParamEditor_Param_List_Display_Community_Names = false;
                }
                GUI.Tooltip(LOC.Get("PARAM_ParamWindow_NameDisplay_Internal_TT"));

                // Community
                ImGui.Checkbox($"{LOC.Get("PARAM_ParamWindow_NameDisplay_Community")}##communityToggle", ref communityNaming);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.ParamEditor.ParamEditor_Param_List_Display_Community_Names = true;
                }
                GUI.Tooltip(LOC.Get("PARAM_ParamWindow_NameDisplay_Community_TT"));

                ImGui.EndMenu();
            }

            // Param List
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_ParamWindow_ParamList")}##paramListMenu"))
            {
                // Display Table Column
                ImGui.Checkbox($"{LOC.Get("PARAM_ParamWindow_Display_Table_View")}", ref CFG.Current.ParamEditor.ParamEditor_Display_Table_List);
                GUI.Tooltip(LOC.Get("PARAM_ParamWindow_Display_Table_View_TT"));

                // Display Param Categories
                ImGui.Checkbox($"{LOC.Get("PARAM_ParamWindow_DisplayParamCategories")}", ref CFG.Current.ParamEditor.ParamEditor_Param_List_Display_Categories);
                GUI.Tooltip(LOC.Get("PARAM_ParamWindow_DisplayParamCategories_TT"));

                if (Project.Descriptor.ProjectType is ProjectType.DS3)
                {
                    // Toggle: Stay Params
                    ImGui.Checkbox($"{LOC.Get("PARAM_ParamWindow_DisplayStayParams")}", ref CFG.Current.ParamEditor.ParamEditor_Param_List_Display_StayParams);
                    GUI.Tooltip(LOC.Get("PARAM_ParamWindow_DisplayStayParams_TT"));
                }

                if (Project.Descriptor.ProjectType is ProjectType.SDT)
                {
                    // Toggle: Far Model Params
                    ImGui.Checkbox($"{LOC.Get("PARAM_ParamWindow_DisplayFarParams")}", ref CFG.Current.ParamEditor.ParamEditor_Param_List_Display_FarModelParams);
                    GUI.Tooltip(LOC.Get("PARAM_ParamWindow_DisplayFarParams_TT"));
                }

                ImGui.EndMenu();
            }

            ImGui.EndPopup();
        }
    }

    private void QuickActionBar()
    {
        // Filter by Modified
        if (ImGui.Button($"{Icons.Filter}", DPI.IconButtonSize))
        {
            if (currentParamSearchString == "modified")
            {
                currentParamSearchString = "";
            }
            else
            {
                currentParamSearchString = "modified";
            }
        }
        GUI.Tooltip(LOC.Get("PARAM_ParamWindow_CogMenu_Filter_Modified_Action_TT"));
    }

    private int _shownParamCount = -1;
    private int _totalParamCount = -1;

    private bool AllowTableGroupToggle()
    {
        var activeParam = ParentView.Selection.GetActiveParam();

        if (Project.Handler.ParamData.TableParamList == null)
            return false;

        if (Project.Handler.ParamData.TableParamList.Params.Count == 0)
            return false;

        if (Project.Handler.ParamData.TableParamList.Params.Contains(activeParam))
        {
            return true;
        }

        return false;
    }

    private void DisplayPinnedParams()
    {
        List<string> pinnedParamKeyList = new(Editor.Project.Descriptor.PinnedParams);

        if (pinnedParamKeyList.Count > 0)
        {
            // Size from the font-based line height (already DPI-scaled), so it doesn't clip at high DPI or with
            // compact mode off. Past 10 entries the panel scrolls instead of pushing the main list down.
            var visibleEntries = Math.Min(pinnedParamKeyList.Count, 10);
            var height = ImGui.GetFrameHeightWithSpacing() * visibleEntries + ImGui.GetStyle().WindowPadding.Y * 2;

            ImGui.BeginChild("ParamFilePinnedSection", new Vector2(0, height), ImGuiChildFlags.Borders);

            foreach (var paramKey in pinnedParamKeyList)
            {
                if (Editor.Project.Handler.ParamData.PrimaryBank.Params.TryGetValue(paramKey, out var p))
                {
                    DisplayParamEntry(paramKey, p, true, false);
                }
            }

            ImGui.EndChild();
        }
    }

    private void DisplayParams(bool doFocus, float scrollTo)
    {
        ImGui.BeginChild("ParamFileParamSection", ImGuiChildFlags.Borders);

        // The matching params and why the search failed, if it did (shown at the search box next frame)
        (List<string> paramKeyList, string searchError) = CacheBank.GetCached(Editor, ParentView.ViewIndex, "paramSearchResult", () =>
        {
            using var errors = SearchErrors.Begin();
            var keys = GetSearchedParamKeys();
            return (keys, errors.FirstError);
        });

        _paramSearchError = searchError;

        // Count for the search bar (U6), shown in the header next frame
        _shownParamCount = paramKeyList.Count;
        _totalParamCount = Editor.Project.Handler.ParamData.PrimaryBank.Params.Count;

        DisplayParamsFromKeys(paramKeyList, doFocus, scrollTo);
    }

    // Why the param search didn't apply (from the previous frame's list), or null
    private string _paramSearchError;

    private List<string> GetSearchedParamKeys()
    {
        {
            var primaryBank = Editor.Project.Handler.ParamData.PrimaryBank;

            List<(ParamBank, Param)> list = null;

            if (ParentView.MassEdit.PSE != null)
            {
                list = ParentView.MassEdit.PSE.Search(true, currentParamSearchString, true, true);
            }

            if (list != null)
            {
                var keyList = list.Where(param => param.Item1 == primaryBank)
                    .Select(param => primaryBank.GetKeyForParam(param.Item2)).ToList();

                if (CFG.Current.ParamEditor.ParamEditor_Param_List_Sort_Alphabetically)
                {
                    keyList.Sort();
                }

                return keyList;
            }
            else
            {
                var keyList = primaryBank.Params.Select(e => e.Key).ToList();

                return keyList;
            }
        }
    }

    /// <summary>
    /// The rest of <see cref="DisplayParams"/>, inside its child window (which it ends)
    /// </summary>
    private void DisplayParamsFromKeys(List<string> paramKeyList, bool doFocus, float scrollTo)
    {
        // SDT Far Model Params are shown in their own section instead of the main list
        var farModelParams = Project.Handler.ParamData.PrimaryBank.FarModelParams;
        List<string> farModelKeyList = new();

        if (farModelParams.Count > 0)
        {
            farModelKeyList = paramKeyList.Where(farModelParams.ContainsKey).ToList();
            paramKeyList = paramKeyList.Where(e => !farModelParams.ContainsKey(e)).ToList();
        }

        // Param Categories
        var categoryObj = Editor.Project.Handler.ParamData.ParamCategories;
        var categories = Editor.Project.Handler.ParamData.ParamCategories.Categories;

        if (categories != null && CFG.Current.ParamEditor.ParamEditor_Param_List_Display_Categories)
        {
            var generalParamList = new List<string>();

            // Build a general list from all unassigned params
            foreach (var paramKey in paramKeyList)
            {
                bool add = true;

                foreach (var category in categories)
                {
                    foreach (var entry in category.Params)
                    {
                        if (entry == paramKey)
                            add = false;
                    }
                }

                if (add)
                    generalParamList.Add(paramKey);
            }

            // TODO: perhaps add an actual ordering system to the ParamCategories (using SortID) instead of this crude boolean method
            if (categories.Count > 0)
            {
                // Categories - Forced Top
                for (int i = 0; i < categories.Count; i++)
                {
                    var category = categories[i];

                    if (category.ForceTop)
                    {
                        if (ImGui.CollapsingHeader($"{category.GetDisplayName()}##forceTopCategory{i}", ImGuiTreeNodeFlags.DefaultOpen))
                        {
                            DisplayParamList(paramKeyList, category.Params, doFocus, scrollTo);
                        }
                    }
                }

                // General List
                if (ImGui.CollapsingHeader(
                    $"{LOC.Get("PARAM_ParamWindow_Category_General")}##generalCategory", ImGuiTreeNodeFlags.DefaultOpen))
                {
                    DisplayParamList(paramKeyList, generalParamList, doFocus, scrollTo);
                }

                int index = 0;

                // Categories - Default
                for (int i = 0; i < categories.Count; i++)
                {
                    var category = categories[i];

                    if (!category.ForceTop && !category.ForceBottom)
                    {
                        if (ImGui.CollapsingHeader($"{category.GetDisplayName()}##category{i}", ImGuiTreeNodeFlags.DefaultOpen))
                        {
                            DisplayParamList(paramKeyList, category.Params, doFocus, scrollTo);
                        }
                    }
                    index++;
                }

                // Categories - Forced Bottom
                for (int i = 0; i < categories.Count; i++)
                {
                    var category = categories[i];

                    if (category.ForceBottom)
                    {
                        if (ImGui.CollapsingHeader($"{category.GetDisplayName()}##forceBottomCategory{i}", ImGuiTreeNodeFlags.DefaultOpen))
                        {
                            DisplayParamList(paramKeyList, category.Params, doFocus, scrollTo);
                        }

                    }
                }
            }
            else
            {
                // Fallback to full view
                DisplayParamList(paramKeyList, paramKeyList, doFocus, scrollTo);
            }
        }
        else
        {
            // Fallback to full view
            DisplayParamList(paramKeyList, paramKeyList, doFocus, scrollTo);
        }

        // DS3 Stay Params: grouped like the other categories
        if (Project.Descriptor.ProjectType is ProjectType.DS3
            && CFG.Current.ParamEditor.ParamEditor_Param_List_Display_StayParams
            && Project.Handler.ParamData.PrimaryBank.StayParams.Count > 0
            && ImGui.CollapsingHeader($"{LOC.Get("PARAM_ParamWindow_Category_StayParams")}##stayParamCategory",
                ImGuiTreeNodeFlags.DefaultOpen))
        {
            DisplayStayParams(doFocus, scrollTo);
        }

        // SDT Far Model Params: grouped like the other categories
        if (Project.Descriptor.ProjectType is ProjectType.SDT
            && CFG.Current.ParamEditor.ParamEditor_Param_List_Display_FarModelParams
            && farModelKeyList.Count > 0
            && ImGui.CollapsingHeader($"{LOC.Get("PARAM_ParamWindow_Category_FarModelParams")}##farModelParamCategory",
                ImGuiTreeNodeFlags.DefaultOpen))
        {
            DisplayParamList(farModelKeyList, farModelKeyList, doFocus, scrollTo);
        }

        ImGui.EndChild();
    }

    public void DisplayParamList(List<string> paramKeyList, List<string> visibleParams, bool doFocus, float scrollTo)
    {
        foreach (var paramKey in paramKeyList)
        {
            if (!visibleParams.Contains(paramKey))
                continue;

            Param p = Editor.Project.Handler.ParamData.PrimaryBank.Params[paramKey];

            DisplayParamEntry(paramKey, p, false, doFocus);
        }
    }

    /// <summary>
    /// One param entry: wiki icon, modified colour, community name, unsaved marker, context menu.
    /// Shared by the main list and the pinned list, so the two look the same.
    /// </summary>
    private void DisplayParamEntry(string paramKey, Param p, bool isPinnedEntry, bool doFocus)
    {
        if (p?.AppliedParamdef != null)
        {
            var annotations = Editor.Project.Handler.ParamData.GetParamAnnotations(p.AppliedParamdef.ParamType);

            var Wiki = annotations?.Description;
            if (Wiki != null)
            {
                EditorTableUtils.HelpIcon(paramKey + (isPinnedEntry ? "pinwiki" : "wiki"), ref Wiki, true);
            }
        }

        ImGui.Indent(15.0f);

        HashSet<Param.Row> primary = Editor.Project.Handler.ParamData.PrimaryBank.VanillaDiffCache.GetValueOrDefault(paramKey, null);

        var popColor = false;

        if (primary != null && primary.Count > 0)
        {
            // Params holding modified rows that match the Modified Filter rules get their own colour
            var filterMatch = ParentView.ToolMenu?.ModifiedFilter != null &&
                ParentView.ToolMenu.ModifiedFilter.ParamMatches(paramKey);

            ImGui.PushStyleColor(ImGuiCol.Text, filterMatch
                ? UI.Current.ImGui_ModifiedFilter_Text
                : UI.Current.ImGui_Vanilla_Modified_Text);
            popColor = true;
        }

        var displayedName = GetParamDisplayName(paramKey, p);

        // Mark params with unsaved changes
        if (ParamDirtyTracker.IsDirty(p))
        {
            displayedName = $"{displayedName}*";
        }

        var id = isPinnedEntry ? $"pin{paramKey}" : paramKey;

        if (ImGui.Selectable($"{displayedName}##{id}", IsSelectedParam(paramKey)))
        {
            SelectParam(paramKey);
        }

        if (popColor)
        {
            ImGui.PopStyleColor(1);
        }

        // Scroll to the active param right here. This used to record the position and scroll after the loop,
        // but this method runs once per category, so the later calls scrolled to their own stale position.
        if (!isPinnedEntry && doFocus && paramKey == ParentView.Selection.GetActiveParam())
        {
            ImGui.SetScrollHereY();
        }

        // Context Menu
        DisplayContextMenu(p, paramKey, isPinnedEntry);

        ImGui.Unindent(15.0f);
    }

    /// <summary>
    /// The param's community name when that option is on and the meta has one, otherwise its key
    /// </summary>
    private string GetParamDisplayName(string paramKey, Param p)
    {
        if (!CFG.Current.ParamEditor.ParamEditor_Param_List_Display_Community_Names || p?.AppliedParamdef == null)
            return paramKey;

        var meta = Editor.Project.Handler.ParamData.GetParamMeta(p.AppliedParamdef);
        var paramDisplayName = meta?.DisplayNames?.FirstOrDefault(e => e.Param == paramKey);

        return paramDisplayName?.Name ?? paramKey;
    }

    /// <summary>
    /// The normal param is shown as selected only while no stay param is open in its place
    /// </summary>
    private bool IsSelectedParam(string paramKey)
    {
        return ParentView.Selection.ActiveStayParam == null
            && paramKey == ParentView.Selection.GetActiveParam();
    }

    /// <summary>
    /// Resets the whole param to vanilla, after saying what will change and asking. Undoable.
    /// </summary>
    private void ResetParamToVanilla(Param param, string paramKey, Param vanillaParam)
    {
        var action = ResetParamToVanillaAction.Create(Editor, param, vanillaParam);

        if (!action.HasChanges)
        {
            Smithbox.Log(this, LOC.Get("PARAM_Reset_Param_Already_Vanilla", paramKey));
            return;
        }

        var dialog = PlatformUtils.Instance.MessageBox(
            LOC.Get("PARAM_Reset_Param_Dialog_Prompt", paramKey,
                action.ResetRowCount, action.RemovedRowCount, action.RestoredRowCount),
            LOC.Get("SYS_Warning_Header"),
            MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

        if (dialog is not DialogResult.OK)
            return;

        Editor.ActionManager.ExecuteAction(action);
    }

    /// <summary>
    /// The context menu for a Param entry.
    /// </summary>
    /// <param name="param"></param>
    /// <param name="paramKey"></param>
    /// <param name="isPinnedEntry"></param>
    public void DisplayContextMenu(Param param, string paramKey, bool isPinnedEntry = false)
    {
        if (ImGui.BeginPopupContextItem($"{paramKey}"))
        {
            // Information
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_ParamWindow_Context_Info_Header")}##infoMenuHeader"))
            {
                ImGui.Text(LOC.Get("PARAM_ParamWindow_Context_ParamType", param.ParamType));

                // Copy Name
                if (ImGui.Selectable($"{LOC.Get("PARAM_ParamWindow_Context_Action_Copy_Name")}##copyNameAction"))
                {
                    PlatformUtils.Instance.SetClipboardText(paramKey);
                }

                // Copy Type
                if (ImGui.Selectable($"{LOC.Get("PARAM_ParamWindow_Context_Action_Copy_Type")}##copyTypeAction"))
                {
                    PlatformUtils.Instance.SetClipboardText(param.ParamType);
                }

                ImGui.EndMenu();
            }

            // Pinning
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_ParamWindow_Context_Pin_Header")}##pinMenuHeader"))
            {
                if (!isPinnedEntry)
                {
                    // Pin
                    if (ImGui.Selectable($"{LOC.Get("PARAM_ParamWindow_Context_Action_Pin")}##pinAction"))
                    {
                        List<string> pinned = Editor.Project.Descriptor.PinnedParams;

                        if (!pinned.Contains(paramKey))
                        {
                            pinned.Add(paramKey);
                        }
                    }
                    GUI.Tooltip(LOC.Get("PARAM_ParamWindow_Context_Action_Pin_TT"));
                }
                else if (isPinnedEntry)
                {
                    // Unpin
                    if (ImGui.Selectable($"{LOC.Get("PARAM_ParamWindow_Context_Action_Unpin")}##unpinAction"))
                    {
                        List<string> pinned = Editor.Project.Descriptor.PinnedParams;

                        if (pinned.Contains(paramKey))
                        {
                            pinned.Remove(paramKey);
                        }
                    }
                    GUI.Tooltip(LOC.Get("PARAM_ParamWindow_Context_Action_Unpin_TT"));
                }

                ImGui.EndMenu();
            }

            // Export
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_ParamWindow_Context_Export_Header")}##exportMenuHeader"))
            {
                // Export Loose Param as File
                if (ImGui.Selectable($"{LOC.Get("PARAM_ParamWindow_Context_Action_Export_Loose_Param")}##exportLooseParamAction"))
                {
                    ExportParam(paramKey);
                }
                GUI.Tooltip(LOC.Get("PARAM_ParamWindow_Context_Action_Export_Loose_Param_TT"));

                ImGui.EndMenu();
            }

            // Reset to Vanilla (asks first)
            var vanillaParam = Editor.Project.Handler.ParamData.VanillaBank?.Params?.GetValueOrDefault(paramKey);
            var canReset = ResetParamToVanillaAction.CanReset(param, vanillaParam);

            if (ImGui.Selectable($"{LOC.Get("PARAM_ParamWindow_Context_Action_Reset_To_Vanilla")}##resetParamToVanilla",
                false, canReset ? ImGuiSelectableFlags.None : ImGuiSelectableFlags.Disabled))
            {
                ResetParamToVanilla(param, paramKey, vanillaParam);
            }

            if (canReset)
            {
                GUI.Tooltip(LOC.Get("PARAM_ParamWindow_Context_Action_Reset_To_Vanilla_TT"));
            }
            else if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            {
                ImGui.SetTooltip(vanillaParam == null
                    ? LOC.Get("PARAM_ParamWindow_Context_Action_Reset_To_Vanilla_No_Vanilla_TT")
                    : LOC.Get("PARAM_ParamWindow_Context_Action_Reset_To_Vanilla_Incompatible_TT"));
            }

            // Wiki
            if (CFG.Current.Developer.Developer_Enable_Tools)
            {
                if (ImGui.BeginMenu($"{LOC.Get("PARAM_ParamWindow_Context_Wiki_Header")}##wikiMenuHeader"))
                {
                    // Export Param List
                    if (ImGui.Selectable($"{LOC.Get("PARAM_ParamWindow_Action_Copy_Param_List")}##copyParamListAction"))
                    {
                        ParamDebugTools.OutputParamTableInformation(Editor, Project);
                    }
                    GUI.Tooltip(LOC.Get("PARAM_ParamWindow_Action_Copy_Param_TT"));

                    // Export Field List
                    if (ImGui.Selectable($"{LOC.Get("PARAM_ParamWindow_Action_Copy_Field_List")}##copyFieldListAction"))
                    {
                        ParamDebugTools.OutputParamInformation(Editor, Project, paramKey);
                    }
                    GUI.Tooltip(LOC.Get("PARAM_ParamWindow_Action_Copy_Field_TT"));

                    ImGui.EndMenu();
                }
            }

            ImGui.EndPopup();
        }
    }

    private void SelectParam(string paramKey)
    {
        ParentView.Selection.ActiveStayParam = null; // Clear this so we know to hide the StayParam Field window

        EditorCommandQueue.AddCommand($@"param/view/{ParentView.ViewIndex}/{paramKey}");

        ParentView.ParamTableWindow.UpdateTableSelection(paramKey);

        // No diff refresh here: edits are re-diffed as they happen, and an aux bank load asks for its own full
        // refresh. This used to re-diff every param of every bank on each param click.

        ParentView.RowDecorators.RefreshFmgDecorator(paramKey);

        Smithbox.TextureManager.IconManager.PurgeCache();
    }

    private void SelectStayParam(string paramKey)
    {
        // Only switch the view to the stay param. The normal param's row selection, searches and history are
        // kept, so going back to it (or pressing Back) picks up where the user left off.
        ParentView.Selection.ActiveStayParam = paramKey;

        Smithbox.TextureManager.IconManager.PurgeCache();
    }

    private void ExportParam(string paramKey)
    {
        var paramData = Editor.Project.Handler.ParamData.PrimaryBank.Params.GetValueOrDefault(paramKey);

        if (paramData == null)
        {
            Smithbox.LogError<ParamListWindow>(
                LOC.Get("PARAM_ParamWindow_ExportParam_Error_Invalid_ParamData", paramKey));

            return;
        }

        var exportDir = Path.Combine(Project.Descriptor.ProjectPath, "param");
        var savePath = ProjectUtils.NormalizePath($"{exportDir}\\{paramKey}.param");

        if (!Directory.Exists(exportDir))
        {
            Directory.CreateDirectory(exportDir);
        }

        var saveData = paramData.Write();

        File.WriteAllBytes(savePath, saveData);

        Smithbox.Log<ParamListWindow>(LOC.Get("PARAM_ParamWindow_ExportParam_Log", savePath));
    }

    #region Stay Params

    private void DisplayStayParams(bool doFocus, float scrollTo)
    {
        foreach (var param in Project.Handler.ParamData.PrimaryBank.StayParams)
        {
            var paramKey = param.Key;
            var meta = Editor.Project.Handler.ParamData.GetParamMeta(param.Value.Def);
            var annotations = Editor.Project.Handler.ParamData.GetParamAnnotations(param.Value.Def.ParamType);

            var Wiki = annotations?.Description;
            if (Wiki != null)
            {
                EditorTableUtils.HelpIcon(paramKey + "wiki", ref Wiki, true);
            }

            ImGui.Indent(15.0f);

            var vanilla = Project.Handler.ParamData.VanillaBank?.StayParams.GetValueOrDefault(paramKey);
            // Serialising both stay params to compare them was done twice per stay param every frame. The result
            // only changes when the stay param is edited, so it is cached against its edit count.
            var editCount = ParamDirtyTracker.GetEditCount(param.Value);
            var hasVanillaDiff = vanilla != null && CacheBank.GetCached(Editor, (param.Value, editCount), "stayParamVanillaDiff",
                () => !param.Value.Write().SequenceEqual(vanilla.Write()));

            if (hasVanillaDiff)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Vanilla_Modified_Text);
            }

            // Mark stay params with unsaved changes
            var stayParamName = ParamDirtyTracker.IsDirty(param.Value) ? $"{paramKey}*" : paramKey;

            if (ImGui.Selectable($"{stayParamName}##selectStayParam{paramKey}", paramKey == ParentView.Selection.ActiveStayParam))
            {
                SelectStayParam(paramKey);
            }

            if (hasVanillaDiff)
            {
                ImGui.PopStyleColor(1);
            }

            ImGui.Unindent(15.0f);
        }
    }

    #endregion
}