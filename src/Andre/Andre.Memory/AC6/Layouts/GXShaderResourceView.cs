using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXShaderResourceView</summary>
[GameClass("GXBS::GXShaderResourceView", Vtable = 0x3A881C8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXShaderResourceView
{
    [FieldOffset(0x0)]
    public GXAtomicReferenceCountObject Base;
}
