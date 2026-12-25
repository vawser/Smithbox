using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScaleformSystem</summary>
[GameClass("CS::CSScaleformSystem", Vtable = 0x2BC23E0, Size = 0x1E30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E30)]
public unsafe struct CSScaleformSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Allocator that MemoryPool was taken from<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("D78580 frees MemoryPool with it")]
    public nint MemoryPoolAllocator;

    /// <summary>Memory of the first Scaleform heap</summary>
    [FieldOffset(0x18)]
    [Source("D78580 frees it with the allocator at 8 after closing the heap that uses it")]
    public nint MemoryPool;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint DLAllocator;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x470)]
    public nint DLNonCopyable;

    /// <summary>
    /// Allocator that SecondMemoryPool was taken from<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x4A8)]
    [Source("D78580 frees SecondMemoryPool with it")]
    public nint SecondMemoryPoolAllocator;

    /// <summary>Memory of the second Scaleform heap</summary>
    [FieldOffset(0x4B8)]
    [Source("D78580 frees it with the allocator at 4A8 after closing the heap that uses it")]
    public nint SecondMemoryPool;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x4C0)]
    public nint DLAllocator_4C0;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x910)]
    public nint DLNonCopyable_910;

    [FieldOffset(0x948)]
    public CSScaleformMemory* ScaleformMemory;

    /// <summary>Not named yet. Seen: passed as rcx to E1D770; passed as rcx to 1E2E025; tested for 0.</summary>
    [FieldOffset(0x950)]
    public ulong Unk_950;

    /// <summary>Receives the messages of Scaleform</summary>
    [FieldOffset(0x958)]
    [Source("constructor D778A0 makes it (D6F500)")]
    public CSScaleformLog* Log;

    /// <summary>Commands that Scaleform hands to the render thread</summary>
    [FieldOffset(0x960)]
    [Source("D7B650 makes it and stores the vtable")]
    public CSScaleformThreadCommandQueue* RenderCommandQueue;

    /// <summary>Scaleform's renderer</summary>
    [FieldOffset(0x968)]
    [Source("D7B650 makes it with RenderCommandQueue and takes the texture manager for ScaleformTexRepositoryImp from it")]
    public nint Renderer;

    /// <summary>Loads the menu files</summary>
    [FieldOffset(0x970)]
    [Source("D7B650 stores what D73F80 returns; D7DAD0 loads menu:/%s.gfx with it")]
    public CSScaleformLoader* Loader;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1249B0.</summary>
    [FieldOffset(0x978)]
    public ulong Unk_978;

    /// <summary>Head of the list of menu and font files that stay loaded</summary>
    [FieldOffset(0x980)]
    [Source("D7A1C0 adds the requests for 113 menu files and the font files, D797C0 gives them back")]
    public nint ResidentFiles;

    /// <summary>Files in ResidentFiles</summary>
    [FieldOffset(0x988)]
    [Source("D7A1C0 counts it up per file, D797C0 clears it")]
    public long ResidentFileCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to D813D0.</summary>
    [FieldOffset(0x990)]
    public ulong Unk_990;

    /// <summary>Head of the map from menu name to its file request, for files loaded when needed</summary>
    [FieldOffset(0x998)]
    [Source("D7A8A0 adds the request of menu:/%s.gfx by name, D79900 takes it out")]
    public nint LoadedMenuFiles;

    /// <summary>Files in LoadedMenuFiles</summary>
    [FieldOffset(0x9A0)]
    [Source("count of the map at 990, cleared in D778A0")]
    public long LoadedMenuFileCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x9A8)]
    public ulong Unk_9A8;

    /// <summary>Head of the map from menu name to its loaded Scaleform movie</summary>
    [FieldOffset(0x9B0)]
    [Source("D7DAD0 looks the menu name up and adds the loaded file")]
    public nint MovieDefinitions;

    /// <summary>Movies in MovieDefinitions</summary>
    [FieldOffset(0x9B8)]
    [Source("D768D0 and D75FB0 count the map at 9A8")]
    public long MovieDefinitionCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x9C0)]
    public ulong Unk_9C0;

    /// <summary>Head of the map from menu name to a player that is shared by all its users</summary>
    [FieldOffset(0x9C8)]
    [Source("D7E060 looks the menu name up and adds the player it made")]
    public nint SharedPlayers;

    /// <summary>Players in SharedPlayers</summary>
    [FieldOffset(0x9D0)]
    [Source("D76540 and D75CE0 count the map at 9C0")]
    public long SharedPlayerCount;

    /// <summary>Players that are updated in each frame</summary>
    [FieldOffset(0xBE0)]
    [Source("D7D380 adds an entry of player and number of users at 9D8, at most 32; D7C540 updates that many players")]
    public long ActivePlayerCount;

    /// <summary>New players that aren't updated yet because their menu file isn't ready</summary>
    [FieldOffset(0xCF0)]
    [Source("D7E060 adds a new player at BE8, at most 32; D7C540 adds it to the active ones (D82990) and takes it out here once it is ready (D74E30)")]
    public long LoadingPlayerCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to D7D830.</summary>
    [FieldOffset(0xCF8)]
    public ulong Unk_CF8;

    /// <summary>Head of the list of players that wait to be used again</summary>
    [FieldOffset(0xD00)]
    [Source("D7E060 takes the first one with the wanted menu name instead of making a new player")]
    public nint IdlePlayers;

    /// <summary>Players in IdlePlayers</summary>
    [FieldOffset(0xD08)]
    [Source("D7E060 counts it down when it takes one")]
    public long IdlePlayerCount;

    /// <summary>File requests of the menu textures, one per texture group</summary>
    [FieldOffset(0xD10)]
    [Source("D7A9F0 stores the request of menu:/%s.tpf or .tpfbhd by group, D799B0 gives it back")]
    public fixed long TextureFiles[9];

    /// <summary>File requests of the texture atlas layouts, one per texture group</summary>
    [FieldOffset(0xD58)]
    [Source("D7A670 stores the request of menu:/%s.sblytbnd by group, D79F10 checks whether it is loaded")]
    public fixed long LayoutFiles[9];

    [FieldOffset(0xDA0)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0xDD0)]
    public ulong Unk_DD0;

    /// <summary>Keyboard and mouse messages that wait for the menu</summary>
    [FieldOffset(0x1DE0)]
    [Source("D6E6B0 adds a window message (key 100-105, mouse 200-202) at DD8, at most 128; D79460 takes them out")]
    public long InputEventCount;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1DE8)]
    public ulong Unk_1DE8;

    /// <summary>Head of the list of menu textures that are loaded separately</summary>
    [FieldOffset(0x1DF0)]
    [Source("D7F7B0 looks for a CSScaleformReplaceTexInfo of the texture name and adds one; D7C540 loads and removes them")]
    public nint ReplacedTextures;

    /// <summary>Entries in ReplacedTextures</summary>
    [FieldOffset(0x1DF8)]
    [Source("D7F7B0 counts it up, D7C540 down")]
    public long ReplacedTextureCount;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1E00)]
    public ulong Unk_1E00;

    /// <summary>Head of the list of images in menus that wait for their texture</summary>
    [FieldOffset(0x1E08)]
    [Source("D7C540 puts the texture into the player once it is loaded and takes the entry out; after half a second it asks for the texture (D7F7B0)")]
    public nint PendingReplacements;

    /// <summary>Entries in PendingReplacements</summary>
    [FieldOffset(0x1E10)]
    [Source("D7C540 counts it down for each entry it takes out")]
    public long PendingReplacementCount;

    /// <summary>True when the players have to be updated in this frame</summary>
    [FieldOffset(0x1E19)]
    [Source("D7D1B0 sets it (called by D6E570), D7B500 and D75960 run the update D7C540 only then and clear it")]
    public bool IsUpdateRequested;

    /// <summary>Not named yet. Seen: passed as rdx to 51F9ECA; tested for 0; set to 0.</summary>
    [FieldOffset(0x1E20)]
    public ulong Unk_1E20;

    /// <summary>Not named yet. Seen: set to the result of 53AF120; compared with 0; set to 0.</summary>
    [FieldOffset(0x1E28)]
    public byte Unk_1E28;
}
