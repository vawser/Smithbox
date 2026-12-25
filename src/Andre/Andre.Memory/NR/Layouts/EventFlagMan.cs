using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventFlagManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEventFlagManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct EventFlagMan
{
    /// <summary>Heap the flag blocks come from.</summary>
    [FieldOffset(0x8)]
    [Source("60CA60 takes single flag blocks from it")]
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
    [Source("list allocator, 60CB40 frees its nodes")]
    public nint ExtraBlocksAllocator;

    /// <summary>Head of the list of flag blocks that lie outside Buffer.</summary>
    [FieldOffset(0x50)]
    [Source("60CA60 adds each block it allocates, 60C960 clears their flags")]
    public nint ExtraBlocksHead;

    [FieldOffset(0x58)]
    [Source("list size beside its head")]
    public long ExtraBlockCount;

    /// <summary>How the flag blocks are laid out, 0 is the normal layout.</summary>
    [FieldOffset(0x78)]
    [Source("5E7B70 (SetNetSyncEventFlag) works only when it is 0; 5E8830")]
    public int LayoutMode;

    /// <summary>The next event reset leaves the temporary event flags as they are.</summary>
    [FieldOffset(0x7C)]
    [Source("5E6120 sets it; 5E7920 skips the flag reset when set, then clears it")]
    public bool KeepFlagsOnNextReset;

    /// <summary>Those flags are to be cleared at the next chance.</summary>
    [FieldOffset(0x7D)]
    [Source("5E7460 sets it; 5E7690 then empties flag blocks 7 to 9 and 70 to 99 and clears it")]
    public bool IsClearRequested;

    [FieldOffset(0x80)]
    [Source("vector allocator")]
    public nint HostOnlyFlagsAllocator;

    /// <summary>Sorted IDs of the event flags that only the host of a session may send to the others.</summary>
    [FieldOffset(0x88)]
    [Source("5E8FB0 searches it and returns 1; 5E7470 then sends the flag only as the host")]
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

    /// <summary>Sorted IDs of event flags that are never sent to other players.</summary>
    [FieldOffset(0xA8)]
    [Source("5E8FB0 searches it and returns 2; 5E7470 then doesn't send the flag")]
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
    [Source("5E7470 adds a flag ID and its new value, 5E80D0 takes them out")]
    public nint ChangedFlagsHead;

    [FieldOffset(0xD0)]
    [Source("list size beside its head")]
    public long ChangedFlagCount;

    [FieldOffset(0xD8)]
    [Source("list allocator")]
    public nint MapFlagChangesAllocator;

    /// <summary>Head of the list of changed map flags that wait to be sent. ChangedFlagsHead holds the changes that are sent on request.</summary>
    [FieldOffset(0xE0)]
    [Source("5E79F0 adds a flag and its new value when the flag belongs to a map and the session accepts that map, 5E80D0 sends the list as packet type 22 hex and empties it")]
    public nint MapFlagChangesHead;

    [FieldOffset(0xE8)]
    [Source("list size beside its head")]
    public long MapFlagChangeCount;

    [FieldOffset(0xF0)]
    [Source("vector allocator")]
    public nint PatternMapsAllocator;

    /// <summary>Maps that the current map pattern places, 20 bytes each: two map numbers, a variant, the map ID and the map digits its event flags use.</summary>
    [FieldOffset(0xF8)]
    [Source("5E7D40 fills it from the sites of the map pattern, 5E4EB0 searches it by map ID")]
    public nint PatternMapsBegin;

    [FieldOffset(0x100)]
    [Source("vector end")]
    public nint PatternMapsEnd;

    [FieldOffset(0x108)]
    [Source("vector end of the allocated memory")]
    public nint PatternMapsCapacityEnd;

    [FieldOffset(0x110)]
    [Source("vector allocator")]
    public nint FieldMapsAllocator;

    /// <summary>The open world tiles that have event flags, 8 bytes each with the map ID first.</summary>
    [FieldOffset(0x118)]
    [Source("5E7D40 adds the 16 open world tiles m60_42_36 to m60_45_39, 5E4F60 makes flag blocks for them")]
    public nint FieldMapsBegin;

    [FieldOffset(0x120)]
    [Source("vector end")]
    public nint FieldMapsEnd;

    [FieldOffset(0x128)]
    [Source("vector end of the allocated memory")]
    public nint FieldMapsCapacityEnd;

    [FieldOffset(0x130)]
    [Source("vector allocator")]
    public nint FlagMapIdsAllocator;

    /// <summary>Sorted pairs of the leading digits of an event flag ID and the ID of the map the flag belongs to.</summary>
    [FieldOffset(0x138)]
    [Source("5E7D40 fills it beside PatternMaps, 5E4E30 searches it with the flag ID divided by 10000")]
    public nint FlagMapIdsBegin;

    [FieldOffset(0x140)]
    [Source("vector end")]
    public nint FlagMapIdsEnd;

    [FieldOffset(0x148)]
    [Source("vector end of the allocated memory")]
    public nint FlagMapIdsCapacityEnd;

    /// <summary>Flags that came over the network and are not taken over yet, null for none.</summary>
    [FieldOffset(0x150)]
    [Source("5E7CA0 stores a copy of the data, 5E4E10 gives it to 5E9C50 and 5E4F00 frees it")]
    public nint ReceivedFlagData;

    /// <summary>Size of ReceivedFlagData in bytes.</summary>
    [FieldOffset(0x158)]
    [Source("5E7CA0 stores it beside ReceivedFlagData")]
    public int ReceivedFlagDataSize;

    [FieldOffset(0x160)]
    [Source("map allocator")]
    public nint NetworkFlagsAllocator;

    /// <summary>Head of the map from flag group to its block of flags, used in place of the own ones while in an online session.</summary>
    [FieldOffset(0x168)]
    [Source("5E8830 and 5E9C50 use it when LayoutMode is 1 or 2; 5E4F60 adds the blocks to it on the session branch of C2FC30 and 5E5F80 empties it for the own world")]
    public nint NetworkFlagsHead;

    [FieldOffset(0x170)]
    [Source("map size beside its head")]
    public long NetworkFlagGroupCount;

    [FieldOffset(0x178)]
    [Source("map allocator")]
    public nint TestMapFlagsAllocator;

    /// <summary>Head of the map of flag blocks for the test maps (areas 90 to 99). Nothing was found that fills it, so it is empty in the released game.</summary>
    [FieldOffset(0x180)]
    [Source("5E8830 and 5E9C50 use it for the flag groups past the ordinary ones while LayoutMode is 0; 5E6DD0 maps areas 90 to 99 to it")]
    public nint TestMapFlagsHead;

    [FieldOffset(0x188)]
    [Source("map size beside its head; 5E6DD0 and 5E6FA0 do nothing while it is 0")]
    public long TestMapFlagGroupCount;
}
