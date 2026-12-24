using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXViewVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXViewVolume", Vtable = 0x3D42D58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x240)]
public unsafe struct GXViewVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x160)]
    public Vector4 Unk_160;

    [FieldOffset(0x220)]
    public Vector4 Unk_220;

    [FieldOffset(0x230)]
    public Vector4 Unk_230;
}
