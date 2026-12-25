using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLPlainSemaphore</summary>
[GameClass("DLKR::DLPlainSemaphore", Vtable = 0x30C0F88, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLPlainSemaphore
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of an import; passed as rcx to an import; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as rdx to an import; set through 1F36680 to argument r9, by 26F68F0; set through 1F36680 to argument r9, by 1FCA6E0.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Not named yet. Seen: passed as r8 to an import; set through 1F36680 to argument r9, by 26F68F0; set through 1F36680 to argument r9, by 1FCA6E0.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;
}
