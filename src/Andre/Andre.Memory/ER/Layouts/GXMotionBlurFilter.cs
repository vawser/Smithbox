using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXMotionBlurFilter</summary>
[GameClass("GXBS::GXMotionBlurFilter", Vtable = 0x3038128, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct GXMotionBlurFilter
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x170)] public ulong Unk_170;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x188)] public ulong Unk_188;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x1B4)] public float Unk_1B4;
    [FieldOffset(0x1C5)] public byte Unk_1C5;
    [FieldOffset(0x1C6)] public byte Unk_1C6;
    [FieldOffset(0x1C7)] public byte Unk_1C7;
    [FieldOffset(0x1D8)] public byte Unk_1D8;
}
