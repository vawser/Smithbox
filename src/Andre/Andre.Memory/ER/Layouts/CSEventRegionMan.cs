using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventRegionManImplement. The regions of the loaded maps that events can test.</summary>
[GameClass("CS::CSEventRegionManImplement", Vtable = 0x2A75638, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct CSEventRegionMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("map allocator")]
    public nint Allocator;

    /// <summary>Head of the map of CSEventRegion.</summary>
    [FieldOffset(0x10)]
    [Source("5E9950 searches it, 5E9A60 frees each CSEventRegion in it")]
    public nint RegionsHead;

    [FieldOffset(0x18)]
    [Source("map size beside its head")]
    public long RegionCount;

    [FieldOffset(0x20)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
