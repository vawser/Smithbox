using Andre.Formats;
using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.ParamEditor;

/// <summary>
/// The Structured tab of the Param Editor's mass edit: find rows, then edit or delete all of them at once, without
/// writing a script. The Find tab narrows down the rows; the Edit tab works out what each of them will become, shows
/// it, and applies it as one undoable step. Laid out like the Map Editor's mass edit.
/// </summary>
public partial class ParamStructuredMassEdit
{
    private readonly MassEdit Parent;
    private readonly ParamStructuredMassEditPlanner Planner;

    private ParamEditorView View => Parent.CurrentView;

    /// <summary>
    /// A condition as it is being edited. It is copied into a <see cref="ParamMassEditCondition"/> on Find.
    /// </summary>
    private class ConditionInput
    {
        public string Field = "";
        public ParamMassEditComparison Comparison = ParamMassEditComparison.Equals;
        public string Value = "";
        public string Value2 = "";
        public string FieldFilter = "";

        public ParamMassEditCondition ToCondition() => new(Field.Trim(), Comparison, Value.Trim(), Value2.Trim());
    }

    private ParamMassEditScope Scope = ParamMassEditScope.ActiveParam;

    private HashSet<string> ChosenParams = new();
    private string ParamPickerFilter = "";

    private string IDText = "";
    private string NameText = "";
    private bool ExactName = false;
    private bool ModifiedOnly = false;
    private List<ConditionInput> Conditions = new();

    // Raised by every change to the inputs, so the matches can tell they no longer show what the inputs ask for
    private int InputsVersion;
    private int FoundVersion = -1;

    // What the scope pointed to, and the editor's history, when Find was pressed
    private string FoundActiveParam;
    private Param.Row[] FoundSelection;
    private int FoundDataVersion;

    private List<ParamMassEditMatch> Results;
    private int ResultParamCount;
    private string FindProblem;

    private string ResultFilter = "";
    private bool ExactResultFilter = false;

    // Toggled by the eye on the list's header
    private bool ShowMatchesList = true;

    private List<int> FilteredResults;
    private List<ParamMassEditMatch> FilteredResultsFor;
    private string CachedResultFilter = "";
    private bool CachedExactResultFilter = false;

    // The fields of the params in the scope, for the conditions
    private List<ParamMassEditFieldInfo> ScopeFields;
    private string ScopeFieldsKey;
    private int ScopeParamCount;

    public ParamStructuredMassEdit(MassEdit parent)
    {
        Parent = parent;
        Planner = new ParamStructuredMassEditPlanner(parent.CurrentView);
    }

    public void Display()
    {
        GUI.WrappedText(LOC.Get("PARAM_StructuredMassEdit_Hint"));

        if (ImGui.BeginTabBar("##paramStructuredMassEditTabs"))
        {
            // Find
            if (ImGui.BeginTabItem($"{LOC.Get("PARAM_StructuredMassEdit_Tab_Find")}##paramStructuredMassEditTabFind"))
            {
                DisplayScope();
                DisplayFilter();

                if (DisplayActions())
                {
                    Find();
                }

                DisplayResults();

                ImGui.EndTabItem();
            }
            GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Tab_Find_TT"));

            // Edit
            if (ImGui.BeginTabItem($"{LOC.Get("PARAM_StructuredMassEdit_Tab_Edit")}##paramStructuredMassEditTabEdit"))
            {
                DisplayEdit();

                ImGui.EndTabItem();
            }
            GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Tab_Edit_TT"));

            ImGui.EndTabBar();
        }

        DisplayPopups();
    }

    private void Changed()
    {
        InputsVersion++;
    }

    private ParamBank Bank => View.GetPrimaryBank();

    private int DataVersion => View.Editor.ActionManager.Version;

    private string GetActiveParam()
    {
        var active = View.Selection.GetActiveParam();

        return active != null && Bank.Params.ContainsKey(active) ? active : null;
    }

    private List<Param.Row> GetSelectedRows()
    {
        var active = GetActiveParam();

        if (active == null)
            return new();

        var param = Bank.Params[active];

        return View.Selection.GetSelectedRows().Where(r => r != null && r.GetParentParam() == param).ToList();
    }

    #region Scope
    private void DisplayScope()
    {
        // Scope
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_StructuredMassEdit_Scope_Header"),
            LOC.Get("PARAM_StructuredMassEdit_Scope_Header_TT"));

        ImGui.SetNextItemWidth(-1);

        if (ImGui.BeginCombo("##paramStructuredMassEditScope", GetScopeName(Scope)))
        {
            foreach (var scope in Enum.GetValues<ParamMassEditScope>())
            {
                if (ImGui.Selectable($"{GetScopeName(scope)}##paramStructuredMassEditScope{scope}", Scope == scope))
                {
                    Scope = scope;
                    Changed();
                }

                GUI.Tooltip(GetScopeTooltip(scope));
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(GetScopeTooltip(Scope));

        if (Scope is ParamMassEditScope.ChosenParams)
        {
            DisplayParamPicker();
        }

        var unavailable = GetScopeUnavailableReason();

        if (unavailable != null)
        {
            GUI.WrappedText(unavailable);
        }
        else if (Scope is ParamMassEditScope.SelectedRows or ParamMassEditScope.ActiveParam)
        {
            GUI.WrappedText(LOC.Get("PARAM_StructuredMassEdit_Scope_Active", GetActiveParam()));
        }
    }

    /// <summary>
    /// A list of the params to tick, with a filter
    /// </summary>
    private void DisplayParamPicker()
    {
        var preview = ChosenParams.Count switch
        {
            0 => LOC.Get("PARAM_StructuredMassEdit_Params_None"),
            1 => ChosenParams.First(),
            _ => LOC.Get("PARAM_StructuredMassEdit_Params_Count", ChosenParams.Count)
        };

        ImGui.SetNextItemWidth(-1);

        if (ImGui.BeginCombo("##paramStructuredMassEditParams", preview, ImGuiComboFlags.HeightLarge))
        {
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##paramStructuredMassEditParamFilter",
                LOC.Get("PARAM_StructuredMassEdit_Params_Filter_Hint"), ref ParamPickerFilter, 255);

            if (ImGui.IsWindowAppearing())
            {
                ImGui.SetKeyboardFocusHere(-1);
            }

            if (ChosenParams.Count > 0 && ImGui.Selectable($"{LOC.Get("PARAM_StructuredMassEdit_Params_Clear")}##paramStructuredMassEditParamsClear",
                false, ImGuiSelectableFlags.NoAutoClosePopups))
            {
                ChosenParams.Clear();
                Changed();
            }

            ImGui.Separator();

            var keys = Bank.Params.Keys
                .Where(k => EditorFilters.IsMatch(ParamPickerFilter, k, false))
                .OrderBy(k => k)
                .ToList();

            var clipper = new ImGuiListClipper();
            clipper.Begin(keys.Count);

            while (clipper.Step())
            {
                for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                {
                    var key = keys[i];
                    var chosen = ChosenParams.Contains(key);

                    if (ImGui.Checkbox($"{key}##paramStructuredMassEditParam{key}", ref chosen))
                    {
                        if (chosen)
                            ChosenParams.Add(key);
                        else
                            ChosenParams.Remove(key);

                        Changed();
                    }
                }
            }

            clipper.End();

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Params_TT"));
    }

    /// <summary>
    /// The scope needs the editor to point at what it covers. Gives the reason it can't be used, or null.
    /// </summary>
    private string GetScopeUnavailableReason() => Scope switch
    {
        ParamMassEditScope.SelectedRows when GetActiveParam() == null => LOC.Get("PARAM_StructuredMassEdit_Scope_No_Param"),
        ParamMassEditScope.SelectedRows when GetSelectedRows().Count == 0 => LOC.Get("PARAM_StructuredMassEdit_Scope_No_Rows"),
        ParamMassEditScope.ActiveParam when GetActiveParam() == null => LOC.Get("PARAM_StructuredMassEdit_Scope_No_Param"),
        ParamMassEditScope.ChosenParams when !ChosenParams.Any(Bank.Params.ContainsKey) => LOC.Get("PARAM_StructuredMassEdit_Scope_No_Chosen"),
        _ => null
    };

    /// <summary>
    /// The keys of the params the scope covers
    /// </summary>
    private List<string> GetScopeParamKeys() => Scope switch
    {
        ParamMassEditScope.SelectedRows or ParamMassEditScope.ActiveParam =>
            GetActiveParam() is { } active ? [active] : [],
        ParamMassEditScope.ChosenParams => ChosenParams.Where(Bank.Params.ContainsKey).OrderBy(k => k).ToList(),
        _ => Bank.Params.Keys.OrderBy(k => k).ToList()
    };

    private static string GetScopeName(ParamMassEditScope scope) => scope switch
    {
        ParamMassEditScope.SelectedRows => LOC.Get("PARAM_StructuredMassEdit_Scope_Selected_Rows"),
        ParamMassEditScope.ActiveParam => LOC.Get("PARAM_StructuredMassEdit_Scope_Active_Param"),
        ParamMassEditScope.ChosenParams => LOC.Get("PARAM_StructuredMassEdit_Scope_Chosen_Params"),
        ParamMassEditScope.AllParams => LOC.Get("PARAM_StructuredMassEdit_Scope_All_Params"),
        _ => $"{scope}"
    };

    private static string GetScopeTooltip(ParamMassEditScope scope) => scope switch
    {
        ParamMassEditScope.SelectedRows => LOC.Get("PARAM_StructuredMassEdit_Scope_Selected_Rows_TT"),
        ParamMassEditScope.ActiveParam => LOC.Get("PARAM_StructuredMassEdit_Scope_Active_Param_TT"),
        ParamMassEditScope.ChosenParams => LOC.Get("PARAM_StructuredMassEdit_Scope_Chosen_Params_TT"),
        ParamMassEditScope.AllParams => LOC.Get("PARAM_StructuredMassEdit_Scope_All_Params_TT"),
        _ => ""
    };
    #endregion

    #region Filter
    private void DisplayFilter()
    {
        TextInput("PARAM_StructuredMassEdit_IDs", "##paramStructuredMassEditIDs", ref IDText);
        TextInput("PARAM_StructuredMassEdit_Name", "##paramStructuredMassEditName", ref NameText);

        DisplayConditions();

        // Options
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_StructuredMassEdit_Options_Header"),
            LOC.Get("PARAM_StructuredMassEdit_Options_Header_TT"));

        if (ImGui.Checkbox($"{LOC.Get("PARAM_StructuredMassEdit_Exact_Name")}##paramStructuredMassEditExactName", ref ExactName))
        {
            Changed();
        }
        GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Exact_Name_TT"));

        if (ImGui.Checkbox($"{LOC.Get("PARAM_StructuredMassEdit_Modified_Only")}##paramStructuredMassEditModifiedOnly", ref ModifiedOnly))
        {
            Changed();
        }
        GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Modified_Only_TT"));
    }

    /// <summary>
    /// A filter's text. Typing only marks the matches as out of date, so it is read as it changes.
    /// </summary>
    private void TextInput(string nameKey, string id, ref string text)
    {
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get(nameKey),
            LOC.Get($"{nameKey}_TT"));

        ImGui.SetNextItemWidth(-1);

        if (ImGui.InputTextWithHint(id, LOC.Get($"{nameKey}_Hint"), ref text, 255))
        {
            Changed();
        }
        GUI.Tooltip(LOC.Get($"{nameKey}_TT"));
    }

    /// <summary>
    /// The fields of the params in the scope, worked out again when the scope changes
    /// </summary>
    private List<ParamMassEditFieldInfo> GetScopeFields()
    {
        var keys = GetScopeParamKeys();
        var key = string.Join("|", keys);

        if (ScopeFields != null && ScopeFieldsKey == key)
            return ScopeFields;

        ScopeFields = Planner.GetFields(keys.Select(k => Bank.Params[k]));
        ScopeFieldsKey = key;
        ScopeParamCount = keys.Count;

        return ScopeFields;
    }

    /// <summary>
    /// The rows of conditions on the fields: [field] [-], then [comparison] [value], all of which must match
    /// </summary>
    private void DisplayConditions()
    {
        // Conditions
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_StructuredMassEdit_Conditions_Header"),
            LOC.Get("PARAM_StructuredMassEdit_Conditions_Header_TT"));

        ConditionInput removed = null;

        var spacing = ImGui.GetStyle().ItemSpacing.X;
        var removeWidth = DPI.IconButtonSize.X + spacing;

        List<ParamMassEditFieldInfo> fields = Conditions.Count > 0 ? GetScopeFields() : null;

        for (int i = 0; i < Conditions.Count; i++)
        {
            var condition = Conditions[i];

            if (i > 0)
            {
                ImGui.Separator();
            }

            // Field
            if (DisplayFieldCombo($"paramStructuredMassEditConditionField{i}", ref condition.Field, ref condition.FieldFilter,
                fields, ScopeParamCount, -removeWidth, true, LOC.Get("PARAM_StructuredMassEdit_Condition_Field_TT")))
            {
                Changed();
            }

            ImGui.SameLine();

            if (ImGui.Button($"{Icons.Minus}##paramStructuredMassEditConditionRemove{i}", DPI.IconButtonSize))
            {
                removed = condition;
            }
            GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Condition_Remove_TT"));

            // Comparison
            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X * 0.3f);

            if (ImGui.BeginCombo($"##paramStructuredMassEditConditionComparison{i}", GetComparisonName(condition.Comparison)))
            {
                foreach (var comparison in Enum.GetValues<ParamMassEditComparison>())
                {
                    if (ImGui.Selectable($"{GetComparisonName(comparison)}##paramStructuredMassEditConditionComparison{i}_{comparison}",
                        condition.Comparison == comparison))
                    {
                        condition.Comparison = comparison;
                        Changed();
                    }
                    GUI.Tooltip(GetComparisonTooltip(comparison));
                }

                ImGui.EndCombo();
            }
            GUI.Tooltip(GetComparisonTooltip(condition.Comparison));

            ImGui.SameLine();

            // Value
            if (condition.Comparison is ParamMassEditComparison.Between)
            {
                var width = (ImGui.GetContentRegionAvail().X - spacing) / 2;

                ImGui.SetNextItemWidth(width);

                if (ImGui.InputTextWithHint($"##paramStructuredMassEditConditionValue{i}",
                    LOC.Get("PARAM_StructuredMassEdit_Value_Low_Hint"), ref condition.Value, 255))
                {
                    Changed();
                }
                GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Value_Between_TT"));

                ImGui.SameLine();
                ImGui.SetNextItemWidth(-1);

                if (ImGui.InputTextWithHint($"##paramStructuredMassEditConditionValue2{i}",
                    LOC.Get("PARAM_StructuredMassEdit_Value_High_Hint"), ref condition.Value2, 255))
                {
                    Changed();
                }
                GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Value_Between_TT"));
            }
            else
            {
                ImGui.SetNextItemWidth(-1);

                if (ImGui.InputTextWithHint($"##paramStructuredMassEditConditionValue{i}",
                    LOC.Get("PARAM_StructuredMassEdit_Condition_Value_Hint"), ref condition.Value, 255))
                {
                    Changed();
                }
                GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Condition_Value_TT"));
            }
        }

        if (removed != null)
        {
            Conditions.Remove(removed);
            Changed();
        }

        GUI.MultiButtonInput("paramStructuredMassEditConditionActions",
            "paramStructuredMassEditConditionAdd",
            LOC.Get("PARAM_StructuredMassEdit_Condition_Add"),
            LOC.Get("PARAM_StructuredMassEdit_Condition_Add_TT"),
            () =>
            {
                Conditions.Add(new());
                Changed();
            });
    }

    private static string GetComparisonName(ParamMassEditComparison comparison) => comparison switch
    {
        ParamMassEditComparison.Equals => LOC.Get("PARAM_StructuredMassEdit_Comparison_Equals"),
        ParamMassEditComparison.NotEquals => LOC.Get("PARAM_StructuredMassEdit_Comparison_Not_Equals"),
        ParamMassEditComparison.Contains => LOC.Get("PARAM_StructuredMassEdit_Comparison_Contains"),
        ParamMassEditComparison.AtLeast => LOC.Get("PARAM_StructuredMassEdit_Comparison_At_Least"),
        ParamMassEditComparison.AtMost => LOC.Get("PARAM_StructuredMassEdit_Comparison_At_Most"),
        ParamMassEditComparison.Between => LOC.Get("PARAM_StructuredMassEdit_Comparison_Between"),
        _ => $"{comparison}"
    };

    private static string GetComparisonTooltip(ParamMassEditComparison comparison) => comparison switch
    {
        ParamMassEditComparison.Equals => LOC.Get("PARAM_StructuredMassEdit_Comparison_Equals_TT"),
        ParamMassEditComparison.NotEquals => LOC.Get("PARAM_StructuredMassEdit_Comparison_Not_Equals_TT"),
        ParamMassEditComparison.Contains => LOC.Get("PARAM_StructuredMassEdit_Comparison_Contains_TT"),
        ParamMassEditComparison.AtLeast => LOC.Get("PARAM_StructuredMassEdit_Comparison_At_Least_TT"),
        ParamMassEditComparison.AtMost => LOC.Get("PARAM_StructuredMassEdit_Comparison_At_Most_TT"),
        ParamMassEditComparison.Between => LOC.Get("PARAM_StructuredMassEdit_Comparison_Between_TT"),
        _ => ""
    };
    #endregion

    #region Field Combo
    /// <summary>
    /// A field list with a filter. Fields of a type no step can change are listed but can't be picked, unless
    /// allowUnsupported is set (a condition can still compare them as text). Returns true when a field is picked.
    /// </summary>
    private bool DisplayFieldCombo(string id, ref string field, ref string filter, List<ParamMassEditFieldInfo> fields,
        int total, float width, bool allowUnsupported, string tooltip)
    {
        var changed = false;
        var current = field;

        var currentInfo = string.IsNullOrEmpty(current) ? null : fields?.FirstOrDefault(f => f.Field == current);

        var preview = currentInfo != null
            ? GetFieldLabel(currentInfo, total)
            : string.IsNullOrEmpty(current) ? LOC.Get("PARAM_StructuredMassEdit_Pick_Field") : current;

        ImGui.SetNextItemWidth(width);

        if (ImGui.BeginCombo($"##{id}", preview, ImGuiComboFlags.HeightLarge))
        {
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint($"##{id}Filter", LOC.Get("PARAM_StructuredMassEdit_Field_Filter_Hint"), ref filter, 255);

            if (ImGui.IsWindowAppearing())
            {
                ImGui.SetKeyboardFocusHere(-1);
            }

            var shown = new List<ParamMassEditFieldInfo>();

            if (fields != null)
            {
                foreach (var info in fields)
                {
                    if (EditorFilters.IsMatch(filter, info.Field, false, info.DisplayName))
                    {
                        shown.Add(info);
                    }
                }
            }

            var clipper = new ImGuiListClipper();
            clipper.Begin(shown.Count);

            while (clipper.Step())
            {
                for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                {
                    var info = shown[i];

                    var enabled = allowUnsupported || info.Kind is not ParamMassEditFieldKind.Unsupported;

                    if (!enabled)
                        ImGui.BeginDisabled();

                    if (ImGui.Selectable($"{GetFieldLabel(info, total)}##{id}_{info.Field}", current == info.Field))
                    {
                        if (current != info.Field)
                        {
                            field = info.Field;
                            changed = true;
                        }
                    }
                    GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Field_Type_TT", info.ValueType?.Name ?? "?"));

                    if (!enabled)
                        ImGui.EndDisabled();
                }
            }

            clipper.End();

            ImGui.EndCombo();
        }
        GUI.Tooltip(tooltip);

        return changed;
    }

    /// <summary>
    /// A field as the lists show it: its internal name, its display name, and how many have it when not all do
    /// </summary>
    private static string GetFieldLabel(ParamMassEditFieldInfo field, int total)
    {
        var label = field.DisplayName != field.Field
            ? $"{field.Field}  ({field.DisplayName})"
            : field.Field;

        if (field.Count < total)
        {
            label = $"{label}  {LOC.Get("PARAM_StructuredMassEdit_Field_Count", field.Count, total)}";
        }

        return label;
    }
    #endregion

    #region Find
    private bool DisplayActions()
    {
        var find = false;
        var canFind = GetScopeUnavailableReason() == null;

        // Actions
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_StructuredMassEdit_Actions_Header"),
            LOC.Get("PARAM_StructuredMassEdit_Actions_Header_TT"));

        GUI.ConditionalMultiButtonInput("paramStructuredMassEditActions",
            "paramStructuredMassEditFind",
            LOC.Get("PARAM_StructuredMassEdit_Find"),
            LOC.Get("PARAM_StructuredMassEdit_Find_TT"),
            () => find = true,
            canFind,

            "paramStructuredMassEditClear",
            LOC.Get("PARAM_StructuredMassEdit_Clear"),
            LOC.Get("PARAM_StructuredMassEdit_Clear_TT"),
            ClearInputs,
            true);

        if (FindProblem != null)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, FindProblem);
        }

        return find && canFind;
    }

    private void ClearInputs()
    {
        IDText = "";
        NameText = "";
        ExactName = false;
        ModifiedOnly = false;
        Conditions = new();

        Changed();
        ClearResults();
    }

    private void ClearResults()
    {
        Results = null;
        ResultParamCount = 0;
        FoundVersion = -1;
        FindProblem = null;
        FilteredResults = null;

        ClearPlan();
    }

    private void Find()
    {
        ClearResults();

        var filter = new ParamMassEditFilter
        {
            IDs = IDText.Trim(),
            Name = NameText,
            ExactName = ExactName,
            ModifiedOnly = ModifiedOnly,
            Conditions = Conditions.Select(e => e.ToCondition()).Where(e => !e.IsEmpty).ToList()
        };

        var problem = ParamStructuredMassEditPlanner.GetFilterProblem(filter);

        if (problem != null)
        {
            FindProblem = problem;
            return;
        }

        var selection = GetSelectedRows();

        HashSet<Param.Row> limit = Scope is ParamMassEditScope.SelectedRows
            ? new HashSet<Param.Row>(selection, ReferenceEqualityComparer.Instance)
            : null;

        try
        {
            Results = Planner.Find(Bank, GetScopeParamKeys(), limit, filter);
        }
        catch (Exception e)
        {
            Results = null;
            FindProblem = LOC.Get("PARAM_StructuredMassEdit_Problem_Find", e.Message);
            Smithbox.LogError(this, FindProblem, e);
            return;
        }

        ResultParamCount = Results.Select(r => r.ParamKey).Distinct().Count();

        FoundVersion = InputsVersion;
        FoundActiveParam = GetActiveParam();
        FoundSelection = selection.ToArray();
        FoundDataVersion = DataVersion;
    }

    /// <summary>
    /// Whether the matches no longer show what the inputs ask for: the inputs have changed, the params have been
    /// edited since, or the active param or selection that the scope covers has changed
    /// </summary>
    private bool IsStale()
    {
        if (FoundVersion != InputsVersion || FoundDataVersion != DataVersion)
            return true;

        return Scope switch
        {
            ParamMassEditScope.SelectedRows => GetActiveParam() != FoundActiveParam ||
                !GetSelectedRows().SequenceEqual(FoundSelection),
            ParamMassEditScope.ActiveParam => GetActiveParam() != FoundActiveParam,
            _ => false
        };
    }
    #endregion

    #region Results
    /// <summary>
    /// How many rows match, and in how many params
    /// </summary>
    private string GetMatchCountText()
    {
        return LOC.Get("PARAM_StructuredMassEdit_Matches", Results.Count, ResultParamCount);
    }

    private void DisplayResults()
    {
        if (Results == null)
            return;

        // Matches
        GUI.Spacer();
        GUI.ConditionalHeader(
            LOC.Get("PARAM_StructuredMassEdit_Matches_Header"),
            LOC.Get("PARAM_StructuredMassEdit_Matches_Header_TT"),
            ref ShowMatchesList);

        var countText = GetMatchCountText();

        var filtered = GetFilteredResults();

        if (filtered.Count != Results.Count)
        {
            countText = $"{countText} {LOC.Get("PARAM_StructuredMassEdit_Matches_Filtered", filtered.Count)}";
        }

        GUI.WrappedText(countText);

        if (IsStale())
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("PARAM_StructuredMassEdit_Matches_Stale"));
        }

        // The counts stay on show when the list is hidden
        if (Results.Count == 0 || !ShowMatchesList)
            return;

        EditorFilters.DisplayFramedListFilter("paramStructuredMassEditResultFilter", ref ResultFilter, ref ExactResultFilter);

        DisplayRowList("paramStructuredMassEditResults", filtered.Count, i => Results[filtered[i]], i => Results[filtered[i]].Label);
    }

    /// <summary>
    /// A list of rows that fills the rest of the tab, each jumping to its row when clicked
    /// </summary>
    private void DisplayRowList(string id, int count, Func<int, ParamMassEditMatch> matchAt, Func<int, string> labelAt)
    {
        ImGui.BeginChild($"##{id}", new Vector2(0, 0), ImGuiChildFlags.Borders);

        var selected = new HashSet<Param.Row>(View.Selection.GetSelectedRows().Where(r => r != null),
            ReferenceEqualityComparer.Instance);

        var clipper = new ImGuiListClipper();
        clipper.Begin(count);

        ParamMassEditMatch jumpTarget = null;

        while (clipper.Step())
        {
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var match = matchAt(i);

                if (ImGui.Button($"{Icons.LocationArrow}##{id}Jump{i}"))
                {
                    jumpTarget = match;
                }
                GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Jump_TT"));

                ImGui.SameLine();

                if (ImGui.Selectable($"{labelAt(i)}##{id}{i}", selected.Contains(match.Row)))
                {
                    jumpTarget = match;
                }
            }
        }

        clipper.End();

        ImGui.EndChild();

        if (jumpTarget != null)
        {
            Jump(jumpTarget);
        }
    }

    /// <summary>
    /// Shows the row in this view's param and row lists
    /// </summary>
    private void Jump(ParamMassEditMatch match)
    {
        var viewIndex = View.ViewIndex;

        EditorCommandQueue.AddCommand($@"param/select/{viewIndex}/{match.ParamKey}/{match.Row.ID}");
    }

    /// <summary>
    /// The positions of the results that match the list filter, made again when the filter or results change
    /// </summary>
    private List<int> GetFilteredResults()
    {
        if (FilteredResults != null && FilteredResultsFor == Results &&
            CachedResultFilter == ResultFilter && CachedExactResultFilter == ExactResultFilter)
        {
            return FilteredResults;
        }

        var filtered = new List<int>();

        for (int i = 0; i < Results.Count; i++)
        {
            if (EditorFilters.IsMatch(ResultFilter, Results[i].Label, ExactResultFilter))
            {
                filtered.Add(i);
            }
        }

        FilteredResults = filtered;
        FilteredResultsFor = Results;
        CachedResultFilter = ResultFilter;
        CachedExactResultFilter = ExactResultFilter;

        return filtered;
    }
    #endregion
}
