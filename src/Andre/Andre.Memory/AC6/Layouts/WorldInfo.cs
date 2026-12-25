using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldInfo. Its size isn't known: the struct ends at the last field found. Areas and blocks of the maps the game knows about</summary>
[GameClass("CS::WorldInfo", Vtable = 0x38AB940)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct WorldInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of map areas.</summary>
    [FieldOffset(0x8)]
    [Source("B801C0 and B80680 end their loops over the array after it with it")]
    public int AreaCount;

    /// <summary>Array of map areas.</summary>
    [FieldOffset(0x10)]
    [Source("B80680 walks it in steps of 0x50 bytes")]
    public WorldAreaInfo* Areas;

    /// <summary>Number of map areas made of tiles.</summary>
    [FieldOffset(0x18)]
    [Source("B80910 ends its loop over the array after it with it")]
    public int GridAreaCount;

    /// <summary>Array of map areas made of tiles, which come and go.</summary>
    [FieldOffset(0x20)]
    [Source("B80910 walks it in steps of 0xC8 bytes")]
    public WorldGridAreaInfo* GridAreas;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x38)]
    [Source("B7F8C0 counts it up for each pointer it stores after it")]
    public int AllAreaCount;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x190)]
    [Source("B801C0 ends its loop over the array after it with it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x198)]
    [Source("B801C0 walks it in steps of 0xB0 bytes")]
    public WorldBlockInfo* Blocks;
}
