using System;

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
}
