using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRenderingSystem points to at 0x12620. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+12620")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct GXRenderingSystem_12620
{
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0xA)]
    public byte Unk_A;

    [FieldOffset(0xB)]
    public byte Unk_B;

    [FieldOffset(0xC)]
    public byte Unk_C;

    [FieldOffset(0xD)]
    public byte Unk_D;

    [FieldOffset(0xE)]
    public byte Unk_E;

    [FieldOffset(0xF)]
    public byte Unk_F;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public byte Unk_1C;

    [FieldOffset(0x1D)]
    public byte Unk_1D;

    [FieldOffset(0x1E)]
    public byte Unk_1E;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public float Unk_28;

    [FieldOffset(0x2C)]
    public byte Unk_2C;

    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public ulong Unk_4C;

    [FieldOffset(0x54)]
    public Vector4 Unk_54;

    [FieldOffset(0x64)]
    public Vector4 Unk_64;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x78)]
    public byte Unk_78;

    [FieldOffset(0x7C)]
    public byte Unk_7C;

    [FieldOffset(0x7D)]
    public byte Unk_7D;

    [FieldOffset(0x7E)]
    public byte Unk_7E;

    [FieldOffset(0x85)]
    public byte Unk_85;

    [FieldOffset(0x88)]
    public float Unk_88;

    [FieldOffset(0x8C)]
    public float Unk_8C;

    [FieldOffset(0x90)]
    public float Unk_90;

    [FieldOffset(0x94)]
    public float Unk_94;

    [FieldOffset(0x98)]
    public byte Unk_98;

    [FieldOffset(0x99)]
    public byte Unk_99;

    [FieldOffset(0x9A)]
    public byte Unk_9A;

    [FieldOffset(0x9B)]
    public byte Unk_9B;

    [FieldOffset(0x9C)]
    public byte Unk_9C;

    [FieldOffset(0x9D)]
    public byte Unk_9D;

    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xA4)]
    public float Unk_A4;

    [FieldOffset(0xA8)]
    public uint Unk_A8;

    [FieldOffset(0xAC)]
    public uint Unk_AC;
}
