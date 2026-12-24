using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSPlaygoImp&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitTask,CS::CSPlaygoImp>", Vtable = 0x2CCB608)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzUpdateTask_CSEzRabbitTask_CSPlaygoImp
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;
}
