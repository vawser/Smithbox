using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventRegionManImplement</summary>
[GameClass("CS::CSEventRegionManImplement", Vtable = 0x2C2AF40, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct CSEventRegionMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x20)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
