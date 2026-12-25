using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventIns. One running event: base of EMEVD events.</summary>
[GameClass("CS::CSEventIns", Vtable = 0x2A62F70, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEventIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Memory for the instruction that runs now.</summary>
    [FieldOffset(0x10)]
    [Source("585FB0 (its message says event work) hands this out when an instruction needs 16 bytes or less")]
    public fixed byte SmallWork[16];

    /// <summary>Memory the running instruction works with, null when it needs none.</summary>
    [FieldOffset(0x20)]
    [Source("585FB0 sets it to SmallWork or to memory it allocates, only one at a time")]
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
    [Source("same text")]
    public short SlotNumber;

    /// <summary>Event ID plus slot number; the flag that is set when the event ends.</summary>
    [FieldOffset(0x38)]
    [Source("same text")]
    public int EventFlagId;

    /// <summary>
    /// Bit 0: IsFinished. The event has ended (5843C0 sets it when the event ends for good, not when it restarts)<br/>
    /// Bit 1: IsNetworkSynced. Other players are told when a wait of the event ends, and the event ends its waits when they say so (EMEVD 2000[02] Set Network Sync State writes it, 585050 sends an ended wait to the other players only when it is set; set by the constructor 584970)<br/>
    /// </summary>
    [FieldOffset(0x3C)]
    public byte Flags_3C;
    public readonly bool IsFinished => (Flags_3C >> 0 & 1) != 0;
    public readonly bool IsNetworkSynced => (Flags_3C >> 1 & 1) != 0;

    /// <summary>Newest condition group of the current wait.</summary>
    [FieldOffset(0x40)]
    [Source("583640 finds the group of a new condition here or adds one at the front")]
    public EventConditionGroup* GroupsHead;

    /// <summary>Oldest condition group of the current wait.</summary>
    [FieldOffset(0x48)]
    [Source("583640 sets it to the first group made, 583550 walks from it through Previous")]
    public EventConditionGroup* GroupsTail;

    /// <summary>The main condition group; the event waits until it is met.</summary>
    [FieldOffset(0x50)]
    [Source("583210 sets it when a condition has group ID 0, 583320 tests it")]
    public EventConditionGroup* MainGroup;

    /// <summary>First condition of the current wait, all groups together.</summary>
    [FieldOffset(0x58)]
    [Source("583210 adds each new condition behind the last one, linked through NextInEvent")]
    public CSEmkCondition* ConditionsHead;

    /// <summary>Last condition of the current wait.</summary>
    [FieldOffset(0x60)]
    [Source("583210")]
    public CSEmkCondition* ConditionsTail;

    /// <summary>Index of the instruction the event waits at.</summary>
    [FieldOffset(0x68)]
    [Source("584050 copies InstructionIndex here after each instruction, 585050 sends it when a wait ended")]
    public int WaitInstruction;

    /// <summary>Instruction whose wait has ended for another player.</summary>
    [FieldOffset(0x6C)]
    [Source("584FA0 stores the instruction another player sent; 583320 ends the wait when it isn't below WaitInstruction; -1 for none")]
    public int SyncedInstruction;

    /// <summary>One bit for each condition of the current wait that is met.</summary>
    [FieldOffset(0x70)]
    [Source("583390 sets bit n when the condition n of the list from ConditionsHead is met and writes a log line when the bits change; -1 before the first check")]
    public int MetConditions;

    /// <summary>Entity ID that stands in for 10000 in the instructions of this event, 20000 unless a condition named another player.</summary>
    [FieldOffset(0x78)]
    [Source("EMEVD instructions that name 10000 use it instead (5C65A0)")]
    public int DefaultEntityId;

    /// <summary>Map the event belongs to, -1 for events of the common script.</summary>
    [FieldOffset(0x7C)]
    [Source("constructor argument; E665C0 names the event script by it, common for -1; 585270 compares it with a map ID")]
    public int MapId;

    /// <summary>Condition groups that were met at the last wait.</summary>
    [FieldOffset(0x84)]
    [Source("584E70 sets the bit of a group that was met when the wait ended, 584D40 reads it for the instructions on compiled condition groups; ID n uses bit n-1, ID -n bit 15+n")]
    public int CompiledGroups;

    /// <summary>Condition groups that were put into another group.</summary>
    [FieldOffset(0x88)]
    [Source("EMEVD 0[00] IF Condition Group sets the bit of the group it takes through 584EB0, same order as CompiledGroups")]
    public int UsedGroups;

    /// <summary>Not named yet. Seen: passed as rcx to E1D770; tested for 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;
}
