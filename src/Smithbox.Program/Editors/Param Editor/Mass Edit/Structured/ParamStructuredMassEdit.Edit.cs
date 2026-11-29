using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.ParamEditor;

/// <summary>
/// The Edit tab of the structured mass edit: edit or delete the matches. Each shows what it will do first, then
/// applies it as one undoable step.
/// </summary>
public partial class ParamStructuredMassEdit
{
    /// <summary>
    /// A step as it is being edited. It is copied into a <see cref="ParamMassEditStep"/> when the plan is made.
    /// </summary>
    private class StepInput
    {
        public string Field = null;
        public ParamMassEditOperator Operator = ParamMassEditOperator.Set;
        public string Value = "";
        public string Value2 = "";
        public string FieldFilter = "";
        public string SourceFieldFilter = "";

        public ParamMassEditStep ToStep() => new(Field, Operator, Value, Value2);
    }

    private ParamMassEditAction Action = ParamMassEditAction.Edit;
    private List<StepInput> Steps = [new()];
    private int StepsVersion;

    private ParamMassEditPlan Plan;
    private int PlanStepsVersion = -1;
    private List<ParamMassEditMatch> PlanFor;

    // The fields of the matches, worked out once the matches are in
    private List<ParamMassEditFieldInfo> MatchFields;
    private List<ParamMassEditMatch> MatchFieldsFor;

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
    private int? AppliedCount;
    private ParamMassEditAction AppliedAction;

    private bool OpenDeleteConfirm;

    private const string DeleteConfirmId = "###paramStructuredMassEditConfirmDelete";

    // Skipped rows are only listed up to this many under each reason
    private const int MaxSkipsShown = 200;

    private void StepsChanged()
    {
        StepsVersion++;
    }

    private void ClearPlan()
    {
        Plan = null;
        PlanFor = null;
        PlanStepsVersion = -1;
        MatchFields = null;
        MatchFieldsFor = null;
        ChangeLabels = null;
        FilteredChanges = null;
        AppliedCount = null;
    }

    private void DisplayEdit()
    {
        if (Results == null)
        {
            GUI.WrappedText(LOC.Get("PARAM_StructuredMassEdit_Edit_No_Matches"));
            return;
        }

        // What the edit works on, as the matches are in the other tab
        GUI.WrappedText(GetMatchCountText());

        // Action
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_StructuredMassEdit_Action_Header"),
            LOC.Get("PARAM_StructuredMassEdit_Action_Header_TT"));

        ImGui.SetNextItemWidth(-1);

        if (ImGui.BeginCombo("##paramStructuredMassEditAction", GetActionName(Action)))
        {
            foreach (var action in Enum.GetValues<ParamMassEditAction>())
            {
                if (ImGui.Selectable($"{GetActionName(action)}##paramStructuredMassEditAction{action}", Action == action))
                {
                    Action = action;
                    StepsChanged();
                }
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Action_Header_TT"));

        if (Action is ParamMassEditAction.Delete)
        {
            DisplayDelete();
            return;
        }

        if (Results.Count == 0)
            return;

        // Steps
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_StructuredMassEdit_Steps_Header"),
            LOC.Get("PARAM_StructuredMassEdit_Steps_Header_TT"));

        DisplaySteps();

        UpdatePlan();

        DisplayChanges();
    }

    private static string GetActionName(ParamMassEditAction action) => action switch
    {
        ParamMassEditAction.Edit => LOC.Get("PARAM_StructuredMassEdit_Action_Edit_Name"),
        ParamMassEditAction.Delete => LOC.Get("PARAM_StructuredMassEdit_Action_Delete_Name"),
        _ => $"{action}"
    };

    /// <summary>
    /// Shows what the last apply did. Returns true if anything has been applied since Find, as the matches no
    /// longer show what is there.
    /// </summary>
    private bool DisplayAppliedResult()
    {
        if (AppliedCount is not { } count)
            return false;

        if (count < 0)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("PARAM_StructuredMassEdit_Applied_Refused"));
        }
        else
        {
            GUI.WrappedText(LOC.Get(AppliedAction is ParamMassEditAction.Delete
                ? "PARAM_StructuredMassEdit_Deleted"
                : "PARAM_StructuredMassEdit_Applied", count));
        }

        GUI.WrappedText(LOC.Get("PARAM_StructuredMassEdit_Applied_Find_Again"));

        return true;
    }

    private void Applied(ParamMassEditAction action, int count)
    {
        if (count >= 0)
        {
            Smithbox.Log(this, LOC.Get(action is ParamMassEditAction.Delete
                ? "PARAM_StructuredMassEdit_Deleted"
                : "PARAM_StructuredMassEdit_Applied", count));
        }

        // The values the plan was read from are now out of date, so it is dropped until the next Find
        Plan = null;
        ChangeLabels = null;
        FilteredChanges = null;
        AppliedCount = count;
        AppliedAction = action;
    }

    #region Steps
    /// <summary>
    /// The fields of the matches, worked out again when the matches change
    /// </summary>
    private List<ParamMassEditFieldInfo> GetMatchFields()
    {
        if (MatchFields != null && MatchFieldsFor == Results)
            return MatchFields;

        MatchFields = Planner.GetFields(Results);
        MatchFieldsFor = Results;

        return MatchFields;
    }

    private ParamMassEditFieldKind GetFieldKind(string field)
    {
        if (string.IsNullOrEmpty(field))
            return ParamMassEditFieldKind.Unsupported;

        return GetMatchFields().FirstOrDefault(f => f.Field == field)?.Kind ?? ParamMassEditFieldKind.Unsupported;
    }

    /// <summary>
    /// The rows of steps: [field] [-], then [operator] [value]
    /// </summary>
    private void DisplaySteps()
    {
        var fields = GetMatchFields();

        StepInput removed = null;

        var removeWidth = DPI.IconButtonSize.X + ImGui.GetStyle().ItemSpacing.X;

        for (int i = 0; i < Steps.Count; i++)
        {
            var step = Steps[i];

            if (i > 0)
            {
                ImGui.Separator();
            }

            var previousField = step.Field;

            if (DisplayFieldCombo($"paramStructuredMassEditStepField{i}", ref step.Field, ref step.FieldFilter,
                fields, Results.Count, -removeWidth, false, LOC.Get("PARAM_StructuredMassEdit_Step_Field_TT")))
            {
                if (step.Field != previousField)
                {
                    step.Value = "";
                    step.Value2 = "";

                    var operators = ParamMassEditStep.GetOperators(GetFieldKind(step.Field));

                    if (!operators.Contains(step.Operator))
                    {
                        step.Operator = operators[0];
                    }
                }

                StepsChanged();
            }

            ImGui.SameLine();

            if (ImGui.Button($"{Icons.Minus}##paramStructuredMassEditStepRemove{i}", DPI.IconButtonSize))
            {
                removed = step;
            }
            GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Step_Remove_TT"));

            if (step.Field != null)
            {
                DisplayStepOperator(step, i, fields);
            }
        }

        if (removed != null)
        {
            Steps.Remove(removed);
            StepsChanged();
        }

        GUI.MultiButtonInput("paramStructuredMassEditStepActions",
            "paramStructuredMassEditStepAdd",
            LOC.Get("PARAM_StructuredMassEdit_Step_Add"),
            LOC.Get("PARAM_StructuredMassEdit_Step_Add_TT"),
            () =>
            {
                Steps.Add(new());
                StepsChanged();
            });
    }

    private void DisplayStepOperator(StepInput step, int index, List<ParamMassEditFieldInfo> fields)
    {
        var kind = GetFieldKind(step.Field);
        var operators = ParamMassEditStep.GetOperators(kind);

        if (!operators.Contains(step.Operator))
        {
            step.Operator = operators[0];
            StepsChanged();
        }

        ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X * 0.3f);

        if (ImGui.BeginCombo($"##paramStructuredMassEditStepOperator{index}", GetOperatorName(step.Operator)))
        {
            foreach (var op in operators)
            {
                if (ImGui.Selectable($"{GetOperatorName(op)}##paramStructuredMassEditStepOperator{index}_{op}", step.Operator == op))
                {
                    if (step.Operator != op)
                    {
                        // A field name or a pair of numbers doesn't carry over to another operator
                        if (op is ParamMassEditOperator.CopyField || step.Operator is ParamMassEditOperator.CopyField)
                        {
                            step.Value = "";
                        }

                        step.Value2 = "";
                        step.Operator = op;
                        StepsChanged();
                    }
                }
                GUI.Tooltip(GetOperatorTooltip(op));
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(GetOperatorTooltip(step.Operator));

        ImGui.SameLine();

        // Copy from another field of the same row
        if (step.Operator is ParamMassEditOperator.CopyField)
        {
            if (DisplayFieldCombo($"paramStructuredMassEditStepSource{index}", ref step.Value, ref step.SourceFieldFilter,
                fields, Results.Count, -1, true, LOC.Get("PARAM_StructuredMassEdit_Step_Source_TT")))
            {
                StepsChanged();
            }

            return;
        }

        // The values are read once the field is left, so the preview isn't worked out again on every key
        if (ParamMassEditStep.TakesTwoValues(step.Operator))
        {
            var isReplace = step.Operator is ParamMassEditOperator.Replace;
            var width = (ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2;

            ImGui.SetNextItemWidth(width);
            ImGui.InputTextWithHint($"##paramStructuredMassEditStepValue{index}",
                LOC.Get(isReplace ? "PARAM_StructuredMassEdit_Step_Find_Hint" : "PARAM_StructuredMassEdit_Value_Low_Hint"),
                ref step.Value, 255);

            if (GUI.InputCommitted())
            {
                StepsChanged();
            }
            GUI.Tooltip(LOC.Get(isReplace ? "PARAM_StructuredMassEdit_Step_Replace_TT" : "PARAM_StructuredMassEdit_Step_Random_TT"));

            ImGui.SameLine();
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint($"##paramStructuredMassEditStepValue2{index}",
                LOC.Get(isReplace ? "PARAM_StructuredMassEdit_Step_Replace_Hint" : "PARAM_StructuredMassEdit_Value_High_Hint"),
                ref step.Value2, 255);

            if (GUI.InputCommitted())
            {
                StepsChanged();
            }
            GUI.Tooltip(LOC.Get(isReplace ? "PARAM_StructuredMassEdit_Step_Replace_TT" : "PARAM_StructuredMassEdit_Step_Random_TT"));

            return;
        }

        var hint = step.Operator switch
        {
            ParamMassEditOperator.MultiplyBy or ParamMassEditOperator.DivideBy => LOC.Get("PARAM_StructuredMassEdit_Step_Factor_Hint"),
            ParamMassEditOperator.Round => LOC.Get("PARAM_StructuredMassEdit_Step_Digits_Hint"),
            ParamMassEditOperator.Prefix or ParamMassEditOperator.Suffix => LOC.Get("PARAM_StructuredMassEdit_Step_Text_Hint"),
            _ => LOC.Get("PARAM_StructuredMassEdit_Step_Value_Hint")
        };

        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint($"##paramStructuredMassEditStepValue{index}", hint, ref step.Value, 255);

        if (GUI.InputCommitted())
        {
            StepsChanged();
        }
        GUI.Tooltip(LOC.Get("PARAM_StructuredMassEdit_Step_Value_TT"));
    }

    private static string GetOperatorName(ParamMassEditOperator op) => op switch
    {
        ParamMassEditOperator.Set => LOC.Get("PARAM_StructuredMassEdit_Operator_Set"),
        ParamMassEditOperator.Add => LOC.Get("PARAM_StructuredMassEdit_Operator_Add"),
        ParamMassEditOperator.Subtract => LOC.Get("PARAM_StructuredMassEdit_Operator_Subtract"),
        ParamMassEditOperator.MultiplyBy => LOC.Get("PARAM_StructuredMassEdit_Operator_Multiply"),
        ParamMassEditOperator.DivideBy => LOC.Get("PARAM_StructuredMassEdit_Operator_Divide"),
        ParamMassEditOperator.AtLeast => LOC.Get("PARAM_StructuredMassEdit_Operator_At_Least"),
        ParamMassEditOperator.AtMost => LOC.Get("PARAM_StructuredMassEdit_Operator_At_Most"),
        ParamMassEditOperator.Round => LOC.Get("PARAM_StructuredMassEdit_Operator_Round"),
        ParamMassEditOperator.SetRandom => LOC.Get("PARAM_StructuredMassEdit_Operator_Set_Random"),
        ParamMassEditOperator.SetRandomInteger => LOC.Get("PARAM_StructuredMassEdit_Operator_Set_Random_Integer"),
        ParamMassEditOperator.CopyField => LOC.Get("PARAM_StructuredMassEdit_Operator_Copy_Field"),
        ParamMassEditOperator.Prefix => LOC.Get("PARAM_StructuredMassEdit_Operator_Prefix"),
        ParamMassEditOperator.Suffix => LOC.Get("PARAM_StructuredMassEdit_Operator_Suffix"),
        ParamMassEditOperator.Replace => LOC.Get("PARAM_StructuredMassEdit_Operator_Replace"),
        _ => $"{op}"
    };

    private static string GetOperatorTooltip(ParamMassEditOperator op) => op switch
    {
        ParamMassEditOperator.Set => LOC.Get("PARAM_StructuredMassEdit_Operator_Set_TT"),
        ParamMassEditOperator.Add => LOC.Get("PARAM_StructuredMassEdit_Operator_Add_TT"),
        ParamMassEditOperator.Subtract => LOC.Get("PARAM_StructuredMassEdit_Operator_Subtract_TT"),
        ParamMassEditOperator.MultiplyBy => LOC.Get("PARAM_StructuredMassEdit_Operator_Multiply_TT"),
        ParamMassEditOperator.DivideBy => LOC.Get("PARAM_StructuredMassEdit_Operator_Divide_TT"),
        ParamMassEditOperator.AtLeast => LOC.Get("PARAM_StructuredMassEdit_Operator_At_Least_TT"),
        ParamMassEditOperator.AtMost => LOC.Get("PARAM_StructuredMassEdit_Operator_At_Most_TT"),
        ParamMassEditOperator.Round => LOC.Get("PARAM_StructuredMassEdit_Operator_Round_TT"),
        ParamMassEditOperator.SetRandom => LOC.Get("PARAM_StructuredMassEdit_Operator_Set_Random_TT"),
        ParamMassEditOperator.SetRandomInteger => LOC.Get("PARAM_StructuredMassEdit_Operator_Set_Random_Integer_TT"),
        ParamMassEditOperator.CopyField => LOC.Get("PARAM_StructuredMassEdit_Operator_Copy_Field_TT"),
        ParamMassEditOperator.Prefix => LOC.Get("PARAM_StructuredMassEdit_Operator_Prefix_TT"),
        ParamMassEditOperator.Suffix => LOC.Get("PARAM_StructuredMassEdit_Operator_Suffix_TT"),
        ParamMassEditOperator.Replace => LOC.Get("PARAM_StructuredMassEdit_Operator_Replace_TT"),
        _ => ""
    };
    #endregion

    #region Changes
    /// <summary>
    /// The steps that have what they need. The others are left out until they are filled in.
    /// </summary>
    private List<ParamMassEditStep> GetCompleteSteps()
    {
        return Steps
            .Select(e => e.ToStep())
            .Where(e => e.IsComplete(GetFieldKind(e.Field)))
            .ToList();
    }

    /// <summary>
    /// Works the plan out again if the steps or the matches have changed since it was made
    /// </summary>
    private void UpdatePlan()
    {
        if (AppliedCount != null)
            return;

        if (Plan != null && PlanStepsVersion == StepsVersion && PlanFor == Results)
            return;

        Plan = Planner.Plan(Results, GetCompleteSteps());
        PlanStepsVersion = StepsVersion;
        PlanFor = Results;

        ChangeLabels = new string[Plan.Changes.Count];
        FilteredChanges = null;
    }

    private void DisplayChanges()
    {
        // Changes
        GUI.Spacer();
        GUI.ConditionalHeader(
            LOC.Get("PARAM_StructuredMassEdit_Changes_Header"),
            LOC.Get("PARAM_StructuredMassEdit_Changes_Header_TT"),
            ref ShowChangesList);

        if (DisplayAppliedResult())
            return;

        if (Plan == null || GetCompleteSteps().Count == 0)
        {
            GUI.WrappedText(LOC.Get("PARAM_StructuredMassEdit_Changes_No_Steps"));
            return;
        }

        GUI.WrappedText(LOC.Get("PARAM_StructuredMassEdit_Changes_Summary", Plan.Changes.Count, Plan.RowCount, Plan.ParamCount));

        if (Plan.Unchanged > 0)
        {
            GUI.WrappedText(LOC.Get("PARAM_StructuredMassEdit_Changes_Unchanged", Plan.Unchanged));
        }

        DisplaySkips(Plan.Skips);

        var stale = IsStale();

        if (stale)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("PARAM_StructuredMassEdit_Changes_Stale"));
        }

        // Apply
        var apply = false;

        GUI.ConditionalMultiButtonInput("paramStructuredMassEditApplyActions",
            "paramStructuredMassEditApply",
            LOC.Get("PARAM_StructuredMassEdit_Apply"),
            LOC.Get("PARAM_StructuredMassEdit_Apply_TT"),
            () => apply = true,
            !stale && Plan.Changes.Count > 0);

        if (apply)
        {
            ApplyEdit();
            return;
        }

        // The summary, skips and Apply stay on show when the list is hidden
        if (Plan.Changes.Count == 0 || !ShowChangesList)
            return;

        var plan = Plan;

        EditorFilters.DisplayFramedListFilter("paramStructuredMassEditChangesFilter", ref ChangeFilter, ref ExactChangeFilter);

        var filtered = GetFilteredChanges(plan, plan.Changes.Count, GetChangeLabel);

        DisplayRowList("paramStructuredMassEditChanges", filtered.Count,
            i => plan.Changes[filtered[i]].Match,
            i => GetChangeLabel(filtered[i]));
    }

    private string GetChangeLabel(int index)
    {
        var change = Plan.Changes[index];

        return ChangeLabels[index] ??= $"{change.Match.Label}  {change.Field}: {change.OldText} -> {change.NewText}";
    }

    private void ApplyEdit()
    {
        if (Plan == null || IsStale())
            return;

        Applied(ParamMassEditAction.Edit, Planner.ApplyEdit(Plan));
    }

    private void DisplaySkips(List<ParamPlannedSkip> allSkips)
    {
        if (allSkips.Count == 0)
            return;

        GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("PARAM_StructuredMassEdit_Changes_Skipped", allSkips.Count));

        var reasonIndex = 0;

        foreach (var group in allSkips.GroupBy(e => e.Reason))
        {
            var skips = group.ToList();

            if (ImGui.TreeNodeEx($"{group.Key} ({skips.Count})##paramStructuredMassEditSkip{reasonIndex}"))
            {
                for (int i = 0; i < Math.Min(skips.Count, MaxSkipsShown); i++)
                {
                    var match = skips[i].Match;

                    if (ImGui.Selectable($"{match.Label}##paramStructuredMassEditSkip{reasonIndex}_{i}"))
                    {
                        Jump(match);
                    }
                }

                if (skips.Count > MaxSkipsShown)
                {
                    ImGui.TextDisabled(LOC.Get("PARAM_StructuredMassEdit_Changes_Skipped_More", skips.Count - MaxSkipsShown));
                }

                ImGui.TreePop();
            }

            reasonIndex++;
        }
    }

    private List<int> GetFilteredChanges(object source, int count, Func<int, string> labelAt)
    {
        if (FilteredChanges != null && FilteredChangesFor == source &&
            CachedChangeFilter == ChangeFilter && CachedExactChangeFilter == ExactChangeFilter)
        {
            return FilteredChanges;
        }

        var filtered = new List<int>();

        for (int i = 0; i < count; i++)
        {
            // The labels are only made for every row once the filter needs them
            if (ChangeFilter == "" || EditorFilters.IsMatch(ChangeFilter, labelAt(i), ExactChangeFilter))
            {
                filtered.Add(i);
            }
        }

        FilteredChanges = filtered;
        FilteredChangesFor = source;
        CachedChangeFilter = ChangeFilter;
        CachedExactChangeFilter = ExactChangeFilter;

        return filtered;
    }
    #endregion

    #region Delete
    private void DisplayDelete()
    {
        // Deletions
        GUI.Spacer();
        GUI.SimpleHeader(
            LOC.Get("PARAM_StructuredMassEdit_Deletions_Header"),
            LOC.Get("PARAM_StructuredMassEdit_Deletions_Header_TT"));

        if (DisplayAppliedResult())
            return;

        if (Results.Count == 0)
        {
            GUI.WrappedText(LOC.Get("PARAM_StructuredMassEdit_Delete_Nothing"));
            return;
        }

        GUI.WrappedText(LOC.Get("PARAM_StructuredMassEdit_Delete_Summary", Results.Count, ResultParamCount));

        var stale = IsStale();

        if (stale)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("PARAM_StructuredMassEdit_Changes_Stale"));
        }

        // Every delete is confirmed, as references to the rows are left pointing at nothing
        GUI.ConditionalMultiButtonInput("paramStructuredMassEditDeleteActions",
            "paramStructuredMassEditDelete",
            LOC.Get("PARAM_StructuredMassEdit_Delete"),
            LOC.Get("PARAM_StructuredMassEdit_Delete_TT"),
            () => OpenDeleteConfirm = true,
            !stale);
    }

    private void ApplyDelete()
    {
        if (Results == null || IsStale())
            return;

        Applied(ParamMassEditAction.Delete, Planner.ApplyDelete(Results));
    }
    #endregion

    #region Popups
    /// <summary>
    /// The delete confirm, opened and drawn outside the tab bar so it stays open whichever tab is shown
    /// </summary>
    private void DisplayPopups()
    {
        var title = $"{LOC.Get("PARAM_StructuredMassEdit_Delete_Confirm_Title")}{DeleteConfirmId}";

        if (OpenDeleteConfirm)
        {
            ImGui.OpenPopup(title);
            OpenDeleteConfirm = false;
        }

        var open = true;

        ImGui.SetNextWindowSize(new Vector2(480, 0) * DPI.UIScale(), ImGuiCond.Always);

        if (ImGui.BeginPopupModal(title, ref open, ImGuiWindowFlags.AlwaysAutoResize))
        {
            GUI.WrappedText(LOC.Get("PARAM_StructuredMassEdit_Delete_Confirm", Results?.Count ?? 0, ResultParamCount));

            var confirmed = false;
            var cancelled = false;

            GUI.MultiButtonInput("paramStructuredMassEditConfirmActions",
                "paramStructuredMassEditConfirm",
                LOC.Get("PARAM_StructuredMassEdit_Delete"),
                LOC.Get("PARAM_StructuredMassEdit_Delete_TT"),
                () => confirmed = true,

                "paramStructuredMassEditConfirmCancel",
                LOC.Get("PARAM_StructuredMassEdit_Cancel"),
                LOC.Get("PARAM_StructuredMassEdit_Cancel_TT"),
                () => cancelled = true);

            if (confirmed || cancelled)
            {
                ImGui.CloseCurrentPopup();
            }

            ImGui.EndPopup();

            if (confirmed)
            {
                ApplyDelete();
            }
        }
    }
    #endregion
}
