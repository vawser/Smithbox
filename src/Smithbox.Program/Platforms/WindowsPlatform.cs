using System.Collections.Generic;
using System.Diagnostics;

namespace StudioCore.Platforms;

/// <summary>Windows, the supported platform: every feature is available</summary>
public sealed class WindowsPlatform : IPlatform
{
    public string Name => "Windows";

    public PlatformFeatures Features { get; } = new(GameMemory: true, GpuTextureEncoding: true, NativeBhdDecrypt: true);

    public IReadOnlyList<string> OodleLibraryNames { get; } = new[]
    {
        "oo2core_6_win64.dll", // Sekiro, Elden Ring
        "oo2core_8_win64.dll", // Armored Core VI
        "oo2core_9_win64.dll", // Nightreign
    };

    public string SoundDecoderExecutable => "vgmstream-cli.exe";

    public void OpenFolder(string folder)
    {
        if (PlatformProcess.TryFullPath(folder, out var full))
            PlatformProcess.Run("explorer.exe", $"\"{full}\"", full);
    }

    public void RevealFile(string file)
    {
        if (PlatformProcess.TryFullPath(file, out var full))
            PlatformProcess.Run("explorer.exe", $"/select,\"{full}\"", full);
    }

    public void OpenUrl(string url) =>
        PlatformProcess.Run(new ProcessStartInfo(url) { UseShellExecute = true }, url);
}
