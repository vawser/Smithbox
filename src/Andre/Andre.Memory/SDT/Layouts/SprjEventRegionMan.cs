using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventRegionManImplement. The regions of the loaded maps that events can test.</summary>
[GameClass("NS_SPRJ::SprjEventRegionManImplement", Vtable = 0x2990D18, Size = 0x250)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct SprjEventRegionMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("map allocator")]
    public nint Allocator;

    /// <summary>Head of the map of event regions.</summary>
    [FieldOffset(0x10)]
    [Source("6D27E0 searches it, 6D28F0 frees each region in it")]
    public nint RegionsHead;

    [FieldOffset(0x18)]
    [Source("map size beside its head")]
    public long RegionCount;

    [FieldOffset(0x20)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;

    /// <summary>Shape of the regions that the debug menu makes.</summary>
    [FieldOffset(0x238)]
    [Source("6D3340 asserts m_createPointForm and shows it as 作成形状")]
    public int CreatedRegionShape;

    /// <summary>Entity ID the debug menu starts from.</summary>
    [FieldOffset(0x23C)]
    [Source("6D45B0 text エンティティID開始値, 6D2BD0 gives it to new regions")]
    public int FirstCreatedEntityId;

    /// <summary>Entity whose regions the debug menu draws.</summary>
    [FieldOffset(0x244)]
    [Source("6D45B0 text 表示対象エンティティID; 10000 is the player")]
    public int DrawnEntityId;
}
