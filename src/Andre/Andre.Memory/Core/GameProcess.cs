using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Andre.Memory;

/// <summary>A running game, read and written from outside.</summary>
[SupportedOSPlatform("windows")]
public sealed class GameProcess : IMemory, IDisposable
{
    readonly Process process;
    nint handle;

    /// <summary>The build the layouts describe</summary>
    public GameExecutable Executable { get; }

    /// <summary>The build that is running, or null when its file carries no version</summary>
    public Version? Version { get; }

    /// <summary>Whether the running build is the one the layouts were traced from. Don't trust offsets, and above all don't write, when it isn't.</summary>
    public bool IsKnownVersion => Version == Executable.Version;

    public nint ImageBase { get; }
    public bool HasExited => process.HasExited;

    GameProcess(GameExecutable executable, Process process, bool writable)
    {
        Executable = executable;
        this.process = process;
        var module = process.MainModule ?? throw new InvalidOperationException($"{executable.FileName} has no main module");
        ImageBase = module.BaseAddress;
        var file = module.FileVersionInfo;
        if (file.FileVersion != null) Version = new Version(file.FileMajorPart, file.FileMinorPart, file.FileBuildPart, file.FilePrivatePart);
        handle = Native.OpenProcess(writable ? Native.ReadWrite : Native.ReadOnly, false, process.Id);
        if (handle == 0) throw new Win32Exception(Marshal.GetLastPInvokeError(), $"Could not open {executable.FileName}");
    }

    /// <summary>Opens the game if it is running, or returns null.</summary>
    /// <param name="executable">Which game, such as <c>ER.EldenRing.Executable</c></param>
    /// <param name="writable">Ask for write access too. Only for offline play: writing to a game that is online can get an account banned.</param>
    public static GameProcess? Open(GameExecutable executable, bool writable = false)
    {
        if (nint.Size != 8) throw new PlatformNotSupportedException("The 64-bit layouts need a 64-bit process");
        var found = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(executable.FileName));
        foreach (var extra in found.Skip(1)) extra.Dispose();
        if (found.Length == 0) return null;
        try
        {
            return new GameProcess(executable, found[0], writable);
        }
        catch
        {
            found[0].Dispose();
            throw;
        }
    }

    public bool TryRead(nint address, Span<byte> buffer) => handle != 0 && Native.Read(handle, address, buffer);
    public bool TryWrite(nint address, ReadOnlySpan<byte> data) => handle != 0 && Native.Write(handle, address, data);

    public void Dispose()
    {
        if (handle != 0) Native.CloseHandle(handle);
        handle = 0;
        process.Dispose();
    }
}
