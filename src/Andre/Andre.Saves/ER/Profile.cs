using System.Runtime.InteropServices;

namespace Andre.Saves.ER;

/// <summary>What the title screen shows of a character: a copy, which the game renews whenever it saves the character.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24C)]
public unsafe struct CharacterSummary
{
    [FieldOffset(0x0)]
    public fixed ushort CharacterName[17];

    [FieldOffset(0x22)]
    public int Level;

    /// <summary>Play time in seconds</summary>
    [FieldOffset(0x26)]
    public int PlayTime;

    [FieldOffset(0x2A)]
    public int TotalRunes;

    /// <summary>Packed ID of the map the character is in</summary>
    [FieldOffset(0x2E)]
    public uint MapId;

    /// <summary>PlaceName text of where the character is</summary>
    [FieldOffset(0x32)]
    public int PlaceNameId;

    /// <summary>The face, 0x120 bytes that start with "FACE"</summary>
    [FieldOffset(0x3A)]
    public fixed byte Face[0x120];

    /// <summary>Which of the equipped weapons and ammunition is in use</summary>
    [FieldOffset(0x162)]
    public ActiveEquipment ActiveEquipment;

    /// <summary>
    /// Item in each equipment slot once more: the kind as in a handle in the top four bits (8 weapon, 9 armor, A talisman), then the
    /// lowest 23 bits of the param row; 0 for empty
    /// </summary>
    [FieldOffset(0x17E)]
    public fixed uint EquipKeys[22];

    /// <summary>Param row in each equipment slot, as <see cref="CharacterSlot.EquipParamIds"/></summary>
    [FieldOffset(0x1D6)]
    public fixed int EquipParamIds[22];

    [FieldOffset(0x243)]
    public byte StartingClass;

    /// <summary>Keepsake chosen at character creation</summary>
    [FieldOffset(0x244)]
    public byte KeepsakeId;

    public string Name
    {
        get { fixed (ushort* name = CharacterName) return SavedText.Get(new Span<ushort>(name, 17)); }
        set { fixed (ushort* name = CharacterName) SavedText.Set(new Span<ushort>(name, 17), value); }
    }
}

/// <summary>A place for a face the player saved.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct FavouriteFace
{
    /// <summary>Flags and body type, not taken apart</summary>
    [FieldOffset(0x0)]
    public fixed byte Header[0x10];

    /// <summary>The face, 0x120 bytes that start with "FACE"; all zero in an empty place</summary>
    [FieldOffset(0x10)]
    public fixed byte Face[0x120];

    public bool IsEmpty => Face[0] == 0;
}

/// <summary>The part of an Elden Ring save that all characters share: entry 10. A view on the entry, like <see cref="CharacterSlot"/>.</summary>
public sealed class Profile
{
    public const int SlotCount = 10;

    readonly SaveEntry entry;
    readonly int options, used, summaries, keyBindings;
    readonly SavedRange menu;
    IReadOnlyList<SavedChunk>? menuParts;

    /// <exception cref="InvalidDataException">The entry is damaged</exception>
    public static Profile Open(SaveEntry entry) => new(entry);

    Profile(SaveEntry entry)
    {
        this.entry = entry;
        var reader = new SaveReader(entry);

        reader.Skip(4 + 8);
        options = reader.Skip(0x140);
        menu = reader.Menu();
        used = reader.Skip(SlotCount);
        summaries = reader.Skip<CharacterSummary>(SlotCount);
        reader.Skip(4 + 1 + 0x12);
        keyBindings = reader.Skip(0xA0);
        reader.Menu();
        reader.Skip(8);
        Length = reader.Position;
    }

    /// <summary>Bytes of the entry that are in use</summary>
    public int Length { get; }

    /// <summary>Version of the entry's structure</summary>
    public int Version => entry.Read<int>(0);

    /// <summary>Steam ID of the owner. Every character has it too.</summary>
    public ref ulong SteamId => ref entry.At<ulong>(4);

    /// <summary>Game options: camera, sound and the like</summary>
    public ref GameOptions Options => ref entry.At<GameOptions>(options);

    /// <summary>All bytes of <see cref="Options"/>, also those without a name</summary>
    public Span<byte> OptionBytes => entry.Data.Slice(options, 0x140);

    /// <summary>Whether each slot has a character. A deleted character's data stays in its slot.</summary>
    public Span<bool> UsedSlots => entry.Many<bool>(used, SlotCount);

    /// <summary>The character list of the title screen, one for each slot</summary>
    public Span<CharacterSummary> Characters => entry.Many<CharacterSummary>(summaries, SlotCount);

    /// <summary>Renews what the title screen shows of a character, after changes to its name, level or equipment</summary>
    /// <param name="slot">0 to 9, the same as the character's entry</param>
    /// <param name="character">The character in that entry</param>
    public unsafe void Update(int slot, CharacterSlot character)
    {
        ref var summary = ref Characters[slot];
        ref var player = ref character.Player;
        summary.Name = player.Name;
        summary.Level = player.Level;
        summary.TotalRunes = player.TotalRunes;
        summary.StartingClass = player.StartingClass;
        summary.ActiveEquipment = character.ActiveEquipment;
        for (int i = 0; i < character.EquipParamIds.Length; i++)
        {
            int id = character.EquipParamIds[i];
            summary.EquipParamIds[i] = id;
            summary.EquipKeys[i] = id < 0 ? 0 : (character.EquipHandles[i] & 0xF0000000) | ((uint)id & 0x7FFFFF);
        }
    }

    /// <summary>Raw bytes of <see cref="FavouriteFaces"/> and other menu state</summary>
    public Span<byte> MenuData => entry.Bytes(menu);

    /// <summary>The parts of <see cref="MenuData"/>: 0xFACE favourite faces, 1 title screen, 3 status screen, 4 input history</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedChunk> MenuParts => menuParts ??= SavedChunk.Read(entry, menu);

    /// <summary>The 15 places for faces saved at character creation or the mirror</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public unsafe Span<FavouriteFace> FavouriteFaces
    {
        get
        {
            var part = MenuParts.FirstOrDefault(p => p.Type == 0xFACE);
            return part is null ? [] : entry.Many<FavouriteFace>(part.Content.Offset, part.Content.Length / sizeof(FavouriteFace));
        }
    }

    /// <summary>Keyboard and mouse bindings, 4 bytes each: the key code, then bits for keys held with it</summary>
    public Span<byte> KeyBindings => entry.Data.Slice(keyBindings, 0xA0);
}
