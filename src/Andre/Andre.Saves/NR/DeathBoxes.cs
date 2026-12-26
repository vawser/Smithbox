using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Saves.NR;

/// <summary>Start of a box in <see cref="DeathBoxes"/>.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct SavedDeathBoxHeader
{
    [FieldOffset(0x0)]
    public long Id;

    [FieldOffset(0x8)]
    public int Unk_8;

    /// <summary>Packed ID of the map</summary>
    [FieldOffset(0xC)]
    public uint MapId;

    /// <summary>Position in the map</summary>
    [FieldOffset(0x10)]
    public Vector3 Position;

    [FieldOffset(0x1C)]
    public fixed ushort NameText[17];

    [FieldOffset(0x3E)]
    public byte WeaponCount;

    [FieldOffset(0x3F)]
    public byte GoodsCount;

    [FieldOffset(0x40)]
    public long Unk_40;

    /// <summary>Name of the player it came from</summary>
    public string Name
    {
        get { fixed (ushort* name = NameText) return SavedText.Get(new Span<ushort>(name, 17)); }
        set { fixed (ushort* name = NameText) SavedText.Set(new Span<ushort>(name, 17), value); }
    }
}

/// <summary>A stack of goods in a box.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedDeathBoxGoods
{
    /// <summary>Item ID with its category in the top four bits</summary>
    public uint ItemId;
    public int Quantity;
}

/// <summary>A weapon that boxes refer to.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct SavedDeathBoxWeapon
{
    [FieldOffset(0x0)]
    public long Id;

    /// <summary>EquipParamWeapon row</summary>
    [FieldOffset(0x8)]
    public int WeaponId;

    [FieldOffset(0x24)]
    public fixed ushort NameText[17];

    /// <summary>Name of the player it came from</summary>
    public string Name
    {
        get { fixed (ushort* name = NameText) return SavedText.Get(new Span<ushort>(name, 17)); }
        set { fixed (ushort* name = NameText) SavedText.Set(new Span<ushort>(name, 17), value); }
    }
}

/// <summary>A box with the items of a player who died.</summary>
public sealed class SavedDeathBox
{
    readonly SaveEntry entry;
    readonly int header, weapons, goods;

    internal SavedDeathBox(SaveEntry entry, SaveReader reader)
    {
        this.entry = entry;
        header = reader.Skip<SavedDeathBoxHeader>();
        weapons = reader.Skip<long>(Header.WeaponCount);
        goods = reader.Skip<SavedDeathBoxGoods>(Header.GoodsCount);
    }

    /// <summary>Its two counts have to stay as they are</summary>
    public ref SavedDeathBoxHeader Header => ref entry.At<SavedDeathBoxHeader>(header);

    /// <summary><see cref="SavedDeathBoxWeapon.Id"/> of each weapon in it</summary>
    public Span<long> WeaponIds => entry.Many<long>(weapons, Header.WeaponCount);
    public Span<SavedDeathBoxGoods> Goods => entry.Many<SavedDeathBoxGoods>(goods, Header.GoodsCount);
}

/// <summary>
/// Boxes with items that players left behind when they died, and which can appear in expeditions: entry 13. It holds the names of these players, so take care with what is read from it.
/// </summary>
public sealed class DeathBoxes
{
    const int SupportedVersion = 7;

    readonly SaveEntry entry;
    readonly int weapons, weaponCount;
    readonly List<SavedDeathBox> boxes = [];

    /// <summary>Opens the entry; null when it was never used</summary>
    /// <exception cref="InvalidDataException">The entry is damaged, or from an unsupported version</exception>
    public static DeathBoxes? Open(SaveEntry entry) => entry.Read<int>(0) is 0 or -1 ? null : new DeathBoxes(entry);

    DeathBoxes(SaveEntry entry)
    {
        this.entry = entry;
        var reader = new SaveReader(entry);
        int start = reader.Skip(0x10);
        if (!entry.Data.Slice(start, 4).SequenceEqual("DSNA"u8))
            throw new InvalidDataException($"{entry.Name} isn't the entry with death boxes, or it is damaged.");
        if (entry.Read<int>(start + 4) != SupportedVersion)
            throw new InvalidDataException($"{entry.Name} has death boxes of another version ({entry.Read<int>(start + 4)}). Load and save it in the game first.");

        int boxCount = reader.Int32();
        weaponCount = reader.Int32();
        reader.Skip(8);
        for (int i = 0; i < boxCount; i++)
            boxes.Add(new SavedDeathBox(entry, reader));
        weapons = reader.Skip<SavedDeathBoxWeapon>(weaponCount);

        // Two lists of events, which aren't taken apart
        long events = (long)reader.Int32() + reader.Int32();
        reader.Skip(8);
        reader.Skip(events * 0x18);
        Length = reader.Position;
    }

    /// <summary>Bytes of the entry that are in use</summary>
    public int Length { get; }

    public IReadOnlyList<SavedDeathBox> Boxes => boxes;

    /// <summary>The weapons in all boxes</summary>
    public Span<SavedDeathBoxWeapon> Weapons => entry.Many<SavedDeathBoxWeapon>(weapons, weaponCount);
}
