using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRand_forDLRandomGenerator&lt;DLUTD::DLRandomGeneratorXorshift&gt;. Small random number generator (xorshift)</summary>
[GameClass("NS_SPRJ::SprjRand_forDLRandomGenerator<DLUTD::DLRandomGeneratorXorshift>", Vtable = 0x29CA2A8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>State of the generator</summary>
    [FieldOffset(0x8)]
    [Source("7BA1D0 shifts the four words along and mixes them for every number")]
    public fixed uint State[4];
}
