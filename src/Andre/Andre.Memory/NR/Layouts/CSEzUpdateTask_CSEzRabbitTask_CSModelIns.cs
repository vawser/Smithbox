using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSModelIns&gt;</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitTask,CS::CSModelIns>", Vtable = 0x2C70958, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzUpdateTask_CSEzRabbitTask_CSModelIns
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
