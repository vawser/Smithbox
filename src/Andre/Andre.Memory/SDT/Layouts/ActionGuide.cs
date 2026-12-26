using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSActionGuideManImp points to at 0x0. It has no vtable, so the game doesn't tell its name. One line of the action guide</summary>
[GameClass("NS_SPRJ::CSActionGuideManImp+0", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ActionGuide
{
    /// <summary>Text of the line</summary>
    [FieldOffset(0x0)]
    [Source("EA3600 copies ActionGuideParam.textId")]
    public int TextId;

    /// <summary>Guides with a higher number come first</summary>
    [FieldOffset(0x4)]
    [Source("EA3600 copies ActionGuideParam.priority and sorts by it")]
    public int Priority;

    /// <summary>Row of ActionGuideParam the guide was made from</summary>
    [FieldOffset(0x8)]
    [Source("EA3600 looks a guide up by it before it makes a new one")]
    public int GuideId;

    /// <summary>True when the guide was asked for in this frame</summary>
    [FieldOffset(0xC)]
    [Source("EA3600 sets it; EA38B0 clears it and removes guides that weren't asked for again")]
    public bool IsAskedFor;

    /// <summary>Next guide; null in the last one</summary>
    [FieldOffset(0x18)]
    [Source("walked in EA3600")]
    public ActionGuide* Next;
}
