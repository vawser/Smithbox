using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSClothState</summary>
[GameClass("CS::CSClothState", Vtable = 0x2C9DA08, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSClothState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the map from a cloth state number to the cloth parts in that state, one bit each; state 1 is the default</summary>
    [FieldOffset(0x18)]
    [Source("std::map from an int to a 128-bit mask, filled by D86D40; each part is in one mask only")]
    public nint EntriesAllocator;

    /// <summary>Head node of the map</summary>
    [FieldOffset(0x20)]
    [Source("D869E0 makes the head node of the map at +18")]
    public nint EntriesHead;

    /// <summary>Number of states in the map, 0 = all parts are in state 1</summary>
    [FieldOffset(0x28)]
    [Source("count of that map; while it is 0, D86D40 has nothing to do for state 1")]
    public long EntryCount;
}
