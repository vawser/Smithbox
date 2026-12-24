using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventSosSignCtrl</summary>
[GameClass("CS::CSEventSosSignCtrl", Vtable = 0x2A7A448, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSEventSosSignCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0x10)] public float Unk_10;
    [FieldOffset(0x14)] public float Unk_14;
    [FieldOffset(0x18)] public float Unk_18;
    [FieldOffset(0x20)] public float Unk_20;
    [FieldOffset(0x28)] public byte Unk_28;
    [FieldOffset(0x2A)] public byte Unk_2A;
    [FieldOffset(0x2B)] public byte Unk_2B;
    [FieldOffset(0x2C)] public byte Unk_2C;
    [FieldOffset(0x48)] public ulong Unk_48;
}
