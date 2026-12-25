using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldBlockSound. Sounds, sound regions and rooms of one map block</summary>
[GameClass("CS::WorldBlockSound", Vtable = 0x3A4F8A0, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct WorldBlockSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Info of the map block the sounds belong to</summary>
    [FieldOffset(0x8)]
    [Source("argument of the constructor 12523D0")]
    public nint BlockInfo;

    /// <summary>Sound data of the area the block is in</summary>
    [FieldOffset(0x10)]
    [Source("second argument of the constructor 12523D0")]
    public nint AreaSound;

    /// <summary>ID of the map block</summary>
    [FieldOffset(0x18)]
    [Source("12523D0 fills it from the block info")]
    public int BlockId;

    /// <summary>Number of sounds in Sounds</summary>
    [FieldOffset(0x40)]
    [Source("1256620 compares a sound's index with it")]
    public int SoundCount;

    /// <summary>Sounds placed on the block by the map</summary>
    [FieldOffset(0x48)]
    [Source("1256620 indexes it, A8h bytes per sound")]
    public nint Sounds;

    /// <summary>Allocator of the list at ExtraSoundListHead</summary>
    [FieldOffset(0x50)]
    [Source("12526F0 frees the nodes of the list with it")]
    public nint ExtraSoundListAllocator;

    /// <summary>Sentinel node of the list of sounds that were added while the block was loaded</summary>
    [FieldOffset(0x58)]
    [Source("12526F0 walks it and frees each sound")]
    public nint ExtraSoundListHead;

    /// <summary>Number of sounds added while the block was loaded</summary>
    [FieldOffset(0x60)]
    [Source("12526F0 clears it with the list")]
    public long ExtraSoundCount;

    /// <summary>Number of entries in EntityIds</summary>
    [FieldOffset(0x68)]
    [Source("1252FD0 searches the table up to it")]
    public int EntityIdCount;

    /// <summary>Table that finds a sound of the block by entity ID</summary>
    [FieldOffset(0x70)]
    [Source("1252FD0 does a binary search in it, 18h bytes per entry")]
    public nint EntityIds;
}
