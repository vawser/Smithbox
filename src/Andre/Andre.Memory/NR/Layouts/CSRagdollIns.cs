using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRagdollIns</summary>
[GameClass("CS::CSRagdollIns", Vtable = 0x2C9F160, Size = 0x2A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A0)]
public unsafe struct CSRagdollIns
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ushort Unk_8;
    [FieldOffset(0xA)] public ushort Unk_A;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public CSPhysicsAppendData PhysicsAppendData;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xE8)] public uint Unk_E8;
    [FieldOffset(0xF0)] public byte Unk_F0;
    [FieldOffset(0xF8)] public ulong Unk_F8;
    [FieldOffset(0x100)] public uint Unk_100;
    [FieldOffset(0x114)] public byte Unk_114;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x1F4)] public uint Unk_1F4;
    [FieldOffset(0x1FC)] public byte Unk_1FC;
    [FieldOffset(0x200)] public ulong Unk_200;
    [FieldOffset(0x210)] public Vector4 Unk_210;
    [FieldOffset(0x220)] public Vector4 Unk_220;
    [FieldOffset(0x230)] public Vector4 Unk_230;
    [FieldOffset(0x240)] public Vector4 Unk_240;
    [FieldOffset(0x250)] public byte Unk_250;
    [FieldOffset(0x251)] public byte Unk_251;
    [FieldOffset(0x252)] public byte Unk_252;
    [FieldOffset(0x254)] public byte Unk_254;
    [FieldOffset(0x255)] public byte Unk_255;
    [FieldOffset(0x258)] public ulong Unk_258;
    [FieldOffset(0x260)] public ulong Unk_260;
    [FieldOffset(0x268)] public uint Unk_268;
    [FieldOffset(0x270)] public uint Unk_270;
}
