using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitNoUpdateTask,*&gt;</summary>
[GameClass("NS_SPRJ::SprjEzUpdateTask<NS_SPRJ::SprjEzRabbitNoUpdateTask,*>", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjEzUpdateTask_SprjEzRabbitNoUpdateTask
{
    [FieldOffset(0x20)]
    [Source("the object that runs the task: every constructor sets it to its own object")]
    public nint Owner;

    [FieldOffset(0x28)]
    [Source("member function the task calls")]
    public nint Function;
}
