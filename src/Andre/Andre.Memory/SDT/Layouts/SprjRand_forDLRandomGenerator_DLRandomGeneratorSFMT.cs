using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRand_forDLRandomGenerator&lt;DLUTD::DLRandomGeneratorSFMT&gt;. Random number generator of the Mersenne Twister kind (SFMT)</summary>
[GameClass("NS_SPRJ::SprjRand_forDLRandomGenerator<DLUTD::DLRandomGeneratorSFMT>", Vtable = 0x29B38D0, Size = 0x9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F0)]
public unsafe struct SprjRand_forDLRandomGenerator_DLRandomGeneratorSFMT
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The block of random numbers made ahead</summary>
    [FieldOffset(0x10)]
    [Source("77C740 has it refilled when StateIndex reaches 270h")]
    public fixed uint State[624];

    /// <summary>Position of the next number in the block, 0 to 624</summary>
    [FieldOffset(0x9D0)]
    [Source("77C740 compares it with 270h, clears it after a refill and counts it up")]
    public uint StateIndex;

    /// <summary>The block read as 32-bit numbers</summary>
    [FieldOffset(0x9D8)]
    [Source("77C740 indexes it with StateIndex")]
    public nint StateAsUint32;

    /// <summary>The block read as 64-bit numbers</summary>
    [FieldOffset(0x9E0)]
    [Source("77C790 reads the 64-bit numbers from it")]
    public nint StateAsUint64;
}
