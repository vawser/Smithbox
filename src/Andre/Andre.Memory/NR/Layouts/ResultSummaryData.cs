using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ResultSummaryData. Record of one expedition.</summary>
[GameClass("CS::ResultSummaryData", Vtable = 0x2C81AA8, Size = 0x898)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x898)]
public unsafe struct ResultSummaryData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Version of the record.</summary>
    [FieldOffset(0x8)]
    [Source("BE5890 writes 9")]
    public int Version;

    /// <summary>Number of the expedition.</summary>
    [FieldOffset(0xC)]
    [Source("BE5890, from ResultGameData NextRunId")]
    public int RunId;

    /// <summary>When the expedition started.</summary>
    [FieldOffset(0x10)]
    [Source("BE5890 stores the system time (2167950)")]
    public long StartTime;

    /// <summary>Length of the expedition in milliseconds.</summary>
    [FieldOffset(0x18)]
    [Source("BE4C50 adds 1000 times the frame time")]
    public uint PlayTime;

    /// <summary>In-game hour of the last update.</summary>
    [FieldOffset(0x31)]
    [Source("BE5DC0 copies the hour of CurrentTime")]
    public byte EndHour;

    /// <summary>In-game minute of the last update.</summary>
    [FieldOffset(0x32)]
    [Source("BE5DC0 copies the minute of CurrentTime")]
    public byte EndMinute;

    /// <summary>In-game second of the last update.</summary>
    [FieldOffset(0x33)]
    [Source("BE5DC0 copies the second of CurrentTime")]
    public byte EndSecond;

    /// <summary>True when the Nightlord was defeated.</summary>
    [FieldOffset(0x34)]
    [Source("210C20 stores its argument at the end of the expedition, 213380 stores 0; 2034F0 counts a win when set")]
    public bool IsWon;

    /// <summary>Kind of expedition, with the values of GameDataMan PlayMode.</summary>
    [FieldOffset(0x35)]
    [Source("BE5890; 2034F0 compares it with 2")]
    public byte PlayMode;

    /// <summary>Nightlord of the expedition, as a NightBossMenuParam row.</summary>
    [FieldOffset(0x36)]
    [Source("BE5890")]
    public byte TargetBoss;

    /// <summary>Bit 0: IsEverdarkSovereign. The Everdark Sovereign version was fought (BE5890 clears and sets the bit from GameDataMan IsEverdarkSovereign)</summary>
    [FieldOffset(0x37)]
    public byte Flags_37;
    public readonly bool IsEverdarkSovereign => (Flags_37 >> 0 & 1) != 0;

    /// <summary>Enemies defeated by the player.</summary>
    [FieldOffset(0x38)]
    [Source("2125D0 adds 1 from ChrIns _Dead (3DD3D0)")]
    public int EnemiesDefeated;

    /// <summary>Bosses defeated by the team.</summary>
    [FieldOffset(0x3C)]
    [Source("EcTestTeamKillBossNum (5A9310) compares it")]
    public int TeamBossesDefeated;

    /// <summary>Items picked up by the player.</summary>
    [FieldOffset(0x40)]
    [Source("212610 adds 1 when an enemy drop or a treasure is picked up (571DD0, 571FB0)")]
    public int ItemsFound;

    /// <summary>How often a player who was down was revived.</summary>
    [FieldOffset(0x48)]
    [Source("66F3B0 adds 1 through 212630 when a player goes from being down to being revived")]
    public int ReviveCount;

    /// <summary>Deep of Night depth at the start; the three bytes after it hold the rating.</summary>
    [FieldOffset(0x4C)]
    [Source("211350 stores the depth in Deep of Night, 255 when unknown")]
    public byte StartDepth;

    /// <summary>Record of the first player.</summary>
    [FieldOffset(0x60)]
    [Source("BE4A00 constructs 3 entries of 250h bytes; 214200 fills the equipment")]
    public ResultPlayerRecord Player1;

    /// <summary>Record of the second player.</summary>
    [FieldOffset(0x2B0)]
    [Source("BE4A00")]
    public ResultPlayerRecord Player2;

    /// <summary>Record of the third player.</summary>
    [FieldOffset(0x500)]
    [Source("BE4A00")]
    public ResultPlayerRecord Player3;

    /// <summary>Deep of Night depth of the player's own matching rate when the expedition began; the three bytes after it hold the rate.</summary>
    [FieldOffset(0x750)]
    [Source("211350 stores the depth (6AB0A0) made from PlayerGameData ChaosMatchRate (B66DB0) when the record starts; nothing writes it at the end")]
    public byte MatchingDepth;
}
