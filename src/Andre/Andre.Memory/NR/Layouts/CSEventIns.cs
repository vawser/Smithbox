using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventIns. Its size isn't known: the struct ends at the last field found. One running event: base of EMEVD events.</summary>
[GameClass("CS::CSEventIns", Vtable = 0x2C24F10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSEventIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public ulong Unk_20;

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

    /// <summary>Bit 0: IsFinished. The event has ended (5AB3B0 sets it when the event ends for good, not when it restarts)</summary>
    [FieldOffset(0x3C)]
    public byte Flags_3C;
    public readonly bool IsFinished => (Flags_3C >> 0 & 1) != 0;

    [FieldOffset(0x68)]
    public uint Unk_68;

    /// <summary>Entity ID that stands in for 10000 in the instructions of this event, 20000 unless a condition named another player.</summary>
    [FieldOffset(0x78)]
    [Source("EMEVD instructions that name 10000 use it instead (5DF3E0)")]
    public int DefaultEntityId;

    /// <summary>Map the event belongs to, -1 for events of the common script.</summary>
    [FieldOffset(0x7C)]
    [Source("same use as in ER, function 599040")]
    public int MapId;

    [FieldOffset(0x84)]
    public uint Unk_84;
}
