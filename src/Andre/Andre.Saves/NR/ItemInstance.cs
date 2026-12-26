namespace Andre.Saves.NR;

/// <summary>Kind of an item, the top four bits of an item ID.</summary>
public enum ItemCategory
{
    Weapon = 0,
    Protector = 1,
    Accessory = 2,
    Goods = 4,
    Relic = 8,
}

/// <summary>
/// A relic, weapon or piece of armor the character owns. These exist one by one, and inventory entries and vessels refer to them by
/// <see cref="Handle"/>; goods and talismans have no record of their own.
/// </summary>
public sealed class ItemInstance
{
    const int ParamIdBits = 0x0FFFFFFF, EffectsOffset = 0x10, CursesOffset = 0x38, EffectCount = 3;

    readonly SaveEntry entry;
    readonly SavedRange record;

    internal ItemInstance(SaveEntry entry, SavedRange record)
    {
        this.entry = entry;
        this.record = record;
    }

    public uint Handle => entry.Read<uint>(record.Offset);

    /// <summary>Item ID with the category in its top four bits</summary>
    public uint ItemId => entry.Read<uint>(record.Offset + 4);

    public ItemCategory Category => (ItemCategory)(ItemId >> 28);

    /// <summary>Row in the param of the category: EquipParamAntique for a relic, EquipParamWeapon or EquipParamProtector</summary>
    public int ParamId => (int)(ItemId & ParamIdBits);

    /// <summary>The three effects of a relic, as AttachEffectParam rows, -1 for none; empty for other items</summary>
    public Span<int> Effects => Relic(EffectsOffset);

    /// <summary>The curse that belongs to each of <see cref="Effects"/>, as an AttachEffectParam row, -1 for none; empty for other items</summary>
    public Span<int> Curses => Relic(CursesOffset);

    /// <summary>The whole record, with what has no name here</summary>
    public Span<byte> Record => entry.Bytes(record);

    Span<int> Relic(int offset) => Category == ItemCategory.Relic && record.Length > CursesOffset ? entry.Many<int>(record.Offset + offset, EffectCount) : [];

    /// <summary>Gives the item another row of the same param</summary>
    public void SetParamId(int id)
    {
        if (id is < 0 or > ParamIdBits)
            throw new ArgumentOutOfRangeException(nameof(id));

        uint itemId = (ItemId & ~(uint)ParamIdBits) | (uint)id;
        entry.Write(record.Offset + 4, itemId);
        if (Category == ItemCategory.Relic)
            entry.Write(record.Offset + 8, itemId);     // a relic has it twice
    }

    public override string ToString() => $"{Category} {ParamId}";
}
