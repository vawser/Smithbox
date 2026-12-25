using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTrophyPlatformImp. Gives the achievements to the player; this base only remembers them</summary>
[GameClass("CS::CSTrophyPlatformImp", Vtable = 0x2CDA1A8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSTrophyPlatformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of UnlockedBits</summary>
    [FieldOffset(0x10)]
    [Source("destructor FA3900 frees UnlockedBits through it")]
    public nint UnlockedBitsAllocator;

    /// <summary>One bit for each achievement that was given</summary>
    [FieldOffset(0x18)]
    [Source("virtual 28 (FA39C0) sets the bit of the achievement it is called for")]
    public nint UnlockedBits;

    /// <summary>Number of bits in UnlockedBits</summary>
    [FieldOffset(0x30)]
    [Source("virtual 28 (FA39C0) does nothing for a number that isn't below it")]
    public ulong UnlockedBitCount;
}
