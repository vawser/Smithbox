using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEmkSystemImp. Its size isn't known: the struct ends at the last field found. Runs the EMEVD events of all loaded maps.</summary>
[GameClass("NS_SPRJ::SprjEmkSystemImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct CSEmkSystem
{
    /// <summary>First running event; Next leads to the others.</summary>
    [FieldOffset(0x0)]
    [Source("6617F0 updates each event in it")]
    public SprjEmkEventIns* ActiveEventsHead;

    /// <summary>First event that starts at the next update.</summary>
    [FieldOffset(0x8)]
    [Source("662320 adds new events sorted by ID, 6617F0 moves them to ActiveEventsHead")]
    public SprjEmkEventIns* NewEventsHead;

    [FieldOffset(0x10)]
    [Source("list allocator")]
    public nint FinishedEventsAllocator;

    /// <summary>Head of the list of events that are over.</summary>
    [FieldOffset(0x18)]
    [Source("65ECB0 and 661700 add ID, map and arguments of an event that ended")]
    public nint FinishedEventsHead;

    [FieldOffset(0x20)]
    [Source("list size beside its head")]
    public long FinishedEventCount;

    /// <summary>Events started so far.</summary>
    [FieldOffset(0x28)]
    [Source("65F000 takes the next number from it")]
    public int CreatedEventCount;

    /// <summary>The next update does not start the constructor events (event 0) of maps yet.</summary>
    [FieldOffset(0x2C)]
    [Source("A6CAC0, A6CF00 and A6D0F0 set it before an update; 6617F0 then leaves the events 0 and 1000000001 in NewEventsHead and clears it")]
    public bool HoldsConstructorEvents;

    /// <summary>The object that carries out the instructions.</summary>
    [FieldOffset(0x30)]
    [Source("65DD20 calls it for each instruction (900D10)")]
    public nint InstructionRunner;

    [FieldOffset(0x38)]
    [Source("map allocator")]
    public nint MapEventsAllocator;

    /// <summary>Head of the map of loaded map scripts.</summary>
    [FieldOffset(0x40)]
    [Source("662320 and 660360 search it")]
    public nint MapEventsHead;

    /// <summary>map size beside its head</summary>
    [FieldOffset(0x48)]
    [Source("660090 adds 1")]
    public long MapEventCount;

    /// <summary>Maps whose constructor events have not finished yet; messages of other players wait until it is 0.</summary>
    [FieldOffset(0x50)]
    [Source("662120 adds 1 for a map with event 0, 65F7A0 takes 1 away when the event after it is over, text m_constructorEventCount; 662B50 reads no messages above 0")]
    public int ConstructorEventCount;
}
