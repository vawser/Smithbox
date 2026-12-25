using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hknpAllHitsCollector. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hknpAllHitsCollector", Vtable = 0x2C08D10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct hknpAllHitsCollector
{
    [FieldOffset(0x0)]
    public hknpCollisionQueryCollector Base;
}
