using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjScaleformSystem. Loads, updates and draws the menus with Scaleform</summary>
[GameClass("NS_SPRJ::SprjScaleformSystem", Vtable = 0x2BA4078, Size = 0x1578)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1578)]
public unsafe struct SprjScaleformSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Allocator that MemoryPool was taken from<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("10F8FF0 frees MemoryPool with it")]
    public nint MemoryPoolAllocator;

    /// <summary>Memory of the first Scaleform heap</summary>
    [FieldOffset(0x18)]
    [Source("10F8FF0 frees it with the allocator at 8 after closing the heap that uses it")]
    public nint MemoryPool;

    /// <summary>
    /// Allocator that SecondMemoryPool was taken from<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x4A8)]
    [Source("10F8FF0 frees SecondMemoryPool with it")]
    public nint SecondMemoryPoolAllocator;

    /// <summary>Memory of the second Scaleform heap</summary>
    [FieldOffset(0x4B8)]
    [Source("10F8FF0 frees it with the allocator at 4A8 after closing the heap that uses it")]
    public nint SecondMemoryPool;

    /// <summary>Memory functions Scaleform uses</summary>
    [FieldOffset(0x948)]
    [Source("constructor 10F7F20 makes it (10EBF50) and hands it to Scaleform")]
    public SprjScaleformMemory* Memory;

    /// <summary>Not named yet. Seen: set to the result of 2098B70; passed as rcx to 2092D40; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x950)]
    public ulong Unk_950;

    /// <summary>Receives the messages of Scaleform</summary>
    [FieldOffset(0x958)]
    [Source("constructor 10F7F20 makes it (10EB7E0)")]
    public SprjScaleformLog* Log;

    /// <summary>Commands that Scaleform hands to the render thread</summary>
    [FieldOffset(0x968)]
    [Source("10FCF80 makes it and stores the vtable")]
    public SprjScaleformThreadCommandQueue* RenderCommandQueue;

    /// <summary>Scaleform's renderer</summary>
    [FieldOffset(0x970)]
    [Source("10FCF80 makes it with RenderCommandQueue and starts it with RenderContext")]
    public nint Renderer;

    /// <summary>Loads the menu files</summary>
    [FieldOffset(0x978)]
    [Source("10FCF80 stores what 10F1040 returns; 10FF8B0 loads menu:/%s.gfx with it")]
    public SprjScaleformLoader* Loader;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x980)]
    public ulong Unk_980;

    /// <summary>Head of the list of menu and font files that stay loaded</summary>
    [FieldOffset(0x988)]
    [Source("10FB2D0 goes over the file requests and returns false until all are loaded")]
    public nint ResidentFiles;

    /// <summary>Files in ResidentFiles</summary>
    [FieldOffset(0x990)]
    [Source("constructor 10F7CE0 clears it with the list at 988")]
    public long ResidentFileCount;

    /// <summary>File requests of the three menu fonts</summary>
    [FieldOffset(0x998)]
    [Source("10FC7E0 gives the three requests back and loads font.gfx for MenuFont_01, 02 and 03")]
    public fixed long FontFiles[3];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x9B0)]
    public ulong Unk_9B0;

    /// <summary>Head of the map from menu name to its loaded Scaleform movie</summary>
    [FieldOffset(0x9B8)]
    [Source("10FF8B0 looks the menu name up and adds the loaded menu:/%s.gfx")]
    public nint MovieDefinitions;

    /// <summary>Movies in MovieDefinitions</summary>
    [FieldOffset(0x9C0)]
    [Source("10F60C0 and 10F6AB0 count the map at 9B0")]
    public long MovieDefinitionCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x9C8)]
    public ulong Unk_9C8;

    /// <summary>Head of the map from menu name to a player that is shared by all its users</summary>
    [FieldOffset(0x9D0)]
    [Source("10FFC90 looks the menu name up and hands out the player it finds, counting its users")]
    public nint SharedPlayers;

    /// <summary>Players in SharedPlayers</summary>
    [FieldOffset(0x9D8)]
    [Source("10F5DF0 and 10F6720 count the map at 9C8")]
    public long SharedPlayerCount;

    /// <summary>First of the pointers to players in use, which follow one another, at most 32</summary>
    [FieldOffset(0x9E0)]
    [Source("10FFC90 adds a player; 10FDE10 updates each one")]
    public nint FirstActivePlayer;

    /// <summary>Players from FirstActivePlayer on that are updated in each frame</summary>
    [FieldOffset(0xAE8)]
    [Source("10FFC90 counts it up, 10FDE10 goes up to it")]
    public long ActivePlayerCount;

    /// <summary>First of the pointers to players that aren't updated yet</summary>
    [FieldOffset(0xAF0)]
    [Source("10FFC90 adds a player here when it is prepared on another thread; 10FDE10 empties the list and moves them on")]
    public nint FirstLoadingPlayer;

    /// <summary>Players from FirstLoadingPlayer on</summary>
    [FieldOffset(0xBF8)]
    [Source("10FDE10 counts it down as it takes players out of the array at AF0")]
    public long LoadingPlayerCount;

    /// <summary>File requests of the texture atlas layouts: common, title, character creation, loading, dummy, platform, language</summary>
    [FieldOffset(0xC00)]
    [Source("10FB8B0 stores the request of menu:/%s.sblytbnd by group; group names at 3B16B90")]
    public fixed long LayoutFiles[7];

    /// <summary>File requests of the menu textures, in the same groups as LayoutFiles</summary>
    [FieldOffset(0xC38)]
    [Source("10FBEC0 stores the request of menu:/%s.tpf by group; group names at 3B16BC8")]
    public fixed long TextureFiles[7];

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xC70)]
    public ulong Unk_C70;

    /// <summary>Not named yet. Seen: set to the result of 10FEFB0; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xC78)]
    public ulong Unk_C78;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xC88)]
    public ulong Unk_C88;

    /// <summary>Head of the map from tutorial picture name to its texture file</summary>
    [FieldOffset(0xC90)]
    [Source("10FC1D0 looks a name up and stores the request of menu:/Tutorial/%s.tpf; 10FA7E0 gives it back")]
    public nint TutorialTextureFiles;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xCA0)]
    public ulong Unk_CA0;

    /// <summary>Lock of the players in use</summary>
    [FieldOffset(0xCA8)]
    [Source("10FFC90 and 10FD2B0 lock it around FirstActivePlayer")]
    public DLPlainLightMutex ActivePlayerMutex;

    /// <summary>First of up to 128 keyboard and mouse messages, 0x10 bytes each</summary>
    [FieldOffset(0xCD8)]
    [Source("10EA810 adds a window message here; 10F9F50 takes them out")]
    public InputEvent FirstInputEvent;

    /// <summary>Keyboard and mouse messages that wait for the menu</summary>
    [FieldOffset(0x14E0)]
    [Source("10EA810 counts it up, at most 80h; 10F9F50 takes them out")]
    public long InputEventCount;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x14E8)]
    public ulong Unk_14E8;

    /// <summary>Head of the list of menu textures that are loaded separately</summary>
    [FieldOffset(0x14F0)]
    [Source("11013E0 looks for the texture name and adds an entry; 10FDE10 removes it")]
    public nint ReplacedTextures;

    /// <summary>Entries in ReplacedTextures</summary>
    [FieldOffset(0x14F8)]
    [Source("11013E0 counts it up, 10FDE10 down")]
    public long ReplacedTextureCount;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1500)]
    public ulong Unk_1500;

    /// <summary>Head of the list of images in menus that wait for their texture</summary>
    [FieldOffset(0x1508)]
    [Source("10FDE10 puts the texture into the player once it is loaded and takes the entry out; it asks for the texture after a while (11013E0)")]
    public nint PendingReplacements;

    /// <summary>Entries in PendingReplacements</summary>
    [FieldOffset(0x1510)]
    [Source("10FDE10 counts it down for each entry it takes out")]
    public long PendingReplacementCount;

    /// <summary>True when the players have to be updated in this frame</summary>
    [FieldOffset(0x1519)]
    [Source("10FEA00 sets it; 10F51F0 and 10FCEC0 run the update 10FDE10 only then and clear it")]
    public bool IsUpdateAsked;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1520)]
    public ulong Unk_1520;

    /// <summary>Not named yet. Seen: set to the result of 10FF0F0; points to an object: reads its +0 (UInt64); passed as r9 to 1104B60.</summary>
    [FieldOffset(0x1528)]
    public ulong Unk_1528;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1538)]
    public ulong Unk_1538;

    /// <summary>Not named yet. Seen: set to the result of 10FF0A0; points to an object: reads its +0 (UInt64); passed as r9 to 11046A0.</summary>
    [FieldOffset(0x1540)]
    public ulong Unk_1540;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1550)]
    public ulong Unk_1550;

    /// <summary>Not named yet. Seen: set to the result of 10FF140; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x1558)]
    public ulong Unk_1558;

    /// <summary>Deferred Direct3D context the menus are drawn with</summary>
    [FieldOffset(0x1568)]
    [Source("10FCF80 has Direct3D make it; 10FB400 draws with it")]
    public nint RenderContext;
}
