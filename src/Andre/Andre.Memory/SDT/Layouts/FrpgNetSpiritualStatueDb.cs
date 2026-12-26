using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetSpiritualStatueDb. Spirit statues that show other players fighting</summary>
[GameClass("NS_SPRJ::FrpgNetSpiritualStatueDb", Vtable = 0x29C1FE8, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct FrpgNetSpiritualStatueDb
{
    [FieldOffset(0x0)]
    public FrpgNetDb Base;

    [FieldOffset(0x20)]
    [Source("first member of the list 78E640 inserts into")]
    public nint StatuesAllocator;

    /// <summary>List of all statues known here (FrpgNetSpiritualStatueDbItem).</summary>
    [FieldOffset(0x28)]
    [Source("78E640 adds each statue once, 78DDE0 removes expired ones")]
    public nint StatuesHead;

    [FieldOffset(0x30)]
    [Source("78DDE0 compares it with MaxStatues")]
    public long StatueCount;

    [FieldOffset(0x38)]
    [Source("78DDE0 removes other players' statues above it, constructor 78CB20 sets 64")]
    public int MaxStatues;

    [FieldOffset(0x40)]
    [Source("first member of the list 78D910 frees")]
    public nint OwnStatuesAllocator;

    /// <summary>List of the player's own statues.</summary>
    [FieldOffset(0x48)]
    [Source("78DDE0 makes a database item for each entry, 78DB60 writes the list to the save")]
    public nint OwnStatuesHead;

    [FieldOffset(0x50)]
    [Source("78F100 lowers it when a statue is taken out")]
    public long OwnStatueCount;

    [FieldOffset(0x58)]
    [Source("first member of the list 78F100 adds to")]
    public nint RemovedOwnStatuesAllocator;

    /// <summary>List of own statues that wait to be freed.</summary>
    [FieldOffset(0x60)]
    [Source("78F100 moves own statues here, 78DDE0 frees them")]
    public nint RemovedOwnStatuesHead;

    [FieldOffset(0x68)]
    [Source("78DDE0 empties the list until it is 0")]
    public long RemovedOwnStatueCount;

    [FieldOffset(0x70)]
    [Source("first member of the list 78EEB0 adds to")]
    public nint PlacedStatuesAllocator;

    /// <summary>List of the places in the map where a statue can stand.</summary>
    [FieldOffset(0x78)]
    [Source("78EEB0 adds a place once by its ID, 78EB80 gives each statue a free one")]
    public nint PlacedStatuesHead;

    [FieldOffset(0x80)]
    [Source("78EEB0 raises it, 78F090 empties the list")]
    public long PlacedStatueCount;
}
