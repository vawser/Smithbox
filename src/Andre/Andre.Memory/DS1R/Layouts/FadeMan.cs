using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FadeMan</summary>
[GameClass("NS_FRPG::FadeMan", Vtable = 0x13C4038, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct FadeMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    [FieldOffset(0x30)]
    public float Unk_30;

    [FieldOffset(0x34)]
    public ushort Unk_34;

    [FieldOffset(0x160)]
    public Vector4 Unk_160;

    [FieldOffset(0x170)]
    public ulong Unk_170;
}
