using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLKR::DLPlainSemaphore</summary>
[GameClass("DLKR::DLPlainSemaphore", Vtable = 0x40511F0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLPlainSemaphore
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of an import; passed as rcx to an import; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as rdx to an import; set through 29AAE60 to argument rdx, by 2A43BF0; set through 29AAE60 to argument r9, by 32D6160.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Not named yet. Seen: passed as r8 to an import; set through 29AAE60 to argument r9, by 32D6160; set through 29AAE60 to argument r9, by 2A418E0.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;
}
