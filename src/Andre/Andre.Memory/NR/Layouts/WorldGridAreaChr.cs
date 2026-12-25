using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldGridAreaChr. Its size isn't known: the struct ends at the last field found. Characters of a map area made of tiles, which come and go</summary>
[GameClass("CS::WorldGridAreaChr", Vtable = 0x2C1C0F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct WorldGridAreaChr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Allocator of Blocks</summary>
    [FieldOffset(0x18)]
    [Source("52A690 adds the nodes of Blocks through it (52C040)")]
    public nint BlocksAllocator;

    /// <summary>Head node of the map from map ID to the characters of the block.</summary>
    [FieldOffset(0x20)]
    [Source("52A690 looks the map ID up in it and adds a new WorldBlockChr")]
    public nint Blocks;

    /// <summary>Number of blocks in Blocks.</summary>
    [FieldOffset(0x28)]
    [Source("std::map count behind Blocks; 52A690 compares it with the most entries a map can hold before it adds a node")]
    public ulong BlockCount;
}
