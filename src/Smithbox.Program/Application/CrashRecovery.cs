#nullable enable
using Andre.IO.VFS;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace StudioCore.Application;

/// <summary>
/// After a crash, saves the unsaved changes of the open projects into a recovery folder,
/// <c>&lt;project&gt;/.recovery/&lt;time&gt;</c>, laid out like the project. The project's own files aren't changed: the
/// crash may have left the editors' data half-edited, so the user decides what to copy back.
/// Uses the editors' normal saves (<see cref="ProjectEntry.GetUnsavedChanges"/>, as the unsaved changes prompt does),
/// with the project's file system redirected.
/// </summary>
/// <remarks>
/// Text here is English, like the crash dialog and log it goes into. Runs only for a crash that reaches
/// Program.Main: a native crash or an exception on another thread ends the process without it.
/// </remarks>
public static class CrashRecovery
{
    // A save that was already running, and the saves started here. Large binders take a while to compress.
    private static readonly TimeSpan RunningSaveTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan SaveTimeout = TimeSpan.FromMinutes(2);

    /// <summary>
    /// True while the recovery saves run. Nothing is drawn any more, so a save must not ask the user anything.
    /// </summary>
    public static bool Active { get; private set; }

    /// <summary>What was recovered and where, for the crash dialog and log. Empty if nothing was unsaved.</summary>
    public static IReadOnlyList<string> Notice => _notice;

    private static readonly List<string> _notice = new();

    /// <summary><see cref="Notice"/> as text to add to the crash dialog, or an empty string</summary>
    public static string DialogText => _notice.Count == 0 ? "" : "\n\n" + string.Join("\n", _notice);

    /// <summary>Saves what is unsaved in each project. Never throws.</summary>
    public static void SaveUnsavedWork(IEnumerable<ProjectEntry> projects)
    {
        Active = true;

        try
        {
            foreach (var project in projects.Where(p => p is { IsActive: true }).ToList())
            {
                try
                {
                    Recover(project);
                }
                catch (Exception e)
                {
                    _notice.Add($"The unsaved changes of \"{project.Descriptor.ProjectName}\" couldn't be recovered: {e.Message}");
                }
            }
        }
        catch (Exception e)
        {
            _notice.Add($"The unsaved changes couldn't be recovered: {e.Message}");
        }
        finally
        {
            Active = false;
        }
    }

    private static void Recover(ProjectEntry project)
    {
        // A save already running writes to the project, as the user asked. One that doesn't finish keeps its changes
        // marked as unsaved, so they are saved again below.
        WaitForSaves(project, RunningSaveTimeout);

        var unsaved = project.GetUnsavedChanges();

        if (unsaved.Count == 0)
            return;

        var name = project.Descriptor.ProjectName;

        if (project.VFS?.ProjectFS is not RealVirtualFileSystem projectFs)
        {
            _notice.Add($"The unsaved changes of \"{name}\" couldn't be recovered: the project folder isn't available.");
            return;
        }

        var projectPath = project.Descriptor.ProjectPath;
        var folder = CreateFolder(projectPath, name);

        projectFs.RedirectWrites(folder);

        // Smithbox's own data (.smithbox, .backup) is written by path rather than through the file system
        project.Descriptor.ProjectPath = folder;

        try
        {
            foreach (var editor in unsaved)
            {
                try
                {
                    editor.Save();
                }
                catch (Exception e)
                {
                    Smithbox.LogError(typeof(CrashRecovery), $"Failed to recover the unsaved changes of {editor.Name}", e);
                }
            }

            WaitForSaves(project, SaveTimeout);
        }
        finally
        {
            project.Descriptor.ProjectPath = projectPath;
        }

        _notice.Add($"The unsaved changes of \"{name}\" were saved to \"{folder}\".");
        _notice.Add("Your mod's own files weren't changed. To restore the changes, copy the recovered files over them.");

        // A save clears what it wrote, so what is still listed wasn't recovered
        foreach (var editor in project.GetUnsavedChanges())
        {
            _notice.Add($"Not recovered from {editor.Name}: {string.Join(", ", editor.Files)}");
        }
    }

    private static void WaitForSaves(ProjectEntry project, TimeSpan timeout)
    {
        var clock = Stopwatch.StartNew();

        while (project.IsSavingUnsaved() && clock.Elapsed < timeout)
        {
            Thread.Sleep(20);
        }
    }

    /// <summary>
    /// In the project folder, where the user will look; else (read-only, a full disk) in Smithbox's data folder. The
    /// project scan and the release builder skip folders starting with a dot.
    /// </summary>
    private static string CreateFolder(string projectPath, string projectName)
    {
        var time = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

        try
        {
            return CreateWritable(Path.Join(projectPath, ".recovery", time));
        }
        catch (Exception)
        {
            var safeName = string.Concat(projectName.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

            return CreateWritable(Path.Join(AppDataFolder.Root, "Recovery", $"{time} {safeName}".TrimEnd(' ', '.')));
        }
    }

    private static string CreateWritable(string folder)
    {
        Directory.CreateDirectory(folder);

        ConfigFiles.Write(Path.Join(folder, "About these files.txt"),
            "Smithbox closed because of an error. These are the changes that weren't saved at that moment.\n" +
            "The mod's own files weren't changed. Check these files, then copy them over the mod's files to restore them.\n");

        return folder;
    }
}
