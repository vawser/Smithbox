using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBlockSound</summary>
[GameClass("CS::WorldBlockSound", Vtable = 0x2B5E2D0, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct WorldBlockSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Info of the map block the sounds belong to</summary>
    [FieldOffset(0x8)]
    [Source("constructor ADFC20 stores its argument")]
    public nint BlockInfo;

    /// <summary>ID of the map block</summary>
    [FieldOffset(0x18)]
    [Source("constructor ADFC20 stores it, converted by 1B76E0")]
    public int BlockId;

    /// <summary>Draw groups the sounds of the block are checked against</summary>
    [FieldOffset(0x1C)]
    [Source("inferred: AE0F50 passes the 32 bytes to ADEBE0, which tests them with each sound's own by 1DBC70")]
    public fixed uint DrawGroups[8];

    /// <summary>Number of sounds in Sounds</summary>
    [FieldOffset(0x3C)]
    [Source("AE0620 counts the sound points of the block")]
    public int SoundCount;

    /// <summary>Sounds placed on the block by the map</summary>
    [FieldOffset(0x40)]
    [Source("AE0620 fills it, entries of D0h bytes; AE0F50 updates each")]
    public nint Sounds;

    /// <summary>Allocator of the list at ExtraSoundListHead</summary>
    [FieldOffset(0x48)]
    [Source("AE0F50 frees list nodes with it")]
    public nint ExtraSoundListAllocator;

    /// <summary>Head node of the list of sounds added while playing</summary>
    [FieldOffset(0x50)]
    [Source("AE0F50 walks it, updates each sound and removes the finished ones")]
    public nint ExtraSoundListHead;

    /// <summary>Number of sounds added while playing</summary>
    [FieldOffset(0x58)]
    [Source("AE0F50 lowers it for each finished sound")]
    public long ExtraSoundCount;

    /// <summary>Number of entries in EntityIds</summary>
    [FieldOffset(0x60)]
    [Source("AE05B0 uses it as the upper end of its binary search")]
    public int EntityIdCount;

    /// <summary>Table that finds a sound of the block by entity ID</summary>
    [FieldOffset(0x68)]
    [Source("AE05B0 searches it, sorted entries of 10h bytes: entity ID and sound handle; AE0620 fills it")]
    public nint EntityIds;
}
