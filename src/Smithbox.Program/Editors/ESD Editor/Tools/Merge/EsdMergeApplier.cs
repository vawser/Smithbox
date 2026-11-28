using Andre.IO.VFS;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StudioCore.Editors.EsdEditor;

/// <summary>What an apply (or Add Files) did, for the panel's report and the log</summary>
public class EsdMergeApplyReport
{
    public int Containers;
    public int Applied;
    public int Stale;
    public int Failed;
    public int Added;

    public List<string> StaleItems { get; } = new();
    public List<string> FailedItems { get; } = new();
    public List<string> Warnings { get; } = new();
    public List<EsdMergeProblem> Problems { get; } = new();
}

/// <summary>
/// Applies an ESD Merge analysis to the project (Claude/Documentation/ESD Merge Plan.md §7): one undo step made of an
/// <see cref="EsdEditAction"/> per container, each holding the ESDs' <see cref="EsdMergeChange"/>s and the binder's
/// added / removed ESDs. Nothing is saved; the normal Save writes the binders. Add Files is separate and not undoable
/// (the panel confirms first).
/// </summary>
public static class EsdMergeApplier
{
    /// <summary>
    /// Applies every plan's ticked items. A container is read first if it isn't open. An item whose target changed
    /// since the analysis is skipped (stale). A DES ESD whose result its format can't hold (EsdDlseConvert.Problems
    /// grows) keeps mine (failed, Des_Limit). Call on the UI thread.
    /// </summary>
    public static EsdMergeApplyReport Apply(EsdEditorView view, EsdMergeAnalysisResult result, string sourceName)
    {
        var report = new EsdMergeApplyReport();
        var actions = new List<EditorAction>();

        foreach (var containerPlan in result.Containers)
        {
            if (containerPlan.Target?.Tag is not EsdContainer container)
                continue;

            if (!containerPlan.Items.Any(i => i.Included))
                continue;

            if (!container.EnsureLoaded())
            {
                report.Problems.Add(new EsdMergeProblem("Read_Failed", container.Path));
                continue;
            }

            var ops = new List<IEsdOp>();
            var removals = new List<int>();
            var additions = new List<EsdFileWrapper>();

            foreach (var plan in containerPlan.Plans)
            {
                var file = container.IsBinder
                    ? container.Files.FirstOrDefault(f => string.Equals(f.Name, plan.EsdName, StringComparison.OrdinalIgnoreCase))
                    : container.Files.FirstOrDefault();

                foreach (var item in plan.Items.Where(i => i.Included && i.Level == EsdMergeLevel.Esd))
                {
                    if (item.Kind == EsdMergeKind.Added)
                    {
                        if (file != null || !container.IsBinder || plan.Theirs?.HasBytes != true)
                        {
                            Stale(report, item);
                            continue;
                        }

                        var added = EsdFileWrapper.Read(container, plan.EsdName, plan.EsdName + ".esd", plan.Theirs.Bytes.ToArray());
                        if (added.Esd == null)
                        {
                            Fail(report, item, "Read_Failed");
                            continue;
                        }

                        additions.Add(added);
                        report.Applied++;
                    }
                    else if (item.Kind == EsdMergeKind.RemovedByThem)
                    {
                        if (file?.Esd == null || item.Mine is not SoulsFormats.ESD mine || !EsdCompare.SameEsd(file.Esd, mine))
                        {
                            Stale(report, item);
                            continue;
                        }

                        removals.Add(container.Files.IndexOf(file));
                        report.Applied++;
                    }
                }

                var esdItems = plan.Items.Where(i => i.Included && i.Level != EsdMergeLevel.Esd).ToList();
                if (esdItems.Count == 0)
                    continue;

                if (file?.Esd == null)
                {
                    report.Problems.Add(new EsdMergeProblem("Read_Failed", $"{container.Name} -> {plan.EsdName}"));
                    continue;
                }

                var prepared = EsdMerge.Prepare(file.Esd, esdItems);
                report.Stale += prepared.Stale;
                report.StaleItems.AddRange(prepared.StaleItems);
                report.Failed += prepared.Failed;
                report.FailedItems.AddRange(prepared.FailedItems);
                report.Warnings.AddRange(esdItems.SelectMany(i => i.Warnings.Select(w => $"{i.Path}: {w}")));

                if (prepared.Change == null)
                    continue;

                // DES: the format's own limits, as the editor's edit guard checks them (tried, checked, put back)
                if (file.IsDlse)
                {
                    var before = EsdDlseConvert.Problems(file.Esd).Count;
                    prepared.Change.Do();
                    var after = EsdDlseConvert.Problems(file.Esd).Count;
                    prepared.Change.Undo();

                    if (after > before)
                    {
                        report.Failed++;
                        report.FailedItems.Add($"{container.Name} -> {plan.EsdName}: Des_Limit");
                        continue;
                    }
                }

                report.Applied += prepared.Applied;
                ops.Add(prepared.Change);
            }

            // Binder entries: removals from the end first (each op keeps its index), then additions at the end
            foreach (var index in removals.Where(i => i >= 0).Distinct().OrderByDescending(i => i))
                ops.Add(new EsdRemoveOp<EsdFileWrapper>(container.Files, index));
            var count = container.Files.Count - removals.Count(i => i >= 0);
            foreach (var added in additions)
                ops.Add(new EsdInsertOp<EsdFileWrapper>(container.Files, count++, added));

            if (ops.Count == 0)
                continue;

            actions.Add(new EsdEditAction(container, new EsdCompoundOp(ops), $"ESD merge from {sourceName}"));
            report.Containers++;
        }

        // Taken items whose needed states or machines stay out (§4), and machines taken under a new id (§5)
        report.Warnings.AddRange(EsdMergeLinks.MissingDependencies(result.Items).Select(m => $"Missing_Dependency: {m}"));
        report.Warnings.AddRange(result.Items
            .Where(i => i.CanTakeAsNewId && i.TakesTheirs && i.Choice == EsdMergeChoice.NewID)
            .Select(i => $"New_ID: {i.Path} -> {i.NewID} (nothing in the file calls it; anything outside that names {i.MachineID} keeps the old id)"));
        report.Warnings.AddRange(result.Items
            .Where(i => i.TakesTheirs && i.Renumbered)
            .Select(i => $"Renumbered: {i.Path}"));

        if (actions.Count > 0)
            view.ActionManager.ExecuteAction(new CompoundAction(actions));

        Smithbox.Log(typeof(EsdMergeApplier), LOC.Get("ESD_Merge_Applied", sourceName, report.Applied, report.Containers, report.Stale, report.Failed));

        foreach (var item in report.StaleItems)
            Smithbox.LogWarning(typeof(EsdMergeApplier), LOC.Get("ESD_Merge_Stale", item));
        foreach (var item in report.FailedItems)
            Smithbox.LogWarning(typeof(EsdMergeApplier), LOC.Get("ESD_Merge_Failed", item));
        foreach (var warning in report.Warnings)
            Smithbox.LogWarning(typeof(EsdMergeApplier), LOC.Get("ESD_Merge_Warning", warning));
        Log(report);

        return report;
    }

    private static void Stale(EsdMergeApplyReport report, EsdMergeItem item)
    {
        report.Stale++;
        report.StaleItems.Add(item.Path);
    }

    private static void Fail(EsdMergeApplyReport report, EsdMergeItem item, string why)
    {
        report.Failed++;
        report.FailedItems.Add($"{item.Path}: {why}");
    }

    /// <summary>
    /// Writes containers only the other side has into the project folder at their path, as stored, and lists them
    /// (D4). Refuses a path this project or the game already has. Not undoable.
    /// </summary>
    public static EsdMergeApplyReport AddFiles(ProjectEntry project, EsdMergeSource source, IEnumerable<EsdMergeSourceContainer> containers)
    {
        var report = new EsdMergeApplyReport();
        var projectFs = project.VFS.ProjectFS;
        var bank = project.Handler.EsdData?.PrimaryBank;

        if (projectFs is EmptyVirtualFileSystem || bank == null || source?.FileSystem == null)
        {
            report.Problems.Add(new EsdMergeProblem("No_Project_Folder", project.Descriptor.ProjectName));
            Log(report);
            return report;
        }

        foreach (var c in containers)
        {
            var path = "/" + c.Path.Replace('\\', '/').TrimStart('/');

            if (!bank.IsFreePath(path) || bank.FindContainer(c.Name) != null)
            {
                report.Problems.Add(new EsdMergeProblem("Exists", path));
                continue;
            }

            try
            {
                if (source.FileSystem.ReadFile(c.Path) is not { } data)
                    throw new IOException(c.Path);

                projectFs.WriteFile(path, data.ToArray());
            }
            catch (Exception e)
            {
                report.Problems.Add(new EsdMergeProblem("Write_Failed", path, e.Message));
                continue;
            }

            bank.Insert(new EsdContainer(bank, path, c.Name, c.IsBinder, EsdBank.KindOf(path), true, null));
            Smithbox.Log(typeof(EsdMergeApplier), LOC.Get("ESD_Merge_File_Added", path));
            report.Added++;
        }

        Log(report);
        return report;
    }

    private static void Log(EsdMergeApplyReport report)
    {
        foreach (var problem in report.Problems)
            Smithbox.LogWarning(typeof(EsdMergeApplier), EsdMergeSources.Describe(problem));
    }
}
