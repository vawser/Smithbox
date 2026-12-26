using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EventGroupManagerImpl. Its size isn't known: the struct ends at the last field found. Groups of characters that share an entity ID, from 5000 to 7999 of a map.</summary>
[GameClass("NS_SPRJ::EventGroupManagerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct EventGroupManager
{
    [FieldOffset(0x0)]
    [Source("vector allocator, 756FD0")]
    public nint Allocator;

    /// <summary>Array of pointers to groups; each group starts with its entity ID.</summary>
    [FieldOffset(0x8)]
    [Source("756AE0 searches it by entity ID")]
    public nint GroupsBegin;

    [FieldOffset(0x10)]
    [Source("vector end")]
    public nint GroupsEnd;

    [FieldOffset(0x18)]
    [Source("vector end of storage")]
    public nint GroupsCapacityEnd;
}
