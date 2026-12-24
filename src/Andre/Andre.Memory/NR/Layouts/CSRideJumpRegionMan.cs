using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRideJumpRegionManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRideJumpRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x290)]
public unsafe struct CSRideJumpRegionMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x248)] public ulong Unk_248;
    [FieldOffset(0x250)] public ulong Unk_250;
    [FieldOffset(0x260)] public ulong Unk_260;
    [FieldOffset(0x268)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_268;
}
