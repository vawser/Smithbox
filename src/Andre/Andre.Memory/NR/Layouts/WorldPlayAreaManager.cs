using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldPlayAreaManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldPlayAreaManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4D0)]
public unsafe struct WorldPlayAreaManager
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x2C)] public byte Unk_2C;
    [FieldOffset(0xF8)] public ulong Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x110)] public ulong Unk_110;
    [FieldOffset(0x11C)] public float Unk_11C;
    [FieldOffset(0x130)] public byte Unk_130;
    [FieldOffset(0x131)] public byte Unk_131;
    [FieldOffset(0x132)] public byte Unk_132;
    [FieldOffset(0x140)] public byte Unk_140;
    [FieldOffset(0x144)] public byte Unk_144;
    [FieldOffset(0x154)] public byte Unk_154;
    [FieldOffset(0x156)] public byte Unk_156;
    [FieldOffset(0x159)] public byte Unk_159;
    [FieldOffset(0x15A)] public byte Unk_15A;
    [FieldOffset(0x15E)] public byte Unk_15E;
    [FieldOffset(0x160)] public byte Unk_160;
    [FieldOffset(0x162)] public byte Unk_162;
    [FieldOffset(0x250)] public float Unk_250;
    [FieldOffset(0x258)] public float Unk_258;
    [FieldOffset(0x260)] public float Unk_260;
    [FieldOffset(0x264)] public Vector4 Unk_264;
    [FieldOffset(0x274)] public Vector4 Unk_274;
    [FieldOffset(0x28C)] public uint Unk_28C;
    [FieldOffset(0x2B8)] public ulong Unk_2B8;
    [FieldOffset(0x2C0)] public uint Unk_2C0;
    [FieldOffset(0x2F8)] public uint Unk_2F8;
    [FieldOffset(0x304)] public uint Unk_304;
    [FieldOffset(0x368)] public ulong Unk_368;
    [FieldOffset(0x370)] public ulong Unk_370;
    [FieldOffset(0x390)] public CSFD4LocationMtx44Entity* CSFD4LocationMtx44Entity;
    [FieldOffset(0x398)] public CSFD4LocationMtx44Entity* CSFD4LocationMtx44Entity_398;
    [FieldOffset(0x3A8)] public byte Unk_3A8;
    [FieldOffset(0x3B8)] public ulong Unk_3B8;
    [FieldOffset(0x3C0)] public ulong Unk_3C0;
    [FieldOffset(0x3D8)] public float Unk_3D8;
    [FieldOffset(0x408)] public ulong Unk_408;
    [FieldOffset(0x410)] public ulong Unk_410;
    [FieldOffset(0x440)] public ulong Unk_440;
    [FieldOffset(0x478)] public ulong Unk_478;
    [FieldOffset(0x480)] public ulong Unk_480;
    [FieldOffset(0x488)] public ulong Unk_488;
    [FieldOffset(0x498)] public ulong Unk_498;
    [FieldOffset(0x4A0)] public ulong Unk_4A0;
    [FieldOffset(0x4A8)] public ulong Unk_4A8;
    [FieldOffset(0x4BC)] public uint Unk_4BC;
    [FieldOffset(0x4C8)] public ulong Unk_4C8;
}
