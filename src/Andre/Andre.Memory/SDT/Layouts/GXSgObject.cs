using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgObject</summary>
[GameClass("GXSG::GXSgObject", Vtable = 0x32493D0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXSgObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of holders of this object.</summary>
    [FieldOffset(0x8)]
    [Source("378F10 raises it when it keeps the object; 379670 lowers it and destroys the object at 0")]
    public int ReferenceCount;
}
