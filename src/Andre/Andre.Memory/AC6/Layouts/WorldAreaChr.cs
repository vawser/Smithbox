using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldAreaChr. Characters of a map area with a fixed number of blocks</summary>
[GameClass("CS::WorldAreaChr", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct WorldAreaChr
{
    /// <summary>inferred: descriptions of the blocks of the area</summary>
    [FieldOffset(0x10)]
    [Source("constructor 96FE50 stores its argument (5967197)")]
    public nint BlockInfos;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x18)]
    [Source("constructor 96FE50 stores its argument (5967197)")]
    public int BlockCount;

    /// <summary>Characters of the blocks of the area, one block after the other</summary>
    [FieldOffset(0x20)]
    [Source("constructor 96FE50 stores it (5967197); the entries lie in steps of 170h, as 9793D0 computes")]
    public WorldBlockChr* Blocks;
}
