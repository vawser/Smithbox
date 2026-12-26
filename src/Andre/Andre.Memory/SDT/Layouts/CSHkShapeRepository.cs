using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkShapeRepositoryImp. Shares character capsules, so characters of the same size use one Havok shape</summary>
[GameClass("NS_SPRJ::CSHkShapeRepositoryImp", Vtable = 0x2B83598, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSHkShapeRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the map from size to shape</summary>
    [FieldOffset(0x8)]
    [Source("std::map, key made of the sizes in 1053830")]
    public nint ShapeMapAllocator;

    /// <summary>Head node of the map</summary>
    [FieldOffset(0x10)]
    [Source("\"not found\" node in 1053830")]
    public nint ShapeMapHead;

    /// <summary>Number of shared shapes</summary>
    [FieldOffset(0x18)]
    [Source("count of that map, cleared by constructor 10533E0")]
    public long ShapeCount;

    /// <summary>Page of the debug menu that lists the shapes</summary>
    [FieldOffset(0x20)]
    [Source("1054600 fills the page \"HKShape\"")]
    public nint DebugMenu;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x28)]
    public byte Unk_28;
}
