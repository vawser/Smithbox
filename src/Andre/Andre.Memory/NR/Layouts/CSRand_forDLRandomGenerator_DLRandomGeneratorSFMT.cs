using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRand_forDLRandomGenerator&lt;DLUTD::DLRandomGeneratorSFMT&gt;. Random number generator of the Mersenne Twister kind (SFMT)</summary>
[GameClass("CS::CSRand_forDLRandomGenerator<DLUTD::DLRandomGeneratorSFMT>", Vtable = 0x2C31EE8, Size = 0x9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F0)]
public unsafe struct CSRand_forDLRandomGenerator_DLRandomGeneratorSFMT
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The block of random numbers made ahead</summary>
    [FieldOffset(0x10)]
    [Source("690710 has 699A70 fill it again once StateIndex reaches 624")]
    public fixed uint State[624];

    /// <summary>Position of the next number in the block, 0 to 624</summary>
    [FieldOffset(0x9D0)]
    [Source("690710 hands out the number at it and raises it; back to 0 after a refill")]
    public uint StateIndex;

    /// <summary>The block read as 32-bit numbers</summary>
    [FieldOffset(0x9D8)]
    [Source("690710 reads the number from it by StateIndex, 4 bytes each")]
    public nint StateAsUint32;
}
