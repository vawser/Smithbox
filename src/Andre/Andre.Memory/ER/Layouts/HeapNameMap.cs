using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSMemoryImp points to at 0x8. It has no vtable, so the game doesn't tell its name. Map from heap name to heap entry</summary>
[GameClass("CS::CSMemoryImp+8", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct HeapNameMap
{
    /// <summary>Allocator of the map</summary>
    [FieldOffset(0x0)]
    [Source("map header constructed here")]
    public nint Allocator;

    /// <summary>Head node of the map</summary>
    [FieldOffset(0x8)]
    [Source("look-up starts from it and compares names")]
    public nint Head;

    /// <summary>Number of heaps in the map</summary>
    [FieldOffset(0x10)]
    [Source("raised on insertion, checked against the largest size of a map")]
    public ulong Count;
}
