using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldAreaChr. Characters of a map area with a fixed number of blocks</summary>
[GameClass("CS::WorldAreaChr", Vtable = 0x2A511C0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct WorldAreaChr
{
    [FieldOffset(0x0)]
    public WorldAreaChrBase Base;

    /// <summary>World information of the map area, the same as in the base</summary>
    [FieldOffset(0x10)]
    [Source("constructor 5162F0 stores the argument it also gives to the base")]
    public nint BlocksAreaInfo;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x18)]
    [Source("constructor 5162F0 stores it")]
    public int BlockCount;

    /// <summary>Characters of the blocks of the area, one block after the other</summary>
    [FieldOffset(0x20)]
    [Source("constructor 5162F0 stores it; the blocks lie in steps of 160h")]
    public WorldBlockChr* Blocks;
}
