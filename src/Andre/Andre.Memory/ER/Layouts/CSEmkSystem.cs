using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmkSystemImp. Its size isn't known: the struct ends at the last field found. Runs all EMEVD events.</summary>
[GameClass("CS::CSEmkSystemImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSEmkSystem
{
    /// <summary>First of the running events; the rest follow through Next.</summary>
    [FieldOffset(0x0)]
    [Source("588A90 and 5887D0 search it before the waiting list")]
    public nint ActiveEventsHead;

    /// <summary>First of the events that were started but do not run yet; the rest follow through Next.</summary>
    [FieldOffset(0x8)]
    [Source("588E40 inserts new events sorted by ID")]
    public CSEmkEventIns* NewEventsHead;

    [FieldOffset(0x10)]
    [Source("list allocator, 586480")]
    public nint FinishedEventsAllocator;

    /// <summary>Head of the list of records of events that ended.</summary>
    [FieldOffset(0x18)]
    [Source("5845D0 adds the ID, map and arguments of an event that ends, only for some kinds of event ID")]
    public nint FinishedEventsHead;

    [FieldOffset(0x20)]
    [Source("list size beside its head")]
    public long FinishedEventCount;

    /// <summary>The object that runs the EMEVD instructions.</summary>
    [FieldOffset(0x28)]
    [Source("event update 584050 hands each instruction to its function 569040, 583D90 a single one to 569490")]
    public nint InstructionRunner;

    [FieldOffset(0x30)]
    [Source("map allocator")]
    public nint MapEventsAllocator;

    /// <summary>Head of the map from map ID to its EMEVD data.</summary>
    [FieldOffset(0x38)]
    [Source("589370 adds the EMEVD file of a loaded map under the map ID and starts the map's constructor events, 589700 takes a map out")]
    public nint MapEventsHead;

    [FieldOffset(0x40)]
    [Source("map size beside its head, raised by 586860")]
    public long MapEventCount;

    /// <summary>How many map constructor events have not finished yet.</summary>
    [FieldOffset(0x48)]
    [Source("the destructor of CSPostConstructorEventIns lowers it")]
    public int ConstructorEventCount;

    [FieldOffset(0x50)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;

    [FieldOffset(0x80)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask_80;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 58B6B0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Event that waits until an instruction sent by another player arrives.</summary>
    [FieldOffset(0xE0)]
    [Source("588A20 stores the event of a synchronised instruction that waits for the network, 573960 calls it; 589040 clears it")]
    public int WaitingEventId;

    /// <summary>Slot number of the waiting event.</summary>
    [FieldOffset(0xE4)]
    [Source("588A20 copies it together with WaitingEventId, in the order of CSEventIns")]
    public short WaitingSlotNumber;

    /// <summary>Event ID plus slot number of the waiting event.</summary>
    [FieldOffset(0xE8)]
    [Source("588A20 stores it, 58A4B0 compares it with the event of a received message")]
    public int WaitingEventFlagId;

    /// <summary>Copy of the arguments of the waiting instruction, null while nothing waits.</summary>
    [FieldOffset(0xF0)]
    [Source("588A20 copies the arguments of the instruction here, 589040 frees them")]
    public nint WaitingArguments;

    /// <summary>Size of WaitingArguments in bytes.</summary>
    [FieldOffset(0xF8)]
    [Source("588A20 allocates and copies that many bytes")]
    public int WaitingArgumentSize;

    /// <summary>Number of the waiting instruction within its bank.</summary>
    [FieldOffset(0xFC)]
    [Source("573960 passes the instruction number, 58A4B0 has the event run it when the message has arrived")]
    public int WaitingInstruction;

    [FieldOffset(0x100)]
    [Source("list allocator, 58A4B0")]
    public nint ReceivedSyncsAllocator;

    /// <summary>Head of the list of event progress received from other players.</summary>
    [FieldOffset(0x108)]
    [Source("58A4B0 adds each event record that the network function C9DF80 returns and works through them one by one; 588930 drops those of an event that ends")]
    public nint ReceivedSyncsHead;

    [FieldOffset(0x110)]
    [Source("list size beside its head")]
    public long ReceivedSyncCount;

    /// <summary>Conditions write down their description for debugging.</summary>
    [FieldOffset(0x118)]
    [Source("582E80 asks a new condition of an event for its text only when it is set")]
    public bool NamesConditions;

    /// <summary>The event that is updating right now, null outside of that.</summary>
    [FieldOffset(0x120)]
    [Source("event update 584050 sets it at its start and clears it at its end")]
    public CSEmkEventIns* ExecutingEvent;
}
