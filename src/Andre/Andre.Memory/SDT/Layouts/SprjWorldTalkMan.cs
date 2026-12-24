using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldTalkManImpl</summary>
[GameClass("NS_SPRJ::SprjWorldTalkManImpl", Vtable = 0x2BD4870, Size = 0x2190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2190)]
public unsafe struct SprjWorldTalkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x20E0)]
    public byte Unk_20E0;

    [FieldOffset(0x20E4)]
    public uint Unk_20E4;

    [FieldOffset(0x20E8)]
    public byte Unk_20E8;

    [FieldOffset(0x20E9)]
    public byte Unk_20E9;

    [FieldOffset(0x20EC)]
    public uint Unk_20EC;

    [FieldOffset(0x20F0)]
    public uint Unk_20F0;

    [FieldOffset(0x20F4)]
    public uint Unk_20F4;

    [FieldOffset(0x20F8)]
    public uint Unk_20F8;

    [FieldOffset(0x2100)]
    public float Unk_2100;

    [FieldOffset(0x2104)]
    public float Unk_2104;

    [FieldOffset(0x2108)]
    public float Unk_2108;

    [FieldOffset(0x210C)]
    public float Unk_210C;

    [FieldOffset(0x2110)]
    public float Unk_2110;

    [FieldOffset(0x2114)]
    public float Unk_2114;

    [FieldOffset(0x2118)]
    public float Unk_2118;

    [FieldOffset(0x211C)]
    public ulong Unk_211C;

    [FieldOffset(0x2124)]
    public byte Unk_2124;

    [FieldOffset(0x2130)]
    public Vector4 Unk_2130;

    [FieldOffset(0x2144)]
    public byte Unk_2144;

    [FieldOffset(0x2150)]
    public SprjEventTurnCtrl* EventTurnCtrl;

    [FieldOffset(0x2158)]
    public ulong Unk_2158;

    [FieldOffset(0x2160)]
    public ulong Unk_2160;

    [FieldOffset(0x2169)]
    public byte Unk_2169;

    [FieldOffset(0x216A)]
    public byte Unk_216A;

    [FieldOffset(0x216C)]
    public uint Unk_216C;

    [FieldOffset(0x2170)]
    public byte Unk_2170;

    [FieldOffset(0x2172)]
    public byte Unk_2172;

    [FieldOffset(0x2178)]
    public SprjWorldTalkMan_2178* Unk_2178;

    [FieldOffset(0x2184)]
    public float Unk_2184;

    [FieldOffset(0x2188)]
    public float Unk_2188;
}
