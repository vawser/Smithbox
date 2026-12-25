using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRand_forDLRandomGenerator&lt;DLUTD::DLRandomGeneratorSFMT&gt;. Random number generator of the Mersenne Twister kind (SFMT)</summary>
[GameClass("CS::CSRand_forDLRandomGenerator<DLUTD::DLRandomGeneratorSFMT>", Vtable = 0x38B2380, Size = 0x9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F0)]
public unsafe struct CSRand_forDLRandomGenerator_DLRandomGeneratorSFMT
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The block of random numbers made ahead</summary>
    [FieldOffset(0x10)]
    [Source("refilled when StateIndex reaches 624; seen in B94F90 and B94FE0")]
    public fixed uint State[624];

    /// <summary>Position of the next number in the block, 0 to 624</summary>
    [FieldOffset(0x9D0)]
    [Source("next number to hand out; back to 0 after a refill; seen in B94F90 and B94FE0")]
    public uint StateIndex;

    /// <summary>The block read as 32-bit numbers</summary>
    [FieldOffset(0x9D8)]
    [Source("32-bit numbers are read from it by StateIndex; seen in B94F90")]
    public nint StateAsUint32;

    /// <summary>The block read as 64-bit numbers</summary>
    [FieldOffset(0x9E0)]
    [Source("64-bit numbers are read from it by half of StateIndex; seen in B94FE0")]
    public nint StateAsUint64;
}
