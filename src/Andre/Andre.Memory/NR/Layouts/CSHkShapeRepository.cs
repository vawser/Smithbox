using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkShapeRepositoryImp. Shares character capsules, so characters of the same size use one Havok shape</summary>
[GameClass("CS::CSHkShapeRepositoryImp", Vtable = 0x2C9EBC8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSHkShapeRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the map from size to shape</summary>
    [FieldOffset(0x8)]
    [Source("DA0910 passes it as the map that new shapes are added to")]
    public nint ShapeMapAllocator;

    /// <summary>Head node of the map</summary>
    [FieldOffset(0x10)]
    [Source("\"not found\" node in DA0910 (DA0A03)")]
    public nint ShapeMapHead;

    /// <summary>Number of shapes in the map</summary>
    [FieldOffset(0x18)]
    [Source("count of the map, compared with the limit in DA0AFD")]
    public long ShapeCount;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x28)]
    public byte Unk_28;
}
