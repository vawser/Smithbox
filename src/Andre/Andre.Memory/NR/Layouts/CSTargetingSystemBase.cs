using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetingSystemBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTargetingSystemBase", Vtable = 0x2C04E58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10A)]
public unsafe struct CSTargetingSystemBase
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public CSTargetSearchSys TargetSearchSys;
    [FieldOffset(0xC8)] public float Unk_C8;
    [FieldOffset(0xCC)] public uint Unk_CC;
    [FieldOffset(0xD0)] public byte Unk_D0;
    [FieldOffset(0xD1)] public byte Unk_D1;
    [FieldOffset(0xD2)] public byte Unk_D2;
    [FieldOffset(0xD3)] public byte Unk_D3;
    [FieldOffset(0xD4)] public byte Unk_D4;
    [FieldOffset(0xDC)] public uint Unk_DC;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xF0)] public Vector4 Unk_F0;
    [FieldOffset(0x100)] public float Unk_100;
    [FieldOffset(0x104)] public ushort Unk_104;
    [FieldOffset(0x106)] public byte Unk_106;
    [FieldOffset(0x107)] public byte Unk_107;
    [FieldOffset(0x108)] public ushort Unk_108;
}
