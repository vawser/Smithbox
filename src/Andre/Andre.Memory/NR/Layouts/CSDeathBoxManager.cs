using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNetManImp points to at 0x48. It has no vtable, so the game doesn't tell its name. Boxes left behind by players who died: searching them for the maps of the expedition, choosing which ones appear and uploading the own ones</summary>
[GameClass("CS::CSNetManImp+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSDeathBoxManager
{
    /// <summary>The boxes kept in the player's save.</summary>
    [FieldOffset(0x0)]
    [Source("1FCEC0 gets the save data through it, B12CF0 takes own boxes from it")]
    public nint SavedBoxes;

    /// <summary>Jobs waiting in the first queue: searches and uploads.</summary>
    [FieldOffset(0x30)]
    [Source("update B131B0 starts the next one when it isn't 0")]
    public long QueuedJobs;

    /// <summary>Job that runs now from the first queue, or null.</summary>
    [FieldOffset(0x40)]
    [Source("update B131B0 moves the next job of the first queue here")]
    public nint RunningJob;

    [FieldOffset(0x48)]
    [Source("allocator of the list B11ED0 empties")]
    public nint ShownBoxesAllocator;

    /// <summary>List of the boxes chosen for this expedition.</summary>
    [FieldOffset(0x50)]
    [Source("53DE40 creates the boxes in the world from it, the host sends it to guests in DCDC60")]
    public nint ShownBoxesHead;

    [FieldOffset(0x58)]
    [Source("count of the same list")]
    public long ShownBoxCount;

    [FieldOffset(0x60)]
    [Source("allocator of the map B11E00 goes through")]
    public nint BoxDataAllocator;

    /// <summary>Map from a box's ID to its data.</summary>
    [FieldOffset(0x68)]
    [Source("B12C80 finds the data of one box in it by the box's ID")]
    public nint BoxDataHead;

    [FieldOffset(0x70)]
    [Source("count of the same map")]
    public long BoxDataCount;

    /// <summary>The search is over and the boxes can be placed.</summary>
    [FieldOffset(0x79)]
    [Source("B14E10 sets it at the end of the search, B11ED0 clears it, 53DDB0 waits for it")]
    public bool IsBoxListReady;

    /// <summary>Boxes have to be searched when the map loads.</summary>
    [FieldOffset(0x7A)]
    [Source("matching steps B4B9F0 and B4CC40 set it, MoveMapStep C2FC30 starts the search B12500 and clears it")]
    public bool IsSearchRequested;

    [FieldOffset(0x80)]
    [Source("allocator of the same vector")]
    public nint SearchMapIdsAllocator;

    /// <summary>Map IDs whose boxes are asked for, 4 bytes each.</summary>
    [FieldOffset(0x88)]
    [Source("B12500 fills it with maps picked at random or with the forced one")]
    public nint SearchMapIdsBegin;

    [FieldOffset(0x90)]
    [Source("end of the same vector")]
    public nint SearchMapIdsEnd;

    [FieldOffset(0x98)]
    [Source("vector end of storage")]
    public nint SearchMapIdsCapacityEnd;

    /// <summary>Jobs waiting in the second queue.</summary>
    [FieldOffset(0xF8)]
    [Source("update B131B0 starts the next one when it isn't 0")]
    public long QueuedJobs2;

    /// <summary>Job that runs now from the second queue, or null.</summary>
    [FieldOffset(0x108)]
    [Source("update B131B0 moves the next job of the second queue here")]
    public nint RunningJob2;

    /// <summary>Map as a decimal number AABBCCDD, for debugging.</summary>
    [FieldOffset(0x11C)]
    [Source("B12500 searches this map instead of random ones when it is set")]
    public int ForcedMapId;
}
