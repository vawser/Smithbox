using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Andre.Memory;

/// <summary>
/// The memory of the process this code runs in, for mods that are loaded into the game. Reads and writes are checked by the
/// system, so a bad address fails instead of crashing the game; dereference the pointers directly where that isn't needed.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class LocalMemory : IMemory
{
    readonly nint process = Native.GetCurrentProcess();

    public nint ImageBase { get; } = NativeLibrary.GetMainProgramHandle();

    public bool TryRead(nint address, Span<byte> buffer) => Native.Read(process, address, buffer);
    public bool TryWrite(nint address, ReadOnlySpan<byte> data) => Native.Write(process, address, data);
}
