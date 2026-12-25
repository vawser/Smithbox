using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRandSfmt</summary>
[GameClass("CS::CSRandSfmt", Vtable = 0x2C31F08, Size = 0x9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F0)]
public unsafe struct CSRandSfmt
{
    [FieldOffset(0x0)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorSFMT Base;
}
