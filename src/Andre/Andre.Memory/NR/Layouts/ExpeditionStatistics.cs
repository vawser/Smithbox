using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::GameDataMan points to at 0x168. It has no vtable, so the game doesn't tell its name. Statistics of the character, updated at the end of every expedition and saved. Shown in the archive.</summary>
[GameClass("CS::GameDataMan+168", Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct ExpeditionStatistics
{
    /// <summary>Time spent in expeditions, in milliseconds.</summary>
    [FieldOffset(0x0)]
    [Source("2034F0 adds the ResultGameData play time, at most 999:59:59")]
    public uint TotalPlayTime;

    /// <summary>Number of expeditions played.</summary>
    [FieldOffset(0x4)]
    [Source("2034F0 counts up every time")]
    public int ExpeditionsPlayed;

    /// <summary>Number of expeditions won.</summary>
    [FieldOffset(0x8)]
    [Source("2034F0 counts up when ResultGameData IsWon is set")]
    public int ExpeditionsWon;

    /// <summary>Expeditions won in a row.</summary>
    [FieldOffset(0xC)]
    [Source("2034F0 counts wins up and sets 0 on a loss, outside Deep of Night")]
    public int WinStreak;

    /// <summary>Most expeditions won in a row.</summary>
    [FieldOffset(0x10)]
    [Source("2034F0 keeps the highest WinStreak; 1FE0E0")]
    public int BestWinStreak;

    /// <summary>Deep of Night expeditions won in a row.</summary>
    [FieldOffset(0x14)]
    [Source("2034F0, used when the play mode is 2")]
    public int DeepNightWinStreak;

    /// <summary>Most Deep of Night expeditions won in a row.</summary>
    [FieldOffset(0x18)]
    [Source("2034F0 keeps the highest DeepNightWinStreak")]
    public int BestDeepNightWinStreak;

    /// <summary>How often an event has finished an expedition for the player.</summary>
    [FieldOffset(0x1C)]
    [Source("EMEVD 2003[103] Finalize Expedition (58CBA0) raises it through 1FC230, at most 999999")]
    public int FinalizedExpeditions;

    /// <summary>Highest depth reached in Deep of Night.</summary>
    [FieldOffset(0x20)]
    [Source("inferred: 6AB0A0 turns the matching rating into it, kept when higher")]
    public int HighestDepth;

    /// <summary>Highest Deep of Night rating.</summary>
    [FieldOffset(0x24)]
    [Source("inferred: value of B66DB0, kept when higher")]
    public int HighestDepthRating;

    /// <summary>Runes spent in the current expedition.</summary>
    [FieldOffset(0x28)]
    [Source("1FC0C0 adds price times amount from the shop and level dialogs (A40350, A7CAD0, A7CED0)")]
    public int RunesSpent;

    /// <summary>Weapons obtained in the current expedition.</summary>
    [FieldOffset(0x2C)]
    [Source("1F0160 adds 1 through 1FC030 for each weapon added in an expedition")]
    public int WeaponsObtained;

    /// <summary>Runes lost to deaths in the current expedition.</summary>
    [FieldOffset(0x30)]
    [Source("729200 adds the runes lost by a death through 1FC060")]
    public int RunesLost;

    /// <summary>Marked enemies defeated.</summary>
    [FieldOffset(0x38)]
    [Source("1FC090 raises it from ChrIns _Dead (3DD3D0) when a marked enemy dies, and 526300")]
    public int FlaggedEnemiesDefeated;

    /// <summary>Totals of all expeditions outside Deep of Night.</summary>
    [FieldOffset(0x48)]
    [Source("2034F0 updates it when the play mode is not 2")]
    public ExpeditionTotals Normal;

    /// <summary>Totals of the Deep of Night expeditions.</summary>
    [FieldOffset(0xE8)]
    [Source("2034F0 updates it when the play mode is 2")]
    public ExpeditionTotals DeepNight;
}
