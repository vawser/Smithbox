using System.Runtime.InteropServices;

namespace Andre.Saves.ER;

/// <summary>Kind of an item, the top four bits of an item ID.</summary>
public enum ItemCategory
{
    Weapon = 0,
    Protector = 1,
    Accessory = 2,
    Goods = 4,
    Gem = 8,
}

/// <summary>
/// A weapon, piece of armor or Ash of War the character owns. These exist one by one, and inventory entries refer to them
/// by <see cref="Handle"/>; goods and talismans have no record of their own.
/// </summary>
public sealed class ItemInstance
{
    readonly SaveEntry entry;
    readonly int offset;

    internal ItemInstance(SaveEntry entry, int offset)
    {
        this.entry = entry;
        this.offset = offset;
    }

    public uint Handle => entry.Read<uint>(offset);

    /// <summary>Item ID with the category in its top four bits. For a weapon it includes affinity and upgrade level.</summary>
    public uint ItemId => entry.Read<uint>(offset + 4);

    public ItemCategory Category => (ItemCategory)(ItemId >> 28);

    /// <summary>Row in the param of the category: EquipParamWeapon, EquipParamProtector or EquipParamGem</summary>
    public int ParamId => (int)(ItemId & 0x0FFFFFFF);

    /// <summary>Handle of the Ash of War on a weapon, 0 for none; null for other items</summary>
    public uint? GemHandle => Category == ItemCategory.Weapon ? entry.Read<uint>(offset + 16) : null;

    /// <summary>Gives the item another row of the same param, such as a higher upgrade level</summary>
    public void SetParamId(int id)
    {
        if (id is < 0 or > 0x0FFFFFFF)
            throw new ArgumentOutOfRangeException(nameof(id));

        entry.Write(offset + 4, (ItemId & 0xF0000000) | (uint)id);
    }

    public override string ToString() => $"{Category} {ParamId}";
}
