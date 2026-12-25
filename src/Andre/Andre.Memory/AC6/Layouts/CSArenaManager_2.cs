using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSArenaManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSArenaManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F1)]
public unsafe struct CSArenaManager_2
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0xA)]
    public byte Unk_A;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x21)]
    public byte Unk_21;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x1F0)]
    public byte Unk_1F0;
}
