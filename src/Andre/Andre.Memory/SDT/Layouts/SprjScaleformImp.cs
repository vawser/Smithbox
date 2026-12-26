using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjScaleformImp. Way in to Scaleform, the library that draws the menus</summary>
[GameClass("NS_SPRJ::SprjScaleformImp", Vtable = 0x2B9F770, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjScaleformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Loads, updates and draws the menus</summary>
    [FieldOffset(0x8)]
    [Source("made in the constructor 10E9D40; all calls go on to it")]
    public SprjScaleformSystem* System;

    /// <summary>Debug menu of the Scaleform system</summary>
    [FieldOffset(0x10)]
    [Source("10EA900 stores the node SCALEFORM it makes")]
    public nint DebugMenuNode;

    /// <summary>Debug: true to make a debug menu for every menu file</summary>
    [FieldOffset(0x18)]
    [Source("debug menu 10EA900, label \"make a debug menu node for each swf player\"")]
    public bool IsPlayerDebugMenuOn;

    /// <summary>True to leave out one update of the menus</summary>
    [FieldOffset(0x19)]
    [Source("EC4230 sets it while a cutscene waits; 10EA7B0 asks for no update then and clears it")]
    public bool IsNextUpdateSkipped;
}
