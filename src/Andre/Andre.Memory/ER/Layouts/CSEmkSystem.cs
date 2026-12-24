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
    public ulong Unk_10;

    /// <summary>Head of the list of records of events that ended.</summary>
    [FieldOffset(0x18)]
    [Source("5845D0 adds the ID, map and arguments of an event that ends, only for some kinds of event ID")]
    public nint FinishedEventsHead;

    [FieldOffset(0x20)]
    [Source("list size beside its head")]
    public long FinishedEventCount;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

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

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x118)]
    public byte Unk_118;

    /// <summary>The event that is updating right now, null outside of that.</summary>
    [FieldOffset(0x120)]
    [Source("event update 584050 sets it at its start and clears it at its end")]
    public CSEmkEventIns* ExecutingEvent;
}
