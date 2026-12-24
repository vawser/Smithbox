using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNetBonfireDb. State of the graces, kept apart for the own world and the world of a host</summary>
[GameClass("CS::CSNetBonfireDb", Vtable = 0x2BDA480, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSNetBonfireDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("allocator the destructor 183F20 frees the nodes of this list with")]
    public nint OwnWorldGracesAllocator;

    /// <summary>List of the graces of the player's own world (CSNetBonfireDbItem).</summary>
    [FieldOffset(0x10)]
    [Source("184930 writes it to the save")]
    public nint OwnWorldGracesHead;

    [FieldOffset(0x18)]
    [Source("185500 empties the list until it is 0")]
    public long OwnWorldGraceCount;

    [FieldOffset(0x20)]
    [Source("allocator the destructor 183F20 frees the nodes of this list with")]
    public nint OtherWorldGracesAllocator;

    /// <summary>List of the graces of the host's world while in multiplayer.</summary>
    [FieldOffset(0x28)]
    [Source("185500 empties it, never written to the save")]
    public nint OtherWorldGracesHead;

    [FieldOffset(0x30)]
    [Source("185500 empties the list until it is 0")]
    public long OtherWorldGraceCount;
}
