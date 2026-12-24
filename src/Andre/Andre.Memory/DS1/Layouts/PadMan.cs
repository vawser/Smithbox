using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::PadMan</summary>
[GameClass("NS_FRPG::PadMan", Vtable = 0xD6BC38, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct PadMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x18)]
    public uint PadProfAddress;
    public readonly PadProf* PadProf => (PadProf*)PadProfAddress;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x31)]
    public byte Unk_31;

    [FieldOffset(0x32)]
    public byte Unk_32;

    [FieldOffset(0x33)]
    public byte Unk_33;

    [FieldOffset(0x34)]
    public float Unk_34;

    [FieldOffset(0x38)]
    public byte Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public uint Unk_4C;
}
