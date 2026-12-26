using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetRankingDb. Online rankings; a leftover</summary>
[GameClass("NS_SPRJ::FrpgNetRankingDb", Vtable = 0x29B5568, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct FrpgNetRankingDb
{
    [FieldOffset(0x0)]
    public FrpgNetDb Base;

    [FieldOffset(0x20)]
    [Source("first member of the list at 28, constructor 7822D0")]
    public nint RankingsAllocator;

    /// <summary>List of the ranking entries known here.</summary>
    [FieldOffset(0x28)]
    [Source("update 782850 drops expired entries")]
    public nint RankingsHead;

    [FieldOffset(0x30)]
    [Source("update 782850 lowers it")]
    public long RankingCount;

    /// <summary>Not named yet. Seen: set to the result of 7818C0; passed as rcx to 781900; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x38)]
    public FrpgNetRankingDb_38* Unk_38;

    /// <summary>Ranking boards.</summary>
    [FieldOffset(0x40)]
    [Source("constructor 7822D0 creates it, update 782850 runs it")]
    public RankingBoardMan* RankingBoardMan;

    /// <summary>Rankings for revenge kills.</summary>
    [FieldOffset(0x48)]
    [Source("constructor 7822D0 creates it, update 782850 runs it")]
    public RevengeRankingMan* RevengeRankingMan;
}
