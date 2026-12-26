using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMapItemDropChanger. Exchanges an item the player drops in one of its regions for another item</summary>
[GameClass("NS_SPRJ::CSMapItemDropChanger", Vtable = 0x29D92B8, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSMapItemDropChanger
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 80CA70.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Start of the regions: map ID and entity ID of each.</summary>
    [FieldOffset(0x10)]
    [Source("80B890 compares the entries of 8 bytes with the map and the region the item was dropped in, 80C5C0 prints them")]
    public nint Regions;

    /// <summary>End of the regions.</summary>
    [FieldOffset(0x18)]
    [Source("80B890 stops here")]
    public nint RegionsEnd;

    /// <summary>End of the memory of the regions.</summary>
    [FieldOffset(0x20)]
    [Source("the vector grows with it")]
    public nint RegionsCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Start of the exchanges, sorted by source item.</summary>
    [FieldOffset(0x30)]
    [Source("80B890 looks the item up in the entries of 16 bytes, 80C3E0 prints them: source item, new item lot, flag, flag of the item type")]
    public nint Exchanges;

    /// <summary>End of the exchanges.</summary>
    [FieldOffset(0x38)]
    [Source("80B890 stops here")]
    public nint ExchangesEnd;

    /// <summary>End of the memory of the exchanges.</summary>
    [FieldOffset(0x40)]
    [Source("the vector grows with it")]
    public nint ExchangesCapacityEnd;

    /// <summary>Items are exchanged.</summary>
    [FieldOffset(0x48)]
    [Source("debug menu 80BCA0; 80B890 exchanges nothing without it")]
    public bool IsEnabled;

    /// <summary>Debug input: item type of a new exchange.</summary>
    [FieldOffset(0x4C)]
    [Source("debug menu 80BCA0; 80C2B0 makes a new exchange from it")]
    public int NewSourceType;

    /// <summary>Debug input: item ID of a new exchange.</summary>
    [FieldOffset(0x50)]
    [Source("debug menu 80BCA0; 80C2B0 makes a new exchange from it")]
    public int NewSourceId;

    /// <summary>Debug input: item lot of a new exchange.</summary>
    [FieldOffset(0x54)]
    [Source("debug menu 80BCA0; 80C2B0 makes a new exchange from it")]
    public int NewItemLotId;

    /// <summary>Debug input: event flag that tells whether the exchange was already done.</summary>
    [FieldOffset(0x58)]
    [Source("debug menu 80BCA0; 80C2B0 makes a new exchange from it")]
    public int NewExchangedFlagId;

    /// <summary>Debug input: second event flag that is set with the exchange, it tells the type of the item.</summary>
    [FieldOffset(0x5C)]
    [Source("debug menu 80BCA0; 80C2B0 makes a new exchange from it; 80B890 sets both flags of an exchange when it is done")]
    public int NewItemTypeFlagId;

    /// <summary>Debug input: region to add.</summary>
    [FieldOffset(0x60)]
    [Source("debug menu 80BCA0; 80C2F0 adds it as a region of the map the player is in")]
    public int NewRegion;
}
