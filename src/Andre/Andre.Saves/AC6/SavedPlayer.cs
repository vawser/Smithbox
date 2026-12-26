using System.Runtime.InteropServices;

namespace Andre.Saves.AC6;

/// <summary>
/// AP, EN, COAM and name of the pilot. The game saves this part of its PlayerGameData class as it is in memory, from offset 8 on; space
/// between fields is unknown, not unused.
/// </summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct SavedPlayer
{
    /// <summary>ID of the player, -1 for none</summary>
    [FieldOffset(0x0)]
    public int PlayerId;

    /// <summary>ID of the player within the session</summary>
    [FieldOffset(0x4)]
    public int SessionPlayerId;

    /// <summary>AP the character is loaded with</summary>
    [FieldOffset(0x8)]
    public int Hp;

    /// <summary>Maximum AP</summary>
    [FieldOffset(0xC)]
    public int MaxHp;

    /// <summary>Maximum AP from the parts alone</summary>
    [FieldOffset(0x10)]
    public int BaseMaxHp;

    /// <summary>Magic points of older games. No use in this game is known</summary>
    [FieldOffset(0x14)]
    public int Fp;

    /// <summary>Maximum magic points</summary>
    [FieldOffset(0x18)]
    public int MaxFp;

    /// <summary>Maximum magic points before any change</summary>
    [FieldOffset(0x1C)]
    public int BaseMaxFp;

    /// <summary>Stamina the character is loaded with</summary>
    [FieldOffset(0x24)]
    public float Stamina;

    /// <summary>Maximum stamina</summary>
    [FieldOffset(0x28)]
    public float MaxStamina;

    /// <summary>Maximum stamina from the parts alone</summary>
    [FieldOffset(0x2C)]
    public float BaseMaxStamina;

    /// <summary>EN the character is loaded with</summary>
    [FieldOffset(0x34)]
    public float Energy;

    /// <summary>Maximum EN</summary>
    [FieldOffset(0x38)]
    public float MaxEnergy;

    /// <summary>Stat of older games</summary>
    [FieldOffset(0x3C)]
    public int Vigor;

    /// <summary>Stat of older games</summary>
    [FieldOffset(0x40)]
    public int Mind;

    /// <summary>Stat of older games</summary>
    [FieldOffset(0x44)]
    public int Endurance;

    /// <summary>Stat of older games</summary>
    [FieldOffset(0x48)]
    public int Strength;

    /// <summary>Stat of older games</summary>
    [FieldOffset(0x4C)]
    public int Dexterity;

    /// <summary>Stat of older games</summary>
    [FieldOffset(0x50)]
    public int Intelligence;

    /// <summary>Stat of older games</summary>
    [FieldOffset(0x54)]
    public int Faith;

    /// <summary>Stat of older games</summary>
    [FieldOffset(0x58)]
    public int Arcane;

    /// <summary>Stat of older games</summary>
    [FieldOffset(0x5C)]
    public int Humanity;

    /// <summary>Stat of older games</summary>
    [FieldOffset(0x64)]
    public int Vitality;

    /// <summary>Level of older games</summary>
    [FieldOffset(0x68)]
    public int Level;

    /// <summary>Money of the player</summary>
    [FieldOffset(0x6C)]
    public int Coam;

    /// <summary>Money earned in all</summary>
    [FieldOffset(0x70)]
    public long TotalCoam;

    /// <summary>Kind of player: 0 for the player in their own world</summary>
    [FieldOffset(0x7C)]
    public int CharacterType;

    /// <summary>Name of the pilot, 18 letters and an end mark</summary>
    [FieldOffset(0x80)]
    public fixed ushort PilotNameText[19];

    /// <summary>Body type of the character, 0 or 1 as in CharaInitParam npcPlayerSex</summary>
    [FieldOffset(0xA6)]
    public byte Gender;

    /// <summary>Starting data of the character</summary>
    [FieldOffset(0xAA)]
    public byte StartingClass;

    /// <summary>Extra starting items, a leftover of older games</summary>
    [FieldOffset(0xAC)]
    public byte KeepsakeId;

    /// <summary>The player has a multiplayer penalty for lost connections</summary>
    [FieldOffset(0xAE)]
    public bool IsNetPenalized;

    /// <summary>Covenant of older games</summary>
    [FieldOffset(0xF5)]
    public byte Covenant;

    /// <summary>A multiplayer session was started and has not ended yet</summary>
    [FieldOffset(0x111)]
    public bool IsSessionUnfinished;

    /// <summary>Points collected for lost connections</summary>
    [FieldOffset(0x112)]
    public ushort NetPenaltyPoints;

    /// <summary>Time left of the multiplayer penalty</summary>
    [FieldOffset(0x114)]
    public float NetPenaltyTime;

    /// <summary>Name of the pilot, at most 18 letters. The profile holds a copy for the title screen.</summary>
    public string PilotName
    {
        get { fixed (ushort* name = PilotNameText) return SavedText.Get(new Span<ushort>(name, 19)); }
        set { fixed (ushort* name = PilotNameText) SavedText.Set(new Span<ushort>(name, 19), value); }
    }
}
