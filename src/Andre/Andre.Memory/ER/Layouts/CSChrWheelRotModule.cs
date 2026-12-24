using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrWheelRotModule</summary>
[GameClass("CS::CSChrWheelRotModule", Vtable = 0x2A41840, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSChrWheelRotModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
}
