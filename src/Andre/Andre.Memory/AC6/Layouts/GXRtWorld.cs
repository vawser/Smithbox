using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXWorld points to at 0x38. It has no vtable, so the game doesn't tell its name. Everything ray tracing can hit, built again when it changes. The game calls it GXRtWorld.</summary>
[GameClass("GXSR::GXWorld+38", Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct GXRtWorld
{
    [FieldOffset(0x0)]
    [Source("constructor 2441910 stores its argument; 2443930 allocates TopLevelStructure from it")]
    public nint Allocator;

    /// <summary>The top level acceleration structure: the tree the rays are tested against first.</summary>
    [FieldOffset(0x8)]
    [Source("2443930 makes it and calls 249C470 on it, which makes a buffer named TLAS Buffer; 2443760 releases it")]
    public GXTopLevelAccelerationStructure* TopLevelStructure;

    /// <summary>Lock of the lists.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 2441910 makes it with 293CEC0; 2442900 and 2443F10 lock it while they change Instances")]
    public DLPlainLightMutex Mutex;

    [FieldOffset(0x40)]
    [Source("constructor 2441910 starts the list with it")]
    public nint InstancesAllocator;

    /// <summary>List of the objects in the ray tracing world, as pointers.</summary>
    [FieldOffset(0x48)]
    [Source("2442900 (add) puts an object at the end; 2443F10 (GXRtWorld::Remove by its error text) searches it and takes one out")]
    public nint InstancesBegin;

    [FieldOffset(0x50)]
    [Source("2442900 adds there and moves it by 8")]
    public nint InstancesEnd;

    [FieldOffset(0x58)]
    [Source("2443930 makes room for the wanted number of objects; 2442900 compares it with InstancesEnd")]
    public nint InstancesCapacityEnd;

    /// <summary>The update is split over several worker threads.</summary>
    [FieldOffset(0x60)]
    [Source("constructor 2441910 sets it; 24441D0 updates with one thread when it is 0")]
    public bool IsUpdateParallel;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 24479F0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Number of objects that are looked at in an update.</summary>
    [FieldOffset(0x80)]
    [Source("count of the hash map at 68 that 2442900 adds the object to with 24415D0; 24441D0 (GXRtWorld::Update) does nothing when it is 0")]
    public ulong InstanceMapCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>vtable of an embedded GXBS::Tasks::IGXForTask, whose own fields aren't traced</summary>
    [FieldOffset(0xB8)]
    public nint IGXForTask;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xCC)]
    public byte Unk_CC;

    /// <summary>Worker threads the update leaves free for other work.</summary>
    [FieldOffset(0xE8)]
    [Source("2443930 copies the fourth number of its settings; 24441D0 takes it off the number of worker threads, leaving at least one")]
    public int ReservedThreadCount;

    /// <summary>Id under which the graphics card signals that the update is done, so that other work can wait for it.</summary>
    [FieldOffset(0xEC)]
    [Source("constructor 2441910 takes a free one of eight from the ray tracing system with 22CCF40; at the end of the update 24441D0 queues command 6 with it, for which 23EDE90 signals the queue's fence and keeps the value under this id; command 7 makes another queue wait for such an id; 24422A0 gives it back")]
    public int UpdateSignalId;

    /// <summary>The world was updated this frame.</summary>
    [FieldOffset(0xF0)]
    [Source("24441D0 clears it at the start and sets it at the end")]
    public bool IsUpdated;

    [FieldOffset(0xF1)]
    [Source("constructor 2441910 sets it; 24441D0 leaves at once when it is 0")]
    public bool IsUpdateEnabled;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    [FieldOffset(0x208)]
    [Source("24422A0 releases it; 2442900 hands it to every new object under the name Param when it is set")]
    public nint ParamBuffer;
}
