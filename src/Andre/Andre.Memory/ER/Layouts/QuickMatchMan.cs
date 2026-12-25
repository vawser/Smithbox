using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSNetManImp points to at 0xB0. It has no vtable, so the game doesn't tell its name. Colosseum matches: matching, the match rules and the player's rank</summary>
[GameClass("CS::CSNetManImp+B0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD1)]
public unsafe struct QuickMatchMan
{
    [FieldOffset(0x0)]
    [Source("created by the constructor A4D740, A4DC20 starts the match with it")]
    public CSQuickMatchingCtrl* MatchingCtrl;

    /// <summary>Answers for the rules of the match.</summary>
    [FieldOffset(0x8)]
    [Source("created by the constructor A4D740, A4DC20 and A4E8E0 use it")]
    public CSBattleRoyalContext* BattleContext;

    /// <summary>The next leaving of a session isn't reported to the server, because the joining wasn't either.</summary>
    [FieldOffset(0x48)]
    [Source("A2EC50 sets it when it leaves out the log of joining, A33D10 then leaves out the log of leaving too and clears it")]
    public bool IsLeaveLogSkipped;

    /// <summary>Result of the player's last colosseum match, as sent to the server: outcome, own score and the best score of the opponents.</summary>
    [FieldOffset(0x4C)]
    [Source("A4F680 stores the player's own result here, then sets HasRankingResult")]
    public fixed byte LastRankingResult[16];

    /// <summary>The player's result of the ranked match is worked out. A repeated report to the server sends the same data.</summary>
    [FieldOffset(0x5C)]
    [Source("A4F680 sets it after storing the player's result before it, A45060 clears it for a new match")]
    public bool HasRankingResult;

    /// <summary>Rank in the other colosseum matches.</summary>
    [FieldOffset(0x64)]
    [Source("login reply A3CE00 and ranking result A4F3D0 set it with PlayerGameData ColosseumRank")]
    public int OtherRank;

    /// <summary>Rank in colosseum duels.</summary>
    [FieldOffset(0x68)]
    [Source("A3CE00 and A4F3D0 set it with PlayerGameData ColosseumDuelRank")]
    public int DuelRank;

    /// <summary>Rank in colosseum matches with spirit ashes.</summary>
    [FieldOffset(0x6C)]
    [Source("A3CE00 and A4F3D0 set it with PlayerGameData ColosseumSpiritAshRank")]
    public int SpiritAshRank;

    /// <summary>Ranking points for the other colosseum matches.</summary>
    [FieldOffset(0x70)]
    [Source("A3CE00 and A4F3D0 set it with PlayerGameData ColosseumPoints")]
    public int OtherPoints;

    /// <summary>Ranking points for colosseum duels.</summary>
    [FieldOffset(0x74)]
    [Source("A3CE00 and A4F3D0 set it with PlayerGameData ColosseumDuelPoints")]
    public int DuelPoints;

    /// <summary>Ranking points for colosseum matches with spirit ashes.</summary>
    [FieldOffset(0x78)]
    [Source("A3CE00 and A4F3D0 set it with PlayerGameData ColosseumSpiritAshPoints")]
    public int SpiritAshPoints;

    /// <summary>Type of the next match, 0-9; 10-19 are the same types with a different setting. Types 7-9 and 17-19 need the password.</summary>
    [FieldOffset(0x90)]
    [Source("A4DC20 creates the match by it")]
    public int MatchType;

    /// <summary>Colosseum of the next match: 0 random, 1-3 a fixed one.</summary>
    [FieldOffset(0x94)]
    [Source("A4DC20 picks the play region by it")]
    public int MapChoice;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x98)]
    public byte Unk_98;

    [FieldOffset(0xA0)]
    [Source("first member of the string A4D9D0 frees")]
    public nint PasswordAllocator;

    /// <summary>Text of the match password up to 7 characters, otherwise a pointer to it.</summary>
    [FieldOffset(0xA8)]
    [Source("A4D9D0 empties it, A4DC20 passes it on when PasswordLength isn't 0")]
    public nint Password;

    /// <summary>Characters in the match password.</summary>
    [FieldOffset(0xB8)]
    [Source("A4D9D0 and A4DC20 use the string only when this isn't 0")]
    public long PasswordLength;

    /// <summary>Above 7 the text is behind a pointer.</summary>
    [FieldOffset(0xC0)]
    [Source("string code compares it with 8 to find the text")]
    public long PasswordCapacity;

    /// <summary>Plays the match type with its second setting.</summary>
    [FieldOffset(0xD0)]
    [Source("A4DC20 turns the match types 0 to 9 into 10 to 19 when it is set (A3DC80)")]
    public bool IsSecondSettingWanted;
}
