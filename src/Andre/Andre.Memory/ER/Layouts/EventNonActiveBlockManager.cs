using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EventNonActiveBlockManagerImp. Remembers the maps that were unloaded last, so that their temporary event flags can be cleared.</summary>
[GameClass("CS::EventNonActiveBlockManagerImp", Vtable = 0x2A76A30, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct EventNonActiveBlockManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Map IDs, oldest first.</summary>
    [FieldOffset(0x8)]
    [Source("5E58A0 adds a map that is unloaded, 5E57C0 takes it out again when it loads")]
    public fixed int RecentMapIds[32];

    [FieldOffset(0x90)]
    [Source("count of the fixed vector, at 32 the oldest goes first")]
    public long RecentMapCount;

    /// <summary>Off means that no unloaded maps are remembered.</summary>
    [FieldOffset(0x98)]
    [Source("5FC100 and the other functions that add and remove maps do nothing while it is off; only the constructor's 0 was seen")]
    public bool IsActive;

    [FieldOffset(0xA0)]
    [Source("container allocator")]
    public nint Allocator;

    /// <summary>Head of the set of maps that left the list.</summary>
    [FieldOffset(0xA8)]
    [Source("5FCC80 adds a map that leaves the recent list and clears its flags")]
    public nint DroppedMapsHead;

    [FieldOffset(0xB0)]
    [Source("size beside its head")]
    public long DroppedMapCount;
}
