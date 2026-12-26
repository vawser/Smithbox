using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::RumbleManImp</summary>
[GameClass("NS_SPRJ::RumbleManImp", Vtable = 0x2A01188, Size = 0x5240)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5240)]
public unsafe struct RumbleMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of rumbles that are playing</summary>
    [FieldOffset(0x5010)]
    [Source("count of the used part of +5014; 925A20 raises it")]
    public int ActiveCount;

    /// <summary>Slot numbers of the rumble table at +10, playing ones first</summary>
    [FieldOffset(0x5014)]
    [Source("the first ActiveCount entries are playing, the others are free")]
    public fixed ushort SlotIndices[256];

    /// <summary>Rumble file with the vibration data</summary>
    [FieldOffset(0x5218)]
    [Source("requested by the name \"default\" from NS_SPRJ::RumblebndRepositoryImp")]
    public nint DefaultRumbleBank;

    /// <summary>Whether the rumble is paused</summary>
    [FieldOffset(0x5220)]
    [Source("925F00 copies it from +5221; 925E40 gives the controller no rumble while it is set")]
    public bool IsPaused;

    /// <summary>Whether the rumble is to be paused in this frame</summary>
    [FieldOffset(0x5221)]
    [Source("A6D490 sets it; 925F00 copies it to +5220 and clears it")]
    public bool IsPauseRequested;

    /// <summary>Debug: menu of the rumble</summary>
    [FieldOffset(0x5228)]
    [Source("926160 creates it")]
    public nint DebugMenu;

    /// <summary>Debug: ID of the rumble the menu plays</summary>
    [FieldOffset(0x5230)]
    [Source("menu number RumbleId in 926160")]
    public int DebugRumbleId;
}
