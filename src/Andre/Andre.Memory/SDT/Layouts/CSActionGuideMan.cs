using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSActionGuideManImp. Its size isn't known: the struct ends at the last field found. Action guides at the edge of the screen: which lines the current region asks for</summary>
[GameClass("NS_SPRJ::CSActionGuideManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct CSActionGuideMan
{
    /// <summary>First action guide; the guides are linked, highest priority first</summary>
    [FieldOffset(0x0)]
    [Source("EA3600 adds a guide in order of priority; EA33A0 hands the first three to the HUD")]
    public ActionGuide* FirstGuide;

    /// <summary>Debug: row of ActionGuideParam to show as the first guide</summary>
    [FieldOffset(0x8)]
    [Source("inferred: debug menu EA30D0, line \"1:\" under \"make action guide\"")]
    public int DebugGuideId1;

    /// <summary>Debug: row of ActionGuideParam to show as the second guide</summary>
    [FieldOffset(0xC)]
    [Source("inferred: debug menu EA30D0, line \"2:\" under \"make action guide\"")]
    public int DebugGuideId2;

    /// <summary>Debug: row of ActionGuideParam to show as the third guide</summary>
    [FieldOffset(0x10)]
    [Source("inferred: debug menu EA30D0, line \"3:\" under \"make action guide\"")]
    public int DebugGuideId3;
}
