using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldSfxManImp. Holds the effects that the maps place in the world</summary>
[GameClass("CS::WorldSfxManImp", Vtable = 0x3A46EB0, Size = 0x3290)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3290)]
public unsafe struct WorldSfxMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World info the layout is taken from</summary>
    [FieldOffset(0x10)]
    [Source("areas and blocks are read from it in 1217990")]
    public nint WorldInfo;

    /// <summary>Number of normal map areas</summary>
    [FieldOffset(0x18)]
    [Source("loop limit when 1217990 builds the areas")]
    public int AreaCount;

    /// <summary>Effect data of the normal map areas</summary>
    [FieldOffset(0x20)]
    [Source("1217990 points it to +60, elements CS::WorldAreaSfx")]
    public nint Areas;

    /// <summary>Number of map blocks</summary>
    [FieldOffset(0x28)]
    [Source("loop limit when 1217990 builds the blocks")]
    public int BlockCount;

    /// <summary>Effect data of the map blocks</summary>
    [FieldOffset(0x30)]
    [Source("1217990 points it to +420, elements CS::WorldBlockSfx of A0h bytes")]
    public nint Blocks;

    /// <summary>Number of open-world areas</summary>
    [FieldOffset(0x38)]
    [Source("loop limit when 1217990 builds the grid areas")]
    public int GridAreaCount;

    /// <summary>Effect data of the open-world areas</summary>
    [FieldOffset(0x40)]
    [Source("1217990 points it to +2C20, elements CS::WorldGridAreaSfx")]
    public nint GridAreas;

    /// <summary>Not named yet. Seen: set to a new object of 30h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::WorldSfxManImp+48.</summary>
    [FieldOffset(0x48)]
    public WorldSfxMan_48* Unk_48;

    /// <summary>Pointers to all areas, dungeon and open field</summary>
    [FieldOffset(0x3120)]
    [Source("1218790 and 1218930 walk it up to AllAreaCount")]
    public fixed ulong AllAreas[42];

    /// <summary>Number of pointers in AllAreas</summary>
    [FieldOffset(0x3270)]
    [Source("1217990 raises it for each normal and grid area")]
    public int AllAreaCount;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0x3274)]
    public byte Unk_3274;
}
