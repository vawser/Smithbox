using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRand_forDLRandomGenerator&lt;DLUTD::DLRandomGeneratorXorshift&gt;. Small random number generator (xorshift)</summary>
[GameClass("CS::CSRand_forDLRandomGenerator<DLUTD::DLRandomGeneratorXorshift>", Vtable = 0x29CFE40, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>State of the generator</summary>
    [FieldOffset(0x8)]
    [Source("the four words are shifted along and mixed for every number")]
    public fixed uint State[4];
}
