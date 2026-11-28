using System.Collections.Generic;

namespace StudioCore.Platforms;

/// <summary>
/// What Smithbox needs from the operating system, in one place. Windows is the supported platform; Linux and macOS
/// have working defaults where the .NET runtime covers it, and report the rest as unavailable through
/// <see cref="Features"/>. A Linux or macOS port fills in this interface (see PORTING.md) instead of editing call
/// sites across the editors. Get the current one with <see cref="PlatformServices.Current"/>.
/// </summary>
public interface IPlatform
{
    /// <summary>Display name, for logs: "Windows", "Linux", "macOS"</summary>
    string Name { get; }

    /// <summary>Which optional features work here; the UI hides or explains the ones that don't</summary>
    PlatformFeatures Features { get; }

    /// <summary>
    /// The Oodle library file names, as the games ship them for this OS. Oodle is proprietary and never bundled:
    /// OodleSetup copies these from the game folder, and the SoulsFormats Oodle bindings load them by these names.
    /// </summary>
    IReadOnlyList<string> OodleLibraryNames { get; }

    /// <summary>File name of the vgmstream command-line decoder in the vgmstream folder (Sound Editor)</summary>
    string SoundDecoderExecutable { get; }

    /// <summary>Opens a folder in the system file manager</summary>
    void OpenFolder(string folder);

    /// <summary>Opens the file manager with a file selected (or its folder, where selecting isn't supported)</summary>
    void RevealFile(string file);

    /// <summary>Opens a web address in the default browser</summary>
    void OpenUrl(string url);
}

/// <summary>Optional features that depend on the operating system</summary>
/// <param name="GameMemory">
/// Reading and writing a running game's memory (param, character, text and material reloaders, Game Link, Scaleform
/// reloader). Uses Windows process APIs.
/// </param>
/// <param name="GpuTextureEncoding">BC6H/BC7 texture compression on the GPU (Direct3D 11); the CPU path is used otherwise</param>
/// <param name="NativeBhdDecrypt">Fast native BHD header decryption (Rust library); the managed decryptor is used otherwise</param>
public sealed record PlatformFeatures(bool GameMemory, bool GpuTextureEncoding, bool NativeBhdDecrypt);
