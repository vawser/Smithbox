using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEzContainerUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::SprjFD4LocationImp,NS_SPRJ::CSFD4LocationPoseAutoRefContainer&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSEzContainerUpdateTask<NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::SprjFD4LocationImp,NS_SPRJ::CSFD4LocationPoseAutoRefContainer>", Vtable = 0x2B514D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x478)]
public unsafe struct CSEzContainerUpdateTask_SprjEzRabbitTask_SprjFD4LocationImp_CSFD4Locat
{
    [FieldOffset(0x0)]
    public SprjEzRabbitTask Base;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x440)]
    public SprjEzUpdateTask_SprjEzRabbitNoUpdateTask EzUpdateTask_SprjEzRabbitNoUpdateTask;

    [FieldOffset(0x470)]
    public uint Unk_470;

    [FieldOffset(0x474)]
    public uint Unk_474;
}
