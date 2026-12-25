using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hknpAllHitsCollector. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hknpAllHitsCollector", Vtable = 0x2A3BFC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct hknpAllHitsCollector
{
    [FieldOffset(0x0)]
    public hknpCollisionQueryCollector Base;
}
