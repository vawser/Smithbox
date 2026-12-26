using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WirePointSearchParamMngImp. Ranges in which the grappling hook finds its points, from the WireSetParam and WirePointSearchParam rows of the place</summary>
[GameClass("NS_SPRJ::WirePointSearchParamMngImp", Vtable = 0x2B47970, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct WirePointSearchParamMng
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Smallest distance, in metres, from which the hook can be used</summary>
    [FieldOffset(0x8)]
    [Source("EFF300 copies WirePointSearchParam.actionDistanceNear here (10D6300); debug menu EFED90 labels it the smallest action distance")]
    public float ActionDistanceNear;

    /// <summary>Largest distance, in metres, from which the hook can be used</summary>
    [FieldOffset(0xC)]
    [Source("EFF300 copies WirePointSearchParam.actionDistanceFar; debug menu EFED90 labels it the largest action distance")]
    public float ActionDistanceFar;

    /// <summary>Largest distance, in metres, from which a point is found and marked, though not yet usable</summary>
    [FieldOffset(0x10)]
    [Source("EFF300 copies WirePointSearchParam.findDistanceFar; debug menu EFED90")]
    public float FindDistanceFar;

    /// <summary>Height above the view's centre in which points are considered</summary>
    [FieldOffset(0x14)]
    [Source("EFF300 copies WirePointSearchParam.filteringDistanceHeightUpper; debug menu EFED90")]
    public float FilterHeightUpper;

    /// <summary>Height below the view's centre in which points are considered</summary>
    [FieldOffset(0x18)]
    [Source("EFF300 copies WirePointSearchParam.filteringDistanceHeightLower; debug menu EFED90")]
    public float FilterHeightLower;

    /// <summary>Distance left and right of the view's centre in which points are considered, in metres; half of the whole width</summary>
    [FieldOffset(0x1C)]
    [Source("10D6300 reads WirePointSearchParam.filteringDistanceWidth; EFBC60 tests it to each side")]
    public float FilterWidth;

    /// <summary>Height above the view's centre in which the chosen point is kept</summary>
    [FieldOffset(0x20)]
    [Source("EFF300 copies WirePointSearchParam.softlockDistanceHeightUpper; EFD8E0 keeps the chosen point while it is inside")]
    public float SoftLockHeightUpper;

    /// <summary>Height below the view's centre in which the chosen point is kept</summary>
    [FieldOffset(0x24)]
    [Source("EFF300 copies WirePointSearchParam.softlockDistanceHeightLower; EFD8E0")]
    public float SoftLockHeightLower;

    /// <summary>Distance left and right of the view's centre in which a picked point is kept, in metres; half of the whole width</summary>
    [FieldOffset(0x28)]
    [Source("10D6300 reads WirePointSearchParam.softlockDistanceWidth; EFBC60 tests it to each side")]
    public float SoftLockWidth;

    /// <summary>WirePointSearchParam ID in use</summary>
    [FieldOffset(0x48)]
    [Source("EFF300 stores the row it found; debug menu EFED90 labels it the current wire point search param ID")]
    public int SearchParamId;

    /// <summary>WireSetParam ID given by the map, or -1</summary>
    [FieldOffset(0x4C)]
    [Source("EFF2F0 sets it from the map part the player stands on (9B5EA0); debug menu EFED90 labels it the wire set ID given by MapStudio")]
    public int MapWireSetId;

    /// <summary>WireSetParam ID set by an event script, used in place of MapWireSetId when not -1</summary>
    [FieldOffset(0x50)]
    [Source("EFF2E0 sets it; debug menu EFED90 labels it the wire set ID given by EventMaker; EFF300 takes it before +4C")]
    public int EventWireSetId;

    /// <summary>Which search param of the wire set to use, counted from 1; an animation sets it for one update</summary>
    [FieldOffset(0x54)]
    [Source("EFF2D0 sets it from B51900, EFF300 takes wirePointSearchParamId of this number and goes back to 1; debug menu EFED90 labels it the action identifier given by TimeActEditor")]
    public int ActionNumber;
}
