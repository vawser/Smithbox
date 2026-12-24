using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSMemoryImp points to at 0x8. It has no vtable, so the game doesn't tell its name. Map from heap name to heap entry</summary>
[GameClass("CS::CSMemoryImp+8", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct HeapNameMap
{
    /// <summary>Allocator of the map</summary>
    [FieldOffset(0x0)]
    [Source("2816100 stores OwnAllocator of the manager here")]
    public nint Allocator;

    /// <summary>Head node of the map</summary>
    [FieldOffset(0x8)]
    [Source("2816100 makes the empty head node; 2815F10 walks all heaps from it")]
    public nint Head;

    /// <summary>Number of heaps in the map</summary>
    [FieldOffset(0x10)]
    [Source("2816100 clears it when it makes the map")]
    public ulong Count;
}
