using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGroupPlacementPointManImp. Its size isn't known: the struct ends at the last field found. Keeps the points of the loaded map blocks around which groups are placed</summary>
[GameClass("CS::CSGroupPlacementPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C0)]
public unsafe struct CSGroupPlacementPointMan
{
    /// <summary>Allocator of PointMap</summary>
    [FieldOffset(0x0)]
    [Source("A72A30 and A723C0 free the nodes of PointMap through it")]
    public nint PointMapAllocator;

    /// <summary>Head node of the map from map block to its placement points</summary>
    [FieldOffset(0x8)]
    [Source("A734E0 finds the points of a block in it, A73810 walks it")]
    public nint PointMap;

    /// <summary>Number of nodes in PointMap</summary>
    [FieldOffset(0x10)]
    [Source("A723C0 counts it up with a new node, A74590 down with a removed one")]
    public ulong PointMapCount;

    /// <summary>Allocator of ActivePointsBegin</summary>
    [FieldOffset(0x18)]
    [Source("A72A30 frees ActivePointsBegin through it")]
    public nint ActivePointsAllocator;

    /// <summary>Second list with some of the points, 8 bytes each</summary>
    [FieldOffset(0x20)]
    [Source("inferred: A734E0 and A73810 take a point out of it before the point is freed; no function that fills it was found")]
    public nint ActivePointsBegin;

    /// <summary>End of the entries in ActivePointsBegin</summary>
    [FieldOffset(0x28)]
    [Source("A734E0 and A73810 lower it when a point is taken out")]
    public nint ActivePointsEnd;

    /// <summary>End of the memory of ActivePointsBegin</summary>
    [FieldOffset(0x30)]
    [Source("A72A30 clears it when the list is freed")]
    public nint ActivePointsCapacityEnd;

    [FieldOffset(0x50)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x278)]
    public byte Unk_278;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x279)]
    public byte Unk_279;

    [FieldOffset(0x280)]
    public DLHybridStr_1_7_DLCodedStr_1 DLHybridStr_1_7_DLCodedStr_1;
}
