using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEmkEventIns</summary>
[GameClass("NS_SPRJ::SprjEmkEventIns", Vtable = 0x2768A18, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct SprjEmkEventIns
{
    [FieldOffset(0x0)]
    public SprjEventIns Base;

    [FieldOffset(0x71)]
    public byte Unk_71;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xD0)]
    public byte Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0x128)]
    public byte Unk_128;

    [FieldOffset(0x129)]
    public byte Unk_129;

    [FieldOffset(0x12A)]
    public byte Unk_12A;
}
