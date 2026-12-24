using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationImp</summary>
[GameClass("CS::CSFD4LocationImp", Vtable = 0x2C8F080, Size = 0x9A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9A8)]
public unsafe struct CSFD4Location
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSFD4Location_9A0* Unk_8;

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

    [FieldOffset(0x930)]
    public CSFD4Location* Unk_930;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x940)]
    public nint EzUpdateTask_CSEzRabbitTask_CSFD4Location_940;

    [FieldOffset(0x960)]
    public CSFD4Location* Unk_960;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x970)]
    public nint EzUpdateTask_CSEzRabbitTask_CSFD4Location_970;

    [FieldOffset(0x9A0)]
    public ulong Unk_9A0;
}
