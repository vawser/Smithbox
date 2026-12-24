using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventRegionManImplement</summary>
[GameClass("NS_SPRJ::SprjEventRegionManImplement", Vtable = 0x2990D18, Size = 0x250)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct SprjEventRegionMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;
}
