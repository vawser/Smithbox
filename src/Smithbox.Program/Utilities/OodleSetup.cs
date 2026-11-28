using StudioCore.Platforms;
using System;
using System.IO;
using System.Linq;

namespace StudioCore.Utilities;

/// <summary>
/// Oodle (oo2core) is proprietary and is not shipped with Smithbox.
/// Each Oodle-using game ships its own copy next to its executable, so on project load
/// any oo2core library found in the game directory is copied into the Smithbox program directory,
/// where the SoulsFormats Oodle bindings load it from. The file names come from the platform
/// (<see cref="IPlatform.OodleLibraryNames"/>).
/// </summary>
public static class OodleSetup
{
    /// <summary>
    /// Copies every oo2core library present in <paramref name="gameDirectory"/> that the
    /// program directory does not already have. Works for any project type.
    /// </summary>
    public static void CopyFromGameDirectory(string gameDirectory)
    {
        if (string.IsNullOrEmpty(gameDirectory) || !Directory.Exists(gameDirectory))
            return;

        var platform = PlatformServices.Current;

        foreach (var fileName in platform.OodleLibraryNames)
        {
            var sourcePath = Path.Join(gameDirectory, fileName);
            var targetPath = Path.Join(AppContext.BaseDirectory, fileName);

            if (File.Exists(sourcePath) && !File.Exists(targetPath))
            {
                File.Copy(sourcePath, targetPath);
            }
        }

        // The games are Windows builds, so on Linux/macOS (e.g. through Proton) the game folder holds only the Windows
        // DLL. Say so once per project load, as Oodle games then can't be opened until a native library is supplied.
        if (!OperatingSystem.IsWindows()
            && !platform.OodleLibraryNames.Any(name => File.Exists(Path.Join(AppContext.BaseDirectory, name)))
            && Directory.EnumerateFiles(gameDirectory, "oo2core_*_win64.dll").Any())
        {
            Smithbox.LogWarning(typeof(OodleSetup), LOC.Get("PLATFORM_Oodle_Missing", platform.Name, gameDirectory));
        }
    }
}
