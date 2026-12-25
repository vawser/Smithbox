using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventIns. Its size isn't known: the struct ends at the last field found. One running event: base of EMEVD events.</summary>
[GameClass("CS::CSEventIns", Vtable = 0x2C24F10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSEventIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Memory for the instruction that runs now.</summary>
    [FieldOffset(0x10)]
    [Source("5AD040 hands this out when an instruction needs little memory, as in ER")]
    public fixed byte SmallWork[16];

    /// <summary>Memory the running instruction works with, null when it needs none.</summary>
    [FieldOffset(0x20)]
    [Source("5AD040 sets it to SmallWork or to memory it allocates, only one at a time")]
    public nint Work;

    /// <summary>Next event in the list of CSEmkSystem.</summary>
    [FieldOffset(0x28)]
    [Source("CSEmkSystemImp walks it, ends with null")]
    public CSEventIns* Next;

    [FieldOffset(0x30)]
    [Source("text eventId[%u] slotNo[%d] eventFlagId[%u]")]
    public int EventId;

    /// <summary>Slot number that InitializeEvent was given.</summary>
    [FieldOffset(0x34)]
    [Source("5AB3B0 copies it together with EventId into the record of the finished event")]
    public short SlotNumber;

    /// <summary>Event ID plus slot number; the flag that is set when the event ends.</summary>
    [FieldOffset(0x38)]
    [Source("same text")]
    public int EventFlagId;

    /// <summary>
    /// Bit 0: IsFinished. The event has ended (5AB3B0 sets it when the event ends for good, not when it restarts)<br/>
    /// Bit 1: IsNetworkSynced. Other players are told when a wait of the event ends, and the event ends its waits when they say so (5AC0A0 sends an ended wait to the other players and 5AC000 takes one from them only when it is set)<br/>
    /// </summary>
    [FieldOffset(0x3C)]
    public byte Flags_3C;
    public readonly bool IsFinished => (Flags_3C >> 0 & 1) != 0;
    public readonly bool IsNetworkSynced => (Flags_3C >> 1 & 1) != 0;

    /// <summary>Newest condition group of the current wait.</summary>
    [FieldOffset(0x40)]
    [Source("5A9E00 finds the group of a new condition here or adds one at the front")]
    public EventConditionGroup* GroupsHead;

    /// <summary>Oldest condition group of the current wait.</summary>
    [FieldOffset(0x48)]
    [Source("5A9E00 sets it to the first group made")]
    public EventConditionGroup* GroupsTail;

    /// <summary>The main condition group; the event waits until it is met.</summary>
    [FieldOffset(0x50)]
    [Source("5A9E00 sets it when a condition has group ID 0, 5A9FE0 tests it")]
    public EventConditionGroup* MainGroup;

    /// <summary>First condition of the current wait, all groups together.</summary>
    [FieldOffset(0x58)]
    [Source("5A9E00 adds each new condition behind the last one, 5AA180 clears it")]
    public CSEmkCondition* ConditionsHead;

    /// <summary>Last condition of the current wait.</summary>
    [FieldOffset(0x60)]
    [Source("5AA180 clears it together with ConditionsHead")]
    public CSEmkCondition* ConditionsTail;

    /// <summary>Index of the instruction the event waits at.</summary>
    [FieldOffset(0x68)]
    [Source("5AC0A0 sends it when a wait ended, 5AC000 compares a received instruction with it")]
    public int WaitInstruction;

    /// <summary>Instruction whose wait has ended for another player.</summary>
    [FieldOffset(0x6C)]
    [Source("5AC000 stores the instruction another player sent, 5AA180 sets -1 for none")]
    public int SyncedInstruction;

    /// <summary>One bit for each condition of the current wait that is met.</summary>
    [FieldOffset(0x70)]
    [Source("5AA050 collects bit n for the condition n of the list from ConditionsHead when it is met, 110F373 compares and stores it; -1 before the first check")]
    public int MetConditions;

    /// <summary>Entity ID that stands in for 10000 in the instructions of this event, 20000 unless a condition named another player.</summary>
    [FieldOffset(0x78)]
    [Source("EMEVD instructions that name 10000 use it instead (5DF3E0)")]
    public int DefaultEntityId;

    /// <summary>Map the event belongs to, -1 for events of the common script.</summary>
    [FieldOffset(0x7C)]
    [Source("same use as in ER, function 599040")]
    public int MapId;

    /// <summary>Condition groups that were met at the last wait.</summary>
    [FieldOffset(0x84)]
    [Source("5ABF50 sets the bit of a group that was met when the wait ended, 5ABD40 reads it; ID n uses bit n-1, ID -n bit 15+n")]
    public int CompiledGroups;
}
