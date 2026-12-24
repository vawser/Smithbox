using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ResMan</summary>
[GameClass("NS_SPRJ::ResMan", Vtable = 0x29FB088, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ResMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;
}
