using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventIns. Its size isn't known: the struct ends at the last field found. One running event: base of EMEVD events.</summary>
[GameClass("CS::CSEventIns", Vtable = 0x2A62F70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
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
    [Source("same text")]
    public short SlotNumber;

    /// <summary>Event ID plus slot number; the flag that is set when the event ends.</summary>
    [FieldOffset(0x38)]
    [Source("same text")]
    public int EventFlagId;

    [FieldOffset(0x3C)]
    public ushort Unk_3C;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Entity ID that stands in for 10000 in the instructions of this event, 20000 unless a condition named another player.</summary>
    [FieldOffset(0x78)]
    [Source("EMEVD instructions that name 10000 use it instead (5C65A0)")]
    public int DefaultEntityId;

    /// <summary>Map the event belongs to, -1 for events of the common script.</summary>
    [FieldOffset(0x7C)]
    [Source("constructor argument; E665C0 names the event script by it, common for -1; 585270 compares it with a map ID")]
    public int MapId;

    [FieldOffset(0x90)]
    public ulong Unk_90;
}
