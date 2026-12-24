using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hkaiAstarEdgeFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkaiAstarEdgeFilter", Vtable = 0x2C99850)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct hkaiAstarEdgeFilter
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
