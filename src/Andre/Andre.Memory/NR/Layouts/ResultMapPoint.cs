using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ResultTrackData points to at 0xEC. It has no vtable, so the game doesn't tell its name. One icon of the world map during the expedition.</summary>
[GameClass("CS::ResultTrackData+EC", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct ResultMapPoint
{
    /// <summary>WorldMapPointParam row.</summary>
    [FieldOffset(0x0)]
    [Source("BEC870 stores the ID of the map marker")]
    public int PointId;

    /// <summary>Which icon of the point it is.</summary>
    [FieldOffset(0x4)]
    [Source("BEC870; 0 the usual icon, 1 the icon of an open area, 2 the replaced icon")]
    public byte IconKind;

    /// <summary>Number of the icon within its kind.</summary>
    [FieldOffset(0x6)]
    [Source("BEC870")]
    public ushort IconIndex;

    /// <summary>Position on the map.</summary>
    [FieldOffset(0x8)]
    [Source("BEC870 copies the marker's map position")]
    public Vector2 Position;

    /// <summary>Time when the icon appeared, in milliseconds.</summary>
    [FieldOffset(0x10)]
    [Source("BEC870 stores PlayTime")]
    public int ShownTime;

    /// <summary>Time when the icon went away, or -1.</summary>
    [FieldOffset(0x14)]
    [Source("BEC870 stores PlayTime when the icon goes, -1 before")]
    public int HiddenTime;
}
