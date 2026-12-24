using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgNetRankingDb</summary>
[GameClass("NS_SPRJ::FrpgNetRankingDb", Vtable = 0x27AD4F8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct FrpgNetRankingDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x38)]
    public nint Unk_38;

    /// <summary>Points to a NS_SPRJ::RankingBoardMan</summary>
    [FieldOffset(0x40)]
    public nint RankingBoardMan;

    /// <summary>Points to a NS_SPRJ::RevengeRankingMan</summary>
    [FieldOffset(0x48)]
    public nint RevengeRankingMan;
}
