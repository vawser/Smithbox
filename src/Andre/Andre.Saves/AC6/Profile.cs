using System.Runtime.InteropServices;

namespace Andre.Saves.AC6;

/// <summary>What the title screen shows of a character.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct CharacterSummary
{
    [FieldOffset(0x0)]
    public fixed ushort PilotNameText[19];

    [FieldOffset(0x26)]
    public fixed ushort AcNameText[19];

    /// <summary>Play time in seconds</summary>
    [FieldOffset(0x68)]
    public int PlayTime;

    [FieldOffset(0x88)]
    public ActiveEquipment ActiveEquipment;

    /// <summary>Item ID, with its category in the top four bits, in each <see cref="EquipSlot"/>, -1 for empty</summary>
    [FieldOffset(0xA4)]
    public fixed uint EquipItemIds[CharacterSlot.EquipSlotCount];

    /// <summary>Param row in each <see cref="EquipSlot"/>, -1 for empty</summary>
    [FieldOffset(0x174)]
    public fixed int EquipParamIds[CharacterSlot.EquipSlotCount];

    /// <summary>Name of the pilot, at most 18 letters</summary>
    public string PilotName
    {
        get { fixed (ushort* name = PilotNameText) return SavedText.Get(new Span<ushort>(name, 19)); }
        set { fixed (ushort* name = PilotNameText) SavedText.Set(new Span<ushort>(name, 19), value); }
    }

    /// <summary>Name of the AC, at most 18 letters</summary>
    public string AcName
    {
        get { fixed (ushort* name = AcNameText) return SavedText.Get(new Span<ushort>(name, 19)); }
        set { fixed (ushort* name = AcNameText) SavedText.Set(new Span<ushort>(name, 19), value); }
    }
}

/// <summary>Settings and the title screen's view of the character: entry 9.</summary>
public sealed class Profile
{
    const int Places = 10, FirstPlace = 0x10, SummarySize = 0x1730;

    readonly SaveEntry entry;
    readonly SavedSection keys, menu;
    readonly int version, steamId, options, summary;

    /// <summary>Opens the entry; null when it was never used</summary>
    /// <exception cref="InvalidDataException">The entry is damaged</exception>
    public static Profile? Open(SaveEntry entry) => entry.Read<int>(0) is 0 or -1 ? null : new Profile(entry);

    Profile(SaveEntry entry)
    {
        this.entry = entry;
        var sections = SavedSection.ReadList(entry.Data, 0, entry.Data.Length, out _);
        version = sections.Get("Version", 4).Offset;
        steamId = sections.Get("SteamID", 8).Offset;
        options = sections.Get("OptionData", 0x80).Offset;
        menu = sections.Find("Menu");
        summary = sections.Get("ProfileSummary", SummarySize).Offset;
        keys = sections.Find("KeyConfig");
    }

    /// <summary>Version of the entry's structure</summary>
    public int Version => entry.Read<int>(version);

    /// <summary>Steam ID of the owner. The character has it too.</summary>
    public ref ulong SteamId => ref entry.At<ulong>(steamId);

    public ref SavedOptions Options => ref entry.At<SavedOptions>(options);

    /// <summary>1 for each place of <see cref="Characters"/> in use; the game only uses the first</summary>
    public Span<byte> UsedPlaces => entry.Data.Slice(summary, Places);

    public Span<CharacterSummary> Characters => entry.Many<CharacterSummary>(summary + FirstPlace, Places);

    /// <summary>What the menus remember, as bytes</summary>
    public Span<byte> Menu => entry.Bytes(menu.Range);

    /// <summary>Key bindings, as bytes</summary>
    public Span<byte> KeyBindings => entry.Bytes(keys.Range);

    /// <summary>Copies what the title screen shows from the character. The game does the same when it saves.</summary>
    /// <exception cref="InvalidDataException">The design of the AC is damaged</exception>
    public unsafe void Update(CharacterSlot character)
    {
        ref var place = ref Characters[0];
        place.PilotName = character.Player.PilotName;
        place.AcName = character.GetDesign()?.AcName ?? place.AcName;
        place.PlayTime = character.Header.PlayTime;
        place.ActiveEquipment = character.ActiveEquipment;
        for (int i = 0; i < CharacterSlot.EquipSlotCount; i++)
        {
            place.EquipItemIds[i] = character.GetEquippedItemId((EquipSlot)i);
            place.EquipParamIds[i] = character.EquipParamIds[i];
        }
    }
}
