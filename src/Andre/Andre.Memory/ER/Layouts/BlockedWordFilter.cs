using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWordCheckerImpl points to at 0x8. It has no vtable, so the game doesn't tell its name. Word filter that finds blocked words in a text</summary>
[GameClass("CS::CSWordCheckerImpl+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC1)]
public unsafe struct BlockedWordFilter
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xC0)]
    public byte Unk_C0;
}
