using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXAtomicReferenceCountObject</summary>
[GameClass("GXBS::GXAtomicReferenceCountObject", Vtable = 0x2C94B70, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXAtomicReferenceCountObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("214EAF0 adds one to it, 214EB90 takes one off; the object is deleted when the last one goes")]
    public int ReferenceCount;
}
