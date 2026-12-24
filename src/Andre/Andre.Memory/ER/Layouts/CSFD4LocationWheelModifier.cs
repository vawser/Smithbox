using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationWheelModifier</summary>
[GameClass("CS::CSFD4LocationWheelModifier", Vtable = 0x2B72F90, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSFD4LocationWheelModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x90)]
    public Vector4 Unk_90;

    [FieldOffset(0xA0)]
    public Vector4 Unk_A0;

    [FieldOffset(0xB0)]
    public Vector4 Unk_B0;

    [FieldOffset(0xC0)]
    public Vector4 Unk_C0;

    [FieldOffset(0xD0)]
    public byte Unk_D0;
}
