using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjScaleformImp</summary>
[GameClass("NS_SPRJ::SprjScaleformImp", Vtable = 0x298CD50, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjScaleformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjScaleformSystem* ScaleformSystem;

    [FieldOffset(0x10)]
    public SprjEzUpdateTask_SprjEzTask* EzUpdateTask_SprjEzTask;

    [FieldOffset(0x18)]
    public SprjEzUpdateTask_SprjEzTask* EzUpdateTask_SprjEzTask_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ushort Unk_28;
}
