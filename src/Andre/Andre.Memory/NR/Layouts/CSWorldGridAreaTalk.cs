using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGridAreaTalk. Its size isn't known: the struct ends at the last field found. Talk data of a map area made of tiles, which come and go</summary>
[GameClass("CS::CSWorldGridAreaTalk", Vtable = 0x2CDF270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSWorldGridAreaTalk
{
    [FieldOffset(0x0)]
    public CSWorldAreaTalkBase Base;

    /// <summary>World information of the map area, the same as in the base</summary>
    [FieldOffset(0x78)]
    [Source("constructor FE9D90 stores the argument it also gives to the base")]
    public nint BlocksAreaInfo;

    /// <summary>Allocator of Blocks</summary>
    [FieldOffset(0x80)]
    [Source("constructor FE9D90 sets it for the new map")]
    public nint BlocksAllocator;

    /// <summary>Head node of the map from map ID to the talk data of the block</summary>
    [FieldOffset(0x88)]
    [Source("constructor FE9D90 makes the head node; FEA2F0 walks it")]
    public nint Blocks;

    /// <summary>Number of blocks in Blocks</summary>
    [FieldOffset(0x90)]
    [Source("constructor FE9D90 clears it with the new map")]
    public ulong BlockCount;
}
