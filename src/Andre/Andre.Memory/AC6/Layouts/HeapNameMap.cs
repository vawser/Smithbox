using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSMemoryImp points to at 0x8. It has no vtable, so the game doesn't tell its name. Map from heap name to heap entry</summary>
[GameClass("CS::CSMemoryImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct HeapNameMap
{
    /// <summary>Allocator of the map</summary>
    [FieldOffset(0x0)]
    [Source("map header constructed here; seen in 2D4EB0 and BF6000")]
    public nint Allocator;

    /// <summary>Head node of the map</summary>
    [FieldOffset(0x8)]
    [Source("look-up starts from it and compares names; seen in 2D35F0 and 2D4440")]
    public nint Head;
}
