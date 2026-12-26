using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDbgHeatMapView. Draws a heat map around the player, for development</summary>
[GameClass("NS_SPRJ::CSDbgHeatMapView", Vtable = 0x2BB0FD8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSDbgHeatMapView
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The points to draw</summary>
    [FieldOffset(0x8)]
    [Source("constructor 113DBB0 stores its argument; 113DDB0 reads the points from it")]
    public CSDbgHeatMapData* MapData;

    /// <summary>The colours to draw with</summary>
    [FieldOffset(0x10)]
    [Source("constructor 113DBB0 stores its argument; 113DDB0 reads the grades from it")]
    public CSDbgHeatMapSetting* Setting;

    /// <summary>Number of points on the screen</summary>
    [FieldOffset(0x18)]
    [Source("113DDB0 clears it before it draws; debug menu text Current Draw Count in 113DC10")]
    public int DrawnCount;
}
