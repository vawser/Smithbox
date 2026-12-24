using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What MapItemMan points to at 0x20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("MapItemMan+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C8)]
public unsafe struct MapItemMan_20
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
    public uint Unk_20;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0xC9)]
    public byte Unk_C9;

    [FieldOffset(0x3C0)]
    public ulong Unk_3C0;
}
