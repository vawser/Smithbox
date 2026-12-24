using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>MenuGaitemPropertyStatistics. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("MenuGaitemPropertyStatistics")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct MenuGaitemPropertyStatistics
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
