using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXLightViewVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXLightViewVolume", Vtable = 0x11E25F0)]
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
