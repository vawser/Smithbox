namespace Andre.Saves.ER;

/// <summary>A place for equipment. The numbers are those of <see cref="CharacterSlot.EquipParamIds"/>.</summary>
public enum EquipmentSlot
{
    LeftWeapon1 = 0,
    RightWeapon1 = 1,
    LeftWeapon2 = 2,
    RightWeapon2 = 3,
    LeftWeapon3 = 4,
    RightWeapon3 = 5,
    Arrow1 = 6,
    Bolt1 = 7,
    Arrow2 = 8,
    Bolt2 = 9,
    Head = 12,
    Chest = 13,
    Arms = 14,
    Legs = 15,
    Talisman1 = 17,
    Talisman2 = 18,
    Talisman3 = 19,
    Talisman4 = 20,
}

public sealed partial class CharacterSlot
{
    /// <summary>Key items come first in the numbering of inventory entries</summary>
    const int KeyItemPlaces = 0x180;

    /// <summary>What an empty weapon slot holds: a weapon every character carries several of</summary>
    const uint Unarmed = 110000;

    /// <summary>What an empty head slot holds; chest, arms and legs follow in steps of 100</summary>
    const uint Bare = (uint)ItemCategory.Protector << 28 | 10000;

    const int FirstPouchId = EquipSlots + 10;

    enum SlotKind { Weapon, Arrow, Bolt, Protector, Talisman }

    /// <summary>Place in <see cref="InventoryList.Items"/> of a carried item, by its ID with the category in the top four bits; -1 when it isn't carried</summary>
    public int FindCarried(uint itemId)
    {
        var carried = Inventory.Items;
        for (int i = 0; i < carried.Length; i++)
            if (carried[i].Handle != 0 && ItemIdOf(carried[i].Handle) == itemId)
                return i;
        return -1;
    }

    /// <summary>Place in <see cref="InventoryList.Items"/> of the equipped item; null for an empty slot, also when that holds "unarmed" or bare skin</summary>
    public int? EquippedItem(EquipmentSlot slot)
    {
        var kind = KindOf(slot);
        int index = EquipIndices[(int)slot];
        return index < KeyItemPlaces || SlotItemIds[(int)slot] == EmptyItem(slot, kind) ? null : index - KeyItemPlaces;
    }

    /// <summary>
    /// Equips a carried item. If it is in another slot of the same kind already, the two slots swap what they hold.
    /// </summary>
    /// <param name="slot">Where to put it</param>
    /// <param name="item">Its place in <see cref="InventoryList.Items"/>, see <see cref="FindCarried"/></param>
    /// <remarks>
    /// What only the params know isn't checked: that armor is for this part of the body, and that two talismans can be worn together.
    /// Call <see cref="Profile.Update"/> afterwards, so that the title screen shows the change.
    /// </remarks>
    /// <exception cref="ArgumentException">There is no such item, or it doesn't go into this slot</exception>
    public void Equip(EquipmentSlot slot, int item)
    {
        var kind = KindOf(slot);
        var id = CarriedItem(item);
        if (!Fits(id, kind))
            throw new ArgumentException($"Item {id:X8} can't go into {slot}.", nameof(item));
        if (slot > EquipmentSlot.Talisman1 && slot - EquipmentSlot.Talisman1 > Player.ExtraTalismanSlots)
            throw new ArgumentException($"The character doesn't have {slot} yet.", nameof(slot));

        int index = KeyItemPlaces + item, before = EquipIndices[(int)slot];
        if (index == before)
            return;

        if (id != EmptyItem(slot, kind))
        {
            int other = EquipIndices.IndexOf(index);
            if (other >= 0 && kind == SlotKind.Protector)
                throw new ArgumentException($"The item is already in {(EquipmentSlot)other}.", nameof(item));
            if (other >= 0)
                SetEquipment(other, before);
        }

        SetEquipment((int)slot, index);
    }

    /// <summary>Empties an equipment slot. The item stays in the inventory.</summary>
    /// <remarks>
    /// An empty armor slot holds a bare skin item, which most characters don't have: their armor can be exchanged, but not taken off.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The character lacks the "unarmed" or bare skin item that an empty slot holds</exception>
    public void Unequip(EquipmentSlot slot)
    {
        var kind = KindOf(slot);
        if (EmptyItem(slot, kind) is not { } empty)
        {
            SetEquipment((int)slot, -1);
            return;
        }

        if (SlotItemIds[(int)slot] == empty)
            return;

        // One that no slot holds yet if possible, as in the game
        int found = -1;
        var carried = Inventory.Items;
        for (int i = 0; i < carried.Length; i++)
        {
            if (carried[i].Handle == 0 || ItemIdOf(carried[i].Handle) != empty)
                continue;

            found = KeyItemPlaces + i;
            if (!EquipIndices.Contains(found))
                break;
        }

        if (found < 0)
            throw new InvalidOperationException($"{slot} can't be emptied: the inventory has no item {empty:X8}, which an empty slot holds.");

        SetEquipment((int)slot, found);
    }

    /// <summary>Puts a carried item into one of the 10 quick item slots; null empties it. Only goods fit; whether they can be used from there isn't checked.</summary>
    /// <param name="slot">0 to 9</param>
    /// <param name="item">Its place in <see cref="InventoryList.Items"/></param>
    public void SetQuickItem(int slot, int? item) => SetItemSlot(QuickItems, EquipSlots, slot, item);

    /// <summary>Puts a carried item into one of the 6 pouch slots; null empties it. Only goods fit; whether they can be used from there isn't checked.</summary>
    /// <param name="slot">0 to 5</param>
    /// <param name="item">Its place in <see cref="InventoryList.Items"/></param>
    public void SetPouchItem(int slot, int? item) => SetItemSlot(PouchItems, FirstPouchId, slot, item);

    void SetItemSlot(Span<ItemSlot> slots, int firstId, int slot, int? item)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(slot);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(slot, slots.Length);

        if (item is not { } place)
        {
            slots[slot] = new ItemSlot { Handle = 0, InventoryIndex = -1 };
            SlotItemIds[firstId + slot] = uint.MaxValue;
            return;
        }

        var id = CarriedItem(place);
        if (id >> 28 != (uint)ItemCategory.Goods)
            throw new ArgumentException($"Item {id:X8} can't go into an item slot.", nameof(item));

        slots[slot] = new ItemSlot { Handle = Inventory.Items[place].Handle, InventoryIndex = KeyItemPlaces + place };
        SlotItemIds[firstId + slot] = id;
    }

    // Writes all four places at once
    void SetEquipment(int slot, int index)
    {
        uint handle = index < 0 ? 0 : Inventory.Items[index - KeyItemPlaces].Handle;
        uint id = index < 0 ? uint.MaxValue : ItemIdOf(handle)!.Value;
        EquipIndices[slot] = index;
        EquipHandles[slot] = handle;
        EquipParamIds[slot] = index < 0 ? -1 : (int)(id & 0x0FFFFFFF);
        SlotItemIds[slot] = id;
    }

    uint CarriedItem(int item)
    {
        var carried = Inventory.Items;
        if (item < 0 || item >= carried.Length || carried[item].Handle == 0)
            throw new ArgumentException($"There is no item at {item} in the inventory.", nameof(item));

        return ItemIdOf(carried[item].Handle)
            ?? throw new ArgumentException($"The item at {item} in the inventory has no record.", nameof(item));
    }

    static SlotKind KindOf(EquipmentSlot slot) => slot switch
    {
        >= EquipmentSlot.LeftWeapon1 and <= EquipmentSlot.RightWeapon3 => SlotKind.Weapon,
        EquipmentSlot.Arrow1 or EquipmentSlot.Arrow2 => SlotKind.Arrow,
        EquipmentSlot.Bolt1 or EquipmentSlot.Bolt2 => SlotKind.Bolt,
        >= EquipmentSlot.Head and <= EquipmentSlot.Legs => SlotKind.Protector,
        >= EquipmentSlot.Talisman1 and <= EquipmentSlot.Talisman4 => SlotKind.Talisman,
        _ => throw new ArgumentOutOfRangeException(nameof(slot)),
    };

    // Ammunition has rows of its own in EquipParamWeapon: arrows and great arrows from 50000000, bolts from 52000000
    static bool Fits(uint id, SlotKind kind) => kind switch
    {
        SlotKind.Weapon => id < 50000000,
        SlotKind.Arrow => id is >= 50000000 and < 52000000,
        SlotKind.Bolt => id is >= 52000000 and < 54000000,
        SlotKind.Protector => id >> 28 == (uint)ItemCategory.Protector,
        _ => id >> 28 == (uint)ItemCategory.Accessory,
    };

    static uint? EmptyItem(EquipmentSlot slot, SlotKind kind) => kind switch
    {
        SlotKind.Weapon => Unarmed,
        SlotKind.Protector => Bare + (uint)(slot - EquipmentSlot.Head) * 100,
        _ => null,
    };
}
