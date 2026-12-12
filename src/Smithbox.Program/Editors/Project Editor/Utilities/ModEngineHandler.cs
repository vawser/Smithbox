#nullable enable
using StudioCore.Utilities;
using System.Diagnostics;
using System.IO;

namespace StudioCore.Application;

public static class ModEngineHandler
{

    public static bool IsME3Project(ProjectEntry curProject)
    {
        if (curProject.Descriptor == null)
            return false;

        if (curProject.Descriptor.ProjectType is ProjectType.DS3 or ProjectType.SDT or ProjectType.ER or ProjectType.AC6 or ProjectType.NR)
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// The profile name for a project: its name, made safe for a file name, followed by its GUID.
    /// </summary>
    private static string GetProfileName(ProjectEntry curProject)
    {
        var name = curProject.Descriptor.ProjectName.Trim();

        foreach (var c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '_');
        }

        return $"{name}-{curProject.Descriptor.ProjectGUID}";
    }

    /// <summary>
    /// Finds the project's profile in the profile directory. Matched by the GUID suffix, so a profile made before
    /// the project was renamed is still found.
    /// </summary>
    /// <returns>The profile's path, or null if there is none.</returns>
    public static string? FindME3Profile(ProjectEntry curProject)
    {
        var profileDir = CFG.Current.Project.Project_ME3_Profile_Directory;

        if (string.IsNullOrEmpty(profileDir) || !Directory.Exists(profileDir))
            return null;

        var exactPath = Path.Combine(profileDir, $"{GetProfileName(curProject)}.me3");

        if (File.Exists(exactPath))
            return exactPath;

        try
        {
            return Directory.EnumerateFiles(profileDir, $"*-{curProject.Descriptor.ProjectGUID}.me3").FirstOrDefault();
        }
        catch (Exception)
        {
            return null;
        }
    }

    public static void CreateME3Profile(ProjectEntry curProject)
    {
        if (CFG.Current.Project.Project_ME3_Profile_Directory == "")
            return;

        if (!Directory.Exists(CFG.Current.Project.Project_ME3_Profile_Directory))
        {
            Smithbox.Log(typeof(ModEngineHandler),
                LOC.Get("PROJECT_Util_ME3_Profile_Missing"));
            return;
        }

        var projectName = GetProfileName(curProject);
        var absPath = $"{curProject.Descriptor.ProjectPath}".Replace(@"\", "/"); // Correct backslash to forward slash
        var gametype = "nr";

        if (curProject.Descriptor.ProjectType is ProjectType.ER)
        {
            gametype = "er";
        }

        if (curProject.Descriptor.ProjectType is ProjectType.AC6)
        {
            gametype = "ac6";
        }

        if (curProject.Descriptor.ProjectType is ProjectType.DS3)
        {
            gametype = "ds3";
        }

        if (curProject.Descriptor.ProjectType is ProjectType.SDT)
        {
            gametype = "sdt";
        }

        var profileString = $"profileVersion = \"v1\"\r\nnatives = []\r\n\r\n[[packages]] \r\nid = \"{projectName}\" \r\nsource = \"{absPath}\" \r\n\r\n[[supports]]\r\ngame = \"{gametype}\"\r\n";

        var writePath = Path.Combine(CFG.Current.Project.Project_ME3_Profile_Directory, $"{projectName}.me3");

        try
        {
            StudioCore.Application.ConfigFiles.Write(writePath, profileString);
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(ModEngineHandler), LOC.Get("PROJECT_Util_ME3_Create_Profile_FAIL", writePath), e);
        }
    }

    // ME3ProfileExists is called every frame by the configuration menu, so the directory search is cached briefly
    private static Guid _cachedProfileGuid;
    private static bool _cachedProfileExists;
    private static DateTime _cachedProfileTime;

    public static bool ME3ProfileExists(ProjectEntry curProject)
    {
        var now = DateTime.UtcNow;

        if (_cachedProfileGuid != curProject.Descriptor.ProjectGUID || now - _cachedProfileTime > TimeSpan.FromSeconds(1))
        {
            _cachedProfileGuid = curProject.Descriptor.ProjectGUID;
            _cachedProfileExists = FindME3Profile(curProject) != null;
            _cachedProfileTime = now;
        }

        return _cachedProfileExists;
    }

    /// <summary>
    /// The me3 executable: on Smithbox's PATH, else on the user's or machine's PATH as saved now (the me3 installer
    /// adds itself to the user PATH, which a Smithbox started before the install doesn't see), else in the
    /// installer's default folder.
    /// </summary>
    /// <returns>The executable's path, or null if it isn't found.</returns>
    public static string? FindME3Executable()
    {
        var exeName = OperatingSystem.IsWindows() ? "me3.exe" : "me3";

        var paths = new List<string?> { Environment.GetEnvironmentVariable("PATH") };

        if (OperatingSystem.IsWindows())
        {
            paths.Add(Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User));
            paths.Add(Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Machine));
        }

        foreach (var dir in paths.Where(p => !string.IsNullOrEmpty(p))
                     .SelectMany(p => p!.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)))
        {
            try
            {
                var candidate = Path.Combine(Environment.ExpandEnvironmentVariables(dir.Trim().Trim('"')), exeName);

                if (File.Exists(candidate))
                    return candidate;
            }
            catch (ArgumentException)
            {
                // A PATH entry that isn't a valid path
            }
        }

        if (OperatingSystem.IsWindows())
        {
            var installed = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Programs", "garyttierney", "me3", "bin", exeName);

            if (File.Exists(installed))
                return installed;
        }

        return null;
    }

    public static void LaunchME3Mod(ProjectEntry curProject)
    {
        if (CFG.Current.Project.Project_ME3_Profile_Directory == "")
            return;

        if (!Directory.Exists(CFG.Current.Project.Project_ME3_Profile_Directory))
            return;

        var targetFile = FindME3Profile(curProject);

        if (targetFile != null)
        {
            string? me3;
            var setPath = CFG.Current.Project.Project_ME3_Executable_Path?.Trim().Trim('"');

            if (!string.IsNullOrEmpty(setPath))
            {
                // The one set in the settings is used as given: a wrong path is reported, not replaced by another me3
                if (!File.Exists(setPath))
                {
                    Smithbox.Log(typeof(ModEngineHandler), LOC.Get("PROJECT_Util_ME3_Exe_Setting_Missing", setPath),
                        Microsoft.Extensions.Logging.LogLevel.Warning);
                    return;
                }

                me3 = setPath;
            }
            else
            {
                me3 = FindME3Executable();

                if (me3 == null)
                {
                    Smithbox.Log(typeof(ModEngineHandler), LOC.Get("PROJECT_Util_ME3_Exe_Missing"),
                        Microsoft.Extensions.Logging.LogLevel.Warning);
                    return;
                }
            }

            // me3 is started directly with its launch command, rather than opening the .me3 file (cmd /c <profile>.me3):
            // that runs whatever Windows associates with .me3, passing only the path ("me3.exe <path>" isn't a me3
            // command), and with no association Windows asks which app to use. Either way nothing was launched.
            // Output isn't redirected: nothing reads it, and a full pipe would stall ME3
            var startInfo = new ProcessStartInfo
            {
                FileName = me3,
                WorkingDirectory = CFG.Current.Project.Project_ME3_Profile_Directory,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            startInfo.ArgumentList.Add("launch");
            startInfo.ArgumentList.Add("--profile");
            startInfo.ArgumentList.Add(Path.GetFullPath(targetFile));

            try
            {
                using var process = Process.Start(startInfo);
            }
            catch (Exception e)
            {
                Smithbox.LogError(typeof(ModEngineHandler), LOC.Get("PROJECT_Util_ME3_Launch_FAIL", targetFile), e);
            }
        }
        else
        {
            Smithbox.Log(typeof(ModEngineHandler), LOC.Get("PROJECT_Util_ME3_Find_Profile_FAIL", CFG.Current.Project.Project_ME3_Profile_Directory));
        }
    }
}
