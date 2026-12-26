using System.Runtime.InteropServices;

namespace Andre.Saves.NR;

/// <summary>Statistics of the character, updated at the end of every expedition.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public struct SavedStatistics
{
    /// <summary>Time spent in expeditions, in milliseconds</summary>
    [FieldOffset(0x0)]
    public uint TotalPlayTime;

    /// <summary>Number of expeditions played</summary>
    [FieldOffset(0x4)]
    public int ExpeditionsPlayed;

    /// <summary>Number of expeditions won</summary>
    [FieldOffset(0x8)]
    public int ExpeditionsWon;

    /// <summary>Expeditions won in a row</summary>
    [FieldOffset(0xC)]
    public int WinStreak;

    /// <summary>Most expeditions won in a row</summary>
    [FieldOffset(0x10)]
    public int BestWinStreak;

    /// <summary>Deep of Night expeditions won in a row</summary>
    [FieldOffset(0x14)]
    public int DeepNightWinStreak;

    /// <summary>Most Deep of Night expeditions won in a row</summary>
    [FieldOffset(0x18)]
    public int BestDeepNightWinStreak;

    /// <summary>How often an event has finished an expedition for the player</summary>
    [FieldOffset(0x1C)]
    public int FinalizedExpeditions;

    /// <summary>Highest depth reached in Deep of Night</summary>
    [FieldOffset(0x20)]
    public int HighestDepth;

    /// <summary>Highest Deep of Night rating</summary>
    [FieldOffset(0x24)]
    public int HighestDepthRating;

    /// <summary>Runes spent in the current expedition</summary>
    [FieldOffset(0x28)]
    public int RunesSpent;

    /// <summary>Weapons obtained in the current expedition</summary>
    [FieldOffset(0x2C)]
    public int WeaponsObtained;

    /// <summary>Runes lost to deaths in the current expedition</summary>
    [FieldOffset(0x30)]
    public int RunesLost;

    /// <summary>Marked enemies defeated</summary>
    [FieldOffset(0x38)]
    public int FlaggedEnemiesDefeated;

    /// <summary>Totals of all expeditions outside Deep of Night</summary>
    [FieldOffset(0x48)]
    public SavedTotals Normal;

    /// <summary>Totals of the Deep of Night expeditions</summary>
    [FieldOffset(0xE8)]
    public SavedTotals DeepNight;
}

/// <summary>Totals and records of one kind of expedition.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public struct SavedTotals
{
    /// <summary>Enemies defeated in all expeditions</summary>
    [FieldOffset(0x0)]
    public int EnemiesDefeated;

    /// <summary>Bosses defeated in all expeditions</summary>
    [FieldOffset(0x4)]
    public int BossesDefeated;

    /// <summary>Items picked up in all expeditions</summary>
    [FieldOffset(0x8)]
    public int ItemsFound;

    /// <summary>Most enemies defeated in one expedition</summary>
    [FieldOffset(0x10)]
    public int MostEnemiesDefeated;

    /// <summary>Most bosses defeated in one expedition</summary>
    [FieldOffset(0x14)]
    public int MostBossesDefeated;

    /// <summary>Most items picked up in one expedition</summary>
    [FieldOffset(0x18)]
    public int MostItemsFound;

    /// <summary>Expeditions played with one of five special map states</summary>
    [FieldOffset(0x20)]
    public int ShiftingEarthExpeditions;

    /// <summary>Most runes collected in one expedition</summary>
    [FieldOffset(0x2C)]
    public int MostRunesCollected;

    /// <summary>Most runes spent in one expedition</summary>
    [FieldOffset(0x30)]
    public int MostRunesSpent;

    /// <summary>How often a player who was down was revived, over all expeditions</summary>
    [FieldOffset(0x34)]
    public int TimesRevived;

    /// <summary>Most revives of players who were down in one expedition</summary>
    [FieldOffset(0x38)]
    public int MostTimesRevived;

    /// <summary>Lasting buffs and equipment effects held at the end of each expedition, added up</summary>
    [FieldOffset(0x3C)]
    public int PassiveBuffs;

    /// <summary>Most lasting buffs and equipment effects held at the end of one expedition</summary>
    [FieldOffset(0x40)]
    public int MostPassiveBuffs;

    /// <summary>Weapons obtained in all expeditions</summary>
    [FieldOffset(0x44)]
    public int WeaponsObtained;

    /// <summary>Most runes lost in one expedition</summary>
    [FieldOffset(0x48)]
    public int MostRunesLost;

    /// <summary>Runes spent in all expeditions</summary>
    [FieldOffset(0x58)]
    public long RunesSpent;

    /// <summary>Runes collected in all expeditions</summary>
    [FieldOffset(0x60)]
    public long RunesCollected;

    /// <summary>Murk earned in all expeditions</summary>
    [FieldOffset(0x68)]
    public long MurkEarned;

    /// <summary>Sovereign Sigils earned in all expeditions</summary>
    [FieldOffset(0x70)]
    public long SovereignSigilsEarned;
}

/// <summary>Rewards of an expedition, kept until they are given out.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct SavedRewards
{
    /// <summary>Number of the expedition the rewards belong to, 0 for none</summary>
    [FieldOffset(0x0)]
    public int RunId;

    /// <summary>Murk earned in the expedition</summary>
    [FieldOffset(0x4)]
    public ushort MurkEarned;

    /// <summary>Sovereign Sigils earned times 2; the lowest bit is a flag</summary>
    [FieldOffset(0x6)]
    public ushort SovereignSigilInfo;

    /// <summary>Entries used in <see cref="RewardGoods"/></summary>
    [FieldOffset(0xA)]
    public byte RewardGoodsCount;

    /// <summary>Entries used in <see cref="Relics"/></summary>
    [FieldOffset(0xB)]
    public byte RelicCount;

    /// <summary>Goods collected in the expedition that give a reward at its end</summary>
    [FieldOffset(0xC)]
    public fixed int RewardGoods[5];

    /// <summary>Relics received at the end of the expedition</summary>
    [FieldOffset(0x20)]
    public fixed int Relics[20];
}
