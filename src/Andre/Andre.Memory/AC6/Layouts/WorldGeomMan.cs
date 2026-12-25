using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldGeomManImp. Holds the assets of every loaded map block and drives their loading, updating and drawing</summary>
[GameClass("CS::CSWorldGeomManImp", Vtable = 0x38C66C8, Size = 0x320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct WorldGeomMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps.</summary>
    [FieldOffset(0x10)]
    [Source("constructor BEC520 stores its argument, B314F0 and BCA4B0 look a map's block up in it with B7EBB0")]
    public WorldRes* WorldRes;

    /// <summary>Allocator of the block tree.</summary>
    [FieldOffset(0x18)]
    [Source("constructor BEC520 stores the heap beside the tree head")]
    public nint BlockTreeAllocator;

    /// <summary>Head of the tree of loaded map blocks, by map ID.</summary>
    [FieldOffset(0x20)]
    [Source("BF19D0 walks it, BF08A0 adds a block by map ID; the value (+28 of an entry) is the block's WorldBlockGeom")]
    public nint BlockTree;

    /// <summary>Number of map blocks in the tree.</summary>
    [FieldOffset(0x28)]
    [Source("constructor BEC520 sets 0 beside the tree head")]
    public long BlockCount;

    /// <summary>Allocator of the second block tree.</summary>
    [FieldOffset(0x30)]
    [Source("constructor BEC520 stores the heap here")]
    public nint SecondBlockTreeAllocator;

    /// <summary>Head of a second tree of map blocks.</summary>
    [FieldOffset(0x38)]
    [Source("same kind of tree as BlockTree: BEE6C0 goes through this one first and then through the other")]
    public nint SecondBlockTree;

    /// <summary>Number of map blocks in the second tree.</summary>
    [FieldOffset(0x40)]
    [Source("constructor BEC520 builds it with the second tree")]
    public long SecondBlockCount;

    /// <summary>Map block that was added on its own, outside the normal loading; null for none.</summary>
    [FieldOffset(0x48)]
    [Source("BF08A0 makes one block, updates it until its assets are loaded and stores it here and in the tree; BF0BD0 removes it")]
    public WorldBlockGeom* ExtraBlock;

    /// <summary>Not named yet. Seen: used in imul with WorldGeomMan&lt;CS::CSWorldGeomManImp&gt;+290.</summary>
    [FieldOffset(0x68)]
    public int Unk_68;

    /// <summary>Allocator of the tree of asset names to reload.</summary>
    [FieldOffset(0xB0)]
    [Source("constructor BEC520 stores the heap beside the tree head")]
    public nint ReloadAssetAllocator;

    /// <summary>Head of the tree of asset names waiting to be reloaded.</summary>
    [FieldOffset(0xB8)]
    [Source("BEFDF0 prepares each name in every block, BEFC80 reloads them and empties the tree")]
    public nint ReloadAssetNames;

    /// <summary>Number of asset names waiting to be reloaded.</summary>
    [FieldOffset(0xC0)]
    [Source("BEFDF0 and BEFC80 return while it is 0")]
    public long ReloadAssetCount;

    /// <summary>Allocator of the sound object tree.</summary>
    [FieldOffset(0xC8)]
    [Source("constructor BEC520 stores the heap beside the tree head")]
    public nint SoundObjectAllocator;

    /// <summary>Head of the tree of asset sound objects, by asset name.</summary>
    [FieldOffset(0xD0)]
    [Source("BEEF90 looks an asset up here by name; BF19D0 updates the objects and deletes unused ones")]
    public nint SoundObjectTree;

    /// <summary>Number of sound objects in the tree.</summary>
    [FieldOffset(0xD8)]
    [Source("BF19D0 limits its loop with it and copies it to UpdatedSoundObjectCount")]
    public long SoundObjectCount;

    /// <summary>Tree entry of the sound object that is updated next.</summary>
    [FieldOffset(0xE0)]
    [Source("BF19D0 updates a limited number of sound objects a frame and goes on from here")]
    public nint SoundObjectCursor;

    /// <summary>At least one block needs the second half of the update.</summary>
    [FieldOffset(0xE8)]
    [Source("BF19D0 clears it and sets it when a block's first pass (BC1D40) returns true")]
    public bool HasUpdatingBlocks;

    /// <summary>Allocator of the list of blocks that need the second half of the update.</summary>
    [FieldOffset(0xF0)]
    [Source("BED3D0 frees the list after it with it")]
    public nint UpdatingBlockAllocator;

    /// <summary>List of the blocks that need the second half of the update.</summary>
    [FieldOffset(0xF8)]
    [Source("BF19D0 adds a block here, BF1820 goes through the list")]
    public nint UpdatingBlockList;

    /// <summary>Number of blocks in that list.</summary>
    [FieldOffset(0x100)]
    [Source("BF19D0 adds 1 for each block in the list")]
    public long UpdatingBlockCount;

    /// <summary>Assets that have not reached their wanted detail level yet.</summary>
    [FieldOffset(0x108)]
    [Source("BF19D0 adds up the count of each block")]
    public int LevelPendingCount;

    /// <summary>Static assets whose collision is not ready yet.</summary>
    [FieldOffset(0x10C)]
    [Source("BF19D0 adds up the count of each block")]
    public int CollisionPendingCount;

    /// <summary>Breakable assets that are not loaded yet.</summary>
    [FieldOffset(0x110)]
    [Source("BF19D0 adds up the count of each block")]
    public int BreakablePendingCount;

    /// <summary>Number of sound objects at the last update.</summary>
    [FieldOffset(0x11C)]
    [Source("BF19D0 copies the size of the sound object tree")]
    public int UpdatedSoundObjectCount;

    /// <summary>Asset models queued for creation this frame.</summary>
    [FieldOffset(0x124)]
    [Source("BF19D0 clears it, BB8A60 and BB8B50 add 1, BEA930 makes no more models above a limit")]
    public int ModelCreatedCount;

    /// <summary>Created models are counted this frame.</summary>
    [FieldOffset(0x128)]
    [Source("BB8A60 and BB8B50 add to ModelCreatedCount only when it is set; BF19D0 fills it from a global switch")]
    public bool CountsCreatedModels;

    /// <summary>Network receiver for asset state packets.</summary>
    [FieldOffset(0x130)]
    [Source("BEDD20 receives asset packets of 32 bytes with it")]
    public nint StateReceiver;

    /// <summary>Network sender for asset state packets.</summary>
    [FieldOffset(0x138)]
    [Source("BEDE00 hands it to every block for its asset packets")]
    public nint StateSender;

    /// <summary>Buffer for one asset state packet.</summary>
    [FieldOffset(0x140)]
    [Source("32 byte buffer that BEDD20 receives into and BEDE00 sends from")]
    public nint StatePacket;

    /// <summary>Network receiver for the breaking of assets.</summary>
    [FieldOffset(0x148)]
    [Source("BEDF60 receives packets of up to 100 bytes with it and hands them to the block of the map ID (BBD7B0)")]
    public nint BreakReceiver;

    /// <summary>Network sender for the breaking of assets.</summary>
    [FieldOffset(0x150)]
    [Source("constructor BEC520 makes it between the receiver and the packet; the other two follow the same order as for the state packets")]
    public nint BreakSender;

    /// <summary>Buffer for one break packet.</summary>
    [FieldOffset(0x158)]
    [Source("100 byte buffer BEDF60 receives into")]
    public nint BreakPacket;

    /// <summary>Assets put back to their first state each frame during a world reset; 0 when none runs.</summary>
    [FieldOffset(0x160)]
    [Source("BF19D0 resets this many assets a frame and sets it to 0 at the end")]
    public int ResetsPerFrame;

    /// <summary>Assets the reset has to go through.</summary>
    [FieldOffset(0x164)]
    [Source("BF19D0 collects the assets of all blocks and starts over when their number changes")]
    public int ResetTargetCount;

    /// <summary>Next asset to reset.</summary>
    [FieldOffset(0x168)]
    [Source("BF19D0 counts up to the target count")]
    public int ResetIndex;

    /// <summary>No asset reset is running.</summary>
    [FieldOffset(0x16C)]
    [Source("constructor sets 1, BF19D0 clears it when a reset starts and sets it when the index reaches the count")]
    public bool IsResetFinished;

    /// <summary>Counts from 40 to 0 over and over while break geometry is captured.</summary>
    [FieldOffset(0x170)]
    [Source("BF2A60, a function for the developers, counts it down from 40 while the capture of a map is not done (BC2C30) and starts again at 40; nothing else reads it")]
    public int BreakGeomCaptureCountdown;

    /// <summary>The capture of the map's broken assets has finished. Only used by the developers.</summary>
    [FieldOffset(0x174)]
    [Source("BF2A60 stores whether every block of the asked map is done with BC2C30, which breaks each asset, lets it settle and writes cap_breakgeom files")]
    public bool IsBreakGeomCaptureDone;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 2923590; address passed as rcx to 2923560.</summary>
    [FieldOffset(0x178)]
    public uint Unk_178;

    /// <summary>Four groups of five values: base distance, factor on the asset's size, smallest, largest, and extra margin before it changes back.</summary>
    [FieldOffset(0x17C)]
    [Source("constructor BEC520 fills four groups; BE58B0 works out the draw distances of an asset with them")]
    public fixed float DrawRangeSettings[20];

    /// <summary>Creates rolling objects around the player.</summary>
    [FieldOffset(0x1D0)]
    [Source("constructor BEC520 creates it (0xC8 bytes), BF19D0 updates it each frame with BB6A00")]
    public RuntimeAssetSpawner* RuntimeAssetSpawner;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x1D8)]
    public nint DLNonCopyable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x250)]
    public ulong Unk_250;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 18.</summary>
    [FieldOffset(0x268)]
    public ulong Unk_268;

    /// <summary>Not named yet. Seen: imul WorldGeomMan&lt;CS::CSWorldGeomManImp&gt;+68.</summary>
    [FieldOffset(0x290)]
    public uint Unk_290;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2A1)]
    public byte Unk_2A1;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2A2)]
    public byte Unk_2A2;

    /// <summary>Broken assets fall freely after some time.</summary>
    [FieldOffset(0x2A4)]
    [Source("BD1CE0 marks a broken asset as falling after a time only when it is set")]
    public bool HasFragmentFallTime;

    /// <summary>Seconds from the break until a broken asset falls freely.</summary>
    [FieldOffset(0x2A8)]
    [Source("BD1CE0 compares the time since the break (+7E4 of the asset) with it and then marks the asset as falling; 2 seconds from the constructor")]
    public float FragmentFallTime;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2AC)]
    public byte Unk_2AC;

    /// <summary>Not named yet. Seen: mulss WorldGeomMan&lt;CS::CSWorldGeomManImp&gt;+2B0; used in mulss with WorldGeomMan&lt;CS::CSWorldGeomManImp&gt;+2B0.</summary>
    [FieldOffset(0x2B0)]
    public float Unk_2B0;

    [FieldOffset(0x2B8)]
    public float Unk_2B8;

    [FieldOffset(0x2BC)]
    public float Unk_2BC;

    /// <summary>Not named yet. Seen: compared with CS::CSFlipperImp+270.</summary>
    [FieldOffset(0x2C0)]
    public float Unk_2C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to BF6AE0.</summary>
    [FieldOffset(0x308)]
    public ulong Unk_308;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to BF6AE0.</summary>
    [FieldOffset(0x310)]
    public ulong Unk_310;
}
