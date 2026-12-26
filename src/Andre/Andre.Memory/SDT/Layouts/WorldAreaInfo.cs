using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldAreaInfo. One map area</summary>
[GameClass("NS_SPRJ::WorldAreaInfo", Vtable = 0x29DAAD0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct WorldAreaInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of the area in the top byte, as in m11.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 8184E0 stores it; its top byte is the area number")]
    public int AreaId;

    /// <summary>Owner of all areas.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 8184E0 stores it")]
    public WorldInfo* World;

    /// <summary>Number of the area among all areas.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 8184E0 stores it; debug text WorldAreaIdx")]
    public int Index;

    /// <summary>Number of the area's first map block.</summary>
    [FieldOffset(0x1C)]
    [Source("constructor 8184E0 stores it")]
    public int FirstBlock;

    /// <summary>Number of map blocks in the area.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 8184E0 stores it")]
    public int BlockCount;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
