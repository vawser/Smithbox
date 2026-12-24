using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRemoMan</summary>
[GameClass("NS_SPRJ::SprjRemoMan", Vtable = 0x2B3F9A8, Size = 0x1D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D0)]
public unsafe struct SprjRemoMan
{
    [FieldOffset(0x0)]
    public SprjStepLocal_SprjRemoMan Base;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Points to a NS_SPRJ::SprjRemoFactory</summary>
    [FieldOffset(0xD8)]
    public nint RemoFactory;

    [FieldOffset(0xE0)]
    public nint Unk_E0;

    [FieldOffset(0xF0)]
    public Vector4 Unk_F0;

    [FieldOffset(0x100)]
    public Vector4 Unk_100;

    [FieldOffset(0x110)]
    public Vector4 Unk_110;

    [FieldOffset(0x120)]
    public Vector4 Unk_120;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x144)]
    public uint Unk_144;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    /// <summary>Points to a NS_SPRJ::CSRemoPreviewCtrl</summary>
    [FieldOffset(0x1C0)]
    public nint RemoPreviewCtrl;
}
