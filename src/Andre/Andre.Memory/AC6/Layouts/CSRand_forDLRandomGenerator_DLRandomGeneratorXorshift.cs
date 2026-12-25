using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRand_forDLRandomGenerator&lt;DLUTD::DLRandomGeneratorXorshift&gt;. Its size isn't known: the struct ends at the last field found. Small random number generator (xorshift)</summary>
[GameClass("CS::CSRand_forDLRandomGenerator<DLUTD::DLRandomGeneratorXorshift>", Vtable = 0x371F868)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>State of the generator</summary>
    [FieldOffset(0x8)]
    [Source("the four words are shifted along and mixed for every number; seen in 26B4B0 and 293D28")]
    public fixed uint State[4];
}
