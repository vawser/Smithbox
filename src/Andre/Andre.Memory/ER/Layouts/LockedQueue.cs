using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSTaskImp+8 points to at 0xB0. It has no vtable, so the game doesn't tell its name. A double-ended queue with its own lock, used by the task manager</summary>
[GameClass("CS::CSTaskImp+8+B0", Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct LockedQueue
{
    /// <summary>Allocator of the queue</summary>
    [FieldOffset(0x0)]
    [Source("193A30 frees the blocks through it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Table of the blocks that hold the entries</summary>
    [FieldOffset(0x10)]
    [Source("193A30 frees every block in it, then the table")]
    public nint Blocks;

    /// <summary>Number of places in Blocks</summary>
    [FieldOffset(0x18)]
    [Source("193A30 walks Blocks down from it")]
    public ulong BlockCount;

    /// <summary>Position of the first entry, counted over all blocks</summary>
    [FieldOffset(0x20)]
    [Source("193A30 clears it once Count has reached 0")]
    public ulong FirstIndex;

    /// <summary>Number of entries</summary>
    [FieldOffset(0x28)]
    [Source("193A30 takes the entries off one by one until it is 0")]
    public ulong Count;

    /// <summary>Lock of the queue</summary>
    [FieldOffset(0x30)]
    [Source("2690B50 constructs it here with 1ED96B0")]
    public DLPlainLightMutex Lock;
}
