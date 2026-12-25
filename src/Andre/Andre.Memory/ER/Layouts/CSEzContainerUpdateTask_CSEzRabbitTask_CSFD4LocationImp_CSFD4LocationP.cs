using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzContainerUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4LocationImp,CS::CSFD4LocationPoseAutoRefContainer&gt;</summary>
[GameClass("CS::CSEzContainerUpdateTask<CS::CSEzRabbitTask,CS::CSFD4LocationImp,CS::CSFD4LocationPoseAutoRefContainer>", Vtable = 0x2B6FFA8, Size = 0x478)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x478)]
public unsafe struct CSEzContainerUpdateTask_CSEzRabbitTask_CSFD4LocationImp_CSFD4LocationP
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;

    /// <summary>Not named yet. Seen: passed as rcx to a function pointer; set to argument rdx.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +10 (UInt64); tested for 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: address passed as rcx to 24FEED4; address passed as rcx to 24FEE64.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x400)]
    public ulong Unk_400;

    [FieldOffset(0x440)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;

    /// <summary>Not named yet. Seen: compared with AAh; set to AAh.</summary>
    [FieldOffset(0x470)]
    public uint Unk_470;

    /// <summary>Not named yet. Seen: compared with AAh; set to AAh.</summary>
    [FieldOffset(0x474)]
    public uint Unk_474;
}
