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

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x90)]
    public int Unk_90;

    [FieldOffset(0x94)]
    public uint Unk_94;

    [FieldOffset(0x102F8)]
    public ulong Unk_102F8;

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

    [FieldOffset(0x10340)]
    public ulong Unk_10340;

    [FieldOffset(0x10348)]
    public byte Unk_10348;
}
