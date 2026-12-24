using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSActionButtonRegionSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSActionButtonRegionSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11)]
public unsafe struct CSActionButtonRegionSystem
{
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public byte Unk_10;
}
