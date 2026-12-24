using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHavokManImp</summary>
[GameClass("CS::CSHavokManImp", Vtable = 0x2C9DBA0, Size = 0x218)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x218)]
public unsafe struct CSHavokMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public DLNonCopyable DLNonCopyable;
    [FieldOffset(0x188)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0x1B0)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1B0;
    [FieldOffset(0x1D8)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1D8;
    [FieldOffset(0x200)] public ulong Unk_200;
    [FieldOffset(0x208)] public float Unk_208;
    [FieldOffset(0x20C)] public float Unk_20C;
    [FieldOffset(0x210)] public byte Unk_210;
    [FieldOffset(0x212)] public byte Unk_212;
    [FieldOffset(0x213)] public byte Unk_213;
}
