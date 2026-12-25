using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSCollisionFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSCollisionFilter", Vtable = 0x2C9E818)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSCollisionFilter
{
    [FieldOffset(0x0)]
    public hknpCollisionFilter Base;
}
