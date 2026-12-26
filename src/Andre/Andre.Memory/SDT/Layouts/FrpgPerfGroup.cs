using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgPerfGroup</summary>
[GameClass("NS_SPRJ::FrpgPerfGroup", Vtable = 0x2A09EB8, Size = 0x9C38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9C38)]
public unsafe struct FrpgPerfGroup
{
    [FieldOffset(0x0)]
    public FrpgPerfRecord Base;
}
