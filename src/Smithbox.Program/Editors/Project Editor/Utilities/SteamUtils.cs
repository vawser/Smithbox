#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace StudioCore.Application;

/// <summary>
/// Finds Steam and the games it has installed: the registry on Windows, the usual Steam folders on Linux and macOS.
/// Runtime checks rather than #if, so every build compiles every branch (see PORTING.md).
/// </summary>
public static class SteamGameLocator
{
    public static string? GetSteamInstallPath()
    {
        if (OperatingSystem.IsWindows())
        {
            using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam"))
            {
                if (key != null)
                {
                    return key.GetValue("InstallPath") as string;
                }
            }
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "/Steam";
            if (Directory.Exists(path))
                return path;
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            var candidates = new[]
            {
                Path.Combine(home, ".steam", "steam"),
                Path.Combine(home, ".local", "share", "Steam"),
                Path.Combine(home, ".steam", "root")
            };

            foreach (var path in candidates)
            {
                if (Directory.Exists(path))
                {
                    return path;
                }
            }
        }

        return null;
    }

    public static List<string> GetSteamLibraryFolders(string steamPath)
    {
        var folders = new List<string> { steamPath };
        string vdfPath = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");

        if (File.Exists(vdfPath))
        {
            foreach (var line in File.ReadAllLines(vdfPath))
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("\"path\""))
                {
                    var parts = trimmed.Split('"');
                    if (parts.Length >= 4)
                    {
                        var path = parts[3].Replace("\\\\", "\\");
                        folders.Add(path);
                    }
                }
            }
        }
        return folders;
    }

    public static string? GetGameInstallDir(string libraryPath, int appId)
    {
        string acfPath = Path.Combine(libraryPath, "steamapps", $"appmanifest_{appId}.acf");
        if (!File.Exists(acfPath))
            return null;

        foreach (var line in File.ReadAllLines(acfPath))
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("\"installdir\""))
            {
                var parts = trimmed.Split('"');
                if (parts.Length >= 4)
                {
                    return parts[3];
                }
            }
        }
        return null;
    }

    public static string? FindGameExecutable(int appId, string executableRelativePath)
    {
        string? steamPath = GetSteamInstallPath();
        if (steamPath == null)
        {
            return null;
        }

        var libraries = GetSteamLibraryFolders(steamPath);
        foreach (var library in libraries)
        {
            string? installdir = GetGameInstallDir(library, appId);
            if (installdir != null)
            {
                string gameFolder = Path.Combine(library, "steamapps", "common", installdir);
                // The table below writes Windows separators; use this OS's so the path also works on Linux/macOS
                string exePath = Path.Combine(gameFolder, executableRelativePath.Replace('\\', Path.DirectorySeparatorChar));
                if (File.Exists(exePath))
                {
                    // Only return the directory
                    return Path.GetDirectoryName(exePath);
                }
            }
        }

        return null;
    }

    /// <summary>
    /// A game's data directory (where its executable is) if Steam has it installed, else null. The one table of Steam
    /// app IDs, for the project creator and editors that read a vanilla game (the Animation Editor's Retarget source).
    /// </summary>
    public static string? FindGameDataPath(ProjectType type) => type switch
    {
        ProjectType.DS1 => FindGameExecutable(211420, "DATA\\DARKSOULS.exe"),
        ProjectType.DS1R => FindGameExecutable(570940, "DarkSoulsRemastered.exe"),
        ProjectType.DS2 => FindGameExecutable(236430, "Game\\DarkSoulsII.exe"),
        ProjectType.DS2S => FindGameExecutable(335300, "Game\\DarkSoulsII.exe"),
        ProjectType.DS3 => FindGameExecutable(374320, "Game\\DarkSoulsIII.exe"),
        ProjectType.SDT => FindGameExecutable(814380, "sekiro.exe"),
        ProjectType.ER => FindGameExecutable(1245620, "Game\\eldenring.exe"),
        ProjectType.AC6 => FindGameExecutable(1888160, "Game\\armoredcore6.exe"),
        ProjectType.NR => FindGameExecutable(2622380, "Game\\nightreign.exe"),
        _ => null
    };
}