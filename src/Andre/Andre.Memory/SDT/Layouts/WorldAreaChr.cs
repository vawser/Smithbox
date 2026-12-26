using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldAreaChr. Characters of one map area</summary>
[GameClass("NS_SPRJ::WorldAreaChr", Vtable = 0x2A2E790, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct WorldAreaChr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor A3ED00 stores its argument; the character manager A46B80 passes the entry of the area")]
    public nint AreaInfo;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x10)]
    [Source("constructor A3ED00 stores it")]
    public int BlockCount;

    /// <summary>Characters of the blocks of the area, one block after the other</summary>
    [FieldOffset(0x18)]
    [Source("constructor A3ED00 stores it")]
    public WorldBlockChr* Blocks;
}
