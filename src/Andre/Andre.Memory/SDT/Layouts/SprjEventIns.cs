using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventIns. One running event: base of EMEVD events.</summary>
[GameClass("NS_SPRJ::SprjEventIns", Vtable = 0x296E460, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct SprjEventIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Memory that Work points at.</summary>
    [FieldOffset(0x10)]
    [Source("65F000 clears it and points Work at it")]
    public fixed byte SmallWork[16];

    /// <summary>Results of the last wait: the first int has one bit for each condition group that was met. Group n uses bit n-1, group -n bit 15+n.</summary>
    [FieldOffset(0x20)]
    [Source("65F000 points it at SmallWork; 65F480 sets the bit of a condition group that was met, 65F260 reads it")]
    public nint Work;

    [FieldOffset(0x28)]
    [Source("65F000 stores its argument; text eventId[%u] slotNo[%d] eventFlagId[%u]")]
    public int EventId;

    /// <summary>Slot number that InitializeEvent was given.</summary>
    [FieldOffset(0x2C)]
    [Source("65EE30 builds the ID from event ID and slot number, 65F000 copies it")]
    public short SlotNumber;

    /// <summary>Event ID plus slot number; the flag that is set when the event ends.</summary>
    [FieldOffset(0x30)]
    [Source("65F000; same text")]
    public int EventFlagId;

    /// <summary>Running number of the event.</summary>
    [FieldOffset(0x34)]
    [Source("65F000 takes it from SprjEmkSystemImp.CreatedEventCount")]
    public ushort CreationNumber;

    /// <summary>Newest condition group of the current wait.</summary>
    [FieldOffset(0x38)]
    [Source("65CC70 finds the group of a new condition here or adds one at the front")]
    public SprjEmkConditionGroup* GroupsHead;

    /// <summary>Oldest condition group of the current wait.</summary>
    [FieldOffset(0x40)]
    [Source("65CC70 stores the first group it makes")]
    public SprjEmkConditionGroup* GroupsTail;

    /// <summary>Index of the instruction the event waits at.</summary>
    [FieldOffset(0x48)]
    [Source("65DD20 copies InstructionIndex here after each instruction, 65F5E0 sends it when a wait ended")]
    public int WaitInstruction;

    /// <summary>Instruction whose wait has ended for another player, -1 for none.</summary>
    [FieldOffset(0x4C)]
    [Source("65F4C0 stores the instruction another player sent; 65CB40 ends the wait when it isn't below WaitInstruction")]
    public int SyncedInstruction;

    /// <summary>Entity that stands in for 10000 in the instructions of this event.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 6C1B90; 65F4C0 stores the ID another player sent, 65DD20 and 65E000 set it back")]
    public SprjEntityIdProxy DefaultEntity;

    /// <summary>Map the event belongs to, -1 for events of the common script.</summary>
    [FieldOffset(0x60)]
    [Source("65F000 stores its argument, 661EC0 removes the events of a map by it")]
    public int MapId;

    /// <summary>Next event in the list.</summary>
    [FieldOffset(0x68)]
    [Source("6617F0 goes from event to event with it")]
    public SprjEmkEventIns* Next;

    /// <summary>Other players are told when a wait of the event ends.</summary>
    [FieldOffset(0x70)]
    [Source("EMEVD 2000[02] Set Network Sync State (90D0C0) writes it, 65F5E0 sends an ended wait to the other players only when it is set; the constructor 65F000 sets it")]
    public bool IsNetworkSynced;

    /// <summary>The event is over.</summary>
    [FieldOffset(0x71)]
    [Source("65E000 sets it, 6617F0 then removes the event")]
    public bool HasEnded;
}
