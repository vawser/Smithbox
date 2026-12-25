using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSubstoryData. Saved data about each side story</summary>
[GameClass("CS::CSSubstoryData", Vtable = 0x2BE48A8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSSubstoryData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of EntriesBegin</summary>
    [FieldOffset(0x10)]
    [Source("destructor 1ED6F0 frees the list through it")]
    public nint EntriesAllocator;

    /// <summary>One entry of 4 bytes for each side story, starting with its number</summary>
    [FieldOffset(0x18)]
    [Source("the load 1ED870 searches it by the first byte and sets the next two; the save 1ED980 writes it")]
    public nint EntriesBegin;

    /// <summary>End of the entries in EntriesBegin</summary>
    [FieldOffset(0x20)]
    [Source("the load 1ED870 sets it back to the start to empty the list; the save 1ED980 stops at it")]
    public nint EntriesEnd;

    /// <summary>End of the memory of EntriesBegin</summary>
    [FieldOffset(0x28)]
    [Source("destructor 1ED6F0 clears it as the last pointer of the vector")]
    public nint EntriesCapacityEnd;
}
