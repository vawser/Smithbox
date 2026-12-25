using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldAreaInfo. Its size isn't known: the struct ends at the last field found. One map area with a fixed set of blocks</summary>
[GameClass("CS::WorldAreaInfo", Vtable = 0x38A1A28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct WorldAreaInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Place of the area in the list.</summary>
    [FieldOffset(0x38)]
    [Source("constructor B3F540 stores its argument")]
    public int Index;

    /// <summary>Place of the area's first block in the list of all blocks.</summary>
    [FieldOffset(0x3C)]
    [Source("constructor B3F540 stores its argument beside the count after it")]
    public int FirstBlockIndex;

    /// <summary>Number of blocks in the area.</summary>
    [FieldOffset(0x40)]
    [Source("constructor B3F540 stores it")]
    public int BlockCount;

    /// <summary>The area's blocks, one entry after the other.</summary>
    [FieldOffset(0x48)]
    [Source("constructor B3F540 stores its argument")]
    public WorldBlockInfo* Blocks;
}
