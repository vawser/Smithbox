using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHeroData. Saved data about each playable character</summary>
[GameClass("CS::CSHeroData", Vtable = 0x2BE41F8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSHeroData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of HeroEntriesBegin</summary>
    [FieldOffset(0x10)]
    [Source("destructor 1E4600 frees the list through it")]
    public nint HeroEntriesAllocator;

    /// <summary>One entry of 12 bytes for each playable character, starting with its number</summary>
    [FieldOffset(0x18)]
    [Source("the load 1E49C0 fills the entry of each character number read from the save")]
    public nint HeroEntriesBegin;

    /// <summary>End of the entries in HeroEntriesBegin</summary>
    [FieldOffset(0x20)]
    [Source("the load 1E49C0 walks up to it and sets it back to the start to empty the list")]
    public nint HeroEntriesEnd;

    /// <summary>End of the memory of HeroEntriesBegin</summary>
    [FieldOffset(0x28)]
    [Source("constructor 1E4500 clears it as the last pointer of the vector")]
    public nint HeroEntriesCapacityEnd;
}
