using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::PerfMan</summary>
[GameClass("NS_SPRJ::PerfMan", Vtable = 0x283A208, Size = 0x7EFA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7EFA0)]
public unsafe struct PerfMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x7EF50)] public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;
    [FieldOffset(0x7EF78)] public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_7EF78;
}
