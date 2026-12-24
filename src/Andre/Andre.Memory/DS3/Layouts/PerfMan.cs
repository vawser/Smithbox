using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::PerfMan</summary>
[GameClass("NS_SPRJ::PerfMan", Vtable = 0x283A208, Size = 0x7EFA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7EFA0)]
public unsafe struct PerfMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x9C50)]
    public ulong Unk_9C50;

    [FieldOffset(0x13890)]
    public ulong Unk_13890;

    [FieldOffset(0x1D4D0)]
    public ulong Unk_1D4D0;

    [FieldOffset(0x27110)]
    public ulong Unk_27110;

    [FieldOffset(0x30D50)]
    public ulong Unk_30D50;

    [FieldOffset(0x3A990)]
    public ulong Unk_3A990;

    [FieldOffset(0x445D0)]
    public ulong Unk_445D0;

    [FieldOffset(0x4E210)]
    public ulong Unk_4E210;

    [FieldOffset(0x57E50)]
    public ulong Unk_57E50;

    [FieldOffset(0x61A90)]
    public ulong Unk_61A90;

    [FieldOffset(0x6B6D0)]
    public ulong Unk_6B6D0;

    [FieldOffset(0x75310)]
    public ulong Unk_75310;

    [FieldOffset(0x7EF50)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0x7EF78)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_7EF78;
}
