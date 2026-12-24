using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>MoWwiseMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("MoWwiseMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5F4)]
public unsafe struct MoWwiseMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x250)]
    public byte Unk_250;

    [FieldOffset(0x251)]
    public byte Unk_251;

    [FieldOffset(0x252)]
    public byte Unk_252;

    [FieldOffset(0x2B0)]
    public Vector4 Unk_2B0;

    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    [FieldOffset(0x338)]
    public uint Unk_338;

    [FieldOffset(0x350)]
    public byte Unk_350;

    [FieldOffset(0x360)]
    public Vector4 Unk_360;

    [FieldOffset(0x370)]
    public uint Unk_370;

    [FieldOffset(0x408)]
    public float Unk_408;

    [FieldOffset(0x40C)]
    public float Unk_40C;

    [FieldOffset(0x410)]
    public byte Unk_410;

    [FieldOffset(0x414)]
    public uint Unk_414;

    [FieldOffset(0x418)]
    public uint Unk_418;

    [FieldOffset(0x428)]
    public ulong Unk_428;

    [FieldOffset(0x430)]
    public ulong Unk_430;

    [FieldOffset(0x440)]
    public byte Unk_440;

    [FieldOffset(0x4D8)]
    public byte Unk_4D8;

    [FieldOffset(0x5F0)]
    public uint Unk_5F0;
}
