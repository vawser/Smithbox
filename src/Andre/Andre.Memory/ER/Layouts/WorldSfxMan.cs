using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldSfxManImp</summary>
[GameClass("CS::WorldSfxManImp", Vtable = 0x2B5AB20, Size = 0x6230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6230)]
public unsafe struct WorldSfxMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World info the layout is taken from</summary>
    [FieldOffset(0x10)]
    [Source("areas and blocks are read from it in ABFE20")]
    public nint WorldInfo;

    /// <summary>Number of normal map areas</summary>
    [FieldOffset(0x18)]
    [Source("loop limit when the areas are built")]
    public int AreaCount;

    /// <summary>Effect data of the normal map areas</summary>
    [FieldOffset(0x20)]
    [Source("set to +50, elements CS::WorldAreaSfx")]
    public nint Areas;

    /// <summary>Number of map blocks</summary>
    [FieldOffset(0x28)]
    [Source("loop limit when the blocks are built")]
    public int BlockCount;

    /// <summary>Effect data of the map blocks</summary>
    [FieldOffset(0x30)]
    [Source("set to +590, elements CS::WorldBlockSfx of 78h bytes")]
    public nint Blocks;

    /// <summary>Number of open-world areas</summary>
    [FieldOffset(0x38)]
    [Source("loop limit when the grid areas are built")]
    public int GridAreaCount;

    /// <summary>Effect data of the open-world areas</summary>
    [FieldOffset(0x40)]
    [Source("set to +5F90, elements CS::WorldGridAreaSfx of 40h bytes")]
    public nint GridAreas;

    /// <summary>Pointers to all areas, dungeon and open field</summary>
    [FieldOffset(0x6110)]
    [Source("AC04D0 and AC0760 walk it up to AllAreaCount")]
    public fixed ulong AllAreas[34];

    /// <summary>Number of pointers in the list of all areas at +6110</summary>
    [FieldOffset(0x6220)]
    [Source("incremented for each normal and grid area")]
    public int AllAreaCount;
}
