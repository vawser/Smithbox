using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventFlagManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEventFlagManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x238)]
public unsafe struct EventFlagMan
{
    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Heap the flag blocks come from.</summary>
    [FieldOffset(0x8)]
    [Source("5F9F20 stores the constructor's heap, 5FA340 takes single flag blocks from it")]
    public nint BlockHeap;

    [FieldOffset(0x10)]
    [Source("event flag viewer trace: 7 digits of a flag ID say its block")]
    public int BlockDigits;

    [FieldOffset(0x14)]
    [Source("event flag viewer trace: 10 to the power of BlockDigits")]
    public int BlockModulo;

    [FieldOffset(0x18)]
    [Source("event flag viewer trace: the last 3 digits say the flag in the block")]
    public int FlagDigits;

    [FieldOffset(0x1C)]
    [Source("event flag viewer trace: 1000")]
    public int FlagsPerBlock;

    [FieldOffset(0x20)]
    [Source("event flag viewer trace: 125")]
    public int BytesPerBlock;

    [FieldOffset(0x24)]
    [Source("event flag viewer trace")]
    public int SlotCount;

    [FieldOffset(0x28)]
    [Source("event flag viewer trace: the flags, BytesPerBlock for each slot, fixed while the game runs")]
    public nint Buffer;

    [FieldOffset(0x30)]
    [Source("map allocator beside BlockTreeHead")]
    public nint BlockTreeAllocator;

    [FieldOffset(0x38)]
    [Source("event flag viewer trace: head of the map from block to slot")]
    public nint BlockTreeHead;

    [FieldOffset(0x48)]
    [Source("list allocator, 5FA340 adds a node with it")]
    public nint ExtraBlocksAllocator;

    /// <summary>Head of the list of flag blocks that lie outside Buffer.</summary>
    [FieldOffset(0x50)]
    [Source("5FA340 adds each block it allocates, 5FA250 clears their flags")]
    public nint ExtraBlocksHead;

    [FieldOffset(0x58)]
    [Source("list size beside its head")]
    public long ExtraBlockCount;

    [FieldOffset(0x78)]
    [Source("event flag viewer trace: 0 is the normal layout")]
    public int LayoutMode;

    /// <summary>The temporary flags of the maps are not reset, neither at an event reset nor when a map block becomes inactive.</summary>
    [FieldOffset(0x7C)]
    [Source("5D20C0 sets it when a special layout is chosen or left, 5D2AE0 clears it in the normal layout; 5D2E90 and 5D2F40 leave the flags of the maps alone while it is set")]
    public bool KeepMapFlags;

    /// <summary>The next event reset leaves the temporary event flags as they are.</summary>
    [FieldOffset(0x7D)]
    [Source("5D2E90 skips the flag reset when set, then clears it")]
    public bool KeepFlagsOnNextReset;

    [FieldOffset(0x80)]
    [Source("vector allocator")]
    public nint HostOnlyFlagsAllocator;

    /// <summary>Sorted IDs of the event flags that only the host of a session may send to the others.</summary>
    [FieldOffset(0x88)]
    [Source("constructor 5D41D0 fills it from a table of ID ranges, 5D5310 searches it; 5D2A60 lets only the host send these flags")]
    public nint HostOnlyFlagsBegin;

    [FieldOffset(0x90)]
    [Source("vector end")]
    public nint HostOnlyFlagsEnd;

    [FieldOffset(0x98)]
    [Source("vector end of the allocated memory")]
    public nint HostOnlyFlagsCapacityEnd;

    [FieldOffset(0xA0)]
    [Source("vector allocator")]
    public nint UnsyncedFlagsAllocator;

    /// <summary>Sorted IDs of event flags that are never sent to or taken from other players.</summary>
    [FieldOffset(0xA8)]
    [Source("constructor 5D3F60 fills it from a table of ID ranges, 5D52A0 searches it; 5D2A60 and 5D3720 refuse these flags")]
    public nint UnsyncedFlagsBegin;

    [FieldOffset(0xB0)]
    [Source("vector end")]
    public nint UnsyncedFlagsEnd;

    [FieldOffset(0xB8)]
    [Source("vector end of the allocated memory")]
    public nint UnsyncedFlagsCapacityEnd;

    [FieldOffset(0xC0)]
    [Source("list allocator")]
    public nint ChangedFlagsAllocator;

    /// <summary>Head of the list of flag changes that wait to be sent.</summary>
    [FieldOffset(0xC8)]
    [Source("5D3410 adds the flags that it sets, 5D3140 takes them out")]
    public nint ChangedFlagsHead;

    [FieldOffset(0xD0)]
    [Source("list size beside its head")]
    public long ChangedFlagCount;

    [FieldOffset(0xD8)]
    [Source("list allocator")]
    public nint DmyMultiNetworkFlagsAllocator;

    /// <summary>Head of the list of flag changes to apply later.</summary>
    [FieldOffset(0xE0)]
    [Source("SetupDmyMultiNetworkEventFlagInfo fills it, ApplyDmyMultiNetworkEventFlagInfo sets the flags")]
    public nint DmyMultiNetworkFlagsHead;

    [FieldOffset(0xE8)]
    [Source("list size beside its head")]
    public long DmyMultiNetworkFlagCount;

    [FieldOffset(0xF0)]
    [Source("vector allocator")]
    public nint TilePairsByBaseAllocator;

    /// <summary>Tile pairs (base game tile, DLC tile) in the order of the base game tile. Base game tiles in it have no event flags of their own.</summary>
    [FieldOffset(0xF8)]
    [Source("constructor 5CB4B0 fills it from the exe's tile table; 5CBD10 searches it by the base game tile, 5D4CC0 gives a tile found here no flag slots")]
    public nint TilePairsByBaseBegin;

    [FieldOffset(0x100)]
    [Source("vector end")]
    public nint TilePairsByBaseEnd;

    [FieldOffset(0x108)]
    [Source("vector end of the allocated memory")]
    public nint TilePairsByBaseCapacityEnd;

    [FieldOffset(0x110)]
    [Source("vector allocator")]
    public nint TilePairsByDlcAllocator;

    /// <summary>The same tile pairs in the order of the DLC tile, which keeps its event flags in the slots of the base game tile.</summary>
    [FieldOffset(0x118)]
    [Source("5CBC90 searches it by the DLC tile; 5D4CC0 then uses the slots of the base game tile")]
    public nint TilePairsByDlcBegin;

    [FieldOffset(0x120)]
    [Source("vector end")]
    public nint TilePairsByDlcEnd;

    [FieldOffset(0x128)]
    [Source("vector end of the allocated memory")]
    public nint TilePairsByDlcCapacityEnd;

    [FieldOffset(0x130)]
    [Source("vector allocator")]
    public nint DlcTilesAllocator;

    /// <summary>DLC open world tiles from the tile table, 8 bytes each.</summary>
    [FieldOffset(0x138)]
    [Source("constructor 5CB4B0 adds the tiles of the DLC map, 5D3B20 gives each of them flag slots")]
    public nint DlcTilesBegin;

    [FieldOffset(0x140)]
    [Source("vector end")]
    public nint DlcTilesEnd;

    [FieldOffset(0x148)]
    [Source("vector end of the allocated memory")]
    public nint DlcTilesCapacityEnd;

    [FieldOffset(0x150)]
    [Source("map allocator")]
    public nint NetworkFlagsAllocator;

    /// <summary>Head of the map of flag blocks used in place of the save's while in another player's world.</summary>
    [FieldOffset(0x158)]
    [Source("error text names its blocks as made for the network")]
    public nint NetworkFlagsHead;

    [FieldOffset(0x160)]
    [Source("map size beside its head")]
    public long NetworkFlagGroupCount;

    [FieldOffset(0x168)]
    [Source("map allocator")]
    public nint HostNpcWorldFlagsAllocator;

    /// <summary>Head of the map of flag blocks for the NPC world of the host.</summary>
    [FieldOffset(0x170)]
    [Source("error text names its blocks as made for the NPC world of the host")]
    public nint HostNpcWorldFlagsHead;

    [FieldOffset(0x178)]
    [Source("map size beside its head")]
    public long HostNpcWorldFlagGroupCount;

    [FieldOffset(0x180)]
    [Source("map allocator")]
    public nint TestMapFlagsAllocator;

    /// <summary>Head of the map of flag blocks of the test maps (areas 90 to 99).</summary>
    [FieldOffset(0x188)]
    [Source("error text names its blocks as made for test maps")]
    public nint TestMapFlagsHead;

    [FieldOffset(0x190)]
    [Source("map size beside its head")]
    public long TestMapFlagGroupCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5D6F80.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 5D6F80.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5D6F80.</summary>
    [FieldOffset(0x210)]
    public ulong Unk_210;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 5D6F80.</summary>
    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5D6F80.</summary>
    [FieldOffset(0x228)]
    public ulong Unk_228;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 5D6F80.</summary>
    [FieldOffset(0x230)]
    public ulong Unk_230;
}
