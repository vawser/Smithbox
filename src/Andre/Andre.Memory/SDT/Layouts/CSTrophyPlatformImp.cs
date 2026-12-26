using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSTrophyPlatformImp. Gives the achievements to the player; this base only remembers them</summary>
[GameClass("NS_SPRJ::CSTrophyPlatformImp", Vtable = 0x2BCB550, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSTrophyPlatformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Allocator of UnlockedBits</summary>
    [FieldOffset(0x10)]
    [Source("destructor 119C520 frees UnlockedBits through it")]
    public nint UnlockedBitsAllocator;

    /// <summary>One bit for each achievement that was given since the game was started</summary>
    [FieldOffset(0x18)]
    [Source("119C5F0 sets the bit of an achievement; the debug menu 119C890 lists them")]
    public nint UnlockedBits;

    /// <summary>End of the numbers in use in UnlockedBits</summary>
    [FieldOffset(0x20)]
    [Source("second pointer of the list at 18, cleared with it by 119C520")]
    public nint UnlockedBitsEnd;

    /// <summary>End of the memory of UnlockedBits</summary>
    [FieldOffset(0x28)]
    [Source("119C890 makes the memory larger when the space up to it is too small")]
    public nint UnlockedBitsCapacityEnd;

    /// <summary>Number of bits in UnlockedBits</summary>
    [FieldOffset(0x30)]
    [Source("119C5F0 does nothing for a number that is not below it; 119C890 adds bits at it")]
    public ulong UnlockedBitCount;
}
