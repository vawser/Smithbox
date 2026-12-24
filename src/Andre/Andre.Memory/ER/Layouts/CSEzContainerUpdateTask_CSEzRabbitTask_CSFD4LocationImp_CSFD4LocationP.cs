using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzContainerUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp,CS::CSFD4LocationPoseAutoRefContainer&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEzContainerUpdateTask<CS::CSEzRabbitTask,CS::CSFD4LocationImp,CS::CSFD4LocationPoseAutoRefContainer>", Vtable = 0x2B6FFA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x478)]
public unsafe struct CSEzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x400)]
    public ulong Unk_400;

    [FieldOffset(0x440)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;

    [FieldOffset(0x470)]
    public uint Unk_470;

    [FieldOffset(0x474)]
    public uint Unk_474;
}
