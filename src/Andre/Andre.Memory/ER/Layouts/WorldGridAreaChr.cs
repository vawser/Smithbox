using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldGridAreaChr. Characters of a map area made of tiles, which come and go</summary>
[GameClass("CS::WorldGridAreaChr", Vtable = 0x2A51800, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct WorldGridAreaChr
{
    [FieldOffset(0x0)]
    public WorldAreaChrBase Base;

    /// <summary>World information of the map area, the same as in the base</summary>
    [FieldOffset(0x10)]
    [Source("constructor 5196D0 stores the argument it also gives to the base")]
    public nint BlocksAreaInfo;

    /// <summary>Allocator of Blocks</summary>
    [FieldOffset(0x18)]
    [Source("519960 adds the nodes of Blocks through it")]
    public nint BlocksAllocator;

    /// <summary>Head node of the map from map ID to the characters of the block</summary>
    [FieldOffset(0x20)]
    [Source("519960 looks the map ID up in it and adds a new WorldBlockChr")]
    public nint Blocks;

    /// <summary>Number of blocks in Blocks</summary>
    [FieldOffset(0x28)]
    [Source("constructor 5196D0 clears it with the new map")]
    public ulong BlockCount;
}
