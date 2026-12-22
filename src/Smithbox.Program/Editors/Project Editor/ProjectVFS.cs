#nullable enable annotations
using Andre.Formats.GameRead;
using Andre.IO.VFS;
using StudioCore.Editors.Common;
using StudioCore.Logger;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Application;

public class ProjectVFS : IDisposable
{
    public ProjectEntry Project;

    public VirtualFileSystem FS = EmptyVirtualFileSystem.Instance;

    public VirtualFileSystem ProjectFS = EmptyVirtualFileSystem.Instance;

    public VirtualFileSystem VanillaBinderFS = EmptyVirtualFileSystem.Instance;

    public VirtualFileSystem VanillaRealFS = EmptyVirtualFileSystem.Instance;

    public VirtualFileSystem VanillaFS = EmptyVirtualFileSystem.Instance;

    /// <summary>File-level vanilla status (Added / Modified / Unchanged) for editors' file lists; see FileStatus</summary>
    public ProjectFileStatus? FileStatusCache { get; private set; }

    /// <summary>Checks the files the project saves; null for the games it has no rules for</summary>
    public GameReadGuard? GameRead { get; private set; }

    public ProjectVFS(ProjectEntry project)
    {
        Project = project;
    }

    public void Initialize()
    {
        DisposeInternal();

        List<VirtualFileSystem> fileSystems = [];

        // Order of addition to FS determines precendence when getting a file
        // e.g. ProjectFS is prioritised over VanillaFS

        // Project File System
        if (Directory.Exists(Project.Descriptor.ProjectPath))
        {
            ProjectFS = new RealVirtualFileSystem(Project.Descriptor.ProjectPath, false);
            fileSystems.Add(ProjectFS);

            if (Project.Descriptor.ProjectType is ProjectType.DES)
            {
                ProjectFS.FileWritten += MirrorDesDcxWrite;
            }

            // Only for the games whose reading rules are known
            if (GameReadProfile.For(Project.Descriptor.ProjectType.AsAndreGame()) is { } readRules)
            {
                GameRead = new GameReadGuard(ProjectFS, readRules);
            }
        }
        else
        {
            ProjectFS = EmptyVirtualFileSystem.Instance;
        }

        // Vanilla File System
        if (Directory.Exists(Project.Descriptor.DataPath))
        {
            VanillaRealFS = new RealVirtualFileSystem(Project.Descriptor.DataPath, false);

            var andreGame = Project.Descriptor.ProjectType.AsAndreGame();

            if(CFG.Current.Project.Project_VFS_Prefer_Loose_Files)
            {
                fileSystems.Add(VanillaRealFS);
            }

            if (andreGame != null)
            {
                if (!Project.Descriptor.ProjectType.IsLooseGame())
                {
                    // An archive that can't be opened is skipped (and named in the log), so the others still load
                    var archiveFailures = new List<(string Path, Exception Error)>();

                    VanillaBinderFS = ArchiveBinderVirtualFileSystem.FromGameFolder(Project.Descriptor.DataPath, andreGame.Value, archiveFailures);
                    fileSystems.Add(VanillaBinderFS);

                    foreach (var (path, error) in archiveFailures)
                    {
                        Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Archive_Skipped", path), LogPriority.High, error);
                    }
                }

                VanillaFS = new CompundVirtualFileSystem([VanillaBinderFS, VanillaRealFS]);
            }
            else
            {
                VanillaRealFS = EmptyVirtualFileSystem.Instance;
                VanillaFS = EmptyVirtualFileSystem.Instance;
            }

            if (!CFG.Current.Project.Project_VFS_Prefer_Loose_Files)
            {
                fileSystems.Add(VanillaRealFS);
            }
        }
        else
        {
            VanillaRealFS = EmptyVirtualFileSystem.Instance;
            VanillaFS = EmptyVirtualFileSystem.Instance;
        }

        if (fileSystems.Count == 0)
            FS = EmptyVirtualFileSystem.Instance;
        else
            FS = new CompundVirtualFileSystem(fileSystems);

        FileStatusCache = new ProjectFileStatus(this, Project.Descriptor.ProjectPath);
    }

    /// <summary>
    /// How a file in the VFS compares with the game's copy: Added (project only), Modified (bytes differ),
    /// Unchanged (identical, or not in the project), or None (neither has it, or the compare is still running).
    /// Cheap enough to call while drawing; see ProjectFileStatus.
    /// </summary>
    public VanillaStatus FileStatus(string path) => FileStatusCache?.Get(path) ?? VanillaStatus.None;

    /// <summary>FileStatus for a file the project keeps at a different path from the game's</summary>
    public VanillaStatus FileStatus(string projectPath, string vanillaPath) =>
        FileStatusCache?.Get(projectPath, vanillaPath) ?? VanillaStatus.None;

    /// <summary>
    /// Demon's Souls ships most of its files twice, as X and X.dcx, with the same data (see
    /// Claude/Documentation/Model Editor.md §4.1 DES display fixes). Which one the game reads can't be told from its files,
    /// so a written X.dcx is also written, decompressed, to X wherever the game or project has X. The file lists only
    /// show the .dcx (ProjectFileLocator), so the plain copy is never edited on its own.
    /// </summary>
    private void MirrorDesDcxWrite(string path)
    {
        // Writes outside the project (the comprehensive backups) are left alone
        if (string.IsNullOrWhiteSpace(path) || Path.IsPathRooted(path.TrimStart('/', '\\')) ||
            !path.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase))
            return;

        var twin = path[..^4];

        try
        {
            if (!FS.FileExists(twin))
                return;

            var file = ProjectFS.GetFile(path);
            if (file == null)
                return;

            var data = SoulsFormats.DCX.Decompress(file.GetData());
            ProjectFS.WriteFile(twin, data.ToArray());
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, $"Failed to mirror {path} to its uncompressed copy {twin}", LogPriority.High, e);
        }
    }

    private bool _disposed;

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        if (_disposed)
            return;

        DisposeInternal();

        _disposed = true;
    }

    private void DisposeInternal()
    {
        // Stop the compare worker before the file systems it reads go away
        FileStatusCache?.Dispose();
        FileStatusCache = null;
        GameRead = null;

        FS?.Dispose();
        ProjectFS?.Dispose();
        VanillaBinderFS?.Dispose();
        VanillaRealFS?.Dispose();
        VanillaFS?.Dispose();
        FS?.Dispose();

        FS = EmptyVirtualFileSystem.Instance;
        ProjectFS = EmptyVirtualFileSystem.Instance;
        VanillaBinderFS = EmptyVirtualFileSystem.Instance;
        VanillaRealFS = EmptyVirtualFileSystem.Instance;
        VanillaFS = EmptyVirtualFileSystem.Instance;
        FS = EmptyVirtualFileSystem.Instance;
    }
}
