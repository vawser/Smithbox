using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldAreaChr. Its size isn't known: the struct ends at the last field found. Characters of a map area with a fixed number of blocks</summary>
[GameClass("CS::WorldAreaChr", Vtable = 0x2C1BEB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct WorldAreaChr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area, the same as in the base.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 527450 stores the argument it also gives to the base")]
    public nint BlocksAreaInfo;

    /// <summary>Number of entries in Blocks.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 527450 stores it; 527510 loops to it")]
    public int BlockCount;

    /// <summary>Characters of the blocks of the area, one block after the other.</summary>
    [FieldOffset(0x20)]
    [Source("527510 goes through it in steps of 128h")]
    public WorldBlockChr* Blocks;
}
