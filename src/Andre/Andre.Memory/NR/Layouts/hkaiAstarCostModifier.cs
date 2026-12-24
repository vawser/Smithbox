using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hkaiAstarCostModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkaiAstarCostModifier", Vtable = 0x2C997D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct hkaiAstarCostModifier
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
