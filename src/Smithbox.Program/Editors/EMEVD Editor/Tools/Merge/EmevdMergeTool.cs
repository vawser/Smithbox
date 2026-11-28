using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>Which items the review lists</summary>
public enum EmevdMergeFilter
{
    All,
    Added,
    Changed,
    Merged,
    Conflicts,
    Unresolved,
    Removed
}

/// <summary>
/// The Merge section of the EMEVD Editor's Tools window (Claude/Documentation/EMEVD Merge Plan.md §8): pick a source,
/// Analyse (on a worker, <see cref="EmevdMergeAnalyser"/>), review per file and per item with a choice per conflict
/// (Mine, Theirs, or for an ID both added, Theirs under a new ID), then Apply as one undo step in this view's history.
/// Files only the other side has can be added to the project. Entry text is never coloured: colour is reserved for
/// vanilla state.
/// </summary>
public class EmevdMergeTool
{
    private readonly EmevdEditorView View;
    private readonly ProjectEntry Project;

    // Source choice
    private ProjectEntry OtherProject;
    private string FolderPath = "";
    private string FilePath = "";

    // Review
    private EmevdMergeFilePlan SelectedPlan;
    private EmevdMergeItem SelectedItem;
    private EmevdMergeFilter Filter = EmevdMergeFilter.All;
    private EmevdMergeApplyReport LastReport;
    private bool LastReportWasAdd;
    private bool ShowProblems;

    private List<EmevdMergeItem> Rows = new();
    private (EmevdMergeFilePlan, EmevdMergeFilter) RowsKey;

    // The new-ID field being typed in, by item; applied when the field is left
    private readonly Dictionary<EmevdMergeItem, string> NewIdText = new(ReferenceEqualityComparer.Instance);
    private string NewIdRefused;

    // Lines as text, per event object
    private readonly Dictionary<EMEVD.Event, List<string>> LineText = new(ReferenceEqualityComparer.Instance);

    // The merged result shown for a Merged item, rebuilt when its hunk choices change
    private (EmevdMergeItem Item, string Choices) MergedKey;
    private List<string> MergedText;
    private string MergedFailure;

    private readonly HashSet<EmevdMergeSourceFile> AddTicks = new(ReferenceEqualityComparer.Instance);
    private bool OpenAddConfirm;

    private bool FocusNext;

    public EmevdMergeTool(EmevdEditorView view)
    {
        View = view;
        Project = view.Project;

        View.MergeAnalyser.Finished += OnAnalysed;
    }

    private EmevdMergeAnalyser Analyser => View.MergeAnalyser;
    private EmevdMergeAnalysisResult Analysis => Analyser.Result;
    private EmevdCatalog Catalog => Project.Handler.EmevdData?.Catalog;

    private static EmevdEditorSettings Settings => CFG.Current.EmevdEditor;

    #region Display

    /// <summary>Merge from File (File menu): pick an .emevd, show this section with it as the source, and analyse it</summary>
    public void MergeFromFile()
    {
        if (!PlatformUtils.Instance.OpenFileDialog(LOC.Get("EMEVD_Merge_From_File_Action"), Array.Empty<string>(),
                Settings.EmevdEditor_Merge_Last_Folder, out var path) || string.IsNullOrEmpty(path))
            return;

        Settings.EmevdEditor_Merge_Last_Folder = Path.GetDirectoryName(path) ?? "";
        Settings.EmevdEditor_Merge_Source_Type = (int)EmevdMergeSourceType.File;
        FilePath = path;

        ClearPlan();

        CFG.Current.Interface.Interface_EmevdEditor_ToolWindow = true;
        FocusNext = true;

        Analyse();
    }

    public void OnToolWindow()
    {
        if (FocusNext)
        {
            ToolSections.Focus();
            FocusNext = false;
        }

        if (!ToolSections.Header($"{LOC.Get("EMEVD_Merge_Header")}##emevdMergeHeader"))
            return;

        ImGui.BeginChild("EmevdMergeSection", ImGuiChildFlags.Borders);

        GUI.WrappedText(LOC.Get("EMEVD_Merge_Hint"));

        DisplaySource();
        DisplayOptions();
        DisplayActions();

        if (Analysis != null)
            DisplayPlan();

        DisplayAddConfirm();

        ImGui.EndChild();
    }

    private static EmevdMergeSourceType CurrentSourceType => (EmevdMergeSourceType)Settings.EmevdEditor_Merge_Source_Type;

    private void DisplaySource()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("EMEVD_Merge_Source_Header"), LOC.Get("EMEVD_Merge_Source_Header_TT"));

        SourceRadio(EmevdMergeSourceType.Project, "EMEVD_Merge_Source_Project");
        ImGui.SameLine();
        SourceRadio(EmevdMergeSourceType.ModFolder, "EMEVD_Merge_Source_Folder");
        ImGui.SameLine();
        SourceRadio(EmevdMergeSourceType.File, "EMEVD_Merge_Source_File");

        switch (CurrentSourceType)
        {
            case EmevdMergeSourceType.ModFolder:
                PathPicker(FolderPath, "EMEVD_Merge_Browse_Folder", BrowseFolder);
                break;

            case EmevdMergeSourceType.File:
                PathPicker(FilePath, "EMEVD_Merge_Browse_File", BrowseFile);
                break;

            default:
                DisplayProjectList();
                break;
        }
    }

    private void SourceRadio(EmevdMergeSourceType type, string locKey)
    {
        if (ImGui.RadioButton($"{LOC.Get(locKey)}##emevdMergeSource{(int)type}", CurrentSourceType == type) && CurrentSourceType != type)
        {
            Settings.EmevdEditor_Merge_Source_Type = (int)type;
            ClearPlan();
        }

        GUI.Tooltip(LOC.Get($"{locKey}_TT"));
    }

    private static void PathPicker(string path, string locKey, Action browse)
    {
        if (ImGui.Button($"{LOC.Get(locKey)}##emevdMergeBrowse"))
            browse();

        GUI.Tooltip(LOC.Get($"{locKey}_TT"));
        ImGui.SameLine();

        // Unformatted: a path can hold '%'
        ImGui.TextUnformatted(string.IsNullOrEmpty(path) ? LOC.Get("EMEVD_Merge_No_Path") : path);
    }

    private void BrowseFolder()
    {
        if (PlatformUtils.Instance.OpenFolderDialog(LOC.Get("EMEVD_Merge_Browse_Folder"), out var path, Settings.EmevdEditor_Merge_Last_Folder) &&
            !string.IsNullOrEmpty(path) && path != FolderPath)
        {
            FolderPath = path;
            Settings.EmevdEditor_Merge_Last_Folder = path;
            ClearPlan();
        }
    }

    private void BrowseFile()
    {
        if (PlatformUtils.Instance.OpenFileDialog(LOC.Get("EMEVD_Merge_Browse_File"), Array.Empty<string>(),
                Settings.EmevdEditor_Merge_Last_Folder, out var path) && !string.IsNullOrEmpty(path) && path != FilePath)
        {
            FilePath = path;
            Settings.EmevdEditor_Merge_Last_Folder = Path.GetDirectoryName(path) ?? "";
            ClearPlan();
        }
    }

    private void DisplayProjectList()
    {
        ImGui.BeginChild("emevdMergeProjects", new Vector2(0, 120), ImGuiChildFlags.Borders);

        var shown = 0;

        foreach (var proj in Smithbox.Orchestrator.Projects)
        {
            if (proj == null || proj == Project || proj.Descriptor.ProjectType != Project.Descriptor.ProjectType)
                continue;

            if (ImGui.Selectable($"{proj.Descriptor.ProjectName}##emevdMergeProject{shown}", proj == OtherProject) && proj != OtherProject)
            {
                OtherProject = proj;
                ClearPlan();
            }

            shown++;
        }

        if (shown == 0)
            GUI.WrappedText(LOC.Get("EMEVD_Merge_No_Projects"));

        ImGui.EndChild();
    }

    private void DisplayOptions()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("EMEVD_Merge_Options_Header"), LOC.Get("EMEVD_Merge_Options_Header_TT"));

        ImGui.TextUnformatted(LOC.Get("EMEVD_Merge_Conflict_Label"));
        GUI.Tooltip(LOC.Get("EMEVD_Merge_Conflict_Label_TT"));

        ConflictRadio(EmevdMergeConflictMode.KeepMine, "EMEVD_Merge_Conflict_Keep_Mine");
        ImGui.SameLine();
        ConflictRadio(EmevdMergeConflictMode.TakeTheirs, "EMEVD_Merge_Conflict_Take_Theirs");
        ImGui.SameLine();
        ConflictRadio(EmevdMergeConflictMode.AskEach, "EMEVD_Merge_Conflict_Ask_Each");

        var removals = Settings.EmevdEditor_Merge_Include_Removals;
        if (ImGui.Checkbox($"{LOC.Get("EMEVD_Merge_Include_Removals")}##emevdMergeRemovals", ref removals))
        {
            Settings.EmevdEditor_Merge_Include_Removals = removals;
            ClearPlan();
        }

        GUI.Tooltip(LOC.Get("EMEVD_Merge_Include_Removals_TT"));

        var lines = Settings.EmevdEditor_Merge_Lines;
        if (ImGui.Checkbox($"{LOC.Get("EMEVD_Merge_Lines")}##emevdMergeLines", ref lines))
        {
            Settings.EmevdEditor_Merge_Lines = lines;
            ClearPlan();
        }

        GUI.Tooltip(LOC.Get("EMEVD_Merge_Lines_TT"));
    }

    private void ConflictRadio(EmevdMergeConflictMode mode, string locKey)
    {
        var current = (EmevdMergeConflictMode)Settings.EmevdEditor_Merge_Conflict_Mode;

        if (ImGui.RadioButton($"{LOC.Get(locKey)}##emevdMergeConflict{(int)mode}", current == mode) && current != mode)
        {
            Settings.EmevdEditor_Merge_Conflict_Mode = (int)mode;
            ClearPlan();
        }

        GUI.Tooltip(LOC.Get($"{locKey}_TT"));
    }

    private void DisplayActions()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("EMEVD_Merge_Actions_Header"), "");

        if (Analyser.IsAnalysing)
        {
            GUI.WrappedText(LOC.Get("EMEVD_Merge_Analysing"));
            return;
        }

        var unresolved = Analysis?.Items.Count(IsUnresolved) ?? 0;
        var canApply = Analysis != null && Analysis.Items.Any(i => i.Level != EmevdMergeLevel.File &&
                       (i.TakesTheirs || (i.Included && i.Kind == EmevdMergeKind.RemovedByThem))) && unresolved == 0;

        GUI.ConditionalMultiButtonInput("emevdMergeActions",
            "emevdMergeAnalyse", LOC.Get("EMEVD_Merge_Analyse"), LOC.Get("EMEVD_Merge_Analyse_TT"),
            Analyse, HasSource,

            "emevdMergeApply", LOC.Get("EMEVD_Merge_Apply"), LOC.Get("EMEVD_Merge_Apply_TT"),
            Apply, canApply,

            "emevdMergeClear", LOC.Get("EMEVD_Merge_Clear"), LOC.Get("EMEVD_Merge_Clear_TT"),
            () => ClearPlan(), Analysis != null);

        if (unresolved > 0)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_Merge_Unresolved_Hint", unresolved));

        if (Analysis != null)
            GUI.WrappedText(LOC.Get("EMEVD_Merge_Undo_Hint"));

        if (Analyser.Error != null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_Merge_Analysis_Failed", Analyser.Error));

        if (LastReport != null)
            DisplayReport();
    }

    private void DisplayReport()
    {
        GUI.WrappedText(LastReportWasAdd
            ? LOC.Get("EMEVD_Merge_Report_Added", LastReport.Added)
            : LOC.Get("EMEVD_Merge_Report_Applied", LastReport.Applied, LastReport.Files));

        ReportLine(LastReport.Stale, "EMEVD_Merge_Report_Stale", LastReport.StaleItems);
        ReportLine(LastReport.Failed, "EMEVD_Merge_Report_Failed", LastReport.FailedItems);
        ReportLine(LastReport.Warnings.Count, "EMEVD_Merge_Report_Warnings", LastReport.Warnings);
        ReportLine(LastReport.Problems.Count, "EMEVD_Merge_Report_Problems", LastReport.Problems.Select(EmevdMergeSources.Describe).ToList());
    }

    private static void ReportLine(int count, string locKey, IReadOnlyList<string> lines)
    {
        if (count == 0)
            return;

        GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get(locKey, count));
        GUI.Tooltip(string.Join("\n", lines.Take(30)) + (lines.Count > 30 ? "\n" + LOC.Get("EMEVD_Merge_More", lines.Count - 30) : ""));
    }

    #endregion

    #region Plan

    private void DisplayPlan()
    {
        var a = Analysis;
        var items = a.Items.ToList();

        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("EMEVD_Merge_Plan_Header"), LOC.Get("EMEVD_Merge_Plan_Header_TT"));

        GUI.WrappedText(LOC.Get("EMEVD_Merge_Plan_Summary", Analyser.Source?.Name ?? "", a.Plans.Count(p => a.TargetOf[p] != null),
            items.Count(i => i.Kind == EmevdMergeKind.Added && i.Level != EmevdMergeLevel.File),
            items.Count(i => i.Kind == EmevdMergeKind.Changed),
            items.Count(i => i.Kind == EmevdMergeKind.Merged),
            items.Count(i => i.Kind == EmevdMergeKind.Conflict),
            items.Count(i => i.Kind == EmevdMergeKind.RemovedByThem),
            a.Identical));

        DisplayProblems(a);
        DisplayUnmatched(a);

        var plans = a.Plans.Where(p => a.TargetOf[p] != null).ToList();
        if (plans.Count == 0)
        {
            GUI.WrappedText(LOC.Get("EMEVD_Merge_Plan_Empty"));
            return;
        }

        GUI.MultiButtonInput("emevdMergeBulk",
            "emevdMergeKeepAll", LOC.Get("EMEVD_Merge_Keep_All_Mine"), LOC.Get("EMEVD_Merge_Keep_All_Mine_TT"),
            () => SetAllConflicts(EmevdMergeChoice.Mine),

            "emevdMergeTakeAll", LOC.Get("EMEVD_Merge_Take_All_Theirs"), LOC.Get("EMEVD_Merge_Take_All_Theirs_TT"),
            () => SetAllConflicts(EmevdMergeChoice.Theirs));

        ImGui.SetNextItemWidth(220);
        if (ImGui.BeginCombo("##emevdMergeFilter", FilterName(Filter)))
        {
            foreach (var filter in Enum.GetValues<EmevdMergeFilter>())
            {
                if (ImGui.Selectable(FilterName(filter), filter == Filter))
                    Filter = filter;
            }

            ImGui.EndCombo();
        }

        GUI.Tooltip(LOC.Get("EMEVD_Merge_Filter_TT"));

        DisplayFileList(plans);
        DisplayItems();
        DisplayDetail();
    }

    private void DisplayProblems(EmevdMergeAnalysisResult a)
    {
        var problems = a.Problems.Concat(a.Plans.SelectMany(p => p.Problems)).ToList();
        if (problems.Count == 0)
            return;

        GUI.ConditionalHeader(LOC.Get("EMEVD_Merge_Problems_Header", problems.Count), LOC.Get("EMEVD_Merge_Problems_Header_TT"), ref ShowProblems);

        if (!ShowProblems)
            return;

        foreach (var problem in problems.Take(50))
            GUI.WrappedText(EmevdMergeSources.Describe(problem));

        if (problems.Count > 50)
            GUI.WrappedText(LOC.Get("EMEVD_Merge_More", problems.Count - 50));
    }

    /// <summary>Files only the other side has, each with a tick for Add File</summary>
    private void DisplayUnmatched(EmevdMergeAnalysisResult a)
    {
        if (a.Unmatched.Count == 0)
            return;

        GUI.Spacer();
        ImGui.TextUnformatted(LOC.Get("EMEVD_Merge_Unmatched", a.Unmatched.Count));
        GUI.Tooltip(LOC.Get("EMEVD_Merge_Unmatched_TT"));

        var height = Math.Min(a.Unmatched.Count, 6) * ImGui.GetFrameHeightWithSpacing() + ImGui.GetStyle().WindowPadding.Y * 2;
        ImGui.BeginChild("emevdMergeUnmatched", new Vector2(0, height), ImGuiChildFlags.Borders);

        for (var i = 0; i < a.Unmatched.Count; i++)
        {
            var file = a.Unmatched[i];
            var canAdd = !file.InRegulation;
            var ticked = AddTicks.Contains(file);

            if (!canAdd)
                ImGui.BeginDisabled();

            if (ImGui.Checkbox($"##emevdMergeAddTick{i}", ref ticked))
            {
                if (ticked)
                    AddTicks.Add(file);
                else
                    AddTicks.Remove(file);
            }

            if (!canAdd)
                ImGui.EndDisabled();

            ImGui.SameLine();
            ImGui.TextUnformatted(file.Path);

            if (!canAdd)
                GUI.Tooltip(LOC.Get("EMEVD_Merge_Cannot_Add_TT"));
        }

        ImGui.EndChild();

        if (GUI.ExplainedButton($"{LOC.Get("EMEVD_Merge_Add_Files", AddTicks.Count)}##emevdMergeAdd",
                LOC.Get("EMEVD_Merge_Add_Files_TT"), AddTicks.Count > 0))
        {
            OpenAddConfirm = true;
        }
    }

    private void DisplayAddConfirm()
    {
        var title = $"{LOC.Get("EMEVD_Merge_Add_Confirm_Title")}##emevdMergeAddConfirm";

        if (OpenAddConfirm)
        {
            ImGui.OpenPopup(title);
            OpenAddConfirm = false;
        }

        if (!ImGui.BeginPopupModal(title, ImGuiWindowFlags.AlwaysAutoResize))
            return;

        ImGui.TextUnformatted(LOC.Get("EMEVD_Merge_Add_Confirm_Text", AddTicks.Count));

        foreach (var file in AddTicks.Take(15))
            ImGui.TextUnformatted($"  {file.Path}");

        if (AddTicks.Count > 15)
            ImGui.TextUnformatted(LOC.Get("EMEVD_Merge_More", AddTicks.Count - 15));

        GUI.Spacer();

        if (ImGui.Button($"{LOC.Get("EMEVD_Merge_Add_Confirm_Yes")}##emevdMergeAddYes"))
        {
            AddFiles();
            ImGui.CloseCurrentPopup();
        }

        ImGui.SameLine();

        if (ImGui.Button($"{LOC.Get("EMEVD_Merge_Add_Confirm_No")}##emevdMergeAddNo"))
            ImGui.CloseCurrentPopup();

        ImGui.EndPopup();
    }

    private void DisplayFileList(List<EmevdMergeFilePlan> plans)
    {
        var height = Math.Min(plans.Count, 6) * ImGui.GetFrameHeightWithSpacing() + ImGui.GetStyle().WindowPadding.Y * 2;
        ImGui.BeginChild("emevdMergeFiles", new Vector2(0, height), ImGuiChildFlags.Borders);

        for (var i = 0; i < plans.Count; i++)
        {
            var plan = plans[i];
            var label = LOC.Get("EMEVD_Merge_File_Row", plan.FileName,
                plan.Count(EmevdMergeKind.Added), plan.Count(EmevdMergeKind.Changed), plan.Count(EmevdMergeKind.Merged),
                plan.Count(EmevdMergeKind.Conflict), plan.Count(EmevdMergeKind.RemovedByThem));

            if (ImGui.Selectable($"{label}##emevdMergeFile{i}", plan == SelectedPlan))
            {
                SelectedPlan = plan;
                SelectedItem = null;
            }
        }

        ImGui.EndChild();
    }

    private void DisplayItems()
    {
        if (SelectedPlan == null)
        {
            GUI.WrappedText(LOC.Get("EMEVD_Merge_Select_File"));
            return;
        }

        if (RowsKey != (SelectedPlan, Filter))
        {
            Rows = SelectedPlan.Items.Where(Matches).ToList();
            RowsKey = (SelectedPlan, Filter);
        }

        if (Rows.Count == 0)
        {
            GUI.WrappedText(LOC.Get("EMEVD_Merge_No_Items"));
            return;
        }

        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable |
                    ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingStretchProp;
        var height = Math.Min(Rows.Count + 1, 14) * ImGui.GetFrameHeightWithSpacing();

        if (!ImGui.BeginTable("emevdMergeItems", 4, flags, new Vector2(0, height)))
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(LOC.Get("EMEVD_Merge_Column_Take"), ImGuiTableColumnFlags.WidthFixed);
        ImGui.TableSetupColumn(LOC.Get("EMEVD_Merge_Column_Entry"), ImGuiTableColumnFlags.WidthStretch, 2f);
        ImGui.TableSetupColumn(LOC.Get("EMEVD_Merge_Column_Kind"), ImGuiTableColumnFlags.WidthStretch, 1f);
        ImGui.TableSetupColumn(LOC.Get("EMEVD_Merge_Column_Notes"), ImGuiTableColumnFlags.WidthStretch, 2f);
        ImGui.TableHeadersRow();

        var clipper = new ImGuiListClipper();
        clipper.Begin(Rows.Count);

        while (clipper.Step())
        {
            for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                DisplayRow(Rows[i], i);
        }

        clipper.End();
        ImGui.EndTable();

        if (NewIdRefused != null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, NewIdRefused);
    }

    private void DisplayRow(EmevdMergeItem item, int i)
    {
        ImGui.TableNextRow();

        // Take: a tick, or Mine / Theirs (/ New ID) for a conflict
        ImGui.TableNextColumn();

        if (item.Kind == EmevdMergeKind.Conflict)
        {
            ChoiceRadio(item, EmevdMergeChoice.Mine, "EMEVD_Merge_Choice_Mine", i);
            ImGui.SameLine();
            ChoiceRadio(item, EmevdMergeChoice.Theirs, "EMEVD_Merge_Choice_Theirs", i);

            if (item.CanTakeAsNewId)
            {
                ImGui.SameLine();
                ChoiceRadio(item, EmevdMergeChoice.NewID, "EMEVD_Merge_Choice_New_ID", i);

                if (item.Choice == EmevdMergeChoice.NewID)
                {
                    ImGui.SameLine();
                    NewIdField(item, i);
                }
            }
        }
        else
        {
            var included = item.Included;

            if (ImGui.Checkbox($"##emevdMergeItemTick{i}", ref included))
            {
                if (included)
                    EmevdMergeLinks.Include(item);
                else
                    item.Included = false;
            }

            if (item.Kind == EmevdMergeKind.RemovedByThem && item.MineChanged)
                GUI.Tooltip(LOC.Get("EMEVD_Merge_Removed_Mine_Changed_TT"));
            else if (!item.Included && item.NeededBy.Any(n => n.TakesTheirs))
                GUI.Tooltip(LOC.Get("EMEVD_Merge_Needed_Unticked_TT"));
        }

        // Entry: click to show it in the editor and the lines below
        ImGui.TableNextColumn();

        if (ImGui.Selectable($"{EntryLabel(item)}##emevdMergeEntry{i}", item == SelectedItem))
        {
            SelectedItem = item;
            Jump(item);
        }

        GUI.Tooltip(LOC.Get("EMEVD_Merge_Entry_TT", item.Path));

        // Kind
        ImGui.TableNextColumn();
        ImGui.TextUnformatted(LOC.Get($"EMEVD_Merge_Kind_{item.Kind}"));

        if (item.Reason != null)
            GUI.Tooltip(LOC.Get($"EMEVD_Merge_Reason_{item.Reason}"));

        // Notes: dependencies and warnings
        ImGui.TableNextColumn();
        var notes = Notes(item);
        ImGui.TextUnformatted(Shorten(notes));
        if (notes.Length > 60)
            GUI.Tooltip(notes);
    }

    private static void ChoiceRadio(EmevdMergeItem item, EmevdMergeChoice choice, string locKey, int i)
    {
        if (ImGui.RadioButton($"{LOC.Get(locKey)}##emevdMergeChoice{(int)choice}_{i}", item.Choice == choice))
            item.Choice = choice;

        GUI.Tooltip(LOC.Get($"{locKey}_TT"));
    }

    /// <summary>The new ID, typed and applied when the field is left (refused when the ID isn't free)</summary>
    private void NewIdField(EmevdMergeItem item, int i)
    {
        if (!NewIdText.TryGetValue(item, out var text))
            text = item.NewID >= 0 ? item.NewID.ToString(CultureInfo.InvariantCulture) : "";

        ImGui.SetNextItemWidth(110);
        if (ImGui.InputText($"##emevdMergeNewId{i}", ref text, 16))
            NewIdText[item] = text;

        if (GUI.InputCommitted())
        {
            NewIdText.Remove(item);

            if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) &&
                EmevdMergeLinks.IsNewIdFree(Analysis, item, id))
            {
                item.NewID = id;
                NewIdRefused = null;
            }
            else
            {
                NewIdRefused = LOC.Get("EMEVD_Merge_New_ID_Refused", text, item.Path);
            }
        }

        GUI.Tooltip(LOC.Get("EMEVD_Merge_New_ID_TT"));
    }

    private string Notes(EmevdMergeItem item)
    {
        var notes = new List<string>();

        if (item.Level == EmevdMergeLevel.Lines)
            notes.Add(LOC.Get("EMEVD_Merge_Note_Hunk", item.HunkIndex + 1, item.Parent?.HunkItems.Count ?? 0));

        if (item.Needs.Count > 0)
            notes.Add(LOC.Get("EMEVD_Merge_Note_Needs", string.Join(", ", item.Needs.Select(n => n.Path))));

        if (item.NeededBy.Count > 0)
            notes.Add(LOC.Get("EMEVD_Merge_Note_Needed_By", string.Join(", ", item.NeededBy.Select(n => n.Path))));

        if (item.CanTakeAsNewId && item.NewID < 0)
            notes.Add(LOC.Get("EMEVD_Merge_Note_No_Free_ID"));

        notes.AddRange(item.Warnings.Select(w => LOC.Get("EMEVD_Merge_Note_Warning", w)));

        return string.Join("; ", notes);
    }

    private bool Matches(EmevdMergeItem item) => Filter switch
    {
        EmevdMergeFilter.Added => item.Kind == EmevdMergeKind.Added,
        EmevdMergeFilter.Changed => item.Kind == EmevdMergeKind.Changed,
        EmevdMergeFilter.Merged => item.Kind == EmevdMergeKind.Merged || item.Level == EmevdMergeLevel.Lines,
        EmevdMergeFilter.Conflicts => item.Kind == EmevdMergeKind.Conflict,
        EmevdMergeFilter.Unresolved => IsUnresolved(item),
        EmevdMergeFilter.Removed => item.Kind == EmevdMergeKind.RemovedByThem,
        _ => true
    };

    private static bool IsUnresolved(EmevdMergeItem item) =>
        item.Included && item.Kind == EmevdMergeKind.Conflict && item.Choice == EmevdMergeChoice.Unresolved;

    private static string FilterName(EmevdMergeFilter filter) => LOC.Get($"EMEVD_Merge_Filter_{filter}");

    /// <summary>Keep All Mine / Take All Theirs (never Take as new ID: that's a choice per item)</summary>
    private void SetAllConflicts(EmevdMergeChoice choice)
    {
        foreach (var item in Analysis.Items.Where(i => i.Kind == EmevdMergeKind.Conflict))
            item.Choice = choice;
    }

    private string EntryLabel(EmevdMergeItem item)
    {
        var ev = (item.Mine ?? item.Theirs ?? item.Vanilla) as EMEVD.Event;
        var name = ev != null ? EmevdFormat.EventLabel(ev) : item.EventID.ToString(CultureInfo.InvariantCulture);

        return item.Level switch
        {
            EmevdMergeLevel.File => item.FileName,
            EmevdMergeLevel.Properties => LOC.Get("EMEVD_Merge_Entry_Properties"),
            EmevdMergeLevel.Header => LOC.Get("EMEVD_Merge_Entry_Header", name),
            EmevdMergeLevel.Body => LOC.Get("EMEVD_Merge_Entry_Body", name),
            EmevdMergeLevel.Lines => LOC.Get("EMEVD_Merge_Entry_Lines", name, item.HunkIndex + 1),
            _ => name
        };
    }

    private static string Shorten(string text) => text.Length > 60 ? text[..57] + "..." : text;

    #endregion

    #region Detail

    /// <summary>The selected item's event on each side as lines, and a merged body as it would go in</summary>
    private void DisplayDetail()
    {
        var item = SelectedItem;
        if (item == null || item.Level is EmevdMergeLevel.File or EmevdMergeLevel.Properties)
            return;

        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("EMEVD_Merge_Detail_Header", item.Path), LOC.Get("EMEVD_Merge_Detail_Header_TT"));

        var sides = new[] { item.Vanilla as EMEVD.Event, item.Mine as EMEVD.Event, item.Theirs as EMEVD.Event };
        var vanillaLines = sides[0] != null ? Lines(sides[0]) : null;

        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.Resizable | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingStretchSame;
        var longest = sides.Where(s => s != null).Select(s => s.Instructions.Count).DefaultIfEmpty(0).Max();
        var height = Math.Min(longest + 2, 18) * ImGui.GetTextLineHeightWithSpacing();

        if (ImGui.BeginTable("emevdMergeDetail", 3, flags, new Vector2(0, height)))
        {
            ImGui.TableSetupScrollFreeze(0, 1);
            ImGui.TableSetupColumn(LOC.Get("EMEVD_Merge_Column_Vanilla"));
            ImGui.TableSetupColumn(LOC.Get("EMEVD_Merge_Column_Mine"));
            ImGui.TableSetupColumn(LOC.Get("EMEVD_Merge_Column_Theirs"));
            ImGui.TableHeadersRow();
            ImGui.TableNextRow();

            for (var s = 0; s < 3; s++)
            {
                ImGui.TableNextColumn();

                if (sides[s] == null)
                {
                    ImGui.TextUnformatted(LOC.Get("EMEVD_Merge_Absent"));
                    continue;
                }

                ImGui.TextUnformatted(LOC.Get("EMEVD_Merge_Rest", EmevdFormat.RestBehavior(sides[s].RestBehavior)));

                // "+" marks a line the game's event doesn't have (text only: colour is reserved for vanilla state)
                foreach (var line in Lines(sides[s]))
                    ImGui.TextUnformatted(s > 0 && vanillaLines != null && !vanillaLines.Contains(line) ? $"+ {line}" : $"  {line}");
            }

            ImGui.EndTable();
        }

        var merged = item.Kind == EmevdMergeKind.Merged ? item : item.Parent;
        if (merged == null)
            return;

        var choices = string.Join(",", merged.HunkItems.Select(h => $"{h.Included}{h.Choice}"));
        if (MergedKey != (merged, choices))
        {
            var body = merged.BuildMerged(out var failure);
            MergedText = body != null ? Lines(body) : null;
            MergedFailure = failure;
            MergedKey = (merged, choices);
        }

        GUI.Spacer();
        ImGui.TextUnformatted(LOC.Get("EMEVD_Merge_Result_Header"));
        GUI.Tooltip(LOC.Get("EMEVD_Merge_Result_Header_TT"));

        if (MergedText == null)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_Merge_Result_Failed", LOC.Get($"EMEVD_Merge_Reason_{MergedFailure}")));
            return;
        }

        var resultHeight = Math.Min(MergedText.Count + 1, 16) * ImGui.GetTextLineHeightWithSpacing();
        ImGui.BeginChild("emevdMergeResult", new Vector2(0, resultHeight), ImGuiChildFlags.Borders);
        foreach (var line in MergedText)
            ImGui.TextUnformatted(line);
        ImGui.EndChild();
    }

    /// <summary>An event's lines as text: the instruction's name and its args (a parameter-written arg as its slot)</summary>
    private List<string> Lines(EMEVD.Event ev)
    {
        if (LineText.TryGetValue(ev, out var cached))
            return cached;

        var script = EmevdScript.Build(Catalog, ev);
        var lines = new List<string>(script.Lines.Count);

        foreach (var line in script.Lines)
        {
            string args;

            if (!line.Decoded.Fits)
            {
                args = EmevdFormat.Hex(line.Instr.ArgData);
            }
            else
            {
                args = string.Join(", ", line.Decoded.Args.Select(a =>
                    line.Params.TryGetValue(a.Offset, out var p) ? EmevdScript.SlotName(p.SourceStartByte, p.ByteCount) : EmevdFormat.Value(Catalog, a)));
            }

            lines.Add($"{line.Index,3} {line.Name}({args})");
        }

        LineText[ev] = lines;
        return lines;
    }

    #endregion

    #region Jump

    /// <summary>Shows the item's file and event in the editor</summary>
    private void Jump(EmevdMergeItem item)
    {
        if (SelectedPlan == null || !Analysis.TargetOf.TryGetValue(SelectedPlan, out var target) || target?.Tag is not EmevdFileWrapper file)
            return;

        View.Selection.SelectFile(file);

        if (item.EventID < 0 || !file.EnsureLoaded())
            return;

        var ev = file.FindEvent(item.EventID);
        if (ev == null)
            return;

        View.Selection.SelectEvent(ev);
        View.Selection.ScrollToEvent = true;
    }

    #endregion

    #region Analyse / Apply

    private bool HasSource => CurrentSourceType switch
    {
        EmevdMergeSourceType.ModFolder => Directory.Exists(FolderPath),
        EmevdMergeSourceType.File => File.Exists(FilePath),
        _ => OtherProject != null
    };

    private void Analyse()
    {
        if (!HasSource || Analyser.IsAnalysing)
            return;

        ClearPlan();

        var options = new EmevdMergeOptions
        {
            ConflictMode = (EmevdMergeConflictMode)Settings.EmevdEditor_Merge_Conflict_Mode,
            IncludeRemovals = Settings.EmevdEditor_Merge_Include_Removals,
            MergeLines = Settings.EmevdEditor_Merge_Lines
        };

        var path = CurrentSourceType == EmevdMergeSourceType.ModFolder ? FolderPath : FilePath;

        Analyser.Start(new EmevdMergeRequest(CurrentSourceType, OtherProject, path, options));
    }

    private void OnAnalysed()
    {
        SelectedPlan = Analysis?.Plans.FirstOrDefault(p => Analysis.TargetOf[p] != null);
        SelectedItem = null;
        RowsKey = (null, EmevdMergeFilter.All);
        AddTicks.Clear();
        NewIdText.Clear();
        NewIdRefused = null;
        LastReport = null;
    }

    private void Apply()
    {
        if (Analysis == null)
            return;

        LastReport = EmevdMergeApplier.Apply(View, Analysis, Analyser.Source?.Name ?? "");
        LastReportWasAdd = false;

        ClearPlan(keepReport: true);
    }

    private void AddFiles()
    {
        if (Analyser.Source == null || AddTicks.Count == 0)
            return;

        LastReport = EmevdMergeApplier.AddFiles(Project, Analyser.Source, AddTicks.ToList());
        LastReportWasAdd = true;

        // The added files are this project's now: analysed again they merge like the others
        ClearPlan(keepReport: true);
    }

    private void ClearPlan(bool keepReport = false)
    {
        Analyser.Clear();

        SelectedPlan = null;
        SelectedItem = null;
        Rows = new();
        RowsKey = (null, EmevdMergeFilter.All);
        AddTicks.Clear();
        NewIdText.Clear();
        NewIdRefused = null;
        LineText.Clear();
        MergedKey = (null, null);
        MergedText = null;

        if (!keepReport)
            LastReport = null;
    }

    #endregion
}
