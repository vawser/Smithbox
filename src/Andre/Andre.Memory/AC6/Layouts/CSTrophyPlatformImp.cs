using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSTrophyPlatformImp. Its size isn't known: the struct ends at the last field found. Gives the achievements to the player; this base only remembers them</summary>
[GameClass("CS::CSTrophyPlatformImp", Vtable = 0x3B6EF88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSTrophyPlatformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of UnlockedBits</summary>
    [FieldOffset(0x10)]
    [Source("destructor 6515D4F frees UnlockedBits through it")]
    public nint UnlockedBitsAllocator;

    /// <summary>One bit for each achievement that was given; the Steam version tells Steam instead and does not set them</summary>
    [FieldOffset(0x18)]
    [Source("1743AD0 sets the bit of an achievement in it; constructor 17438E0 starts it empty and destructor 1743990 frees it")]
    public nint UnlockedBits;

    /// <summary>Number of bits in UnlockedBits</summary>
    [FieldOffset(0x30)]
    [Source("1743AD0, the virtual that gives an achievement, only sets the bit of a number below it")]
    public ulong UnlockedBitCount;
}
