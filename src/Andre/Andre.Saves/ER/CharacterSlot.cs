namespace Andre.Saves.ER;

/// <summary>
/// A character of an Elden Ring save: entries 0 to 9. This is a view on the entry: changes made through it are in the entry
/// at once, and <see cref="SaveFile.Write"/> stores them. The size of every part stays as it is.
/// </summary>
/// <remarks>
/// The order is that of the game's save function (67EF00 in 2.7.2.0), and the names come from the traced classes it saves.
/// </remarks>
public sealed partial class CharacterSlot
{
    /// <summary>The oldest version tested. Fields were added before it, so older ones are refused.</summary>
    const int OldestVersion = 0x5A;

    const int ItemRecords = 0x1400, EquipSlots = 22, EventFlagBytes = EventFlagMap.PlaceCount * EventFlagMap.BytesPerBlock;

    readonly SaveEntry entry;
    readonly List<ItemInstance> items = [];
    readonly Dictionary<uint, ItemInstance> byHandle = [];
    readonly int player, spEffects, equipIndices, activeEquipment, equipParamIds, equipHandles, spells, selectedSpell, quickItems, selectedQuickItem,
        pouchItems, gestureSlots, replenishCount, replenish, slotItemIds, face, gestures, invasionCount, invasionAreas, invasionAreaCount, clearCount,
        tutorials, tutorialCount,
        progress, eventFlags, place, respawn, weather, time, gameVersion, steamId, dlc, checks;
    readonly int horse, bloodstain, collection, obtainedItems, network;
    readonly SavedRange menu, field, characters, assets, pickedAssetRange, stage;

    /// <summary>Opens a character slot; null when the slot was never used</summary>
    /// <exception cref="InvalidDataException">The slot is damaged or from an unsupported version</exception>
    public static CharacterSlot? Open(SaveEntry entry) => entry.Read<int>(0) == 0 ? null : new CharacterSlot(entry);

    CharacterSlot(SaveEntry entry)
    {
        this.entry = entry;
        var reader = new SaveReader(entry);

        reader.Skip<SlotHeader>();
        if (Header.Version < OldestVersion)
            throw new InvalidDataException($"{entry.Name} is from an old version of the game ({Header.Version}). Load and save it in the game first.");

        reader.Skip(0x10);      // random numbers, new with every save
        ReadItems(reader);

        player = reader.Skip<SavedPlayer>();
        spEffects = reader.Skip<SavedSpEffect>(13);

        equipIndices = reader.Skip<int>(EquipSlots);
        activeEquipment = reader.Skip<ActiveEquipment>();
        equipParamIds = reader.Skip<int>(EquipSlots);
        equipHandles = reader.Skip<uint>(EquipSlots);
        Inventory = new InventoryList(entry, reader, 0xA80, KeyItemPlaces);
        spells = reader.Skip<SpellSlot>(14);
        selectedSpell = reader.Skip(4);
        quickItems = reader.Skip<ItemSlot>(10);
        selectedQuickItem = reader.Skip(4);
        pouchItems = reader.Skip<ItemSlot>(6);
        reader.Skip<ItemSlot>();
        gestureSlots = reader.Skip<int>(6);
        replenishCount = reader.Skip(4);
        replenish = reader.Skip<AutoReplenishSetting>(AutoReplenishCount);
        slotItemIds = reader.Skip<uint>(39);
        reader.Skip(0xC);

        face = reader.Skip(4 + 0x120 + 1 + 2 + 8) + 4;
        Storage = new InventoryList(entry, reader, 0x780, 0x80);
        gestures = reader.Skip<int>(64);
        invasionCount = reader.Skip(4);
        invasionAreaCount = entry.Read<int>(invasionCount);
        invasionAreas = reader.Skip<int>(invasionAreaCount);
        horse = reader.Skip<SavedHorse>();

        bloodstain = entry.Read<byte>(reader.Skip(1)) != 0 ? reader.Skip<SavedBloodstain>() : -1;
        clearCount = reader.Skip(4);
        reader.Skip(4);
        menu = reader.Menu();
        collection = reader.Skip<SavedCollection>();
        obtainedItems = reader.Skip(8 + 0x1B580);
        var tutorialPart = reader.Menu();
        tutorials = tutorialPart.Offset;
        tutorialCount = tutorialPart.Length >= 4 ? entry.Read<int>(tutorials) : -1;
        if (tutorialCount < 0 || tutorialCount > (tutorialPart.Length - 4) / 4)
            throw new InvalidDataException($"{entry.Name} has a part that doesn't fit at 0x{tutorials:X} (tutorials): it is damaged, or from an unknown version.");
        progress = reader.Skip<SavedProgress>();

        eventFlags = reader.Skip(EventFlagBytes);
        reader.Skip(1);
        field = reader.Sized();
        characters = reader.Sized();
        assets = reader.Sized();
        pickedAssetRange = reader.Sized();
        stage = reader.Sized();
        place = reader.Skip<SavedPlace>();
        respawn = reader.Skip<SavedRespawn>();
        network = reader.Skip(4 + NetworkData.Size) + 4;
        weather = reader.Skip<SavedWeather>();
        time = reader.Skip<SavedTime>();
        gameVersion = reader.Skip<SavedGameVersion>();
        steamId = reader.Skip(8);
        reader.Skip(0x20);      // PS5 activities
        dlc = reader.Skip(50);
        checks = reader.Skip(0x80);
        Length = reader.Position;
    }

    void ReadItems(SaveReader reader)
    {
        for (int i = 0; i < ItemRecords; i++)
        {
            var item = new ItemInstance(entry, reader.Skip(8));
            var kind = item.Handle >> 28;
            if (item.Handle == 0)
                continue;

            // The kind in a handle isn't the category in an item ID
            if (kind == 0x8)
                reader.Skip(4 + 4 + 4 + 1);
            else if (kind == 0x9)
                reader.Skip(4 + 4);

            items.Add(item);
            byHandle[item.Handle] = item;
        }
    }

    /// <summary>Bytes of the entry that are in use; what follows is left over from earlier saves</summary>
    public int Length { get; }

    public ref SlotHeader Header => ref entry.At<SlotHeader>(0);

    /// <summary>Stats, level, runes, name and more</summary>
    public ref SavedPlayer Player => ref entry.At<SavedPlayer>(player);

    /// <summary>Effects kept over loading, one for each save category</summary>
    public Span<SavedSpEffect> SpEffects => entry.Many<SavedSpEffect>(spEffects, 13);

    /// <summary>Weapons, armor and Ashes of War, both carried and stored</summary>
    public IReadOnlyList<ItemInstance> Items => items;

    /// <summary>The weapon, armor or Ash of War with this handle; null when there is none</summary>
    public ItemInstance? FindItem(uint handle) => byHandle.GetValueOrDefault(handle);

    /// <summary>
    /// Item ID, with its category in the top four bits, for the handle in an inventory entry or slot; null when it is empty or
    /// refers to nothing. Talismans and goods have the ID in the handle itself.
    /// </summary>
    public uint? ItemIdOf(uint handle) => (handle >> 28) switch
    {
        0xA => (handle & 0x0FFFFFFF) | (uint)ItemCategory.Accessory << 28,
        0xB => (handle & 0x0FFFFFFF) | (uint)ItemCategory.Goods << 28,
        _ => FindItem(handle)?.ItemId,
    };

    /// <summary>
    /// Param row in each equipment slot: 0 to 5 left and right weapon 1 to 3 in turn, 6 to 9 arrow and bolt 1 and 2 in turn,
    /// 12 head, 13 chest, 14 arms, 15 legs, 17 to 20 talismans; -1 for empty. The same equipment is stored in this, in
    /// <see cref="EquipHandles"/>, <see cref="EquipIndices"/> and <see cref="SlotItemIds"/>: use <see cref="Equip"/> and <see cref="Unequip"/>, which
    /// change all of them together.
    /// </summary>
    public Span<int> EquipParamIds => entry.Many<int>(equipParamIds, EquipSlots);

    /// <summary>Item handle in each equipment slot</summary>
    public Span<uint> EquipHandles => entry.Many<uint>(equipHandles, EquipSlots);

    /// <summary>Inventory entry in each equipment slot, -1 for empty</summary>
    public Span<int> EquipIndices => entry.Many<int>(equipIndices, EquipSlots);

    /// <summary>Item ID, with its category, in each equipment, quick item and pouch slot; -1 for empty</summary>
    public Span<uint> SlotItemIds => entry.Many<uint>(slotItemIds, 39);

    public ref ActiveEquipment ActiveEquipment => ref entry.At<ActiveEquipment>(activeEquipment);

    /// <summary>What the character carries</summary>
    public InventoryList Inventory { get; }

    /// <summary>The storage box</summary>
    public InventoryList Storage { get; }

    /// <summary>Memorised spells</summary>
    public Span<SpellSlot> Spells => entry.Many<SpellSlot>(spells, 14);
    public ref int SelectedSpellSlot => ref entry.At<int>(selectedSpell);

    public Span<ItemSlot> QuickItems => entry.Many<ItemSlot>(quickItems, 10);
    public ref int SelectedQuickItemSlot => ref entry.At<int>(selectedQuickItem);
    public Span<ItemSlot> PouchItems => entry.Many<ItemSlot>(pouchItems, 6);

    /// <summary>Gestures in the menu's gesture slots</summary>
    public Span<int> GestureSlots => entry.Many<int>(gestureSlots, 6);

    /// <summary>Gestures the character has: the gesture ID times 2, plus a flag in the lowest bit; -2 for an empty place</summary>
    public Span<int> Gestures => entry.Many<int>(gestures, 64);

    int AutoReplenishCount => entry.Read<int>(replenishCount);

    /// <summary>Items with a choice made for refilling them from the storage box</summary>
    public Span<AutoReplenishSetting> AutoReplenish => entry.Many<AutoReplenishSetting>(replenish, AutoReplenishCount);

    /// <summary>The face, 0x120 bytes that start with "FACE", as in the profile's favourites</summary>
    public Span<byte> Face => entry.Data.Slice(face, 0x120);

    /// <summary>Areas where the character can invade</summary>
    public Span<int> InvasionAreas => entry.Many<int>(invasionAreas, invasionAreaCount);

    /// <summary>Number of finished playthroughs, 0 for the first journey</summary>
    public ref int ClearCount => ref entry.At<int>(clearCount);

    /// <summary>TutorialParam rows of the tutorials the player has seen</summary>
    public Span<int> SeenTutorials => entry.Many<int>(tutorials + 4, tutorialCount);

    public ref SavedProgress Progress => ref entry.At<SavedProgress>(progress);

    /// <summary>Map, position and rotation of the character</summary>
    public ref SavedPlace Place => ref entry.At<SavedPlace>(place);
    public ref SavedRespawn Respawn => ref entry.At<SavedRespawn>(respawn);
    public ref SavedWeather Weather => ref entry.At<SavedWeather>(weather);
    public ref SavedTime Time => ref entry.At<SavedTime>(time);
    public ref SavedGameVersion GameVersion => ref entry.At<SavedGameVersion>(gameVersion);

    /// <summary>Steam ID of the owner. The profile has it too, and the game compares it with the account in use.</summary>
    public ref ulong SteamId => ref entry.At<ulong>(steamId);

    /// <summary>1 for each DLC number that was installed</summary>
    public Span<byte> InstalledDlc => entry.Data.Slice(dlc, 50);

    /// <summary>Raw bytes of <see cref="WorldMap"/></summary>
    public Span<byte> MenuData => entry.Bytes(menu);

    /// <summary>Raw bytes of <see cref="MapLists"/></summary>
    public Span<byte> FieldState => entry.Bytes(field);

    /// <summary>Raw bytes of <see cref="CharacterStates"/></summary>
    public Span<byte> CharacterState => entry.Bytes(characters);

    /// <summary>Raw bytes of <see cref="AssetStates"/></summary>
    public Span<byte> AssetState => entry.Bytes(assets);

    /// <summary>Raw bytes of <see cref="PickedAssets"/></summary>
    public Span<byte> PickedAssetState => entry.Bytes(pickedAssetRange);

    /// <summary>Raw bytes of <see cref="Decals"/></summary>
    public Span<byte> StageState => entry.Bytes(stage);

    /// <summary>
    /// Check values the game calculates from level, stats, runes and equipment when it saves, and compares when it loads. They
    /// are left as they are: after a change they no longer match, until the game itself has saved again.
    /// </summary>
    public ReadOnlySpan<uint> CheckValues => entry.Many<uint>(checks, 0x20);
}
