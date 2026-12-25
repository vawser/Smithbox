using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGroupPlacementPointManImp. Its size isn't known: the struct ends at the last field found. Keeps the points of the loaded map blocks around which groups are placed</summary>
[GameClass("CS::CSGroupPlacementPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x27A)]
public unsafe struct CSGroupPlacementPointMan
{
    /// <summary>Allocator of PointMap</summary>
    [FieldOffset(0x0)]
    [Source("B99060 frees the nodes of PointMap through it")]
    public nint PointMapAllocator;

    /// <summary>Head node of the map from map block to its placement points</summary>
    [FieldOffset(0x8)]
    [Source("update B988D0 walks and cleans it; 5399019 finds the points of a block that is unloaded")]
    public nint PointMap;

    /// <summary>Points in use, 8 bytes each</summary>
    [FieldOffset(0x20)]
    [Source("update B988D0 takes a point out of it before the point is freed")]
    public nint ActivePointsBegin;

    /// <summary>End of the entries in ActivePointsBegin</summary>
    [FieldOffset(0x28)]
    [Source("update B988D0 lowers it when a point is taken out")]
    public nint ActivePointsEnd;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x278)]
    public byte Unk_278;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x279)]
    public byte Unk_279;
}
