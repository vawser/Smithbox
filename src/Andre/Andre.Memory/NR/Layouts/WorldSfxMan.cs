using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldSfxManImp</summary>
[GameClass("CS::WorldSfxManImp", Vtable = 0x2C81DE8, Size = 0x47A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x47A0)]
public unsafe struct WorldSfxMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World info the layout is taken from</summary>
    [FieldOffset(0x10)]
    [Source("areas and blocks are read from it in BF3FA0")]
    public nint WorldInfo;

    /// <summary>Number of normal map areas</summary>
    [FieldOffset(0x18)]
    [Source("loop limit when the areas are built")]
    public int AreaCount;

    /// <summary>Effect data of the normal map areas</summary>
    [FieldOffset(0x20)]
    [Source("BF3FEA points it to +50")]
    public nint Areas;

    /// <summary>Number of map blocks</summary>
    [FieldOffset(0x28)]
    [Source("loop limit when the blocks are built")]
    public int BlockCount;

    /// <summary>Effect data of the map blocks</summary>
    [FieldOffset(0x30)]
    [Source("BF3FF7 points it to +410")]
    public nint Blocks;

    /// <summary>Number of open-world areas</summary>
    [FieldOffset(0x38)]
    [Source("BF4000; loop limit when the grid areas are built")]
    public int GridAreaCount;

    /// <summary>Effect data of the open-world areas</summary>
    [FieldOffset(0x40)]
    [Source("BF4003 points it to +4410")]
    public nint GridAreas;

    /// <summary>Pointers to all areas, dungeon and open field</summary>
    [FieldOffset(0x4690)]
    [Source("BF3FA0 clears F0h bytes and fills it, up to AllAreaCount at +4780")]
    public fixed ulong AllAreas[30];

    /// <summary>Number of pointers in the list of all areas at +4690</summary>
    [FieldOffset(0x4780)]
    [Source("BF40BE and BF4184 raise it for each normal and grid area")]
    public int AllAreaCount;

    /// <summary>Effect data of the area that was last searched for</summary>
    [FieldOffset(0x4788)]
    [Source("BF46F0 looks here first and stores the area it found in the list at +4690")]
    public nint LastFoundArea;
}
