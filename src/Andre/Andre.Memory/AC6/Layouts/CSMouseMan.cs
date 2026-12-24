using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSMouseMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSMouseMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x26)]
public unsafe struct CSMouseMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xA)]
    public byte Unk_A;

    [FieldOffset(0xB)]
    public byte Unk_B;

    [FieldOffset(0xC)]
    public float Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public byte Unk_14;

    [FieldOffset(0x18)]
    public float Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public byte Unk_24;

    [FieldOffset(0x25)]
    public byte Unk_25;
}
