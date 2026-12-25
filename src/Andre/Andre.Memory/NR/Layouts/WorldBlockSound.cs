using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldBlockSound</summary>
[GameClass("CS::WorldBlockSound", Vtable = 0x2C83768, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct WorldBlockSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Info of the map block the sounds belong to</summary>
    [FieldOffset(0x8)]
    [Source("C1A140 stores its argument and reads the block's ID from it")]
    public nint BlockInfo;

    /// <summary>ID of the map block</summary>
    [FieldOffset(0x18)]
    [Source("C1A140 stores it, converted by 6772B0")]
    public int BlockId;

    /// <summary>Number of sounds in Sounds</summary>
    [FieldOffset(0x3C)]
    [Source("C1B270 counts through it; C1CDD0 checks an index against it")]
    public int SoundCount;

    /// <summary>Sounds placed on the block by the map</summary>
    [FieldOffset(0x40)]
    [Source("C1B270 frees entries of D0h bytes; C1CDD0 takes one by index")]
    public nint Sounds;

    /// <summary>Allocator of the list at ExtraSoundListHead</summary>
    [FieldOffset(0x48)]
    [Source("C1B270 frees the nodes of the list with it")]
    public nint ExtraSoundListAllocator;

    /// <summary>Head node of the list of sounds added while playing</summary>
    [FieldOffset(0x50)]
    [Source("C1B270 walks it and frees each sound (node +10)")]
    public nint ExtraSoundListHead;
}
