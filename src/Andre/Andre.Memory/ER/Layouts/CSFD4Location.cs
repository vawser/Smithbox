using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationImp</summary>
[GameClass("CS::CSFD4LocationImp", Vtable = 0x2B70018, Size = 0x9F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F8)]
public unsafe struct CSFD4Location
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSFD4Location_8* Unk_8;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLPlainAdaptiveMutex_1;

    [FieldOffset(0x48)]
    public CSEzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP EzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP;

    [FieldOffset(0x4C0)]
    public CSEzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP EzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP_4C0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x938)]
    public nint EzUpdateTask_CSEzRabbitTask_CSFD4Location;

    [FieldOffset(0x958)]
    public CSFD4Location* Unk_958;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x968)]
    public nint EzUpdateTask_CSEzRabbitTask_CSFD4Location_968;

    [FieldOffset(0x988)]
    public CSFD4Location* Unk_988;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x998)]
    public nint EzUpdateTask_CSEzRabbitTask_CSFD4Location_998;

    [FieldOffset(0x9B8)]
    public CSFD4Location* Unk_9B8;

    [FieldOffset(0x9C8)]
    public ulong Unk_9C8;

    [FieldOffset(0x9D0)]
    public CSFD4Location_9F0* Unk_9D0;

    [FieldOffset(0x9D8)]
    public CSFD4Location_9F0* Unk_9D8;

    [FieldOffset(0x9E0)]
    public CSFD4Location_9F0* Unk_9E0;

    [FieldOffset(0x9F0)]
    public CSFD4Location_9F0* Unk_9F0;
}
