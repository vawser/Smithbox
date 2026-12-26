using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSMemoryImp points to at 0x8. It has no vtable, so the game doesn't tell its name. Map from heap name to heap entry</summary>
[GameClass("NS_SPRJ::CSMemoryImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct HeapNameMap
{
    /// <summary>Allocator of the map</summary>
    [FieldOffset(0x0)]
    [Source("512FE0 constructs the map")]
    public nint Allocator;

    /// <summary>Head node of the map</summary>
    [FieldOffset(0x8)]
    [Source("513830 looks the name up and compares the result with it")]
    public nint Head;

    /// <summary>Number of heaps in the map</summary>
    [FieldOffset(0x10)]
    [Source("515690 raises it as an entry is added")]
    public ulong Count;
}
