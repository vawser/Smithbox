using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRandXorshift</summary>
[GameClass("CS::CSRandXorshift", Vtable = 0x371F880, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSRandXorshift
{
    [FieldOffset(0x0)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Base;
}
