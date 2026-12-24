using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXScreenSpaceShadowImpl</summary>
[GameClass("GXSR::GXScreenSpaceShadowImpl", Vtable = 0x304C3E8, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct GXScreenSpaceShadowImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXSR::GXFlverShaderReloadListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXFlverShaderReloadListener;

    [FieldOffset(0x30)]
    [Source("1BE2480 loads \"GXScreenSpaceShadow\"")]
    public nint VertexShader;

    [FieldOffset(0x38)]
    [Source("1BE2480 loads \"GXScreenSpaceShadow_PCF4\"")]
    public nint Pcf4PixelShader;

    [FieldOffset(0x40)]
    [Source("1BE2480 loads \"GXScreenSpaceShadow_PCF9\"")]
    public nint Pcf9PixelShader;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    [Source("1BE2480 loads \"GXScreenSpaceShadow_Blur\"")]
    public nint BlurPixelShader;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xC0)]
    public byte Unk_C0;

    [FieldOffset(0xD0)]
    public Vector4 Unk_D0;

    [FieldOffset(0xE0)]
    public Vector4 Unk_E0;

    [FieldOffset(0xF0)]
    public Vector4 Unk_F0;

    [FieldOffset(0x100)]
    public Vector4 Unk_100;

    [FieldOffset(0x110)]
    public Vector4 Unk_110;

    [FieldOffset(0x120)]
    public Vector4 Unk_120;

    [FieldOffset(0x130)]
    public Vector4 Unk_130;

    [FieldOffset(0x140)]
    public Vector4 Unk_140;

    [FieldOffset(0x150)]
    public byte Unk_150;

    [FieldOffset(0x154)]
    public float Unk_154;

    [FieldOffset(0x164)]
    public uint Unk_164;

    [FieldOffset(0x174)]
    public uint Unk_174;
}
