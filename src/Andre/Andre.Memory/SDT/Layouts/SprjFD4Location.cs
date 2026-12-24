using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4LocationImp</summary>
[GameClass("NS_SPRJ::SprjFD4LocationImp", Vtable = 0x2B51548, Size = 0x9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F0)]
public unsafe struct SprjFD4Location
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjFD4Location_8* Unk_8;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;NS_SPRJ::CSPlainSceAdaptiveMutex&lt;-1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLLifecycleAdapter_CSPlainSceAdaptiveMutex_1;

    [FieldOffset(0x70)]
    public CSEzContainerUpdateTask_SprjEzRabbitTask_SprjFD4LocationImp_CSFD4Locat EzContainerUpdateTask_SprjEzRabbitTask_SprjFD4LocationImp_CSFD4Locat;

    [FieldOffset(0x4E8)]
    public CSEzContainerUpdateTask_SprjEzRabbitTask_SprjFD4LocationImp_CSFD4Locat EzContainerUpdateTask_SprjEzRabbitTask_SprjFD4LocationImp_CSFD4Locat_4E8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::SprjFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x960)]
    public nint EzUpdateTask_SprjEzRabbitTask_SprjFD4Location;

    [FieldOffset(0x980)]
    public SprjFD4Location* Unk_980;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::SprjFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x990)]
    public nint EzUpdateTask_SprjEzRabbitTask_SprjFD4Location_990;

    [FieldOffset(0x9B0)]
    public SprjFD4Location* Unk_9B0;

    [FieldOffset(0x9C0)]
    public ulong Unk_9C0;

    [FieldOffset(0x9C8)]
    public ulong Unk_9C8;

    [FieldOffset(0x9D0)]
    public ulong Unk_9D0;

    [FieldOffset(0x9E0)]
    public uint Unk_9E0;

    [FieldOffset(0x9E4)]
    public uint Unk_9E4;

    [FieldOffset(0x9E8)]
    public SprjFD4Location_9E8* Unk_9E8;
}
