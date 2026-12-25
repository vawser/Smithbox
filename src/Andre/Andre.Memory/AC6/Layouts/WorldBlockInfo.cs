using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldBlockInfo. One map block the game knows about</summary>
[GameClass("CS::WorldBlockInfo", Vtable = 0x38AA740, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct WorldBlockInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Map ID of the block.</summary>
    [FieldOffset(0x8)]
    [Source("constructor B75B80 stores it")]
    public int MapId;

    /// <summary>Map area the block belongs to.</summary>
    [FieldOffset(0x18)]
    [Source("constructor B75B80 stores its argument")]
    public WorldAreaInfo* AreaInfo;

    /// <summary>Place of the block in the list of all blocks.</summary>
    [FieldOffset(0x38)]
    [Source("constructor B75B80 stores its argument; B35CB0 takes it over as the index of the player's block")]
    public int Index;

    /// <summary>Map ID without the parts that only tell versions of the same block apart.</summary>
    [FieldOffset(0x3C)]
    [Source("constructor B75B80 works it out from the map ID with C4C450; B3FFF0 finds blocks by it")]
    public int LogicalMapId;

    /// <summary>Place of the block in its area.</summary>
    [FieldOffset(0x40)]
    [Source("constructor B75B80 stores it")]
    public int IndexInArea;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;
}
