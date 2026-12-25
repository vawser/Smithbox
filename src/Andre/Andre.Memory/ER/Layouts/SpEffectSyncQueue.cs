using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E5F0. It has no vtable, so the game doesn't tell its name. SpEffects waiting to be sent to the other players</summary>
[GameClass("CS::WorldChrManImp+1E5F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1018)]
public unsafe struct SpEffectSyncQueue
{
    /// <summary>Not named yet. Seen: set to a pointer to CS::CSEzTask+0 (on FD4::FD4EzUpdateTask&lt;CS::CSEzTask,CS::WorldChrManImp&gt;); set to a pointer to CS::CSEzTask+0 (on CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;); compared with argument rdx.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Number of waiting entries, 256 at most</summary>
    [FieldOffset(0x1008)]
    [Source("function CA0BD0 drops the oldest entry when it reaches 256")]
    public long EntryCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x1010)]
    public nint DLNonCopyable;
}
