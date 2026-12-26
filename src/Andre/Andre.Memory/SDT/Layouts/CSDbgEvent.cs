using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjDbgEventImp. Its size isn't known: the struct ends at the last field found. Debug switches and state for events.</summary>
[GameClass("NS_SPRJ::SprjDbgEventImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSDbgEvent
{
    [FieldOffset(0x0)]
    [Source("6787B0 hands it over through 6A8210")]
    public SprjLuaEventProxy* LuaEventProxy;

    [FieldOffset(0x8)]
    [Source("6787B0 hands it over through 6A8210")]
    public SprjLuaEventObserver* LuaEventObserver;

    /// <summary>Entity ID of the map point (region) whose place is drawn, -1 for none.</summary>
    [FieldOffset(0x14)]
    [Source("689290 draws an axis cross at the place of this map point, found with 6D5FC0 in WorldPointManImp")]
    public int MarkedEntityId;

    /// <summary>Draws the event regions and distance tests.</summary>
    [FieldOffset(0x18)]
    [Source("the draw functions of all event regions (6CA070 and others) do nothing without it, 6676C0 neither")]
    public bool DrawsRegions;

    /// <summary>Not named yet. Seen: passed as rdx to 6A7990; passed as rdx to 6A7390; tested for 0.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;

    /// <summary>Not named yet. Seen: passed as r8 to 6A7990.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Holds all events for debugging.</summary>
    [FieldOffset(0x44)]
    [Source("6A7C40 returns it; the event step 6A61F0 and the map step A75790 then skip the update of the events (67D180, 811C90)")]
    public bool StopsEventUpdates;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x45)]
    public byte Unk_45;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x46)]
    public byte Unk_46;

    [FieldOffset(0x68)]
    [Source("vector allocator")]
    public nint SteppedEventsAllocator;

    /// <summary>Array of lists of 0x20 bytes, one for each debugging step, with the events that may run while the others are held. Empty when nothing is held.</summary>
    [FieldOffset(0x70)]
    [Source("6A6D50 lets only the events in it run; 6A7C60 adds one when an event stops at a breakpoint")]
    public nint SteppedEventsBegin;

    [FieldOffset(0x78)]
    [Source("vector end")]
    public nint SteppedEventsEnd;

    [FieldOffset(0x80)]
    [Source("vector end of storage")]
    public nint SteppedEventsCapacityEnd;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x88)]
    public ushort Unk_88;

    /// <summary>Event whose instruction runs now.</summary>
    [FieldOffset(0x8C)]
    [Source("65DD20 sets it before an instruction and clears it after; 6C4520 writes it beside a flag change")]
    public int RunningEventId;

    [FieldOffset(0x94)]
    [Source("65DD20 stores it with RunningEventId")]
    public int RunningEventFlagId;

    /// <summary>Index of the instruction that runs now.</summary>
    [FieldOffset(0x9C)]
    [Source("65DD20 stores it with RunningEventId")]
    public int RunningInstructionIndex;
}
