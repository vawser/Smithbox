using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRandXorshift</summary>
[GameClass("NS_SPRJ::SprjRandXorshift", Vtable = 0x29CA2C8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjRandXorshift
{
    [FieldOffset(0x0)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Base;
}
