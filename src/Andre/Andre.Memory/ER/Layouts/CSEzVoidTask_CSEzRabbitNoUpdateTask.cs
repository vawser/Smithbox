using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzVoidTask&lt;CS::CSEzRabbitNoUpdateTask,*&gt;</summary>
[GameClass("CS::CSEzVoidTask<CS::CSEzRabbitNoUpdateTask,*>", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzVoidTask_CSEzRabbitNoUpdateTask
{
    [FieldOffset(0x20)]
    [Source("the object that runs the task: every constructor sets it to its own object")]
    public nint Owner;

    [FieldOffset(0x28)]
    [Source("member function the task calls")]
    public nint Function;
}
