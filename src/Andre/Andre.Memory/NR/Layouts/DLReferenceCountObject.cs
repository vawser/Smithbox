using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLUT::DLReferenceCountObject. Base of objects that are freed when nothing refers to them any more</summary>
[GameClass("DLUT::DLReferenceCountObject", Vtable = 0x2BDAF00, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLReferenceCountObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of references to the object; it is freed when the last one goes</summary>
    [FieldOffset(0x8)]
    [Source("FixOrderJobSequence 80E270 lowers it and frees the object at 1; assertion Invalid Unref() call, m_nRefCount is 0 or less")]
    public int RefCount;
}
