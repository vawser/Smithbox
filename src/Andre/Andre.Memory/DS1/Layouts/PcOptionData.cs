using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::PcOptionData</summary>
[GameClass("NS_FRPG::PcOptionData", Vtable = 0xDD5118, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct PcOptionData
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public ushort Unk_18;

    [FieldOffset(0x1A)]
    public uint Unk_1A;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0xBC)]
    public byte Unk_BC;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    [FieldOffset(0xC4)]
    public uint Unk_C4;

    [FieldOffset(0xC8)]
    public uint Unk_C8;

    [FieldOffset(0xCC)]
    public uint Unk_CC;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xD4)]
    public uint Unk_D4;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    public byte Unk_E4;

    [FieldOffset(0xE5)]
    public byte Unk_E5;
}
