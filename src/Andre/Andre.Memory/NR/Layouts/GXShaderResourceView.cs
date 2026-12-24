using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXShaderResourceView. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXShaderResourceView", Vtable = 0x2C94B88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXShaderResourceView
{
    [FieldOffset(0x0)]
    public GXAtomicReferenceCountObject Base;
}
