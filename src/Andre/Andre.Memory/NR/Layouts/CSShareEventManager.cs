using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNetSpiritualStatueDb. Its size isn't known: the struct ends at the last field found. Events shared between players: flag events and small base events. The survey's label is wrong: Nightreign has no spirit statue database, the game calls this CSShareEventManager</summary>
[GameClass("CS::CSNetSpiritualStatueDb")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct CSShareEventManager
{
    /// <summary>The events kept in the player's save.</summary>
    [FieldOffset(0x0)]
    [Source("1FCEC0 gets the save data through it, B78F00 and B78F10 pick events from it")]
    public nint SavedEvents;

    /// <summary>Jobs waiting: downloads and uploads.</summary>
    [FieldOffset(0x30)]
    [Source("update B79050 starts the next one when it isn't 0")]
    public long QueuedJobs;

    /// <summary>Job that runs now, or null.</summary>
    [FieldOffset(0x40)]
    [Source("update B79050 moves the next job of the queue here")]
    public nint RunningJob;

    [FieldOffset(0x48)]
    [Source("allocator of the same vector")]
    public nint FlagEventsAllocator;

    /// <summary>Flag events in use in this expedition, 0x40 bytes each.</summary>
    [FieldOffset(0x50)]
    [Source("the host sends both kinds to guests through B79030, B78F20 looks for one with the own group password")]
    public nint FlagEventsBegin;

    [FieldOffset(0x58)]
    [Source("end of the same vector")]
    public nint FlagEventsEnd;

    [FieldOffset(0x60)]
    [Source("vector end of storage")]
    public nint FlagEventsCapacityEnd;

    [FieldOffset(0x68)]
    [Source("allocator of the same vector")]
    public nint SmallBaseEventsAllocator;

    /// <summary>Small base events in use in this expedition, 0x40 bytes each.</summary>
    [FieldOffset(0x70)]
    [Source("the host sends both kinds to guests through B79030")]
    public nint SmallBaseEventsBegin;

    [FieldOffset(0x78)]
    [Source("end of the same vector")]
    public nint SmallBaseEventsEnd;

    [FieldOffset(0x80)]
    [Source("vector end of storage")]
    public nint SmallBaseEventsCapacityEnd;

    /// <summary>The events of this expedition are chosen.</summary>
    [FieldOffset(0x89)]
    [Source("matching steps B4B9F0 and B4CC40 clear it, the host waits for it in DCDC60 before sending the events")]
    public bool IsEventListReady;

    /// <summary>Events have to be searched when the map loads.</summary>
    [FieldOffset(0x8A)]
    [Source("matching steps B4B9F0 and B4CC40 set it, MoveMapStep C2FC30 starts the search B787B0 and clears it")]
    public bool IsSearchRequested;

    [FieldOffset(0x90)]
    [Source("allocator of the same vector")]
    public nint SearchFlagIdsAllocator;

    /// <summary>Event flag IDs whose events are asked for, 4 bytes each.</summary>
    [FieldOffset(0x98)]
    [Source("B74CF0 passes it to CSShareEventRequestDownloadListFlagEventJob")]
    public nint SearchFlagIdsBegin;

    [FieldOffset(0xA0)]
    [Source("end of the same vector")]
    public nint SearchFlagIdsEnd;

    [FieldOffset(0xA8)]
    [Source("vector end of storage")]
    public nint SearchFlagIdsCapacityEnd;

    [FieldOffset(0xB0)]
    [Source("allocator of the same vector")]
    public nint SearchBasesAllocator;

    /// <summary>Small bases whose events are asked for, 8 bytes each.</summary>
    [FieldOffset(0xB8)]
    [Source("B78FD0 passes it to CSShareEventRequestDownloadListSmallBaseEventJob")]
    public nint SearchBasesBegin;

    [FieldOffset(0xC0)]
    [Source("end of the same vector")]
    public nint SearchBasesEnd;

    [FieldOffset(0xC8)]
    [Source("vector end of storage")]
    public nint SearchBasesCapacityEnd;

    [FieldOffset(0xD0)]
    [Source("allocator of the same vector")]
    public nint FoundFlagEventsAllocator;

    /// <summary>Flag events downloaded from the server, to pick from.</summary>
    [FieldOffset(0xD8)]
    [Source("inferred: the other source of B74AC0 is the save")]
    public nint FoundFlagEventsBegin;

    [FieldOffset(0xE0)]
    [Source("end of the same vector")]
    public nint FoundFlagEventsEnd;

    [FieldOffset(0xE8)]
    [Source("vector end of storage")]
    public nint FoundFlagEventsCapacityEnd;

    [FieldOffset(0xF0)]
    [Source("allocator of the same vector")]
    public nint OwnFlagEventsAllocator;

    /// <summary>Flag events from the player's save, to pick from.</summary>
    [FieldOffset(0xF8)]
    [Source("B750D0 fills it from the save through B77E90")]
    public nint OwnFlagEventsBegin;

    [FieldOffset(0x100)]
    [Source("end of the same vector")]
    public nint OwnFlagEventsEnd;

    [FieldOffset(0x108)]
    [Source("vector end of storage")]
    public nint OwnFlagEventsCapacityEnd;

    [FieldOffset(0x110)]
    [Source("allocator of the same vector")]
    public nint FoundBaseEventsAllocator;

    /// <summary>Small base events downloaded from the server, to pick from.</summary>
    [FieldOffset(0x118)]
    [Source("inferred: the other source of B75CE0 is the save")]
    public nint FoundBaseEventsBegin;

    [FieldOffset(0x120)]
    [Source("end of the same vector")]
    public nint FoundBaseEventsEnd;

    [FieldOffset(0x128)]
    [Source("vector end of storage")]
    public nint FoundBaseEventsCapacityEnd;

    [FieldOffset(0x130)]
    [Source("allocator of the same vector")]
    public nint OwnBaseEventsAllocator;

    /// <summary>Small base events from the player's save, to pick from.</summary>
    [FieldOffset(0x138)]
    [Source("B750D0 fills it from the save through B77EA0")]
    public nint OwnBaseEventsBegin;

    [FieldOffset(0x140)]
    [Source("end of the same vector")]
    public nint OwnBaseEventsEnd;

    [FieldOffset(0x148)]
    [Source("vector end of storage")]
    public nint OwnBaseEventsCapacityEnd;
}
