using System.Runtime.InteropServices;

namespace Andre.Saves.NR;

/// <summary>
/// Stats, runes, murk, name and settings of the character. The game saves this part of its PlayerGameData class as it is in
/// memory, from offset 8 on; space between fields is unknown, not unused. The game sets level and stats again when an expedition starts.
/// </summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1B0)]
public unsafe struct SavedPlayer
{
    /// <summary>ID of the player, -1 for none; 10000 to 10039 for the NPC player slots</summary>
    [FieldOffset(0x0)]
    public int PlayerId;

    /// <summary>HP the character is loaded with</summary>
    [FieldOffset(0x8)]
    public int Hp;

    /// <summary>Maximum HP</summary>
    [FieldOffset(0xC)]
    public int MaxHp;

    /// <summary>Maximum HP from the hero and level alone</summary>
    [FieldOffset(0x10)]
    public int BaseMaxHp;

    /// <summary>FP the character is loaded with</summary>
    [FieldOffset(0x14)]
    public int Fp;

    /// <summary>Maximum FP</summary>
    [FieldOffset(0x18)]
    public int MaxFp;

    /// <summary>Maximum FP from the hero and level alone</summary>
    [FieldOffset(0x1C)]
    public int BaseMaxFp;

    /// <summary>Stamina the character is loaded with</summary>
    [FieldOffset(0x20)]
    public int Stamina;

    /// <summary>Maximum stamina</summary>
    [FieldOffset(0x24)]
    public int MaxStamina;

    /// <summary>Maximum stamina from the hero and level alone</summary>
    [FieldOffset(0x28)]
    public int BaseMaxStamina;

    [FieldOffset(0x2C)]
    public int Vigor;

    [FieldOffset(0x30)]
    public int Mind;

    [FieldOffset(0x34)]
    public int Endurance;

    [FieldOffset(0x38)]
    public int Strength;

    [FieldOffset(0x3C)]
    public int Dexterity;

    [FieldOffset(0x40)]
    public int Intelligence;

    [FieldOffset(0x44)]
    public int Faith;

    [FieldOffset(0x48)]
    public int Arcane;

    /// <summary>Starting value of Humanity</summary>
    [FieldOffset(0x4C)]
    public int BaseHumanity;

    [FieldOffset(0x50)]
    public int Humanity;

    /// <summary>Sovereign Sigils the player has</summary>
    [FieldOffset(0x54)]
    public uint SovereignSigils;

    /// <summary>Sovereign Sigils ever received</summary>
    [FieldOffset(0x58)]
    public uint TotalSovereignSigils;

    [FieldOffset(0x60)]
    public int Level;

    [FieldOffset(0x64)]
    public int Runes;

    [FieldOffset(0x68)]
    public int TotalRunes;

    /// <summary>Remaining resistance to each status ailment, -1 for not set</summary>
    [FieldOffset(0x70)]
    public fixed int StatusBuildup[7];

    /// <summary>Name of the character: up to 16 letters and an end mark</summary>
    [FieldOffset(0x94)]
    public fixed ushort CharacterName[17];

    [FieldOffset(0xB6)]
    public byte Gender;

    /// <summary>Covenant of the player</summary>
    [FieldOffset(0xB8)]
    public byte Covenant;

    /// <summary>Voice of the character</summary>
    [FieldOffset(0xBA)]
    public byte VoiceType;

    /// <summary>Memory stones the player has</summary>
    [FieldOffset(0xBD)]
    public byte MemoryStoneCount;

    /// <summary>Talisman slots added to the base number</summary>
    [FieldOffset(0xBE)]
    public byte ExtraTalismanSlots;

    /// <summary>Nightfarer the player uses</summary>
    [FieldOffset(0xBF)]
    public byte HeroId;

    /// <summary>Murk the player has</summary>
    [FieldOffset(0xC8)]
    public uint Murk;

    /// <summary>Item slots added by small pouches</summary>
    [FieldOffset(0xD0)]
    public byte SmallPouchCount;

    /// <summary>More item slots, given by a second kind of small pouch</summary>
    [FieldOffset(0xD1)]
    public byte RelicSmallPouchCount;

    /// <summary>The last two Nightlords defeated</summary>
    [FieldOffset(0xD4)]
    public fixed byte RecentBossWins[2];

    /// <summary>Item slots added over the normal limit</summary>
    [FieldOffset(0xDC)]
    public byte ExtraItemSlots;

    /// <summary>CharaInitParam row the player was set up from</summary>
    [FieldOffset(0xE0)]
    public int CharaInitParamId;

    /// <summary>Number of owned items that protect from the curse</summary>
    [FieldOffset(0xF6)]
    public byte ResistCurseItemCount;

    /// <summary>Crimson flask charges of the player</summary>
    [FieldOffset(0xF7)]
    public byte MaxHpFlasks;

    /// <summary>Cerulean flask charges of the player</summary>
    [FieldOffset(0xF8)]
    public byte MaxFpFlasks;

    /// <summary>Highest level reached in the expedition</summary>
    [FieldOffset(0x104)]
    public int MaxLevel;

    /// <summary>Runes collected in the expedition, spent ones included</summary>
    [FieldOffset(0x108)]
    public uint RunesCollected;

    /// <summary>Multiplayer password</summary>
    [FieldOffset(0x110)]
    public fixed ushort MultiplayPassword[9];

    /// <summary>Five group passwords of 8 letters and an end mark each</summary>
    [FieldOffset(0x122)]
    public fixed ushort GroupPasswords[45];

    /// <summary>Near death level of the player, which decides how hard a revive is</summary>
    [FieldOffset(0x17F)]
    public byte NearDeathCount;

    /// <summary>HP of the first family spirit of the Revenant, below 0 for none stored</summary>
    [FieldOffset(0x180)]
    public int FirstSpiritHp;

    /// <summary>HP of the second family spirit of the Revenant, below 0 for none stored</summary>
    [FieldOffset(0x184)]
    public int SecondSpiritHp;

    /// <summary>HP of the third family spirit of the Revenant, below 0 for none stored</summary>
    [FieldOffset(0x188)]
    public int ThirdSpiritHp;

    /// <summary>Murk ever received</summary>
    [FieldOffset(0x190)]
    public uint TotalMurk;

    /// <summary>Rate used to match players for Deep of Night expeditions, in the low 24 bits. The top 8 bits hold something else</summary>
    [FieldOffset(0x198)]
    public int ChaosMatchRate;

    /// <summary>Name of the character, at most 16 letters. The profile holds a copy for the title screen.</summary>
    public string Name
    {
        get { fixed (ushort* name = CharacterName) return SavedText.Get(new Span<ushort>(name, 17)); }
        set { fixed (ushort* name = CharacterName) SavedText.Set(new Span<ushort>(name, 17), value); }
    }
}
