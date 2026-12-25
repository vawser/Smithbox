using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSessionManagerImp points to at 0x168. It has no vtable, so the game doesn't tell its name. Numbers of players by user ID</summary>
[GameClass("CS::CSSessionManagerImp+168")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct PlayerNumberTable
{
    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt32); returned by 4C8A80.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
