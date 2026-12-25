using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EquippedPlayerStatusSimulator. Status numbers as they would be with another item equipped, for the comparison on the equipment page</summary>
[GameClass("CS::EquippedPlayerStatusSimulator", Vtable = 0x2C3F018, Size = 0x178)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct EquippedPlayerStatusSimulator
{
    [FieldOffset(0x0)]
    public PlayerStatusCalculator Base;

    /// <summary>Not named yet. Seen: passed as rcx to 830300; tested for 0.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: compared with 1; compared with 0.</summary>
    [FieldOffset(0x150)]
    public byte Unk_150;

    /// <summary>Equipment slot the item is tried in, -1 for none.</summary>
    [FieldOffset(0x154)]
    [Source("82C770 swaps the item of this equipment slot before it works out the numbers")]
    public int TargetSlot;

    /// <summary>Inventory entry index of the item that is tried.</summary>
    [FieldOffset(0x158)]
    [Source("82C320 puts it in the slot")]
    public int InventoryIndex;

    /// <summary>Kind of the item that is tried.</summary>
    [FieldOffset(0x15C)]
    [Source("82C770 passes it on with ItemId")]
    public int ItemCategory;

    /// <summary>ID of the item that is tried.</summary>
    [FieldOffset(0x160)]
    [Source("82C770 puts it in the slot")]
    public int ItemId;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x164)]
    public uint Unk_164;

    /// <summary>Slot the tried item is taken out of, -1 when it isn't equipped yet.</summary>
    [FieldOffset(0x168)]
    [Source("82C770 compares it with TargetSlot, less than 0 for none")]
    public int SwappedSlot;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table.</summary>
    [FieldOffset(0x16C)]
    public uint Unk_16C;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x170)]
    public byte Unk_170;
}
