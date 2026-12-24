using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGeomManImp</summary>
[GameClass("CS::CSWorldGeomManImp", Vtable = 0x2C33C90, Size = 0x450)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x450)]
public unsafe struct CSWorldGeomMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public CSWorldGeomMan_30* Unk_30;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x90)] public Vector4 Unk_90;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public byte Unk_C8;
    [FieldOffset(0xC9)] public byte Unk_C9;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0xF0)] public byte Unk_F0;
    [FieldOffset(0xF8)] public ulong Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x12A)] public ushort Unk_12A;
    [FieldOffset(0x13C)] public uint Unk_13C;
    [FieldOffset(0x140)] public byte Unk_140;
    [FieldOffset(0x144)] public uint Unk_144;
    [FieldOffset(0x14C)] public uint Unk_14C;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x170)] public ulong Unk_170;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x188)] public ulong Unk_188;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x198)] public uint Unk_198;
    [FieldOffset(0x19C)] public uint Unk_19C;
    [FieldOffset(0x1A0)] public uint Unk_1A0;
    [FieldOffset(0x1A4)] public byte Unk_1A4;
    [FieldOffset(0x1A8)] public uint Unk_1A8;
    [FieldOffset(0x1AE)] public byte Unk_1AE;
    [FieldOffset(0x200)] public CSWorldGeomMan_200* Unk_200;
    [FieldOffset(0x208)] public CSWorldBlockGeomUpdaterMT* WorldBlockGeomUpdaterMT;
    [FieldOffset(0x210)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0x238)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_238;
    [FieldOffset(0x263)] public byte Unk_263;
    [FieldOffset(0x266)] public byte Unk_266;
    [FieldOffset(0x267)] public byte Unk_267;
    [FieldOffset(0x278)] public ulong Unk_278;
    [FieldOffset(0x280)] public ulong Unk_280;
    [FieldOffset(0x288)] public ulong Unk_288;
    [FieldOffset(0x298)] public ulong Unk_298;
    [FieldOffset(0x2F8)] public ulong Unk_2F8;
    [FieldOffset(0x300)] public ulong Unk_300;
    [FieldOffset(0x318)] public ulong Unk_318;
    [FieldOffset(0x320)] public ulong Unk_320;
    [FieldOffset(0x3C8)] public ulong Unk_3C8;
    [FieldOffset(0x3D0)] public ulong Unk_3D0;
    [FieldOffset(0x3D8)] public ulong Unk_3D8;
    [FieldOffset(0x3E8)] public ulong Unk_3E8;
    [FieldOffset(0x3F0)] public ulong Unk_3F0;
    [FieldOffset(0x3F8)] public ulong Unk_3F8;
    [FieldOffset(0x400)] public uint Unk_400;
    [FieldOffset(0x410)] public Vector4 Unk_410;
    [FieldOffset(0x420)] public uint Unk_420;
    [FieldOffset(0x424)] public uint Unk_424;
    [FieldOffset(0x428)] public ulong Unk_428;
    [FieldOffset(0x430)] public uint Unk_430;
    [FieldOffset(0x434)] public float Unk_434;
    [FieldOffset(0x448)] public uint Unk_448;
    [FieldOffset(0x44C)] public uint Unk_44C;
}
