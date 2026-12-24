using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSHkShapeRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSHkShapeRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29)]
public unsafe struct CSHkShapeRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public byte Unk_28;
}
