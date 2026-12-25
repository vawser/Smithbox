using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMapActivateSynchronizer. Keeps the players of a session together on which maps are active</summary>
[GameClass("CS::CSMapActivateSynchronizer", Vtable = 0x2CA11F0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSMapActivateSynchronizer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the tree.</summary>
    [FieldOffset(0x8)]
    [Source("DD26B0 frees an entry of the tree after it with it")]
    public nint MapStateAllocator;

    /// <summary>Tree of the maps that were asked for, with their state and user.</summary>
    [FieldOffset(0x10)]
    [Source("DD0D60 looks a number up in it, adds an entry with the user and sends packet 0x42 to the host or as the host")]
    public nint MapStates;

    /// <summary>Number of entries in the tree.</summary>
    [FieldOffset(0x18)]
    [Source("DD21C0 adds 1 for each new entry")]
    public long MapStateCount;
}
