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

    [FieldOffset(0x48)]
    public byte Unk_48;

    [FieldOffset(0x4C)]
    public ulong Unk_4C;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x58)]
    public uint Unk_58;

    /// <summary>The player's result of the ranked match is worked out. A repeated report to the server sends the same data.</summary>
    [FieldOffset(0x5C)]
    [Source("A4F680 sets it after storing the player's result before it, A45060 clears it for a new match")]
    public bool HasRankingResult;

    /// <summary>Type of the next match, 0-9; 10-19 are the same types with a different setting. Types 7-9 and 17-19 need the password.</summary>
    [FieldOffset(0x90)]
    [Source("A4DC20 creates the match by it")]
    public int MatchType;

    /// <summary>Colosseum of the next match: 0 random, 1-3 a fixed one.</summary>
    [FieldOffset(0x94)]
    [Source("A4DC20 picks the play region by it")]
    public int MapChoice;

    [FieldOffset(0x98)]
    public byte Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Characters in the match password.</summary>
    [FieldOffset(0xB8)]
    [Source("A4D9D0 and A4DC20 use the string only when this isn't 0")]
    public long PasswordLength;

    /// <summary>Above 7 the text is behind a pointer.</summary>
    [FieldOffset(0xC0)]
    [Source("string code compares it with 8 to find the text")]
    public long PasswordCapacity;

    [FieldOffset(0xD0)]
    public byte Unk_D0;
}
