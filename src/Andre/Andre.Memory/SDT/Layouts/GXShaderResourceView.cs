using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXShaderResourceView. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXShaderResourceView", Vtable = 0x2B5C590)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GXShaderResourceView
{
    [FieldOffset(0x0)]
    public GXNonAtomicReferenceCountObject Base;
}
