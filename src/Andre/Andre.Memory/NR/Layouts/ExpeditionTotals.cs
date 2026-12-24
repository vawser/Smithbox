using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::GameDataMan points to at 0x1B0. It has no vtable, so the game doesn't tell its name. Totals and best values of many expeditions.</summary>
[GameClass("CS::GameDataMan+1B0", Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct ExpeditionTotals
{
    /// <summary>Enemies defeated in all expeditions.</summary>
    [FieldOffset(0x0)]
    [Source("2034F0 adds ResultGameData EnemiesDefeated")]
    public int EnemiesDefeated;

    /// <summary>Bosses defeated in all expeditions.</summary>
    [FieldOffset(0x4)]
    [Source("2034F0 adds ResultGameData TeamBossesDefeated")]
    public int BossesDefeated;

    /// <summary>Items picked up in all expeditions.</summary>
    [FieldOffset(0x8)]
    [Source("2034F0 adds ResultGameData ItemsFound")]
    public int ItemsFound;

    /// <summary>Most enemies defeated in one expedition.</summary>
    [FieldOffset(0x10)]
    [Source("2034F0 keeps the higher value")]
    public int MostEnemiesDefeated;

    /// <summary>Most bosses defeated in one expedition.</summary>
    [FieldOffset(0x14)]
    [Source("2034F0 keeps the higher value")]
    public int MostBossesDefeated;

    /// <summary>Most items picked up in one expedition.</summary>
    [FieldOffset(0x18)]
    [Source("2034F0 keeps the higher value")]
    public int MostItemsFound;

    /// <summary>Expeditions played with one of five special map states.</summary>
    [FieldOffset(0x20)]
    [Source("inferred: 2034F0 counts up when one of the event flags 9191 to 9195 is on; that these flags are the Shifting Earth events is not shown")]
    public int ShiftingEarthExpeditions;

    /// <summary>Most runes collected in one expedition.</summary>
    [FieldOffset(0x2C)]
    [Source("2034F0 keeps the higher ResultGameData RunesCollected")]
    public int MostRunesCollected;

    /// <summary>Most runes spent in one expedition.</summary>
    [FieldOffset(0x30)]
    [Source("2034F0 keeps the higher RunesSpent")]
    public int MostRunesSpent;

    /// <summary>How often a player who was down was revived, over all expeditions.</summary>
    [FieldOffset(0x34)]
    [Source("2034F0 adds ResultGameData ReviveCount")]
    public int TimesRevived;

    /// <summary>Most revives of players who were down in one expedition.</summary>
    [FieldOffset(0x38)]
    [Source("2034F0 keeps the higher value")]
    public int MostTimesRevived;

    /// <summary>Lasting buffs and equipment effects held at the end of each expedition, added up.</summary>
    [FieldOffset(0x3C)]
    [Source("inferred: 2034F0 adds the sizes of two lists: 824DD0 collects the running effects that belong to a PermanentBuffParam row, 824730 the effects of the equipped weapons and talismans")]
    public int PassiveBuffs;

    /// <summary>Most lasting buffs and equipment effects held at the end of one expedition.</summary>
    [FieldOffset(0x40)]
    [Source("inferred: 2034F0 keeps the higher value of the same count")]
    public int MostPassiveBuffs;

    /// <summary>Weapons obtained in all expeditions.</summary>
    [FieldOffset(0x44)]
    [Source("2034F0 adds WeaponsObtained of the expedition")]
    public int WeaponsObtained;

    /// <summary>Most runes lost in one expedition.</summary>
    [FieldOffset(0x48)]
    [Source("2034F0 keeps the higher RunesLost")]
    public int MostRunesLost;

    /// <summary>Runes spent in all expeditions.</summary>
    [FieldOffset(0x58)]
    [Source("2034F0 adds RunesSpent, at most 9999999999")]
    public long RunesSpent;

    /// <summary>Runes collected in all expeditions.</summary>
    [FieldOffset(0x60)]
    [Source("2034F0 adds ResultGameData RunesCollected")]
    public long RunesCollected;

    /// <summary>Murk earned in all expeditions.</summary>
    [FieldOffset(0x68)]
    [Source("2034F0 adds the reward block's MurkEarned")]
    public long MurkEarned;

    /// <summary>Sovereign Sigils earned in all expeditions.</summary>
    [FieldOffset(0x70)]
    [Source("2034F0 adds the reward block's Sovereign Sigils")]
    public long SovereignSigilsEarned;
}
