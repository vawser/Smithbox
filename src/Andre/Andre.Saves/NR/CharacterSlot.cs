namespace Andre.Saves.NR;

/// <summary>
/// A character of a Nightreign save: entries 0 to 9. This is a view on the entry: changes made through it are in the entry at
/// once, and <see cref="SaveFile.Write"/> stores them. The size of every part stays as it is.
/// </summary>
/// <remarks>
/// The order is that of the game's save and load functions (6B97D0 and 6B24A0 in 1.3.3.0), and the names come from the traced
/// classes they save.
/// </remarks>
public sealed partial class CharacterSlot
{
    /// <summary>The oldest version tested. Fields were added before it, so older ones are refused.</summary>
    const int OldestVersion = 0x68;

    // Versions of the slot that made a part longer
    const int DeepRelicVersion = 0xC9, EverdarkWinsVersion = 0xCC, LongRewardsVersion = 0xCE, CurseVersion = 0x130, ExtraShortsVersion = 0x132;

    const int ItemRecords = 0x1400, SpEffectCount = 96, OrdinaryPlaces = 0xA80, KeyItemPlaces = 0x180;

    readonly SaveEntry entry;
    readonly List<ItemInstance> items = [];
    readonly Dictionary<uint, ItemInstance> byHandle = [];
    readonly int player, spEffects, equipIndices, activeEquipment, equipParamIds, equipHandles, quickItems, selectedQuickItem, gestureSlots, gestures,
        lostRunes, statistics, obtainedItems, scenario, rewards, progress, eventFlags, place, respawn, weather, time, gameVersion, accountId, dlc,
        checks;
    readonly SavedRange loadouts, menuProfile, tutorials, heroes, outfits, sideStories, missions, bosses, archive, bossChoices, characters, assets,
        stage, network;

    /// <summary>Opens a character slot; null when the slot was never used</summary>
    /// <exception cref="InvalidDataException">The slot is damaged or from an unsupported version</exception>
    public static CharacterSlot? Open(SaveEntry entry) => entry.Read<int>(0) is 0 or -1 ? null : new CharacterSlot(entry);

    CharacterSlot(SaveEntry entry)
    {
        this.entry = entry;
        var reader = new SaveReader(entry);

        reader.Skip<SlotHeader>();
        int version = Header.Version;
        if (version < OldestVersion)
            throw new InvalidDataException($"{entry.Name} is from an old version of the game ({version}). Load and save it in the game first.");

        ReadItems(reader);
        player = reader.Skip<SavedPlayer>();
        spEffects = reader.Skip<SavedSpEffect>(SpEffectCount);

        EquipSlotCount = version >= DeepRelicVersion ? 32 : 29;
        equipIndices = reader.Skip<int>(EquipSlotCount);
        activeEquipment = reader.Skip<ActiveEquipment>();
        equipParamIds = reader.Skip<int>(EquipSlotCount);
        equipHandles = reader.Skip<uint>(EquipSlotCount);
        Inventory = new InventoryList(entry, reader, OrdinaryPlaces, KeyItemPlaces);
        quickItems = reader.Skip<ItemSlot>(QuickItemPlaces + PouchPlaces);
        selectedQuickItem = reader.Skip(4);
        gestureSlots = reader.Skip<int>(6);
        gestures = reader.Skip<int>(64);
        loadouts = reader.Menu();

        reader.Skip(1);
        lostRunes = reader.Skip<SavedLostRunes>();
        reader.Skip(8);
        statistics = reader.Skip<SavedStatistics>();
        menuProfile = reader.Menu();
        reader.Skip(0x34);      // items that count for achievements
        obtainedItems = reader.Skip(ObtainedItemsHeader + ObtainedItemsSize);
        tutorials = reader.Menu();
        heroes = reader.Menu();
        reader.Skip(0x198);
        scenario = reader.Skip(4);
        outfits = reader.Menu();
        sideStories = reader.Menu();
        missions = reader.Menu();
        bosses = reader.Menu();
        archive = reader.Menu();
        rewards = version >= LongRewardsVersion ? reader.Skip<SavedRewards>() : reader.Skip(0x40);
        bossChoices = reader.Menu();
        if (version >= ExtraShortsVersion)
            reader.Skip<short>(100);
        progress = reader.Skip<SavedProgress>();

        eventFlags = reader.Skip(EventFlagPlaces.PlaceCount * EventFlagPlaces.BytesPerBlock);
        characters = reader.Sized();
        assets = reader.Sized();
        stage = reader.Sized();
        place = reader.Skip<SavedPlace>();
        respawn = reader.Skip<SavedRespawn>();
        reader.Skip(4);
        network = new SavedRange(reader.Skip(0x20000), 0x20000);
        weather = reader.Skip<SavedWeather>();
        time = reader.Skip<SavedTime>();
        gameVersion = reader.Skip<SavedGameVersion>();
        accountId = reader.Skip(8);
        reader.Skip(0x20);      // PS5 activities
        dlc = reader.Skip(50);
        checks = reader.Skip(0x80);
        Length = reader.Position;
    }

    void ReadItems(SaveReader reader)
    {
        const int WeaponFields = 8;
        int body = Header.Version >= CurseVersion ? 0x48 : 0x40;
        for (int i = 0; i < ItemRecords; i++)
        {
            int start = reader.Skip(8);
            uint handle = entry.Read<uint>(start);
            if (handle == 0)
                continue;

            // The kind in a handle isn't the category in an item ID
            reader.Skip((handle >> 28) switch
            {
                0x8 => WeaponFields + body,
                0x9 => 8,
                0xC => body,
                _ => 0,
            });

            var item = new ItemInstance(entry, new SavedRange(start, reader.Position - start));
            items.Add(item);
            byHandle[handle] = item;
        }
    }

    /// <summary>Bytes of the entry that are in use; what follows is left over from earlier saves</summary>
    public int Length { get; }

    public ref SlotHeader Header => ref entry.At<SlotHeader>(0);

    /// <summary>Nightfarer, stats, runes, murk, name and more</summary>
    public ref SavedPlayer Player => ref entry.At<SavedPlayer>(player);

    /// <summary>Effects kept over loading</summary>
    public Span<SavedSpEffect> SpEffects => entry.Many<SavedSpEffect>(spEffects, SpEffectCount);

    /// <summary>Relics, weapons and armor</summary>
    public IReadOnlyList<ItemInstance> Items => items;

    /// <summary>The relics the character owns, whether they are in a vessel or not</summary>
    public IEnumerable<ItemInstance> Relics => items.Where(i => i.Category == ItemCategory.Relic);

    /// <summary>The relic, weapon or piece of armor with this handle; null when there is none</summary>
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

    /// <summary>Number of equipment slots: 32, or 29 in a save from before the deep relics</summary>
    public int EquipSlotCount { get; }

    /// <summary>
    /// Param row in each equipment slot: 0 to 5 left and right weapon 1 to 3 in turn, 6 to 9 arrow and bolt 1 and 2 in turn,
    /// 12 to 15 armor, 17 to 25 talismans, 26 to 28 relics, 29 to 31 deep relics; -1 for empty. The same equipment is also stored
    /// in <see cref="EquipHandles"/> and <see cref="EquipIndices"/>.
    /// </summary>
    public Span<int> EquipParamIds => entry.Many<int>(equipParamIds, EquipSlotCount);

    /// <summary>Item handle in each equipment slot</summary>
    public Span<uint> EquipHandles => entry.Many<uint>(equipHandles, EquipSlotCount);

    /// <summary>Inventory entry in each equipment slot, -1 for empty</summary>
    public Span<int> EquipIndices => entry.Many<int>(equipIndices, EquipSlotCount);

    public ref ActiveEquipment ActiveEquipment => ref entry.At<ActiveEquipment>(activeEquipment);

    /// <summary>What the character carries, relics included</summary>
    public InventoryList Inventory { get; }

    const int QuickItemPlaces = 10, PouchPlaces = 8;

    public Span<ItemSlot> QuickItems => entry.Many<ItemSlot>(quickItems, QuickItemPlaces);
    public ref int SelectedQuickItemSlot => ref entry.At<int>(selectedQuickItem);

    /// <summary>The item slots after the quick items</summary>
    public Span<ItemSlot> PouchItems => entry.Many<ItemSlot>(quickItems, QuickItemPlaces + PouchPlaces)[QuickItemPlaces..];

    /// <summary>Gestures in the menu's gesture slots, as in <see cref="Gestures"/></summary>
    public Span<int> GestureSlots => entry.Many<int>(gestureSlots, 6);

    /// <summary>Gestures the character has: the gesture ID times 4, plus flags in the two lowest bits; -4 for an empty place</summary>
    public Span<int> Gestures => entry.Many<int>(gestures, 64);

    /// <summary>The lost runes; <see cref="SavedLostRunes.Exists"/> tells whether there are any</summary>
    public ref SavedLostRunes LostRunes => ref entry.At<SavedLostRunes>(lostRunes);

    /// <summary>Totals of all expeditions</summary>
    /// <remarks>In a save from before version 0xCA, this part is stored in another order that wasn't examined.</remarks>
    public ref SavedStatistics Statistics => ref entry.At<SavedStatistics>(statistics);

    /// <summary>Whether <see cref="Statistics"/> has the order described there</summary>
    public bool HasCurrentStatistics => Header.Version >= 0xCA;

    /// <summary>Raw bytes of what the profile menu keeps</summary>
    public Span<byte> MenuProfile => entry.Bytes(menuProfile);

    public ref SavedProgress Progress => ref entry.At<SavedProgress>(progress);

    /// <summary>Map, position and rotation of the character</summary>
    public ref SavedPlace Place => ref entry.At<SavedPlace>(place);
    public ref SavedRespawn Respawn => ref entry.At<SavedRespawn>(respawn);
    public ref SavedWeather Weather => ref entry.At<SavedWeather>(weather);
    public ref SavedTime Time => ref entry.At<SavedTime>(time);
    public ref SavedGameVersion GameVersion => ref entry.At<SavedGameVersion>(gameVersion);

    /// <summary>Steam ID of the owner. The profile has it too.</summary>
    public ref ulong SteamId => ref entry.At<ulong>(accountId);

    /// <summary>1 for each DLC number that was installed</summary>
    public Span<byte> InstalledDlc => entry.Data.Slice(dlc, 50);

    /// <summary>Check values the game calculates when it saves. They are left as they are, so after a change they no longer match.</summary>
    public ReadOnlySpan<uint> CheckValues => entry.Many<uint>(checks, 0x20);

    InvalidDataException Damaged(string part) => new($"{entry.Name} has damaged data ({part}), or is from an unknown version.");
}
