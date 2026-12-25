using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSShareClearDataPointManImp. Its size isn't known: the struct ends at the last field found. Points in the maps where data of other players' victories is shown.</summary>
[GameClass("CS::CSShareClearDataPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct CSShareClearDataPointMan
{
    [FieldOffset(0x0)]
    [Source("first member of the tree at PointMap")]
    public nint PointMapAllocator;

    /// <summary>Head of a tree map from the packed map ID to a point.</summary>
    [FieldOffset(0x8)]
    [Source("BFA190 goes through the MSB points of region type 56 in it; BF9C70 removes those of a map")]
    public nint PointMap;

    [FieldOffset(0x10)]
    [Source("element count of the tree at PointMap")]
    public ulong PointCount;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x248)]
    [Source("first member of the vector at 250")]
    public nint UsedPointsAllocator;

    /// <summary>Points that are in use.</summary>
    [FieldOffset(0x250)]
    [Source("BF9C70 takes the point of a removed map out")]
    public nint UsedPointsBegin;

    [FieldOffset(0x258)]
    [Source("end of the vector that starts at UsedPointsBegin")]
    public nint UsedPointsEnd;

    [FieldOffset(0x260)]
    [Source("vector end of storage")]
    public nint UsedPointsCapacityEnd;
}
