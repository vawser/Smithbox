using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WireActionTargetMngImp&gt;. Runs the update of the grappling hook's target search</summary>
[GameClass("NS_SPRJ::SprjEzUpdateTask<NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WireActionTargetMngImp>", Vtable = 0x2B46E28, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct WireActionTargetUpdateTask
{
    [FieldOffset(0x0)]
    public SprjEzRabbitTask Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Address of the function the task runs</summary>
    [FieldOffset(0x28)]
    [Source("EFA890 jumps to it with the object at +20; constructor EF94E0 stores EFAF80")]
    public nint Function;
}
