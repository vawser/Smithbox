using System;
using System.Diagnostics;

namespace StudioCore.Platforms;

/// <summary>Starts the helper programs the platforms use (file manager, browser), logging instead of throwing</summary>
internal static class PlatformProcess
{
    /// <summary>The absolute path, or false (logged) for an empty or invalid one, e.g. an export folder never set</summary>
    public static bool TryFullPath(string path, out string full)
    {
        full = null;

        try
        {
            if (!string.IsNullOrWhiteSpace(path))
                full = Path.GetFullPath(path);
        }
        catch (Exception)
        {
            // Invalid characters or format: reported below
        }

        if (full == null)
            Smithbox.LogError(typeof(PlatformProcess), LOC.Get("PLATFORM_Open_Failed", path ?? ""));

        return full != null;
    }

    public static void Run(string fileName, string arguments, string target) =>
        Run(new ProcessStartInfo(fileName, arguments), target);

    public static void Run(ProcessStartInfo info, string target)
    {
        try
        {
            Process.Start(info)?.Dispose();
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(PlatformProcess), LOC.Get("PLATFORM_Open_Failed", target), e);
        }
    }
}
