using System;
using System.IO;

namespace StudioCore.Utilities;

/// <summary>
/// The folder Smithbox keeps its settings, project list and user data in: %LocalAppData%\Smithbox\v3.
/// Smithbox 2.x uses %LocalAppData%\Smithbox itself, and crashes on (or resets) files written by this version,
/// so this version keeps to its own subfolder. On the first launch, the 2.x folders are copied (not moved) in,
/// so settings and projects carry over and 2.x keeps working.
/// </summary>
public static class AppDataFolder
{
    private const string VersionFolderName = "v3";

    // Built on first use, so the copy happens before anything reads from the folder, whichever entry point runs
    private static readonly Lazy<string> _root = new(CreateRoot);

    /// <summary>%LocalAppData%\Smithbox, shared with Smithbox 2.x. Only read when copying the old data in.</summary>
    public static string LegacyRoot => Path.Join(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Smithbox");

    /// <summary>%LocalAppData%\Smithbox\v3</summary>
    public static string Root => _root.Value;

    private static string CreateRoot()
    {
        var legacyRoot = LegacyRoot;
        var root = Path.Join(legacyRoot, VersionFolderName);

        if (Directory.Exists(root))
        {
            return root;
        }

        // Copied into a staging folder and renamed at the end, so a copy that fails part way is redone next launch
        var staging = Path.Join(legacyRoot, $"{VersionFolderName}.copying");

        try
        {
            if (Directory.Exists(staging))
            {
                Directory.Delete(staging, true);
            }

            Directory.CreateDirectory(staging);

            foreach (var dir in Directory.EnumerateDirectories(legacyRoot))
            {
                var name = Path.GetFileName(dir);

                if (name == VersionFolderName || name == $"{VersionFolderName}.copying" || name == "Crash Logs")
                {
                    continue;
                }

                CopyDirectory(dir, Path.Join(staging, name));
            }

            Directory.Move(staging, root);
        }
        catch (Exception)
        {
            // No logger exists yet. Start from defaults rather than stop Smithbox from launching.
            try
            {
                Directory.CreateDirectory(root);
            }
            catch (Exception)
            {
                // No logger yet; a folder that can't be made shows up when it is first written to
            }
        }

        return root;
    }

    private static void CopyDirectory(string source, string target)
    {
        Directory.CreateDirectory(target);

        foreach (var file in Directory.EnumerateFiles(source))
        {
            File.Copy(file, Path.Join(target, Path.GetFileName(file)), true);
        }

        foreach (var dir in Directory.EnumerateDirectories(source))
        {
            CopyDirectory(dir, Path.Join(target, Path.GetFileName(dir)));
        }
    }
}
