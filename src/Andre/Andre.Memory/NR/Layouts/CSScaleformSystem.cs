using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScaleformSystem</summary>
[GameClass("CS::CSScaleformSystem", Vtable = 0x2CB4AD8, Size = 0x1E78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E78)]
public unsafe struct CSScaleformSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Allocator that MemoryPool was taken from<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("EC0B30 frees MemoryPool with it")]
    public nint MemoryPoolAllocator;

    /// <summary>Memory of the first Scaleform heap</summary>
    [FieldOffset(0x18)]
    [Source("EC0B30 frees it with the allocator at 8 after closing the heap that uses it")]
    public nint MemoryPool;

    /// <summary>
    /// Allocator that SecondMemoryPool was taken from<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x4A8)]
    [Source("EC0B30 frees SecondMemoryPool with it")]
    public nint SecondMemoryPoolAllocator;

    /// <summary>Memory of the second Scaleform heap</summary>
    [FieldOffset(0x4B8)]
    [Source("EC0B30 frees it with the allocator at 4A8 after closing the heap that uses it")]
    public nint SecondMemoryPool;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x9C8)]
    public ulong Unk_9C8;

    /// <summary>Players that are updated in each frame</summary>
    [FieldOffset(0xBE0)]
    [Source("EC51B0 updates that many players from 9D8 on, 16 bytes per entry")]
    public long ActivePlayerCount;

    /// <summary>New players that aren't updated yet because their menu file isn't ready</summary>
    [FieldOffset(0xCF0)]
    [Source("EC51B0 goes through the players from BE8 on, adds each one that is ready (EBEBC0) to the active ones and takes it out here")]
    public long LoadingPlayerCount;

    /// <summary>Head of the list of players that wait to be used again</summary>
    [FieldOffset(0xD00)]
    [Source("EC51B0 counts down the time of each entry (1C65F81) and deletes the player when it is over; EC6A00 takes one with the wanted name")]
    public nint IdlePlayers;

    /// <summary>Players in IdlePlayers</summary>
    [FieldOffset(0xD08)]
    [Source("EC51B0 counts it down when it deletes one, EC6A00 when it takes one")]
    public long IdlePlayerCount;

    /// <summary>File requests of the menu textures, one per texture group</summary>
    [FieldOffset(0xD10)]
    [Source("EC3240 stores the request of menu:/%s.tpf or .tpfbhd by group; EC0B30 gives 11 back")]
    public fixed long TextureFiles[11];

    /// <summary>File requests of the texture atlas layouts, one per texture group</summary>
    [FieldOffset(0xD68)]
    [Source("EC2E10 stores the request of menu:/%s.sblytbnd by group; EC0B30 gives 11 back")]
    public fixed long LayoutFiles[11];

    /// <summary>File request of the world map's tiles</summary>
    [FieldOffset(0xDC0)]
    [Source("EC2CC0 stores the request of menu:/71_MapTile_M%02d.tpf, EC1C90 gives it back")]
    public long WorldMapTileFile;

    /// <summary>Number of the loaded world map tiles; -1 for none</summary>
    [FieldOffset(0xDC8)]
    [Source("EC2CC0 puts it into menu:/71_MapTile_M%02d.tpf; EC1C90 sets -1")]
    public short WorldMapTileId;

    /// <summary>True when the menus have to be told about another input device</summary>
    [FieldOffset(0xDE0)]
    [Source("EB88F0 sets it when 7B5C50 finds another pad type or a change between pad and keyboard; EC51B0 tells every active player once and clears it")]
    public bool HasInputDeviceChanged;

    /// <summary>Keyboard and mouse messages that wait for the menu</summary>
    [FieldOffset(0x1E28)]
    [Source("EB8AA0 adds a window message (key 100-105, mouse 200-202) at E20, at most 128")]
    public long InputEventCount;

    /// <summary>Head of the list of menu textures that are loaded separately</summary>
    [FieldOffset(0x1E38)]
    [Source("EC8C30 looks for a CSScaleformReplaceTexInfo of the texture name and adds one")]
    public nint ReplacedTextures;

    /// <summary>Entries in ReplacedTextures</summary>
    [FieldOffset(0x1E40)]
    [Source("EC8C30 tests it for the limit of a list before it adds")]
    public long ReplacedTextureCount;

    /// <summary>Head of the list of images in menus that wait for their texture</summary>
    [FieldOffset(0x1E50)]
    [Source("EC51B0 puts the texture into the player once it is loaded and takes the entry out; asks for the texture (EC8C30) when the time of the entry is over")]
    public nint PendingReplacements;

    /// <summary>Entries in PendingReplacements</summary>
    [FieldOffset(0x1E58)]
    [Source("EC51B0 counts it down for each entry it takes out")]
    public long PendingReplacementCount;

    /// <summary>True when the players have to be updated in this frame</summary>
    [FieldOffset(0x1E61)]
    [Source("EC5DF0 sets it, called by the update EB8950")]
    public bool IsUpdateRequested;
}
