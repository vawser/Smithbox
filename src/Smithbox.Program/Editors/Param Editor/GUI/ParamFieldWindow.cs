using Andre.Formats;
using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using StudioCore.Utilities;
using System.Numerics;
using System.Reflection;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.ParamEditor;


public class ParamFieldWindow
{
    public ParamEditorScreen Editor;
    public ProjectEntry Project;
    public ParamEditorView ParentView;

    private Dictionary<string, PropertyInfo[]> _propCache = new();


    public ParamFieldWindow(ParamEditorScreen editor, ProjectEntry project, ParamEditorView curView)
    {
        Editor = editor;
        Project = project;
        ParentView = curView;
    }

    public void Display(bool isActiveView, string activeParam, Param.Row activeRow)
    {
        DisplayTitle();

        if (activeRow == null)
        {
            ImGui.BeginChild("columnsNONE");

            FocusManager.SetFocus(EditorFocusContext.ParamEditor_FieldList);

            ImGui.AlignTextToFramePadding();
            ImGui.Text(LOC.Get("PARAM_FieldWindow_SelectRow_Hint"));
            ImGui.EndChild();
        }
        else
        {
            ImGui.BeginChild("columns" + activeParam);

            FocusManager.SetFocus(EditorFocusContext.ParamEditor_FieldList);

            Param vanillaParam = ParentView.GetVanillaBank().Params?.GetValueOrDefault(activeParam);

            var bank = ParentView.GetPrimaryBank();
            var curRow = activeRow;

            // Find the position of activeRow among all rows with the same ID in the primary param.
            // This is needed so that for params with non-unique row IDs (e.g. RandomAppearParam),
            // the nth duplicate in the primary is compared against the nth duplicate in vanilla/aux,
            // not always the first one as the this[int id] indexer would return.
            var primaryParam = bank.Params?.GetValueOrDefault(activeParam);
            int duplicateIndex = GetDuplicateIndex(primaryParam, activeRow);

            var vanillaRow = GetRowAtDuplicateIndex(vanillaParam, activeRow.ID, duplicateIndex);

            var auxRows = Editor.Project.Handler.ParamData.AuxBanks
                .Select((auxBank, i) => (auxBank.Key, GetRowAtDuplicateIndex(
                    auxBank.Value.Params?.GetValueOrDefault(activeParam),
                    activeRow.ID,
                    duplicateIndex)))
                .ToList();

            var compareRow = ParentView.Selection.GetCompareRow();

            DisplayFieldTable(activeRow, vanillaRow, auxRows, compareRow,
                ref ParentView.Selection.GetCurrentPropSearchString(),
                activeParam, isActiveView);

            ImGui.EndChild();
        }
    }
    public void DisplayTitle()
    {
        GUI.TitleHeader(
            LOC.Get("PARAM_FieldWindow_Title"),
            LOC.Get("PARAM_FieldWindow_Title_TT"));
    }

    public void DisplayFieldTable(Param.Row curRow, Param.Row vanillaRow, List<(string, Param.Row)> auxRows,
        Param.Row compareRow, ref string propSearchString, string activeParam, bool isActiveView)
    {
        var meta = ParentView.GetParamData().GetParamMeta(curRow.Def);
        var annotations = Editor.Project.Handler.ParamData.GetParamAnnotations(curRow.Def.ParamType);

        var imguiId = 0;
        var showParamCompare = auxRows.Count > 0;
        var showRowCompare = compareRow != null;

        DisplayHeader(isActiveView, ref propSearchString);
        DisplayNotice(meta);
        DisplayGraph(isActiveView, curRow, meta);
        ParentView.RandomAppearPanel.Display(activeParam, curRow);
        ParentView.MapPlacementPanel.Display(curRow);

        bool useGroups = false;

        if (meta != null)
        {
            useGroups = CFG.Current.ParamEditor.ParamEditor_Field_List_Enable_Field_Layouts
                             && Project.Handler.ParamData.FieldLayouts.Entries.Any(e => e.Name == meta.FieldLayout);
        }

        if (useGroups)
        {
            DisplayLayoutTable(meta, annotations, curRow, vanillaRow, auxRows, compareRow, ref propSearchString, activeParam, isActiveView, ref imguiId);
        }
        else
        {
            DisplayFlatTable(meta, annotations, curRow, vanillaRow, auxRows, compareRow, ref propSearchString, activeParam, isActiveView, ref imguiId);
        }
    }

    // Default field display
    public void DisplayFlatTable(ParamMeta meta, ParamAnnotationEntry annotations, Param.Row curRow, Param.Row vanillaRow, List<(string, Param.Row)> auxRows,
        Param.Row compareRow, ref string propSearchString, string activeParam, bool isActiveView, ref int imguiId)
    {
        var showParamCompare = auxRows.Count > 0;
        var showRowCompare = compareRow != null;

        // Determine column count
        var columnCount = GetColumnCount(showParamCompare, showRowCompare, auxRows);

        // Field Table
        if (EditorTableUtils.ImGuiTableStdColumns("ParamFieldsT", columnCount, false))
        {
            List<string> pinnedFields =
                Editor.Project.Descriptor.PinnedFields.GetValueOrDefault(activeParam, null);

            if (CFG.Current.ParamEditor.ParamEditor_Field_List_Pinned_Stay_Visible)
            {
                // Header row + ID and Name rows + pinned fields
                ImGui.TableSetupScrollFreeze(columnCount, 3 + GetPinnedFrozenRowCount(pinnedFields));
            }

            DisplayColumnHeaders(showParamCompare, auxRows);

            int infoImGuiID = 1000;

            // ID and Name
            DisplayRowFields(curRow, meta, annotations, vanillaRow, auxRows, compareRow, ref infoImGuiID, activeParam, columnCount);

            var (cols, vcols, auxCols) = GetFilteredColumns(curRow, auxRows, propSearchString, activeParam);

            if (CFG.Current.ParamEditor.ParamEditor_Field_List_Pinned_Stay_Visible)
            {
                if (pinnedFields?.Count > 0)
                {
                    int pinnedImGuiID = 2000;

                    DisplayPinnedFields(pinnedFields, meta, annotations, curRow, vanillaRow, auxRows, compareRow, cols, vcols,
                        auxCols, ref imguiId, activeParam, ref pinnedImGuiID, columnCount);

                    EditorTableUtils.ImguiTableSeparator();
                }
            }

            // Main Fields
            DisplayFields(meta, annotations, curRow, vanillaRow, auxRows, compareRow, cols, vcols, auxCols, ref imguiId,
                activeParam, pinnedFields, columnCount);

            ImGui.EndTable();
        }
    }

    // Field Display affected by Field Layout
    public void DisplayLayoutTable(ParamMeta meta, ParamAnnotationEntry annotations, Param.Row curRow, Param.Row vanillaRow, List<(string, Param.Row)> auxRows,
        Param.Row compareRow, ref string propSearchString, string activeParam, bool isActiveView, ref int imguiId)
    {
        var showParamCompare = auxRows.Count > 0;
        var showRowCompare = compareRow != null;

        // Determine column count
        var columnCount = GetColumnCount(showParamCompare, showRowCompare, auxRows);

        var (cols, vcols, auxCols) = GetFilteredColumns(curRow, auxRows, propSearchString, activeParam);

        var pinnedFields = Editor.Project.Descriptor.PinnedFields.GetValueOrDefault(activeParam, null);

        // Field Table
        if (EditorTableUtils.ImGuiTableGroupedColumns("ParamFieldsT", columnCount))
        {
            if (CFG.Current.ParamEditor.ParamEditor_Field_List_Pinned_Stay_Visible)
            {
                // Header row + ID and Name rows + pinned fields
                ImGui.TableSetupScrollFreeze(columnCount, 3 + GetPinnedFrozenRowCount(pinnedFields));
            }

            DisplayColumnHeaders(showParamCompare, auxRows);

            int infoImGuiID = 1000;

            // ID and Name
            DisplayRowFields(curRow, meta, annotations, vanillaRow, auxRows, compareRow, ref infoImGuiID, activeParam, columnCount);

            // Pinned Fields
            if (CFG.Current.ParamEditor.ParamEditor_Field_List_Pinned_Stay_Visible)
            {
                if (pinnedFields?.Count > 0)
                {
                    int pinnedImGuiID = 2000;

                    DisplayPinnedFields(pinnedFields, meta, annotations, curRow, vanillaRow, auxRows, compareRow, cols, vcols,
                        auxCols, ref imguiId, activeParam, ref pinnedImGuiID, columnCount);

                    EditorTableUtils.ImguiTableSeparator();
                }
            }

            ImGui.EndTable();
        }

        bool useLayout = CFG.Current.ParamEditor.ParamEditor_Field_List_Enable_Field_Layouts
                         && Project.Handler.ParamData.FieldLayouts.Entries.Any(e => e.Name == meta.FieldLayout);

        var groupsDef = useLayout
            ? Project.Handler.ParamData.FieldLayouts.Entries.FirstOrDefault(e => e.Name == meta.FieldLayout)
            : null;

        if (useLayout && groupsDef.TotalChanceLot != null)
        {
            DisplayTotalChance(curRow, groupsDef);
        }

        // Main Fields (by group)
        ImGui.BeginChild("GroupedFields");

        DisplayFields(meta, annotations, curRow, vanillaRow, auxRows, compareRow, cols, vcols, auxCols, ref imguiId,
            activeParam, pinnedFields, columnCount);

        ImGui.EndChild();
    }

    /// <summary>
    /// The columns that pass the field search, for the current row and the matching vanilla and aux columns.
    /// <para>
    /// Every key here must be stable from frame to frame, because CacheBank compares context objects by reference
    /// and only drops entries on a global clear, so a fresh object each frame adds an entry that's never read again. All three use the current row as the context. The vanilla row isn't used,
    /// since it is null for every row the mod added, so those rows would all share one entry. The aux row list
    /// isn't used either, since it's rebuilt each frame. The view index is in the key, so two views showing the
    /// same row with different field searches don't share results.
    /// </para>
    /// </summary>
    private (List<(ParamEditorPseudoColumn, Param.Column)> cols,
        List<(ParamEditorPseudoColumn, Param.Column)> vcols,
        List<List<(ParamEditorPseudoColumn, Param.Column)>> auxCols)
        GetFilteredColumns(Param.Row curRow, List<(string, Param.Row)> auxRows, string propSearchString, string activeParam)
    {
        var search = propSearchString;
        var viewIndex = ParentView.ViewIndex;

        // The matching fields and why the search failed, if it did (shown at the search box next frame)
        var (cols, searchError) = CacheBank.GetCached(Editor, curRow, $"fieldFilter_{viewIndex}",
            () =>
            {
                using var errors = SearchErrors.Begin();
                var result = ParentView.MassEdit.CSE.Search((activeParam, curRow), search, true, true);
                return (result, errors.FirstError);
            });

        _fieldSearchError = searchError;

        var vcols = CacheBank.GetCached(Editor, curRow, $"vFieldFilter_{viewIndex}",
            () => cols.Select((x, i) => x.GetAs(ParentView.GetVanillaBank().GetParamFromName(activeParam))).ToList());

        // The aux columns depend on which aux banks are loaded, so their names go in the key
        var auxBankKey = string.Join("|", auxRows.Select(r => r.Item1));

        var auxCols = CacheBank.GetCached(Editor, curRow, $"auxFieldFilter_{viewIndex}_{auxBankKey}",
            () => auxRows.Select((r, i) => cols.Select((c, j) => c.GetAs(Editor.Project.Handler.ParamData.AuxBanks[r.Item1].GetParamFromName(activeParam))).ToList()).ToList());

        // Count for the search bar (U6), shown in the header next frame. Only real fields, not pseudo-columns.
        _shownFieldCount = cols.Count(c => c.Item2 != null);
        _totalFieldCount = curRow.Columns.Count();

        return (cols, vcols, auxCols);
    }

    // Why the field search didn't apply (from the previous frame), or null
    private string _fieldSearchError;

    private int _shownFieldCount = -1;
    private int _totalFieldCount = -1;

    /// <summary>
    /// The title row above the value columns: Project for the primary bank, Vanilla, then each aux bank's project name.
    /// The first cell (the field name column) is left empty.
    /// </summary>
    private void DisplayColumnHeaders(bool showParamCompare, List<(string, Param.Row)> auxRows)
    {
        ImGui.TableNextColumn();

        // Primary
        if (ImGui.TableNextColumn())
        {
            ImGui.AlignTextToFramePadding();
            ImGui.Text(LOC.Get("PARAM_FieldWindow_Col_Project"));
        }

        // Vanilla
        if (CFG.Current.ParamEditor.Param_ShowVanillaColumn && ImGui.TableNextColumn())
        {
            ImGui.AlignTextToFramePadding();
            ImGui.Text(LOC.Get("PARAM_FieldWindow_Col_Vanilla"));
        }

        // Aux: the bank key is the source project's name
        if (CFG.Current.ParamEditor.Param_ShowAuxColumn && showParamCompare)
        {
            foreach ((var name, Param.Row r) in auxRows)
            {
                if (ImGui.TableNextColumn())
                {
                    ImGui.AlignTextToFramePadding();
                    ImGui.Text(name);
                }
            }
        }
    }

    private int GetColumnCount(bool showParamCompare, bool showRowCompare, List<(string, Param.Row)> auxRows)
    {
        // Determine column count
        var columnCount = 2;

        if (CFG.Current.ParamEditor.Param_ShowVanillaColumn)
        {
            columnCount++;
        }

        if (showRowCompare)
        {
            columnCount++;
        }

        if (CFG.Current.ParamEditor.Param_ShowAuxColumn && showParamCompare)
        {
            columnCount += auxRows.Count;
        }

        return columnCount;
    }

    private void DisplayHeader(bool isActiveView, ref string propSearchString)
    {
        ImGui.BeginChild("ParamFieldListHeaderSection", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);

        if (propSearchString != null)
        {
            CogMenu();
            ImGui.SameLine();

            // Collapse / stretch toggle, shared with the other editors' search bars
            ImGui.AlignTextToFramePadding();
            EditorFilters.DisplaySearchbarSizeToggle();

            // Right before the input, so the focus keybind focuses the input (it used to come before the autofill
            // button, so the keybind focused that button instead)
            if (isActiveView && InputManager.IsPressed(KeybindID.ParamEditor_Focus_Searchbar))
            {
                ImGui.SetKeyboardFocusHere();
            }

            // Search
            ImGui.AlignTextToFramePadding();
            EditorFilters.ApplySearchbarWidth();
            ImGui.InputTextWithHint("##fieldSearch", LOC.Get("PARAM_FieldWindow_Search_Hint"), ref propSearchString,
                255);
            GUI.Tooltip(
                LOC.Get("PARAM_FieldWindow_Search_TT", InputManager.GetHint(KeybindID.ParamEditor_Focus_Searchbar)));

            ParamFieldUtils.OutlineSearchBoxOnError(_fieldSearchError);

            if (ImGui.IsItemEdited())
            {
                // Only the Param Editor's cached lists depend on the search
                CacheBank.RemoveCache(Editor);
            }

            // Autofill, on the right of the search bar
            if (ParentView.MassEdit.AutoFill != null)
            {
                ImGui.SameLine();
                ImGui.AlignTextToFramePadding();
                var resAutoCol = ParentView.MassEdit.AutoFill.ColumnSearchBarAutoFill();
                if (resAutoCol != null)
                {
                    propSearchString = resAutoCol;
                    CacheBank.RemoveCache(Editor);
                }
            }
            
            ImGui.SameLine();

            QuickActionBar();

            // Match count while a field search is active (without one, hidden padding would make it misleading)
            if (!string.IsNullOrEmpty(propSearchString) && _shownFieldCount >= 0 && _totalFieldCount >= 0)
            {
                ImGui.SameLine();
                ImGui.AlignTextToFramePadding();
                ImGui.TextDisabled(LOC.Get("PARAM_FieldWindow_Search_Match_Count",
                    _shownFieldCount.ToString("N0"), _totalFieldCount.ToString("N0")));
            }

            ParamFieldUtils.DisplaySearchError(_fieldSearchError);
        }

        ImGui.EndChild();
    }

    private void CogMenu()
    {
        if (ImGui.Button($"{Icons.Cogs}", DPI.IconButtonSize))
        {
            ImGui.OpenPopup("paramFieldsCogMenu");
        }

        if (ImGui.BeginPopupContextItem($@"paramFieldsCogMenu"))
        {
            // Filter by Modified
            if (ImGui.MenuItem($"{LOC.Get("PARAM_FieldWindow_CogMenu_Filter_By_Modified")}##filterModifiedAction"))
            {
                if (ParentView.Selection.GetCurrentPropSearchString() == "modified")
                {
                    ParentView.Selection.SetCurrentPropSearchString("");
                    CacheBank.RemoveCache(Editor);
                }
                else
                {
                    ParentView.Selection.SetCurrentPropSearchString("modified");
                    CacheBank.RemoveCache(Editor);
                }
            }
            GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Filter_By_Modified_TT"));

            ImGui.Separator();

            // Presentation
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_CogMenu_Presentation")}##presentationMenu"))
            {
                // Display Field Layouts
                ImGui.Checkbox($"{LOC.Get("PARAM_FieldWindow_CogMenu_Display_Field_Layouts")}", ref CFG.Current.ParamEditor.ParamEditor_Field_List_Enable_Field_Layouts);
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Display_Field_Layouts_TT"));

                // Display Field Offset
                ImGui.Checkbox($"{LOC.Get("PARAM_FieldWindow_CogMenu_Display_Offset")}", ref CFG.Current.ParamEditor.ParamEditor_Field_List_Display_Offsets);
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Display_Offset_TT"));

                // Display Padding Fields
                ImGui.Checkbox($"{LOC.Get("PARAM_FieldWindow_CogMenu_Display_Padding")}", ref CFG.Current.ParamEditor.ParamEditor_Field_List_Display_Padding);
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Display_Padding_TT"));

                // Display Modified Background
                ImGui.Checkbox($"{LOC.Get("PARAM_FieldWindow_CogMenu_Display_Modified_Background")}", ref CFG.Current.ParamEditor.ParamEditor_Field_List_Display_Modified_Field_Bg);
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Display_Modified_Background_TT"));

                ImGui.EndMenu();
            }

            // Name Display
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_CogMenu_Name_Display")}##nameDisplayMenu"))
            {
                var internalNaming = CFG.Current.ParamEditor.ParamEditor_FieldNameMode == ParamFieldNameMode.Source;
                var communityNaming = CFG.Current.ParamEditor.ParamEditor_FieldNameMode == ParamFieldNameMode.Community;
                var internalCommunityNaming = CFG.Current.ParamEditor.ParamEditor_FieldNameMode == ParamFieldNameMode.Source_Community;
                var communityInternalNaming = CFG.Current.ParamEditor.ParamEditor_FieldNameMode == ParamFieldNameMode.Community_Source;

                // Internal
                ImGui.Checkbox($"{LOC.Get("PARAM_FieldWindow_CogMenu_Name_Display_Internal")}##internalToggle", ref internalNaming);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.ParamEditor.ParamEditor_FieldNameMode = ParamFieldNameMode.Source;
                }
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Name_Display_Internal_TT"));

                // Community
                ImGui.Checkbox($"{LOC.Get("PARAM_FieldWindow_CogMenu_Name_Display_Community")}##communityToggle", ref communityNaming);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.ParamEditor.ParamEditor_FieldNameMode = ParamFieldNameMode.Community;
                }
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Name_Display_Community_TT"));

                // Internal (Community)
                ImGui.Checkbox($"{LOC.Get("PARAM_FieldWindow_CogMenu_Name_Display_Internal_Community")}##internalCommunityToggle", ref internalCommunityNaming);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.ParamEditor.ParamEditor_FieldNameMode = ParamFieldNameMode.Source_Community;
                }
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Name_Display_Internal_Community_TT"));

                // Community (Internal)
                ImGui.Checkbox($"{LOC.Get("PARAM_FieldWindow_CogMenu_Name_Display_Community_Internal")}##communityInternalToggle", ref communityInternalNaming);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.ParamEditor.ParamEditor_FieldNameMode = ParamFieldNameMode.Community_Source;
                }
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Name_Display_Community_Internal_TT"));

                ImGui.EndMenu();
            }

            // Column Display
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_CogMenu_Column_Display")}##columnDisplayMenu"))
            {
                // Display Vanilla Column
                ImGui.Checkbox($"{LOC.Get("PARAM_FieldWindow_CogMenu_Column_Display_Vanilla")}", ref CFG.Current.ParamEditor.Param_ShowVanillaColumn);
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Column_Display_Vanilla_TT"));

                // Display Vanilla Column
                ImGui.Checkbox($"{LOC.Get("PARAM_FieldWindow_CogMenu_Column_Display_Aux")}", ref CFG.Current.ParamEditor.Param_ShowAuxColumn);
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Column_Display_Aux_TT"));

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
            if (ParentView.Selection.GetCurrentPropSearchString() == "modified")
            {
                ParentView.Selection.SetCurrentPropSearchString("");
                CacheBank.RemoveCache(Editor);
            }
            else
            {
                ParentView.Selection.SetCurrentPropSearchString("modified");
                CacheBank.RemoveCache(Editor);
            }
        }
        GUI.Tooltip(LOC.Get("PARAM_FieldWindow_CogMenu_Filter_By_Modified_TT"));
    }

    /// <summary>
    /// The param's notice from its meta (Self Notice, a localization key), e.g. that the game doesn't read it
    /// </summary>
    private void DisplayNotice(ParamMeta meta)
    {
        if (string.IsNullOrEmpty(meta?.Notice))
            return;

        GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, $"{Icons.ExclamationTriangle} {LOC.Get(meta.Notice)}");
        ImGui.Spacing();
    }

    private void DisplayGraph(bool isActiveView, Param.Row row, ParamMeta meta)
    {
        if (!CFG.Current.ParamEditor.ParamEditor_Field_List_Display_Graph)
            return;

        if (meta == null)
            return;

        var columnWidth = ImGui.GetColumnWidth();

        var graphSectionSize = new Vector2(columnWidth, 400);
        var graphSize = new Vector2(columnWidth * 0.9f, 400 * 0.8f);

        if (meta.CalcCorrectDef != null || meta.SoulCostDef != null)
        {
            ImGui.BeginChild("graphView", graphSectionSize);

            CalcCorrectGraphHelper.Display(ParentView, meta, row, graphSize);

            ImGui.EndChild();
        }
    }

    /// <summary>
    /// Extra rows to freeze below Name and ID when pinned fields stay visible: the pins plus the separator
    /// drawn after them, or nothing when there are no pins (no separator is drawn then either).
    /// </summary>
    private static int GetPinnedFrozenRowCount(List<string> pinnedFields)
    {
        return pinnedFields?.Count > 0 ? pinnedFields.Count + 1 : 0;
    }

    private void DisplayRowFields(Param.Row row, ParamMeta meta, ParamAnnotationEntry annotations, Param.Row vrow,
        List<(string, Param.Row)> auxRows, Param.Row crow, ref int imguiId, string activeParam, int columnCount)
    {
        PropertyInfo nameProp = row.GetType().GetProperty("Name");
        PropertyInfo idProp = row.GetType().GetProperty("ID");

        PropEditorPropInfoRow(row, meta, annotations, vrow, auxRows, crow, nameProp, 
            LOC.Get("PARAM_FieldWindow_Name_Prop"), ref imguiId,
            activeParam, 1_000_000);

        PropEditorPropInfoRow(row, meta, annotations, vrow, auxRows, crow, idProp, 
            LOC.Get("PARAM_FieldWindow_ID_Prop"), ref imguiId,
            activeParam, 2_000_000);

        ImGui.Spacing();
    }

    private void DisplayPinnedFields(List<string> pinList,
        ParamMeta meta, ParamAnnotationEntry annotations,
        Param.Row row, Param.Row vrow, List<(string, Param.Row)> auxRows, Param.Row crow,
        List<(ParamEditorPseudoColumn, Param.Column)> cols, List<(ParamEditorPseudoColumn, Param.Column)> vcols,
        List<List<(ParamEditorPseudoColumn, Param.Column)>> auxCols, ref int imguiId, string activeParam, ref int index, int columnCount)
    {
        var pinnedFields = new List<string>(pinList);
        foreach (var field in pinnedFields)
        {
            var primaryMatches =
                cols.Where((x, i) => x.Item2 != null && x.Item2.Def.InternalName == field).ToList();

            var vanillaMatches =
                vcols.Where((x, i) => x.Item2 != null && x.Item2.Def.InternalName == field).ToList();

            var auxMatches = auxCols.Select((aux, i) =>
                aux.Where((x, i) => x.Item2 != null && x.Item2.Def.InternalName == field).ToList()).ToList();

            for (var i = 0; i < primaryMatches.Count; i++)
            {
                PropEditorPropCellRow(
                    meta,
                    annotations,
                    row,
                    crow,
                    primaryMatches[i],
                    vrow,
                    vanillaMatches.Count > i ? vanillaMatches[i] : (ParamEditorPseudoColumn.None, null),
                    auxRows,
                    auxMatches.Select((x, j) => x.Count > i ? x[i] : (ParamEditorPseudoColumn.None, null)).ToList(),
                    OffsetTextOfColumn(primaryMatches[i].Item2),
                    ref imguiId, activeParam, true, 4_000_000);
                index++;
            }
        }
    }

    private bool BeginGroupTable(string tableId, int columnCount)
    {
        return EditorTableUtils.ImGuiTableStdColumnsNoScroll(tableId, columnCount);
    }

    private void DisplayFields(ParamMeta meta, ParamAnnotationEntry annotations,
        Param.Row row, Param.Row vrow,
        List<(string, Param.Row)> auxRows, Param.Row crow,
        List<(ParamEditorPseudoColumn, Param.Column)> cols,
        List<(ParamEditorPseudoColumn, Param.Column)> vcols,
        List<List<(ParamEditorPseudoColumn, Param.Column)>> auxCols,
        ref int imguiId, string activeParam, List<string> pinnedFields, int columnCount)
    {
        if (meta == null)
            return;

        List<string> fieldOrder = meta is { AlternateOrder: not null } && CFG.Current.ParamEditor.ParamEditor_Field_List_Allow_Rearrangement
            ? [.. meta.AlternateOrder]
            : [];

        foreach (PARAMDEF.Field field in row.Def.Fields)
        {
            if (!fieldOrder.Contains(field.InternalName))
            {
                fieldOrder.Add(field.InternalName);
            }
        }

        if (meta != null
            && CFG.Current.ParamEditor.ParamEditor_Field_List_Allow_Rearrangement
            && (meta is { AlternateOrder: null } || meta.AlternateOrder.Count != fieldOrder.Count))
        {
            meta.AlternateOrder = [.. fieldOrder];
        }

        bool useLayout = CFG.Current.ParamEditor.ParamEditor_Field_List_Enable_Field_Layouts
                         && Project.Handler.ParamData.FieldLayouts.Entries.Any(e => e.Name == meta.FieldLayout);

        var groupsDef = useLayout
            ? Project.Handler.ParamData.FieldLayouts.Entries.FirstOrDefault(e => e.Name == meta.FieldLayout)
            : null;

        // Flat Mode
        if (!useLayout || groupsDef == null)
        {
            int index = 0;

            foreach (var field in fieldOrder)
            {
                RenderField(meta, annotations, row, vrow, auxRows, crow, cols, vcols, auxCols, field, activeParam, ref index);
            }
        }
        else
        {
            // Pinned fields are not drawn here: grouped mode is only reached from DisplayLayoutTable, which
            // already draws them in its top table when "Pinned stay visible" is on

            // Grouped Mode
            var groupedFieldNames = new HashSet<string>(
                groupsDef.Groups.SelectMany(g => g.Fields.Select(f => f)));

            if (CFG.Current.ParamEditor.ParamEditor_Field_List_Unsorted_Field_Placement is FieldLayoutUnsortedPlacement.Top)
            {
                DisplayUnsortedFields(fieldOrder, groupedFieldNames, meta, annotations, row, vrow, auxRows, crow, cols, vcols, auxCols, activeParam, columnCount);
            }

            foreach (var layout in groupsDef.Groups)
            {
                var layoutFields = fieldOrder
                    .Where(f => layout.Fields.Any(gf => gf == f))
                    .ToList();

                var hasChanceLot = layout.ChanceLot != null;

                if (layoutFields.Count == 0)
                    continue;

                if (CFG.Current.ParamEditor.ParamEditor_Field_List_Field_Layout_Display_Type is FieldLayoutMode.Collapsible)
                {
                    var name = layout.GetName();
                    if (!CFG.Current.ParamEditor.ParamEditor_Field_List_Enable_Field_Layout_Category_Names)
                        name = "";

                    bool open = ImGui.CollapsingHeader(
                        $"{name}##grp_{activeParam}_{layout.Key}",
                        ImGuiTreeNodeFlags.DefaultOpen);

                    if (open && hasChanceLot)
                    {
                        DisplayChance(row, layout);
                    }

                    if (open && BeginGroupTable($"ParamFieldsG_{activeParam}_{layout.Key}", columnCount))
                    {
                        int idx = 0;
                        foreach (var field in layoutFields)
                        {
                            RenderField(meta, annotations, row, vrow, auxRows, crow, cols, vcols, auxCols, field, activeParam, ref idx);
                        }

                        ImGui.EndTable();
                    }
                }
                else if (CFG.Current.ParamEditor.ParamEditor_Field_List_Field_Layout_Display_Type is FieldLayoutMode.Header)
                {
                    if (CFG.Current.ParamEditor.ParamEditor_Field_List_Enable_Field_Layout_Category_Names)
                    {
                        GUI.SimpleHeader($"{layout.GetName()}", "");
                    }

                    if (hasChanceLot)
                    {
                        DisplayChance(row, layout);
                    }

                    if (BeginGroupTable($"ParamFieldsG_{activeParam}_{layout.Key}", columnCount))
                    {
                        int idx = 0;
                        foreach (var field in layoutFields)
                        {
                            RenderField(meta, annotations, row, vrow, auxRows, crow, cols, vcols, auxCols, field, activeParam, ref idx);
                        }

                        ImGui.EndTable();
                    }

                    if (!CFG.Current.ParamEditor.ParamEditor_Field_List_Enable_Field_Layout_Category_Names)
                    {
                        ImGui.Separator();
                    }
                }
                else if (CFG.Current.ParamEditor.ParamEditor_Field_List_Field_Layout_Display_Type is FieldLayoutMode.Separator)
                {
                    if (hasChanceLot)
                    {
                        DisplayChance(row, layout);
                    }

                    if (BeginGroupTable($"ParamFieldsG_{activeParam}_{layout.Key}", columnCount))
                    {
                        int idx = 0;
                        foreach (var field in layoutFields)
                        {
                            RenderField(meta, annotations, row, vrow, auxRows, crow, cols, vcols, auxCols, field, activeParam, ref idx);
                        }

                        ImGui.EndTable();
                    }

                    ImGui.Separator();
                }
            }

            if (CFG.Current.ParamEditor.ParamEditor_Field_List_Unsorted_Field_Placement is FieldLayoutUnsortedPlacement.Bottom)
            {
                DisplayUnsortedFields(fieldOrder, groupedFieldNames, meta, annotations, row, vrow, auxRows, crow, cols, vcols, auxCols, activeParam, columnCount);
            }
        }
    }

    private void DisplayChance(Param.Row row, FieldLayoutEntry layout)
    {
        if (!CFG.Current.ParamEditor.ParamEditor_Field_List_Enable_Field_Layout_Chance_Hints)
            return;

        var chanceLot = layout.ChanceLot;

        float curChance = 0;
        float totalChance = 0;

        foreach (var field in row.Columns)
        {
            var fieldName = field.Def.InternalName;

            if (fieldName == chanceLot.TargetField)
            {
                var val = field.GetValue(row);

                float intVal = 0;
                var success = float.TryParse($"{val}", out intVal);
                if (success)
                {
                    curChance = intVal;
                }
            }

            if (chanceLot.ChanceSet.Contains(fieldName))
            {
                var val = field.GetValue(row);

                float intVal = 0;
                var success = float.TryParse($"{val}", out intVal);
                if (success)
                {
                    totalChance = totalChance + intVal;
                }
            }
        }

        if (Project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S)
        {
            if (row.Def.ParamType == "ITEM_LOT_PARAM2")
            {
                var dropType = row.Columns.FirstOrDefault(e => e.Def.InternalName == "lotDropType");
                var value = $"{dropType.GetValue(row)}";

                // 3 is Confirmed, meaning the lot always occurs.
                if (value == "3")
                {
                    ImGui.AlignTextToFramePadding();
                    ImGui.TextColored(UI.Current.ImGui_AliasName_Text, LOC.Get("PARAM_FieldWindow_LotChance_Always"));
                    return;
                }
            }
        }

        if (curChance == 0)
        {
            ImGui.AlignTextToFramePadding();
            ImGui.TextColored(UI.Current.ImGui_AliasName_Text, LOC.Get("PARAM_FieldWindow_LotChance_Never"));
            return;
        }

        var chance = Math.Round((curChance / totalChance) * 100, 2);

        ImGui.AlignTextToFramePadding();
        ImGui.TextColored(UI.Current.ImGui_AliasName_Text, LOC.Get("PARAM_FieldWindow_LotChance_Percent", chance));
    }

    private void DisplayTotalChance(Param.Row row, FieldLayout layout)
    {
        if (!CFG.Current.ParamEditor.ParamEditor_Field_List_Enable_Field_Layout_Chance_Hints)
            return;

        var chanceLot = layout.TotalChanceLot;

        float totalChance = 0;

        foreach (var field in row.Columns)
        {
            var fieldName = field.Def.InternalName;

            if (chanceLot.ChanceSet.Contains(fieldName))
            {
                var val = field.GetValue(row);

                float intVal = 0;
                var success = float.TryParse($"{val}", out intVal);
                if (success)
                {
                    totalChance = totalChance + intVal;
                }
            }
        }

        if (Project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S)
        {
            if (row.Def.ParamType == "ITEM_LOT_PARAM2")
            {
                var dropType = row.Columns.FirstOrDefault(e => e.Def.InternalName == "lotDropType");
                var value = $"{dropType.GetValue(row)}";

                // 3 is Confirmed, meaning the drop always occurs.
                if (value == "3")
                {
                    ImGui.AlignTextToFramePadding();
                    ImGui.TextColored(UI.Current.ImGui_AliasName_Text, LOC.Get("PARAM_FieldWindow_LotChance_Always"));
                    return;
                }
            }
        }

        if (totalChance == 0)
        {
            ImGui.AlignTextToFramePadding();
            ImGui.TextColored(UI.Current.ImGui_AliasName_Text, LOC.Get("PARAM_FieldWindow_LotChance_Never"));
            return;
        }

        if (totalChance > 100)
            totalChance = 100;

        ImGui.AlignTextToFramePadding();
        ImGui.TextColored(UI.Current.ImGui_AliasName_Text, LOC.Get("PARAM_FieldWindow_LotChance_Percent", totalChance));
    }

    private void RenderField(ParamMeta meta, ParamAnnotationEntry annotations,
        Param.Row row, Param.Row vrow,
        List<(string, Param.Row)> auxRows, Param.Row crow,
        List<(ParamEditorPseudoColumn, Param.Column)> cols,
        List<(ParamEditorPseudoColumn, Param.Column)> vcols,
        List<List<(ParamEditorPseudoColumn, Param.Column)>> auxCols,
        string field, string activeParam, ref int idx)
    {
        if (field.Equals("-"))
        {
            EditorTableUtils.ImguiTableSeparator();
            idx++;
            return;
        }

        var matches = cols?.Where((x, _) => x.Item2 != null && x.Item2.Def.InternalName == field).ToList();
        var vmatches = vcols?.Where((x, _) => x.Item2 != null && x.Item2.Def.InternalName == field).ToList();
        var auxMatches = auxCols?.Select((aux, _) =>
            aux.Where((x, _) => x.Item2 != null && x.Item2.Def.InternalName == field).ToList()).ToList();

        if (matches == null)
            return;

        for (var i = 0; i < matches.Count; i++)
        {
            PropEditorPropCellRow(meta, annotations, row, crow,
                matches[i],
                vrow,
                vmatches.Count > i ? vmatches[i] : (ParamEditorPseudoColumn.None, null),
                auxRows,
                auxMatches.Select((x, _) => x.Count > i ? x[i] : (ParamEditorPseudoColumn.None, null)).ToList(),
                OffsetTextOfColumn(matches[i].Item2),
                ref idx, activeParam, false, 3_000_000);

            idx++;
        }
    }

    private void DisplayUnsortedFields(
        List<string> fieldOrder,
        HashSet<string> groupedFieldNames,
        ParamMeta meta, ParamAnnotationEntry annotations,
        Param.Row row, Param.Row vrow,
        List<(string, Param.Row)> auxRows, Param.Row crow,
        List<(ParamEditorPseudoColumn, Param.Column)> cols,
        List<(ParamEditorPseudoColumn, Param.Column)> vcols,
        List<List<(ParamEditorPseudoColumn, Param.Column)>> auxCols,
        string activeParam, int columnCount)
    {
        var miscFieldOrder = new List<string>();
        bool prevWasMisc = false;

        foreach (var f in fieldOrder)
        {
            var fieldMeta = Project.Handler.ParamData.GetParamFieldMeta(meta, f);

            // Ignore padding fields
            if(fieldMeta != null)
            {
                if (fieldMeta.IsPaddingField)
                    continue;
            }

            if (f.Equals("-"))
            {
                if (prevWasMisc)
                {
                    miscFieldOrder.Add(f);
                }

                prevWasMisc = false;
            }
            else if (!groupedFieldNames.Contains(f))
            {
                miscFieldOrder.Add(f);
                prevWasMisc = true;
            }
            else
            {
                prevWasMisc = false;
            }
        }

        // Trim any trailing separators
        while (miscFieldOrder.Count > 0 && miscFieldOrder[^1].Equals("-"))
        {
            miscFieldOrder.RemoveAt(miscFieldOrder.Count - 1);
        }

        if (miscFieldOrder.Count > 0)
        {
            if (CFG.Current.ParamEditor.ParamEditor_Field_List_Field_Layout_Display_Type is FieldLayoutMode.Collapsible)
            {
                bool open = ImGui.CollapsingHeader(
                    $"Unsorted##grp_{activeParam}_misc",
                    ImGuiTreeNodeFlags.DefaultOpen);

                if (open && BeginGroupTable($"ParamFieldsG_{activeParam}_misc", columnCount))
                {
                    int idx = 0;
                    foreach (var field in miscFieldOrder)
                    {
                        RenderField(meta, annotations, row, vrow, auxRows, crow, cols, vcols, auxCols, field, activeParam, ref idx);
                    }

                    ImGui.EndTable();
                }
            }
            else if (CFG.Current.ParamEditor.ParamEditor_Field_List_Field_Layout_Display_Type is FieldLayoutMode.Header)
            {
                GUI.SimpleHeader($"{LOC.Get("PARAM_FieldWindow_Header_Unsorted")}", "");

                if (BeginGroupTable($"ParamFieldsG_{activeParam}_misc", columnCount))
                {
                    int idx = 0;
                    foreach (var field in miscFieldOrder)
                    {
                        RenderField(meta, annotations, row, vrow, auxRows, crow, cols, vcols, auxCols, field, activeParam, ref idx);
                    }

                    ImGui.EndTable();
                }
            }
            else if (CFG.Current.ParamEditor.ParamEditor_Field_List_Field_Layout_Display_Type is FieldLayoutMode.Separator)
            {
                if (BeginGroupTable($"ParamFieldsG_{activeParam}_misc", columnCount))
                {
                    int idx = 0;
                    foreach (var field in miscFieldOrder)
                    {
                        RenderField(meta, annotations, row, vrow, auxRows, crow, cols, vcols, auxCols, field, activeParam, ref idx);
                    }

                    ImGui.EndTable();
                }

                ImGui.Separator();
            }
        }
    }

    // Many parameter options, which may be simplified.
    private void PropEditorPropInfoRow(Param.Row row,
        ParamMeta meta, ParamAnnotationEntry annotations, Param.Row vrow,
        List<(string, Param.Row)> auxRows, Param.Row crow, PropertyInfo prop, string visualName, ref int imguiId, string activeParam, int displayIndex)
    {
        FieldRow(
            prop.GetValue(row),
            crow != null ? prop.GetValue(crow) : null,
            vrow != null ? prop.GetValue(vrow) : null,
            auxRows.Select((r, i) => r.Item2 != null ? prop.GetValue(r.Item2) : null).ToList(),
            ref imguiId,
            "header",
            visualName,
            null,
            null,
            prop.PropertyType,
            prop,
            null,
            row,
            meta,
            activeParam,
            false,
            null,
            displayIndex);
    }

    private void PropEditorPropCellRow(ParamMeta meta, ParamAnnotationEntry annotations,
        Param.Row row, Param.Row crow,
        (ParamEditorPseudoColumn, Param.Column) col, Param.Row vrow, (ParamEditorPseudoColumn, Param.Column) vcol,
        List<(string, Param.Row)> auxRows, List<(ParamEditorPseudoColumn, Param.Column)> auxCols, string fieldOffset,
        ref int imguiId, string activeParam, bool isPinned, int displayIndex)
    {
        FieldRow(
            row.Get(col),
            crow?.Get(col),
            vcol.IsColumnValid() ? vrow?.Get(vcol) : null,
            auxRows.Select((r, i) => auxCols[i].IsColumnValid() ? r.Item2?.Get(auxCols[i]) : null).ToList(),
            ref imguiId,
            fieldOffset != null ? "0x" + fieldOffset : null, col.Item2.Def.InternalName,
            Editor.Project.Handler.ParamData.GetParamFieldMeta(meta, col.Item2.Def),
            Editor.Project.Handler.ParamData.GetFieldAnnotation(annotations, col.Item2.Def.InternalName),
            col.GetColumnType(),
            typeof(Param.Cell).GetProperty("Value"),
            row[col.Item2],
            row,
            meta,
            activeParam,
            isPinned,
            col.Item2,
            displayIndex);
    }


    private void FieldRow(object oldval, object compareval, object vanillaval,
        List<object> auxVals, ref int imguiId, string fieldOffset, string internalName, ParamFieldMeta cellMeta, ParamAnnotationFieldEntry fieldAnnotation,
        Type propType, PropertyInfo proprow, Param.Cell? nullableCell, Param.Row row, ParamMeta meta, string activeParam,
        bool isPinned, Param.Column col, int displayIndex)
    {
        var metaContext = new FieldMetaContext(ParentView, meta, cellMeta, fieldAnnotation, activeParam, internalName);

        object newval = null;

        if (!CFG.Current.ParamEditor.ParamEditor_Field_List_Display_Padding && metaContext.IsPadding)
        {
            return;
        }

        //------------------------------
        // Name Column
        //------------------------------
        ImGui.PushID(imguiId + displayIndex);

        if (ImGui.TableNextColumn())
        {
            if (metaContext.InjectSeparator)
            {
                ImGui.Separator();
            }

            if(col != null)
            {
                FieldTooltipHelper.IconTooltip(ParentView, metaContext, col.Def);
            }

            // Field selection
            ImGui.Selectable("", false, ImGuiSelectableFlags.AllowOverlap);

            if (col != null)
            {
                FieldTooltipHelper.HoverTooltip(ParentView, metaContext, col.Def);
            }

            if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
            {
                ImGui.OpenPopup("ParamRowNameMenu");
            }

            ImGui.SameLine();

            // Name column
            PropertyRowName(fieldOffset, ref internalName, cellMeta, fieldAnnotation);

            // Cache
            ParentView.FieldDecorators.HandleCache(metaContext, row, oldval);

            // Labels
            ParentView.FieldDecorators.HandleLabels(metaContext, row, oldval);
        }

        //------------------------------
        // Value Column
        //------------------------------
        var diffVanilla = ParamUtils.IsValueDiff(ref oldval, ref vanillaval, propType);
        var diffCompare = ParamUtils.IsValueDiff(ref oldval, ref compareval, propType);

        var diffAuxVanilla =
            auxVals.Select((o, i) => ParamUtils.IsValueDiff(ref o, ref vanillaval, propType)).ToList();

        var diffAuxPrimaryAndVanilla = auxVals.Select((o, i) =>
            ParamUtils.IsValueDiff(ref o, ref oldval, propType) &&
            ParamUtils.IsValueDiff(ref o, ref vanillaval, propType)).ToList();

        var count = diffAuxPrimaryAndVanilla.Where(x => x).Count();

        var conflict = (diffVanilla ? 1 : 0) + diffAuxPrimaryAndVanilla.Where(x => x).Count() > 1;

        var matchDefault = nullableCell?.Def.Default != null && nullableCell.Value.Def.Default.Equals(oldval);

        // Ignore for the Name field as this is almost always true if the user has named rows.
        // Check the property itself: internalName holds the localised label, which is only "Name" in English.
        if (col == null && proprow?.Name == nameof(Param.Row.Name))
            diffVanilla = false;

        if (ImGui.TableNextColumn())
        {
            bool pushedStyle = false;

            if (conflict)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_AuxConflict_Text);
                pushedStyle = true;
            }
            else if (diffVanilla)
            {
                if (CFG.Current.ParamEditor.ParamEditor_Field_List_Display_Modified_Field_Bg)
                {
                    ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ParamDiffBackgroundColor);
                }
                else
                {
                    ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Vanilla_Modified_Text);
                }

                pushedStyle = true;
            }
            else if (metaContext.HasAnyReferenceElements())
            {
                ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_IsRef_Text);
                pushedStyle = true;
            }
            else if (matchDefault)
            {

            }

            if (metaContext.InjectSeparator)
            {
                ImGui.Separator();
            }

            // Property Editor UI
            ParentView.FieldInputHandler.DisplayFieldInput(metaContext, propType, oldval, ref newval, col?.Def.BitSize ?? -1);

            if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
            {
                ImGui.OpenPopup("ParamRowValueMenu");
            }

            // Hints
            ParentView.FieldDecorators.HandleHints(metaContext, row, activeParam, internalName, oldval);

            // Clicks
            ParentView.FieldDecorators.HandleClick(metaContext, row, oldval);

            // The row's ID property (not a column). The row-level link buttons go in its value column, near the top.
            // This used to test imguiId == 1, which was the ID row's index before the info rows moved to a separate
            // ID range; afterwards it only matched by accident (after a hidden padding field or a separator).
            var isRowIdField = col == null && proprow?.Name == nameof(Param.Row.ID);

            // Param Reference Buttons
            if (CFG.Current.ParamEditor.ParamEditor_Field_List_Display_Map_Link)
            {
                // These are placed at the top, in the ID row
                if (isRowIdField)
                {
                    ParamMapReferences.ReturnPointParam(Editor, activeParam, row, internalName);
                    ParamMapReferences.BonfireWarpParam(Editor, activeParam, row, internalName);
                    ParamMapReferences.GameAreaParam(Editor, activeParam, row, internalName);
                    ParamMapReferences.ItemLotParam(Editor, activeParam, row, internalName);
                }
            }

            if (CFG.Current.ParamEditor.ParamEditor_Field_List_Display_Model_Link)
            {
                // These are placed at the top, in the ID row
                if (isRowIdField)
                {
                    ParamMapReferences.AssetGeometryParam(Editor, activeParam, row, internalName);
                    ParamMapReferences.BuddyStoneParam(Editor, activeParam, row, internalName);
                }

                // These are placed in-line with the current field
                ParamMapReferences.GrassTypeParam(Editor, activeParam, row, internalName);
                ParamMapReferences.BulletParam(Editor, activeParam, row, internalName);
            }

            // Color Picker
            FieldColorPicker.ColorPicker(ParentView, activeParam, row, internalName);

            if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
            {
                ImGui.OpenPopup("ParamRowValueMenu");
            }

            if (pushedStyle)
            {
                ImGui.PopStyleColor();
            }
        }

        //------------------------------
        // Vanilla/Aux Columns
        //------------------------------
        if (conflict)
        {
            ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ImGui_Input_Conflict_Background);
        }

        if (CFG.Current.ParamEditor.Param_ShowVanillaColumn && ImGui.TableNextColumn())
        {
            // Read-only tint, unless the conflict background is already showing
            if (!conflict)
            {
                ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ImGui_Input_Vanilla_Background);
            }

            Comparison_ValueColumn(metaContext, activeParam, vanillaval, propType, row, "vanilla", cellMeta, internalName);

            if (!conflict)
            {
                ImGui.PopStyleColor();
            }
        }

        if (CFG.Current.ParamEditor.Param_ShowAuxColumn)
        {
            for (var i = 0; i < auxVals.Count; i++)
            {
                if (ImGui.TableNextColumn())
                {
                    // Read-only tint, unless the conflict background is already showing.
                    // A diff background pushed below sits on top of it.
                    if (!conflict)
                    {
                        ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ImGui_Input_Vanilla_Background);
                    }

                    if (!conflict && diffAuxVanilla[i])
                    {
                        if (CFG.Current.ParamEditor.ParamEditor_Field_List_Display_Modified_Field_Bg)
                        {
                            ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ParamDiffBackgroundColor);
                        }
                        else
                        {
                            ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_PrimaryChanged_Text);
                        }
                    }

                    Comparison_ValueColumn(metaContext, activeParam, auxVals[i], propType, row, i.ToString(), cellMeta, internalName);

                    if (!conflict && diffAuxVanilla[i])
                    {
                        ImGui.PopStyleColor();
                    }

                    if (!conflict)
                    {
                        ImGui.PopStyleColor();
                    }
                }
            }
        }

        if (conflict)
        {
            ImGui.PopStyleColor();
        }

        if (compareval != null && ImGui.TableNextColumn())
        {
            // Read-only tint; the compare diff background sits on top of it
            ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ImGui_Input_Vanilla_Background);

            if (diffCompare)
            {
                ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ParamCompareDiffBackgroundColor);
            }

            Comparison_ValueColumn(metaContext, activeParam, compareval, propType, row, "compRow", cellMeta, internalName);

            if (diffCompare)
            {
                ImGui.PopStyleColor();
            }

            ImGui.PopStyleColor();
        }

        //if (ImGui.BeginPopup("ParamRowCommonMenu"))
        //{
        //    AdditionalElementsForContextMenu(metaContext, row, internalName, oldval, ref newval);

        //    DefaultContextMenu(metaContext, internalName, activeParam,
        //        activeParam != null, isPinned, col, propType, oldval, true);

        //    ImGui.EndPopup();
        //}

        if (ImGui.BeginPopup("ParamRowNameMenu"))
        {
            DefaultContextMenu(metaContext, internalName, activeParam,
                activeParam != null, isPinned, col, propType, oldval, true);

            ImGui.EndPopup();
        }

        if (ImGui.BeginPopup("ParamRowValueMenu"))
        {
            var anyDisplayed = AdditionalElementsForContextMenu(metaContext, row, internalName, oldval, ref newval);

            // Only show default if no additional elements are displayed
            if (!anyDisplayed)
            {
                DefaultContextMenu(metaContext, internalName, activeParam,
                    activeParam != null, isPinned, col, propType, oldval, false);
            }

            ImGui.EndPopup();
        }

        // Context Menu Shortcuts
        if (ParamReferenceHelper.Shortcut(ParentView, metaContext, row, oldval, ref newval))
        {
            ParentView.FieldInputHandler.SetLastPropertyManual(newval);
        }

        var committed = ParentView.FieldInputHandler.UpdateProperty(nullableCell != null ? nullableCell : row, proprow, oldval);

        if (committed)
        {
            Editor.Project.Handler.ParamData.PrimaryBank.RefreshParamRowDiffs(Editor, row, activeParam);
        }

        ImGui.PopID();
        imguiId++;
    }

    private void Comparison_ValueColumn(FieldMetaContext metaContext, string activeParam, object colVal, Type propType, Param.Row row, string imguiSuffix, ParamFieldMeta cellMeta, string internalName)
    {
        if (colVal == null)
        {
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted("");
        }
        else
        {
            string value;

            if (propType == typeof(byte[]))
            {
                value = ParamUtils.Dummy8Write((byte[])colVal);
            }
            else
            {
                value = colVal.ToString();
            }

            ImGui.AlignTextToFramePadding();
            // Fill the cell, so the last column reaches the scrollbar like the primary column does
            ImGui.SetNextItemWidth(-1);
            ImGui.InputText("##colval" + imguiSuffix, ref value, 256, ImGuiInputTextFlags.ReadOnly);

            // Hints
            ParentView.FieldDecorators.HandleHints(metaContext, row, activeParam, internalName, colVal);
        }
    }

    private string OffsetTextOfColumn(Param.Column col)
    {
        if (col == null)
        {
            return null;
        }

        if (col.Def.BitSize == -1)
        {
            return col.GetByteOffset().ToString("x");
        }

        var offS = col.GetBitOffset();

        if (col.Def.BitSize == 1)
        {
            return $"{col.GetByteOffset().ToString("x")} [{offS}]";
        }

        return $"{col.GetByteOffset().ToString("x")} [{offS}-{offS + col.Def.BitSize - 1}]";
    }

    private void PropertyRowName(string fieldOffset, ref string internalName, ParamFieldMeta cellMeta, ParamAnnotationFieldEntry fieldAnnotation)
    {
        var altName = fieldAnnotation?.Name;

        var printedName = internalName;

        if (!string.IsNullOrWhiteSpace(altName))
        {
            switch (CFG.Current.ParamEditor.ParamEditor_FieldNameMode)
            {
                case ParamFieldNameMode.Source:
                    printedName = internalName;
                    break;

                case ParamFieldNameMode.Community:
                    printedName = altName;
                    break;

                case ParamFieldNameMode.Source_Community:
                    printedName = $"{internalName} ({altName})";
                    break;

                case ParamFieldNameMode.Community_Source:
                    printedName = $"{altName} ({internalName})";
                    break;
            }
        }

        if (fieldOffset != null && CFG.Current.ParamEditor.ParamEditor_Field_List_Display_Offsets)
        {
            printedName = $"{fieldOffset} {printedName}";
        }

        // Display coloring if field is not covered by META or Annotations
        if (CFG.Current.Developer.Developer_Enable_Tools)
        {
            if (cellMeta == null && fieldAnnotation == null)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(0.78f, 0.01f, 0.99f, 1));
                ImGui.AlignTextToFramePadding();
                ImGui.TextUnformatted(printedName);
                ImGui.PopStyleColor(1);
            }
            else if(cellMeta == null)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(0.01f, 0.99f, 0.86f, 1));
                ImGui.AlignTextToFramePadding();
                ImGui.TextUnformatted(printedName);
                ImGui.PopStyleColor(1);
            }
            else if(fieldAnnotation == null)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, new Vector4(0.99f, 0.01f, 0.55f, 1));
                ImGui.AlignTextToFramePadding();
                ImGui.TextUnformatted(printedName);
                ImGui.PopStyleColor(1);
            }
            else
            {
                ImGui.AlignTextToFramePadding();
                ImGui.TextUnformatted(printedName);
            }
        }
        else
        {
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted(printedName);
        }
    }

    private void DefaultContextMenu(FieldMetaContext metaContext, string internalName, string activeParam, bool showPinOptions, bool isPinned, Param.Column col, Type propType, dynamic oldval, bool isNameMenu)
    {
        var altName = metaContext.FieldAnnotation?.Name;
    
        // Information
        if (ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_Context_Info_Header")}##infoMenuHeader"))
        {
            var displayAttributes = CFG.Current.ParamEditor.ParamEditor_Field_Context_Display_Field_Attributes;
            var displayDescription = CFG.Current.ParamEditor.ParamEditor_Field_Context_Display_Field_Description;

            // Field Information
            if (col != null)
            {
                if (displayAttributes)
                {
                    ParamFieldUtils.ImGui_DisplayPropertyInfo(propType, internalName, isNameMenu, !isNameMenu, altName,
                        col.Def.ArrayLength,
                        col.Def.BitSize);
                }

                if (isNameMenu && displayDescription)
                {
                    if (metaContext.Description != null)
                    {
                        ImGui.AlignTextToFramePadding();
                        ImGui.TextColored(new Vector4(.4f, .7f, 1f, 1f), $"{metaContext.Description}");
                    }
                    else
                    {
                        ImGui.AlignTextToFramePadding();
                        ImGui.TextColored(new Vector4(1.0f, 1.0f, 1.0f, 0.7f),
                            LOC.Get("PARAM_FieldWindow_Context_No_Desc"));
                    }
                }
            }
            else
            {
                ImGui.AlignTextToFramePadding();
                ImGui.TextColored(new Vector4(1.0f, 0.7f, 0.4f, 1.0f), Utils.ImGuiEscape(internalName, "", true));
            }

            // Copy Field Name
            if (ImGui.MenuItem($"{LOC.Get("PARAM_FieldWindow_Context_Action_Copy_Field_Name")}##copyFieldNameAction"))
            {
                PlatformUtils.Instance.SetClipboardText(internalName);
            }

            ImGui.EndMenu();
        }

        // Search
        if (ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_Context_Search_Header")}##searchMenuHeader"))
        {
            // Add to Search
            if (ImGui.MenuItem($"{LOC.Get("PARAM_FieldWindow_Context_Action_Add_to_Searchbar")}##addToSearchbarAction"))
            {
                if (col != null)
                {
                    EditorCommandQueue.AddCommand($@"param/search/prop {internalName.Replace(" ", "\\s")} ");
                }
                else
                {
                    EditorCommandQueue.AddCommand($@"param/search/{internalName.Replace(" ", "\\s")} ");
                }
            }

            // Search for Non-Default Values
            if (col != null)
            {
                // Search for Non-Default Values
                if (ImGui.MenuItem($"{LOC.Get("PARAM_FieldWindow_Context_Action_Search_NonDefault_Vals")}##searchNonDefaultValuesAction"))
                {
                    EditorCommandQueue.AddCommand($@"param/search/proprange {internalName.Replace(" ", "\\s")} 0.01 {int.MaxValue}");
                }
            }

            ImGui.EndMenu();
        }

        // Value
        if (ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_Context_Value_Header")}##valueMenuHeader"))
        {
            // Reset to vanilla: applies to every selected row that exists in vanilla (the "!added" filter), so the
            // label says how many rows that is
            var vanillaParam = ParentView.GetVanillaBank()?.GetParamFromName(activeParam);
            var resetCount = ParentView.Selection.GetSelectedRows()?
                .Count(r => r != null && vanillaParam?[r.ID] != null) ?? 0;

            if (ImGui.Selectable($"{LOC.Get("PARAM_FieldWindow_Context_Action_Reset_to_Vanilla_Count", resetCount)}##resetToVanillaAction",
                false, resetCount > 0 ? ImGuiSelectableFlags.None : ImGuiSelectableFlags.Disabled))
            {
                ParentView.MassEdit.ApplyMassEdit($"selection && !added: {Regex.Escape(internalName)}: = vanilla;");
            }

            // Value Distribution
            if (ImGui.Selectable($"{LOC.Get("PARAM_FieldWindow_Context_Action_View_Value_Distribution")}##viewValueDistAction"))
            {
                EditorCommandQueue.AddCommand($@"param/menu/distributionPopup/{internalName}");
            }

            ImGui.EndMenu();
        }

        // Mass Edit
        if (ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_Context_MassEdit_Header")}##massEditMenuHeader"))
        {
            // Add to Palette
            if (ImGui.MenuItem($"{LOC.Get("PARAM_FieldWindow_Context_Action_Add_to_Palette")}##addToPaletteAction"))
            {
                ParentView.MassEdit.ConstructCommandFromField(internalName);
            }
            GUI.Tooltip(LOC.Get("PARAM_FieldWindow_Context_Action_Add_to_Palette_TT"));

            // Command Palette
            if (ImGui.Selectable($"{LOC.Get("PARAM_FieldWindow_Context_Action_View_Command_Palette")}##commandPaletteAction"))
            {
                EditorCommandQueue.AddCommand(
                    $@"param/menu/massEditRegex/selection: {Regex.Escape(internalName)}: ");
            }
            GUI.Tooltip(LOC.Get("PARAM_FieldWindow_Context_Action_View_Command_Palette_TT"));

            // Autofill
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_Context_AutoFill_Header")}##autoFillMenuHeader"))
            {
                if (ParentView.MassEdit.AutoFill != null)
                {
                    var res = ParentView.MassEdit.AutoFill.MassEditOpAutoFill();
                    if (res != null)
                    {
                        EditorCommandQueue.AddCommand(
                            $@"param/menu/massEditRegex/selection: {Regex.Escape(internalName)}: " + res);
                    }
                }

                ImGui.EndMenu();
            }
            GUI.Tooltip(LOC.Get("PARAM_FieldWindow_Context_AutoFill_TT"));

            ImGui.EndMenu();
        }

        // Pin Options
        if (showPinOptions)
        {
            // Pinning
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_Context_Pin_Header")}##pinningMenuHeader"))
            {
                // Pin / Unpin
                if (ImGui.MenuItem(isPinned ? LOC.Get("PARAM_FieldWindow_Context_Action_Unpin") : LOC.Get("PARAM_FieldWindow_Context_Action_Pin")))
                {
                    if (!Editor.Project.Descriptor.PinnedFields.ContainsKey(activeParam))
                    {
                        Editor.Project.Descriptor.PinnedFields.Add(activeParam, new List<string>());
                    }

                    List<string> pinned = Editor.Project.Descriptor.PinnedFields[activeParam];

                    if (isPinned)
                    {
                        pinned.Remove(internalName);
                    }
                    else if (!pinned.Contains(internalName))
                    {
                        pinned.Add(internalName);
                    }
                }

                if (isPinned)
                {
                    ParamFieldUtils.PinListReorderOptions(Editor.Project.Descriptor.PinnedFields[activeParam],
                        internalName);
                }

                // Unpin All (this param only)
                if (ImGui.Selectable($"{LOC.Get("PARAM_FieldWindow_Context_Action_Unpin_All")}##unpinAllAction"))
                {
                    if (activeParam != null)
                    {
                        Editor.Project.Descriptor.PinnedFields.Remove(activeParam);
                    }
                }
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_Context_Action_Unpin_All_TT"));

                // Unpin All in All Params (the old Unpin All behaviour)
                if (ImGui.Selectable($"{LOC.Get("PARAM_FieldWindow_Context_Action_Unpin_All_Params")}##unpinAllParamsAction"))
                {
                    Editor.Project.Descriptor.PinnedFields.Clear();
                }
                GUI.Tooltip(LOC.Get("PARAM_FieldWindow_Context_Action_Unpin_All_Params_TT"));

                ImGui.EndMenu();
            }
        }

        // Comparison
        if (ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_Context_Comparison_Header")}##comparisonMenuHeader"))
        {
            if (col != null)
            {
                // Set Compare Field
                if (ImGui.Selectable($"{LOC.Get("PARAM_FieldWindow_Context_Action_Set_Compare_Field")}##setCompareFieldAction"))
                {
                    ParentView.Selection.SetCompareCol(col);
                }
            }

            // Clear Compare Field
            if (ImGui.Selectable($"{LOC.Get("PARAM_FieldWindow_Context_Action_Clear_Compare_Field")}##clearCompareFieldAction"))
            {
                ParentView.Selection.ClearCompareCol();
            }

            ImGui.EndMenu();
        }

        // Name Manipulation
        // Not shown for the Name and ID rows: they're row properties, not columns, so there's no field to target
        if (col != null && ImGui.BeginMenu($"{LOC.Get("PARAM_FieldWindow_Context_Comparison_Name_Manipulation")}##nameManipMenuHeader"))
        {
            // Set Target Field
            if (ImGui.Selectable($"{LOC.Get("PARAM_FieldWindow_Context_Action_Set_Target_Field")}##setTargetFieldAction"))
            {
                ParentView.ToolMenu.RowNameManipulationTool.SetNameManpulationTargetField(col.Def.InternalName);
            }
            GUI.Tooltip(LOC.Get("PARAM_FieldWindow_Context_Action_Set_Target_Field_TT"));

            ImGui.EndMenu();
        }
    }

    private bool AdditionalElementsForContextMenu(FieldMetaContext metaContext, Param.Row row, string internalName,
         dynamic oldval, ref object newval)
    {
        var isDisplayingAdditionalElements = false;

        if (metaContext.HasAnyDisplayedElements())
        {
            if (ParentView.FieldDecorators.HandleContextMenu(metaContext, row, oldval, ref newval))
            {
                ParentView.FieldInputHandler.SetLastPropertyManual(newval);
            }

            isDisplayingAdditionalElements = true;
        }

        if (CFG.Current.ParamEditor.ParamEditor_Field_Context_Display_Reference_Search)
        {
            if (metaContext.DisplayVirtualReference || metaContext.DisplayExternalReference)
            {
                isDisplayingAdditionalElements = true;

                VirtualParamReferenceHelper.ContextMenu(ParentView, metaContext.VirtualReference, oldval, row, internalName);

                ExternalReferenceHelper.ContextMenu(ParentView, metaContext.VirtualReference, oldval, row, internalName, metaContext.ExternalReferences);
            }
        }

        return isDisplayingAdditionalElements;
    }
    /// <summary>
    /// Returns the position of <paramref name="row"/> among all rows in <paramref name="param"/>
    /// that share the same ID. Returns 0 if the param is null or the row is not found.
    /// </summary>
    private static int GetDuplicateIndex(Param param, Param.Row row)
    {
        if (param == null || row == null)
            return 0;

        int index = 0;
        foreach (var r in param.Rows)
        {
            if (r == row)
                return index;
            if (r.ID == row.ID)
                index++;
        }

        return 0;
    }

    /// <summary>
    /// Returns the row at position <paramref name="duplicateIndex"/> among all rows in
    /// <paramref name="param"/> that have the given <paramref name="id"/>.
    /// Falls back to the first match if the index is out of range, and returns null if
    /// no match exists at all.
    /// </summary>
    private static Param.Row GetRowAtDuplicateIndex(Param param, int id, int duplicateIndex)
    {
        if (param == null)
            return null;

        int count = 0;
        foreach (var row in param.Rows)
        {
            if (row.ID == id)
            {
                if (count == duplicateIndex)
                    return row;
                count++;
            }
        }

        return null;
    }
}
