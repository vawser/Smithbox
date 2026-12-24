using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLAllocator</summary>
[GameClass("DLKR::DLAllocator", Vtable = 0x29D7400, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLAllocator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLNonCopyable;
}
