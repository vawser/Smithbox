using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldAreaSfx. Effects of one map area</summary>
[GameClass("NS_SPRJ::WorldAreaSfx", Vtable = 0x29ECFD0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct WorldAreaSfx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Info of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor 8A14B0 stores its argument, the entry of the world layout")]
    public nint AreaInfo;

    /// <summary>Number of blocks of the area</summary>
    [FieldOffset(0x10)]
    [Source("8A3700 loops over +18 with it")]
    public int BlockCount;

    /// <summary>First of the area's blocks</summary>
    [FieldOffset(0x18)]
    [Source("constructor 8A14B0; entries of 90h bytes, WorldBlockSfx")]
    public nint Blocks;
}
