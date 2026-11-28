using Andre.IO.VFS;
using StudioCore.Application;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// The editor side of EMEVD Merge's inputs (Claude/Documentation/EMEVD Merge Plan.md §6, §7): this project's files
/// as analysis targets, and the sources that need the editor (another project). The merge itself (EmevdMerge,
/// EmevdMergeLines, EmevdMergeSource, EmevdMergeAnalysis) has no editor dependencies.
/// </summary>
public static class EmevdMergeSources
{
    /// <summary>A problem as the review and the log show it: <c>EMEVD_Merge_Problem_{Code}</c>, {0} subject, {1} detail</summary>
    public static string Describe(EmevdMergeProblem problem) =>
        LOC.Get($"EMEVD_Merge_Problem_{problem.Code}", problem.Subject, problem.Detail ?? "");

    #region Targets

    /// <summary>
    /// This project's files as targets. Call on the UI thread: an open file is copied here (its unsaved edits
    /// included, and the worker never reads a live object); an unopened one is read on the worker. DS2 / SotFS read
    /// the game's regulation once, on the worker, for every file's vanilla side.
    /// </summary>
    public static List<EmevdMergeTarget> BuildTargets(ProjectEntry project)
    {
        var bank = project.Handler.EmevdData?.PrimaryBank;
        var targets = new List<EmevdMergeTarget>();

        if (bank == null)
            return targets;

        var vanillaFS = project.VFS.VanillaFS;
        var vanillaRegulation = new Lazy<Dictionary<string, byte[]>>(bank.ReadVanillaRegulationEntries);

        foreach (var file in bank.Files)
        {
            Func<EmevdMergeFile> readMine;

            if (file.IsLoaded)
            {
                var copy = EmevdCompare.CloneFile(file.Emevd);
                readMine = () => new EmevdMergeFile(copy) { Name = file.Name, Tag = file };
            }
            else if (file.EntryName != null)
            {
                var entry = file.EntryName;
                readMine = () => bank.ReadRegulationEntry(entry) is { } bytes
                    ? new EmevdMergeFile { Name = file.Name, Bytes = bytes, Tag = file }
                    : null;
            }
            else
            {
                var path = file.Path;
                readMine = () => ReadBytes(bank.TargetFS, path, file);
            }

            Func<EmevdMergeFile> readVanilla;

            if (file.EntryName != null)
            {
                var entry = file.EntryName;
                readVanilla = () => vanillaRegulation.Value.TryGetValue(entry, out var bytes)
                    ? new EmevdMergeFile { Name = file.Name, Bytes = bytes }
                    : null;
            }
            else
            {
                var path = file.Path;
                // A file the project added has no game copy: checked first, so nothing logs a missing file
                readVanilla = () => vanillaFS != null && vanillaFS.FileExists(path) ? ReadBytes(vanillaFS, path, null) : null;
            }

            targets.Add(new EmevdMergeTarget
            {
                Key = EmevdMergeSource.KeyOf(file.Name),
                Name = file.Name,
                Tag = file,
                ReadMine = readMine,
                ReadVanilla = readVanilla
            });
        }

        return targets;
    }

    private static EmevdMergeFile ReadBytes(VirtualFileSystem fs, string path, object tag)
    {
        try
        {
            var data = fs.ReadFile(path);
            return data == null ? null : new EmevdMergeFile { Name = EmevdMergeSource.KeyOf(path), Bytes = data.Value.ToArray(), Tag = tag };
        }
        catch (Exception)
        {
            return null;
        }
    }

    #endregion

    #region Sources

    /// <summary>
    /// Another project of the same game, loaded as an auxiliary project (VFS and locator only). Only the files in its
    /// own folder are read: the rest are the game's, with nothing to merge. Run off the UI thread.
    /// </summary>
    public static async Task<EmevdMergeSource> FromProject(ProjectEntry current, ProjectEntry other)
    {
        const EmevdMergeSourceType type = EmevdMergeSourceType.Project;
        var name = other.Descriptor.ProjectName;

        if (other.Descriptor.ProjectType != current.Descriptor.ProjectType)
            return EmevdMergeSource.Failed(type, name, "Other_Game", other.Descriptor.ProjectType.ToString());

        await Smithbox.Orchestrator.LoadAuxiliaryProject(other, ProjectInitType.EmevdEditorOnly, false);

        if (other.VFS == null)
            return EmevdMergeSource.Failed(type, name, "Project_Not_Loaded");

        if (other.VFS.ProjectFS is EmptyVirtualFileSystem)
            return EmevdMergeSource.Failed(type, name, "No_Project_Folder", other.Descriptor.ProjectPath);

        return EmevdMergeSource.FromFileSystem(type, name, other.VFS.ProjectFS, InRegulation(current), ownsFileSystem: false);
    }

    /// <summary>A mod folder: the folder chosen, its parent or grandparent, whichever holds event/ (or the regulation)</summary>
    public static EmevdMergeSource FromModFolder(ProjectEntry project, string folder)
    {
        var regulation = InRegulation(project);
        var root = EmevdMergeSource.ResolveModRoot(folder, regulation);

        if (root == null)
            return EmevdMergeSource.Failed(EmevdMergeSourceType.ModFolder, folder ?? "", regulation ? "No_Regulation" : "No_Files");

        return EmevdMergeSource.FromFileSystem(EmevdMergeSourceType.ModFolder, root, new RealVirtualFileSystem(root, true),
            regulation, ownsFileSystem: true);
    }

    private static bool InRegulation(ProjectEntry project) => project.Handler.EmevdData?.PrimaryBank?.InRegulation ?? false;

    #endregion
}
