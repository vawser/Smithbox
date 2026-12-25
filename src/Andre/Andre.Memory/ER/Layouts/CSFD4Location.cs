using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationImp. Updates the poses of characters, assets and effects, on several threads</summary>
[GameClass("CS::CSFD4LocationImp", Vtable = 0x2B70018, Size = 0x9F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F8)]
public unsafe struct CSFD4Location
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to CS::CSFD4LocationImp+70 (CS::CSFD4LocationImp+8*); copied to CS::CSFD4LocationImp+4E8 (CS::CSFD4LocationImp+8*); set to a pointer to LocationModifierQueue&lt;CS::CSFD4LocationImp+9F0&gt;+0 Allocator.</summary>
    [FieldOffset(0x8)]
    public PoseList* Unk_8;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLPlainAdaptiveMutex_1;

    [FieldOffset(0x48)]
    public CSEzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP EzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP;

    [FieldOffset(0x4C0)]
    public CSEzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP EzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP_4C0;

    /// <summary>Start of the task that updates all poses on one thread.</summary>
    [FieldOffset(0x938)]
    [Source("B40AD0 starts this task when the threaded ones are switched off, its function B41DB0 updates every pose in turn")]
    public nint UpdatePosesTask;

    /// <summary>Not named yet. Seen: set to a pointer to CS::CSFD4LocationImp+0.</summary>
    [FieldOffset(0x958)]
    public CSFD4Location* Unk_958;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x968)]
    public nint EzUpdateTask_CSEzRabbitTask_CSFD4Location;

    /// <summary>Not named yet. Seen: set to a pointer to CS::CSFD4LocationImp+0.</summary>
    [FieldOffset(0x988)]
    public CSFD4Location* Unk_988;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x998)]
    public nint EzUpdateTask_CSEzRabbitTask_CSFD4Location_998;

    /// <summary>Not named yet. Seen: set to a pointer to CS::CSFD4LocationImp+0.</summary>
    [FieldOffset(0x9B8)]
    public CSFD4Location* Unk_9B8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B42000.</summary>
    [FieldOffset(0x9C8)]
    public ulong Unk_9C8;

    /// <summary>Start of the models whose shown pose is updated after the poses.</summary>
    [FieldOffset(0x9D0)]
    [Source("B41940 goes through the 48 byte entries, B324E0 and B32D00 run on the CS::CSModelDispEntity of each entry (+20)")]
    public nint ModelUpdates;

    /// <summary>End of the entries.</summary>
    [FieldOffset(0x9D8)]
    [Source("B41940 takes the number of entries from it")]
    public nint ModelUpdatesEnd;

    /// <summary>End of the memory of the entries.</summary>
    [FieldOffset(0x9E0)]
    [Source("end of the memory of the vector made in B40AD0")]
    public nint ModelUpdatesCapacityEnd;

    /// <summary>Entries asked for this frame; can be more than fit.</summary>
    [FieldOffset(0x9E8)]
    [Source("B41940 handles this many, makes the list larger when it is not enough and sets 0")]
    public int ModelUpdateCount;

    /// <summary>Most entries asked for in one frame.</summary>
    [FieldOffset(0x9EC)]
    [Source("B41940 stores the largest count so far")]
    public int MaxModelUpdateCount;

    /// <summary>Not named yet. Seen: set to the result of B52810; passed as rcx to B528D0; tested for 0.</summary>
    [FieldOffset(0x9F0)]
    public LocationModifierQueue* Unk_9F0;
}
