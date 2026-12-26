using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::ObjRes&gt;</summary>
[GameClass("NS_SPRJ::SprjEzUpdateTask<NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::ObjRes>", Vtable = 0x29EA038, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjEzUpdateTask_SprjEzRabbitTask_ObjRes
{
    [FieldOffset(0x0)]
    public SprjEzRabbitTask Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
