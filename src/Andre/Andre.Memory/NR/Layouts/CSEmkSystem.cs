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
    [Source("map allocator")]
    public nint MapEventsAllocator;

    /// <summary>Head of the map from map ID to its EMEVD data.</summary>
    [FieldOffset(0x38)]
    [Source("same shape and use as in ER; 5B1C20 adds an entry, 5B1920 takes a map out")]
    public nint MapEventsHead;

    [FieldOffset(0x40)]
    [Source("map size beside its head, raised by 5B1C20 and lowered by 5B0F70")]
    public long MapEventCount;

    /// <summary>How many map constructor events have not finished yet.</summary>
    [FieldOffset(0x48)]
    [Source("the destructor of CSPostConstructorEventIns lowers it")]
    public int ConstructorEventCount;

    [FieldOffset(0x50)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;

    [FieldOffset(0x80)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask_80;

    [FieldOffset(0xB0)]
    [Source("vector allocator, 5AD460")]
    public nint ParallelTasksAllocator;

    /// <summary>Tasks that update events at the same time on several threads.</summary>
    [FieldOffset(0xB8)]
    [Source("5AEA70 makes 6 tasks with the function 5B3380, which updates events until their queue is empty; 5AE4B0 frees them")]
    public nint ParallelTasksBegin;

    [FieldOffset(0xC0)]
    [Source("end of the same vector")]
    public nint ParallelTasksEnd;

    [FieldOffset(0xC8)]
    [Source("vector end of storage")]
    public nint ParallelTasksCapacityEnd;

    /// <summary>First member of the queue of events for ParallelTasks.</summary>
    [FieldOffset(0xD0)]
    [Source("5B3380 takes one event after the other out of this queue and runs its update")]
    public nint ParallelEvents;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5B4310.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); address passed as rcx to 1663E0; address passed as rcx to 5B0BD0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); copied to another object.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Event that waits until an instruction sent by another player arrives.</summary>
    [FieldOffset(0x108)]
    [Source("5B02F0 stores the event of a synchronised instruction that waits for the network, 5B09D0 clears it")]
    public int WaitingEventId;

    /// <summary>Slot number of the waiting event.</summary>
    [FieldOffset(0x10C)]
    [Source("5B02F0 copies it together with WaitingEventId, in the order of CSEventIns")]
    public short WaitingSlotNumber;

    /// <summary>Event ID plus slot number of the waiting event.</summary>
    [FieldOffset(0x110)]
    [Source("5B02F0")]
    public int WaitingEventFlagId;

    /// <summary>Copy of the arguments of the waiting instruction, null while nothing waits.</summary>
    [FieldOffset(0x118)]
    [Source("5B02F0 copies the arguments of the instruction here, 5B09D0 frees them")]
    public nint WaitingArguments;

    /// <summary>Size of WaitingArguments in bytes.</summary>
    [FieldOffset(0x120)]
    [Source("5B02F0")]
    public int WaitingArgumentSize;

    /// <summary>Number of the waiting instruction within its bank.</summary>
    [FieldOffset(0x124)]
    [Source("5B02F0 stores it last, as in ER")]
    public int WaitingInstruction;

    [FieldOffset(0x128)]
    [Source("list allocator, 5B0210")]
    public nint ReceivedSyncsAllocator;

    /// <summary>Head of the list of event progress received from other players.</summary>
    [FieldOffset(0x130)]
    [Source("5B0210 drops the records of an event that ends")]
    public nint ReceivedSyncsHead;

    [FieldOffset(0x138)]
    [Source("list size beside its head, 5B0210 lowers it")]
    public long ReceivedSyncCount;

    /// <summary>Steps of synced events that wait to be sent to the other players.</summary>
    [FieldOffset(0xAA8)]
    [Source("5AC0A0 adds the ID, slot, map and instruction of an event whose wait ended, at most 100; 5B2490 sends them as packet 0x31 and empties the list")]
    public long ProgressToSendCount;

    /// <summary>Conditions write down their description for debugging.</summary>
    [FieldOffset(0xAB0)]
    [Source("5A9AE0 asks a new condition of an event for its text only when it is set")]
    public bool NamesConditions;

    /// <summary>The event that is updating right now, null outside of that.</summary>
    [FieldOffset(0xAB8)]
    [Source("event update 5AB010 sets it at 5AB132 and clears it at 5AB39A")]
    public CSEmkEventIns* ExecutingEvent;

    /// <summary>How many times events restarted.</summary>
    [FieldOffset(0xAC0)]
    [Source("5AB3B0 adds 1 each time an event restarts")]
    public int RestartCount;

    /// <summary>How many synchronised waits of events ended.</summary>
    [FieldOffset(0xACC)]
    [Source("5AC0A0 adds 1 for each wait of an event whose end it sends to other players")]
    public int FinishedWaitCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to D357C0.</summary>
    [FieldOffset(0xAD8)]
    public ulong Unk_AD8;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; points to an object: reads its +8 (UInt64).</summary>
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
