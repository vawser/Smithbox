using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRespawnPointManImp. Its size isn't known: the struct ends at the last field found. Places where a player can come back after dying, and the search for the best one.</summary>
[GameClass("CS::CSRespawnPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D0)]
public unsafe struct CSRespawnPointMan
{
    [FieldOffset(0x0)]
    [Source("first member of the tree at RespawnPointMap")]
    public nint RespawnPointMapAllocator;

    /// <summary>Head of a tree map with the respawn points of the loaded maps.</summary>
    [FieldOffset(0x8)]
    [Source("BA3050 fills it with the MSB points of region type 3; BA5530 looks for the nearest one inside the last circle")]
    public nint RespawnPointMap;

    [FieldOffset(0x10)]
    [Source("element count of the tree at RespawnPointMap")]
    public ulong RespawnPointCount;

    /// <summary>Packed map ID of the chosen respawn place.</summary>
    [FieldOffset(0x18)]
    [Source("BA2B80 stores the map of the point it found; BA2F40 converts the place with it")]
    public int RespawnMapId;

    /// <summary>Position of the chosen respawn point.</summary>
    [FieldOffset(0x20)]
    [Source("BA2B80 stores the position of the point it found; BA2F40 returns it")]
    public Vector4 RespawnPosition;

    /// <summary>Rotation of the chosen respawn point.</summary>
    [FieldOffset(0x30)]
    [Source("BA2B80 stores the rotation of the point it found; BA2F40 returns it")]
    public Vector4 RespawnAngle;

    /// <summary>A respawn point was found; otherwise the place of RespawnMapId is used.</summary>
    [FieldOffset(0x40)]
    [Source("BA2B80 sets it when a point was found; BA2F40 uses the stored place only with it")]
    public bool HasRespawnPoint;

    [FieldOffset(0x48)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x270)]
    [Source("first member of the vector at PointListBegin")]
    public nint PointListAllocator;

    [FieldOffset(0x278)]
    [Source("BA2850 and BA29A0 empty the vector")]
    public nint PointListBegin;

    [FieldOffset(0x280)]
    [Source("end of the vector that starts at PointListBegin")]
    public nint PointListEnd;

    [FieldOffset(0x288)]
    [Source("vector end of storage")]
    public nint PointListCapacityEnd;

    [FieldOffset(0x290)]
    [Source("first member of the tree at ConditionalPointMap")]
    public nint ConditionalPointAllocator;

    /// <summary>Head of a tree map with points that are only used when an event flag is on.</summary>
    [FieldOffset(0x298)]
    [Source("BA3050 fills it with the MSB points of region type 57; BA5100 takes one whose event flag is set")]
    public nint ConditionalPointMap;

    [FieldOffset(0x2A0)]
    [Source("element count of the tree at ConditionalPointMap")]
    public ulong ConditionalPointCount;

    [FieldOffset(0x2A8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_2A8;
}
