using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRandSfmt. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRandSfmt", Vtable = 0x2C31F08)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F0)]
public unsafe struct CSRandSfmt
{
    [FieldOffset(0x0)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorSFMT Base;
}
