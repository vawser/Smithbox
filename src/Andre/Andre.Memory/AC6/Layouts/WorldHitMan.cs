using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>WorldHitMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("WorldHitMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30F0)]
public unsafe struct WorldHitMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x2E80)]
    public ulong Unk_2E80;

    [FieldOffset(0x2FD0)]
    public int Unk_2FD0;

    [FieldOffset(0x3020)]
    public Vector4 Unk_3020;

    [FieldOffset(0x3030)]
    public Vector4 Unk_3030;

    [FieldOffset(0x3040)]
    public byte Unk_3040;

    [FieldOffset(0x3060)]
    public ulong Unk_3060;

    [FieldOffset(0x3068)]
    public ulong Unk_3068;

    [FieldOffset(0x30D0)]
    public ulong Unk_30D0;

    [FieldOffset(0x30E8)]
    public ulong Unk_30E8;
}
