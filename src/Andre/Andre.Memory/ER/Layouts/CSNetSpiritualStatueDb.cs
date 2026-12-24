using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetSpiritualStatueDb. Spirit statues that show other players fighting</summary>
[GameClass("CS::CSNetSpiritualStatueDb", Vtable = 0x29D1E10, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSNetSpiritualStatueDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the list 1DC0B0 frees")]
    public nint StatuesAllocator;

    /// <summary>List of all statues known here (CSNetSpiritualStatueDbItem).</summary>
    [FieldOffset(0x10)]
    [Source("1DC2C0 removes expired ones")]
    public nint StatuesHead;

    [FieldOffset(0x18)]
    [Source("1DC2C0 compares it with MaxStatues")]
    public long StatueCount;

    [FieldOffset(0x20)]
    [Source("1DC2C0 removes other players' statues above it")]
    public int MaxStatues;

    [FieldOffset(0x28)]
    [Source("first member of the list 1DC0B0 frees")]
    public nint OwnStatuesAllocator;

    /// <summary>List of the player's own statues.</summary>
    [FieldOffset(0x30)]
    [Source("inferred: same layout as the message database, 1DC2C0 makes a protected database item for each entry")]
    public nint OwnStatuesHead;

    [FieldOffset(0x38)]
    [Source("1DC0B0 empties the list until it is 0")]
    public long OwnStatueCount;

    [FieldOffset(0x40)]
    [Source("first member of the list 1DC2C0 frees")]
    public nint RemovedOwnStatuesAllocator;

    /// <summary>List of own statues that wait to be freed.</summary>
    [FieldOffset(0x48)]
    [Source("inferred: same layout as the message database, 1DC2C0 marks the items of these as expired and frees them")]
    public nint RemovedOwnStatuesHead;

    [FieldOffset(0x50)]
    [Source("1DC2C0 empties the list until it is 0")]
    public long RemovedOwnStatueCount;

    [FieldOffset(0x58)]
    [Source("first member of the list 1DCC10 takes nodes out of")]
    public nint PlacedStatuesAllocator;

    /// <summary>List that pairs statues with their assets in the world.</summary>
    [FieldOffset(0x60)]
    [Source("1DCC10 finds the asset of a statue in it, 1DCCD0 finds the statue of an asset")]
    public nint PlacedStatuesHead;

    [FieldOffset(0x68)]
    [Source("1DCC10 and 1DCCD0 lower it")]
    public long PlacedStatueCount;
}
