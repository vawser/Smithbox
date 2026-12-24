using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBirdMovePointManImpl. Its size isn't known: the struct ends at the last field found. Routes from the maps along which birds carry the players.</summary>
[GameClass("CS::CSBirdMovePointManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D9)]
public unsafe struct CSBirdMovePointMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Head of a tree map with the points of the routes.</summary>
    [FieldOffset(0x10)]
    [Source("B86CB0 adds the MSB points of region type 55 of a map")]
    public nint PointMap;

    /// <summary>Head of a tree map from the ID of a route to the route.</summary>
    [FieldOffset(0x40)]
    [Source("B86CB0 adds the MSB events of type 25 of a map; B86AE0 looks a route up by its ID")]
    public nint RouteMap;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA8)]
    [Source("B86CB0 tells it which map was loaded")]
    public CSEzVoidTask_CSEzTask PointHelper;

    [FieldOffset(0x2D8)]
    public byte Unk_2D8;
}
