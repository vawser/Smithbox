using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4DeleyDeleteManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4DeleyDeleteManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C8)]
public unsafe struct FD4DeleyDeleteManager
{
    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLAllocator;

    [FieldOffset(0x478)]
    public DLNonCopyable DLNonCopyable;

    [FieldOffset(0x4C0)]
    public ulong Unk_4C0;
}
