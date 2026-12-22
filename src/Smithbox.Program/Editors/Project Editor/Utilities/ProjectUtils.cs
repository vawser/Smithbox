#nullable enable
using Andre.IO.VFS;
using SoulsFormats;
using StudioCore.Editors.ParamEditor;
using StudioCore.Logger;
using StudioCore.Utilities;

namespace StudioCore.Application;

public class ProjectUtils
{
    private static readonly byte[] ZeroIv = new byte[16];
    public static string GetGameDirectory(ProjectEntry curProject)
    {
        return GetGameDirectory(curProject.Descriptor.ProjectType);
    }

    public static string GetGameDirectory(ProjectType curProjectType)
    {
        switch (curProjectType)
        {
            case ProjectType.Undefined:
                return "NONE";
            case ProjectType.DES:
                return "DES";
            case ProjectType.DS1:
                return "DS1";
            case ProjectType.DS1R:
                return "DS1R";
            case ProjectType.DS2:
                return "DS2";
            case ProjectType.DS2S:
                return "DS2S";
            case ProjectType.BB:
                return "BB";
            case ProjectType.DS3:
                return "DS3";
            case ProjectType.SDT:
                return "SDT";
            case ProjectType.ER:
                return "ER";
            case ProjectType.AC6:
                return "AC6";
            case ProjectType.NR:
                return "NR";
            case ProjectType.DB_NT:
                return "DB_NT";
            case ProjectType.DB:
                return "DB";
            default:
                throw new Exception(LOC.Get("PROJECT_Util_Project_Type_Not_Set"));
        }
    }

    public static void DeleteProject(ProjectEntry curProject)
    {
        Smithbox.Orchestrator.RemoveProject(curProject);
    }

    /// <summary>%LocalAppData%\Smithbox\v3, kept apart from the folder Smithbox 2.x uses</summary>
    public static string GetBaseFolder()
    {
        return AppDataFolder.Root;
    }

    public static string GetConfigurationFolder()
    {
        return Path.Join(AppDataFolder.Root, "Configuration");
    }
    public static string GetParamDeltaFolder()
    {
        return Path.Join(AppDataFolder.Root, "Data", "Param Deltas");
    }

    public static string GetThemeFolder()
    {
        return Path.Join(AppContext.BaseDirectory, "Assets", "Themes");
    }

    public static string GetProjectsFolder()
    {
        return Path.Join(AppDataFolder.Root, "Projects");
    }

    public static string GetLocalProjectFolder(ProjectEntry project)
    {
        return Path.Join(project.Descriptor.ProjectPath, ".smithbox", "Project");
    }

    public static List<string> GetLooseParamsInDir(VirtualFileSystem fs, string dir)
    {
        List<string> looseParams = new();

        string paramDir = Path.Combine(dir, "Param");
        looseParams.AddRange(fs.GetFileNamesWithExtensions(paramDir, ".param"));

        return looseParams;
    }

    public static string? NormalizePath(string? path)
    {
        return string.IsNullOrWhiteSpace(path)
            ? null
            : path.Trim().Replace('\\', '/'); // normalize separators and trim
    }

    /// <summary>
    /// Gets the VirtualFileSystem we should use for writes.
    /// If no suitable VFS is found, throws InvalidOperationException.
    /// </summary>
    /// <returns></returns>
    public static VirtualFileSystem GetFilesystemForWrite(ProjectEntry curProject)
    {
        if (curProject.VFS.ProjectFS is not EmptyVirtualFileSystem)
            return curProject.VFS.ProjectFS;

        if (curProject.VFS.VanillaRealFS is not EmptyVirtualFileSystem)
            return curProject.VFS.VanillaRealFS;

        throw new InvalidOperationException(LOC.Get("PROJECT_Util_Missing_Suitable_VFS"));
    }

    /// <summary>
    /// Whether <paramref name="path"/> is <paramref name="directory"/> or somewhere inside it.
    /// </summary>
    public static bool IsSameOrInsideDirectory(string? path, string? directory)
    {
        if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(directory))
            return false;

        try
        {
            var fullPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
            var fullDirectory = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory));

            if (fullPath.Equals(fullDirectory, StringComparison.OrdinalIgnoreCase))
                return true;

            return fullPath.StartsWith(fullDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <returns>Whether the file was written. A failure is logged as an error.</returns>
    public static bool WriteWithBackup<T>(ProjectEntry curProject, string assetPath, T item,
        params object[] writeparms) where T : SoulsFile<T>, new()
    {
        return WriteWithBackup(curProject, curProject.VFS.FS, curProject.VFS.ProjectFS, assetPath, item,
            curProject.Descriptor.ProjectType, writeparms);
    }

    /// <returns>Whether the file was written. A failure is logged as an error.</returns>
    public static bool WriteWithBackup<T>(ProjectEntry curProject, VirtualFileSystem vanillaFs, VirtualFileSystem toFs, string assetPath,
        T item, ProjectType gameType = ProjectType.Undefined, params object[] writeparms) where T : SoulsFile<T>, new()
    {
        try
        {
            BackupBeforeWrite(curProject, toFs, assetPath);

            var compressionOverride = ParamSaveCompression.GetOverride(
                gameType == ProjectType.Undefined ? curProject.Descriptor.ProjectType : gameType);

            if (gameType == ProjectType.DS3 && item is BND4 bndDS3)
            {
                if (compressionOverride is ParamSaveCompressionType.Default)
                {
                    toFs.WriteFile(assetPath + ".temp", SFUtil.EncryptDS3Regulation(bndDS3, ZeroIv));
                }
                else
                {
                    var currentCompression = ParamSaveCompression.GetCurrentOverride();
                    toFs.WriteFile(assetPath + ".temp", SFUtil.EncryptDS3Regulation(bndDS3, ZeroIv, currentCompression));
                }
            }
            else if (gameType == ProjectType.ER && item is BND4 bndER)
            {
                if (compressionOverride is ParamSaveCompressionType.Default)
                {
                    toFs.WriteFile(assetPath + ".temp", SFUtil.EncryptERRegulation(bndER, ZeroIv));
                }
                else
                {
                    var currentCompression = ParamSaveCompression.GetCurrentOverride();
                    toFs.WriteFile(assetPath + ".temp", SFUtil.EncryptERRegulation(bndER, ZeroIv, currentCompression));
                }
            }
            else if (gameType == ProjectType.NR && item is BND4 bndNR)
            {
                if (compressionOverride is ParamSaveCompressionType.Default)
                {
                    toFs.WriteFile(assetPath + ".temp", SFUtil.EncryptNightreignRegulation(bndNR, ZeroIv));
                }
                else
                {
                    var currentCompression = ParamSaveCompression.GetCurrentOverride();
                    toFs.WriteFile(assetPath + ".temp", SFUtil.EncryptNightreignRegulation(bndNR, ZeroIv, currentCompression));
                }
            }
            else if (gameType == ProjectType.AC6 && item is BND4 bndAC6)
            {
                if (compressionOverride is ParamSaveCompressionType.Default)
                {
                    toFs.WriteFile(assetPath + ".temp", SFUtil.EncryptAC6Regulation(bndAC6, ZeroIv));
                }
                else
                {
                    var currentCompression = ParamSaveCompression.GetCurrentOverride();
                    toFs.WriteFile(assetPath + ".temp", SFUtil.EncryptAC6Regulation(bndAC6, ZeroIv, currentCompression));
                }
            }
            else if (item is BXF3 or BXF4)
            {
                var bhdPath = $@"{(string)writeparms[0]}";
                byte[] bhd = [], bdt = [];
                if (item is BXF3 bxf3)
                {
                    bxf3.Write(out bhd, out bdt);

                    // Ugly but until I rethink the binder API we need to dispose it before touching the existing files
                    bxf3.Dispose();
                }
                else if (item is BXF4 bxf4)
                {
                    bxf4.Write(out bhd, out bdt);

                    // Ugly but until I rethink the binder API we need to dispose it before touching the existing files
                    bxf4.Dispose();
                }

                if (CFG.Current.Project.Project_Enable_Backup_Saves)
                {
                    if (toFs.FileExists(bhdPath))
                    {
                        toFs.Copy(bhdPath, bhdPath + ".prev");
                    }

                    if (toFs.FileExists(assetPath))
                    {
                        toFs.Copy(assetPath, assetPath + ".prev");
                    }
                }

                // Both halves are replaced, or the header would index a data file it wasn't written with
                toFs.WritePair(bhdPath, bhd, assetPath, bdt);

                return true;
            }
            else
            {
                if (compressionOverride is ParamSaveCompressionType.Default)
                {
                    toFs.WriteFile(assetPath + ".temp", item.Write());
                }
                else
                {
                    var currentCompression = ParamSaveCompression.GetCurrentOverride();
                    toFs.WriteFile(assetPath + ".temp", item.Write(currentCompression));
                }
            }

            // Ugly but until I rethink the binder API we need to dispose it before touching the existing files
            if (item is IDisposable d)
            {
                d.Dispose();
            }

            ReplaceWithTemp(toFs, assetPath);

            return true;
        }
        catch (Exception e)
        {
            // An error, not a plain log line: a locked file (e.g. the game is running) must not look like a save
            Smithbox.LogError<ProjectUtils>(
                LOC.Get("PROJECT_Util_Failed_To_Save", Path.GetFileName(assetPath)), LogPriority.High, e);

            return false;
        }
    }

    /// <summary>
    /// Compresses and writes an already serialized file (not a regulation or a split binder), with the same backups as
    /// <see cref="WriteWithBackup{T}(ProjectEntry, VirtualFileSystem, VirtualFileSystem, string, T, ProjectType, object[])"/>.
    /// Works on bytes only, for a <see cref="StudioCore.Editors.Common.BackgroundSave"/> worker. A failure is thrown.
    /// </summary>
    /// <param name="uncompressed">The file, written with <see cref="DCX.Type.None"/></param>
    /// <param name="compression">From <see cref="SaveCompression"/></param>
    public static void WriteBytesWithBackup(ProjectEntry curProject, VirtualFileSystem toFs, string assetPath,
        byte[] uncompressed, DCX.Type compression)
    {
        BackupBeforeWrite(curProject, toFs, assetPath);
        toFs.WriteFile(assetPath + ".temp",
            compression == DCX.Type.None ? uncompressed : DCX.Compress(uncompressed, compression));
        ReplaceWithTemp(toFs, assetPath);
    }

    /// <summary>The compression WriteWithBackup saves a file with: the file's own, unless the user's setting overrides it</summary>
    public static DCX.Type SaveCompression(ProjectEntry curProject, DCX.Type own) =>
        ParamSaveCompression.GetOverride(curProject.Descriptor.ProjectType) is ParamSaveCompressionType.Default
            ? own : ParamSaveCompression.GetCurrentOverride();

    private static void BackupBeforeWrite(ProjectEntry curProject, VirtualFileSystem toFs, string assetPath)
    {
        if (CFG.Current.Project.Project_Enable_Comprehensive_Backups && toFs.FileExists(assetPath))
        {
            // Zero-padded so the backup folders sort chronologically
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            var writeDir = Path.Join($"{curProject.Descriptor.ProjectPath}", ".backup", timestamp);

            Directory.CreateDirectory(writeDir);
            toFs.Copy(assetPath, Path.Join(writeDir, Path.GetFileName(assetPath)));
        }

        // Make a backup of the original file if a mod path doesn't exist
        if (toFs != curProject.VFS.ProjectFS && !toFs.FileExists($"{assetPath}.bak") && toFs.FileExists(assetPath)
            && CFG.Current.Project.Project_Enable_Backup_Saves)
        {
            toFs.Copy(assetPath, $"{assetPath}.bak");
        }
    }

    private static void ReplaceWithTemp(VirtualFileSystem toFs, string assetPath)
    {
        if (CFG.Current.Project.Project_Enable_Backup_Saves && toFs.FileExists(assetPath))
            toFs.Copy(assetPath, assetPath + ".prev");

        toFs.Move(assetPath + ".temp", assetPath);
    }

    public static List<string> GetBackupFiles(string rootDirectory)
    {
        if (string.IsNullOrWhiteSpace(rootDirectory) || !Directory.Exists(rootDirectory))
            throw new DirectoryNotFoundException(LOC.Get("PROJECT_Util_Missing_Directory_For_Backup", rootDirectory));

        var results = new List<string>();

        foreach (var file in Directory.EnumerateFiles(rootDirectory, "*.*", SearchOption.AllDirectories))
        {
            string ext = Path.GetExtension(file);

            if (ext.Equals(".bak", StringComparison.OrdinalIgnoreCase) ||
                ext.Equals(".prev", StringComparison.OrdinalIgnoreCase))
            {
                results.Add(file);
            }
        }

        return results;
    }

    public static void DeleteFiles(IEnumerable<string> files)
    {
        foreach (var file in files)
        {
            try
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            catch (Exception ex)
            {
                // Log or handle as needed
                Smithbox.Log<ProjectUtils>(
                    LOC.Get("PROJECT_Util_Failed_To_Delete", $"{file}: {ex.Message}"));
            }
        }
    }
}
