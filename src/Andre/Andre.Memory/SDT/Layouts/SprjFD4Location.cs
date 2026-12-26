using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4LocationImp. Updates the poses of characters, objects and effects, on several threads</summary>
[GameClass("NS_SPRJ::SprjFD4LocationImp", Vtable = 0x2B51548, Size = 0x9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F0)]
public unsafe struct SprjFD4Location
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjFD4LocationImp+510 (NS_SPRJ::SprjFD4LocationImp+8*); copied to NS_SPRJ::SprjFD4LocationImp+98 (NS_SPRJ::SprjFD4LocationImp+8*); set to a new object of 20h bytes.</summary>
    [FieldOffset(0x8)]
    public PoseList* Unk_8;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;NS_SPRJ::CSPlainSceAdaptiveMutex&lt;-1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLLifecycleAdapter_CSPlainSceAdaptiveMutex_1;

    [FieldOffset(0x70)]
    public CSEzContainerUpdateTask_SprjEzRabbitTask_SprjFD4LocationImp_CSFD4Locat EzContainerUpdateTask_SprjEzRabbitTask_SprjFD4LocationImp_CSFD4Locat;

    [FieldOffset(0x4E8)]
    public CSEzContainerUpdateTask_SprjEzRabbitTask_SprjFD4LocationImp_CSFD4Locat EzContainerUpdateTask_SprjEzRabbitTask_SprjFD4LocationImp_CSFD4Locat_4E8;

    /// <summary>Start of the task that updates all poses on one thread.</summary>
    [FieldOffset(0x960)]
    [Source("F37840 starts this task when the threaded ones are switched off, its function F38E50 updates every pose in turn")]
    public nint UpdatePosesTask;

    /// <summary>Not named yet. Seen: set to a pointer to NS_SPRJ::SprjFD4LocationImp+0.</summary>
    [FieldOffset(0x980)]
    public SprjFD4Location* Unk_980;

    [FieldOffset(0x990)]
    public SprjEzUpdateTask_SprjEzRabbitTask_SprjFD4Location EzUpdateTask_SprjEzRabbitTask_SprjFD4Location;

    /// <summary>Allocator of the model updates.</summary>
    [FieldOffset(0x9C0)]
    [Source("F37840 makes the vector after it with it")]
    public nint ModelUpdatesAllocator;

    /// <summary>Start of the models whose shown pose is updated after the poses.</summary>
    [FieldOffset(0x9C8)]
    [Source("F38720 goes through its entries of 30h bytes")]
    public nint ModelUpdates;

    /// <summary>End of the entries.</summary>
    [FieldOffset(0x9D0)]
    [Source("F38720 takes the number of entries from it")]
    public nint ModelUpdatesEnd;

    /// <summary>End of the memory of the entries.</summary>
    [FieldOffset(0x9D8)]
    [Source("end of the memory of the vector made in F37840")]
    public nint ModelUpdatesCapacityEnd;

    /// <summary>Entries asked for this frame; can be more than fit.</summary>
    [FieldOffset(0x9E0)]
    [Source("F38720 handles this many, makes the list larger when it is not enough and sets 0; nothing was found that raises it")]
    public int ModelUpdateCount;

    /// <summary>Most entries asked for in one frame.</summary>
    [FieldOffset(0x9E4)]
    [Source("F38720 stores the largest count so far")]
    public int MaxModelUpdateCount;

    /// <summary>Not named yet. Seen: set to the result of F36F00; passed as rcx to F370F0; passed as rcx to F37080.</summary>
    [FieldOffset(0x9E8)]
    public LocationModifierQueue* Unk_9E8;
}
