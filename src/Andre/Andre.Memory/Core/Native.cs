using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Andre.Memory;

[SupportedOSPlatform("windows")]
static unsafe partial class Native
{
    /// <summary>PROCESS_VM_OPERATION | PROCESS_VM_READ | PROCESS_VM_WRITE | PROCESS_QUERY_LIMITED_INFORMATION</summary>
    public const uint ReadWrite = 0x8 | 0x10 | 0x20 | 0x1000;

    /// <summary>PROCESS_VM_READ | PROCESS_QUERY_LIMITED_INFORMATION</summary>
    public const uint ReadOnly = 0x10 | 0x1000;

    [LibraryImport("kernel32.dll", SetLastError = true)]
    public static partial nint OpenProcess(uint access, [MarshalAs(UnmanagedType.Bool)] bool inherit, int id);

    [LibraryImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool CloseHandle(nint handle);

    [LibraryImport("kernel32.dll")]
    public static partial nint GetCurrentProcess();

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ReadProcessMemory(nint process, nint address, byte* buffer, nuint size, out nuint read);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool WriteProcessMemory(nint process, nint address, byte* buffer, nuint size, out nuint written);

    public static bool Read(nint process, nint address, Span<byte> buffer)
    {
        fixed (byte* p = buffer) return ReadProcessMemory(process, address, p, (nuint)buffer.Length, out var n) && n == (nuint)buffer.Length;
    }

    public static bool Write(nint process, nint address, ReadOnlySpan<byte> data)
    {
        fixed (byte* p = data) return WriteProcessMemory(process, address, p, (nuint)data.Length, out var n) && n == (nuint)data.Length;
    }
}
