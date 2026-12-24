using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitNoUpdateTask,*&gt;</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitNoUpdateTask,*>", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzUpdateTask_CSEzRabbitNoUpdateTask
{
    [FieldOffset(0x20)]
    [Source("the object that runs the task: every constructor sets it to its own object")]
    public nint Owner;

    [FieldOffset(0x28)]
    [Source("member function the task calls")]
    public nint Function;
}
