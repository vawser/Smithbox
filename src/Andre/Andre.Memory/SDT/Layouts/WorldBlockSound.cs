using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldBlockSound. Sounds placed on one map block</summary>
[GameClass("NS_SPRJ::WorldBlockSound", Vtable = 0x29EDC78, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct WorldBlockSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Info of the map block the sounds belong to</summary>
    [FieldOffset(0x8)]
    [Source("constructor 8A5BE0 stores its argument")]
    public nint BlockInfo;

    /// <summary>Area the block belongs to</summary>
    [FieldOffset(0x10)]
    [Source("8A88D0 passes the entry of +20 of the manager")]
    public WorldAreaSound* Area;

    /// <summary>Map ID of the block</summary>
    [FieldOffset(0x18)]
    [Source("8A5BE0 takes the map ID from the block info by 651960")]
    public int BlockId;

    /// <summary>Draw groups the sounds of the block are checked against</summary>
    [FieldOffset(0x20)]
    [Source("8A4950 checks the display groups of a sound's part against it (85D8C0)")]
    public fixed uint DrawGroups[8];

    /// <summary>Map layers that are on, one bit each</summary>
    [FieldOffset(0x40)]
    [Source("8A4950 lets a sound play only when it shares a bit with it (C43670)")]
    public uint ActiveLayers;

    /// <summary>Number of sounds in Sounds</summary>
    [FieldOffset(0x44)]
    [Source("8A6100 counts the sound points of the block")]
    public int SoundCount;

    /// <summary>Sounds placed on the block by the map</summary>
    [FieldOffset(0x48)]
    [Source("8A6100 fills it; 8A6810 updates each entry of C8h bytes")]
    public nint Sounds;

    /// <summary>Allocator of the list at ExtraSoundListHead</summary>
    [FieldOffset(0x50)]
    [Source("8A6810 frees list nodes with it")]
    public nint ExtraSoundListAllocator;

    /// <summary>Head node of the list of sounds added while playing</summary>
    [FieldOffset(0x58)]
    [Source("8A6810 walks it, updates each sound and removes the finished ones")]
    public nint ExtraSoundListHead;

    /// <summary>Number of sounds added while playing</summary>
    [FieldOffset(0x60)]
    [Source("8A6810 lowers it for each finished sound")]
    public long ExtraSoundCount;

    /// <summary>Number of entries in EntityIds</summary>
    [FieldOffset(0x68)]
    [Source("8A6700 clears it with the table at +70")]
    public int EntityIdCount;

    /// <summary>Table that finds a sound of the block by entity ID</summary>
    [FieldOffset(0x70)]
    [Source("8A6700 frees it when the block is unloaded")]
    public nint EntityIds;
}
