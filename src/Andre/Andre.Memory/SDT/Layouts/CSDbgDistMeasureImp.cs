using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDbgDistMeasureImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSDbgDistMeasureImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA7)]
public unsafe struct CSDbgDistMeasureImp
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x80)]
    public byte Unk_80;

    [FieldOffset(0x90)]
    public Vector4 Unk_90;

    [FieldOffset(0xA0)]
    public float Unk_A0;

    [FieldOffset(0xA4)]
    public byte Unk_A4;

    [FieldOffset(0xA5)]
    public byte Unk_A5;

    [FieldOffset(0xA6)]
    public byte Unk_A6;
}
