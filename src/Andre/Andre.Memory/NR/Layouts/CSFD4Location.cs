using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationImp. Updates the poses of characters, assets and effects, on several threads</summary>
[GameClass("CS::CSFD4LocationImp", Vtable = 0x2C8F080, Size = 0x9A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9A8)]
public unsafe struct CSFD4Location
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The poses to update this frame.</summary>
    [FieldOffset(0x8)]
    [Source("C7E3B0 destroys it, C7EBB0 adds the poses that changed under the lock at 10")]
    public PoseList* PoseList;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLNonCopyable;

    [FieldOffset(0x20)]
    public CSEzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP EzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP;

    [FieldOffset(0x498)]
    public CSEzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP EzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP_498;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x910)]
    public nint EzUpdateTask_CSEzRabbitTask_CSFD4Location;

    /// <summary>Not named yet. Seen: set to a pointer to CS::CSFD4LocationImp+0.</summary>
    [FieldOffset(0x930)]
    public CSFD4Location* Unk_930;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x940)]
    public nint EzUpdateTask_CSEzRabbitTask_CSFD4Location_940;

    /// <summary>Not named yet. Seen: set to a pointer to CS::CSFD4LocationImp+0.</summary>
    [FieldOffset(0x960)]
    public CSFD4Location* Unk_960;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x970)]
    public nint EzUpdateTask_CSEzRabbitTask_CSFD4Location_970;

    /// <summary>Queue of the location modifiers handed in.</summary>
    [FieldOffset(0x9A0)]
    [Source("C7E810 stores a modifier in it, C7E3B0 destroys it")]
    public LocationModifierQueue* LocationModifierQueue;
}
