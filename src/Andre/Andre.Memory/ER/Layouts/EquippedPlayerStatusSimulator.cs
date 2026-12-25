using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EquippedPlayerStatusSimulator. Status numbers as they would be with another item equipped, for the comparison on the equipment page</summary>
[GameClass("CS::EquippedPlayerStatusSimulator", Vtable = 0x2AB3B08, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct EquippedPlayerStatusSimulator
{
    [FieldOffset(0x0)]
    public PlayerStatusCalculator Base;

    /// <summary>Numbers of the player as they are now.</summary>
    [FieldOffset(0xF8)]
    [Source("taken from the menu manager by the constructor")]
    public PlayerStatusCalculator* CurrentStatus;

    /// <summary>Not named yet. Seen: compared with 1; compared with 0; set through 7CAE60 to 1, by 789EB0.</summary>
    [FieldOffset(0x100)]
    public byte Unk_100;

    /// <summary>Equipment slot the item is tried in, -1 for none.</summary>
    [FieldOffset(0x104)]
    [Source("7CB890 swaps the item of this equipment slot before it works out the numbers")]
    public int TargetSlot;

    /// <summary>Inventory entry index of the item that is tried.</summary>
    [FieldOffset(0x108)]
    [Source("7CB890 puts it in the slot")]
    public int InventoryIndex;

    /// <summary>Kind of the item that is tried.</summary>
    [FieldOffset(0x10C)]
    [Source("0, 10000000h and 20000000h are weapon, armor and talisman")]
    public int ItemCategory;

    /// <summary>ID of the item that is tried.</summary>
    [FieldOffset(0x110)]
    [Source("7CB890 puts it in the slot")]
    public int ItemId;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x114)]
    public uint Unk_114;

    /// <summary>Slot the tried item is taken out of, -1 when it isn't equipped yet.</summary>
    [FieldOffset(0x118)]
    [Source("7CB890 gives this slot the item TargetSlot had")]
    public int SwappedSlot;

    /// <summary>ID of the item that goes to SwappedSlot.</summary>
    [FieldOffset(0x11C)]
    [Source("7CB890 puts it in SwappedSlot")]
    public int SwappedItemId;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x120)]
    public byte Unk_120;
}
