using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSEzWork&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitTask,CS::CSEzWork>", Vtable = 0x2C00F10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzUpdateTask_CSEzRabbitTask_CSEzWork
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;
}
