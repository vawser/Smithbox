using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBlockMap</summary>
[GameClass("CS::WorldBlockMap", Vtable = 0x2A947C0, Size = 0x220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
public unsafe struct WorldBlockMap
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x1C)] public byte Unk_1C;
    [FieldOffset(0x1D)] public byte Unk_1D;
    [FieldOffset(0x1F)] public byte Unk_1F;
    [FieldOffset(0x21)] public byte Unk_21;
    [FieldOffset(0x22)] public byte Unk_22;
    [FieldOffset(0x28)] public Vector4 Unk_28;
    [FieldOffset(0x38)] public Vector4 Unk_38;
    [FieldOffset(0x48)] public Vector4 Unk_48;
    [FieldOffset(0x58)] public Vector4 Unk_58;
    [FieldOffset(0x68)] public Vector4 Unk_68;
    [FieldOffset(0x78)] public Vector4 Unk_78;
    [FieldOffset(0x88)] public Vector4 Unk_88;
    [FieldOffset(0x98)] public Vector4 Unk_98;
    [FieldOffset(0xA8)] public Vector4 Unk_A8;
    [FieldOffset(0xB8)] public Vector4 Unk_B8;
    [FieldOffset(0xC8)] public Vector4 Unk_C8;
    [FieldOffset(0xD8)] public Vector4 Unk_D8;
    [FieldOffset(0xE8)] public uint Unk_E8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0xF8)] public uint Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x110)] public CSGrowableNodePool_MapIns GrowableNodePool_MapIns;
    [FieldOffset(0x140)] public uint Unk_140;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x170)] public ulong Unk_170;
    [FieldOffset(0x17C)] public uint Unk_17C;
    [FieldOffset(0x181)] public byte Unk_181;
    [FieldOffset(0x188)] public ulong Unk_188;
    [FieldOffset(0x198)] public ulong Unk_198;
    [FieldOffset(0x1A0)] public ulong Unk_1A0;
    [FieldOffset(0x1A8)] public ulong Unk_1A8;
    [FieldOffset(0x1C0)] public ulong Unk_1C0;
    [FieldOffset(0x1C8)] public ulong Unk_1C8;
    [FieldOffset(0x1D8)] public ulong Unk_1D8;
    [FieldOffset(0x1E0)] public ulong Unk_1E0;
    [FieldOffset(0x1F3)] public byte Unk_1F3;
}
