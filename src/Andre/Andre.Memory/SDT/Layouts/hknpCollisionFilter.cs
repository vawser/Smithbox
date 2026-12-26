using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>hknpCollisionFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hknpCollisionFilter", Vtable = 0x2A037B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct hknpCollisionFilter
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
