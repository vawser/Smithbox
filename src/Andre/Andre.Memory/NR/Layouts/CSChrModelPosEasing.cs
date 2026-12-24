using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrModelPosEasing</summary>
[GameClass("CS::CSChrModelPosEasing", Vtable = 0x2C0B248, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrModelPosEasing
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x40)]
    public float Unk_40;

    [FieldOffset(0x60)]
    public byte Unk_60;
}
