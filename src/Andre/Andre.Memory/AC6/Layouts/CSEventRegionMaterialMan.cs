using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEventRegionMaterialMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSEventRegionMaterialMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEventRegionMaterialMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x21)]
    public byte Unk_21;

    [FieldOffset(0x24)]
    public uint Unk_24;
}
