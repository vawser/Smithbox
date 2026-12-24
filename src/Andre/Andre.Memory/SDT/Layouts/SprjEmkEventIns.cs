using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEmkEventIns</summary>
[GameClass("NS_SPRJ::SprjEmkEventIns", Vtable = 0x296E0A0, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct SprjEmkEventIns
{
    [FieldOffset(0x0)]
    public SprjEventIns Base;

    [FieldOffset(0x60)]
    public uint Unk_60;

    [FieldOffset(0x68)]
    public SprjEmkEventIns* Unk_68;

    [FieldOffset(0x70)]
    public byte Unk_70;

    [FieldOffset(0x71)]
    public byte Unk_71;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xD0)]
    public byte Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0x120)]
    public byte Unk_120;

    [FieldOffset(0x121)]
    public byte Unk_121;

    [FieldOffset(0x122)]
    public byte Unk_122;
}
