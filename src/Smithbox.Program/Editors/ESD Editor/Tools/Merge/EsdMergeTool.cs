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

namespace StudioCore.Editors.EsdEditor;

/// <summary>Which items the review lists</summary>
public enum EsdMergeFilter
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
/// The Merge section of the ESD Editor's Tools window (Claude/Documentation/ESD Merge Plan.md §8): pick a source,
/// Analyse (on a worker, <see cref="EsdMergeAnalyser"/>), review per container and per item with a choice per conflict
/// (Mine, Theirs, or for an entry machine both added, Theirs under a new ID), then Apply as one undo step in this
/// view's history. Containers only the other side has can be added to the project. Entry text is never coloured:
/// colour is reserved for vanilla state.
/// </summary>
public class EsdMergeTool
{
    private readonly EsdEditorView View;
    private readonly ProjectEntry Project;

    // Source choice
    private ProjectEntry OtherProject;
    private string FolderPath = "";
    private string FilePath = "";

    // Review
    private EsdMergeContainerPlan SelectedContainer;
    private EsdMergeItem SelectedItem;
    private EsdMergeFilter Filter = EsdMergeFilter.All;
    private EsdMergeApplyReport LastReport;
    private bool LastReportWasAdd;
    private bool ShowProblems;

    private List<EsdMergeItem> Rows = new();
    private (EsdMergeContainerPlan, EsdMergeFilter) RowsKey;

    // The plan each item belongs to (new IDs are checked against it)
    private readonly Dictionary<EsdMergeItem, EsdMergePlan> PlanOf = new(ReferenceEqualityComparer.Instance);

    // The new-ID field being typed in, by item; applied when the field is left
    private readonly Dictionary<EsdMergeItem, string> NewIdText = new(ReferenceEqualityComparer.Instance);
    private string NewIdRefused;

    // A state's text, per state object
    private readonly Dictionary<ESD.State, List<string>> StateText = new(ReferenceEqualityComparer.Instance);

    // The merged result shown for a Merged item, rebuilt when its choices change
    private (EsdMergeItem Item, string Choices) MergedKey;
    private List<string> MergedText;

    private readonly HashSet<EsdMergeSourceContainer> AddTicks = new(ReferenceEqualityComparer.Instance);
    private bool OpenAddConfirm;

    private bool FocusNext;

    public EsdMergeTool(EsdEditorView view)
    {
        View = view;
        Project = view.Project;

        View.MergeAnalyser.Finished += OnAnalysed;
    }

    private EsdMergeAnalyser Analyser => View.MergeAnalyser;
    private EsdMergeAnalysisResult Analysis => Analyser.Result;

    private static EsdEditorSettings Settings => CFG.Current.EsdEditor;

    #region Display

    /// <summary>Merge from File (File menu): pick a binder or .esd, show this section with it as the source, and analyse it</summary>
    public void MergeFromFile()
    {
        if (!PlatformUtils.Instance.OpenFileDialog(LOC.Get("ESD_Merge_From_File_Action"), Array.Empty<string>(),
                Settings.EsdEditor_Merge_Last_Folder, out var path) || string.IsNullOrEmpty(path))
            return;

        Settings.EsdEditor_Merge_Last_Folder = Path.GetDirectoryName(path) ?? "";
        Settings.EsdEditor_Merge_Source_Type = (int)EsdMergeSourceType.File;
        FilePath = path;

        ClearPlan();

        CFG.Current.Interface.Interface_EsdEditor_ToolWindow = true;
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

        if (!ToolSections.Header($"{LOC.Get("ESD_Merge_Header")}##esdMergeHeader"))
            return;

        ImGui.BeginChild("EsdMergeSection", ImGuiChildFlags.Borders);

        GUI.WrappedText(LOC.Get("ESD_Merge_Hint"));

        DisplaySource();
        DisplayOptions();
        DisplayActions();

        if (Analysis != null)
            DisplayPlan();

        DisplayAddConfirm();

        ImGui.EndChild();
    }

    private static EsdMergeSourceType CurrentSourceType => (EsdMergeSourceType)Settings.EsdEditor_Merge_Source_Type;

    private void DisplaySource()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("ESD_Merge_Source_Header"), LOC.Get("ESD_Merge_Source_Header_TT"));

        SourceRadio(EsdMergeSourceType.Project, "ESD_Merge_Source_Project");
        ImGui.SameLine();
        SourceRadio(EsdMergeSourceType.ModFolder, "ESD_Merge_Source_Folder");
        ImGui.SameLine();
        SourceRadio(EsdMergeSourceType.File, "ESD_Merge_Source_File");

        switch (CurrentSourceType)
        {
            case EsdMergeSourceType.ModFolder:
                PathPicker(FolderPath, "ESD_Merge_Browse_Folder", BrowseFolder);
                break;

            case EsdMergeSourceType.File:
                PathPicker(FilePath, "ESD_Merge_Browse_File", BrowseFile);
                break;

            default:
                DisplayProjectList();
                break;
        }
    }

    private void SourceRadio(EsdMergeSourceType type, string locKey)
    {
        if (ImGui.RadioButton($"{LOC.Get(locKey)}##esdMergeSource{(int)type}", CurrentSourceType == type) && CurrentSourceType != type)
        {
            Settings.EsdEditor_Merge_Source_Type = (int)type;
            ClearPlan();
        }

        GUI.Tooltip(LOC.Get($"{locKey}_TT"));
    }

    private static void PathPicker(string path, string locKey, Action browse)
    {
        if (ImGui.Button($"{LOC.Get(locKey)}##esdMergeBrowse"))
            browse();

        GUI.Tooltip(LOC.Get($"{locKey}_TT"));
        ImGui.SameLine();

        // Unformatted: a path can hold '%'
        ImGui.TextUnformatted(string.IsNullOrEmpty(path) ? LOC.Get("ESD_Merge_No_Path") : path);
    }

    private void BrowseFolder()
    {
        if (PlatformUtils.Instance.OpenFolderDialog(LOC.Get("ESD_Merge_Browse_Folder"), out var path, Settings.EsdEditor_Merge_Last_Folder) &&
            !string.IsNullOrEmpty(path) && path != FolderPath)
        {
            FolderPath = path;
            Settings.EsdEditor_Merge_Last_Folder = path;
            ClearPlan();
        }
    }

    private void BrowseFile()
    {
        if (PlatformUtils.Instance.OpenFileDialog(LOC.Get("ESD_Merge_Browse_File"), Array.Empty<string>(),
                Settings.EsdEditor_Merge_Last_Folder, out var path) && !string.IsNullOrEmpty(path) && path != FilePath)
        {
            FilePath = path;
            Settings.EsdEditor_Merge_Last_Folder = Path.GetDirectoryName(path) ?? "";
            ClearPlan();
        }
    }

    private void DisplayProjectList()
    {
        ImGui.BeginChild("esdMergeProjects", new Vector2(0, 120), ImGuiChildFlags.Borders);

        var shown = 0;

        foreach (var proj in Smithbox.Orchestrator.Projects)
        {
            if (proj == null || proj == Project || proj.Descriptor.ProjectType != Project.Descriptor.ProjectType)
                continue;

            if (ImGui.Selectable($"{proj.Descriptor.ProjectName}##esdMergeProject{shown}", proj == OtherProject) && proj != OtherProject)
            {
                OtherProject = proj;
                ClearPlan();
            }

            shown++;
        }

        if (shown == 0)
            GUI.WrappedText(LOC.Get("ESD_Merge_No_Projects"));

        ImGui.EndChild();
    }

    private void DisplayOptions()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("ESD_Merge_Options_Header"), LOC.Get("ESD_Merge_Options_Header_TT"));

        ImGui.TextUnformatted(LOC.Get("ESD_Merge_Conflict_Label"));
        GUI.Tooltip(LOC.Get("ESD_Merge_Conflict_Label_TT"));

        ConflictRadio(EsdMergeConflictMode.KeepMine, "ESD_Merge_Conflict_Keep_Mine");
        ImGui.SameLine();
        ConflictRadio(EsdMergeConflictMode.TakeTheirs, "ESD_Merge_Conflict_Take_Theirs");
        ImGui.SameLine();
        ConflictRadio(EsdMergeConflictMode.AskEach, "ESD_Merge_Conflict_Ask_Each");

        var removals = Settings.EsdEditor_Merge_Include_Removals;
        if (ImGui.Checkbox($"{LOC.Get("ESD_Merge_Include_Removals")}##esdMergeRemovals", ref removals))
        {
            Settings.EsdEditor_Merge_Include_Removals = removals;
            ClearPlan();
        }

        GUI.Tooltip(LOC.Get("ESD_Merge_Include_Removals_TT"));

        var lists = Settings.EsdEditor_Merge_Lists;
        if (ImGui.Checkbox($"{LOC.Get("ESD_Merge_Lists")}##esdMergeLists", ref lists))
        {
            Settings.EsdEditor_Merge_Lists = lists;
            ClearPlan();
        }

        GUI.Tooltip(LOC.Get("ESD_Merge_Lists_TT"));
    }

    private void ConflictRadio(EsdMergeConflictMode mode, string locKey)
    {
        var current = (EsdMergeConflictMode)Settings.EsdEditor_Merge_Conflict_Mode;

        if (ImGui.RadioButton($"{LOC.Get(locKey)}##esdMergeConflict{(int)mode}", current == mode) && current != mode)
        {
            Settings.EsdEditor_Merge_Conflict_Mode = (int)mode;
            ClearPlan();
        }

        GUI.Tooltip(LOC.Get($"{locKey}_TT"));
    }

    private void DisplayActions()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("ESD_Merge_Actions_Header"), "");

        if (Analyser.IsAnalysing)
        {
            GUI.WrappedText(LOC.Get("ESD_Merge_Analysing"));
            return;
        }

        var unresolved = Analysis?.Items.Count(IsUnresolved) ?? 0;
        var canApply = Analysis != null && Analysis.Items.Any(i =>
                           i.TakesTheirs || (i.Included && i.Kind == EsdMergeKind.RemovedByThem)) && unresolved == 0;

        GUI.ConditionalMultiButtonInput("esdMergeActions",
            "esdMergeAnalyse", LOC.Get("ESD_Merge_Analyse"), LOC.Get("ESD_Merge_Analyse_TT"),
            Analyse, HasSource,

            "esdMergeApply", LOC.Get("ESD_Merge_Apply"), LOC.Get("ESD_Merge_Apply_TT"),
            Apply, canApply,

            "esdMergeClear", LOC.Get("ESD_Merge_Clear"), LOC.Get("ESD_Merge_Clear_TT"),
            () => ClearPlan(), Analysis != null);

        if (unresolved > 0)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ESD_Merge_Unresolved_Hint", unresolved));

        if (Analysis != null)
            GUI.WrappedText(LOC.Get("ESD_Merge_Undo_Hint"));

        if (Analyser.Error != null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ESD_Merge_Analysis_Failed", Analyser.Error));

        if (LastReport != null)
            DisplayReport();
    }

    private void DisplayReport()
    {
        GUI.WrappedText(LastReportWasAdd
            ? LOC.Get("ESD_Merge_Report_Added", LastReport.Added)
            : LOC.Get("ESD_Merge_Report_Applied", LastReport.Applied, LastReport.Containers));

        ReportLine(LastReport.Stale, "ESD_Merge_Report_Stale", LastReport.StaleItems);
        ReportLine(LastReport.Failed, "ESD_Merge_Report_Failed", LastReport.FailedItems);
        ReportLine(LastReport.Warnings.Count, "ESD_Merge_Report_Warnings", LastReport.Warnings);
        ReportLine(LastReport.Problems.Count, "ESD_Merge_Report_Problems", LastReport.Problems.Select(EsdMergeSources.Describe).ToList());
    }

    private static void ReportLine(int count, string locKey, IReadOnlyList<string> lines)
    {
        if (count == 0)
            return;

        GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get(locKey, count));
        GUI.Tooltip(string.Join("\n", lines.Take(30)) + (lines.Count > 30 ? "\n" + LOC.Get("ESD_Merge_More", lines.Count - 30) : ""));
    }

    #endregion

    #region Plan

    private void DisplayPlan()
    {
        var a = Analysis;
        var items = a.Items.ToList();

        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("ESD_Merge_Plan_Header"), LOC.Get("ESD_Merge_Plan_Header_TT"));

        GUI.WrappedText(LOC.Get("ESD_Merge_Plan_Summary", Analyser.Source?.Name ?? "", a.Containers.Count,
            items.Count(i => i.Kind == EsdMergeKind.Added),
            items.Count(i => i.Kind == EsdMergeKind.Changed),
            items.Count(i => i.Kind == EsdMergeKind.Merged),
            items.Count(i => i.Kind == EsdMergeKind.Conflict),
            items.Count(i => i.Kind == EsdMergeKind.RemovedByThem),
            a.Identical));

        DisplayProblems(a);
        DisplayUnmatched(a);

        if (a.Containers.Count == 0)
        {
            GUI.WrappedText(LOC.Get("ESD_Merge_Plan_Empty"));
            return;
        }

        GUI.MultiButtonInput("esdMergeBulk",
            "esdMergeKeepAll", LOC.Get("ESD_Merge_Keep_All_Mine"), LOC.Get("ESD_Merge_Keep_All_Mine_TT"),
            () => SetAllConflicts(EsdMergeChoice.Mine),

            "esdMergeTakeAll", LOC.Get("ESD_Merge_Take_All_Theirs"), LOC.Get("ESD_Merge_Take_All_Theirs_TT"),
            () => SetAllConflicts(EsdMergeChoice.Theirs));

        ImGui.SetNextItemWidth(220);
        if (ImGui.BeginCombo("##esdMergeFilter", FilterName(Filter)))
        {
            foreach (var filter in Enum.GetValues<EsdMergeFilter>())
            {
                if (ImGui.Selectable(FilterName(filter), filter == Filter))
                    Filter = filter;
            }

            ImGui.EndCombo();
        }

        GUI.Tooltip(LOC.Get("ESD_Merge_Filter_TT"));

        DisplayContainerList(a.Containers);
        DisplayItems();
        DisplayDetail();
    }

    private void DisplayProblems(EsdMergeAnalysisResult a)
    {
        var problems = a.Problems
            .Concat(a.Containers.SelectMany(c => c.Problems))
            .Concat(a.Containers.SelectMany(c => c.Plans).SelectMany(p => p.Problems))
            .ToList();
        if (problems.Count == 0)
            return;

        GUI.ConditionalHeader(LOC.Get("ESD_Merge_Problems_Header", problems.Count), LOC.Get("ESD_Merge_Problems_Header_TT"), ref ShowProblems);

        if (!ShowProblems)
            return;

        foreach (var problem in problems.Take(50))
            GUI.WrappedText(EsdMergeSources.Describe(problem));

        if (problems.Count > 50)
            GUI.WrappedText(LOC.Get("ESD_Merge_More", problems.Count - 50));
    }

    /// <summary>Containers only the other side has, each with a tick for Add Files</summary>
    private void DisplayUnmatched(EsdMergeAnalysisResult a)
    {
        if (a.Unmatched.Count == 0)
            return;

        GUI.Spacer();
        ImGui.TextUnformatted(LOC.Get("ESD_Merge_Unmatched", a.Unmatched.Count));
        GUI.Tooltip(LOC.Get("ESD_Merge_Unmatched_TT"));

        var height = Math.Min(a.Unmatched.Count, 6) * ImGui.GetFrameHeightWithSpacing() + ImGui.GetStyle().WindowPadding.Y * 2;
        ImGui.BeginChild("esdMergeUnmatched", new Vector2(0, height), ImGuiChildFlags.Borders);

        for (var i = 0; i < a.Unmatched.Count; i++)
        {
            var container = a.Unmatched[i];
            var ticked = AddTicks.Contains(container);

            if (ImGui.Checkbox($"##esdMergeAddTick{i}", ref ticked))
            {
                if (ticked)
                    AddTicks.Add(container);
                else
                    AddTicks.Remove(container);
            }

            ImGui.SameLine();
            ImGui.TextUnformatted(container.Path);
        }

        ImGui.EndChild();

        if (GUI.ExplainedButton($"{LOC.Get("ESD_Merge_Add_Files", AddTicks.Count)}##esdMergeAdd",
                LOC.Get("ESD_Merge_Add_Files_TT"), AddTicks.Count > 0))
        {
            OpenAddConfirm = true;
        }
    }

    private void DisplayAddConfirm()
    {
        var title = $"{LOC.Get("ESD_Merge_Add_Confirm_Title")}##esdMergeAddConfirm";

        if (OpenAddConfirm)
        {
            ImGui.OpenPopup(title);
            OpenAddConfirm = false;
        }

        if (!ImGui.BeginPopupModal(title, ImGuiWindowFlags.AlwaysAutoResize))
            return;

        ImGui.TextUnformatted(LOC.Get("ESD_Merge_Add_Confirm_Text", AddTicks.Count));

        foreach (var c in AddTicks.Take(15))
            ImGui.TextUnformatted($"  {c.Path}");

        if (AddTicks.Count > 15)
            ImGui.TextUnformatted(LOC.Get("ESD_Merge_More", AddTicks.Count - 15));

        GUI.Spacer();

        if (ImGui.Button($"{LOC.Get("ESD_Merge_Add_Confirm_Yes")}##esdMergeAddYes"))
        {
            AddFiles();
            ImGui.CloseCurrentPopup();
        }

        ImGui.SameLine();

        if (ImGui.Button($"{LOC.Get("ESD_Merge_Add_Confirm_No")}##esdMergeAddNo"))
            ImGui.CloseCurrentPopup();

        ImGui.EndPopup();
    }

    private void DisplayContainerList(List<EsdMergeContainerPlan> containers)
    {
        var height = Math.Min(containers.Count, 6) * ImGui.GetFrameHeightWithSpacing() + ImGui.GetStyle().WindowPadding.Y * 2;
        ImGui.BeginChild("esdMergeContainers", new Vector2(0, height), ImGuiChildFlags.Borders);

        for (var i = 0; i < containers.Count; i++)
        {
            var c = containers[i];
            var items = c.Items.ToList();
            var label = LOC.Get("ESD_Merge_Container_Row", c.Name,
                items.Count(e => e.Kind == EsdMergeKind.Added), items.Count(e => e.Kind == EsdMergeKind.Changed),
                items.Count(e => e.Kind == EsdMergeKind.Merged), items.Count(e => e.Kind == EsdMergeKind.Conflict),
                items.Count(e => e.Kind == EsdMergeKind.RemovedByThem));

            if (ImGui.Selectable($"{label}##esdMergeContainer{i}", c == SelectedContainer))
            {
                SelectedContainer = c;
                SelectedItem = null;
            }
        }

        ImGui.EndChild();
    }

    private void DisplayItems()
    {
        if (SelectedContainer == null)
        {
            GUI.WrappedText(LOC.Get("ESD_Merge_Select_Container"));
            return;
        }

        if (RowsKey != (SelectedContainer, Filter))
        {
            Rows = SelectedContainer.Items.Where(Matches).ToList();
            RowsKey = (SelectedContainer, Filter);
        }

        if (Rows.Count == 0)
        {
            GUI.WrappedText(LOC.Get("ESD_Merge_No_Items"));
            return;
        }

        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable |
                    ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingStretchProp;
        var height = Math.Min(Rows.Count + 1, 14) * ImGui.GetFrameHeightWithSpacing();

        if (!ImGui.BeginTable("esdMergeItems", 4, flags, new Vector2(0, height)))
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(LOC.Get("ESD_Merge_Column_Take"), ImGuiTableColumnFlags.WidthFixed);
        ImGui.TableSetupColumn(LOC.Get("ESD_Merge_Column_Entry"), ImGuiTableColumnFlags.WidthStretch, 2f);
        ImGui.TableSetupColumn(LOC.Get("ESD_Merge_Column_Kind"), ImGuiTableColumnFlags.WidthStretch, 1f);
        ImGui.TableSetupColumn(LOC.Get("ESD_Merge_Column_Notes"), ImGuiTableColumnFlags.WidthStretch, 2f);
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

    private void DisplayRow(EsdMergeItem item, int i)
    {
        ImGui.TableNextRow();

        // Take: a tick, or Mine / Theirs (/ New ID) for a conflict
        ImGui.TableNextColumn();

        if (item.Kind == EsdMergeKind.Conflict)
        {
            ChoiceRadio(item, EsdMergeChoice.Mine, "ESD_Merge_Choice_Mine", i);
            ImGui.SameLine();
            ChoiceRadio(item, EsdMergeChoice.Theirs, "ESD_Merge_Choice_Theirs", i);

            if (item.CanTakeAsNewId)
            {
                ImGui.SameLine();
                ChoiceRadio(item, EsdMergeChoice.NewID, "ESD_Merge_Choice_New_ID", i);

                if (item.Choice == EsdMergeChoice.NewID)
                {
                    ImGui.SameLine();
                    NewIdField(item, i);
                }
            }
        }
        else
        {
            var included = item.Included;

            if (ImGui.Checkbox($"##esdMergeItemTick{i}", ref included))
            {
                if (included)
                    EsdMergeLinks.Include(item);
                else
                    item.Included = false;
            }

            if (item.Kind == EsdMergeKind.RemovedByThem && item.MineChanged)
                GUI.Tooltip(LOC.Get("ESD_Merge_Removed_Mine_Changed_TT"));
            else if (!item.Included && item.NeededBy.Any(n => n.TakesTheirs))
                GUI.Tooltip(LOC.Get("ESD_Merge_Needed_Unticked_TT"));

            // The talk-list slot fix, on a merged state that puts two entries on one slot (D5)
            if (item.Kind == EsdMergeKind.Merged && item.Warnings.Any(w => w.StartsWith("Duplicate_Talk_List_Index", StringComparison.Ordinal)))
            {
                ImGui.SameLine();
                var fix = item.FixTalkListSlots;
                if (ImGui.Checkbox($"{LOC.Get("ESD_Merge_Fix_Slots")}##esdMergeFixSlots{i}", ref fix))
                    item.FixTalkListSlots = fix;
                GUI.Tooltip(LOC.Get("ESD_Merge_Fix_Slots_TT"));
            }
        }

        // Entry: click to show it in the editor and its states below
        ImGui.TableNextColumn();

        if (ImGui.Selectable($"{EntryLabel(item)}##esdMergeEntry{i}", item == SelectedItem))
        {
            SelectedItem = item;
            Jump(item);
        }

        GUI.Tooltip(LOC.Get("ESD_Merge_Entry_TT", item.Path));

        // Kind
        ImGui.TableNextColumn();
        ImGui.TextUnformatted(LOC.Get($"ESD_Merge_Kind_{item.Kind}"));

        if (item.Reason != null)
            GUI.Tooltip(LOC.Get($"ESD_Merge_Reason_{item.Reason}"));

        // Notes
        ImGui.TableNextColumn();
        var notes = Notes(item);
        ImGui.TextUnformatted(Shorten(notes));
        if (notes.Length > 60)
            GUI.Tooltip(notes);
    }

    private static void ChoiceRadio(EsdMergeItem item, EsdMergeChoice choice, string locKey, int i)
    {
        if (ImGui.RadioButton($"{LOC.Get(locKey)}##esdMergeChoice{(int)choice}_{i}", item.Choice == choice))
            item.Choice = choice;

        GUI.Tooltip(LOC.Get($"{locKey}_TT"));
    }

    /// <summary>The new machine ID, typed and applied when the field is left (refused when the ID isn't free)</summary>
    private void NewIdField(EsdMergeItem item, int i)
    {
        if (!NewIdText.TryGetValue(item, out var text))
            text = item.NewID >= 0 ? item.NewID.ToString(CultureInfo.InvariantCulture) : "";

        ImGui.SetNextItemWidth(110);
        if (ImGui.InputText($"##esdMergeNewId{i}", ref text, 16))
            NewIdText[item] = text;

        if (GUI.InputCommitted())
        {
            NewIdText.Remove(item);

            if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) &&
                PlanOf.TryGetValue(item, out var plan) && EsdMergeLinks.IsNewIdFree(plan, item, id))
            {
                item.NewID = id;
                NewIdRefused = null;
            }
            else
            {
                NewIdRefused = LOC.Get("ESD_Merge_New_ID_Refused", text, item.Path);
            }
        }

        GUI.Tooltip(LOC.Get("ESD_Merge_New_ID_TT"));
    }

    private static string Notes(EsdMergeItem item)
    {
        var notes = new List<string>();

        if (item.Level == EsdMergeLevel.Lists)
            notes.Add(LOC.Get("ESD_Merge_Note_Hunk", item.HunkIndex + 1, item.Parent?.HunkItems.Count ?? 0,
                item.Parent?.Lists?.Hunks[item.HunkIndex].Where ?? ""));

        if (item.Renumbered)
            notes.Add(LOC.Get("ESD_Merge_Note_Renumbered", item.NewStateID >= 0 ? item.NewStateID : item.NewMachineID));

        if (item.Needs.Count > 0)
            notes.Add(LOC.Get("ESD_Merge_Note_Needs", string.Join(", ", item.Needs.Select(n => n.Path))));

        if (item.NeededBy.Count > 0)
            notes.Add(LOC.Get("ESD_Merge_Note_Needed_By", string.Join(", ", item.NeededBy.Select(n => n.Path))));

        if (item.CanTakeAsNewId && item.NewID < 0)
            notes.Add(LOC.Get("ESD_Merge_Note_No_Free_ID"));

        notes.AddRange(item.Warnings.Select(w => LOC.Get("ESD_Merge_Note_Warning", w)));

        return string.Join("; ", notes);
    }

    private bool Matches(EsdMergeItem item) => Filter switch
    {
        EsdMergeFilter.Added => item.Kind == EsdMergeKind.Added,
        EsdMergeFilter.Changed => item.Kind == EsdMergeKind.Changed,
        EsdMergeFilter.Merged => item.Kind == EsdMergeKind.Merged || item.Level == EsdMergeLevel.Lists,
        EsdMergeFilter.Conflicts => item.Kind == EsdMergeKind.Conflict,
        EsdMergeFilter.Unresolved => IsUnresolved(item),
        EsdMergeFilter.Removed => item.Kind == EsdMergeKind.RemovedByThem,
        _ => true
    };

    private static bool IsUnresolved(EsdMergeItem item) =>
        item.Included && item.Kind == EsdMergeKind.Conflict && item.Choice == EsdMergeChoice.Unresolved;

    private static string FilterName(EsdMergeFilter filter) => LOC.Get($"ESD_Merge_Filter_{filter}");

    /// <summary>Keep All Mine / Take All Theirs (never Take as new ID: that's a choice per item)</summary>
    private void SetAllConflicts(EsdMergeChoice choice)
    {
        foreach (var item in Analysis.Items.Where(i => i.Kind == EsdMergeKind.Conflict))
            item.Choice = choice;
    }

    private static string EntryLabel(EsdMergeItem item)
    {
        var machine = EsdLayout.MachineLabel(item.MachineID);
        return item.Level switch
        {
            EsdMergeLevel.Esd => LOC.Get("ESD_Merge_Entry_Esd", item.EsdName),
            EsdMergeLevel.Properties => LOC.Get("ESD_Merge_Entry_Properties", item.EsdName),
            EsdMergeLevel.Machine => LOC.Get("ESD_Merge_Entry_Machine", item.EsdName, machine),
            EsdMergeLevel.Lists => LOC.Get("ESD_Merge_Entry_Lists", item.EsdName, machine, item.StateID, item.HunkIndex + 1),
            _ => LOC.Get("ESD_Merge_Entry_State", item.EsdName, machine, item.StateID)
        };
    }

    private static string Shorten(string text) => text.Length > 60 ? text[..57] + "..." : text;

    #endregion

    #region Detail

    private EsdKindCatalog Catalog => SelectedContainer?.Target?.Tag is EsdContainer c ? Project.Handler.EsdData?.Catalog?.For(c.Kind) : null;

    /// <summary>The selected item's state (or machine) on each side as text, and a merged state as it would go in</summary>
    private void DisplayDetail()
    {
        var item = SelectedItem;
        if (item == null || item.Level is EsdMergeLevel.Esd or EsdMergeLevel.Properties)
            return;

        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("ESD_Merge_Detail_Header", item.Path), LOC.Get("ESD_Merge_Detail_Header_TT"));

        var sides = new[] { Text(item.Vanilla), Text(item.Mine), Text(item.Theirs) };
        var vanilla = sides[0];

        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.Resizable | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingStretchSame;
        var longest = sides.Where(s => s != null).Select(s => s.Count).DefaultIfEmpty(0).Max();
        var height = Math.Min(longest + 2, 18) * ImGui.GetTextLineHeightWithSpacing();

        if (ImGui.BeginTable("esdMergeDetail", 3, flags, new Vector2(0, height)))
        {
            ImGui.TableSetupScrollFreeze(0, 1);
            ImGui.TableSetupColumn(LOC.Get("ESD_Merge_Column_Vanilla"));
            ImGui.TableSetupColumn(LOC.Get("ESD_Merge_Column_Mine"));
            ImGui.TableSetupColumn(LOC.Get("ESD_Merge_Column_Theirs"));
            ImGui.TableHeadersRow();
            ImGui.TableNextRow();

            for (var s = 0; s < 3; s++)
            {
                ImGui.TableNextColumn();

                if (sides[s] == null)
                {
                    ImGui.TextUnformatted(LOC.Get("ESD_Merge_Absent"));
                    continue;
                }

                // "+" marks a line the game's state doesn't have (text only: colour is reserved for vanilla state)
                foreach (var line in sides[s])
                    ImGui.TextUnformatted(s > 0 && vanilla != null && !vanilla.Contains(line) ? $"+ {line}" : $"  {line}");
            }

            ImGui.EndTable();
        }

        var merged = item.Kind == EsdMergeKind.Merged ? item : item.Parent;
        if (merged == null)
            return;

        var choices = string.Join(",", merged.HunkItems.Select(h => $"{h.Included}{h.Choice}")) + merged.FixTalkListSlots;
        if (MergedKey != (merged, choices))
        {
            var state = merged.BuildResult();
            MergedText = state != null ? StateLines(state, Catalog) : null;
            MergedKey = (merged, choices);
        }

        GUI.Spacer();
        ImGui.TextUnformatted(LOC.Get("ESD_Merge_Result_Header"));
        GUI.Tooltip(LOC.Get("ESD_Merge_Result_Header_TT"));

        if (MergedText == null)
            return;

        var resultHeight = Math.Min(MergedText.Count + 1, 16) * ImGui.GetTextLineHeightWithSpacing();
        ImGui.BeginChild("esdMergeResult", new Vector2(0, resultHeight), ImGuiChildFlags.Borders);
        foreach (var line in MergedText)
            ImGui.TextUnformatted(line);
        ImGui.EndChild();
    }

    /// <summary>A side's object as text: a state's lines, or a machine's states one after another</summary>
    private List<string> Text(object side)
    {
        switch (side)
        {
            case ESD.State s:
                if (!StateText.TryGetValue(s, out var lines))
                    StateText[s] = lines = StateLines(s, Catalog);
                return lines;

            case Dictionary<long, ESD.State> m:
                var all = new List<string>();
                foreach (var (id, s) in m)
                {
                    all.Add(LOC.Get("ESD_Merge_State_Line", id));
                    all.AddRange(Text(s).Select(l => "  " + l));
                }
                return all;

            default:
                return null;
        }
    }

    /// <summary>A state as text: its commands by list, then its conditions (nested ones indented)</summary>
    private static List<string> StateLines(ESD.State s, EsdKindCatalog cat)
    {
        var lines = new List<string>();

        string Command(ESD.CommandCall c) =>
            $"{EsdFormat.CommandName(cat, c)}({string.Join(", ", c.Arguments.Select(a => EsdFormat.ExprText(cat, a)))})";

        void Commands(string label, List<ESD.CommandCall> list)
        {
            foreach (var c in list)
                lines.Add($"{label}: {Command(c)}");
        }

        void Condition(ESD.Condition c, int depth)
        {
            var pad = new string(' ', depth * 2);
            var target = c.TargetState is long t ? $" -> {t}" : "";
            lines.Add($"{pad}if {EsdFormat.ExprText(cat, c.Evaluator)}{target}");
            foreach (var p in c.PassCommands)
                lines.Add($"{pad}  then {Command(p)}");
            foreach (var sub in c.Subconditions)
                Condition(sub, depth + 1);
        }

        Commands(LOC.Get("ESD_Merge_List_Entry"), s.EntryCommands);
        Commands(LOC.Get("ESD_Merge_List_While"), s.WhileCommands);
        Commands(LOC.Get("ESD_Merge_List_Exit"), s.ExitCommands);
        foreach (var c in s.Conditions)
            Condition(c, 0);

        return lines;
    }

    #endregion

    #region Jump

    /// <summary>Shows the item's container, ESD, machine and state in the editor</summary>
    private void Jump(EsdMergeItem item)
    {
        if (SelectedContainer?.Target?.Tag is not EsdContainer container || !container.EnsureLoaded())
            return;

        var file = container.IsBinder
            ? container.Files.FirstOrDefault(f => string.Equals(f.Name, item.EsdName, StringComparison.OrdinalIgnoreCase))
            : container.Files.FirstOrDefault();

        View.Selection.SelectContainer(container);
        if (file == null)
            return;

        View.Selection.SelectFile(file);

        if (item.MachineID < 0 || file.Esd == null || !file.Esd.StateGroups.ContainsKey(item.MachineID))
            return;

        View.Selection.SelectMachine(item.MachineID);

        if (item.StateID >= 0)
            View.Selection.GoToState(item.StateID);
    }

    #endregion

    #region Analyse / Apply

    private bool HasSource => CurrentSourceType switch
    {
        EsdMergeSourceType.ModFolder => Directory.Exists(FolderPath),
        EsdMergeSourceType.File => File.Exists(FilePath),
        _ => OtherProject != null
    };

    private void Analyse()
    {
        if (!HasSource || Analyser.IsAnalysing)
            return;

        ClearPlan();

        var options = new EsdMergeOptions
        {
            ConflictMode = (EsdMergeConflictMode)Settings.EsdEditor_Merge_Conflict_Mode,
            IncludeRemovals = Settings.EsdEditor_Merge_Include_Removals,
            MergeLists = Settings.EsdEditor_Merge_Lists
        };

        var path = CurrentSourceType == EsdMergeSourceType.ModFolder ? FolderPath : FilePath;

        Analyser.Start(new EsdMergeRequest(CurrentSourceType, OtherProject, path, options));
    }

    private void OnAnalysed()
    {
        SelectedContainer = Analysis?.Containers.FirstOrDefault();
        SelectedItem = null;
        RowsKey = (null, EsdMergeFilter.All);
        AddTicks.Clear();
        NewIdText.Clear();
        NewIdRefused = null;
        LastReport = null;

        PlanOf.Clear();
        if (Analysis != null)
            foreach (var plan in Analysis.Containers.SelectMany(c => c.Plans))
                foreach (var item in plan.Items)
                    PlanOf[item] = plan;
    }

    private void Apply()
    {
        if (Analysis == null)
            return;

        LastReport = EsdMergeApplier.Apply(View, Analysis, Analyser.Source?.Name ?? "");
        LastReportWasAdd = false;

        ClearPlan(keepReport: true);
    }

    private void AddFiles()
    {
        if (Analyser.Source == null || AddTicks.Count == 0)
            return;

        LastReport = EsdMergeApplier.AddFiles(Project, Analyser.Source, AddTicks.ToList());
        LastReportWasAdd = true;

        // The added containers are this project's now: analysed again they merge like the others
        ClearPlan(keepReport: true);
    }

    private void ClearPlan(bool keepReport = false)
    {
        Analyser.Clear();

        SelectedContainer = null;
        SelectedItem = null;
        Rows = new();
        RowsKey = (null, EsdMergeFilter.All);
        AddTicks.Clear();
        NewIdText.Clear();
        NewIdRefused = null;
        StateText.Clear();
        PlanOf.Clear();
        MergedKey = (null, null);
        MergedText = null;

        if (!keepReport)
            LastReport = null;
    }

    #endregion
}
