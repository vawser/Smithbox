using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x17538. It has no vtable, so the game doesn't tell its name. SpEffects waiting to be sent to the other players</summary>
[GameClass("CS::WorldChrManImp+17538")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC58)]
public unsafe struct SpEffectSyncQueue
{
    /// <summary>Not named yet. Seen: set to a pointer to CS::CSEzTask+0 (on CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;); set to a pointer to CS::CSEzTask+0 (on FD4::FD4EzUpdateTask&lt;CS::CSEzTask,CS::WorldChrManImp&gt;); set to the result of 4AB970.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint DLNonCopyable;

    /// <summary>Number of waiting entries, 128 at most</summary>
    [FieldOffset(0x808)]
    [Source("function DDF500 sends the queue with DE2790 when it holds 128 entries")]
    public long EntryCount;

    /// <summary>Number of waiting entries of the second list, 128 at most</summary>
    [FieldOffset(0xC18)]
    [Source("function DE0610 adds an entry and sends the list with DE2A80 when it holds 128; no list is sent at 0")]
    public long SecondEntryCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xC20)]
    public nint DLNonCopyable_C20;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xC50)]
    public nint DLNonCopyable_C50;
}
