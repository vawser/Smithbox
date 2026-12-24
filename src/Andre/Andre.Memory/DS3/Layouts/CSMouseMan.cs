using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>CSMouseMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSMouseMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A)]
public unsafe struct CSMouseMan
{
    [FieldOffset(0x0)]
    public byte Unk_0;

    [FieldOffset(0x2)]
    public byte Unk_2;

    [FieldOffset(0x3)]
    public byte Unk_3;

    [FieldOffset(0x4)]
    public float Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public float Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x19)]
    public byte Unk_19;
}
