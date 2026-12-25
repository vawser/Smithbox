using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldMapManImp. Holds the map pieces of every loaded map block</summary>
[GameClass("CS::WorldMapManImp", Vtable = 0x2C37300, Size = 0x10350)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10350)]
public unsafe struct WorldMapMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument of 7707F0, block and area info is taken from it")]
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
    [Source("7707F0 copies it from the block count of WorldRes")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("WorldBlockMap entries of 0x1F8 bytes, function 7707F0")]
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
    [Source("7707F0 counts it up while it fills the pointer array after it")]
    public int AllAreaCount;

    /// <summary>First of the pointers to the areas of both kinds; the others follow it.</summary>
    [FieldOffset(0x58)]
    [Source("first of the pointers that 770D90, 771810 and 772A40 walk, AllAreaCount of them")]
    public nint AllAreas;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x90)]
    public int Unk_90;

    /// <summary>Not named yet. Seen: passed as rdx to 76F240.</summary>
    [FieldOffset(0x94)]
    public uint Unk_94;

    /// <summary>Allocator of the tree after it.</summary>
    [FieldOffset(0x102F0)]
    [Source("7727D0 hands the tree that starts here to 15E2CB0")]
    public nint BlockTreeAllocator;

    /// <summary>Tree of the loaded map blocks by map ID.</summary>
    [FieldOffset(0x102F8)]
    [Source("771520 walks this tree by map ID, 772A40 changes it with the blocks")]
    public nint BlockTree;

    /// <summary>Allocator of the reload list.</summary>
    [FieldOffset(0x10308)]
    [Source("771B30 passes it to 5143D0 with an entry it takes out of the reload list")]
    public nint ReloadListAllocator;

    /// <summary>Linked list of map piece models waiting to be reloaded.</summary>
    [FieldOffset(0x10310)]
    [Source("7721C0 adds a model name, 771B30 reloads them")]
    public nint ReloadModelNames;

    /// <summary>Number of models waiting to be reloaded.</summary>
    [FieldOffset(0x10318)]
    [Source("grows and shrinks with the reload list")]
    public long ReloadModelCount;

    /// <summary>Seconds until the waiting models are reloaded.</summary>
    [FieldOffset(0x10320)]
    [Source("7721C0 sets 10 when a model is added, 771F90 counts it down and lets the reload run at 0")]
    public float ReloadTimer;

    /// <summary>Number of map pieces at the last update.</summary>
    [FieldOffset(0x10324)]
    [Source("770D90 sets 0 and gives it to 76BB90, which adds up the map pieces of the blocks")]
    public int PieceCount;

    [FieldOffset(0x10340)]
    public ulong Unk_10340;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x10348)]
    public byte Unk_10348;
}
