using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSeaWaveRenderer</summary>
[GameClass("GXSR::GXSeaWaveRenderer", Vtable = 0x324DD80, Size = 0xC590)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC590)]
public unsafe struct GXSeaWaveRenderer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public GXFftDisplacementTexture GXFftDisplacementTexture;

    [FieldOffset(0xC148)]
    public ulong Unk_C148;

    [FieldOffset(0xC150)]
    public ulong Unk_C150;

    [FieldOffset(0xC160)]
    public ulong Unk_C160;

    [FieldOffset(0xC168)]
    public ulong Unk_C168;

    [FieldOffset(0xC170)]
    public ulong Unk_C170;

    [FieldOffset(0xC530)]
    public ulong Unk_C530;

    [FieldOffset(0xC544)]
    public ulong Unk_C544;

    [FieldOffset(0xC550)]
    public byte Unk_C550;

    [FieldOffset(0xC558)]
    public ulong Unk_C558;
}
