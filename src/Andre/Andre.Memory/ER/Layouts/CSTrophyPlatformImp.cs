using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTrophyPlatformImp. Gives the achievements to the player; this base only remembers them</summary>
[GameClass("CS::CSTrophyPlatformImp", Vtable = 0x2BFCD98, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSTrophyPlatformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of UnlockedBits</summary>
    [FieldOffset(0x10)]
    [Source("destructor E75790 frees UnlockedBits through it")]
    public nint UnlockedBitsAllocator;

    /// <summary>One bit for each achievement that was given</summary>
    [FieldOffset(0x18)]
    [Source("virtual 28 (E75860) sets the bit of the achievement it is called for")]
    public nint UnlockedBits;
}
