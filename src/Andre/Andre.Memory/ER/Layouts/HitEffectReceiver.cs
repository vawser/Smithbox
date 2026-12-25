using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E610. It has no vtable, so the game doesn't tell its name. Limits how many hit effects from another player are played</summary>
[GameClass("CS::WorldChrManImp+1E610")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct HitEffectReceiver
{
    /// <summary>Memory source of Senders</summary>
    [FieldOffset(0x0)]
    [Source("constructor C99850 stores it before the map head")]
    public nint SendersAllocator;

    /// <summary>Head node of the map from player to the number of hit effects received</summary>
    [FieldOffset(0x8)]
    [Source("C9B220 finds the sender's entry and drops messages above 30; CA4640 removes entries after 30 frames")]
    public nint Senders;

    /// <summary>Number of entries in Senders</summary>
    [FieldOffset(0x10)]
    [Source("size beside the map head")]
    public long SenderCount;
}
