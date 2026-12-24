using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXMotionBlurFilter</summary>
[GameClass("GXBS::GXMotionBlurFilter", Vtable = 0x324C778, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct GXMotionBlurFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public byte Unk_188;

    [FieldOffset(0x18C)]
    public byte Unk_18C;

    [FieldOffset(0x1A4)]
    public float Unk_1A4;

    [FieldOffset(0x1B5)]
    public byte Unk_1B5;

    [FieldOffset(0x1B6)]
    public byte Unk_1B6;

    [FieldOffset(0x1B7)]
    public byte Unk_1B7;

    [FieldOffset(0x1C8)]
    public byte Unk_1C8;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;
}
