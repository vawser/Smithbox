using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjDebugMarker. Markers drawn in the world for debugging</summary>
[GameClass("NS_SPRJ::SprjDebugMarker", Vtable = 0x2B68978, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjDebugMarker
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list</summary>
    [FieldOffset(0x8)]
    [Source("FB7620 makes the nodes with it")]
    public nint MarkersAllocator;

    /// <summary>Head node of the list of markers</summary>
    [FieldOffset(0x10)]
    [Source("FB7620 adds each new marker in front of it; FB74C0 frees them all")]
    public nint MarkersHead;

    /// <summary>Number of markers</summary>
    [FieldOffset(0x18)]
    [Source("FB7620 raises it for each marker")]
    public ulong MarkersCount;
}
