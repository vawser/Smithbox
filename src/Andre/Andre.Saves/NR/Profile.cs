using System.Runtime.InteropServices;

namespace Andre.Saves.NR;

/// <summary>What the title screen shows of a character: a copy, which the game renews whenever it saves the character.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x172)]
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
    [FieldOffset(0x36)]
    public fixed byte Face[0x120];

    /// <summary>Which of the equipped weapons and ammunition is in use</summary>
    [FieldOffset(0x156)]
    public ActiveEquipment ActiveEquipment;

    public string Name
    {
        get { fixed (ushort* name = CharacterName) return SavedText.Get(new Span<ushort>(name, 17)); }
        set { fixed (ushort* name = CharacterName) SavedText.Set(new Span<ushort>(name, 17), value); }
    }
}

/// <summary>
/// The part of a Nightreign save that all characters share: entry 10. A view on the entry, like <see cref="CharacterSlot"/>.
/// <see cref="Expeditions"/> has names of other players.
/// </summary>
public sealed unsafe class Profile
{
    public const int SlotCount = 10, ExpeditionCount = 100;
    const int OldestVersion = 0x66, DeepRelicVersion = 0xC9, ExtraFlagVersion = 0xCB, LongRecordVersion = 0x12D, OptionSize = 0x140, KeyBindingSize = 0xA0;

    readonly SaveEntry entry;
    readonly int equipSlots, options, used, summaries, summarySize, keyBindings, nextRunId, expeditions, recording;
    readonly SavedRange menu;
    IReadOnlyList<SavedChunk>? menuParts;

    /// <exception cref="InvalidDataException">The entry is damaged, or from an unsupported version</exception>
    public static Profile Open(SaveEntry entry) => new(entry);

    Profile(SaveEntry entry)
    {
        this.entry = entry;
        var reader = new SaveReader(entry);

        reader.Skip(4 + 8);
        if (Version < OldestVersion)
            throw new InvalidDataException($"{entry.Name} is from an old version of the game ({Version}). Load and save it in the game first.");

        equipSlots = Version >= DeepRelicVersion ? 32 : 29;
        options = reader.Skip(OptionSize);
        menu = reader.Menu();
        used = reader.Skip(SlotCount);
        summarySize = sizeof(CharacterSummary) + equipSlots * 8 + 30;
        summaries = reader.Skip((long)SlotCount * summarySize);
        Characters = new SavedRecords<CharacterSummary>(entry, Enumerable.Range(0, SlotCount).Select(i => summaries + i * summarySize));

        reader.Skip(1 + 0x12);
        keyBindings = reader.Skip(KeyBindingSize);
        reader.Menu();
        reader.Skip(8);
        reader.Skip(0x80);      // play log
        reader.Skip(0x40);      // for joining an expedition again
        reader.Sized();
        reader.Skip(Version >= ExtraFlagVersion ? 3 : 2);

        int results = reader.Skip(0x10);
        if (!entry.Data.Slice(results, 4).SequenceEqual("RSCL"u8))
            throw new InvalidDataException($"{entry.Name} has no records of expeditions at 0x{results:X}: it is damaged, or from an unknown version.");

        nextRunId = reader.Skip(0xC) + 4;
        if (HasExpeditions)
        {
            expeditions = reader.Skip<ExpeditionRecord>(ExpeditionCount);
            recording = reader.Skip(1);
            reader.Skip<ExpeditionRecord>();
        }
        Length = reader.Position;
    }

    /// <summary>Bytes of the entry that are known. The track of the running expedition follows.</summary>
    public int Length { get; }

    /// <summary>Version of the entry's structure</summary>
    public int Version => entry.Read<int>(0);

    /// <summary>Steam ID of the owner. Every character has it too.</summary>
    public ref ulong SteamId => ref entry.At<ulong>(4);

    /// <summary>The game options, one byte each</summary>
    public Span<byte> OptionBytes => entry.Data.Slice(options, OptionSize);

    /// <summary>Whether each slot has a character. A deleted character's data stays in its slot.</summary>
    public Span<bool> UsedSlots => entry.Many<bool>(used, SlotCount);

    /// <summary>The character list of the title screen, one for each slot</summary>
    public SavedRecords<CharacterSummary> Characters { get; }

    /// <summary>
    /// Item in each equipment slot of a character in <see cref="Characters"/>: the kind as in a handle in the top four bits, then the
    /// lowest 23 bits of the param row; 0 for empty
    /// </summary>
    public Span<uint> EquipKeys(int slot) => entry.Many<uint>(EquipmentOf(slot), equipSlots);

    /// <summary>Param row in each equipment slot of a character in <see cref="Characters"/>, as <see cref="CharacterSlot.EquipParamIds"/></summary>
    public Span<int> EquipParamIds(int slot) => entry.Many<int>(EquipmentOf(slot) + equipSlots * 4, equipSlots);

    int EquipmentOf(int slot)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(slot);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(slot, SlotCount);
        return summaries + slot * summarySize + sizeof(CharacterSummary);
    }

    /// <summary>Renews name, level and runes on the title screen, after changes to them</summary>
    /// <param name="slot">0 to 9, the same as the character's entry</param>
    /// <param name="character">The character in that entry</param>
    public void Update(int slot, CharacterSlot character)
    {
        ref var summary = ref Characters[slot];
        summary.Name = character.Player.Name;
        summary.Level = character.Player.Level;
        summary.TotalRunes = character.Player.TotalRunes;
    }

    /// <summary>Parts of the menu state. They aren't taken apart.</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedChunk> MenuParts => menuParts ??= SavedChunk.Read(entry, menu);

    /// <summary>Keyboard and mouse bindings, 4 bytes each: the key code, then bits for keys held with it</summary>
    public Span<byte> KeyBindings => entry.Data.Slice(keyBindings, KeyBindingSize);

    /// <summary><see cref="ExpeditionRecord.RunId"/> of the next expedition</summary>
    public ref int NextRunId => ref entry.At<int>(nextRunId);

    /// <summary>Whether the records of expeditions can be read. An older save has a shorter version of them.</summary>
    public bool HasExpeditions => Version >= LongRecordVersion;

    /// <summary>The last 100 expeditions of all characters, empty places included; none when <see cref="HasExpeditions"/> is false</summary>
    public Span<ExpeditionRecord> Expeditions => entry.Many<ExpeditionRecord>(expeditions, HasExpeditions ? ExpeditionCount : 0);

    /// <summary>An expedition is running, so <see cref="CurrentExpedition"/> is in use</summary>
    public bool IsRecording => HasExpeditions && entry.Read<bool>(recording);

    /// <summary>The record of the running expedition</summary>
    /// <exception cref="InvalidOperationException"><see cref="HasExpeditions"/> is false</exception>
    public ref ExpeditionRecord CurrentExpedition
    {
        get
        {
            if (!HasExpeditions)
                throw new InvalidOperationException("This save is too old to have records of expeditions in the known form.");

            return ref entry.At<ExpeditionRecord>(recording + 1);
        }
    }
}
