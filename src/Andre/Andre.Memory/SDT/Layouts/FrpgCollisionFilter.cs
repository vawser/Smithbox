using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgCollisionFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::FrpgCollisionFilter", Vtable = 0x2A03800)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct FrpgCollisionFilter
{
    [FieldOffset(0x0)]
    public hknpCollisionFilter Base;
}
