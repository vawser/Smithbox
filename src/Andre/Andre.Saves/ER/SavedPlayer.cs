using System.Runtime.InteropServices;

namespace Andre.Saves.ER;

/// <summary>
/// Stats, runes, name and settings of the character. The game saves this part of its PlayerGameData class as it is in
/// memory, from offset 8 on; space between fields is unknown, not unused.
/// </summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1B0)]
public unsafe struct SavedPlayer
{
    /// <summary>ID of the player, -1 for none; 10000000 to 10000039 for the NPC player slots.</summary>
    [FieldOffset(0x0)]
    public int PlayerId;

    /// <summary>HP the character is loaded with.</summary>
    [FieldOffset(0x8)]
    public int Hp;

    /// <summary>Maximum HP.</summary>
    [FieldOffset(0xC)]
    public int MaxHp;

    /// <summary>Maximum HP from the stats alone.</summary>
    [FieldOffset(0x10)]
    public int BaseMaxHp;

    /// <summary>FP the character is loaded with.</summary>
    [FieldOffset(0x14)]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x18)]
    public int MaxFp;

    /// <summary>Maximum FP from the stats alone.</summary>
    [FieldOffset(0x1C)]
    public int BaseMaxFp;

    /// <summary>Stamina the character is loaded with.</summary>
    [FieldOffset(0x24)]
    public int Stamina;

    /// <summary>Maximum stamina.</summary>
    [FieldOffset(0x28)]
    public int MaxStamina;

    /// <summary>Maximum stamina from the stats alone.</summary>
    [FieldOffset(0x2C)]
    public int BaseMaxStamina;

    [FieldOffset(0x34)]
    public int Vigor;

    [FieldOffset(0x38)]
    public int Mind;

    [FieldOffset(0x3C)]
    public int Endurance;

    [FieldOffset(0x40)]
    public int Strength;

    [FieldOffset(0x44)]
    public int Dexterity;

    [FieldOffset(0x48)]
    public int Intelligence;

    [FieldOffset(0x4C)]
    public int Faith;

    [FieldOffset(0x50)]
    public int Arcane;

    /// <summary>Starting value of Humanity; not used by the retail game.</summary>
    [FieldOffset(0x54)]
    public int BaseHumanity;

    [FieldOffset(0x58)]
    public int Humanity;

    [FieldOffset(0x5C)]
    public int Vitality;

    [FieldOffset(0x60)]
    public int Level;

    [FieldOffset(0x64)]
    public int Runes;

    [FieldOffset(0x68)]
    public int TotalRunes;

    /// <summary>Remaining gauge of the 7 status ailments kept over a load, -1 for full.</summary>
    [FieldOffset(0x70)]
    public fixed int StatusBuildup[7];

    /// <summary>Runes earned from bosses that are still to be paid out.</summary>
    [FieldOffset(0x8C)]
    public int RuneMemory;

    /// <summary>Kind of player: host, white phantom, invader and so on.</summary>
    [FieldOffset(0x90)]
    public int CharacterType;

    /// <summary>Name of the character.</summary>
    [FieldOffset(0x94)]
    public fixed ushort CharacterName[17];

    [FieldOffset(0xB6)]
    public byte Gender;

    /// <summary>Starting class of the character.</summary>
    [FieldOffset(0xB7)]
    public byte StartingClass;

    /// <summary>Covenant of the player; not used by the retail game.</summary>
    [FieldOffset(0xB8)]
    public byte Covenant;

    /// <summary>Voice of the character.</summary>
    [FieldOffset(0xBA)]
    public byte VoiceType;

    /// <summary>Keepsake chosen at character creation.</summary>
    [FieldOffset(0xBB)]
    public byte KeepsakeId;

    /// <summary>Number of Memory Stones the player has had.</summary>
    [FieldOffset(0xBD)]
    public byte MemoryStoneCount;

    /// <summary>Talisman slots gained from Talisman Pouches, on top of the base number.</summary>
    [FieldOffset(0xBE)]
    public byte ExtraTalismanSlots;

    /// <summary>Highest reinforcement level of any weapon the player has had, used for matching.</summary>
    [FieldOffset(0xBF)]
    public byte MaxWeaponReinforceLevel;

    [FieldOffset(0xD7)]
    public byte FurlcallingFingerRemedyActive;

    /// <summary>The item for the host mode was spent and nobody has joined yet.</summary>
    [FieldOffset(0xD8)]
    public bool IsHostModeItemUsed;

    /// <summary>The host mode ended and this still has to be handled: its item is given back when nobody joined.</summary>
    [FieldOffset(0xD9)]
    public bool HasHostModeEnded;

    /// <summary>Weapon level used for matching with other players.</summary>
    [FieldOffset(0xDA)]
    public byte MatchingWeaponLevel;

    /// <summary>White cipher ring is on in the own world.</summary>
    [FieldOffset(0xDB)]
    public bool IsWhiteCipherRingActive;

    /// <summary>Blue cipher ring is on in the own world.</summary>
    [FieldOffset(0xDC)]
    public bool IsBlueCipherRingActive;

    /// <summary>How the player joined the current world.</summary>
    [FieldOffset(0xDD)]
    public byte JoinType;

    /// <summary>Points that allow being invaded while alone.</summary>
    [FieldOffset(0xEC)]
    public uint SoloInvasionPoints;

    /// <summary>Scadutree Blessing level.</summary>
    [FieldOffset(0xF4)]
    public byte ScadutreeBlessing;

    /// <summary>Revered Spirit Ash Blessing level.</summary>
    [FieldOffset(0xF5)]
    public byte SpiritAshBlessing;

    /// <summary>Number of curse-resisting items the player carries.</summary>
    [FieldOffset(0xF6)]
    public byte ResistCurseItemCount;

    [FieldOffset(0xF7)]
    public byte RuneArcActive;

    /// <summary>Crimson flask charges assigned to the player.</summary>
    [FieldOffset(0xF9)]
    public byte MaxHpFlasks;

    /// <summary>Cerulean flask charges assigned to the player.</summary>
    [FieldOffset(0xFA)]
    public byte MaxFpFlasks;

    [FieldOffset(0x101)]
    public bool IsTotalRunesCapped;

    /// <summary>HP kept while the player is in another world.</summary>
    [FieldOffset(0x108)]
    public int StoredHp;

    /// <summary>FP kept while the player is in another world.</summary>
    [FieldOffset(0x10C)]
    public int StoredFp;

    /// <summary>Multiplayer password, 8 letters and an end mark.</summary>
    [FieldOffset(0x110)]
    public fixed ushort MultiplayPassword[9];

    /// <summary>Five group passwords of 8 letters and an end mark each.</summary>
    [FieldOffset(0x122)]
    public fixed ushort GroupPasswords[45];

    /// <summary>Crimson flask charges kept while the player is in another world.</summary>
    [FieldOffset(0x17C)]
    public byte StoredHpFlasks;

    /// <summary>Cerulean flask charges kept while the player is in another world.</summary>
    [FieldOffset(0x17D)]
    public byte StoredFpFlasks;

    /// <summary>Name of the character, at most 16 letters. The profile holds a copy for the title screen.</summary>
    public string Name
    {
        get { fixed (ushort* name = CharacterName) return SavedText.Get(new Span<ushort>(name, 17)); }
        set { fixed (ushort* name = CharacterName) SavedText.Set(new Span<ushort>(name, 17), value); }
    }
}
