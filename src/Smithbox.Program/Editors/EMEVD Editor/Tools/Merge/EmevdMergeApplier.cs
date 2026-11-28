using Andre.IO.VFS;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>What an apply (or Add File) did, for the panel's report and the log</summary>
public class EmevdMergeApplyReport
{
    public int Files;
    public int Applied;
    public int Stale;
    public int Failed;
    public int Added;

    public List<string> StaleItems { get; } = new();
    public List<string> FailedItems { get; } = new();
    public List<string> Warnings { get; } = new();
    public List<EmevdMergeProblem> Problems { get; } = new();
}

/// <summary>
/// Applies an EMEVD Merge analysis to the project (Claude/Documentation/EMEVD Merge Plan.md §7): one undo step
/// ("EMEVD Merge from X") made of an <see cref="EmevdMergeAction"/> per file. Nothing is saved; the normal Save writes
/// the files (DS2 / SotFS: one regulation write). Add File is separate and not undoable (the panel confirms first).
/// </summary>
public static class EmevdMergeApplier
{
    /// <summary>
    /// Applies every plan's ticked items. A file is read first if it isn't open; an item whose target changed since
    /// the analysis is skipped (stale), and a merged body whose chosen hunks can't be laid out keeps mine (failed).
    /// Call on the UI thread.
    /// </summary>
    public static EmevdMergeApplyReport Apply(EmevdEditorView view, EmevdMergeAnalysisResult result, string sourceName)
    {
        var report = new EmevdMergeApplyReport();
        var actions = new List<EditorAction>();

        foreach (var plan in result.Plans)
        {
            if (!result.TargetOf.TryGetValue(plan, out var target) || target?.Tag is not EmevdFileWrapper file)
                continue;

            if (!plan.Items.Any(i => i.Included && i.Level != EmevdMergeLevel.File))
                continue;

            if (!file.EnsureLoaded())
            {
                report.Problems.Add(new EmevdMergeProblem("Read_Failed", file.Path));
                continue;
            }

            var retarget = EmevdMergeLinks.RetargetFor(result, plan, view.Project.Handler.EmevdData?.Catalog);
            var prepared = EmevdMerge.Prepare(file.Emevd, plan.Items, retarget);

            report.Applied += prepared.Applied;
            report.Stale += prepared.Stale;
            report.StaleItems.AddRange(prepared.StaleItems);
            report.Failed += prepared.Failed;
            report.FailedItems.AddRange(prepared.FailedItems);
            report.Warnings.AddRange(plan.Items.Where(i => i.Included).SelectMany(i => i.Warnings.Select(w => $"{i.Path}: {w}")));

            if (prepared.Change == null)
                continue;

            actions.Add(new EmevdMergeAction(file, prepared.Change));
            report.Files++;
        }

        // Taken items whose needed events stay out, and new IDs that other data may still name by the old one
        report.Warnings.AddRange(EmevdMergeLinks.MissingDependencies(result).Select(m => $"Missing_Dependency: {m}"));
        report.Warnings.AddRange(result.Items
            .Where(i => i.CanTakeAsNewId && i.TakesTheirs && i.Choice == EmevdMergeChoice.NewID)
            .Select(i => $"New_ID: {i.Path} -> {i.NewID} (map, param and other references to {i.EventID} keep the old ID)"));

        if (actions.Count > 0)
            view.ActionManager.ExecuteAction(new CompoundAction(actions));

        Smithbox.Log(typeof(EmevdMergeApplier), LOC.Get("EMEVD_Merge_Applied", sourceName, report.Applied, report.Files, report.Stale, report.Failed));

        foreach (var item in report.StaleItems)
            Smithbox.LogWarning(typeof(EmevdMergeApplier), LOC.Get("EMEVD_Merge_Stale", item));
        foreach (var item in report.FailedItems)
            Smithbox.LogWarning(typeof(EmevdMergeApplier), LOC.Get("EMEVD_Merge_Failed", item));
        foreach (var warning in report.Warnings)
            Smithbox.LogWarning(typeof(EmevdMergeApplier), LOC.Get("EMEVD_Merge_Warning", warning));

        return report;
    }

    /// <summary>
    /// Writes files only the other side has into the project's /event folder, as stored, and lists them (D4). Refuses
    /// a file this project already has, and regulation entries (adding a binder entry isn't supported). Not undoable.
    /// </summary>
    public static EmevdMergeApplyReport AddFiles(ProjectEntry project, EmevdMergeSource source, IEnumerable<EmevdMergeSourceFile> files)
    {
        var report = new EmevdMergeApplyReport();
        var projectFs = project.VFS.ProjectFS;
        var bank = project.Handler.EmevdData?.PrimaryBank;

        if (projectFs is EmptyVirtualFileSystem || bank == null || source?.FileSystem == null)
        {
            report.Problems.Add(new EmevdMergeProblem("No_Project_Folder", project.Descriptor.ProjectName));
            Log(report);
            return report;
        }

        foreach (var file in files)
        {
            if (file.InRegulation)
            {
                report.Problems.Add(new EmevdMergeProblem("Cannot_Add_Regulation", file.Path));
                continue;
            }

            var path = "/event/" + Path.GetFileName(file.Path);

            if (bank.FindFile(file.Name) != null || project.VFS.FS.FileExists(path))
            {
                report.Problems.Add(new EmevdMergeProblem("Exists", path));
                continue;
            }

            try
            {
                if (source.FileSystem.ReadFile(file.Path) is not { } data)
                    throw new IOException(file.Path);

                projectFs.WriteFile(path, data.ToArray());
            }
            catch (Exception e)
            {
                report.Problems.Add(new EmevdMergeProblem("Write_Failed", path, e.Message));
                continue;
            }

            bank.AddFile(path);
            Smithbox.Log(typeof(EmevdMergeApplier), LOC.Get("EMEVD_Merge_File_Added", path));
            report.Added++;
        }

        Log(report);
        return report;
    }

    private static void Log(EmevdMergeApplyReport report)
    {
        foreach (var problem in report.Problems)
            Smithbox.LogWarning(typeof(EmevdMergeApplier), EmevdMergeSources.Describe(problem));
    }
}
