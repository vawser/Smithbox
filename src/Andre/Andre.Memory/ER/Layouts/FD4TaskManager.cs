using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSTaskImp points to at 0x8. It has no vtable, so the game doesn't tell its name. Runs the registered tasks on six worker threads</summary>
[GameClass("CS::CSTaskImp+8", Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct FD4TaskManager
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSTaskImp+8.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x38)]
    [Source("taken from the seed")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: set to a new object of D8h bytes; points to an object: reads its +0 (UInt64); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x78)]
    public FD4TaskManager_78* Unk_78;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 1EC9340.</summary>
    [FieldOffset(0x80)]
    public FD4TaskManager_80* Unk_80;

    /// <summary>Pointers to six queues with a lock each, as many as there are worker threads</summary>
    [FieldOffset(0xB0)]
    [Source("2690B50 makes six queues, each with its own lock; destroyed in 26909A0")]
    public fixed ulong LockedQueues[6];
}
