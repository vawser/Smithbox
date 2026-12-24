using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventSimpleInfo</summary>
[GameClass("CS::CSEventSimpleInfo", Vtable = 0x2C2DFF0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSEventSimpleInfo
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x28)] public byte Unk_28;
    [FieldOffset(0x2C)] public float Unk_2C;
    [FieldOffset(0x30)] public byte Unk_30;
    [FieldOffset(0x31)] public byte Unk_31;
}
