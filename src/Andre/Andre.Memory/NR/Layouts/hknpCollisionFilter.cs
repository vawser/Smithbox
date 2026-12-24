using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hknpCollisionFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hknpCollisionFilter", Vtable = 0x2C9E7D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct hknpCollisionFilter
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
