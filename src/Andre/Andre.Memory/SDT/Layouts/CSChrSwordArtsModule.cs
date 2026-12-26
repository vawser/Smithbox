using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrSwordArtsModule. Cost and display state of the combat art</summary>
[GameClass("NS_SPRJ::CSChrSwordArtsModule", Vtable = 0x2A8D840, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrSwordArtsModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Kind of points the combat art will spend, with the numbers of the param field.</summary>
    [FieldOffset(0x10)]
    [Source("BDC870 stores SwordArtsParam.refStatus, 0 to 3 unchanged and anything else as 0; BDC240 takes the points of this kind from the player; debug text \"使用予約アーツポイントタイプ\" (BDC350)")]
    public int ReservedPointType;

    /// <summary>Points the combat art will spend.</summary>
    [FieldOffset(0x14)]
    [Source("BDC870 stores it from SwordArtsParam.usePoint of the button; BDC550 spends them on the time act event and sets 0")]
    public int ReservedPoints;

    /// <summary>FP the combat art will spend.</summary>
    [FieldOffset(0x18)]
    [Source("debug text \"reserve magic point\" (BDC350); BDC550 spends it on the time act event")]
    public int ReservedFp;

    /// <summary>The points don't suffice, so the weaker version is used.</summary>
    [FieldOffset(0x1C)]
    [Source("debug text \"ポイント不足時アーツか\" (BDC350); BDC870 sets it")]
    public bool IsWeakVersion;

    /// <summary>How the HUD shows the cost.</summary>
    [FieldOffset(0x20)]
    [Source("HKS act 2017 SetArtsPointFEDisplayState; the HUD E34F40 reads it")]
    public int CostDisplayState;
}
