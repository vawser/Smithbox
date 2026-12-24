using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EquipGameData. Equipment, item slots and inventory of one player.</summary>
[GameClass("CS::EquipGameData", Vtable = 0x2BE4970, Size = 0x3B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3B0)]
public unsafe struct EquipGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Inventory entry index of the item in each equipment slot, -1 for empty: 0 to 5 weapons, 10 to 13 ammunition, 16 to 20 armor, 21 to 25 talismans, 26 to 28 relics, 29 to 31 deep relics.</summary>
    [FieldOffset(0x8)]
    [Source("1EF5D0 fills it with -1, 1F2900 loads 80h bytes; ammo slots by 4CD760, relic slots by 381160, 2046E0 and 20D8B0")]
    public fixed int SlotItemIndices[32];

    /// <summary>Equipment as the character wears it.</summary>
    [FieldOffset(0x98)]
    [Source("1EF5D0 constructs it; 1F2170 reads slots below 20h from it")]
    public ChrAsm ChrAsm;

    /// <summary>The items the player carries.</summary>
    [FieldOffset(0x1C8)]
    [Source("1EF5D0 constructs it (1F4EF0)")]
    public EquipInventoryData Inventory;

    /// <summary>Quick items and pouch items.</summary>
    [FieldOffset(0x248)]
    [Source("1EF5D0 constructs it (1F7050); 1F2170 reads slots from 20h from it")]
    public EquipItemData ItemSlots;

    /// <summary>
    /// Gestures set to the gesture slots, null for other players.<br/>
    /// Points to a CS::GestureEquipData<br/>
    /// </summary>
    [FieldOffset(0x2F0)]
    [Source("1EF5D0 creates it, only for the local player")]
    public nint GestureEquipData;

    /// <summary>The player this equipment belongs to.</summary>
    [FieldOffset(0x2F8)]
    [Source("1EF5D0 constructor argument")]
    public PlayerGameData* PlayerGameData;

    /// <summary>True for the local player's own data.</summary>
    [FieldOffset(0x300)]
    [Source("1EF5D0 constructor argument")]
    public bool IsLocalPlayer;

    /// <summary>Why the last item could not be added, 0 for no problem.</summary>
    [FieldOffset(0x304)]
    [Source("inferred: 1F0160 sets 0 at its start, 2 or 4 on two ways the item is not added")]
    public int LastAddItemResult;
}
