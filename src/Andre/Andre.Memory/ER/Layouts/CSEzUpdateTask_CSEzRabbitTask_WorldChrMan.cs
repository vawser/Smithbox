using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitTask,CS::WorldChrManImp>", Vtable = 0x2A50960, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzUpdateTask_CSEzRabbitTask_WorldChrMan
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;

    [FieldOffset(0x20)]
    public WorldChrMan* WorldChrMan;
}
