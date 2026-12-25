using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGeomManImp. Holds the assets of every loaded map block and drives their loading, updating and drawing</summary>
[GameClass("CS::CSWorldGeomManImp", Vtable = 0x2A8B230, Size = 0x440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x440)]
public unsafe struct WorldGeomMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to 66B0F0; set to argument rdx.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Allocator of the block tree.</summary>
    [FieldOffset(0x18)]
    [Source("constructor stores the heap beside the tree head")]
    public nint BlockTreeAllocator;

    /// <summary>Head of the tree of loaded map blocks, by map ID.</summary>
    [FieldOffset(0x20)]
    [Source("every per-block pass walks it, keyed by map ID, payload is the block's asset holder")]
    public nint BlockTree;

    /// <summary>Number of map blocks in the tree.</summary>
    [FieldOffset(0x28)]
    [Source("size beside the tree head")]
    public long BlockCount;

    /// <summary>Extra block outside the tree that holds the assets made at runtime around the player.</summary>
    [FieldOffset(0x30)]
    [Source("built once with its own map ID, environment objects are created in it")]
    public WorldBlockGeom* RuntimeBlock;

    /// <summary>Frames left in which every asset is updated, without the intervals after it.</summary>
    [FieldOffset(0x38)]
    [Source("6DEDD0 lets every asset update while it is not 0; 6D44F0 raises it to 1 during loading and cutscenes, 6DEF20 to 16 when assets are reloaded; 6DEF00 lowers it after each update")]
    public int FullUpdateFrames;

    /// <summary>Frames counted, used to spread the block updates over several frames.</summary>
    [FieldOffset(0x50)]
    [Source("update adds 1, blocks take turns by it")]
    public int FrameCount;

    /// <summary>Frames added to the update interval of static assets away from the player, 1 by default.</summary>
    [FieldOffset(0x54)]
    [Source("6DEDD0 adds it to the interval of assets without a param or with behaviorType 1")]
    public byte StaticExtraInterval;

    /// <summary>The same for blocks near the player, 1 by default.</summary>
    [FieldOffset(0x55)]
    [Source("6DEDD0 takes it instead of the byte before when the block is near")]
    public byte NearStaticExtraInterval;

    /// <summary>Frames between two updates of an asset, for detail levels 0 to 4, in blocks away from the player. 11, 9, 7, 3, 2 by default.</summary>
    [FieldOffset(0x56)]
    [Source("6DEDD0 updates an asset when (its number + FrameCount) divides by the entry of its detail level")]
    public fixed byte UpdateIntervals[5];

    /// <summary>The same for blocks near the player. 9, 7, 3, 2, 1 by default.</summary>
    [FieldOffset(0x5B)]
    [Source("6DEDD0 takes this table when IsNearBlock is set")]
    public fixed byte NearUpdateIntervals[5];

    /// <summary>The block being updated is the one of the player.</summary>
    [FieldOffset(0x66)]
    [Source("6DEB70 sets it for each block before its update: the player's map, or an open world tile that contains it or lies in it")]
    public bool IsNearBlock;

    /// <summary>Every asset of the block being updated is updated this frame.</summary>
    [FieldOffset(0x67)]
    [Source("6DEDD0 lets every asset update while it is set, 6DEEF0 clears it after each block; nothing sets it")]
    public bool UpdatesAllInBlock;

    /// <summary>Position the asset updates are measured from.</summary>
    [FieldOffset(0x70)]
    [Source("update stores the main player's position, or the current block's origin without a player")]
    public Vector4 PlayerPosition;

    /// <summary>Camera position the asset updates are measured from; the player position when there is no camera.</summary>
    [FieldOffset(0x80)]
    [Source("update stores the camera matrix's position")]
    public Vector4 CameraPosition;

    /// <summary>Allocator of the tree of asset names to reload.</summary>
    [FieldOffset(0x90)]
    [Source("constructor stores the heap beside the tree head")]
    public nint ReloadAssetAllocator;

    /// <summary>Head of the tree of asset names waiting to be reloaded.</summary>
    [FieldOffset(0x98)]
    [Source("6D2A90 prepares each name in every block, 6D2910 reloads them and empties the tree")]
    public nint ReloadAssetNames;

    /// <summary>Number of asset names waiting to be reloaded.</summary>
    [FieldOffset(0xA0)]
    [Source("6D2A90 and 6D2910 return while it is 0")]
    public long ReloadAssetCount;

    /// <summary>A block is not ready for the reload yet.</summary>
    [FieldOffset(0xA8)]
    [Source("6D2A90 sets it when a block is not ready for a name, the reload then waits")]
    public bool IsReloadNotReady;

    /// <summary>The asset reload may go on. Off while shader and material files are being reloaded.</summary>
    [FieldOffset(0xA9)]
    [Source("the graphics step clears it before it reloads shaders and materials and sets it when it is done, 6D2A90 lets the asset reload go on only while it is set")]
    public bool IsReloadAllowed;

    /// <summary>Allocator of the sound object tree.</summary>
    [FieldOffset(0xB0)]
    [Source("constructor stores the heap beside the tree head")]
    public nint SoundObjectAllocator;

    /// <summary>Head of the tree of asset sound objects, by asset name.</summary>
    [FieldOffset(0xB8)]
    [Source("6D1B90 looks an asset's name up here and creates a sound object when there is none")]
    public nint SoundObjectTree;

    /// <summary>Number of sound objects in the tree.</summary>
    [FieldOffset(0xC0)]
    [Source("6CD460 adds 1 for each new entry")]
    public long SoundObjectCount;

    /// <summary>Tree entry of the sound object that is updated next.</summary>
    [FieldOffset(0xC8)]
    [Source("6D44F0 updates up to 256 sound objects a frame and goes on from here")]
    public nint SoundObjectCursor;

    /// <summary>At least one block needs the second half of the update.</summary>
    [FieldOffset(0xD0)]
    [Source("set when any block joins the list this frame")]
    public bool HasUpdatingBlocks;

    /// <summary>Allocator of the list of blocks that need the second half of the update.</summary>
    [FieldOffset(0xD8)]
    [Source("6CE870 creates the list with it")]
    public nint UpdatingBlockAllocator;

    /// <summary>List of the blocks that need the second half of the update.</summary>
    [FieldOffset(0xE0)]
    [Source("blocks whose first pass returned true are added, the second pass walks and empties it")]
    public nint UpdatingBlockList;

    /// <summary>Number of blocks in that list.</summary>
    [FieldOffset(0xE8)]
    [Source("count beside the list")]
    public long UpdatingBlockCount;

    /// <summary>Assets that have not reached their wanted detail level yet.</summary>
    [FieldOffset(0xF0)]
    [Source("6D44F0 adds up the count of each block, 6B13B0 counts an asset whose current detail level is not the wanted one")]
    public int LevelPendingCount;

    /// <summary>Static assets whose collision is not ready yet.</summary>
    [FieldOffset(0xF4)]
    [Source("6D44F0 adds up the count of each block, 6B13B0 counts a static asset whose collision object is not ready")]
    public int CollisionPendingCount;

    /// <summary>Breakable assets that are not loaded yet.</summary>
    [FieldOffset(0xF8)]
    [Source("6D44F0 adds up the count of each block, 6B13B0 counts assets of behaviorType 2 with hp of 0 or more that are not loaded yet")]
    public int BreakablePendingCount;

    /// <summary>Assets in the update lists of all blocks this frame.</summary>
    [FieldOffset(0x100)]
    [Source("6D44F0 adds up the number of assets each block goes through")]
    public int UpdatedAssetCount;

    /// <summary>Number of sound objects at the last update.</summary>
    [FieldOffset(0x104)]
    [Source("6D44F0 copies the size of the sound object tree")]
    public int UpdatedSoundObjectCount;

    /// <summary>The collision of the assets of every block is ready.</summary>
    [FieldOffset(0x108)]
    [Source("6D44F0 sets it when every block reports that no static collision and no breakable asset is pending")]
    public bool AreCollisionsReady;

    /// <summary>The assets of every block are ready.</summary>
    [FieldOffset(0x109)]
    [Source("6D44F0 sets it when every block reports that its assets have reached their wanted detail level")]
    public bool AreAssetsReady;

    /// <summary>The three limits below apply; while it is off, assets are created without a limit.</summary>
    [FieldOffset(0x10A)]
    [Source("the frame limits are only compared while it is set, update clears it while the map is not ready or a cutscene asks for its assets")]
    public bool LimitsCreation;

    /// <summary>The limit for grouped assets applies. Off during loading and cutscenes.</summary>
    [FieldOffset(0x10B)]
    [Source("6D2280 compares GroupCreateLimit only while it is set")]
    public bool LimitsGroupCreation;

    /// <summary>Assets created this frame.</summary>
    [FieldOffset(0x10C)]
    [Source("cleared each update, creating an asset instance adds 1, compared with the three limits below")]
    public int CreatedCount;

    /// <summary>Most assets created in one frame.</summary>
    [FieldOffset(0x110)]
    [Source("assets stop being created for the frame at this count, 1000 by default")]
    public int CreateLimit;

    /// <summary>Most assets created in one frame before those asked for with priority stop too.</summary>
    [FieldOffset(0x114)]
    [Source("6D22B0 compares CreatedCount with it instead of the first limit when its argument is set, 1500 by default")]
    public int HighPriorityCreateLimit;

    /// <summary>Count of created assets at which grouped assets stop being created for the frame.</summary>
    [FieldOffset(0x118)]
    [Source("6D2280 compares CreatedCount with it, only asked by the per-block asset group code, 2000 by default")]
    public int GroupCreateLimit;

    /// <summary>Asset models queued for creation this frame.</summary>
    [FieldOffset(0x11C)]
    [Source("cleared each update, the model creation queue adds 1")]
    public int ModelCreatedCount;

    /// <summary>Created models are counted this frame.</summary>
    [FieldOffset(0x120)]
    [Source("69F100 and 69F1F0 add to ModelCreatedCount only when it is set")]
    public bool CountsCreatedModels;

    /// <summary>Not named yet. Seen: add the result of C6CA30; add; set to 0.</summary>
    [FieldOffset(0x124)]
    public uint Unk_124;

    /// <summary>Not named yet. Seen: set to a calculation with a calculation with argument rdx; compared with a calculation with a calculation with argument rdx; passed as rdx to 6BD230.</summary>
    [FieldOffset(0x12C)]
    public uint Unk_12C;

    /// <summary>Network receiver for asset state packets.</summary>
    [FieldOffset(0x130)]
    [Source("update receives asset packets with it into the buffer below")]
    public nint StateReceiver;

    /// <summary>Network sender for asset state packets.</summary>
    [FieldOffset(0x138)]
    [Source("every block sends its asset packets through it")]
    public nint StateSender;

    /// <summary>Buffer for one asset state packet.</summary>
    [FieldOffset(0x140)]
    [Source("32-byte buffer handed to the receiver and sender")]
    public nint StatePacket;

    /// <summary>Network receiver for the breaking of dynamic assets.</summary>
    [FieldOffset(0x148)]
    [Source("update receives packets of up to 100 bytes with it, each entry names a dynamic asset and is handed to its break call")]
    public nint BreakReceiver;

    /// <summary>Network sender for the breaking of dynamic assets.</summary>
    [FieldOffset(0x150)]
    [Source("6A5F30 writes each block's waiting breaks into packets of up to 100 bytes and sends them through it")]
    public nint BreakSender;

    /// <summary>Buffer for one packet of the second kind.</summary>
    [FieldOffset(0x158)]
    [Source("100-byte buffer handed to the second receiver and sender")]
    public nint BreakPacket;

    /// <summary>Assets put back to their first state each frame during a world reset; 0 when none runs.</summary>
    [FieldOffset(0x160)]
    [Source("the world reset sets 200, update resets this many assets and sets it to 0 at the end")]
    public int ResetsPerFrame;

    /// <summary>Assets the reset has to go through.</summary>
    [FieldOffset(0x164)]
    [Source("number of assets collected from the blocks, a change starts over")]
    public int ResetTargetCount;

    /// <summary>Next asset to reset.</summary>
    [FieldOffset(0x168)]
    [Source("counts up to the target count")]
    public int ResetIndex;

    /// <summary>No asset reset is running.</summary>
    [FieldOffset(0x16C)]
    [Source("cleared when a reset starts, set when the index reaches the count")]
    public bool IsResetFinished;

    /// <summary>Counts from 40 to 0 over and over while the shapes of broken assets are captured. Only used by the developers.</summary>
    [FieldOffset(0x170)]
    [Source("6D50B0 counts it down from 40 while the capture (6AAA00) isn't done and starts again at 40, nothing else reads it")]
    public int BreakCaptureCountdown;

    /// <summary>The capture of the shapes of the map's broken assets has finished. Only used by the developers.</summary>
    [FieldOffset(0x174)]
    [Source("6D50B0 stores the answer of 6AAA00, which breaks each asset of a block and writes \"cap_breakgeom:\" files (6B3330)")]
    public bool IsBreakCaptureDone;

    /// <summary>Map ID of the map setting entry; -1 for none.</summary>
    [FieldOffset(0x178)]
    [Source("6CF810 sets -1, 6D7E90 compares the entry with the map")]
    public int MapSettingMapId;

    /// <summary>Border height of that entry.</summary>
    [FieldOffset(0x17C)]
    [Source("6D7E90 compares the player's grid height with it")]
    public float MapSettingBorderHeight;

    /// <summary>The player is above that height.</summary>
    [FieldOffset(0x180)]
    [Source("6D7E90 sets it above the border and clears it below, with some space in between")]
    public bool IsAboveMapSettingBorder;

    /// <summary>Number of entries in the map setting list before it. Each entry holds a map ID, a border height and whether the player is above it.</summary>
    [FieldOffset(0x184)]
    [Source("loops over the 12-byte entries before it stop at this count")]
    public int MapSettingCount;

    /// <summary>Height that decides which map setting entries count as above their border height; 0 outside the open world.</summary>
    [FieldOffset(0x188)]
    [Source("copied from the field area while an open world tile is current, else 0; 6D7E90 compares it with the border height of each map setting entry, give or take 10")]
    public float GridHeight;

    /// <summary>Map area number used for the grid checks.</summary>
    [FieldOffset(0x18C)]
    [Source("copied from the field area's area number, -1 when it is not positive")]
    public int GridAreaNo;

    /// <summary>Map ID the high detail tiles were last chosen for.</summary>
    [FieldOffset(0x190)]
    [Source("compared with the field area each update, a change looks up MapGridCreateHeightDetailLimitInfo")]
    public int HeightDetailMapId;

    /// <summary>Multiplayer is on or being prepared; assets are switched for it.</summary>
    [FieldOffset(0x194)]
    [Source("6D8560 sets it when the party has members or a sign is active, or a quick match runs, and hands changes to every block")]
    public bool IsMultiplay;

    /// <summary>Four groups of five values: base distance, factor on the asset's size, smallest, largest, and extra margin before it changes back.</summary>
    [FieldOffset(0x198)]
    [Source("an instance multiplies its size by the second value, adds the first and clamps between the third and fourth")]
    public fixed float DrawRangeSettings[20];

    /// <summary>Creates rolling objects and environment objects around the player.</summary>
    [FieldOffset(0x1E8)]
    [Source("created by the constructor, updated each frame")]
    public RuntimeAssetSpawner* RuntimeAssetSpawner;

    /// <summary>Updates the blocks' assets on several threads.</summary>
    [FieldOffset(0x1F0)]
    [Source("blocks are added to it and updated on worker threads")]
    public WorldBlockGeomUpdater* BlockUpdater;

    [FieldOffset(0x1F8)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x220)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_220;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x24B)]
    public byte Unk_24B;

    /// <summary>Setting that turns off the limits on assets created per frame.</summary>
    [FieldOffset(0x24E)]
    [Source("6D44F0 clears LimitsCreation every frame while it is set; nothing sets it")]
    public bool DisableCreationLimits;

    /// <summary>Setting that turns off the limit for grouped assets.</summary>
    [FieldOffset(0x24F)]
    [Source("6D44F0 clears LimitsGroupCreation every frame while it is set; nothing sets it")]
    public bool DisableGroupCreationLimit;

    /// <summary>Not named yet. Seen: passed as rdx to 268C18B; tested for 0; set to 0.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6CDA00.</summary>
    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    /// <summary>Not named yet. Seen: set to the result of 17EE80; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6CDA00.</summary>
    [FieldOffset(0x300)]
    public ulong Unk_300;

    /// <summary>Not named yet. Seen: set to the result of 17EE80; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x308)]
    public ulong Unk_308;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 3552E0.</summary>
    [FieldOffset(0x318)]
    public ulong Unk_318;

    /// <summary>Not named yet. Seen: set to the result of 3552E0; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x320)]
    public ulong Unk_320;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6D5D30.</summary>
    [FieldOffset(0x338)]
    public ulong Unk_338;

    /// <summary>Not named yet. Seen: set to the result of 6D5D30; points to an object: reads its +0 (UInt64); passed as r9 to 6D9620.</summary>
    [FieldOffset(0x340)]
    public ulong Unk_340;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6D5D30.</summary>
    [FieldOffset(0x350)]
    public ulong Unk_350;

    /// <summary>Not named yet. Seen: set to the result of 6D5D30; points to an object: reads its +0 (UInt64); passed as r9 to 6D9620.</summary>
    [FieldOffset(0x358)]
    public ulong Unk_358;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6ABB10.</summary>
    [FieldOffset(0x368)]
    public ulong Unk_368;

    /// <summary>Not named yet. Seen: set to the result of 6ABB10; points to an object: reads its +0 (UInt64); passed as r9 to 6B6A50.</summary>
    [FieldOffset(0x370)]
    public ulong Unk_370;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 24E440.</summary>
    [FieldOffset(0x380)]
    public ulong Unk_380;

    /// <summary>Not named yet. Seen: set to the result of 24E440; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x388)]
    public ulong Unk_388;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6D9B50.</summary>
    [FieldOffset(0x398)]
    public ulong Unk_398;

    /// <summary>Not named yet. Seen: set to the result of 6D5D80; points to an object: reads its +0 (UInt64); passed as r9 to 6D9B50.</summary>
    [FieldOffset(0x3A0)]
    public ulong Unk_3A0;

    /// <summary>Allocator of the test's asset list.</summary>
    [FieldOffset(0x3B0)]
    [Source("first member of the vector")]
    public nint DebugAssetAllocator;

    /// <summary>Start of the list of assets the asset test created.</summary>
    [FieldOffset(0x3B8)]
    [Source("the test layout keeps the created assets here")]
    public nint DebugAssets;

    /// <summary>End of that list.</summary>
    [FieldOffset(0x3C0)]
    [Source("end of the vector, 6D7560 takes the length from it")]
    public nint DebugAssetsEnd;

    /// <summary>End of the memory of that list.</summary>
    [FieldOffset(0x3C8)]
    [Source("6D7560 checks the space with it before it reserves")]
    public nint DebugAssetsCapacityEnd;

    /// <summary>Allocator of the test's list of asset IDs.</summary>
    [FieldOffset(0x3D0)]
    [Source("first member of the vector")]
    public nint DebugAssetIdAllocator;

    /// <summary>Start of the list of asset IDs the test goes through.</summary>
    [FieldOffset(0x3D8)]
    [Source("filled with the AssetEnvironmentGeometryParam rows that pass the filters below")]
    public nint DebugAssetIds;

    /// <summary>End of the list of asset IDs.</summary>
    [FieldOffset(0x3E0)]
    [Source("end of the vector, 6D7560 takes the length from it")]
    public nint DebugAssetIdsEnd;

    /// <summary>End of the memory of that list.</summary>
    [FieldOffset(0x3E8)]
    [Source("end of the memory of the vector, set by the constructor")]
    public nint DebugAssetIdsCapacityEnd;

    /// <summary>Asset the test is at.</summary>
    [FieldOffset(0x3F0)]
    [Source("index into the asset ID list")]
    public int DebugAssetIndex;

    /// <summary>Where the test places the next asset.</summary>
    [FieldOffset(0x400)]
    [Source("moved along X by each asset's width and the spacing")]
    public Vector4 DebugAssetPosition;

    /// <summary>Step of the asset test: 0 off, 1 makes the list of asset IDs, 2 creates the next asset, 3 waits for it, 5 removes every asset of the test.</summary>
    [FieldOffset(0x410)]
    [Source("6D7560 branches on it")]
    public int DebugCreateState;

    /// <summary>First asset category the test takes (AEG220).</summary>
    [FieldOffset(0x414)]
    [Source("6D7560 skips IDs whose first three digits (ID / 1000) are below it, 220 by default")]
    public int DebugMinAssetCategory;

    /// <summary>Last asset category the test takes.</summary>
    [FieldOffset(0x418)]
    [Source("6D7560 skips IDs whose first three digits are above it, 220 by default")]
    public int DebugMaxAssetCategory;

    /// <summary>First number inside a category the test takes.</summary>
    [FieldOffset(0x41C)]
    [Source("6D7560 skips IDs whose last three digits (ID % 1000) are below it")]
    public int DebugMinAssetNumber;

    /// <summary>Last number inside a category the test takes.</summary>
    [FieldOffset(0x420)]
    [Source("6D7560 skips IDs whose last three digits are above it, 5 by default")]
    public int DebugMaxAssetNumber;

    /// <summary>Gap in metres between two assets of the test.</summary>
    [FieldOffset(0x424)]
    [Source("added to X between two assets, 3 by default")]
    public float DebugAssetSpacing;

    /// <summary>Assets the test takes by behaviorType: 0 all, 1 type 1, 2 type 0, 3 type 2.</summary>
    [FieldOffset(0x438)]
    [Source("6D7560 compares AssetEnvironmentGeometryParam.behaviorType with it")]
    public int DebugBehaviorFilter;

    /// <summary>Assets the test takes: 0 all, 1 only breakable ones, 2 only ones that can't break.</summary>
    [FieldOffset(0x43C)]
    [Source("6D7560 tests hp of 0 or more with behaviorType other than 1")]
    public int DebugBreakableFilter;
}
