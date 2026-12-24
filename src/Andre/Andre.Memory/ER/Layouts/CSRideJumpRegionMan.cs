using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRideJumpRegionManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRideJumpRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x720)]
public unsafe struct CSRideJumpRegionMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x268)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_268;

    [FieldOffset(0x490)]
    public ulong Unk_490;

    [FieldOffset(0x498)]
    public ulong Unk_498;

    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    [FieldOffset(0x4B0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_4B0;

    [FieldOffset(0x6D8)]
    public ulong Unk_6D8;

    [FieldOffset(0x6E0)]
    public ulong Unk_6E0;

    [FieldOffset(0x6F0)]
    public ulong Unk_6F0;

    [FieldOffset(0x6F8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_6F8;
}
