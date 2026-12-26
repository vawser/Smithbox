using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjClothState</summary>
[GameClass("NS_SPRJ::SprjClothState", Vtable = 0x2B81770, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjClothState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the map from a cloth state number to the cloth parts in that state, one bit each; state 1 is the default</summary>
    [FieldOffset(0x18)]
    [Source("std::map from an int to a 128-bit mask, set up by constructor 10484E0 and changed by 1048810; each part is in one mask only")]
    public nint EntriesAllocator;

    /// <summary>Head node of the map</summary>
    [FieldOffset(0x20)]
    [Source("head node of that map, where the search in 1048810 starts")]
    public nint EntriesHead;

    /// <summary>Number of states in the map, 0 = all parts are in state 1</summary>
    [FieldOffset(0x28)]
    [Source("count of that map, which 1048810 checks first")]
    public long EntryCount;
}
