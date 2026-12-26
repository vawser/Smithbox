using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjTaskImp points to at 0x8. It has no vtable, so the game doesn't tell its name. Runs the registered tasks on up to six worker threads</summary>
[GameClass("NS_SPRJ::SprjTaskImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct FD4TaskManager
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of NS_SPRJ::SprjTaskImp+8.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x38)]
    [Source("262CDA0 allocates the queues with it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: set to a new object of D8h bytes; points to an object: reads its +0 (UInt64); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x78)]
    public FD4TaskManager_78* Unk_78;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of NS_SPRJ::SprjTaskImp+8+80.</summary>
    [FieldOffset(0x80)]
    public FD4TaskManager_80* Unk_80;

    /// <summary>Pointers to six queues with a lock each</summary>
    [FieldOffset(0xB0)]
    [Source("262CDA0 always makes six queues, each with its own lock; destroyed in 262CBF0")]
    public fixed ulong LockedQueues[6];
}
