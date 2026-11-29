using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// Variable Assignment (Behavior Editor Tools window, Actions): finds behavior objects, then binds one of their members
/// to a variable in all of them at once, creating the variable where a file lacks it. For example, every greatsword
/// clip's playback speed bound to a SwingSpeed variable that the script (HKS) sets. Structured as the Map Editor's mass
/// edit: the Find tab narrows down the matches, the Assign tab shows what each will get and applies it as one undo step.
/// Several inputs, so applied with the Apply button only. See Claude/Documentation/Behavior.md (Havok behavior tools).
/// </summary>
public class HavokVariableAssignmentTool
{
    private readonly HavokEditorView View;
    private readonly ProjectEntry Project;

    private HavokBehaviorView Behavior => View.PropertyView.BehaviorView;

    private enum AssignScope { File, Binder }

    /// <summary>
    /// A condition as it is being edited, copied into a <see cref="HavokAssignCondition"/> on Find
    /// </summary>
    private class ConditionInput
    {
        public string Field = "";
        public HavokAssignComparison Comparison = HavokAssignComparison.Equals;
        public string Value = "";

        public HavokAssignCondition ToCondition() => new(Field.Trim(), Comparison, Value.Trim());
    }

    // Find inputs
    private AssignScope Scope = AssignScope.File;
    private HavokAssignTarget Target = HavokAssignTarget.Clips;
    private string TypeText = "";
    private string NameText = "";
    private string AnimationText = "";
    private string StateMachineText = "";
    private bool Exact = false;
    private List<ConditionInput> Conditions = new();

    // Raised by every change to the find inputs, so the matches can tell they no longer show what the inputs ask for
    private int InputsVersion;
    private int FoundVersion = -1;

    // What Find found, and what the scope pointed to then
    private List<HavokAssignMatch> Matches;
    private List<HavokAssignFile> FoundFiles;
    private List<string> FailedFiles = new();
    private FileDictionaryEntry FoundBinder;
    private string FoundFilePath;
    private AssignScope FoundScope;

    // Set by any edit, undo or redo: the matches' objects may no longer be what was found
    private bool DataChanged;
    private bool Subscribed;

    private string MatchFilter = "";
    private bool ExactMatchFilter = false;
    private bool ShowMatchesList = true;

    // Assign inputs
    private string VariableName = "";
    private int VariableTypeIndex;
    private float InitialReal = 1.0f;
    private int InitialInt = 0;
    private bool CreateMissing = true;
    private string MemberName;
    private HavokAssignWhenBound WhenBound = HavokAssignWhenBound.Skip;

    // The members of the matches, worked out once per Find
    private List<(string Name, Type FieldType, int Count)> Members;

    // The plan, rebuilt when the assign inputs or the matches change
    private string PlanKey;
    private List<HavokAssignFilePlan> Plans;

    private bool ShowPlanList = true;
    private string PlanFilter = "";
    private bool ExactPlanFilter = false;

    private string LastResult;
    private List<string> LastErrors = new();

    // Errors are only listed up to this many under the result
    private const int MaxErrorsShown = 20;

    private static readonly List<string> VariableTypes = HavokBehaviorOperations.VariableTypeNames
        .Where(t => t != "VARIABLE_TYPE_POINTER").ToList();

    public HavokVariableAssignmentTool(HavokEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;

        VariableTypeIndex = Math.Max(0, VariableTypes.IndexOf("VARIABLE_TYPE_REAL"));
    }

    public void OnToolWindow()
    {
        if (!ToolSections.Header($"{LOC.Get("HAVOK_VarAssign_Header")}##havokVariableAssignmentToolHeader"))
            return;

        ImGui.BeginChild("HavokVariableAssignmentToolSection", ImGuiChildFlags.Borders);

        Display();

        ImGui.EndChild();
    }

    private void Display()
    {
        if (!Subscribed && View.ActionManager != null)
        {
            View.ActionManager.ActionPerformed += () => DataChanged = true;
            Subscribed = true;
        }

        GUI.WrappedText(LOC.Get("HAVOK_VarAssign_Hint"));

        if (ImGui.BeginTabBar("##havokVarAssignTabs"))
        {
            // Find
            if (ImGui.BeginTabItem($"{LOC.Get("HAVOK_VarAssign_Tab_Find")}##havokVarAssignTabFind"))
            {
                DisplayFind();
                ImGui.EndTabItem();
            }
            GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Tab_Find_TT"));

            // Assign
            if (ImGui.BeginTabItem($"{LOC.Get("HAVOK_VarAssign_Tab_Assign")}##havokVarAssignTabAssign"))
            {
                DisplayAssign();
                ImGui.EndTabItem();
            }
            GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Tab_Assign_TT"));

            ImGui.EndTabBar();
        }
    }

    private void Changed() => InputsVersion++;

    #region Find
    private void DisplayFind()
    {
        // Scope
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_Tool_Scope_Header"), LOC.Get("HAVOK_VarAssign_Scope_Header_TT"));

        foreach (var scope in Enum.GetValues<AssignScope>())
        {
            if (scope != AssignScope.File)
                ImGui.SameLine();

            if (ImGui.RadioButton($"{LOC.Get($"HAVOK_Scope_{scope}")}##havokVarAssignScope_{scope}", Scope == scope))
            {
                Scope = scope;
                Changed();
            }
            GUI.Tooltip(LOC.Get($"HAVOK_Scope_{scope}_TT"));
        }

        var canFind = Behavior.IsShown;

        if (!canFind)
            GUI.WrappedText(LOC.Get("HAVOK_Scope_Needs_File"));

        // Find
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_VarAssign_Target_Header"), LOC.Get("HAVOK_VarAssign_Target_Header_TT"));

        ImGui.SetNextItemWidth(-1);

        if (ImGui.BeginCombo("##havokVarAssignTarget", LOC.Get($"HAVOK_VarAssign_Target_{Target}")))
        {
            foreach (var target in Enum.GetValues<HavokAssignTarget>())
            {
                if (ImGui.Selectable($"{LOC.Get($"HAVOK_VarAssign_Target_{target}")}##havokVarAssignTarget_{target}", Target == target))
                {
                    Target = target;
                    Changed();
                }
                GUI.Tooltip(LOC.Get($"HAVOK_VarAssign_Target_{target}_TT"));
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get($"HAVOK_VarAssign_Target_{Target}_TT"));

        if (Target is HavokAssignTarget.AnyBindable)
            TextInput("HAVOK_VarAssign_Type", "##havokVarAssignType", ref TypeText);

        TextInput("HAVOK_VarAssign_Name", "##havokVarAssignName", ref NameText);
        TextInput("HAVOK_VarAssign_Animation", "##havokVarAssignAnimation", ref AnimationText);
        TextInput("HAVOK_VarAssign_State_Machine", "##havokVarAssignStateMachine", ref StateMachineText);

        DisplayConditions();

        // Options
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_VarAssign_Options_Header"), LOC.Get("HAVOK_VarAssign_Options_Header_TT"));

        if (ImGui.Checkbox($"{LOC.Get("HAVOK_SearchView_Exact")}##havokVarAssignExact", ref Exact))
            Changed();
        GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Exact_TT"));

        // Actions
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_Tool_Actions_Header"), LOC.Get("HAVOK_VarAssign_Find_Actions_TT"));

        GUI.ConditionalMultiButtonInput("havokVarAssignFindActions",
            "havokVarAssignFind", LOC.Get("HAVOK_VarAssign_Find"), LOC.Get("HAVOK_VarAssign_Find_TT"),
            Find, canFind,
            "havokVarAssignClear", LOC.Get("HAVOK_VarAssign_Clear"), LOC.Get("HAVOK_VarAssign_Clear_TT"),
            ClearInputs, true);

        DisplayMatches();
    }

    private void TextInput(string nameKey, string id, ref string text)
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get(nameKey), LOC.Get($"{nameKey}_TT"));

        ImGui.SetNextItemWidth(-1);

        if (ImGui.InputTextWithHint(id, LOC.Get($"{nameKey}_Hint"), ref text, 255))
            Changed();

        GUI.Tooltip(LOC.Get($"{nameKey}_TT"));
    }

    /// <summary>
    /// The rows of field conditions: [field] then [comparison] [value] [-], all of which must match
    /// </summary>
    private void DisplayConditions()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_VarAssign_Conditions_Header"), LOC.Get("HAVOK_VarAssign_Conditions_Header_TT"));

        ConditionInput removed = null;

        var spacing = ImGui.GetStyle().ItemSpacing.X;

        for (var i = 0; i < Conditions.Count; i++)
        {
            var condition = Conditions[i];

            if (i > 0)
                ImGui.Separator();

            // Field
            ImGui.SetNextItemWidth(-1);

            if (ImGui.InputTextWithHint($"##havokVarAssignConditionField{i}", LOC.Get("HAVOK_VarAssign_Condition_Field_Hint"),
                ref condition.Field, 255))
                Changed();
            GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Condition_Field_TT"));

            // Comparison
            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X * 0.3f);

            if (ImGui.BeginCombo($"##havokVarAssignConditionComparison{i}", LOC.Get($"HAVOK_VarAssign_Comparison_{condition.Comparison}")))
            {
                foreach (var comparison in Enum.GetValues<HavokAssignComparison>())
                {
                    if (ImGui.Selectable($"{LOC.Get($"HAVOK_VarAssign_Comparison_{comparison}")}##havokVarAssignConditionComparison{i}_{comparison}",
                        condition.Comparison == comparison))
                    {
                        condition.Comparison = comparison;
                        Changed();
                    }
                }

                ImGui.EndCombo();
            }

            ImGui.SameLine();

            // Value
            ImGui.SetNextItemWidth(-(DPI.IconButtonSize.X + spacing));

            if (ImGui.InputTextWithHint($"##havokVarAssignConditionValue{i}", LOC.Get("HAVOK_VarAssign_Condition_Value_Hint"),
                ref condition.Value, 255))
                Changed();
            GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Condition_Value_TT"));

            ImGui.SameLine();

            if (ImGui.Button($"{Icons.Minus}##havokVarAssignConditionRemove{i}", DPI.IconButtonSize))
                removed = condition;
            GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Condition_Remove_TT"));
        }

        if (removed != null)
        {
            Conditions.Remove(removed);
            Changed();
        }

        GUI.MultiButtonInput("havokVarAssignConditionActions",
            "havokVarAssignConditionAdd", LOC.Get("HAVOK_VarAssign_Condition_Add"), LOC.Get("HAVOK_VarAssign_Condition_Add_TT"),
            () =>
            {
                Conditions.Add(new ConditionInput());
                Changed();
            });
    }

    private void ClearInputs()
    {
        Target = HavokAssignTarget.Clips;
        TypeText = "";
        NameText = "";
        AnimationText = "";
        StateMachineText = "";
        Conditions = new();

        Changed();
        ClearMatches();
    }

    private void ClearMatches()
    {
        Matches = null;
        FoundFiles = null;
        FailedFiles = new();
        Members = null;
        FoundVersion = -1;

        ClearPlan();
    }

    private void ClearPlan()
    {
        Plans = null;
        PlanKey = null;
    }

    /// <summary>
    /// Reads the files in scope (loading the binder's other behavior files if needed) and finds the matches in each
    /// </summary>
    private void Find()
    {
        ClearMatches();

        LastResult = null;
        LastErrors = new();

        var binder = View.Selection.BinderFileEntry;
        var shownPath = View.Selection.FilePath;
        var shownWrapper = View.Selection.SelectedFileWrapper;

        if (binder == null || shownPath == null || shownWrapper == null || Behavior.Symbols == null)
            return;

        var files = new List<HavokAssignFile>();

        if (Scope is AssignScope.File)
        {
            files.Add(new HavokAssignFile(binder, shownPath, shownWrapper, Behavior.Symbols));
        }
        else if (View.HavokBank.BehaviorBank.TryGetValue(binder, out var binderFiles))
        {
            foreach (var path in binderFiles.Keys.Where(HavokBehaviorScan.IsBehaviorGraphPath)
                .OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToList())
            {
                var wrapper = binderFiles[path];

                if (ReferenceEquals(wrapper, shownWrapper))
                {
                    files.Add(new HavokAssignFile(binder, path, wrapper, Behavior.Symbols));
                    continue;
                }

                if (!wrapper.IsLoaded())
                    View.HavokBank.LoadBehaviorFile(binder, path);

                var symbols = wrapper.IsLoaded()
                    ? HavokBehaviorSymbols.Build(wrapper.Root, View.PropertyCache.GetCachedHavokFields)
                    : null;

                if (symbols == null)
                {
                    FailedFiles.Add(Path.GetFileName(path.Replace('\\', '/')));
                    continue;
                }

                files.Add(new HavokAssignFile(binder, path, wrapper, symbols));
            }
        }

        var filter = new HavokAssignFilter
        {
            Target = Target,
            Type = TypeText.Trim(),
            Name = NameText.Trim(),
            Animation = AnimationText.Trim(),
            StateMachine = StateMachineText.Trim(),
            Exact = Exact,
            Conditions = Conditions.Select(c => c.ToCondition()).Where(c => !c.IsEmpty).ToList()
        };

        Matches = files.SelectMany(f => HavokVariableAssignmentPlanner.Find(f, filter)).ToList();
        FoundFiles = files;
        FoundVersion = InputsVersion;
        FoundBinder = binder;
        FoundFilePath = shownPath;
        FoundScope = Scope;
        DataChanged = false;

        Members = HavokVariableAssignmentPlanner.GetMembers(Matches);

        // The member to bind: kept if the matches have it, else playback speed (the usual one), else the first
        if (MemberName == null || Members.All(m => m.Name != MemberName))
        {
            MemberName = Members.Any(m => m.Name == "m_playbackSpeed") ? "m_playbackSpeed" : Members.FirstOrDefault().Name;
            SuggestType();
        }
    }

    /// <summary>
    /// Whether the matched objects may no longer be what was found: an edit, undo or redo since, another file or binder
    /// shown, or a file of the scope reloaded. Assigning then needs a new Find.
    /// </summary>
    private bool IsDataStale()
    {
        if (Matches == null)
            return false;

        if (DataChanged)
            return true;

        if (!ReferenceEquals(View.Selection.BinderFileEntry, FoundBinder))
            return true;

        if (FoundScope is AssignScope.File && View.Selection.FilePath != FoundFilePath)
            return true;

        if (!View.HavokBank.BehaviorBank.TryGetValue(FoundBinder, out var binderFiles))
            return true;

        return FoundFiles.Any(f => !binderFiles.TryGetValue(f.Path, out var wrapper) || !ReferenceEquals(wrapper, f.Wrapper) || !wrapper.IsLoaded());
    }

    private void DisplayMatches()
    {
        if (Matches == null)
        {
            GUI.Spacer();
            GUI.WrappedText(LOC.Get("HAVOK_VarAssign_Not_Run"));
            return;
        }

        GUI.Spacer();
        GUI.ConditionalHeader(LOC.Get("HAVOK_VarAssign_Matches_Header"), LOC.Get("HAVOK_VarAssign_Matches_Header_TT"), ref ShowMatchesList);

        GUI.WrappedText(GetMatchCountText());

        if (FailedFiles.Count > 0)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_VarAssign_Failed_Files", FailedFiles.Count));
            GUI.Tooltip(string.Join("\n", FailedFiles.Take(30)));
        }

        if (IsDataStale())
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_VarAssign_Matches_Data_Stale"));
        else if (FoundVersion != InputsVersion)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_VarAssign_Matches_Stale"));

        if (Matches.Count == 0 || !ShowMatchesList)
            return;

        EditorFilters.DisplayFramedListFilter("havokVarAssignMatchFilter", ref MatchFilter, ref ExactMatchFilter);

        var showFile = FoundFiles.Count > 1;
        var filtered = Matches.Where(m => EditorFilters.IsMatch(MatchFilter, MatchLabel(m, showFile), ExactMatchFilter)).ToList();

        // The list is the last thing in its tab, so it takes the rest of the height
        ImGui.BeginChild("##havokVarAssignMatches", new Vector2(0, 0), ImGuiChildFlags.Borders);

        HavokAssignMatch jump = null;

        var clipper = new ImGuiListClipper();
        clipper.Begin(filtered.Count);

        while (clipper.Step())
        {
            for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                if (ImGui.Selectable($"{MatchLabel(filtered[i], showFile)}##havokVarAssignMatch{i}"))
                    jump = filtered[i];

                GUI.Tooltip(LOC.Get("HAVOK_Scan_Result_TT"));
            }
        }

        clipper.End();

        ImGui.EndChild();

        if (jump != null)
            Jump(jump);
    }

    private static string MatchLabel(HavokAssignMatch match, bool showFile)
        => showFile ? $"{Path.GetFileName(match.File.Path.Replace('\\', '/'))}  {match.Label}" : match.Label;

    private string GetMatchCountText()
    {
        var files = Matches.Select(m => m.File).Distinct().Count();

        return FoundFiles.Count > 1
            ? LOC.Get("HAVOK_VarAssign_Matches_Files", Matches.Count, files, FoundFiles.Count)
            : LOC.Get("HAVOK_VarAssign_Matches", Matches.Count);
    }

    /// <summary>
    /// Shows a match: in the shown file at once, otherwise its file is opened first
    /// </summary>
    private void Jump(HavokAssignMatch match)
    {
        Behavior.JumpTo(new HavokScanResult(match.File.Binder, match.File.Path, match.Label, HavokScanJump.Outline, -1, null, match.Object));
    }
    #endregion

    #region Assign
    private void DisplayAssign()
    {
        if (Matches == null)
        {
            GUI.WrappedText(LOC.Get("HAVOK_VarAssign_Assign_No_Matches"));
            return;
        }

        // What the assignment works on, as the matches are in the other tab
        GUI.WrappedText(GetMatchCountText());

        if (Matches.Count == 0)
            return;

        var dataStale = IsDataStale();

        if (dataStale)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_VarAssign_Matches_Data_Stale"));

        DisplayVariable();
        DisplayMember();

        // When Bound
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_VarAssign_When_Bound_Header"), LOC.Get("HAVOK_VarAssign_When_Bound_Header_TT"));

        foreach (var whenBound in Enum.GetValues<HavokAssignWhenBound>())
        {
            if (whenBound != HavokAssignWhenBound.Skip)
                ImGui.SameLine();

            if (ImGui.RadioButton($"{LOC.Get($"HAVOK_VarAssign_When_Bound_{whenBound}")}##havokVarAssignWhenBound_{whenBound}", WhenBound == whenBound))
                WhenBound = whenBound;

            GUI.Tooltip(LOC.Get($"HAVOK_VarAssign_When_Bound_{whenBound}_TT"));
        }

        var settings = GetSettings();

        if (!dataStale)
            UpdatePlan(settings);

        // Actions
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_Tool_Actions_Header"), LOC.Get("HAVOK_VarAssign_Assign_Actions_TT"));

        var changes = Plans?.Sum(p => p.ChangeCount) ?? 0;
        var ready = !dataStale && settings != null && changes > 0;

        GUI.ConditionalMultiButtonInput("havokVarAssignAssignActions",
            "havokVarAssignApply", LOC.Get("HAVOK_VarAssign_Apply", changes), LOC.Get("HAVOK_VarAssign_Apply_TT"),
            () => Apply(settings), ready);

        if (LastResult != null)
        {
            GUI.WrappedText(LastResult);

            foreach (var error in LastErrors.Take(MaxErrorsShown))
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, error);

            if (LastErrors.Count > MaxErrorsShown)
                ImGui.TextDisabled(LOC.Get("HAVOK_BehaviorActions_And_More", LastErrors.Count - MaxErrorsShown));
        }

        if (!dataStale)
            DisplayPlan();
    }

    private void DisplayVariable()
    {
        // Variable
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_VarAssign_Variable_Header"), LOC.Get("HAVOK_VarAssign_Variable_Header_TT"));

        var spacing = ImGui.GetStyle().ItemSpacing.X;

        ImGui.SetNextItemWidth(-(DPI.IconButtonSize.X + spacing));
        ImGui.InputTextWithHint("##havokVarAssignVariable", LOC.Get("HAVOK_VarAssign_Variable_Hint"), ref VariableName, 255);
        GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Variable_TT"));

        ImGui.SameLine();

        // The shown file's variables, to pick one that's already there
        if (ImGui.BeginCombo("##havokVarAssignVariablePick", "", ImGuiComboFlags.NoPreview | ImGuiComboFlags.PopupAlignLeft | ImGuiComboFlags.HeightLarge))
        {
            var names = Behavior.Symbols?.VariableNames;

            for (var i = 0; names != null && i < names.Count; i++)
            {
                var name = names[i] as string ?? "";

                if (ImGui.Selectable($"{name}  ({HavokBehaviorOperations.GetVariableTypeName(Behavior.Symbols, i)})##havokVarAssignVariablePick{i}",
                    name == VariableName))
                {
                    VariableName = name;

                    var type = VariableTypes.IndexOf(HavokBehaviorOperations.GetVariableTypeName(Behavior.Symbols, i));
                    if (type >= 0)
                        VariableTypeIndex = type;
                }
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Variable_Pick_TT"));

        // New Variable
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_VarAssign_New_Variable_Header"), LOC.Get("HAVOK_VarAssign_New_Variable_Header_TT"));

        ImGui.Checkbox($"{LOC.Get("HAVOK_VarAssign_Create_Missing")}##havokVarAssignCreateMissing", ref CreateMissing);
        GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Create_Missing_TT"));

        if (!CreateMissing)
            return;

        ImGui.SetNextItemWidth(-1);

        if (ImGui.BeginCombo("##havokVarAssignVariableType", VariableTypes[VariableTypeIndex]))
        {
            for (var i = 0; i < VariableTypes.Count; i++)
            {
                if (ImGui.Selectable($"{VariableTypes[i]}##havokVarAssignVariableType{i}", i == VariableTypeIndex))
                    VariableTypeIndex = i;
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Variable_Type_TT"));

        var typeName = VariableTypes[VariableTypeIndex];

        if (typeName == "VARIABLE_TYPE_REAL")
        {
            ImGui.SetNextItemWidth(-1);
            ImGui.InputFloat("##havokVarAssignInitialReal", ref InitialReal);
            GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Initial_Value_TT"));
        }
        else if (HavokBehaviorOperations.IsWordVariableType(typeName))
        {
            ImGui.SetNextItemWidth(-1);
            ImGui.InputInt("##havokVarAssignInitialInt", ref InitialInt);
            GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Initial_Value_TT"));
        }
    }

    private void DisplayMember()
    {
        // Member
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_VarAssign_Member_Header"), LOC.Get("HAVOK_VarAssign_Member_Header_TT"));

        if (Members == null || Members.Count == 0)
        {
            GUI.WrappedText(LOC.Get("HAVOK_VarAssign_No_Members"));
            return;
        }

        var current = Members.FirstOrDefault(m => m.Name == MemberName);

        ImGui.SetNextItemWidth(-1);

        if (ImGui.BeginCombo("##havokVarAssignMember", current.Name == null ? "" : MemberLabel(current), ImGuiComboFlags.HeightLarge))
        {
            foreach (var member in Members)
            {
                if (ImGui.Selectable($"{MemberLabel(member)}##havokVarAssignMember_{member.Name}", member.Name == MemberName))
                {
                    MemberName = member.Name;
                    SuggestType();
                }
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Member_TT"));
    }

    private string MemberLabel((string Name, Type FieldType, int Count) member)
        => member.Count == Matches.Count
            ? $"{member.Name}  ({member.FieldType.Name})"
            : $"{member.Name}  ({member.FieldType.Name}, {LOC.Get("HAVOK_VarAssign_Member_Some", member.Count)})";

    /// <summary>
    /// The new variable's type follows the member's field type
    /// </summary>
    private void SuggestType()
    {
        var member = Members?.FirstOrDefault(m => m.Name == MemberName);

        if (member?.FieldType == null)
            return;

        var index = VariableTypes.IndexOf(HavokVariableAssignmentPlanner.SuggestVariableType(member.Value.FieldType));

        if (index >= 0)
            VariableTypeIndex = index;
    }

    /// <summary>
    /// The assign inputs, or null when they aren't complete
    /// </summary>
    private HavokAssignSettings GetSettings()
    {
        var name = VariableName.Trim();

        if (name.Length == 0 || MemberName == null)
            return null;

        var typeName = VariableTypes[VariableTypeIndex];
        double initial = typeName == "VARIABLE_TYPE_REAL" ? InitialReal : InitialInt;

        return new HavokAssignSettings(name, typeName, initial, CreateMissing, MemberName, WhenBound);
    }

    private void UpdatePlan(HavokAssignSettings settings)
    {
        if (settings == null)
        {
            ClearPlan();
            return;
        }

        var key = $"{settings}|{FoundVersion}|{Matches.Count}";

        if (key == PlanKey && Plans != null)
            return;

        PlanKey = key;
        Plans = HavokVariableAssignmentPlanner.Plan(Matches, settings);
    }

    private void DisplayPlan()
    {
        // Preview
        GUI.Spacer();
        GUI.ConditionalHeader(LOC.Get("HAVOK_VarAssign_Preview_Header"), LOC.Get("HAVOK_VarAssign_Preview_Header_TT"), ref ShowPlanList);

        if (Plans == null)
        {
            GUI.WrappedText(LOC.Get("HAVOK_VarAssign_Preview_Needs_Inputs"));
            return;
        }

        // A line per file: the variable, and the counts
        foreach (var plan in Plans)
        {
            var variable = plan.CreateVariable
                ? LOC.Get("HAVOK_VarAssign_Preview_Create", VariableName.Trim(), plan.VariableType)
                : plan.VariableIndex >= 0
                    ? LOC.Get("HAVOK_VarAssign_Preview_Exists", VariableName.Trim(), plan.VariableType, plan.VariableIndex)
                    : LOC.Get("HAVOK_VarAssign_Preview_Missing", VariableName.Trim());

            ImGui.TextDisabled(plan.File.Label);
            GUI.WrappedText(variable);

            var counts = Enum.GetValues<HavokAssignStatus>()
                .Select(s => (Status: s, Count: plan.Rows.Count(r => r.Status == s)))
                .Where(e => e.Count > 0)
                .Select(e => $"{LOC.Get($"HAVOK_VarAssign_Status_{e.Status}")} {e.Count}");

            GUI.WrappedText(string.Join("  ·  ", counts));
        }

        if (!ShowPlanList)
            return;

        EditorFilters.DisplayFramedListFilter("havokVarAssignPlanFilter", ref PlanFilter, ref ExactPlanFilter);

        var showFile = Plans.Count > 1;
        var rows = Plans.SelectMany(p => p.Rows)
            .Select(r => (Row: r, Text: RowLabel(r, showFile)))
            .Where(e => EditorFilters.IsMatch(PlanFilter, e.Text, ExactPlanFilter))
            .ToList();

        ImGui.BeginChild("##havokVarAssignPlan", new Vector2(0, 0), ImGuiChildFlags.Borders);

        HavokAssignMatch jump = null;

        var clipper = new ImGuiListClipper();
        clipper.Begin(rows.Count);

        while (clipper.Step())
        {
            for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var (row, text) = rows[i];

                if (ImGui.Selectable($"##havokVarAssignPlanRow{i}", false, ImGuiSelectableFlags.AllowOverlap))
                    jump = row.Match;

                GUI.Tooltip(LOC.Get("HAVOK_Scan_Result_TT"));

                ImGui.SameLine(0, 0);

                var color = row.Changes ? UI.Current.ImGui_Benefit_Text_Color
                    : row.Status is HavokAssignStatus.Already ? UI.Current.ImGui_Default_Text_Color
                    : UI.Current.ImGui_Warning_Text_Color;

                ImGui.TextColored(color, StatusLabel(row));
                ImGui.SameLine();
                ImGui.Text(text);
            }
        }

        clipper.End();

        ImGui.EndChild();

        if (jump != null)
            Jump(jump);
    }

    private static string StatusLabel(HavokAssignRow row)
    {
        var status = LOC.Get($"HAVOK_VarAssign_Status_{row.Status}");

        return string.IsNullOrEmpty(row.Detail) ? $"[{status}]" : $"[{status}: {row.Detail}]";
    }

    private static string RowLabel(HavokAssignRow row, bool showFile) => MatchLabel(row.Match, showFile);

    /// <summary>
    /// One undo step for everything: each file's edit (the variable, then its bindings), together
    /// </summary>
    private void Apply(HavokAssignSettings settings)
    {
        if (settings == null || Plans == null || IsDataStale())
            return;

        var actions = new List<(HavokFileWrapper Wrapper, EditorAction Action)>();
        var errors = new List<string>();
        var bindings = 0;

        foreach (var plan in Plans)
        {
            var action = HavokVariableAssignmentPlanner.BuildFileAction(Project, plan, settings, out var fileErrors);

            errors.AddRange(fileErrors.Select(e => $"{plan.File.Label}: {e}"));

            if (action == null)
                continue;

            actions.Add((plan.File.Wrapper, action));

            // Each error is a binding that couldn't be made (a failed new variable leaves the file out)
            bindings += Math.Max(0, plan.ChangeCount - fileErrors.Count);
        }

        LastErrors = errors;

        if (actions.Count == 0)
        {
            LastResult = LOC.Get("HAVOK_VarAssign_Applied_None");
            return;
        }

        // Undo jumps back to the shown file if it's one of them, else to the first
        var shown = View.Selection.SelectedFileWrapper;
        var owner = actions.Any(a => ReferenceEquals(a.Wrapper, shown)) ? shown : actions[0].Wrapper;

        var step = actions.Count == 1 ? actions[0].Action : new HavokCompoundAction(owner, actions.Select(a => a.Action).ToList());

        View.ActionManager.ExecuteAction(step);

        var created = Plans.Count(p => p.CreateVariable && actions.Any(a => ReferenceEquals(a.Wrapper, p.File.Wrapper)));

        LastResult = LOC.Get("HAVOK_VarAssign_Applied", bindings, actions.Count, created, settings.VariableName, errors.Count);

        Smithbox.Log(this, LastResult);

        foreach (var error in errors)
            Smithbox.LogWarning(this, error);

        ClearPlan();
    }
    #endregion
}
