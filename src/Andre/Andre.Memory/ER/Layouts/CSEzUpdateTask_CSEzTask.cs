using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzTask,*&gt;</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzTask,*>", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEzUpdateTask_CSEzTask
{
    [FieldOffset(0x18)]
    [Source("the object that runs the task: every constructor sets it to its own object")]
    public nint Owner;

    [FieldOffset(0x20)]
    [Source("member function the task calls")]
    public nint Function;
}
