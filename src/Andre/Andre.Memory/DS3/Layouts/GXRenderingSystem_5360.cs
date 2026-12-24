using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What GXSR::GXRenderingSystem points to at 0x5360. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+5360")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct GXRenderingSystem_5360
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x9)]
    public uint Unk_9;

    [FieldOffset(0xD)]
    public ushort Unk_D;

    [FieldOffset(0xF)]
    public byte Unk_F;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public float Unk_48;

    [FieldOffset(0x4C)]
    public float Unk_4C;

    [FieldOffset(0x50)]
    public float Unk_50;

    [FieldOffset(0x54)]
    public float Unk_54;

    [FieldOffset(0x58)]
    public float Unk_58;

    [FieldOffset(0x5C)]
    public float Unk_5C;

    [FieldOffset(0x60)]
    public float Unk_60;

    [FieldOffset(0x64)]
    public float Unk_64;

    [FieldOffset(0x68)]
    public byte Unk_68;

    [FieldOffset(0x6C)]
    public byte Unk_6C;

    [FieldOffset(0x6D)]
    public byte Unk_6D;

    [FieldOffset(0x6E)]
    public byte Unk_6E;

    [FieldOffset(0x74)]
    public byte Unk_74;

    [FieldOffset(0x75)]
    public byte Unk_75;

    [FieldOffset(0x76)]
    public byte Unk_76;

    [FieldOffset(0x77)]
    public byte Unk_77;
}
