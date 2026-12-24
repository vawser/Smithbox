using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEmkSystemImp. Its size isn't known: the struct ends at the last field found. Runs all EMEVD events.</summary>
[GameClass("CS::CSEmkSystemImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB08)]
public unsafe struct CSEmkSystem
{
    /// <summary>First of the running events; the rest follow through Next.</summary>
    [FieldOffset(0x0)]
    [Source("same use as in ER, function 5AE4B0")]
    public nint ActiveEventsHead;

    /// <summary>First of the events that were started but do not run yet; the rest follow through Next.</summary>
    [FieldOffset(0x8)]
    [Source("5B0650 inserts new events in the order of their ID")]
    public CSEmkEventIns* NewEventsHead;

    [FieldOffset(0x10)]
    [Source("list allocator")]
    public nint FinishedEventsAllocator;

    /// <summary>Head of the list of records of events that ended.</summary>
    [FieldOffset(0x18)]
    [Source("5AB3B0 adds the ID, map and arguments of an event that ends, only for some kinds of event ID")]
    public nint FinishedEventsHead;

    [FieldOffset(0x20)]
    [Source("list size beside its head")]
    public long FinishedEventCount;

    /// <summary>The object that runs the EMEVD instructions.</summary>
    [FieldOffset(0x28)]
    [Source("5AB010 hands each instruction to its function 587470")]
    public nint InstructionRunner;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>How many map constructor events have not finished yet.</summary>
    [FieldOffset(0x48)]
    [Source("the destructor of CSPostConstructorEventIns lowers it")]
    public int ConstructorEventCount;

    [FieldOffset(0x50)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;

    [FieldOffset(0x80)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask_80;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Steps of synced events that wait to be sent to the other players.</summary>
    [FieldOffset(0xAA8)]
    [Source("5AC0A0 adds the ID, slot, map and instruction of an event whose wait ended, at most 100; 5B2490 sends them as packet 0x31 and empties the list")]
    public long ProgressToSendCount;

    [FieldOffset(0xAB0)]
    public byte Unk_AB0;

    /// <summary>The event that is updating right now, null outside of that.</summary>
    [FieldOffset(0xAB8)]
    [Source("event update 5AB010 sets it at 5AB132 and clears it at 5AB39A")]
    public CSEmkEventIns* ExecutingEvent;

    /// <summary>How many times events restarted.</summary>
    [FieldOffset(0xAC0)]
    [Source("5AB3B0 adds 1 each time an event restarts")]
    public int RestartCount;

    [FieldOffset(0xAD8)]
    public ulong Unk_AD8;

    [FieldOffset(0xAE0)]
    public ulong Unk_AE0;

    [FieldOffset(0xAF0)]
    [Source("list allocator")]
    public nint DebugInfosAllocator;

    /// <summary>Head of the list of debug records of the events.</summary>
    [FieldOffset(0xAF8)]
    [Source("5AEC10 adds a record of 0x50 bytes for a new event when a debug setting is on")]
    public nint DebugInfosHead;

    [FieldOffset(0xB00)]
    [Source("list size beside its head")]
    public long DebugInfoCount;
}
