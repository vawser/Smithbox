using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgPerfGroup. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::FrpgPerfGroup", Vtable = 0x2A09EB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FrpgPerfGroup
{
    [FieldOffset(0x0)]
    public FrpgPerfRecord Base;
}
