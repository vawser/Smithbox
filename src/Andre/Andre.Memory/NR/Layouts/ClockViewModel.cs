using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ClockViewModel</summary>
[GameClass("CS::ClockViewModel", Vtable = 0x2C47608, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct ClockViewModel
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x3C)] public float Unk_3C;
    [FieldOffset(0x44)] public byte Unk_44;
    [FieldOffset(0x4C)] public float Unk_4C;
    [FieldOffset(0x50)] public float Unk_50;
    [FieldOffset(0x54)] public float Unk_54;
    [FieldOffset(0x58)] public float Unk_58;
    [FieldOffset(0x60)] public float Unk_60;
    [FieldOffset(0x68)] public byte Unk_68;
}
