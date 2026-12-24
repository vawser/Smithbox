using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzTask,*&gt;</summary>
[GameClass("NS_SPRJ::SprjEzUpdateTask<NS_SPRJ::SprjEzTask,*>", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjEzUpdateTask_SprjEzTask
{
    [FieldOffset(0x18)]
    [Source("the object that runs the task: every constructor sets it to its own object")]
    public nint Owner;

    [FieldOffset(0x20)]
    [Source("member function the task calls")]
    public nint Function;
}
