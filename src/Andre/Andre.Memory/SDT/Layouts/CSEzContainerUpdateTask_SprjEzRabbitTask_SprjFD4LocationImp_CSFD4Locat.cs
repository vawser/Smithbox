using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEzContainerUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::SprjFD4LocationImp,NS_SPRJ::CSFD4LocationPoseAutoRefContainer&gt;. Updates many entries of a container in parallel tasks</summary>
[GameClass("NS_SPRJ::CSEzContainerUpdateTask<NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::SprjFD4LocationImp,NS_SPRJ::CSFD4LocationPoseAutoRefContainer>", Vtable = 0x2B514D0, Size = 0x478)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x478)]
public unsafe struct CSEzContainerUpdateTask_SprjEzRabbitTask_SprjFD4LocationImp_CSFD4Locat
{
    [FieldOffset(0x0)]
    public SprjEzRabbitTask Base;

    /// <summary>The object the container belongs to</summary>
    [FieldOffset(0x20)]
    [Source("F37730 stores its argument; F382B0 passes it to the functions")]
    public SprjFD4Location* Owner;

    /// <summary>The container whose entries are updated</summary>
    [FieldOffset(0x28)]
    [Source("F382B0 goes through the pointers from 8 to 10 in it and shares them out over up to 16 tasks")]
    public nint Container;

    /// <summary>Function that runs before the parallel part; the task does nothing without it</summary>
    [FieldOffset(0x30)]
    [Source("F382B0 calls it with Owner first if it is set")]
    public nint PrepareFunction;

    /// <summary>Function that runs after the parallel part; null for none</summary>
    [FieldOffset(0x38)]
    [Source("F38B40, the task that waits for the end, calls it with Owner if it is set")]
    public nint FinishFunction;

    /// <summary>Not named yet. Seen: address passed as rcx to 23595A0; address passed as rcx to 2359530.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x440)]
    public SprjEzUpdateTask_SprjEzRabbitNoUpdateTask EzUpdateTask_SprjEzRabbitNoUpdateTask;

    /// <summary>Task group of the parallel part</summary>
    [FieldOffset(0x470)]
    [Source("F381A0 stores the group after the own one; 116 before")]
    public int ParallelTaskGroup;

    /// <summary>Task group of the part that waits for the end</summary>
    [FieldOffset(0x474)]
    [Source("F381A0 stores the second group after the own one; 116 before")]
    public int FinishTaskGroup;
}
