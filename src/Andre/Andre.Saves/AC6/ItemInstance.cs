namespace Andre.Saves.AC6;

/// <summary>Kind of an item, the top four bits of an item ID.</summary>
public enum ItemCategory
{
    Weapon = 0,
    Protector = 1,
    Accessory = 2,
    Goods = 4,
    Generator = 5,
    Booster = 6,
    Fcs = 7,
}

/// <summary>A part or weapon the player owns. Inventory entries and equipment slots refer to it by its <see cref="Handle"/>.</summary>
public sealed class ItemInstance
{
    const uint ParamIdBits = 0x0FFFFFFF;

    readonly SaveEntry entry;
    readonly int start;

    internal ItemInstance(SaveEntry entry, int start)
    {
        this.entry = entry;
        this.start = start;
    }

    public uint Handle => entry.Read<uint>(start);

    /// <summary>Item ID with the category in its top four bits</summary>
    public uint ItemId => entry.Read<uint>(start + 4);

    public ItemCategory Category => (ItemCategory)(ItemId >> 28);

    /// <summary>Row in the param of the category, such as EquipParamWeapon</summary>
    public int ParamId => (int)(ItemId & ParamIdBits);

    public override string ToString() => $"{Category} {ParamId}";
}
