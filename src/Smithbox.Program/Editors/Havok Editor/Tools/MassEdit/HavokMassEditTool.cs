using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// Mass Edit (Behavior Editor Tools window, Search &amp; Edit): finds behavior objects, then edits their fields all at
/// once. Structured as the Map Editor's mass edit: the Find tab narrows down the matches, the Edit tab works out what
/// each of them will become, shows it, and applies it as one undo step. Works on the shown file or every behavior file
/// in its behbnd. See Claude/Documentation/Behavior.md (Havok behavior tools).
/// </summary>
public partial class HavokMassEditTool
{
    private readonly HavokEditorView View;
    private readonly ProjectEntry Project;

    private HavokBehaviorView Behavior => View.PropertyView.BehaviorView;

    private enum MassEditScope { File, Binder }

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
    private MassEditScope Scope = MassEditScope.File;
    private HavokMassEditCategory Category = HavokMassEditCategory.All;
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
    private MassEditScope FoundScope;

    // Set by any edit, undo or redo: the matches' values may no longer be what was found
    private bool DataChanged;
    private bool Subscribed;

    private string MatchFilter = "";
    private bool ExactMatchFilter = false;
    private bool ShowMatchesList = true;

    // Rebuilt only when the matches or the filter change
    private List<int> FilteredMatches;
    private List<HavokAssignMatch> FilteredMatchesFor;
    private string CachedMatchFilter = "";
    private bool CachedExactMatchFilter = false;

    public HavokMassEditTool(HavokEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    public void OnToolWindow()
    {
        if (!ToolSections.Header($"{LOC.Get("HAVOK_MassEdit_Header")}##havokMassEditToolHeader"))
            return;

        ImGui.BeginChild("HavokMassEditToolSection", ImGuiChildFlags.Borders);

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

        GUI.WrappedText(LOC.Get("HAVOK_MassEdit_Hint"));

        if (ImGui.BeginTabBar("##havokMassEditTabs"))
        {
            // Find
            if (ImGui.BeginTabItem($"{LOC.Get("HAVOK_MassEdit_Tab_Find")}##havokMassEditTabFind"))
            {
                DisplayFind();
                ImGui.EndTabItem();
            }
            GUI.Tooltip(LOC.Get("HAVOK_MassEdit_Tab_Find_TT"));

            // Edit
            if (ImGui.BeginTabItem($"{LOC.Get("HAVOK_MassEdit_Tab_Edit")}##havokMassEditTabEdit"))
            {
                DisplayEdit();
                ImGui.EndTabItem();
            }
            GUI.Tooltip(LOC.Get("HAVOK_MassEdit_Tab_Edit_TT"));

            ImGui.EndTabBar();
        }
    }

    private void Changed() => InputsVersion++;

    /// <summary>
    /// The editor's field list for a type: only the fields the shown file's Havok version writes
    /// </summary>
    private Func<Type, System.Reflection.FieldInfo[]> Fields => View.PropertyCache.GetCachedHavokFields;

    #region Find
    private void DisplayFind()
    {
        // Scope
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_Tool_Scope_Header"), LOC.Get("HAVOK_MassEdit_Scope_Header_TT"));

        foreach (var scope in Enum.GetValues<MassEditScope>())
        {
            if (scope != MassEditScope.File)
                ImGui.SameLine();

            if (ImGui.RadioButton($"{LOC.Get($"HAVOK_Scope_{scope}")}##havokMassEditScope_{scope}", Scope == scope))
            {
                Scope = scope;
                Changed();
            }
            GUI.Tooltip(LOC.Get($"HAVOK_Scope_{scope}_TT"));
        }

        var canFind = Behavior.IsShown;

        if (!canFind)
            GUI.WrappedText(LOC.Get("HAVOK_Scope_Needs_File"));

        // Category
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_MassEdit_Category_Header"), LOC.Get("HAVOK_MassEdit_Category_Header_TT"));

        ImGui.SetNextItemWidth(-1);

        if (ImGui.BeginCombo("##havokMassEditCategory", LOC.Get($"HAVOK_MassEdit_Category_{Category}")))
        {
            foreach (var category in Enum.GetValues<HavokMassEditCategory>())
            {
                if (ImGui.Selectable($"{LOC.Get($"HAVOK_MassEdit_Category_{category}")}##havokMassEditCategory_{category}", Category == category))
                {
                    Category = category;
                    Changed();
                }
                GUI.Tooltip(LOC.Get($"HAVOK_MassEdit_Category_{category}_TT"));
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get($"HAVOK_MassEdit_Category_{Category}_TT"));

        TextInput("HAVOK_MassEdit_Type", "##havokMassEditType", ref TypeText);
        TextInput("HAVOK_MassEdit_Name", "##havokMassEditName", ref NameText);
        TextInput("HAVOK_MassEdit_Animation", "##havokMassEditAnimation", ref AnimationText);
        TextInput("HAVOK_MassEdit_State_Machine", "##havokMassEditStateMachine", ref StateMachineText);

        DisplayConditions();

        // Options
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_MassEdit_Options_Header"), LOC.Get("HAVOK_MassEdit_Options_Header_TT"));

        if (ImGui.Checkbox($"{LOC.Get("HAVOK_SearchView_Exact")}##havokMassEditExact", ref Exact))
            Changed();
        GUI.Tooltip(LOC.Get("HAVOK_MassEdit_Exact_TT"));

        // Actions
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("HAVOK_Tool_Actions_Header"), LOC.Get("HAVOK_MassEdit_Find_Actions_TT"));

        GUI.ConditionalMultiButtonInput("havokMassEditFindActions",
            "havokMassEditFind", LOC.Get("HAVOK_MassEdit_Find"), LOC.Get("HAVOK_MassEdit_Find_TT"),
            Find, canFind,
            "havokMassEditClear", LOC.Get("HAVOK_MassEdit_Clear"), LOC.Get("HAVOK_MassEdit_Clear_TT"),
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
        GUI.SimpleHeader(LOC.Get("HAVOK_MassEdit_Conditions_Header"), LOC.Get("HAVOK_MassEdit_Conditions_Header_TT"));

        ConditionInput removed = null;

        var spacing = ImGui.GetStyle().ItemSpacing.X;

        for (var i = 0; i < Conditions.Count; i++)
        {
            var condition = Conditions[i];

            if (i > 0)
                ImGui.Separator();

            // Field
            ImGui.SetNextItemWidth(-1);

            if (ImGui.InputTextWithHint($"##havokMassEditConditionField{i}", LOC.Get("HAVOK_VarAssign_Condition_Field_Hint"),
                ref condition.Field, 255))
                Changed();
            GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Condition_Field_TT"));

            // Comparison
            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X * 0.3f);

            if (ImGui.BeginCombo($"##havokMassEditConditionComparison{i}", LOC.Get($"HAVOK_VarAssign_Comparison_{condition.Comparison}")))
            {
                foreach (var comparison in Enum.GetValues<HavokAssignComparison>())
                {
                    if (ImGui.Selectable($"{LOC.Get($"HAVOK_VarAssign_Comparison_{comparison}")}##havokMassEditConditionComparison{i}_{comparison}",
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

            if (ImGui.InputTextWithHint($"##havokMassEditConditionValue{i}", LOC.Get("HAVOK_VarAssign_Condition_Value_Hint"),
                ref condition.Value, 255))
                Changed();
            GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Condition_Value_TT"));

            ImGui.SameLine();

            if (ImGui.Button($"{Icons.Minus}##havokMassEditConditionRemove{i}", DPI.IconButtonSize))
                removed = condition;
            GUI.Tooltip(LOC.Get("HAVOK_VarAssign_Condition_Remove_TT"));
        }

        if (removed != null)
        {
            Conditions.Remove(removed);
            Changed();
        }

        GUI.MultiButtonInput("havokMassEditConditionActions",
            "havokMassEditConditionAdd", LOC.Get("HAVOK_VarAssign_Condition_Add"), LOC.Get("HAVOK_VarAssign_Condition_Add_TT"),
            () =>
            {
                Conditions.Add(new ConditionInput());
                Changed();
            });
    }

    private void ClearInputs()
    {
        Category = HavokMassEditCategory.All;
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
        FoundVersion = -1;
        FilteredMatches = null;

        ClearPlan();
    }

    /// <summary>
    /// Reads the files in scope (loading the binder's other behavior files if needed) and finds the matches in each
    /// </summary>
    private void Find()
    {
        ClearMatches();

        var binder = View.Selection.BinderFileEntry;
        var shownPath = View.Selection.FilePath;
        var shownWrapper = View.Selection.SelectedFileWrapper;

        if (binder == null || shownPath == null || shownWrapper == null || Behavior.Symbols == null)
            return;

        var files = new List<HavokAssignFile>();

        if (Scope is MassEditScope.File)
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

        var filter = new HavokMassEditFilter
        {
            Category = Category,
            Type = TypeText.Trim(),
            Name = NameText.Trim(),
            Animation = AnimationText.Trim(),
            StateMachine = StateMachineText.Trim(),
            Exact = Exact,
            Conditions = Conditions.Select(c => c.ToCondition()).Where(c => !c.IsEmpty).ToList()
        };

        Matches = files.SelectMany(f => HavokMassEditPlanner.Find(f, filter)).ToList();
        FoundFiles = files;
        FoundVersion = InputsVersion;
        FoundBinder = binder;
        FoundFilePath = shownPath;
        FoundScope = Scope;
        DataChanged = false;
    }

    /// <summary>
    /// Whether the matched objects may no longer be what was found: an edit, undo or redo since, another file or binder
    /// shown, or a file of the scope reloaded. Editing then needs a new Find.
    /// </summary>
    private bool IsDataStale()
    {
        if (Matches == null)
            return false;

        if (DataChanged)
            return true;

        if (!ReferenceEquals(View.Selection.BinderFileEntry, FoundBinder))
            return true;

        if (FoundScope is MassEditScope.File && View.Selection.FilePath != FoundFilePath)
            return true;

        if (!View.HavokBank.BehaviorBank.TryGetValue(FoundBinder, out var binderFiles))
            return true;

        return FoundFiles.Any(f => !binderFiles.TryGetValue(f.Path, out var wrapper) || !ReferenceEquals(wrapper, f.Wrapper) || !wrapper.IsLoaded());
    }

    /// <summary>
    /// Whether the matches no longer show what the find inputs ask for, or what is in the files
    /// </summary>
    private bool IsStale() => IsDataStale() || FoundVersion != InputsVersion;

    private void DisplayMatches()
    {
        if (Matches == null)
        {
            GUI.Spacer();
            GUI.WrappedText(LOC.Get("HAVOK_MassEdit_Not_Run"));
            return;
        }

        GUI.Spacer();
        GUI.ConditionalHeader(LOC.Get("HAVOK_MassEdit_Matches_Header"), LOC.Get("HAVOK_MassEdit_Matches_Header_TT"), ref ShowMatchesList);

        GUI.WrappedText(GetMatchCountText());

        if (FailedFiles.Count > 0)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_VarAssign_Failed_Files", FailedFiles.Count));
            GUI.Tooltip(string.Join("\n", FailedFiles.Take(30)));
        }

        if (IsDataStale())
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_MassEdit_Matches_Data_Stale"));
        else if (FoundVersion != InputsVersion)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("HAVOK_MassEdit_Matches_Stale"));

        if (Matches.Count == 0 || !ShowMatchesList)
            return;

        EditorFilters.DisplayFramedListFilter("havokMassEditMatchFilter", ref MatchFilter, ref ExactMatchFilter);

        var filtered = GetFilteredMatches();

        // The list is the last thing in its tab, so it takes the rest of the height
        ImGui.BeginChild("##havokMassEditMatches", new Vector2(0, 0), ImGuiChildFlags.Borders);

        HavokAssignMatch jump = null;

        var clipper = new ImGuiListClipper();
        clipper.Begin(filtered.Count);

        while (clipper.Step())
        {
            for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var match = Matches[filtered[i]];

                if (ImGui.Selectable($"{MatchLabel(match)}##havokMassEditMatch{filtered[i]}"))
                    jump = match;

                GUI.Tooltip(LOC.Get("HAVOK_Scan_Result_TT"));
            }
        }

        clipper.End();

        ImGui.EndChild();

        if (jump != null)
            Jump(jump);
    }

    private List<int> GetFilteredMatches()
    {
        if (FilteredMatches != null && FilteredMatchesFor == Matches &&
            CachedMatchFilter == MatchFilter && CachedExactMatchFilter == ExactMatchFilter)
            return FilteredMatches;

        FilteredMatches = new();
        FilteredMatchesFor = Matches;
        CachedMatchFilter = MatchFilter;
        CachedExactMatchFilter = ExactMatchFilter;

        for (var i = 0; i < Matches.Count; i++)
        {
            if (EditorFilters.IsMatch(MatchFilter, MatchLabel(Matches[i]), ExactMatchFilter))
                FilteredMatches.Add(i);
        }

        return FilteredMatches;
    }

    /// <summary>
    /// Puts the file in front of a label when the matches can span files
    /// </summary>
    private string MatchLabel(HavokAssignMatch match)
        => FoundFiles.Count > 1 ? $"{Path.GetFileName(match.File.Path.Replace('\\', '/'))}  {match.Label}" : match.Label;

    private string GetMatchCountText()
    {
        var files = Matches.Select(m => m.File).Distinct().Count();

        return FoundFiles.Count > 1
            ? LOC.Get("HAVOK_MassEdit_Matches_Files", Matches.Count, files, FoundFiles.Count)
            : LOC.Get("HAVOK_MassEdit_Matches", Matches.Count);
    }

    /// <summary>
    /// Shows a match: in the shown file at once, otherwise its file is opened first
    /// </summary>
    private void Jump(HavokAssignMatch match)
    {
        Behavior.JumpTo(new HavokScanResult(match.File.Binder, match.File.Path, match.Label, HavokScanJump.Outline, -1, null, match.Object));
    }
    #endregion
}
