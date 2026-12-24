using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEventRegionMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSEventRegionMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEventRegionMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
