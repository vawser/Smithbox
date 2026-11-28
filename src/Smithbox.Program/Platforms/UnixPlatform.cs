using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace StudioCore.Platforms;

/// <summary>
/// Linux and macOS. Not supported or tested by the main project: this is the starting point for a port (PORTING.md).
/// The file manager and browser work through the standard desktop commands (xdg-open, open); the Windows-only
/// features report as unavailable.
/// </summary>
public class UnixPlatform : IPlatform
{
    private readonly bool _isMac;

    public UnixPlatform(bool isMac)
    {
        _isMac = isMac;

        OodleLibraryNames = isMac
            ? new[] { "liboo2coremac64.2.6.dylib", "liboo2coremac64.2.8.dylib", "liboo2coremac64.2.9.dylib" }
            : new[] { "liboo2corelinux64.so.6", "liboo2corelinux64.so.8", "liboo2corelinux64.so.9" };
    }

    public virtual string Name => _isMac ? "macOS" : "Linux";

    public virtual PlatformFeatures Features { get; } = new(GameMemory: false, GpuTextureEncoding: false, NativeBhdDecrypt: false);

    public IReadOnlyList<string> OodleLibraryNames { get; }

    public virtual string SoundDecoderExecutable => "vgmstream-cli";

    /// <summary>xdg-open on Linux, open on macOS</summary>
    private string OpenCommand => _isMac ? "open" : "xdg-open";

    public virtual void OpenFolder(string folder)
    {
        if (PlatformProcess.TryFullPath(folder, out var full))
            Run(OpenCommand, full);
    }

    public virtual void RevealFile(string file)
    {
        if (!PlatformProcess.TryFullPath(file, out var full))
            return;

        // macOS selects the file in Finder; xdg-open has no "select", so Linux opens the containing folder
        if (_isMac)
            Run("open", "-R", full);
        else
            Run(OpenCommand, Path.GetDirectoryName(full) ?? full);
    }

    public virtual void OpenUrl(string url) => Run(OpenCommand, url);

    // ArgumentList quotes each argument itself, so paths with spaces need no escaping
    private static void Run(string command, params string[] arguments)
    {
        var info = new ProcessStartInfo(command) { UseShellExecute = false };
        foreach (var argument in arguments)
            info.ArgumentList.Add(argument);

        PlatformProcess.Run(info, arguments[^1]);
    }
}
