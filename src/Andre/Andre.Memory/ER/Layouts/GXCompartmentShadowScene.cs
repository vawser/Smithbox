using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXCompartmentShadowScene. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXCompartmentShadowScene", Vtable = 0x303CAB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x22F0)]
public unsafe struct GXCompartmentShadowScene
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public GXShadowMap GXShadowMap;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x590)]
    public Vector4 Unk_590;

    [FieldOffset(0x5A0)]
    public Vector4 Unk_5A0;

    [FieldOffset(0x5B0)]
    public GXViewVolume GXViewVolume;

    [FieldOffset(0x8F4)]
    public float Unk_8F4;

    [FieldOffset(0x8FC)]
    public uint Unk_8FC;

    [FieldOffset(0x900)]
    public float Unk_900;

    [FieldOffset(0xA30)]
    public float Unk_A30;

    [FieldOffset(0xA34)]
    public float Unk_A34;

    [FieldOffset(0xA38)]
    public float Unk_A38;

    [FieldOffset(0xA3C)]
    public float Unk_A3C;

    [FieldOffset(0xA40)]
    public float Unk_A40;

    [FieldOffset(0xA44)]
    public float Unk_A44;

    [FieldOffset(0xA48)]
    public ulong Unk_A48;

    [FieldOffset(0xA50)]
    public float Unk_A50;

    [FieldOffset(0xA60)]
    public Vector4 Unk_A60;

    [FieldOffset(0xA70)]
    public Vector4 Unk_A70;

    [FieldOffset(0xA80)]
    public Vector4 Unk_A80;

    [FieldOffset(0xA90)]
    public Vector4 Unk_A90;

    [FieldOffset(0xAA0)]
    public Vector4 Unk_AA0;

    [FieldOffset(0xAB0)]
    public Vector4 Unk_AB0;

    [FieldOffset(0xAC0)]
    public Vector4 Unk_AC0;

    [FieldOffset(0xAD0)]
    public Vector4 Unk_AD0;

    [FieldOffset(0xAE0)]
    public Vector4 Unk_AE0;

    [FieldOffset(0xAF0)]
    public Vector4 Unk_AF0;

    [FieldOffset(0xC40)]
    public float Unk_C40;

    [FieldOffset(0xC44)]
    public float Unk_C44;

    [FieldOffset(0xC48)]
    public float Unk_C48;

    [FieldOffset(0xC4C)]
    public float Unk_C4C;

    [FieldOffset(0xC80)]
    public ulong Unk_C80;

    [FieldOffset(0xCB0)]
    public byte Unk_CB0;

    [FieldOffset(0xCC0)]
    public Vector4 Unk_CC0;

    [FieldOffset(0xCD0)]
    public Vector4 Unk_CD0;

    [FieldOffset(0xCE0)]
    public Vector4 Unk_CE0;

    [FieldOffset(0xCF0)]
    public Vector4 Unk_CF0;

    [FieldOffset(0xD00)]
    public Vector4 Unk_D00;

    [FieldOffset(0xD10)]
    public Vector4 Unk_D10;

    [FieldOffset(0xD20)]
    public Vector4 Unk_D20;

    [FieldOffset(0xD30)]
    public Vector4 Unk_D30;

    [FieldOffset(0x11E4)]
    public uint Unk_11E4;

    [FieldOffset(0x11F0)]
    public ulong Unk_11F0;

    [FieldOffset(0x11F8)]
    public ulong Unk_11F8;

    [FieldOffset(0x22E0)]
    public ulong Unk_22E0;

    [FieldOffset(0x22E8)]
    public ulong Unk_22E8;
}
