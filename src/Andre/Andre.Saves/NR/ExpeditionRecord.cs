using System.Runtime.InteropServices;

namespace Andre.Saves.NR;

/// <summary>The record of one expedition.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x750)]
public struct ExpeditionRecord
{
    /// <summary>Version of the record</summary>
    [FieldOffset(0x0)]
    public int Version;

    /// <summary>Number of the expedition</summary>
    [FieldOffset(0x4)]
    public int RunId;

    /// <summary>When the expedition started</summary>
    [FieldOffset(0x8)]
    public long StartTime;

    /// <summary>Length of the expedition in milliseconds</summary>
    [FieldOffset(0x10)]
    public uint PlayTime;

    /// <summary>In-game hour of the last update</summary>
    [FieldOffset(0x29)]
    public byte EndHour;

    /// <summary>In-game minute of the last update</summary>
    [FieldOffset(0x2A)]
    public byte EndMinute;

    /// <summary>In-game second of the last update</summary>
    [FieldOffset(0x2B)]
    public byte EndSecond;

    /// <summary>The Nightlord was defeated</summary>
    [FieldOffset(0x2C)]
    public bool IsWon;

    /// <summary>Kind of expedition, as <see cref="SavedProgress.PlayMode"/></summary>
    [FieldOffset(0x2D)]
    public byte PlayMode;

    /// <summary>Nightlord of the expedition, as a NightBossMenuParam row</summary>
    [FieldOffset(0x2E)]
    public byte TargetBoss;

    /// <summary>Bit 0: the Everdark Sovereign version was fought</summary>
    [FieldOffset(0x2F)]
    public byte Flags;

    /// <summary>Enemies defeated by the player</summary>
    [FieldOffset(0x30)]
    public int EnemiesDefeated;

    /// <summary>Bosses defeated by the team</summary>
    [FieldOffset(0x34)]
    public int TeamBossesDefeated;

    /// <summary>Items picked up by the player</summary>
    [FieldOffset(0x38)]
    public int ItemsFound;

    /// <summary>How often a player who was down was revived</summary>
    [FieldOffset(0x40)]
    public int ReviveCount;

    /// <summary>Deep of Night depth at the start</summary>
    [FieldOffset(0x44)]
    public byte StartDepth;

    /// <summary>Record of the first player</summary>
    [FieldOffset(0x58)]
    public ExpeditionPlayer Player1;

    /// <summary>Record of the second player</summary>
    [FieldOffset(0x2A8)]
    public ExpeditionPlayer Player2;

    /// <summary>Record of the third player</summary>
    [FieldOffset(0x4F8)]
    public ExpeditionPlayer Player3;

    /// <summary>Deep of Night depth of the player's own matching rate when the expedition began</summary>
    [FieldOffset(0x748)]
    public byte MatchingDepth;

    public readonly bool IsEverdarkSovereign => (Flags & 1) != 0;

    /// <summary>The place has no expedition</summary>
    public readonly bool IsEmpty => Version <= 0;
}

/// <summary>What one player did in an expedition. This can be another person: take care with the name.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct ExpeditionPlayer
{
    /// <summary>ID of the player, -1 for an empty record</summary>
    [FieldOffset(0x0)]
    public int PlayerId;

    /// <summary>Name of the player, up to 16 letters and an end mark</summary>
    [FieldOffset(0x4)]
    public fixed ushort NameText[17];

    /// <summary>Nightfarer the player used</summary>
    [FieldOffset(0x26)]
    public byte HeroId;

    /// <summary>Highest level reached</summary>
    [FieldOffset(0x28)]
    public int MaxLevel;

    /// <summary>Crimson flask charges</summary>
    [FieldOffset(0x2C)]
    public byte MaxHpFlasks;

    /// <summary>Runes collected by the player</summary>
    [FieldOffset(0x30)]
    public int RunesCollected;

    /// <summary>Weapons picked up</summary>
    [FieldOffset(0x3C)]
    public int WeaponsFound;

    /// <summary>Talismans picked up</summary>
    [FieldOffset(0x40)]
    public int TalismansFound;

    /// <summary>Goods picked up</summary>
    [FieldOffset(0x44)]
    public int GoodsFound;

    /// <summary>Item IDs of the 5 talisman slots, then of the relic slots</summary>
    [FieldOffset(0x228)]
    public fixed int TalismanRelicIds[10];

    public string Name
    {
        get { fixed (ushort* name = NameText) return SavedText.Get(new Span<ushort>(name, 17)); }
        set { fixed (ushort* name = NameText) SavedText.Set(new Span<ushort>(name, 17), value); }
    }
}
