using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMapActivateSynchronizer</summary>
[GameClass("CS::CSMapActivateSynchronizer", Vtable = 0x2B9BC68, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSMapActivateSynchronizer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the tree.</summary>
    [FieldOffset(0x8)]
    [Source("constructor C92EE0 sets it beside the tree it makes with C937F0")]
    public nint MapStateAllocator;

    /// <summary>Tree of the maps that were asked for, with their state and user.</summary>
    [FieldOffset(0x10)]
    [Source("C93350 looks a number up in it, adds a missing entry and sends it to the session")]
    public nint MapStates;

    /// <summary>Number of entries in the tree.</summary>
    [FieldOffset(0x18)]
    [Source("C92A80 tests it for an empty tree before it adds")]
    public long MapStateCount;
}
