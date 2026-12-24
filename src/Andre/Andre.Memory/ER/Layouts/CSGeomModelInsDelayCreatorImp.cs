using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGeomModelInsDelayCreatorImp</summary>
[GameClass("CS::CSGeomModelInsDelayCreatorImp", Vtable = 0x2A86960, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSGeomModelInsDelayCreatorImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0x50)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_50;
    [FieldOffset(0x78)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0xA1)] public byte Unk_A1;
    [FieldOffset(0xA8)] public CSEzWork* EzWork;
    [FieldOffset(0xB0)] public ulong Unk_B0;
}
