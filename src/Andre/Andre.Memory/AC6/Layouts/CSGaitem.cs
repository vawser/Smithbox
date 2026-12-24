using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSGaitem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSGaitem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14032)]
public unsafe struct CSGaitem
{
    [FieldOffset(0x0)]
    public byte Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x14008)]
    public int Unk_14008;

    [FieldOffset(0x1400C)]
    public uint Unk_1400C;

    [FieldOffset(0x14028)]
    public ulong Unk_14028;

    [FieldOffset(0x14030)]
    public byte Unk_14030;

    [FieldOffset(0x14031)]
    public byte Unk_14031;
}
