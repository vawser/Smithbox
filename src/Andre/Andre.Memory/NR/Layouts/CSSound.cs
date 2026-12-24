using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSoundImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSSoundImp", Vtable = 0x2CB6528)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x506)]
public unsafe struct CSSound
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA8)] public DLNonCopyable DLNonCopyable;
    [FieldOffset(0x1F8)] public ulong Unk_1F8;
    [FieldOffset(0x208)] public ulong Unk_208;
    [FieldOffset(0x210)] public ulong Unk_210;
    [FieldOffset(0x218)] public ulong Unk_218;
    [FieldOffset(0x220)] public ulong Unk_220;
    [FieldOffset(0x228)] public ulong Unk_228;
    [FieldOffset(0x260)] public float Unk_260;
    [FieldOffset(0x264)] public float Unk_264;
    [FieldOffset(0x268)] public ulong Unk_268;
    [FieldOffset(0x270)] public ulong Unk_270;
    [FieldOffset(0x278)] public ulong Unk_278;
    [FieldOffset(0x280)] public Vector4 Unk_280;
    [FieldOffset(0x290)] public byte Unk_290;
    [FieldOffset(0x2A0)] public ulong Unk_2A0;
    [FieldOffset(0x2A8)] public ulong Unk_2A8;
    [FieldOffset(0x2B0)] public short Unk_2B0;
    [FieldOffset(0x2B4)] public uint Unk_2B4;
    [FieldOffset(0x2C8)] public uint Unk_2C8;
    [FieldOffset(0x2D0)] public byte Unk_2D0;
    [FieldOffset(0x2D2)] public byte Unk_2D2;
    [FieldOffset(0x2D4)] public uint Unk_2D4;
    [FieldOffset(0x2D8)] public byte Unk_2D8;
    [FieldOffset(0x2E0)] public ulong Unk_2E0;
    [FieldOffset(0x2E8)] public ulong Unk_2E8;
    [FieldOffset(0x2F0)] public ulong Unk_2F0;
    [FieldOffset(0x2F8)] public ulong Unk_2F8;
    [FieldOffset(0x300)] public byte Unk_300;
    [FieldOffset(0x304)] public float Unk_304;
    [FieldOffset(0x308)] public byte Unk_308;
    [FieldOffset(0x310)] public ulong Unk_310;
    [FieldOffset(0x318)] public ulong Unk_318;
    [FieldOffset(0x320)] public float Unk_320;
    [FieldOffset(0x324)] public float Unk_324;
    [FieldOffset(0x328)] public float Unk_328;
    [FieldOffset(0x32C)] public float Unk_32C;
    [FieldOffset(0x330)] public float Unk_330;
    [FieldOffset(0x334)] public float Unk_334;
    [FieldOffset(0x338)] public float Unk_338;
    [FieldOffset(0x33C)] public float Unk_33C;
    [FieldOffset(0x350)] public float Unk_350;
    [FieldOffset(0x358)] public ulong Unk_358;
    [FieldOffset(0x360)] public ulong Unk_360;
    [FieldOffset(0x368)] public ulong Unk_368;
    [FieldOffset(0x370)] public byte Unk_370;
    [FieldOffset(0x378)] public ulong Unk_378;
    [FieldOffset(0x388)] public ulong Unk_388;
    [FieldOffset(0x390)] public ulong Unk_390;
    [FieldOffset(0x398)] public ulong Unk_398;
    [FieldOffset(0x3A0)] public byte Unk_3A0;
    [FieldOffset(0x3A2)] public byte Unk_3A2;
    [FieldOffset(0x3A8)] public DLNonCopyable DLNonCopyable_3A8;
    [FieldOffset(0x504)] public ushort Unk_504;
}
