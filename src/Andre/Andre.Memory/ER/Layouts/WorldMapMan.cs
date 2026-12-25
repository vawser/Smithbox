using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldMapManImp. Holds the map pieces of every loaded map block</summary>
[GameClass("CS::WorldMapManImp", Vtable = 0x2A94A88, Size = 0x19FB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19FB0)]
public unsafe struct WorldMapMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument, block and area info is taken from it")]
    public nint WorldRes;

    /// <summary>Number of legacy map areas.</summary>
    [FieldOffset(0x18)]
    [Source("counts the array after it")]
    public int AreaCount;

    /// <summary>Array of legacy map areas.</summary>
    [FieldOffset(0x20)]
    [Source("WorldAreaMap entries of 0x28 bytes")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("counts the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("WorldBlockMap entries of 0x220 bytes")]
    public nint Blocks;

    /// <summary>Extra block that holds the distant world.</summary>
    [FieldOffset(0x38)]
    [Source("built once on its own and kept out of the block list")]
    public WorldBlockMap* DistantBlock;

    /// <summary>Number of open world areas.</summary>
    [FieldOffset(0x40)]
    [Source("counts the array after it")]
    public int GridAreaCount;

    /// <summary>Array of open world areas.</summary>
    [FieldOffset(0x48)]
    [Source("WorldGridAreaMap entries of 0x40 bytes")]
    public nint GridAreas;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x50)]
    [Source("counts the pointer array after it")]
    public int AllAreaCount;

    /// <summary>First of the pointers to the areas of both kinds; the others follow it.</summary>
    [FieldOffset(0x58)]
    [Source("first of the pointers that 732280, 732850 and 7327D0 walk, AllAreaCount of them")]
    public nint AllAreas;

    /// <summary>Allocator of the tree after it.</summary>
    [FieldOffset(0x19F50)]
    [Source("732040 frees the tree after it with it")]
    public nint BlockTreeAllocator;

    /// <summary>Tree of the loaded map blocks by map ID.</summary>
    [FieldOffset(0x19F58)]
    [Source("732490 looks a map's block up in it by map ID")]
    public nint BlockTree;

    /// <summary>Number of blocks in the tree.</summary>
    [FieldOffset(0x19F60)]
    [Source("732040 sets it to 0 with the tree")]
    public long BlockTreeCount;

    /// <summary>Allocator of the reload list.</summary>
    [FieldOffset(0x19F68)]
    [Source("732040 frees the list after it with it")]
    public nint ReloadListAllocator;

    /// <summary>Linked list of map piece models waiting to be reloaded.</summary>
    [FieldOffset(0x19F70)]
    [Source("the FLVER resource factory adds names, update reloads them")]
    public nint ReloadModelNames;

    /// <summary>Number of models waiting to be reloaded.</summary>
    [FieldOffset(0x19F78)]
    [Source("grows and shrinks with the reload list")]
    public long ReloadModelCount;

    /// <summary>Seconds until the waiting models are reloaded.</summary>
    [FieldOffset(0x19F80)]
    [Source("set to 10 when a model is added, update counts it down")]
    public float ReloadTimer;

    /// <summary>Number of map pieces at the last update.</summary>
    [FieldOffset(0x19F84)]
    [Source("732280 sets 0 and gives it to 72A230, which adds up the map pieces of the blocks")]
    public int PieceCount;

    /// <summary>Pieces that should be loaded in the block that was updated last; not a sum over the blocks.</summary>
    [FieldOffset(0x19F88)]
    [Source("732280 gives it to 72A230 for each block, which stores the block's WantedCount in it")]
    public int WantedPieceCount;

    /// <summary>How many of them were finished.</summary>
    [FieldOffset(0x19F8C)]
    [Source("732280 gives it to 72A230 for each block, which stores the block's WantedFinishedCount in it")]
    public int FinishedPieceCount;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x19FA8)]
    public byte Unk_19FA8;
}
