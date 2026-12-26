using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::DelayDeleteManImp points to at 0x8. It has no vtable, so the game doesn't tell its name. List of resources that wait to be freed</summary>
[GameClass("NS_SPRJ::DelayDeleteManImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct DelayDeleteList
{
    /// <summary>Allocator of the list</summary>
    [FieldOffset(0x0)]
    [Source("9815D0 frees the old memory through it")]
    public nint Allocator;

    /// <summary>The resources, 8 bytes each</summary>
    [FieldOffset(0x8)]
    [Source("981330 takes all entries over and empties the list")]
    public nint EntriesBegin;

    /// <summary>End of the used entries at EntriesBegin</summary>
    [FieldOffset(0x10)]
    [Source("981950 adds an entry at it; 981330 sets it back to EntriesBegin")]
    public nint EntriesEnd;

    /// <summary>End of the memory at EntriesBegin</summary>
    [FieldOffset(0x18)]
    [Source("9815D0 computes it from the new size")]
    public nint EntriesCapacityEnd;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint DLNonCopyable;
}
