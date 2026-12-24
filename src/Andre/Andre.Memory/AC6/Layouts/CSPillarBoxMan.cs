using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPillarBoxMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSPillarBoxMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E)]
public unsafe struct CSPillarBoxMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public float Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public float Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public float Unk_24;

    [FieldOffset(0x2C)]
    public byte Unk_2C;

    [FieldOffset(0x2D)]
    public byte Unk_2D;
}
