using Andre.IO.VFS;
using StudioCore.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudioCore.Editors.EsdEditor;

/// <summary>
/// The editor side of ESD Merge's inputs (Claude/Documentation/ESD Merge Plan.md §6, §7): this project's containers
/// as analysis targets, and the sources that need the editor (another project). The merge itself (EsdMerge,
/// EsdMergeLists, EsdMergeSource, EsdMergeAnalysis) has no editor dependencies.
/// </summary>
public static class EsdMergeSources
{
    /// <summary>A problem as the review and the log show it: <c>ESD_Merge_Problem_{Code}</c>, {0} subject, {1} detail</summary>
    public static string Describe(EsdMergeProblem problem) =>
        LOC.Get($"ESD_Merge_Problem_{problem.Code}", problem.Subject, problem.Detail ?? "");

    /// <summary>
    /// This project's containers as targets. Call on the UI thread: an open container's ESDs are copied here (unsaved
    /// edits included, and the worker never reads a live object); an unopened one is read on the worker.
    /// </summary>
    public static List<EsdMergeTarget> BuildTargets(ProjectEntry project)
    {
        var bank = project.Handler.EsdData?.PrimaryBank;
        var targets = new List<EsdMergeTarget>();

        if (bank == null)
            return targets;

        var vanillaFS = project.VFS.VanillaFS;

        foreach (var container in bank.Containers)
        {
            Func<List<EsdMergeEsd>> readMine;

            if (container.IsLoaded)
            {
                var copies = container.Files
                    .Where(f => f.Esd != null)
                    .Select(f => (f, Copy: EsdCompare.CloneEsd(f.Esd)))
                    .ToList();
                readMine = () => copies.Select(c => new EsdMergeEsd(c.Copy) { Name = c.f.Name, Tag = c.f }).ToList();
            }
            else if (container.IsNew)
            {
                readMine = () => new List<EsdMergeEsd>();
            }
            else
            {
                var path = container.Path;
                readMine = () => Read(bank.TargetFS, path, container.IsBinder, container.Name);
            }

            Func<List<EsdMergeEsd>> readVanilla = null;
            if (!container.IsNew && vanillaFS != null)
            {
                var path = container.Path;
                // A container the project added has no game copy: checked first, so nothing logs a missing file
                readVanilla = () => vanillaFS.FileExists(path) ? Read(vanillaFS, path, container.IsBinder, container.Name) : null;
            }

            targets.Add(new EsdMergeTarget
            {
                Key = EsdMergeSource.KeyOf(container.Path),
                Name = container.Name,
                Path = container.Path,
                IsBinder = container.IsBinder,
                Tag = container,
                ReadMine = readMine,
                ReadVanilla = readVanilla
            });
        }

        return targets;
    }

    private static List<EsdMergeEsd> Read(VirtualFileSystem fs, string path, bool isBinder, string name)
    {
        var data = fs.ReadFile(path);
        return data == null ? null : EsdMergeSource.ReadContainer(data.Value, isBinder, name);
    }

    /// <summary>
    /// Another project of the same game, loaded as an auxiliary project (VFS and locator only). Only the files in its
    /// own folder are read: the rest are the game's, with nothing to merge. Run off the UI thread.
    /// </summary>
    public static async Task<EsdMergeSource> FromProject(ProjectEntry current, ProjectEntry other)
    {
        const EsdMergeSourceType type = EsdMergeSourceType.Project;
        var name = other.Descriptor.ProjectName;

        if (other.Descriptor.ProjectType != current.Descriptor.ProjectType)
            return EsdMergeSource.Failed(type, name, "Other_Game", other.Descriptor.ProjectType.ToString());

        await Smithbox.Orchestrator.LoadAuxiliaryProject(other, ProjectInitType.EsdEditorOnly, false);

        if (other.VFS == null)
            return EsdMergeSource.Failed(type, name, "Project_Not_Loaded");

        if (other.VFS.ProjectFS is EmptyVirtualFileSystem)
            return EsdMergeSource.Failed(type, name, "No_Project_Folder", other.Descriptor.ProjectPath);

        return EsdMergeSource.FromFileSystem(type, name, other.VFS.ProjectFS, ownsFileSystem: false);
    }

    /// <summary>A mod folder: the folder chosen, its parent or grandparent, whichever holds the ESD folders</summary>
    public static EsdMergeSource FromModFolder(string folder)
    {
        var root = EsdMergeSource.ResolveModRoot(folder);

        if (root == null)
            return EsdMergeSource.Failed(EsdMergeSourceType.ModFolder, folder ?? "", "No_Files");

        return EsdMergeSource.FromFileSystem(EsdMergeSourceType.ModFolder, root, new RealVirtualFileSystem(root, true), ownsFileSystem: true);
    }
}
