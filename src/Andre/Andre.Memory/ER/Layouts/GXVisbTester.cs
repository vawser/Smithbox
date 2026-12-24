using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXVisbTester</summary>
[GameClass("GXSG::GXVisbTester", Vtable = 0x2F17D58, Size = 0x340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x340)]
public unsafe struct GXVisbTester
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public GXSgEntity GXSgEntity;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ushort Unk_A8;

    [FieldOffset(0xAA)]
    public byte Unk_AA;

    [FieldOffset(0x106)]
    public byte Unk_106;

    [FieldOffset(0x107)]
    public byte Unk_107;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x17F)]
    public byte Unk_17F;

    [FieldOffset(0x184)]
    public float Unk_184;

    [FieldOffset(0x188)]
    public float Unk_188;

    [FieldOffset(0x18C)]
    public float Unk_18C;

    [FieldOffset(0x1A0)]
    public Vector4 Unk_1A0;

    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    [FieldOffset(0x308)]
    public ulong Unk_308;

    [FieldOffset(0x310)]
    public ulong Unk_310;

    [FieldOffset(0x318)]
    public ulong Unk_318;

    [FieldOffset(0x330)]
    public ulong Unk_330;
}
