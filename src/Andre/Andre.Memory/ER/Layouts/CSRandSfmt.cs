using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRandSfmt</summary>
[GameClass("CS::CSRandSfmt", Vtable = 0x2A841A8, Size = 0x9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F0)]
public unsafe struct CSRandSfmt
{
    [FieldOffset(0x0)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorSFMT Base;
}
