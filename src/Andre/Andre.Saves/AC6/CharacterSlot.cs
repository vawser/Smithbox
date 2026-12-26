namespace Andre.Saves.AC6;

/// <summary>
/// The character of an Armored Core VI save: entry 0. The game has just one. This is a view on the entry: changes made through it are in
/// the entry at once, and <see cref="SaveFile.Write"/> stores them. The size of every part stays as it is.
/// </summary>
/// <remarks>
/// The game's save function is B98430 in 1.9.0.0, and the names come from the traced classes it saves.
/// </remarks>
public sealed partial class CharacterSlot
{
    /// <summary>Number of equipment slots</summary>
    public const int EquipSlotCount = 52;

    const int ItemRecords = 0x1000, OrdinaryPlaces = 0x7C0, KeyItemPlaces = 0x40, QuickItemPlaces = 10, PouchPlaces = 5, MissionFlagPlaces = 256;

    readonly SaveEntry entry;
    readonly List<ItemInstance> items = [];
    readonly Dictionary<uint, ItemInstance> byHandle = [];
    readonly List<SavedSection> sections, gameData, playerData;
    readonly int header, player, progress, steamId, osTuning, playthrough;
    readonly SavedSection emblem, design, eventFlags;
    int equipIndices, equipParamIds, equipHandles, activeEquipment, quickItems, selectedQuickItem, missionFlags;

    /// <summary>Opens the character; null when the save has none</summary>
    /// <exception cref="InvalidDataException">The entry is damaged or from an unsupported version</exception>
    public static CharacterSlot? Open(SaveEntry entry) => entry.Read<int>(0) is 0 or -1 ? null : new CharacterSlot(entry);

    CharacterSlot(SaveEntry entry)
    {
        this.entry = entry;
        var data = entry.Data;
        sections = SavedSection.ReadList(data, 0, data.Length, out int length);
        Length = length;
        header = sections.Get("SaveFileHeader", 0xC4).Offset;

        var part = sections.Get("GameDataMan");
        gameData = SavedSection.ReadList(data, part.Offset, part.Offset + part.Length, out _);
        part = gameData.Get("PlayerGameData");
        var reader = new SaveReader(entry, part.Range);
        ReadItems(reader);
        playerData = SavedSection.ReadList(data, reader.Position, part.Offset + part.Length, out _);
        player = playerData.Get("PlayerBasicInfo", 0x150).Offset;
        Inventory = ReadEquipment(playerData.Get("EquipData"));
        emblem = playerData.Find("PlayerEmblem");
        design = playerData.Find("PlayerDesign");
        osTuning = playerData.Get("OsReinforce", OsTuningCount * 4).Offset;

        Garage = new GarageData(entry, gameData);
        playthrough = gameData.Get("ClearInfo", 4).Offset;
        progress = gameData.Get("GameData_Misc", 0x2B).Offset;

        eventFlags = sections.Get("Event", EventFlagPlaces.PlaceCount * EventFlagPlaces.BytesPerBlock);
        ReadMissionFlags(sections.Get("MissionFlag"));
        steamId = sections.Get("Steam", 8).Offset;
    }

    void ReadItems(SaveReader reader)
    {
        for (int i = 0; i < ItemRecords; i++)
        {
            int start = reader.Skip(8);
            uint handle = entry.Read<uint>(start);
            if (handle == uint.MaxValue)
                continue;

            reader.Skip(8);
            var item = new ItemInstance(entry, start);
            items.Add(item);
            byHandle[handle] = item;
        }
    }

    InventoryList ReadEquipment(SavedSection part)
    {
        var reader = new SaveReader(entry, part.Range);
        equipIndices = reader.Skip<int>(EquipSlotCount);
        activeEquipment = reader.Skip<ActiveEquipment>();
        equipParamIds = reader.Skip<int>(EquipSlotCount);
        equipHandles = reader.Skip<uint>(EquipSlotCount);
        var inventory = new InventoryList(entry, reader, OrdinaryPlaces, KeyItemPlaces);
        reader.Skip(0x74);      // spells of older games
        quickItems = reader.Skip<ItemSlot>(QuickItemPlaces);
        selectedQuickItem = reader.Skip(4);
        reader.Skip<ItemSlot>(PouchPlaces);
        reader.Skip(0x20);      // gestures
        reader.Skip(reader.Int32() * 12L);
        reader.Skip(0x640);
        reader.Skip<uint>(EquipSlotCount + QuickItemPlaces + PouchPlaces);      // item IDs by slot, which the game leaves at -1
        if (!reader.IsAtEnd)
            throw Damaged("EquipData");
        return inventory;
    }

    void ReadMissionFlags(SavedSection part)
    {
        var reader = new SaveReader(entry, part.Range);
        if (reader.Int32() != MissionFlagPlaces)
            throw Damaged("MissionFlag");
        missionFlags = reader.Skip<SavedMissionFlag>(MissionFlagPlaces);
    }

    /// <summary>Bytes of the entry that are in use; what follows is left over from earlier saves</summary>
    public int Length { get; }

    /// <summary>The parts the entry consists of, for what has no name here</summary>
    public IReadOnlyList<SavedSection> Sections => sections;

    /// <summary>The parts of the section GameDataMan</summary>
    public IReadOnlyList<SavedSection> GameDataSections => gameData;

    /// <summary>The parts at the end of the section PlayerGameData</summary>
    public IReadOnlyList<SavedSection> PlayerSections => playerData;

    /// <summary>Raw content of a section from one of the lists above</summary>
    public Span<byte> GetSection(SavedSection section) => entry.Bytes(section.Range);

    public ref SlotHeader Header => ref entry.At<SlotHeader>(header);

    /// <summary>AP, EN, COAM, name and more</summary>
    public ref SavedPlayer Player => ref entry.At<SavedPlayer>(player);

    /// <summary>
    /// Weapons and frame parts the player owns. Boosters, generators, FCS units and goods only have an entry in the <see cref="Inventory"/>,
    /// with their item ID as the handle.
    /// </summary>
    public IReadOnlyList<ItemInstance> Items => items;

    /// <summary>The part or weapon with this handle; null when there is none</summary>
    public ItemInstance? FindItem(uint handle) => byHandle.GetValueOrDefault(handle);

    /// <summary>
    /// Item handle in each <see cref="EquipSlot"/>, -1 for empty. The same equipment is also stored in <see cref="EquipParamIds"/>,
    /// <see cref="EquipIndices"/> and the AC design (<see cref="AcDesign.PartIds"/>), so changing just one of them makes them disagree.
    /// </summary>
    public Span<uint> EquipHandles => entry.Many<uint>(equipHandles, EquipSlotCount);

    /// <summary>Param row in each <see cref="EquipSlot"/>, -1 for empty</summary>
    public Span<int> EquipParamIds => entry.Many<int>(equipParamIds, EquipSlotCount);

    /// <summary>Inventory entry in each <see cref="EquipSlot"/>, -1 for empty</summary>
    public Span<int> EquipIndices => entry.Many<int>(equipIndices, EquipSlotCount);

    /// <summary>Item ID, with its category in the top four bits, of what a slot holds; -1 for empty</summary>
    public uint GetEquippedItemId(EquipSlot slot)
    {
        int index = EquipIndices[(int)slot] - KeyItemPlaces;      // key items come first in the numbering
        return (uint)index < (uint)Inventory.Items.Length ? Inventory.Items[index].ItemId : uint.MaxValue;
    }

    public ref ActiveEquipment ActiveEquipment => ref entry.At<ActiveEquipment>(activeEquipment);

    public InventoryList Inventory { get; }

    /// <summary>Quick item slots, such as the one with the repair kits</summary>
    public Span<ItemSlot> QuickItems => entry.Many<ItemSlot>(quickItems, QuickItemPlaces);
    public ref int SelectedQuickItemSlot => ref entry.At<int>(selectedQuickItem);

    /// <summary>
    /// The emblem of the pilot: 1 to 9999 one of the game's own, from 10000 on one of the player's images, which <see cref="GetEmblem"/>
    /// gives then; 0 for none
    /// </summary>
    public int EmblemId => emblem.Length >= 4 ? entry.Read<int>(emblem.Offset) : 0;

    /// <summary>The image of the emblem; null when it is one of the game's own</summary>
    /// <exception cref="InvalidDataException">The image is damaged</exception>
    public EmblemImage? GetEmblem() => emblem.Length > 4 ? EmblemImage.Unpack(entry.Data.Slice(emblem.Offset + 4, emblem.Length - 4)) : null;

    /// <summary>Name, colors, decals and markings of the AC the player uses; null when there is none</summary>
    /// <exception cref="InvalidDataException">The design is damaged</exception>
    public AcDesign? GetDesign() => design.Length > 0 ? AcDesign.Unpack(entry.Bytes(design.Range)) : null;

    const int OsTuningCount = 20;

    /// <summary>Level of each OS tuning entry</summary>
    public Span<int> OsTuning => entry.Many<int>(osTuning, OsTuningCount);

    /// <summary>What the player has received and unlocked</summary>
    public GarageData Garage { get; }

    /// <summary>How many times the game was finished, 0 in the first playthrough</summary>
    public ref int PlaythroughNumber => ref entry.At<int>(playthrough);

    public ref SavedProgress Progress => ref entry.At<SavedProgress>(progress);

    /// <summary>Progress in each mission; places without a mission are empty</summary>
    public Span<SavedMissionFlag> MissionFlags => entry.Many<SavedMissionFlag>(missionFlags, MissionFlagPlaces);

    /// <summary>Steam ID of the owner. The profile has it too.</summary>
    public ref ulong SteamId => ref entry.At<ulong>(steamId);

    InvalidDataException Damaged(string part) => new($"{entry.Name} has damaged data ({part}), or is from an unknown version.");
}
