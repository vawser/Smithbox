using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGridAreaAi. AI data of a map area made of tiles, which come and go</summary>
[GameClass("CS::CSWorldGridAreaAi", Vtable = 0x2A297D8, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSWorldGridAreaAi
{
    [FieldOffset(0x0)]
    public CSWorldAreaAiBase Base;

    /// <summary>World information of the map area, the same as in the base</summary>
    [FieldOffset(0x20)]
    [Source("constructor 387BD0 stores the argument it also gives to the base")]
    public nint BlocksAreaInfo;

    /// <summary>Allocator of Blocks</summary>
    [FieldOffset(0x28)]
    [Source("387770 frees the nodes of Blocks through it")]
    public nint BlocksAllocator;

    /// <summary>Head node of the map from map ID to the AI data of the block</summary>
    [FieldOffset(0x30)]
    [Source("388400 makes a CSWorldBlockAi and adds it under its map ID")]
    public nint Blocks;

    /// <summary>Number of blocks in Blocks</summary>
    [FieldOffset(0x38)]
    [Source("387770 clears it with the map")]
    public ulong BlockCount;

    [FieldOffset(0x40)]
    public CSTeamAi* TeamAi;
}
