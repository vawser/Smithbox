using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldInfo. Its size isn't known: the struct ends at the last field found. Areas and blocks of the maps the game knows about</summary>
[GameClass("CS::WorldInfo", Vtable = 0x2A82BE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct WorldInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of legacy map areas.</summary>
    [FieldOffset(0x8)]
    [Source("counts the array after it")]
    public int AreaCount;

    /// <summary>Array of legacy map areas.</summary>
    [FieldOffset(0x10)]
    [Source("entries of 0x50 bytes")]
    public nint Areas;

    /// <summary>Number of open world areas.</summary>
    [FieldOffset(0x18)]
    [Source("counts the array after it")]
    public int GridAreaCount;

    /// <summary>Array of open world areas.</summary>
    [FieldOffset(0x20)]
    [Source("entries of 0xE0 bytes")]
    public nint GridAreas;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x28)]
    [Source("counts the pointer array after it")]
    public int AllAreaCount;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x140)]
    [Source("counts the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x148)]
    [Source("entries of 0xE0 bytes")]
    public nint Blocks;
}
