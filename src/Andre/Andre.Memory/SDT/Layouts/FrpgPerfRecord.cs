using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgPerfRecord</summary>
[GameClass("NS_SPRJ::FrpgPerfRecord", Vtable = 0x2A0A598, Size = 0x330)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x330)]
public unsafe struct FrpgPerfRecord
{
    [FieldOffset(0x0)]
    public FrpgPerf Base;
}
