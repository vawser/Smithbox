using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgMouseManImp</summary>
[GameClass("NS_FRPG::FrpgMouseManImp", Vtable = 0xD6C91C, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FrpgMouseMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0xA)]
    public byte Unk_A;

    [FieldOffset(0xC)]
    public float Unk_C;

    [FieldOffset(0x20)]
    public int Unk_20;

    [FieldOffset(0x24)]
    public int Unk_24;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x38)]
    public byte Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;
}
