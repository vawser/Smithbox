using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXAtomicReferenceCountObject</summary>
[GameClass("GXBS::GXAtomicReferenceCountObject", Vtable = 0x3A881B8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXAtomicReferenceCountObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of places that still use the object.</summary>
    [FieldOffset(0x8)]
    [Source("41CA30 and CD9B10 add 1 to it with 2923570, a locked add; 1352750 takes 1 off with 29235B0 and deletes the object when that was the last")]
    public int ReferenceCount;
}
