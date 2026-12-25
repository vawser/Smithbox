using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGeomManImp. Holds the assets of every loaded map block and drives their loading, updating and drawing</summary>
[GameClass("CS::CSWorldGeomManImp", Vtable = 0x2C33C90, Size = 0x450)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x450)]
public unsafe struct WorldGeomMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to 683000; set to argument rdx.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Allocator of the block tree.</summary>
    [FieldOffset(0x18)]
    [Source("7090A0 stores the heap beside the tree head")]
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
    [Source("71A7D0 lets every asset update while it is not 0; 710990 raises it to 1 during loading and cutscenes, 71A920 to 16 when assets are reloaded")]
    public int FullUpdateFrames;

    /// <summary>Frames counted, used to spread the block updates over several frames.</summary>
    [FieldOffset(0x50)]
    [Source("710990 adds 1 through 71A640 each update")]
    public int FrameCount;

    /// <summary>Frames added to the update interval of static assets away from the player, 1 by default.</summary>
    [FieldOffset(0x54)]
    [Source("71A7D0 adds it to the interval of assets marked static")]
    public byte StaticExtraInterval;

    /// <summary>The same for blocks near the player, 1 by default.</summary>
    [FieldOffset(0x55)]
    [Source("71A7D0 takes it instead of the byte before when the block is near")]
    public byte NearStaticExtraInterval;

    /// <summary>Frames between two updates of an asset, for detail levels 0 to 4, in blocks away from the player. 11, 9, 7, 3, 2 by default.</summary>
    [FieldOffset(0x56)]
    [Source("71A7D0 updates an asset when (its number + FrameCount) divides by the entry of its detail level")]
    public fixed byte UpdateIntervals[5];

    /// <summary>The same for blocks near the player. 9, 7, 3, 2, 1 by default.</summary>
    [FieldOffset(0x5B)]
    [Source("71A7D0 takes this table when IsNearBlock is set")]
    public fixed byte NearUpdateIntervals[5];

    /// <summary>The block being updated is near the player.</summary>
    [FieldOffset(0x6A)]
    [Source("71A320 sets it for each block before its update: the player's map, a tile over or in it, or a block within NearBlockDistance")]
    public bool IsNearBlock;

    /// <summary>Every asset of the block being updated is updated this frame.</summary>
    [FieldOffset(0x6B)]
    [Source("71A7D0 lets every asset update while it is set, 71A8F0 clears it after each block; nothing sets it")]
    public bool UpdatesAllInBlock;

    /// <summary>The block being updated has many assets.</summary>
    [FieldOffset(0x6D)]
    [Source("71A320 sets it when the block has at least LargeBlockAssetCount assets")]
    public bool IsLargeBlock;

    /// <summary>Blocks of some maps count as near when they are closer than this, 200 m by default.</summary>
    [FieldOffset(0x70)]
    [Source("71A320 compares the horizontal distance to the player with it")]
    public float NearBlockDistance;

    /// <summary>Number of assets from which a block counts as large, 800 by default.</summary>
    [FieldOffset(0x74)]
    [Source("71A320 compares the number of assets of the block with it")]
    public int LargeBlockAssetCount;

    /// <summary>Allocator of the tree of waiting asset packets.</summary>
    [FieldOffset(0x78)]
    [Source("7090A0 stores the heap beside the tree head")]
    public nint WaitingPacketAllocator;

    /// <summary>Head of the tree of asset packets kept for map blocks that are not loaded yet, by map ID.</summary>
    [FieldOffset(0x80)]
    [Source("70F7F0 and 70F4E0 add asset packets from other players here when the map block is not loaded, 70C6A0 takes them out by map ID when the block loads")]
    public nint WaitingPacketTree;

    /// <summary>Number of maps in that tree.</summary>
    [FieldOffset(0x88)]
    [Source("7090A0 sets up the tree with its size here")]
    public long WaitingPacketMapCount;

    /// <summary>Position the asset updates are measured from.</summary>
    [FieldOffset(0x90)]
    [Source("update stores the main player's position, or the current block's origin without a player")]
    public Vector4 PlayerPosition;

    /// <summary>Camera position the asset updates are measured from; the player position when there is no camera.</summary>
    [FieldOffset(0xA0)]
    [Source("update stores the camera matrix's position")]
    public Vector4 CameraPosition;

    /// <summary>Allocator of the tree of asset names to reload.</summary>
    [FieldOffset(0xB0)]
    [Source("7090A0 stores the heap beside the tree head")]
    public nint ReloadAssetAllocator;

    /// <summary>Head of the tree of asset names waiting to be reloaded.</summary>
    [FieldOffset(0xB8)]
    [Source("70DB20 prepares each name in every block, 70D9B0 reloads them and empties the tree")]
    public nint ReloadAssetNames;

    /// <summary>Number of asset names waiting to be reloaded.</summary>
    [FieldOffset(0xC0)]
    [Source("70DB20 and 70D9B0 return while it is 0")]
    public long ReloadAssetCount;

    /// <summary>A block is not ready for the reload yet.</summary>
    [FieldOffset(0xC8)]
    [Source("70DB20 sets it when a block is not ready for a name, the reload then waits")]
    public bool IsReloadNotReady;

    /// <summary>The asset reload may go on. Off while shader and material files are being reloaded.</summary>
    [FieldOffset(0xC9)]
    [Source("70DB20 lets the asset reload go on only while it is set, like in ER where the graphics step clears it during a shader and material reload")]
    public bool IsReloadAllowed;

    /// <summary>Allocator of the sound object tree.</summary>
    [FieldOffset(0xD0)]
    [Source("7090A0 stores the heap beside the tree head")]
    public nint SoundObjectAllocator;

    /// <summary>Head of the tree of asset sound objects, by asset name.</summary>
    [FieldOffset(0xD8)]
    [Source("710990 walks it and updates its entries, up to 256 a frame")]
    public nint SoundObjectTree;

    /// <summary>Number of sound objects in the tree.</summary>
    [FieldOffset(0xE0)]
    [Source("710990 takes it as the number of sound objects to update")]
    public long SoundObjectCount;

    /// <summary>Tree entry of the sound object that is updated next.</summary>
    [FieldOffset(0xE8)]
    [Source("710990 goes on from here each frame")]
    public nint SoundObjectCursor;

    /// <summary>At least one block needs the second half of the update.</summary>
    [FieldOffset(0xF0)]
    [Source("set when any block joins the list this frame")]
    public bool HasUpdatingBlocks;

    /// <summary>Allocator of the list of blocks that need the second half of the update.</summary>
    [FieldOffset(0xF8)]
    [Source("708D70 creates the list with it")]
    public nint UpdatingBlockAllocator;

    /// <summary>List of the blocks that need the second half of the update.</summary>
    [FieldOffset(0x100)]
    [Source("blocks whose first pass returned true are added, the second pass walks and empties it")]
    public nint UpdatingBlockList;

    /// <summary>Number of blocks in that list.</summary>
    [FieldOffset(0x108)]
    [Source("710990 adds 1 per block in the list, 710400 clears it with the list")]
    public long UpdatingBlockCount;

    /// <summary>Assets that have not reached their wanted detail level yet.</summary>
    [FieldOffset(0x110)]
    [Source("710990 adds up the count of each block, 6F0CA0 counts an asset whose current detail level is not the wanted one")]
    public int LevelPendingCount;

    /// <summary>Static assets whose collision is not ready yet.</summary>
    [FieldOffset(0x114)]
    [Source("710990 adds up the count of each block, 6F0CA0 counts a static asset whose collision object is not ready")]
    public int CollisionPendingCount;

    /// <summary>Breakable assets that are not loaded yet.</summary>
    [FieldOffset(0x118)]
    [Source("710990 adds up the count of each block, 6F0CA0 counts breakable assets that are not loaded yet")]
    public int BreakablePendingCount;

    /// <summary>Assets in the update lists of all blocks this frame.</summary>
    [FieldOffset(0x120)]
    [Source("710990 adds up the number of assets each block goes through")]
    public int UpdatedAssetCount;

    /// <summary>Number of sound objects at the last update.</summary>
    [FieldOffset(0x124)]
    [Source("710990 copies the size of the sound object tree")]
    public int UpdatedSoundObjectCount;

    /// <summary>The collision of the assets of every block is ready.</summary>
    [FieldOffset(0x128)]
    [Source("710990 sets it when every block reports that no static collision and no breakable asset is pending")]
    public bool AreCollisionsReady;

    /// <summary>The assets of every block are ready.</summary>
    [FieldOffset(0x129)]
    [Source("710990 sets it when every block reports that its assets have reached their wanted detail level")]
    public bool AreAssetsReady;

    /// <summary>The three limits below apply; while it is off, assets are created without a limit.</summary>
    [FieldOffset(0x12A)]
    [Source("the frame limits are only compared while it is set, update clears it while the map is not ready or a cutscene asks for its assets")]
    public bool LimitsCreation;

    /// <summary>The limit for grouped assets applies. Off during loading and cutscenes.</summary>
    [FieldOffset(0x12B)]
    [Source("710990 sets it beside LimitsCreation")]
    public bool LimitsGroupCreation;

    /// <summary>Assets created this frame.</summary>
    [FieldOffset(0x12C)]
    [Source("710990 clears it each update, 6F0CA0 adds 1 for an asset of an open world tile that is still to be created")]
    public int CreatedCount;

    /// <summary>Assets stop being created for the frame at this count, 1000 by default.</summary>
    [FieldOffset(0x130)]
    [Source("7090A0 sets 1000")]
    public int CreateLimit;

    /// <summary>Most assets created in one frame before those asked for with priority stop too, 1500 by default.</summary>
    [FieldOffset(0x134)]
    [Source("7090A0 sets 1500, beside the normal limit as in ER")]
    public int HighPriorityCreateLimit;

    /// <summary>Count of created assets at which grouped assets stop being created for the frame, 2000 by default.</summary>
    [FieldOffset(0x138)]
    [Source("7090A0 sets 2000, beside the normal limit as in ER")]
    public int GroupCreateLimit;

    /// <summary>Asset models queued for creation this frame.</summary>
    [FieldOffset(0x13C)]
    [Source("cleared each update, the model creation queue adds 1")]
    public int ModelCreatedCount;

    /// <summary>Created models are counted this frame.</summary>
    [FieldOffset(0x140)]
    [Source("6DF580 counts a created model only while it is set, 710990 copies it from the flag of normal play")]
    public bool CountsCreatedModels;

    /// <summary>Physics load of the assets added up so far.</summary>
    [FieldOffset(0x144)]
    [Source("inferred: 6F9650 and 6FDF20 add a count from each asset's physics object, 710320 empties it after each pass of the physics update")]
    public int PhysicsLoadSum;

    /// <summary>Physics load of the assets at the last count.</summary>
    [FieldOffset(0x148)]
    [Source("inferred: 710320 copies the sum here before it empties it")]
    public int PhysicsLoad;

    /// <summary>How far the physics of assets is cut back; 0 for not at all.</summary>
    [FieldOffset(0x14C)]
    [Source("inferred: 710320 stores the load divided by 200 and hands it to every dynamic asset, 6F9650 raises an asset's own level to it")]
    public int PhysicsReductionLevel;

    /// <summary>Network receiver for asset state packets.</summary>
    [FieldOffset(0x150)]
    [Source("update receives asset packets with it into the buffer below")]
    public nint StateReceiver;

    /// <summary>Network sender for asset state packets.</summary>
    [FieldOffset(0x158)]
    [Source("every block sends its asset packets through it")]
    public nint StateSender;

    /// <summary>Buffer for one asset state packet.</summary>
    [FieldOffset(0x160)]
    [Source("32-byte buffer handed to the receiver and sender")]
    public nint StatePacket;

    /// <summary>Network receiver for the breaking of dynamic assets.</summary>
    [FieldOffset(0x168)]
    [Source("update receives packets of up to 100 bytes with it, each entry names a dynamic asset and is handed to its break call")]
    public nint BreakReceiver;

    /// <summary>Network sender for the breaking of dynamic assets.</summary>
    [FieldOffset(0x170)]
    [Source("6E55F0 writes each block's waiting breaks into packets of up to 100 bytes and sends them through it")]
    public nint BreakSender;

    /// <summary>Buffer for one packet of the second kind.</summary>
    [FieldOffset(0x178)]
    [Source("100-byte buffer handed to the second receiver and sender")]
    public nint BreakPacket;

    /// <summary>Network receiver for a yes/no flag of dynamic assets.</summary>
    [FieldOffset(0x180)]
    [Source("70FDE0 receives packets of up to 32 bytes with it; 6E8E00 sets one bit of each named dynamic asset, or GeomNonActiveBlockMan keeps it when the block is not loaded")]
    public nint AssetFlagReceiver;

    /// <summary>Network sender for the same flag of dynamic assets.</summary>
    [FieldOffset(0x188)]
    [Source("6E8EC0 writes each block's waiting changes into packets and sends them through it")]
    public nint AssetFlagSender;

    /// <summary>Buffer for one packet of that flag.</summary>
    [FieldOffset(0x190)]
    [Source("32-byte buffer handed to that receiver and sender, functions 70FDE0 and 6E8EC0")]
    public nint AssetFlagPacket;

    /// <summary>Assets put back to their first state each frame during a world reset; 0 when none runs.</summary>
    [FieldOffset(0x198)]
    [Source("710990 resets this many assets and sets it to 0 when the index reaches the count")]
    public int ResetsPerFrame;

    /// <summary>Assets the reset has to go through.</summary>
    [FieldOffset(0x19C)]
    [Source("number of assets collected from the blocks, a change starts over")]
    public int ResetTargetCount;

    /// <summary>Next asset to reset.</summary>
    [FieldOffset(0x1A0)]
    [Source("counts up to the target count")]
    public int ResetIndex;

    /// <summary>No asset reset is running.</summary>
    [FieldOffset(0x1A4)]
    [Source("cleared when a reset starts, set when the index reaches the count")]
    public bool IsResetFinished;

    /// <summary>Counts from 40 to 0 over and over while the shapes of broken assets are captured. Only used by the developers.</summary>
    [FieldOffset(0x1A8)]
    [Source("711570 counts it down from 40 while the capture (6EAFE0) isn't done and starts again at 40, nothing else reads it")]
    public int BreakCaptureCountdown;

    /// <summary>The capture of the shapes of the map's broken assets has finished. Only used by the developers.</summary>
    [FieldOffset(0x1AC)]
    [Source("711570 stores the answer of 6EAFE0, which breaks each asset of a block and writes \"cap_breakgeom:\" files (6F2A80)")]
    public bool IsBreakCaptureDone;

    /// <summary>Multiplayer is on or being prepared; assets are switched for it.</summary>
    [FieldOffset(0x1AE)]
    [Source("710990 sets it as in ER and hands changes to every block")]
    public bool IsMultiplay;

    /// <summary>Four groups of five values: base distance, factor on the asset's size, smallest, largest, and extra margin before it changes back.</summary>
    [FieldOffset(0x1B0)]
    [Source("an instance multiplies its size by the second value, adds the first and clamps between the third and fourth")]
    public fixed float DrawRangeSettings[20];

    /// <summary>Creates rolling objects and environment objects around the player.</summary>
    [FieldOffset(0x200)]
    [Source("created by the constructor, updated each frame")]
    public RuntimeAssetSpawner* RuntimeAssetSpawner;

    /// <summary>Updates the blocks' assets on several threads.</summary>
    [FieldOffset(0x208)]
    [Source("blocks are added to it and updated on worker threads")]
    public WorldBlockGeomUpdater* BlockUpdater;

    [FieldOffset(0x210)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x238)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_238;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x263)]
    public byte Unk_263;

    /// <summary>Setting that turns off the limits on assets created per frame.</summary>
    [FieldOffset(0x266)]
    [Source("710990 clears LimitsCreation every frame while it is set; nothing sets it")]
    public bool DisableCreationLimits;

    /// <summary>Setting that turns off the limit for grouped assets.</summary>
    [FieldOffset(0x267)]
    [Source("710990 clears LimitsGroupCreation every frame while it is set; nothing sets it")]
    public bool DisableGroupCreationLimit;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 7275C0; passed as rdx to 7266C0.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x288)]
    public ulong Unk_288;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x298)]
    public ulong Unk_298;

    /// <summary>Not named yet. Seen: set to the result of 186E39; points to an object: reads its +8 (UInt64); address passed as rcx to 44E270.</summary>
    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x300)]
    public ulong Unk_300;

    /// <summary>Not named yet. Seen: set to the result of 186E39; points to an object: reads its +8 (UInt64); address passed as rcx to 44E270.</summary>
    [FieldOffset(0x318)]
    public ulong Unk_318;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x320)]
    public ulong Unk_320;

    /// <summary>Allocator of the test's asset list.</summary>
    [FieldOffset(0x3C0)]
    [Source("first member of the vector")]
    public nint DebugAssetAllocator;

    /// <summary>Start of the list of assets the asset test created.</summary>
    [FieldOffset(0x3C8)]
    [Source("the test layout keeps the created assets here")]
    public nint DebugAssets;

    /// <summary>End of that list.</summary>
    [FieldOffset(0x3D0)]
    [Source("end of the vector, 7148C0 adds each new asset there")]
    public nint DebugAssetsEnd;

    /// <summary>End of the memory of that list.</summary>
    [FieldOffset(0x3D8)]
    [Source("7148C0 compares the end with it before it adds")]
    public nint DebugAssetsCapacityEnd;

    /// <summary>Allocator of the test's list of asset IDs.</summary>
    [FieldOffset(0x3E0)]
    [Source("first member of the vector")]
    public nint DebugAssetIdAllocator;

    /// <summary>Start of the list of asset IDs the test goes through.</summary>
    [FieldOffset(0x3E8)]
    [Source("filled with the AssetEnvironmentGeometryParam rows that pass the filters below")]
    public nint DebugAssetIds;

    /// <summary>End of the list of asset IDs.</summary>
    [FieldOffset(0x3F0)]
    [Source("end of the vector, 7148C0 takes the length from it")]
    public nint DebugAssetIdsEnd;

    /// <summary>End of the memory of that list.</summary>
    [FieldOffset(0x3F8)]
    [Source("7148C0 checks the space with it")]
    public nint DebugAssetIdsCapacityEnd;

    /// <summary>Asset the test is at.</summary>
    [FieldOffset(0x400)]
    [Source("index into the asset ID list")]
    public int DebugAssetIndex;

    /// <summary>Where the test places the next asset.</summary>
    [FieldOffset(0x410)]
    [Source("moved along X by each asset's width and the spacing")]
    public Vector4 DebugAssetPosition;

    /// <summary>Step of the asset test: 0 off, 1 makes the list of asset IDs, 2 creates the next asset, 3 waits for it, 5 removes every asset of the test.</summary>
    [FieldOffset(0x420)]
    [Source("7148C0 branches on it")]
    public int DebugCreateState;

    /// <summary>First asset category the test takes (AEG220).</summary>
    [FieldOffset(0x424)]
    [Source("7148C0 skips IDs whose first three digits (ID / 1000) are below it, 220 by default")]
    public int DebugMinAssetCategory;

    /// <summary>Last asset category the test takes.</summary>
    [FieldOffset(0x428)]
    [Source("7148C0 skips IDs whose first three digits are above it, 220 by default")]
    public int DebugMaxAssetCategory;

    /// <summary>First number inside a category the test takes.</summary>
    [FieldOffset(0x42C)]
    [Source("7148C0 skips IDs whose last three digits (ID % 1000) are below it")]
    public int DebugMinAssetNumber;

    /// <summary>Last number inside a category the test takes.</summary>
    [FieldOffset(0x430)]
    [Source("7148C0 skips IDs whose last three digits are above it, 5 by default")]
    public int DebugMaxAssetNumber;

    /// <summary>Gap in metres between two assets of the test.</summary>
    [FieldOffset(0x434)]
    [Source("added to X between two assets, 3 by default")]
    public float DebugAssetSpacing;

    /// <summary>Assets the test takes by behaviorType: 0 all, 1 type 1, 2 type 0, 3 type 2.</summary>
    [FieldOffset(0x448)]
    [Source("7148C0 compares AssetEnvironmentGeometryParam.behaviorType with it")]
    public int DebugBehaviorFilter;

    /// <summary>Assets the test takes: 0 all, 1 only breakable ones, 2 only ones that can't break.</summary>
    [FieldOffset(0x44C)]
    [Source("7148C0 tests hp of 0 or more with behaviorType other than 1")]
    public int DebugBreakableFilter;
}
