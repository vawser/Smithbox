using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldPointManImp. Holds the points and regions of every loaded map block</summary>
[GameClass("NS_SPRJ::WorldPointManImp", Vtable = 0x29ECD90, Size = 0xBC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBC0)]
public unsafe struct WorldPointMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 89FEE0 stores its argument")]
    public WorldRes* WorldRes;

    /// <summary>Number of map areas.</summary>
    [FieldOffset(0x18)]
    [Source("89FEE0 counts the array after it")]
    public int AreaCount;

    /// <summary>Array of map areas.</summary>
    [FieldOffset(0x20)]
    [Source("89FEE0 makes entries of 20h bytes")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("89FEE0 counts the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("89FEE0 makes WorldBlockPoint entries of 30h bytes")]
    public nint Blocks;
}
