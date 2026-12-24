using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgPerfRecord. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::FrpgPerfRecord", Vtable = 0x2A0A598)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FrpgPerfRecord
{
    [FieldOffset(0x0)]
    public FrpgPerf Base;
}
