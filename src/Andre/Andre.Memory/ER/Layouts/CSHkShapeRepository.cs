using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkShapeRepositoryImp. Shares character capsules, so characters of the same size use one Havok shape</summary>
[GameClass("CS::CSHkShapeRepositoryImp", Vtable = 0x2B97AC0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSHkShapeRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the map from size to shape</summary>
    [FieldOffset(0x8)]
    [Source("std::map, key made of the sizes in C66C60")]
    public nint ShapeMapAllocator;

    /// <summary>Head node of the map</summary>
    [FieldOffset(0x10)]
    [Source("\"not found\" node in C66C60")]
    public nint ShapeMapHead;

    /// <summary>Number of shapes in the map</summary>
    [FieldOffset(0x18)]
    [Source("count of the std::map")]
    public long ShapeCount;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x28)]
    public byte Unk_28;
}
