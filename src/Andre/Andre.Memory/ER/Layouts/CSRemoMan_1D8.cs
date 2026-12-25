using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSRemoMan points to at 0x1D8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSRemoMan+1D8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E)]
public unsafe struct CSRemoMan_1D8
{
    [FieldOffset(0x0)]
    [Source("list allocator, constructor C99B10")]
    public nint ReadyPlayersAllocator;

    /// <summary>Head of the list of players that reported ready for the end of the cutscene, used by the hosting player.</summary>
    [FieldOffset(0x8)]
    [Source("CA4330 adds a player, once, when the message 7A brings the ID of the current cutscene")]
    public nint ReadyPlayersHead;

    [FieldOffset(0x10)]
    [Source("list size beside its head")]
    public long ReadyPlayerCount;

    /// <summary>The host said the players may go on.</summary>
    [FieldOffset(0x1D)]
    [Source("CA4330 sets it on a client when the host's message 7B comes")]
    public bool IsFinished;
}
