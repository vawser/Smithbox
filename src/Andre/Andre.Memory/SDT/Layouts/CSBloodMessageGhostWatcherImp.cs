using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSBloodMessageGhostWatcherImp. Watches the ghosts that write messages</summary>
[GameClass("NS_SPRJ::CSBloodMessageGhostWatcherImp", Vtable = 0x2B32578, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSBloodMessageGhostWatcherImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Linked list of the times left, reported since the last frame.</summary>
    [FieldOffset(0x10)]
    [Source("E8B590 of the message creater adds the time left of each ghost with E8DF20 each frame, E8E100 empties it")]
    public nint ReportedTimes;

    /// <summary>Number of entries in ReportedTimes.</summary>
    [FieldOffset(0x18)]
    [Source("E8DF20 raises it, E8E100 sets 0")]
    public long ReportedTimeCount;

    /// <summary>Seconds until the ghost that writes a message is recorded, from 10, 30 or 60 down; 0 while none writes.</summary>
    [FieldOffset(0x28)]
    [Source("E8E100 takes the last reported time, at least 0, or 0 without any; the time comes from +260 of the step task, which E8D900 counts down while the ghost is recorded; 95FF00 answers no while it is not 0")]
    public float RemainingTime;

    [FieldOffset(0x30)]
    public SprjEzUpdateTask_SprjEzRabbitTask_CSBloodMessageGhostWatcherImp EzUpdateTask_SprjEzRabbitTask_CSBloodMessageGhostWatcherImp;
}
