using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ResultSummaryData points to at 0x60. It has no vtable, so the game doesn't tell its name. What one player did in an expedition, and the equipment at its end.</summary>
[GameClass("CS::ResultSummaryData+60", Size = 0x250)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct ResultPlayerRecord
{
    /// <summary>ID of the player, -1 for an empty record.</summary>
    [FieldOffset(0x0)]
    [Source("BE61F0 stores it from PlayerGameData, -1 without one")]
    public int PlayerId;

    /// <summary>Name of the player, up to 16 letters and an end mark.</summary>
    [FieldOffset(0x4)]
    [Source("BE61F0 copies 17 letters")]
    public fixed ushort Name[17];

    /// <summary>Nightfarer the player used.</summary>
    [FieldOffset(0x26)]
    [Source("BE61F0 copies PlayerGameData HeroId")]
    public byte HeroId;

    /// <summary>Highest level reached.</summary>
    [FieldOffset(0x28)]
    [Source("BE61F0 starts it from PlayerGameData MaxLevel, or Level; BE6030 updates it")]
    public int MaxLevel;

    /// <summary>Crimson flask charges.</summary>
    [FieldOffset(0x2C)]
    [Source("BE61F0 copies it from PlayerGameData MaxHpFlasks")]
    public byte MaxHpFlasks;

    /// <summary>Runes collected by the player.</summary>
    [FieldOffset(0x30)]
    [Source("2098C0 adds every rune gain through 212580")]
    public int RunesCollected;

    /// <summary>Weapons picked up.</summary>
    [FieldOffset(0x3C)]
    [Source("2124B0 adds items of kind 0")]
    public int WeaponsFound;

    /// <summary>Talismans picked up.</summary>
    [FieldOffset(0x40)]
    [Source("2124B0 adds items of kind 2")]
    public int TalismansFound;

    /// <summary>Goods picked up.</summary>
    [FieldOffset(0x44)]
    [Source("2124B0 adds items of kind 4")]
    public int GoodsFound;

    /// <summary>Item IDs of the 5 talisman slots, then of the relic slots.</summary>
    [FieldOffset(0x228)]
    [Source("BE5E30 stores slots 21 and up")]
    public fixed int TalismanRelicIds[10];
}
