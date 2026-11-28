using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace StudioCore.Editors.FxEditor;

/// <summary>Which effect items the review lists.</summary>
public enum FxMergeFilter
{
    All,
    Added,
    Changed,
    Conflicts,
    Unresolved,
    Removed,
    Binders,
    Needs,
}

/// <summary>
/// The FX Merge section of the Tools window (Data; Claude/Documentation/FX Merge Plan.md §7): pick a source, Analyse
/// on a worker, review the effects (Mine / Theirs / New ID per conflict, the differences of the selected one, what
/// each needs) and the resources, then Apply as one undo step. Binders only the source has can be added (Add Binder).
/// </summary>
public class FxMergeTool
{
    private readonly FxEditorView Editor;

    // Source choice
    private ProjectEntry OtherProject;
    private string FolderPath = "";
    private string BinderPath = "";
    private string LoosePath = "";

    // Analysis
    private bool IsAnalysing;
    private FxMergeAnalysis Analysis;
    private FxMergeFilter Filter = FxMergeFilter.All;
    private FxMergeItem Selected;
    private List<(string Key, string A, string B)> SelectedDiff;
    private bool ShowProblems, ShowResources = true;

    // Rows of the effect table, rebuilt when the analysis or filter changes
    private List<FxMergeItem> Rows = new();
    private (FxMergeAnalysis, FxMergeFilter) RowsKey;

    // Binders only the source has, ticked for Add Binder
    private readonly HashSet<string> AddTicks = new(StringComparer.Ordinal);
    private bool OpenAddConfirm;

    // The last apply / add
    private List<string> LastReport;

    private readonly ConcurrentQueue<Action> MainThreadQueue = new();
    private bool FocusNext;

    public FxMergeTool(FxEditorView editor)
    {
        Editor = editor;
    }

    private FxBank Bank => Editor.Data?.Bank;
    private ProjectEntry Project => Editor.Project;
    private static FxEditorSettings Cfg => CFG.Current.FxEditor;
    private static FxMergeSourceType SourceType => (FxMergeSourceType)Cfg.FxEditor_Merge_Source_Type;

    /// <summary>Takes finished analyses; called every frame by the view, so a result arrives with the section closed.</summary>
    public void ProcessPending()
    {
        while (MainThreadQueue.TryDequeue(out var action))
            action();
    }

    /// <summary>
    /// Merge from File… (Effect List): pick a binder or an effect file, show this section with it as the source, and
    /// analyse it.
    /// </summary>
    public void MergeFromFile()
    {
        if (!PlatformUtils.Instance.OpenFileDialog(LOC.Get("FX_Merge_From_File_Action"), Array.Empty<string>(), Cfg.FxEditor_Merge_Last_Folder, out var path)
            || string.IsNullOrEmpty(path))
            return;
        Cfg.FxEditor_Merge_Last_Folder = Path.GetDirectoryName(path) ?? "";
        bool binder = path.Contains(".ffxbnd", StringComparison.OrdinalIgnoreCase);
        Cfg.FxEditor_Merge_Source_Type = (int)(binder ? FxMergeSourceType.Binder : FxMergeSourceType.LooseFiles);
        if (binder)
            BinderPath = path;
        else
            LoosePath = path;
        ClearPlan();
        CFG.Current.Interface.Interface_FxEditor_ToolWindow = true;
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

        if (!ToolSections.Header($"{LOC.Get("FX_Merge_Header")}##fxMergeHeader"))
            return;

        ImGui.BeginChild("FxMergeSection", ImGuiChildFlags.Borders);
        GUI.WrappedText(LOC.Get("FX_Merge_Hint"));

        if (Bank == null || !Bank.IsIndexed)
        {
            GUI.WrappedText(LOC.Get("FX_Merge_Waiting_Index"));
            ImGui.EndChild();
            return;
        }

        DisplaySource();
        DisplayOptions();
        DisplayActions();
        if (Analysis != null)
            DisplayPlan();
        DisplayAddConfirm();
        ImGui.EndChild();
    }

    // ---------------------------------------------------------------- source

    private void DisplaySource()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("FX_Merge_Source_Header"), LOC.Get("FX_Merge_Source_Header_TT"));

        SourceRadio(FxMergeSourceType.Project, "FX_Merge_Source_Project");
        ImGui.SameLine();
        SourceRadio(FxMergeSourceType.ModFolder, "FX_Merge_Source_Folder");
        ImGui.SameLine();
        SourceRadio(FxMergeSourceType.Binder, "FX_Merge_Source_Binder");
        ImGui.SameLine();
        SourceRadio(FxMergeSourceType.LooseFiles, "FX_Merge_Source_Loose");

        switch (SourceType)
        {
            case FxMergeSourceType.ModFolder:
                PathPicker(FolderPath, "FX_Merge_Browse_Folder", () => BrowseFolder(ref FolderPath));
                break;
            case FxMergeSourceType.Binder:
                PathPicker(BinderPath, "FX_Merge_Browse_Binder", () => BrowseFile(ref BinderPath));
                break;
            case FxMergeSourceType.LooseFiles:
                PathPicker(LoosePath, "FX_Merge_Browse_Loose_Folder", () => BrowseFolder(ref LoosePath));
                ImGui.SameLine();
                if (ImGui.Button($"{LOC.Get("FX_Merge_Browse_Loose_File")}##fxMergeBrowseLooseFile"))
                    BrowseFile(ref LoosePath);
                GUI.Tooltip(LOC.Get("FX_Merge_Browse_Loose_File_TT"));
                break;
            default:
                DisplayProjectList();
                break;
        }
    }

    private void SourceRadio(FxMergeSourceType type, string key)
    {
        if (ImGui.RadioButton($"{LOC.Get(key)}##fxMergeSource{(int)type}", SourceType == type) && SourceType != type)
        {
            Cfg.FxEditor_Merge_Source_Type = (int)type;
            ClearPlan();
        }
        GUI.Tooltip(LOC.Get($"{key}_TT"));
    }

    private static void PathPicker(string path, string key, Action browse)
    {
        if (ImGui.Button($"{LOC.Get(key)}##fxMergeBrowse{key}"))
            browse();
        GUI.Tooltip(LOC.Get($"{key}_TT"));
        ImGui.SameLine();
        // Unformatted: a path can hold '%'
        ImGui.TextUnformatted(string.IsNullOrEmpty(path) ? LOC.Get("FX_Merge_No_Path") : path);
    }

    private void BrowseFolder(ref string target)
    {
        if (PlatformUtils.Instance.OpenFolderDialog(LOC.Get("FX_Merge_Browse_Folder"), out var path, Cfg.FxEditor_Merge_Last_Folder)
            && !string.IsNullOrEmpty(path) && path != target)
        {
            target = path;
            Cfg.FxEditor_Merge_Last_Folder = path;
            ClearPlan();
        }
    }

    private void BrowseFile(ref string target)
    {
        if (PlatformUtils.Instance.OpenFileDialog(LOC.Get("FX_Merge_Browse_Binder"), Array.Empty<string>(), Cfg.FxEditor_Merge_Last_Folder, out var path)
            && !string.IsNullOrEmpty(path) && path != target)
        {
            target = path;
            Cfg.FxEditor_Merge_Last_Folder = Path.GetDirectoryName(path) ?? "";
            ClearPlan();
        }
    }

    private void DisplayProjectList()
    {
        ImGui.BeginChild("fxMergeProjects", new Vector2(0, 120 * DPI.UIScale()), ImGuiChildFlags.Borders);
        int shown = 0;
        foreach (var proj in Smithbox.Orchestrator.Projects)
        {
            if (proj == null || proj == Project || proj.Descriptor.ProjectType != Project.Descriptor.ProjectType)
                continue;
            if (ImGui.Selectable($"{proj.Descriptor.ProjectName}##fxMergeProject{shown}", proj == OtherProject) && proj != OtherProject)
            {
                OtherProject = proj;
                ClearPlan();
            }
            shown++;
        }
        if (shown == 0)
            GUI.WrappedText(LOC.Get("FX_Merge_No_Projects"));
        ImGui.EndChild();
    }

    // ---------------------------------------------------------------- options

    private void DisplayOptions()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("FX_Merge_Options_Header"), LOC.Get("FX_Merge_Options_Header_TT"));

        ImGui.TextUnformatted(LOC.Get("FX_Merge_Conflict_Label"));
        GUI.Tooltip(LOC.Get("FX_Merge_Conflict_Label_TT"));
        ConflictRadio(FxMergeConflictStart.KeepMine, "FX_Merge_Conflict_Keep_Mine");
        ImGui.SameLine();
        ConflictRadio(FxMergeConflictStart.TakeTheirs, "FX_Merge_Conflict_Take_Theirs");
        ImGui.SameLine();
        ConflictRadio(FxMergeConflictStart.AskEach, "FX_Merge_Conflict_Ask_Each");

        OptionBox("FX_Merge_Include_Removals", ref Cfg.FxEditor_Merge_Include_Removals);
        OptionBox("FX_Merge_Bring_Resources", ref Cfg.FxEditor_Merge_Bring_Resources);
    }

    private void OptionBox(string key, ref bool value)
    {
        var v = value;
        if (ImGui.Checkbox($"{LOC.Get(key)}##fxMergeOption{key}", ref v))
        {
            value = v;
            ClearPlan();
        }
        GUI.Tooltip(LOC.Get($"{key}_TT"));
    }

    private void ConflictRadio(FxMergeConflictStart mode, string key)
    {
        var current = (FxMergeConflictStart)Cfg.FxEditor_Merge_Conflict_Mode;
        if (ImGui.RadioButton($"{LOC.Get(key)}##fxMergeConflict{(int)mode}", current == mode) && current != mode)
        {
            Cfg.FxEditor_Merge_Conflict_Mode = (int)mode;
            ClearPlan();
        }
        GUI.Tooltip(LOC.Get($"{key}_TT"));
    }

    // ---------------------------------------------------------------- actions and report

    private void DisplayActions()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("FX_Merge_Actions_Header"), "");

        if (IsAnalysing)
        {
            GUI.WrappedText(LOC.Get("FX_Merge_Analysing"));
            return;
        }

        int unresolved = Analysis == null ? 0
            : Analysis.Items.Count(IsUnresolved) + Analysis.Resources.Count(r => r.Included && r.Kind == FxMergeKind.Conflict && r.Choice == FxMergeChoice.Unresolved);
        bool canApply = Analysis != null && unresolved == 0
            && (Analysis.Items.Any(i => i.Included && (i.TakesTheirs || i.Kind is FxMergeKind.Membership or FxMergeKind.RemovedByThem)) || Analysis.Resources.Any(r => r.TakesTheirs));

        GUI.ConditionalMultiButtonInput("fxMergeActions",
            "fxMergeAnalyse", LOC.Get("FX_Merge_Analyse"), LOC.Get("FX_Merge_Analyse_TT"), Analyse, HasSource,
            "fxMergeApply", LOC.Get("FX_Merge_Apply"), LOC.Get("FX_Merge_Apply_TT"), Apply, canApply,
            "fxMergeClear", LOC.Get("FX_Merge_Clear"), LOC.Get("FX_Merge_Clear_TT"), () => ClearPlan(), Analysis != null);

        if (unresolved > 0)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("FX_Merge_Unresolved_Hint", unresolved));

        if (Analysis != null)
        {
            var unmet = FxMerge.Unmet(Analysis.Items.Where(i => i.Included));
            if (unmet.Count > 0)
            {
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("FX_Merge_Unmet", unmet.Count));
                GUI.Tooltip(string.Join("\n", unmet.Take(30).Select(u => LOC.Get("FX_Merge_Unmet_Line", $"f{u.Item.Id}", u.Needed))));
            }
        }

        if (LastReport != null)
            foreach (var line in LastReport.Take(12))
                GUI.WrappedText(line);
    }

    // ---------------------------------------------------------------- plan

    private void DisplayPlan()
    {
        var a = Analysis;
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("FX_Merge_Plan_Header"), LOC.Get("FX_Merge_Plan_Header_TT"));

        int Count(FxMergeKind k) => a.Items.Count(i => i.Kind == k);
        GUI.WrappedText(LOC.Get("FX_Merge_Plan_Summary", a.SourceName, Count(FxMergeKind.Added), Count(FxMergeKind.Changed),
            Count(FxMergeKind.Conflict), Count(FxMergeKind.RemovedByThem), Count(FxMergeKind.Membership), a.Resources.Count));

        DisplayProblems(a);
        DisplayMissingBinders(a);

        if (a.Items.Count == 0 && a.Resources.Count == 0)
        {
            GUI.WrappedText(LOC.Get("FX_Merge_Plan_Empty"));
            return;
        }

        GUI.MultiButtonInput("fxMergeBulk",
            "fxMergeKeepAll", LOC.Get("FX_Merge_Keep_All_Mine"), LOC.Get("FX_Merge_Keep_All_Mine_TT"), () => SetAllConflicts(FxMergeChoice.Mine),
            "fxMergeTakeAll", LOC.Get("FX_Merge_Take_All_Theirs"), LOC.Get("FX_Merge_Take_All_Theirs_TT"), () => SetAllConflicts(FxMergeChoice.Theirs));

        ImGui.SetNextItemWidth(220 * DPI.UIScale());
        if (ImGui.BeginCombo("##fxMergeFilter", LOC.Get($"FX_Merge_Filter_{Filter}")))
        {
            foreach (var filter in Enum.GetValues<FxMergeFilter>())
                if (ImGui.Selectable(LOC.Get($"FX_Merge_Filter_{filter}"), filter == Filter))
                    Filter = filter;
            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("FX_Merge_Filter_TT"));

        DisplayItems();
        DisplayDiff();
        DisplayResources(a);
    }

    private void DisplayProblems(FxMergeAnalysis a)
    {
        if (a.Problems.Count == 0)
            return;
        GUI.ConditionalHeader(LOC.Get("FX_Merge_Problems_Header", a.Problems.Count), LOC.Get("FX_Merge_Problems_Header_TT"), ref ShowProblems);
        if (!ShowProblems)
            return;
        foreach (var p in a.Problems.Take(50))
            GUI.WrappedText(Describe(p));
        if (a.Problems.Count > 50)
            GUI.WrappedText(LOC.Get("FX_Merge_More", a.Problems.Count - 50));
    }

    /// <summary>A problem as text: FX_Merge_Problem_{Code} with the subject and detail.</summary>
    public static string Describe(FxMergeProblem p) => LOC.Get($"FX_Merge_Problem_{p.Code}", p.Subject, p.Detail);

    /// <summary>Binders only the source has (by its own paths), each with a tick for Add Binder.</summary>
    private void DisplayMissingBinders(FxMergeAnalysis a)
    {
        var missing = MissingBinders(a);
        if (missing.Count == 0)
            return;

        GUI.Spacer();
        ImGui.TextUnformatted(LOC.Get("FX_Merge_Missing_Binders", missing.Count));
        GUI.Tooltip(LOC.Get("FX_Merge_Missing_Binders_TT"));
        var height = Math.Min(missing.Count, 6) * ImGui.GetFrameHeightWithSpacing() + ImGui.GetStyle().WindowPadding.Y * 2;
        ImGui.BeginChild("fxMergeMissing", new Vector2(0, height), ImGuiChildFlags.Borders);
        int n = 0;
        foreach (var (key, path, file) in missing)
        {
            bool canAdd = file != null;
            bool ticked = AddTicks.Contains(key);
            ImGui.BeginDisabled(!canAdd);
            if (ImGui.Checkbox($"##fxMergeAddTick{n++}", ref ticked))
            {
                if (ticked) AddTicks.Add(key);
                else AddTicks.Remove(key);
            }
            ImGui.EndDisabled();
            ImGui.SameLine();
            ImGui.TextUnformatted(path);
            if (!canAdd)
                GUI.Tooltip(LOC.Get("FX_Merge_Cannot_Add_TT"));
        }
        ImGui.EndChild();
        if (GUI.ExplainedButton($"{LOC.Get("FX_Merge_Add_Binders", AddTicks.Count)}##fxMergeAdd", LOC.Get("FX_Merge_Add_Binders_TT"), AddTicks.Count > 0))
            OpenAddConfirm = true;
    }

    /// <summary>Theirs' binders this project lacks: key, path inside the game, and the file on disk (null when unknown).</summary>
    private List<(string Key, string Path, string File)> MissingBinders(FxMergeAnalysis a)
    {
        var result = new List<(string, string, string)>();
        foreach (var key in a.Theirs.Binders.Where(k => !a.Mine.Binders.ContainsKey(k)))
        {
            var path = a.Theirs.BinderPaths.GetValueOrDefault(key) ?? key;
            string file = null;
            if (a.Theirs.Root != null)
                file = System.IO.Path.Combine(a.Theirs.Root, path.TrimStart('/'));
            else if (SourceType == FxMergeSourceType.Binder && File.Exists(BinderPath))
                file = BinderPath;
            if (file != null && !File.Exists(file))
                file = null;
            result.Add((key, path, file));
        }
        return result;
    }

    private void DisplayAddConfirm()
    {
        var title = $"{LOC.Get("FX_Merge_Add_Confirm_Title")}##fxMergeAddConfirm";
        if (OpenAddConfirm)
        {
            ImGui.OpenPopup(title);
            OpenAddConfirm = false;
        }
        if (!ImGui.BeginPopupModal(title, ImGuiWindowFlags.AlwaysAutoResize))
            return;
        ImGui.TextUnformatted(LOC.Get("FX_Merge_Add_Confirm_Text", AddTicks.Count));
        foreach (var key in AddTicks.Take(15))
            ImGui.TextUnformatted($"  {Analysis?.Theirs.BinderPaths.GetValueOrDefault(key) ?? key}");
        if (AddTicks.Count > 15)
            ImGui.TextUnformatted(LOC.Get("FX_Merge_More", AddTicks.Count - 15));
        GUI.Spacer();
        if (ImGui.Button($"{LOC.Get("FX_Merge_Add_Confirm_Yes")}##fxMergeAddYes"))
        {
            AddBinders();
            ImGui.CloseCurrentPopup();
        }
        ImGui.SameLine();
        if (ImGui.Button($"{LOC.Get("FX_Merge_Add_Confirm_No")}##fxMergeAddNo"))
            ImGui.CloseCurrentPopup();
        ImGui.EndPopup();
    }

    private void DisplayItems()
    {
        if (RowsKey != (Analysis, Filter))
        {
            Rows = Analysis.Items.Where(Matches).ToList();
            RowsKey = (Analysis, Filter);
        }
        if (Rows.Count == 0)
        {
            GUI.WrappedText(LOC.Get("FX_Merge_No_Items"));
            return;
        }

        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingStretchProp;
        var height = Math.Min(Rows.Count + 1, 14) * ImGui.GetFrameHeightWithSpacing();
        if (!ImGui.BeginTable("fxMergeItems", 5, flags, new Vector2(0, height)))
            return;
        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Take"), ImGuiTableColumnFlags.WidthFixed);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Effect"), ImGuiTableColumnFlags.WidthStretch, 2f);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Kind"), ImGuiTableColumnFlags.WidthStretch, 1f);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Binders"), ImGuiTableColumnFlags.WidthStretch, 2f);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Needs"), ImGuiTableColumnFlags.WidthStretch, 1.5f);
        ImGui.TableHeadersRow();

        var clipper = new ImGuiListClipper();
        clipper.Begin(Rows.Count);
        while (clipper.Step())
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                DisplayRow(Rows[i], i);
        clipper.End();
        ImGui.EndTable();
    }

    private void DisplayRow(FxMergeItem item, int i)
    {
        ImGui.TableNextRow();

        // Take: Mine / Theirs (/ New ID for an id both added) for a conflict, else a tick
        ImGui.TableNextColumn();
        if (item.Kind == FxMergeKind.Conflict)
        {
            if (ImGui.RadioButton($"{LOC.Get("FX_Merge_Choice_Mine")}##fxMergeMine{i}", item.Choice == FxMergeChoice.Mine))
                item.Choice = FxMergeChoice.Mine;
            ImGui.SameLine();
            if (ImGui.RadioButton($"{LOC.Get("FX_Merge_Choice_Theirs")}##fxMergeTheirs{i}", item.Choice == FxMergeChoice.Theirs))
                item.Choice = FxMergeChoice.Theirs;
            if (item.Reason == FxMergeReason.Both_Added)
            {
                ImGui.SameLine();
                if (ImGui.RadioButton($"{LOC.Get("FX_Merge_Choice_New_Id")}##fxMergeNewId{i}", item.Choice == FxMergeChoice.NewId))
                {
                    item.Choice = FxMergeChoice.NewId;
                    if (item.NewId < 0 || Bank.IsIdTaken(item.NewId))
                        item.NewId = Bank.FreeId(item.Id + 1);
                }
                GUI.Tooltip(LOC.Get("FX_Merge_Choice_New_Id_TT"));
                if (item.Choice == FxMergeChoice.NewId)
                {
                    ImGui.SameLine();
                    ImGui.SetNextItemWidth(110 * DPI.UIScale());
                    int id = item.NewId;
                    ImGui.InputInt($"##fxMergeNewIdValue{i}", ref id, 0);
                    // Applied when the field is left (Enter, Tab or a click away); a taken id is refused
                    if (GUI.InputCommitted() && id >= 0 && !Bank.IsIdTaken(id) && !Analysis.Items.Any(x => x != item && (x.Id == id || x.NewId == id)))
                        item.NewId = id;
                }
            }
        }
        else
        {
            bool included = item.Included;
            if (ImGui.Checkbox($"##fxMergeTick{i}", ref included))
                item.Included = included;
            if (item.MineChanged)
                GUI.Tooltip(LOC.Get("FX_Merge_Removed_Mine_Changed_TT"));
            if (item.Kind == FxMergeKind.Membership && item.RemoveBinders.Count > 0)
            {
                ImGui.SameLine();
                bool removals = item.IncludeRemovals;
                ImGui.BeginDisabled(item.MineChanged);
                if (ImGui.Checkbox($"{LOC.Get("FX_Merge_Removals")}##fxMergeRemovals{i}", ref removals))
                    item.IncludeRemovals = removals;
                ImGui.EndDisabled();
                GUI.Tooltip(LOC.Get("FX_Merge_Removals_TT"));
            }
        }

        // Effect: alias, click to select it in the Effect List and show its differences
        ImGui.TableNextColumn();
        var alias = Bank.Entries.TryGetValue(item.Id, out var e) && !string.IsNullOrEmpty(e.Alias) ? $" {e.Alias}" : "";
        if (ImGui.Selectable($"{Bank.StemFor(item.Id)}{alias}##fxMergeEffect{i}", item == Selected))
            Select(item);

        // Kind
        ImGui.TableNextColumn();
        ImGui.TextUnformatted(LOC.Get($"FX_Merge_Kind_{item.Kind}"));
        if (item.Reason != FxMergeReason.None)
            GUI.Tooltip(LOC.Get($"FX_Merge_Reason_{item.Reason}"));

        // Binders: the version's, with what it adds and removes
        ImGui.TableNextColumn();
        var parts = new List<string>();
        if (item.VersionLabel.Length > 0)
            parts.Add(item.VersionLabel);
        if (item.AddBinders.Count > 0)
            parts.Add(LOC.Get("FX_Merge_Binders_Add", string.Join(", ", item.AddBinders.Select(Path.GetFileName))));
        if (item.RemoveBinders.Count > 0)
            parts.Add(LOC.Get("FX_Merge_Binders_Remove", string.Join(", ", item.RemoveBinders.Select(Path.GetFileName))));
        if (item.MissingBinders.Count > 0)
            parts.Add(LOC.Get("FX_Merge_Binders_Missing", string.Join(", ", item.MissingBinders.Select(Path.GetFileName))));
        if (item.NeedsBinders)
            parts.Add(LOC.Get("FX_Merge_Binders_Needed"));
        var text = string.Join("; ", parts);
        ImGui.TextUnformatted(text.Length > 60 ? text[..57] + "..." : text);
        if (text.Length > 60)
            GUI.Tooltip(text);

        // Needs: effects and resources it uses that the merge offers
        ImGui.TableNextColumn();
        var needs = item.Needs.Select(n => $"f{n.Id}").Concat(item.NeedsResources.Select(r => r.Theirs.Name)).ToList();
        if (item.TakeResourceList)
            needs.Add(LOC.Get("FX_Merge_Takes_Reslist"));
        if (item.Records.Count > 0)
            needs.Add(LOC.Get("FX_Merge_Brings_Records"));
        ImGui.TextUnformatted(needs.Count == 0 ? "" : string.Join(", ", needs.Take(4)) + (needs.Count > 4 ? ", ..." : ""));
        if (needs.Count > 0)
            GUI.Tooltip(string.Join("\n", needs) + (item.NeededBy.Count > 0 ? "\n" + LOC.Get("FX_Merge_Needed_By", string.Join(", ", item.NeededBy.Select(n => $"f{n.Id}"))) : ""));
        else if (item.NeededBy.Count > 0)
            GUI.Tooltip(LOC.Get("FX_Merge_Needed_By", string.Join(", ", item.NeededBy.Select(n => $"f{n.Id}"))));
    }

    /// <summary>Selects the item: its differences below, and the effect in the Effect List when the project has it.</summary>
    private void Select(FxMergeItem item)
    {
        Selected = item;
        SelectedDiff = null;
        var a = item.Mine ?? item.Vanilla;
        if (a != null && item.Theirs != null)
        {
            try
            {
                var format = Analysis.Format;
                SelectedDiff = Model.FxModelCompare.Diff(format.Adapt(format.Read(a.Bytes)), format.Adapt(format.Read(item.Theirs.Bytes)));
            }
            catch
            {
                SelectedDiff = null;
            }
        }
        var entry = item.Mine != null ? Analysis.Mine.EntryOf.GetValueOrDefault((item.Id, item.Mine.Hash)) : null;
        if (entry != null && !Bank.Deleted.Contains(entry))
        {
            Editor.Selection.SelectEntry(entry);
            Editor.Selection.FocusEntry = true;
        }
    }

    private void DisplayDiff()
    {
        if (Selected == null)
            return;
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("FX_Merge_Diff_Header", Bank.StemFor(Selected.Id)), LOC.Get("FX_Merge_Diff_Header_TT"));
        if (Selected.Theirs == null)
        {
            GUI.WrappedText(LOC.Get("FX_Merge_Diff_Removed"));
            return;
        }
        if (Selected.Mine == null && Selected.Vanilla == null)
        {
            GUI.WrappedText(LOC.Get("FX_Merge_Diff_New"));
            return;
        }
        if (SelectedDiff == null)
        {
            GUI.WrappedText(LOC.Get("FX_Merge_Diff_Unreadable"));
            return;
        }
        if (SelectedDiff.Count == 0)
        {
            GUI.WrappedText(LOC.Get("FX_Merge_Diff_Layout_Only"));
            return;
        }

        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingStretchProp;
        var height = Math.Min(SelectedDiff.Count + 1, 10) * ImGui.GetFrameHeightWithSpacing();
        if (!ImGui.BeginTable("fxMergeDiff", 3, flags, new Vector2(0, height)))
            return;
        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Value"), ImGuiTableColumnFlags.WidthStretch, 2f);
        ImGui.TableSetupColumn(LOC.Get(Selected.Mine != null ? "FX_Merge_Column_Mine" : "FX_Merge_Column_Vanilla"), ImGuiTableColumnFlags.WidthStretch, 1.5f);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Theirs"), ImGuiTableColumnFlags.WidthStretch, 1.5f);
        ImGui.TableHeadersRow();
        var clipper = new ImGuiListClipper();
        clipper.Begin(SelectedDiff.Count);
        while (clipper.Step())
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var (key, before, after) = SelectedDiff[i];
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.TextUnformatted(key);
                ImGui.TableNextColumn();
                ImGui.TextUnformatted(before ?? LOC.Get("FX_Merge_Absent"));
                ImGui.TableNextColumn();
                ImGui.TextUnformatted(after ?? LOC.Get("FX_Merge_Absent"));
            }
        clipper.End();
        ImGui.EndTable();
    }

    private void DisplayResources(FxMergeAnalysis a)
    {
        if (a.Resources.Count == 0)
            return;
        GUI.Spacer();
        GUI.ConditionalHeader(LOC.Get("FX_Merge_Resources_Header", a.Resources.Count), LOC.Get("FX_Merge_Resources_Header_TT"), ref ShowResources);
        if (!ShowResources)
            return;

        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingStretchProp;
        var height = Math.Min(a.Resources.Count + 1, 10) * ImGui.GetFrameHeightWithSpacing();
        if (!ImGui.BeginTable("fxMergeResources", 5, flags, new Vector2(0, height)))
            return;
        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Take"), ImGuiTableColumnFlags.WidthFixed);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Resource"), ImGuiTableColumnFlags.WidthStretch, 1.5f);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Binders"), ImGuiTableColumnFlags.WidthStretch, 1.5f);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Kind"), ImGuiTableColumnFlags.WidthStretch, 1f);
        ImGui.TableSetupColumn(LOC.Get("FX_Merge_Column_Needed_By"), ImGuiTableColumnFlags.WidthStretch, 1.5f);
        ImGui.TableHeadersRow();
        var clipper = new ImGuiListClipper();
        clipper.Begin(a.Resources.Count);
        while (clipper.Step())
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var r = a.Resources[i];
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.BeginDisabled(r.MissingBinder);
                if (r.Kind == FxMergeKind.Conflict)
                {
                    if (ImGui.RadioButton($"{LOC.Get("FX_Merge_Choice_Mine")}##fxMergeResMine{i}", r.Choice == FxMergeChoice.Mine))
                        r.Choice = FxMergeChoice.Mine;
                    ImGui.SameLine();
                    if (ImGui.RadioButton($"{LOC.Get("FX_Merge_Choice_Theirs")}##fxMergeResTheirs{i}", r.Choice == FxMergeChoice.Theirs))
                        r.Choice = FxMergeChoice.Theirs;
                }
                else
                {
                    bool included = r.Included;
                    if (ImGui.Checkbox($"##fxMergeResTick{i}", ref included))
                        r.Included = included;
                }
                ImGui.EndDisabled();
                if (r.MissingBinder)
                    GUI.Tooltip(LOC.Get("FX_Merge_Resource_Missing_Binder_TT"));
                ImGui.TableNextColumn();
                ImGui.TextUnformatted($"{r.Theirs.Name} ({LOC.Get($"FX_Merge_Resource_Kind_{r.Theirs.Kind}")})");
                ImGui.TableNextColumn();
                ImGui.TextUnformatted(Path.GetFileName(r.Theirs.Binder));
                ImGui.TableNextColumn();
                ImGui.TextUnformatted(LOC.Get($"FX_Merge_Kind_{r.Kind}"));
                if (r.Reason != FxMergeReason.None)
                    GUI.Tooltip(LOC.Get($"FX_Merge_Reason_{r.Reason}"));
                ImGui.TableNextColumn();
                ImGui.TextUnformatted(string.Join(", ", r.NeededBy.Take(4).Select(n => $"f{n.Id}")) + (r.NeededBy.Count > 4 ? ", ..." : ""));
            }
        clipper.End();
        ImGui.EndTable();
    }

    private bool Matches(FxMergeItem item) => Filter switch
    {
        FxMergeFilter.Added => item.Kind == FxMergeKind.Added,
        FxMergeFilter.Changed => item.Kind == FxMergeKind.Changed,
        FxMergeFilter.Conflicts => item.Kind == FxMergeKind.Conflict,
        FxMergeFilter.Unresolved => IsUnresolved(item),
        FxMergeFilter.Removed => item.Kind == FxMergeKind.RemovedByThem,
        FxMergeFilter.Binders => item.Kind == FxMergeKind.Membership || item.AddBinders.Count > 0 || item.RemoveBinders.Count > 0 || item.MissingBinders.Count > 0,
        FxMergeFilter.Needs => item.Needs.Count > 0 || item.NeedsResources.Count > 0 || item.NeededBy.Count > 0,
        _ => true,
    };

    private static bool IsUnresolved(FxMergeItem item) =>
        item.Included && item.Kind == FxMergeKind.Conflict && item.Choice == FxMergeChoice.Unresolved;

    private void SetAllConflicts(FxMergeChoice choice)
    {
        foreach (var item in Analysis.Items.Where(i => i.Kind == FxMergeKind.Conflict))
            item.Choice = choice;
        foreach (var r in Analysis.Resources.Where(r => r.Kind == FxMergeKind.Conflict))
            r.Choice = choice;
    }

    // ---------------------------------------------------------------- analyse / apply / add

    private bool HasSource => SourceType switch
    {
        FxMergeSourceType.ModFolder => Directory.Exists(FolderPath),
        FxMergeSourceType.Binder => File.Exists(BinderPath),
        FxMergeSourceType.LooseFiles => File.Exists(LoosePath) || Directory.Exists(LoosePath),
        _ => OtherProject != null && Directory.Exists(OtherProject.Descriptor.ProjectPath),
    };

    // Identifies the chosen source and options, so an analysis finished after another was picked is dropped
    private string SourceKey => SourceType switch
    {
        FxMergeSourceType.ModFolder => $"folder|{FolderPath}",
        FxMergeSourceType.Binder => $"binder|{BinderPath}",
        FxMergeSourceType.LooseFiles => $"loose|{LoosePath}",
        _ => $"project|{OtherProject?.Descriptor.ProjectPath}",
    } + $"|{Cfg.FxEditor_Merge_Conflict_Mode}|{Cfg.FxEditor_Merge_Include_Removals}|{Cfg.FxEditor_Merge_Bring_Resources}";

    private void Analyse() => Analyse(keepReport: false);

    private void Analyse(bool keepReport)
    {
        if (!HasSource || IsAnalysing || Bank == null || !Bank.IsIndexed)
            return;

        // Taken on the UI thread: edits in progress, the options, mine (unsaved edits written now)
        Editor.FlushEdits();
        IsAnalysing = true;
        ClearPlan(keepReport);
        var key = SourceKey;
        var type = SourceType;
        var format = FxMergeApplier.FormatFor(Editor.Data);
        var mine = FxMergeMine.Take(Bank);
        var projectBinders = mine.Binders.Values.Select(b => b.Path).ToList();
        var vanilla = Project.VFS.VanillaFS;
        var projectFs = Project.VFS.ProjectFS;
        bool bringResources = Cfg.FxEditor_Merge_Bring_Resources;
        var options = new FxMergeOptions
        {
            ConflictStart = (FxMergeConflictStart)Cfg.FxEditor_Merge_Conflict_Mode,
            IncludeRemovals = Cfg.FxEditor_Merge_Include_Removals,
        };
        var path = type switch
        {
            FxMergeSourceType.ModFolder => FolderPath,
            FxMergeSourceType.Binder => BinderPath,
            FxMergeSourceType.LooseFiles => LoosePath,
            _ => OtherProject?.Descriptor.ProjectPath,
        };

        Task.Run(() =>
        {
            FxMergeAnalysis result = null;
            Exception error = null;
            try
            {
                var theirs = type switch
                {
                    FxMergeSourceType.Binder => FxMergeSource.FromBinder(path, projectBinders, format),
                    FxMergeSourceType.LooseFiles => FxMergeSource.FromLooseFiles(new[] { path }, format),
                    _ => FxMergeSource.FromFolder(type, path, projectBinders, format),
                };
                result = FxMergeApplier.Run(mine, theirs, vanilla, projectFs, format, options);
                // Report only: resources stay listed but unticked
                if (!bringResources)
                    foreach (var r in result.Resources)
                        r.Included = false;
            }
            catch (Exception e)
            {
                error = e;
            }

            MainThreadQueue.Enqueue(() =>
            {
                IsAnalysing = false;
                if (result == null)
                {
                    Smithbox.LogError(this, LOC.Get("FX_Merge_Log_Analysis_Failed", path ?? ""), error);
                    return;
                }
                if (SourceKey != key)
                    return;
                Analysis = result;
                Smithbox.Log(this, LOC.Get("FX_Merge_Log_Analysed", result.SourceName, result.Items.Count, result.Resources.Count, result.Problems.Count));
            });
        });
    }

    private void Apply()
    {
        if (Analysis == null || Bank == null)
            return;
        Editor.FlushEdits();
        var report = new List<FxMergeProblem>();
        var action = FxMergeApplier.BuildApply(Bank, Analysis, Analysis.Items, () => Editor.EffectList.OnEffectsChanged(), report);
        int effects = Analysis.Items.Count(i => i.Included && (i.TakesTheirs || i.Kind is FxMergeKind.Membership or FxMergeKind.RemovedByThem));
        if (action != null)
            Editor.ActionManager.ExecuteAction(action);
        // Resources go in as imports, after the effects (not undoable; the Resources tool lists them with Remove)
        int staged = FxMergeApplier.StageResources(Bank, Analysis, report);

        LastReport = new() { LOC.Get("FX_Merge_Report_Applied", action == null ? 0 : effects, staged, Analysis.SourceName) };
        var notes = report.Where(p => p.Code != "Retargeted").ToList();
        int retargeted = report.Count(p => p.Code == "Retargeted");
        if (retargeted > 0)
            LastReport.Add(LOC.Get("FX_Merge_Report_Retargeted", retargeted));
        if (notes.Count > 0)
            LastReport.Add(LOC.Get("FX_Merge_Report_Problems", notes.Count));
        LastReport.AddRange(notes.Take(8).Select(Describe));
        Smithbox.Log(this, LastReport[0]);
        foreach (var p in report)
            Smithbox.LogWarning(this, Describe(p));

        // Applied: the plan describes the effects as they were; analyse again to see what is left
        ClearPlan(keepReport: true);
    }

    /// <summary>
    /// Copies the ticked binders into the project as stored, lists them as the locator lists a project file, and
    /// indexes just those binders into the bank (unsaved edits stay); then analyses again. Not undoable: asked first.
    /// </summary>
    private void AddBinders()
    {
        var a = Analysis;
        if (a == null)
            return;
        var projectFs = Project.VFS.ProjectFS;
        var lines = new List<string>();
        int added = 0;
        foreach (var (key, path, file) in MissingBinders(a).Where(m => AddTicks.Contains(m.Key)))
        {
            if (file == null)
                continue;
            var target = path.Replace('\\', '/');
            if (!target.StartsWith('/'))
                target = "/" + target;
            if (Project.VFS.FS.FileExists(target))
            {
                lines.Add(LOC.Get("FX_Merge_Problem_Exists", target, ""));
                continue;
            }
            try
            {
                projectFs.WriteFile(target, File.ReadAllBytes(file));
            }
            catch (Exception e)
            {
                lines.Add(LOC.Get("FX_Merge_Problem_Write_Failed", target, e.Message));
                continue;
            }

            var name = Path.GetFileName(target);
            var ext = Path.GetExtension(name).TrimStart('.').ToLowerInvariant();
            var stem = Path.GetFileNameWithoutExtension(name);
            if (ext == "dcx" && Path.GetExtension(stem) is { Length: > 0 } inner)
            {
                ext = inner.TrimStart('.').ToLowerInvariant();
                stem = Path.GetFileNameWithoutExtension(stem);
            }
            var entry = new FileDictionaryEntry
            {
                Archive = Path.GetFileName(Path.TrimEndingDirectorySeparator(Project.Descriptor.ProjectPath)),
                Path = target,
                Folder = Path.GetDirectoryName(target)?.Replace('\\', '/'),
                Filename = stem,
                Extension = ext,
            };
            Project.Locator.SfxFiles.Entries.Add(entry);
            foreach (var left in Bank.IndexBinder(entry))
                lines.Add(LOC.Get("FX_Merge_Problem_Binder_Effect_Differs", left, name));
            added++;
        }
        AddTicks.Clear();
        Editor.EffectList.OnEffectsChanged();
        lines.Insert(0, LOC.Get("FX_Merge_Report_Binders_Added", added));
        foreach (var l in lines)
            Smithbox.Log(this, l);
        LastReport = lines;
        // What the added binders hold is mine now: analyse again
        if (added > 0)
            Analyse(keepReport: true);
    }

    private void ClearPlan(bool keepReport = false)
    {
        Analysis = null;
        Selected = null;
        SelectedDiff = null;
        Rows = new();
        RowsKey = (null, FxMergeFilter.All);
        AddTicks.Clear();
        if (!keepReport)
            LastReport = null;
    }
}
