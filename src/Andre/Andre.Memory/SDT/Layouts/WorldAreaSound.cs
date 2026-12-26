using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldAreaSound. Sounds of one map area</summary>
[GameClass("NS_SPRJ::WorldAreaSound", Vtable = 0x29EDAD0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct WorldAreaSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Info of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor 8A5960 stores its argument, the entry of the world layout")]
    public nint AreaInfo;

    /// <summary>Number of blocks of the area</summary>
    [FieldOffset(0x10)]
    [Source("8A5B10 and 8A5A60 loop over +18 with it")]
    public int BlockCount;

    /// <summary>First of the area's blocks</summary>
    [FieldOffset(0x18)]
    [Source("constructor 8A5960; entries of 78h bytes, WorldBlockSound")]
    public nint Blocks;
}
