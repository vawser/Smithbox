using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetBonfireDbItem. State of one sculptor's idol</summary>
[GameClass("NS_SPRJ::FrpgNetBonfireDbItem", Vtable = 0x29B0FB8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct FrpgNetBonfireDbItem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Entity ID of the idol, as in BonfireWarpParam.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 76FEE0 stores it, 76FBA0 finds the entry by it, 76E0A0 compares it with BonfireWarpParam.bonfireEntityId")]
    public int BonfireEntityId;

    /// <summary>Strength of the fire, a leftover of the older games: 0 unlit, 20 lit.</summary>
    [FieldOffset(0xC)]
    [Source("76F9B0 adds to it and keeps it between 0 and 40, lighting 76F8D0 raises it to 20")]
    public short KindleLevel;

    /// <summary>Part of the strength that other players gave. Not used in this game.</summary>
    [FieldOffset(0xE)]
    [Source("76F6D0 adds what another player sent, 76F9B0 keeps both levels together at 40 or less")]
    public short KindleLevelFromOthers;

    /// <summary>The idol has been lit by the player.</summary>
    [FieldOffset(0x10)]
    [Source("76F8D0 sets it when the idol is lit, saving 76E940 stores it")]
    public bool IsLit;

    /// <summary>The idol can be travelled to because its event flag is on.</summary>
    [FieldOffset(0x12)]
    [Source("76E0A0 sets it with KindleLevel 10 when BonfireWarpParam.eventflagId is on and grayoutEventflagId is off, clears it when the first is off")]
    public bool IsUnlockedByFlag;
}
