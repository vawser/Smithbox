using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRandSfmt</summary>
[GameClass("NS_SPRJ::SprjRandSfmt", Vtable = 0x29B38F0, Size = 0x9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F0)]
public unsafe struct SprjRandSfmt
{
    [FieldOffset(0x0)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorSFMT Base;
}
