using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPairAnimManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPairAnimManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x179)]
public unsafe struct CSPairAnimManager
{
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public float Unk_60;
    [FieldOffset(0x64)] public float Unk_64;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xDC)] public byte Unk_DC;
    [FieldOffset(0xDD)] public byte Unk_DD;
    [FieldOffset(0xE0)] public Vector4 Unk_E0;
    [FieldOffset(0xF0)] public uint Unk_F0;
    [FieldOffset(0xF4)] public uint Unk_F4;
    [FieldOffset(0x170)] public uint Unk_170;
    [FieldOffset(0x178)] public byte Unk_178;
}
