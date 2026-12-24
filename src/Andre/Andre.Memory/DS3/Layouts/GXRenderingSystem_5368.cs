using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What GXSR::GXRenderingSystem points to at 0x5368. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+5368")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1EC)]
public unsafe struct GXRenderingSystem_5368
{
    [FieldOffset(0xC)]
    public float Unk_C;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public byte Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public GXRenderingSystem_5368* Unk_30;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x50)]
    public float Unk_50;

    [FieldOffset(0x68)]
    public float Unk_68;

    [FieldOffset(0x80)]
    public float Unk_80;

    [FieldOffset(0x98)]
    public float Unk_98;

    [FieldOffset(0xB0)]
    public float Unk_B0;

    [FieldOffset(0xC8)]
    public float Unk_C8;

    [FieldOffset(0xE0)]
    public float Unk_E0;

    [FieldOffset(0xF8)]
    public float Unk_F8;

    [FieldOffset(0x128)]
    public float Unk_128;

    [FieldOffset(0x140)]
    public float Unk_140;

    [FieldOffset(0x158)]
    public float Unk_158;

    [FieldOffset(0x170)]
    public float Unk_170;

    [FieldOffset(0x188)]
    public float Unk_188;

    [FieldOffset(0x1A0)]
    public float Unk_1A0;

    [FieldOffset(0x1B8)]
    public float Unk_1B8;

    [FieldOffset(0x1D0)]
    public float Unk_1D0;

    [FieldOffset(0x1E8)]
    public float Unk_1E8;
}
