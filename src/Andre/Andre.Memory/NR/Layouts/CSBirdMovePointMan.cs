using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBirdMovePointManImpl. Its size isn't known: the struct ends at the last field found. Routes from the maps along which birds carry the players.</summary>
[GameClass("CS::CSBirdMovePointManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D9)]
public unsafe struct CSBirdMovePointMan
{
    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    [Source("first member of the tree at PointMap (B85CD0)")]
    public nint PointMapAllocator;

    /// <summary>Head of a tree map with the points of the routes.</summary>
    [FieldOffset(0x10)]
    [Source("B86CB0 adds the MSB points of region type 55 of a map")]
    public nint PointMap;

    [FieldOffset(0x38)]
    [Source("first member of the tree at RouteMap (B85DB0)")]
    public nint RouteMapAllocator;

    /// <summary>Head of a tree map from the ID of a route to the route.</summary>
    [FieldOffset(0x40)]
    [Source("B86CB0 adds the MSB events of type 25 of a map; B86AE0 looks a route up by its ID")]
    public nint RouteMap;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA8)]
    [Source("B86CB0 tells it which map was loaded")]
    public CSEzVoidTask_CSEzTask PointHelper;

    /// <summary>Test switch: draws all bird routes.</summary>
    [FieldOffset(0x2D8)]
    [Source("inferred: update B874A0 marks every route while it is set, and the update of a marked route B8A2E0 goes on to the debug drawing; nothing sets it")]
    public bool IsEveryRouteShown;
}
