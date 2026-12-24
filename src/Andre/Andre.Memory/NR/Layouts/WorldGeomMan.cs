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

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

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

    /// <summary>Frames counted, used to spread the block updates over several frames.</summary>
    [FieldOffset(0x50)]
    [Source("710990 adds 1 through 71A640 each update")]
    public int FrameCount;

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

    [FieldOffset(0xC9)]
    public byte Unk_C9;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>At least one block needs the second half of the update.</summary>
    [FieldOffset(0xF0)]
    [Source("set when any block joins the list this frame")]
    public bool HasUpdatingBlocks;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>List of the blocks that need the second half of the update.</summary>
    [FieldOffset(0x100)]
    [Source("blocks whose first pass returned true are added, the second pass walks and empties it")]
    public nint UpdatingBlockList;

    /// <summary>Number of blocks in that list.</summary>
    [FieldOffset(0x108)]
    [Source("710990 adds 1 per block in the list, 710400 clears it with the list")]
    public long UpdatingBlockCount;

    /// <summary>The three limits below apply; while it is off, assets are created without a limit.</summary>
    [FieldOffset(0x12A)]
    [Source("the frame limits are only compared while it is set, update clears it while the map is not ready or a cutscene asks for its assets")]
    public bool LimitsCreation;

    [FieldOffset(0x12B)]
    public byte Unk_12B;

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

    /// <summary>Counts from 40 to 0 over and over while the assets are not ready.</summary>
    [FieldOffset(0x1A8)]
    [Source("711570 counts it down from 40 while the check below fails and starts again at 40, nothing else reads it")]
    public int NotReadyCountdown;

    /// <summary>The assets around the asked position have finished loading.</summary>
    [FieldOffset(0x1AC)]
    [Source("711570 stores the answer of the block at the position and the larger tiles over it")]
    public bool IsReady;

    [FieldOffset(0x1AE)]
    public byte Unk_1AE;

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

    [FieldOffset(0x263)]
    public byte Unk_263;

    [FieldOffset(0x266)]
    public byte Unk_266;

    [FieldOffset(0x267)]
    public byte Unk_267;

    [FieldOffset(0x278)]
    public ulong Unk_278;

    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x288)]
    public ulong Unk_288;

    [FieldOffset(0x298)]
    public ulong Unk_298;

    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    [FieldOffset(0x300)]
    public ulong Unk_300;

    [FieldOffset(0x318)]
    public ulong Unk_318;

    [FieldOffset(0x320)]
    public ulong Unk_320;

    /// <summary>Start of the list of assets the asset test created.</summary>
    [FieldOffset(0x3C8)]
    [Source("the test layout keeps the created assets here")]
    public nint DebugAssets;

    [FieldOffset(0x3D0)]
    public ulong Unk_3D0;

    [FieldOffset(0x3D8)]
    public ulong Unk_3D8;

    /// <summary>Start of the list of asset IDs the test goes through.</summary>
    [FieldOffset(0x3E8)]
    [Source("filled with the AssetEnvironmentGeometryParam rows that pass the filters below")]
    public nint DebugAssetIds;

    [FieldOffset(0x3F0)]
    public ulong Unk_3F0;

    [FieldOffset(0x3F8)]
    public ulong Unk_3F8;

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

    [FieldOffset(0x424)]
    public uint Unk_424;

    [FieldOffset(0x428)]
    public ulong Unk_428;

    [FieldOffset(0x430)]
    public uint Unk_430;

    /// <summary>Gap in metres between two assets of the test.</summary>
    [FieldOffset(0x434)]
    [Source("added to X between two assets, 3 by default")]
    public float DebugAssetSpacing;

    [FieldOffset(0x448)]
    public uint Unk_448;

    [FieldOffset(0x44C)]
    public uint Unk_44C;
}
