using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSSessionManagerImp points to at 0x168. It has no vtable, so the game doesn't tell its name. Numbers of players by user ID</summary>
[GameClass("CS::CSSessionManagerImp+168")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct PlayerNumberTable
{
    /// <summary>Pairs of user ID and number in the table, 3 at most.</summary>
    [FieldOffset(0x38)]
    [Source("4D3390 adds a pair only while it is below 3, 4D3330 goes through that many pairs of 16 bytes")]
    public long PlayerCount;
}
