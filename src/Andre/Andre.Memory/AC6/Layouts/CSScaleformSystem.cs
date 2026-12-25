using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSScaleformSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSScaleformSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2922)]
public unsafe struct CSScaleformSystem
{
    /// <summary>
    /// Allocator that MemoryPool was taken from<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("the destructor 1602900 frees the memory at 18 with it")]
    public nint MemoryPoolAllocator;

    /// <summary>Memory of the first Scaleform heap</summary>
    [FieldOffset(0x18)]
    [Source("the destructor 1602900 frees it with the allocator at 8 and clears both")]
    public nint MemoryPool;

    /// <summary>
    /// Allocator that SecondMemoryPool was taken from<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x4A8)]
    [Source("the destructor 1602900 frees the memory at 4B8 with it")]
    public nint SecondMemoryPoolAllocator;

    /// <summary>Memory of the second Scaleform heap</summary>
    [FieldOffset(0x4B8)]
    [Source("the destructor 1602900 frees it with the allocator at 4A8 and clears both")]
    public nint SecondMemoryPool;

    /// <summary>
    /// Commands that Scaleform hands to the render thread<br/>
    /// Points to a CS::CSScaleformThreadCommandQueue<br/>
    /// </summary>
    [FieldOffset(0x958)]
    [Source("1606450 makes it, hands it to the constructor of Renderer (17D3580) and then stores Renderer in it at 8")]
    public nint RenderCommandQueue;

    /// <summary>Scaleform's renderer</summary>
    [FieldOffset(0x960)]
    [Source("1606450 makes it (18A0h bytes, 17D3580) with RenderCommandQueue and takes the texture manager for ScaleformTexRepositoryImp from it (virtual 128)")]
    public nint Renderer;

    /// <summary>Loads the menu files</summary>
    [FieldOffset(0x968)]
    [Source("1606450 stores the CSScaleformLoader that 15FA2B0 makes; 1609040 loads menu:/%s.gfx with it (15FAA20)")]
    public CSScaleformLoader* Loader;

    /// <summary>Head of the map from menu name to its loaded Scaleform movie</summary>
    [FieldOffset(0x9C0)]
    [Source("1609040 looks the menu name up and adds the loaded file")]
    public nint MovieDefinitions;

    /// <summary>Head of the map from menu name to a player that is shared by all its users</summary>
    [FieldOffset(0x9D8)]
    [Source("1609580 looks the menu name up and adds the player it made")]
    public nint SharedPlayers;

    /// <summary>Menu players that are updated in each frame</summary>
    [FieldOffset(0xDF0)]
    [Source("1608170 adds an entry of player and number of users at 9E8, at most 64; 1607570 updates that many players")]
    public long ActivePlayerCount;

    /// <summary>New menu players that aren't updated yet because their file isn't ready</summary>
    [FieldOffset(0x1210)]
    [Source("1607570 takes a player out of this list at 1008 and adds it to the active ones")]
    public long LoadingPlayerCount;

    /// <summary>Head of the list of players that wait to be used again</summary>
    [FieldOffset(0x1220)]
    [Source("1609580 takes the first one with the wanted menu name instead of making a new player")]
    public nint IdlePlayers;

    /// <summary>Players in IdlePlayers</summary>
    [FieldOffset(0x1228)]
    [Source("1609580 counts it down when it takes one")]
    public long IdlePlayerCount;

    /// <summary>File requests of the menu textures, one per texture group</summary>
    [FieldOffset(0x1230)]
    [Source("1605200 stores the request of menu:/%s.tpf or .tpfbhd by group, 1604290 gives it back")]
    public fixed long TextureFiles[9];

    /// <summary>Keyboard and mouse messages that wait for the menu</summary>
    [FieldOffset(0x28E8)]
    [Source("15F3980 adds a window message (key 100-105, mouse 200-202) of 32 bytes at 18E0, at most 128; 1603B10 handles them and takes off as many as it handled")]
    public long InputEventCount;

    /// <summary>Head of the list of menu textures that are loaded separately</summary>
    [FieldOffset(0x28F8)]
    [Source("160B8E0 adds an entry for a texture, 1607570 has each entry updated and takes finished ones out")]
    public nint ReplacedTextures;

    /// <summary>Entries in ReplacedTextures</summary>
    [FieldOffset(0x2900)]
    [Source("160B8E0 counts it up, 1607570 down")]
    public long ReplacedTextureCount;

    /// <summary>Head of the list of images in menus that wait for their texture</summary>
    [FieldOffset(0x2910)]
    [Source("160C3E0 adds an entry, 1607570 puts the texture into the player once it is loaded and takes the entry out")]
    public nint PendingReplacements;

    /// <summary>Entries in PendingReplacements</summary>
    [FieldOffset(0x2918)]
    [Source("160C3E0 counts it up, 1607570 down")]
    public long PendingReplacementCount;

    /// <summary>True when the players have to be updated in this frame</summary>
    [FieldOffset(0x2921)]
    [Source("1607D80 sets it (called by 15F3810), 15FF800 and 1606270 run the update 1607570 only then and clear it")]
    public bool IsUpdateRequested;
}
