using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldMapManImp. Holds the map pieces of every loaded map block</summary>
[GameClass("CS::WorldMapManImp", Vtable = 0x38DC9B0, Size = 0x6C30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6C30)]
public unsafe struct WorldMapMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor C5E3E0 stores its argument and takes the area and block counts from it")]
    public WorldInfo* WorldRes;

    /// <summary>Number of map areas.</summary>
    [FieldOffset(0x18)]
    [Source("C5E3E0 stores it with the array after it")]
    public int AreaCount;

    /// <summary>Array of map areas.</summary>
    [FieldOffset(0x20)]
    [Source("C5E3E0 makes WorldAreaMap entries of 0x28 bytes, C5EB30 frees them")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("C5E3E0 stores it with the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("C5E3E0 makes entries of 0x188 bytes, C5EB30 frees them")]
    public WorldBlockMap* Blocks;

    /// <summary>One extra block outside the array. Always null in this game.</summary>
    [FieldOffset(0x38)]
    [Source("C5ED70, C610F0 and C5FA50 update it like the blocks of the array and C5F8F0 returns it, but the constructor C5E3E0 sets 0 and nothing else fills it")]
    public WorldBlockMap* ExtraBlock;

    /// <summary>Number of map areas made of tiles.</summary>
    [FieldOffset(0x40)]
    [Source("C5E3E0 stores it with the array after it")]
    public int GridAreaCount;

    /// <summary>Array of map areas made of tiles, which come and go.</summary>
    [FieldOffset(0x48)]
    [Source("C5E3E0 makes entries of 0x40 bytes, C5EB30 frees them")]
    public nint GridAreas;

    /// <summary>Pointers to two extra areas, for area numbers 1 and 95. They are in AllAreas too.</summary>
    [FieldOffset(0x50)]
    [Source("C5E3E0 sets both to 0 and makes an area of 0x28 bytes for each (C4F360) for area numbers 1 and 95, C5EB30 deletes them")]
    public fixed ulong ExtraAreas[2];

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x60)]
    [Source("C5E3E0 counts it, C5ED70 ends its loop with it")]
    public int AllAreaCount;

    /// <summary>First of the pointers to the areas of both kinds; the others follow it.</summary>
    [FieldOffset(0x68)]
    [Source("first of the pointers that C5ED70 and C5FA50 walk, AllAreaCount of them")]
    public nint AllAreas;

    /// <summary>Number of map pieces at the last count.</summary>
    [FieldOffset(0x6BE8)]
    [Source("C5ED70 sets it to 0 and lets C57AF0 of each block add to it")]
    public int PieceCount;

    /// <summary>Number of map pieces shown at the last count.</summary>
    [FieldOffset(0x6BEC)]
    [Source("C57AF0 adds 1 for each piece whose display groups match DisplayMask")]
    public int ShownPieceCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to C61970.</summary>
    [FieldOffset(0x6BF8)]
    public ulong Unk_6BF8;

    /// <summary>Tree of the loaded map blocks by map ID.</summary>
    [FieldOffset(0x6C00)]
    [Source("AEE690 looks a map's block up in it by map ID, C5EB30 frees it")]
    public nint BlockTree;

    /// <summary>Number of blocks in the tree.</summary>
    [FieldOffset(0x6C08)]
    [Source("C5EB30 sets it to 0 with the tree")]
    public long BlockTreeCount;

    /// <summary>Allocator of the reload list.</summary>
    [FieldOffset(0x6C10)]
    [Source("C5EB30 frees the list after it with it")]
    public nint ReloadListAllocator;

    /// <summary>Linked list of map piece models waiting to be reloaded.</summary>
    [FieldOffset(0x6C18)]
    [Source("C600A0 reloads the models in it, C5EB30 frees it")]
    public nint ReloadModelNames;

    /// <summary>Number of models waiting to be reloaded.</summary>
    [FieldOffset(0x6C20)]
    [Source("C5EB30 sets it to 0 with the list, C600A0 reads it")]
    public long ReloadModelCount;

    /// <summary>Seconds until the waiting models are reloaded.</summary>
    [FieldOffset(0x6C28)]
    [Source("C60580 sets it when a model is added, C600A0 counts it down")]
    public float ReloadTimer;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x6C2C)]
    public byte Unk_6C2C;
}
