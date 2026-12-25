using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXShaderResourceView</summary>
[GameClass("GXBS::GXShaderResourceView", Vtable = 0x2C94B88, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXShaderResourceView
{
    [FieldOffset(0x0)]
    public GXAtomicReferenceCountObject Base;
}
