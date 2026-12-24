using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSSfx. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSSfx")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x264)]
public unsafe struct CSSfx
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB1)]
    public byte Unk_B1;

    [FieldOffset(0xB2)]
    public byte Unk_B2;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public byte Unk_188;

    [FieldOffset(0x1D2)]
    public byte Unk_1D2;

    [FieldOffset(0x1D5)]
    public byte Unk_1D5;

    [FieldOffset(0x1DC)]
    public float Unk_1DC;

    [FieldOffset(0x210)]
    public Vector4 Unk_210;

    [FieldOffset(0x220)]
    public uint Unk_220;

    [FieldOffset(0x224)]
    public uint Unk_224;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x25C)]
    public float Unk_25C;

    [FieldOffset(0x260)]
    public float Unk_260;
}
