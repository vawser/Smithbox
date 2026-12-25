using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventIns. One running event: base of EMEVD events.</summary>
[GameClass("CS::CSEventIns", Vtable = 0x387D2A0, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSEventIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Memory for the instruction that runs now.</summary>
    [FieldOffset(0x10)]
    [Source("A9B880 (its message says event work) hands this out when an instruction needs 16 bytes or less")]
    public fixed byte SmallWork[16];

    /// <summary>Memory the running instruction works with, null when it needs none.</summary>
    [FieldOffset(0x20)]
    [Source("A9B880 sets it to SmallWork or to memory it allocates, A9BB70 frees it when the wait ends")]
    public nint Work;

    [FieldOffset(0x28)]
    [Source("A978D0 prints it as a number, A9DE68 finds an event by it and EventFlagId")]
    public int EventId;

    /// <summary>Event ID plus slot number; the flag that is set when the event ends.</summary>
    [FieldOffset(0x30)]
    [Source("A9AAB0 and A9DE68 use it beside EventId")]
    public int EventFlagId;

    /// <summary>Bit 0: IsFinished. The event has ended (A97FA0 sets it when the event ends for good, not when it restarts)</summary>
    [FieldOffset(0x34)]
    public byte Flags_34;
    public readonly bool IsFinished => (Flags_34 >> 0 & 1) != 0;

    /// <summary>Newest condition group of the current wait.</summary>
    [FieldOffset(0x38)]
    [Source("A96E20 finds the group of a new condition here or adds one at the front")]
    public nint GroupsHead;

    /// <summary>Oldest condition group of the current wait.</summary>
    [FieldOffset(0x40)]
    [Source("A96E20 sets it to the first group made, A96D30 walks from it")]
    public nint GroupsTail;

    /// <summary>The main condition group; the event waits until it is met.</summary>
    [FieldOffset(0x48)]
    [Source("A96970 sets it when a condition has group ID 0, A96AE0 tests it")]
    public nint MainGroup;

    /// <summary>First condition of the current wait, all groups together.</summary>
    [FieldOffset(0x50)]
    [Source("A96970 adds each new condition behind the last one, linked through NextInEvent")]
    public CSEmkCondition* ConditionsHead;

    /// <summary>Last condition of the current wait.</summary>
    [FieldOffset(0x58)]
    [Source("A96970")]
    public CSEmkCondition* ConditionsTail;

    /// <summary>Index of the instruction the event waits at.</summary>
    [FieldOffset(0x60)]
    [Source("A97AF0 copies InstructionIndex here after each instruction, A9A280 compares it with the instruction of a network message")]
    public int WaitInstruction;

    /// <summary>Instruction whose wait has ended for another player.</summary>
    [FieldOffset(0x64)]
    [Source("A9A280 stores the instruction another player sent, A97FA0 clears it")]
    public int SyncedInstruction;

    /// <summary>Entity ID that stands in for the player in the instructions of this event, 20000 unless a condition named another player.</summary>
    [FieldOffset(0x78)]
    [Source("A97FA0 sets 20000; A9A280 sets 10001 plus a player's number from a network message")]
    public int DefaultEntityId;

    /// <summary>Map the event belongs to, -1 for events of the common script.</summary>
    [FieldOffset(0x88)]
    [Source("1731FA0 names the event script by it, common for -1; A9A970 compares it with a map ID")]
    public int MapId;

    /// <summary>Condition groups that were met at the last wait.</summary>
    [FieldOffset(0x9C)]
    [Source("A9A1F0 sets the bit of a group that was met when the wait ended, A9A040 reads it for the instructions on compiled condition groups; ID n uses bit n-1, ID -n bit 15+n")]
    public int CompiledGroups;

    /// <summary>Condition groups that were put into another group.</summary>
    [FieldOffset(0xA0)]
    [Source("A9A230 sets the bit of a group, same order as CompiledGroups; A99C80 clears it")]
    public int UsedGroups;

    /// <summary>Next event in the list of CSEmkSystem.</summary>
    [FieldOffset(0xA8)]
    [Source("A9CE20 walks CSEmkSystem.NewEventsHead through it and adds a new event at the end, A9DE68 searches the same way")]
    public CSEventIns* Next;
}
