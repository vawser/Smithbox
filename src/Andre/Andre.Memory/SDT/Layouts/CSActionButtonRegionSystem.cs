using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjActionButtonRegionSystemImp. Tests whether the player stands and looks right for an action prompt.</summary>
[GameClass("NS_SPRJ::SprjActionButtonRegionSystemImp", Vtable = 0x2B38A40, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSActionButtonRegionSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>How much the sideways angle counts when prompts compete.</summary>
    [FieldOffset(0xC)]
    [Source("debug menu EAB150 text アクションスポット評価係数：水平角度")]
    public float HorizontalAngleWeight;

    /// <summary>How much the up and down angle counts when prompts compete.</summary>
    [FieldOffset(0x10)]
    [Source("debug menu EAB150, the text for the vertical angle")]
    public float VerticalAngleWeight;

    [FieldOffset(0x14)]
    [Source("debug menu EAB150")]
    public bool DrawsRegions;

    /// <summary>Region that is drawn, -1 for all of them.</summary>
    [FieldOffset(0x18)]
    [Source("debug menu EAB150, -1 for all")]
    public int DrawnRegionId;

    [FieldOffset(0x1C)]
    [Source("debug menu EAB150")]
    public bool DrawsRegionDirections;

    /// <summary>Only for regions that are cylinders.</summary>
    [FieldOffset(0x1D)]
    [Source("debug menu EAB150")]
    public bool DrawsSearchRadius;
}
