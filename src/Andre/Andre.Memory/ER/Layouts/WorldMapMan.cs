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

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x19F50)]
    public ulong Unk_19F50;

    [FieldOffset(0x19F58)]
    public ulong Unk_19F58;

    [FieldOffset(0x19F68)]
    public ulong Unk_19F68;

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

    [FieldOffset(0x19FA8)]
    public byte Unk_19FA8;
}
