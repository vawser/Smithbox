using System;
using System.Diagnostics;

namespace StudioCore.Platforms;

/// <summary>
/// The <see cref="IPlatform"/> for the operating system Smithbox is running on, chosen once at startup. A port adds
/// its implementation here (see PORTING.md).
/// </summary>
public static class PlatformServices
{
    public static IPlatform Current { get; } = Create();

    private static IPlatform Create()
    {
        if (OperatingSystem.IsWindows())
            return new WindowsPlatform();

        if (OperatingSystem.IsMacOS())
            return new UnixPlatform(isMac: true);

        return new UnixPlatform(isMac: false);
    }

    private static int _gameMemoryWarned;

    /// <summary>
    /// The running game processes with this name, for the tools that read or write game memory (reloaders, Game Link,
    /// item/SpEffect gib, Scaleform reloader). Every such tool finds its game through here: where the platform has no
    /// <see cref="PlatformFeatures.GameMemory"/>, it returns none (so the tools take their "game not running" path)
    /// and logs once why. A port that can reach games (e.g. under Proton) changes this and the Kernel32 calls.
    /// </summary>
    public static Process[] FindGameProcesses(string processName)
    {
        if (Current.Features.GameMemory)
            return Process.GetProcessesByName(processName);

        if (System.Threading.Interlocked.Exchange(ref _gameMemoryWarned, 1) == 0)
            Smithbox.LogWarning(typeof(PlatformServices), LOC.Get("PLATFORM_GameMemory_Unavailable", Current.Name));

        return Array.Empty<Process>();
    }
}
