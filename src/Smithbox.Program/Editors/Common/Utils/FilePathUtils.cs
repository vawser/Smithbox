using System;
using System.IO;

namespace StudioCore.Editors.Common;

public static class FilePathUtils
{
    /// <summary>
    /// Checks if the filename is valid for Windows and doesn't contain non-ASCII characters.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static bool IsValidFileName(string input)
    {
        if (string.IsNullOrEmpty(input))
            return false;

        // Forbidden characters in Windows filenames
        char[] invalidChars = Path.GetInvalidFileNameChars();

        foreach (char c in input)
        {
            if (c > 0x7F)
                return false; // non-ASCII character

            if (Array.IndexOf(invalidChars, c) >= 0)
                return false; // invalid file character
        }

        return true;
    }


    private static readonly string[] ReservedDeviceNames =
    [
        "CON", "PRN", "AUX", "NUL",
        "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
    ];

    /// <summary>
    /// Whether a name typed by the user can be used as a file name inside a folder: not empty, no character Windows
    /// forbids (which includes \ and /, so it can't reach another folder), not "." or "..", not a device name such as
    /// CON, and not ending in a space or dot. Unlike <see cref="IsValidFileName"/>, non-ASCII letters are allowed.
    /// </summary>
    public static bool IsSafeFileName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            return false;

        // Also forbidden on Windows, but not in GetInvalidFileNameChars on other platforms
        if (name.IndexOfAny(['\\', '/', ':', '*', '?', '"', '<', '>', '|']) >= 0)
            return false;

        if (name is "." or ".." || name.EndsWith(' ') || name.EndsWith('.'))
            return false;

        var stem = name.Split('.')[0];

        return Array.FindIndex(ReservedDeviceNames, d => d.Equals(stem, StringComparison.OrdinalIgnoreCase)) < 0;
    }

    public static string GetPureFilename(string path)
    {
        if(path.Contains(".dcx"))
        {
            return Path.GetFileNameWithoutExtension(Path.GetFileNameWithoutExtension(path));
        }
        else
        {
            return Path.GetFileNameWithoutExtension(path);
        }
    }
}
