using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSFD4ModelItemUpdater&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitTask,CS::CSFD4ModelItemUpdater>", Vtable = 0x3A85A38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEzUpdateTask_CSEzRabbitTask_CSFD4ModelItemUpdater
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
