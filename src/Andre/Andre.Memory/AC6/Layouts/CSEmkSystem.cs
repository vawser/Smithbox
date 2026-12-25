using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEmkSystem. Its size isn't known: the struct ends at the last field found. Runs all EMEVD events.</summary>
[GameClass("CSEmkSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD1)]
public unsafe struct CSEmkSystem
{
    /// <summary>First of the events that are running.</summary>
    [FieldOffset(0x0)]
    [Source("A9DED0, A9E530 and A9DCB0 walk it through the next pointers of the events")]
    public nint ActiveEventsHead;

    /// <summary>First of the events that were started but do not run yet.</summary>
    [FieldOffset(0x8)]
    [Source("A9CE20 and A9CF10 put a new event at its front")]
    public CSEmkEventIns* NewEventsHead;

    [FieldOffset(0x10)]
    [Source("list allocator")]
    public nint FinishedEventsAllocator;

    /// <summary>Head of the list of events that have ended.</summary>
    [FieldOffset(0x18)]
    [Source("A9DD90 adds an event that has ended")]
    public nint FinishedEventsHead;

    [FieldOffset(0x20)]
    [Source("list size beside its head")]
    public long FinishedEventCount;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; passed as rcx to A6BA20; tested for 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    [Source("map allocator")]
    public nint MapEventsAllocator;

    /// <summary>Head of the map from map ID to the events of its script.</summary>
    [FieldOffset(0x40)]
    [Source("A9F560 looks up the events of a map in it")]
    public nint MapEventsHead;

    [FieldOffset(0x48)]
    [Source("map size beside its head")]
    public long MapEventCount;

    [FieldOffset(0x58)]
    [Source("the constructor builds two update tasks one after another, this is the first")]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask UpdateTask;

    [FieldOffset(0x88)]
    [Source("the constructor builds two update tasks one after another, this is the second")]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask SecondUpdateTask;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Debug switch: conditions get a name when they are made.</summary>
    [FieldOffset(0xD0)]
    [Source("A96310 tests it when a condition is added to a group")]
    public bool NamesConditions;
}
