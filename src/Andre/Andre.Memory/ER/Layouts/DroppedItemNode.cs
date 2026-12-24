using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::MapItemManImpl points to at 0x20. It has no vtable, so the game doesn't tell its name. An item dropped by a player.</summary>
[GameClass("CS::MapItemManImpl+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x558)]
public unsafe struct DroppedItemNode
{
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list")]
    public DroppedItemNode* Next;

    [FieldOffset(0x8)]
    [Source("used when an item is taken out of the list")]
    public DroppedItemNode* Previous;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("given from NextDroppedItemNumber; compared on lookup")]
    public int ItemHandle;

    [FieldOffset(0x50)]
    public ushort Unk_50;

    [FieldOffset(0x121)]
    public byte Unk_121;

    [FieldOffset(0x550)]
    public ulong Unk_550;
}
