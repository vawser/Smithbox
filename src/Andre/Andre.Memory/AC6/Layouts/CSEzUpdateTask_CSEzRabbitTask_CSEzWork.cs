using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSEzWork&gt;</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitTask,CS::CSEzWork>", Vtable = 0x3B75D50, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzUpdateTask_CSEzRabbitTask_CSEzWork
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
