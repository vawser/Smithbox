using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRand_forDLRandomGenerator&lt;DLUTD::DLRandomGeneratorXorshift&gt;. Small random number generator (xorshift)</summary>
[GameClass("CS::CSRand_forDLRandomGenerator<DLUTD::DLRandomGeneratorXorshift>", Vtable = 0x2BDA440, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>State of the generator</summary>
    [FieldOffset(0x8)]
    [Source("185B40 moves the four words along and mixes them for every number")]
    public fixed uint State[4];
}
