using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXLightViewVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXLightViewVolume", Vtable = 0x3D63BD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF4)]
public unsafe struct GXLightViewVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    [FieldOffset(0xD0)]
    public Vector4 Unk_D0;

    [FieldOffset(0xE0)]
    public Vector4 Unk_E0;

    [FieldOffset(0xF0)]
    public uint Unk_F0;
}
