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
    [Source("update adds 1, blocks take turns by it")]
    public int FrameCount;

    /// <summary>Position the asset updates are measured from.</summary>
    [FieldOffset(0x70)]
    [Source("update stores the main player's position, or the current block's origin without a player")]
    public Vector4 PlayerPosition;

    /// <summary>Camera position the asset updates are measured from; the player position when there is no camera.</summary>
    [FieldOffset(0x80)]
    [Source("update stores the camera matrix's position")]
    public Vector4 CameraPosition;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public byte Unk_A8;

    [FieldOffset(0xA9)]
    public byte Unk_A9;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>At least one block needs the second half of the update.</summary>
    [FieldOffset(0xD0)]
    [Source("set when any block joins the list this frame")]
    public bool HasUpdatingBlocks;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>List of the blocks that need the second half of the update.</summary>
    [FieldOffset(0xE0)]
    [Source("blocks whose first pass returned true are added, the second pass walks and empties it")]
    public nint UpdatingBlockList;

    /// <summary>Number of blocks in that list.</summary>
    [FieldOffset(0xE8)]
    [Source("count beside the list")]
    public long UpdatingBlockCount;

    /// <summary>The three limits below apply; while it is off, assets are created without a limit.</summary>
    [FieldOffset(0x10A)]
    [Source("the frame limits are only compared while it is set, update clears it while the map is not ready or a cutscene asks for its assets")]
    public bool LimitsCreation;

    [FieldOffset(0x10B)]
    public byte Unk_10B;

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

    [FieldOffset(0x120)]
    public byte Unk_120;

    [FieldOffset(0x124)]
    public uint Unk_124;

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

    /// <summary>Counts from 40 to 0 over and over while the assets are not ready.</summary>
    [FieldOffset(0x170)]
    [Source("6D50B0 counts it down from 40 while the check below fails and starts again at 40, nothing else reads it")]
    public int NotReadyCountdown;

    /// <summary>The assets around the asked position have finished loading.</summary>
    [FieldOffset(0x174)]
    [Source("6D50B0 stores the answer of the block at the position and the larger tiles over it")]
    public bool IsReady;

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

    [FieldOffset(0x194)]
    public byte Unk_194;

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

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x278)]
    public ulong Unk_278;

    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    [FieldOffset(0x300)]
    public ulong Unk_300;

    [FieldOffset(0x308)]
    public ulong Unk_308;

    [FieldOffset(0x318)]
    public ulong Unk_318;

    [FieldOffset(0x320)]
    public ulong Unk_320;

    [FieldOffset(0x338)]
    public ulong Unk_338;

    [FieldOffset(0x340)]
    public ulong Unk_340;

    [FieldOffset(0x350)]
    public ulong Unk_350;

    [FieldOffset(0x358)]
    public ulong Unk_358;

    [FieldOffset(0x368)]
    public ulong Unk_368;

    [FieldOffset(0x370)]
    public ulong Unk_370;

    [FieldOffset(0x380)]
    public ulong Unk_380;

    [FieldOffset(0x388)]
    public ulong Unk_388;

    [FieldOffset(0x398)]
    public ulong Unk_398;

    [FieldOffset(0x3A0)]
    public ulong Unk_3A0;

    [FieldOffset(0x3B0)]
    public ulong Unk_3B0;

    /// <summary>Start of the list of assets the asset test created.</summary>
    [FieldOffset(0x3B8)]
    [Source("the test layout keeps the created assets here")]
    public nint DebugAssets;

    [FieldOffset(0x3C0)]
    public ulong Unk_3C0;

    [FieldOffset(0x3C8)]
    public ulong Unk_3C8;

    [FieldOffset(0x3D0)]
    public ulong Unk_3D0;

    /// <summary>Start of the list of asset IDs the test goes through.</summary>
    [FieldOffset(0x3D8)]
    [Source("filled with the AssetEnvironmentGeometryParam rows that pass the filters below")]
    public nint DebugAssetIds;

    [FieldOffset(0x3E0)]
    public ulong Unk_3E0;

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

    [FieldOffset(0x414)]
    public uint Unk_414;

    [FieldOffset(0x418)]
    public ulong Unk_418;

    [FieldOffset(0x420)]
    public uint Unk_420;

    /// <summary>Gap in metres between two assets of the test.</summary>
    [FieldOffset(0x424)]
    [Source("added to X between two assets, 3 by default")]
    public float DebugAssetSpacing;

    [FieldOffset(0x438)]
    public uint Unk_438;

    [FieldOffset(0x43C)]
    public uint Unk_43C;
}
