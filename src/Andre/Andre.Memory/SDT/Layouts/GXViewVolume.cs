using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXViewVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXViewVolume", Vtable = 0x3242C60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x240)]
public unsafe struct GXViewVolume
{
    [FieldOffset(0x0)]
    public GXTestVolume Base;

    [FieldOffset(0x220)]
    public Vector4 Unk_220;

    [FieldOffset(0x230)]
    public Vector4 Unk_230;
}
