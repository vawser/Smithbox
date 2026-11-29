using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Editors.MapEditor;
using System.Numerics;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// The Edit tab of the mass edit: works out what the steps do to each match first and shows it, then applies it
/// as one undo step. The steps and their operators are the Map Editor mass edit's.
/// </summary>
public partial class HavokMassEditTool
{
    /// <summary>
    /// A step as it is being edited, copied into a <see cref="MsbMassEditStep"/> when the plan is made
    /// </summary>
    private class StepInput
    {
        public string Field = null;
        public MsbMassEditOperator Operator = MsbMassEditOperator.Set;
        public string Value = "";
        public string Value2 = "";
        public string FieldFilter = "";

        public MsbMassEditStep ToStep() => new(Field, Operator, Value.Trim(), Value2);
    }

    private List<StepInput> Steps = [new()];
    private int StepsVersion;

    private HavokMassEditPlan Plan;
    private int PlanStepsVersion = -1;
    private List<HavokAssignMatch> PlanFor;

    // The fields of the matches, worked out once the matches are in
    private List<HavokMassEditFieldInfo> FieldInfos;
    private Dictionary<string, HavokMassEditFieldInfo> FieldInfosByPath;
    private List<HavokAssignMatch> FieldInfosFor;

    // The label of each change, made the first time it is drawn or filtered
    private string[] ChangeLabels;

    // Toggled by the eye on the list's header
    private bool ShowChangesList = true;

    private string ChangeFilter = "";
    private bool ExactChangeFilter = false;
    private List<int> FilteredChanges;
    private object FilteredChangesFor;
    private string CachedChangeFilter = "";
    private bool CachedExactChangeFilter = false;

    // Set once something has been applied, so it can't be applied a second time on top of itself
    private HavokMassEditPlanner.ApplyResult AppliedResult;

    // Skipped objects are only listed up to this many under each reason
    private const int MaxSkipsShown = 200;

    private void StepsChanged() => StepsVersion++;

    private void ClearPlan()
    {
        Plan = null;
        PlanFor = null;
        PlanStepsVersion = -1;
        FieldInfos = null;
        FieldInfosByPath = null;
        FieldInfosFor = null;
        ChangeLabels = null;
        FilteredChanges = null;
        AppliedResult = null;
    }

    private void DisplayEdit()
    {
        if (Matches == null)
        {
            GUI.WrappedText(LOC.Get("HAVOK_MassEdit_Edit_No_Matches"));
            return;
        }

        // What the edit works on, as the matches are in the other tab
        GUI.WrappedText(GetMatchCountText());

        if (Matches.Count == 0)
            return;

        // Steps
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_MassEdit_Steps_Header"), LOC.Get("HAVOK_MassEdit_Steps_Header_TT"));

        DisplaySteps();

        // A plan of objects that may have changed would show values that aren't there
        if (!IsDataStale())
            UpdatePlan();

        DisplayChanges();
    }

    #region Steps
    /// <summary>
    /// The fields of the matches, worked out again when the matches change
    /// </summary>
    private List<HavokMassEditFieldInfo> GetFieldInfos()
    {
        if (FieldInfos != null && FieldInfosFor == Matches)
            return FieldInfos;

        FieldInfos = HavokMassEditPlanner.GetFieldInfos(Matches, Fields);
        FieldInfosByPath = FieldInfos.ToDictionary(e => e.Path);
        FieldInfosFor = Matches;

        return FieldInfos;
    }

    /// <summary>
    /// The rows of steps: [field] [-], then [operator] [value]
    /// </summary>
    private void DisplaySteps()
    {
        var fields = GetFieldInfos();

        StepInput removed = null;

        for (var i = 0; i < Steps.Count; i++)
        {
            var step = Steps[i];

            if (i > 0)
                ImGui.Separator();

            DisplayStepField(step, i, fields);

            ImGui.SameLine();

            if (ImGui.Button($"{Icons.Minus}##havokMassEditStepRemove{i}", DPI.IconButtonSize))
                removed = step;
            GUI.Tooltip(LOC.Get("HAVOK_MassEdit_Step_Remove_TT"));

            if (step.Field != null)
                DisplayStepOperator(step, i);
        }

        if (removed != null)
        {
            Steps.Remove(removed);
            StepsChanged();
        }

        GUI.MultiButtonInput("havokMassEditStepActions",
            "havokMassEditStepAdd", LOC.Get("HAVOK_MassEdit_Step_Add"), LOC.Get("HAVOK_MassEdit_Step_Add_TT"),
            () =>
            {
                Steps.Add(new());
                StepsChanged();
            });
    }

    private void DisplayStepField(StepInput step, int index, List<HavokMassEditFieldInfo> fields)
    {
        var removeWidth = DPI.IconButtonSize.X + ImGui.GetStyle().ItemSpacing.X;

        ImGui.SetNextItemWidth(-removeWidth);

        var preview = step.Field != null && FieldInfosByPath.TryGetValue(step.Field, out var current)
            ? GetFieldLabel(current)
            : step.Field ?? LOC.Get("HAVOK_MassEdit_Step_Pick_Field");

        if (ImGui.BeginCombo($"##havokMassEditStepField{index}", preview, ImGuiComboFlags.HeightLarge))
        {
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint($"##havokMassEditStepFieldFilter{index}", LOC.Get("HAVOK_MassEdit_Step_Field_Filter_Hint"),
                ref step.FieldFilter, 255);

            if (ImGui.IsWindowAppearing())
                ImGui.SetKeyboardFocusHere(-1);

            for (var f = 0; f < fields.Count; f++)
            {
                var field = fields[f];

                if (!EditorFilters.IsMatch(step.FieldFilter, field.Path, false))
                    continue;

                // A field of a type no step can change is listed, but can't be picked
                var supported = field.Kind is not MsbMassEditFieldKind.Unsupported;

                if (!supported)
                    ImGui.BeginDisabled();

                if (ImGui.Selectable($"{GetFieldLabel(field)}##havokMassEditStepField{index}_{f}", step.Field == field.Path))
                {
                    if (step.Field != field.Path)
                    {
                        step.Field = field.Path;
                        step.Value = "";
                        step.Value2 = "";

                        var operators = MsbMassEditStep.GetOperators(field.Kind);

                        if (!operators.Contains(step.Operator))
                            step.Operator = operators[0];

                        StepsChanged();
                    }
                }
                GUI.Tooltip(LOC.Get("HAVOK_MassEdit_Step_Field_Type_TT", field.ValueType?.Name ?? "?"));

                if (!supported)
                    ImGui.EndDisabled();
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("HAVOK_MassEdit_Step_Field_TT"));
    }

    /// <summary>
    /// A field as the step's list shows it: its name, its type, and how many of the matches have it when not all do
    /// </summary>
    private string GetFieldLabel(HavokMassEditFieldInfo field)
    {
        var label = $"{field.Path}  ({field.ValueType?.Name ?? "?"})";

        if (field.Count < Matches.Count)
            label = $"{label}  {LOC.Get("HAVOK_MassEdit_Step_Field_Count", field.Count)}";

        return label;
    }

    private void DisplayStepOperator(StepInput step, int index)
    {
        FieldInfosByPath.TryGetValue(step.Field, out var field);

        var kind = field?.Kind ?? MsbMassEditFieldKind.Unsupported;
        var operators = MsbMassEditStep.GetOperators(kind);

        if (!operators.Contains(step.Operator))
        {
            step.Operator = operators[0];
            StepsChanged();
        }

        var takesValue = MsbMassEditStep.TakesValue(step.Operator);

        ImGui.SetNextItemWidth(takesValue ? ImGui.GetContentRegionAvail().X * 0.3f : -1);

        if (ImGui.BeginCombo($"##havokMassEditStepOperator{index}", GetOperatorName(step.Operator)))
        {
            foreach (var op in operators)
            {
                if (ImGui.Selectable($"{GetOperatorName(op)}##havokMassEditStepOperator{index}_{op}", step.Operator == op))
                {
                    step.Operator = op;
                    StepsChanged();
                }
                GUI.Tooltip(GetOperatorTooltip(op));
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(GetOperatorTooltip(step.Operator));

        if (!takesValue)
            return;

        ImGui.SameLine();

        // Bools and enums are set from a list
        if (step.Operator is MsbMassEditOperator.Set && kind is MsbMassEditFieldKind.Bool or MsbMassEditFieldKind.Enum)
        {
            List<(string Label, string Value)> choices = kind is MsbMassEditFieldKind.Bool
                ? [("True", "True"), ("False", "False")]
                : Enum.GetNames(field.ValueType).Select(e => (e, e)).ToList();

            DisplayStepChoices(step, index, choices);
            return;
        }

        if (MsbMassEditStep.TakesTwoValues(step.Operator))
        {
            var isReplace = step.Operator is MsbMassEditOperator.Replace;
            var width = (ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2;

            ImGui.SetNextItemWidth(width);

            if (ImGui.InputTextWithHint($"##havokMassEditStepValue{index}",
                LOC.Get(isReplace ? "MAP_MassEditTool_Step_Find_Hint" : "MAP_SearchTool_Value_Low_Hint"), ref step.Value, 255))
                StepsChanged();
            GUI.Tooltip(LOC.Get(isReplace ? "MAP_MassEditTool_Step_Replace_TT" : "MAP_MassEditTool_Step_Random_TT"));

            ImGui.SameLine();
            ImGui.SetNextItemWidth(-1);

            if (ImGui.InputTextWithHint($"##havokMassEditStepValue2{index}",
                LOC.Get(isReplace ? "MAP_MassEditTool_Step_Replace_Hint" : "MAP_SearchTool_Value_High_Hint"), ref step.Value2, 255))
                StepsChanged();
            GUI.Tooltip(LOC.Get(isReplace ? "MAP_MassEditTool_Step_Replace_TT" : "MAP_MassEditTool_Step_Random_TT"));

            return;
        }

        ImGui.SetNextItemWidth(-1);

        var hint = step.Operator is MsbMassEditOperator.MultiplyBy or MsbMassEditOperator.DivideBy
            ? LOC.Get("MAP_MassEditTool_Step_Factor_Hint")
            : LOC.Get("MAP_MassEditTool_Step_Value_Hint");

        if (ImGui.InputTextWithHint($"##havokMassEditStepValue{index}", hint, ref step.Value, 255))
            StepsChanged();

        GUI.Tooltip(LOC.Get(kind is MsbMassEditFieldKind.Vector
            ? "MAP_MassEditTool_Step_Vector_TT"
            : "MAP_MassEditTool_Step_Value_TT"));
    }

    private void DisplayStepChoices(StepInput step, int index, List<(string Label, string Value)> choices)
    {
        var preview = step.Value == ""
            ? LOC.Get("MAP_MassEditTool_Step_Pick_Value")
            : choices.FirstOrDefault(e => e.Value == step.Value).Label ?? step.Value;

        ImGui.SetNextItemWidth(-1);

        if (ImGui.BeginCombo($"##havokMassEditStepChoice{index}", preview, ImGuiComboFlags.HeightLarge))
        {
            for (var i = 0; i < choices.Count; i++)
            {
                var (label, value) = choices[i];

                if (ImGui.Selectable($"{label}##havokMassEditStepChoice{index}_{i}", step.Value == value))
                {
                    step.Value = value;
                    StepsChanged();
                }
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("MAP_MassEditTool_Step_Value_TT"));
    }

    // The operators are the Map Editor mass edit's, and so are their names
    private static string GetOperatorName(MsbMassEditOperator op) => op switch
    {
        MsbMassEditOperator.Set => LOC.Get("MAP_MassEditTool_Operator_Set"),
        MsbMassEditOperator.Add => LOC.Get("MAP_MassEditTool_Operator_Add"),
        MsbMassEditOperator.Subtract => LOC.Get("MAP_MassEditTool_Operator_Subtract"),
        MsbMassEditOperator.MultiplyBy => LOC.Get("MAP_MassEditTool_Operator_Multiply"),
        MsbMassEditOperator.DivideBy => LOC.Get("MAP_MassEditTool_Operator_Divide"),
        MsbMassEditOperator.AtLeast => LOC.Get("MAP_MassEditTool_Operator_At_Least"),
        MsbMassEditOperator.AtMost => LOC.Get("MAP_MassEditTool_Operator_At_Most"),
        MsbMassEditOperator.SetRandom => LOC.Get("MAP_MassEditTool_Operator_Set_Random"),
        MsbMassEditOperator.AddRandom => LOC.Get("MAP_MassEditTool_Operator_Add_Random"),
        MsbMassEditOperator.Toggle => LOC.Get("MAP_MassEditTool_Operator_Toggle"),
        MsbMassEditOperator.Prefix => LOC.Get("MAP_MassEditTool_Operator_Prefix"),
        MsbMassEditOperator.Suffix => LOC.Get("MAP_MassEditTool_Operator_Suffix"),
        MsbMassEditOperator.Replace => LOC.Get("MAP_MassEditTool_Operator_Replace"),
        _ => $"{op}"
    };

    private static string GetOperatorTooltip(MsbMassEditOperator op) => op switch
    {
        MsbMassEditOperator.Set => LOC.Get("MAP_MassEditTool_Operator_Set_TT"),
        MsbMassEditOperator.Add => LOC.Get("MAP_MassEditTool_Operator_Add_TT"),
        MsbMassEditOperator.Subtract => LOC.Get("MAP_MassEditTool_Operator_Subtract_TT"),
        MsbMassEditOperator.MultiplyBy => LOC.Get("MAP_MassEditTool_Operator_Multiply_TT"),
        MsbMassEditOperator.DivideBy => LOC.Get("MAP_MassEditTool_Operator_Divide_TT"),
        MsbMassEditOperator.AtLeast => LOC.Get("MAP_MassEditTool_Operator_At_Least_TT"),
        MsbMassEditOperator.AtMost => LOC.Get("MAP_MassEditTool_Operator_At_Most_TT"),
        MsbMassEditOperator.SetRandom => LOC.Get("MAP_MassEditTool_Operator_Set_Random_TT"),
        MsbMassEditOperator.AddRandom => LOC.Get("MAP_MassEditTool_Operator_Add_Random_TT"),
        MsbMassEditOperator.Toggle => LOC.Get("MAP_MassEditTool_Operator_Toggle_TT"),
        MsbMassEditOperator.Prefix => LOC.Get("MAP_MassEditTool_Operator_Prefix_TT"),
        MsbMassEditOperator.Suffix => LOC.Get("MAP_MassEditTool_Operator_Suffix_TT"),
        MsbMassEditOperator.Replace => LOC.Get("MAP_MassEditTool_Operator_Replace_TT"),
        _ => ""
    };
    #endregion

    #region Changes
    /// <summary>
    /// Works the plan out again if the steps or the matches have changed since it was made
    /// </summary>
    private void UpdatePlan()
    {
        if (AppliedResult != null)
            return;

        if (Plan != null && PlanStepsVersion == StepsVersion && PlanFor == Matches)
            return;

        Plan = HavokMassEditPlanner.Plan(Matches, Steps.Select(e => e.ToStep()).ToList(), Fields);
        PlanStepsVersion = StepsVersion;
        PlanFor = Matches;

        ChangeLabels = new string[Plan.Changes.Count];
        FilteredChanges = null;
    }

    private void DisplayChanges()
    {
        // Changes
        GUI.Spacer();
        GUI.ConditionalHeader(LOC.Get("HAVOK_MassEdit_Changes_Header"), LOC.Get("HAVOK_MassEdit_Changes_Header_TT"), ref ShowChangesList);

        if (DisplayAppliedResult())
            return;

        if (IsDataStale())
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_MassEdit_Matches_Data_Stale"));
            return;
        }

        if (Plan == null || !Steps.Any(e => e.Field != null))
        {
            GUI.WrappedText(LOC.Get("HAVOK_MassEdit_Changes_No_Steps"));
            return;
        }

        GUI.WrappedText(LOC.Get("HAVOK_MassEdit_Changes_Summary", Plan.Changes.Count, Plan.Objects.Count, Plan.FileCount));

        if (Plan.Unchanged > 0)
            GUI.WrappedText(LOC.Get("HAVOK_MassEdit_Changes_Unchanged", Plan.Unchanged));

        // A variable drives a bound field in game, so a stored value only shows until the variable is set
        if (Plan.BoundCount > 0)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_MassEdit_Changes_Bound", Plan.BoundCount));

        DisplaySkips(Plan.Skips);

        var stale = FoundVersion != InputsVersion;

        if (stale)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_MassEdit_Changes_Stale"));

        // Apply
        GUI.ConditionalMultiButtonInput("havokMassEditApplyActions",
            "havokMassEditApply", LOC.Get("HAVOK_MassEdit_Apply"), LOC.Get("HAVOK_MassEdit_Apply_TT"),
            ApplyEdit,
            !stale && Plan.Objects.Count > 0);

        // The summary, skips and Apply stay on show when the list is hidden
        if (Plan.Changes.Count == 0 || !ShowChangesList)
            return;

        DisplayChangeList();
    }

    /// <summary>
    /// Shows what the last apply did. Returns true if anything has been applied since Find, as the matches no
    /// longer show what is there.
    /// </summary>
    private bool DisplayAppliedResult()
    {
        var result = AppliedResult;

        if (result == null)
            return false;

        GUI.WrappedText(LOC.Get("HAVOK_MassEdit_Applied", result.Applied, result.Files));

        if (result.Stale > 0)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_MassEdit_Applied_Stale", result.Stale));

        GUI.WrappedText(LOC.Get("HAVOK_MassEdit_Applied_Save"));
        GUI.WrappedText(LOC.Get("HAVOK_MassEdit_Applied_Find_Again"));

        return true;
    }

    private void ApplyEdit()
    {
        if (Plan == null || IsStale())
            return;

        var action = HavokMassEditPlanner.BuildAction(Plan, View.Selection.SelectedFileWrapper, out var result);

        if (action != null)
            View.ActionManager.ExecuteAction(action);

        Smithbox.Log(this, LOC.Get("HAVOK_MassEdit_Applied_Log", result.Applied, result.Files, result.Stale));

        // The values the plan was read from are now out of date, so it is dropped until the next Find
        Plan = null;
        ChangeLabels = null;
        FilteredChanges = null;
        AppliedResult = result;
    }

    private string GetChangeLabel(int index)
    {
        var change = Plan.Changes[index];

        return ChangeLabels[index] ??= $"{MatchLabel(change.Match)}  {change.Field.Name}: {change.OldText} -> {change.NewText}" +
            (change.Bound ? $"  {LOC.Get("HAVOK_MassEdit_Change_Bound")}" : "");
    }

    /// <summary>
    /// A filterable list of the changes, each row jumping to its object
    /// </summary>
    private void DisplayChangeList()
    {
        EditorFilters.DisplayFramedListFilter("havokMassEditChangesFilter", ref ChangeFilter, ref ExactChangeFilter);

        var filtered = GetFilteredChanges();

        ImGui.BeginChild("##havokMassEditChanges", new Vector2(0, 0), ImGuiChildFlags.Borders);

        HavokAssignMatch jump = null;

        var clipper = new ImGuiListClipper();
        clipper.Begin(filtered.Count);

        while (clipper.Step())
        {
            for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var index = filtered[i];

                if (ImGui.Selectable($"{GetChangeLabel(index)}##havokMassEditChange{index}"))
                    jump = Plan.Changes[index].Match;

                GUI.Tooltip(LOC.Get("HAVOK_Scan_Result_TT"));
            }
        }

        clipper.End();

        ImGui.EndChild();

        if (jump != null)
            Jump(jump);
    }

    private List<int> GetFilteredChanges()
    {
        if (FilteredChanges != null && FilteredChangesFor == Plan &&
            CachedChangeFilter == ChangeFilter && CachedExactChangeFilter == ExactChangeFilter)
            return FilteredChanges;

        var filtered = new List<int>();

        for (var i = 0; i < Plan.Changes.Count; i++)
        {
            // The labels are only made for every row once the filter needs them
            if (ChangeFilter == "" || EditorFilters.IsMatch(ChangeFilter, GetChangeLabel(i), ExactChangeFilter))
                filtered.Add(i);
        }

        FilteredChanges = filtered;
        FilteredChangesFor = Plan;
        CachedChangeFilter = ChangeFilter;
        CachedExactChangeFilter = ExactChangeFilter;

        return filtered;
    }

    private void DisplaySkips(List<HavokPlannedSkip> allSkips)
    {
        if (allSkips.Count == 0)
            return;

        GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_MassEdit_Changes_Skipped", allSkips.Count));

        var reasonIndex = 0;

        foreach (var group in allSkips.GroupBy(e => e.Reason))
        {
            var skips = group.ToList();

            if (ImGui.TreeNodeEx($"{group.Key} ({skips.Count})##havokMassEditSkip{reasonIndex}"))
            {
                for (var i = 0; i < Math.Min(skips.Count, MaxSkipsShown); i++)
                {
                    var match = skips[i].Match;

                    if (ImGui.Selectable($"{MatchLabel(match)}##havokMassEditSkip{reasonIndex}_{i}"))
                        Jump(match);
                }

                if (skips.Count > MaxSkipsShown)
                    ImGui.TextDisabled(LOC.Get("MAP_MassEditTool_Changes_Skipped_More", skips.Count - MaxSkipsShown));

                ImGui.TreePop();
            }

            reasonIndex++;
        }
    }
    #endregion
}
