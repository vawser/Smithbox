using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MenuMan points to at 0x1010. It has no vtable, so the game doesn't tell its name. Place in the world where an action button prompt can be shown</summary>
[GameClass("NS_SPRJ::MenuMan+1010", Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct ActionSpot
{
    /// <summary>Number that tells this spot from others</summary>
    [FieldOffset(0x0)]
    [Source("debug menu 8C8260, \"ActionSpot\", unique ID")]
    public ulong UniqueId;

    /// <summary>Distance in which the prompt is shown</summary>
    [FieldOffset(0x20)]
    [Source("debug menu 8C8260, distance in which the point is shown")]
    public float ShowDistance;

    /// <summary>Greatest distance in which the prompt can be shown</summary>
    [FieldOffset(0x24)]
    [Source("debug menu 8C8260, greatest distance in which the point is shown")]
    public float MaxShowDistance;

    /// <summary>How well this spot fits; the best one is used</summary>
    [FieldOffset(0x30)]
    [Source("debug menu 8C8260, evaluation; starts at the lowest value")]
    public int Score;

    /// <summary>Screen X of the prompt</summary>
    [FieldOffset(0x34)]
    [Source("debug menu 8C8260, X position")]
    public float ScreenX;

    /// <summary>Screen Y of the prompt</summary>
    [FieldOffset(0x38)]
    [Source("debug menu 8C8260, Y position")]
    public float ScreenY;

    /// <summary>ID of the action button text</summary>
    [FieldOffset(0x3C)]
    [Source("debug menu 8C8260, text ID; -1 for none")]
    public int TextId;

    /// <summary>Seconds this spot has been there</summary>
    [FieldOffset(0x40)]
    [Source("debug menu 8C8260, time alive")]
    public float AliveTime;
}
