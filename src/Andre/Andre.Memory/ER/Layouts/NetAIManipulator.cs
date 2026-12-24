using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetAIManipulator</summary>
[GameClass("CS::NetAIManipulator", Vtable = 0x2A2F868, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct NetAIManipulator
{
    [FieldOffset(0x0)] public ChrManipulator Base;
    [FieldOffset(0xC0)] public float Unk_C0;
    [FieldOffset(0xC4)] public float Unk_C4;
    [FieldOffset(0xC8)] public float Unk_C8;
    [FieldOffset(0xCC)] public float Unk_CC;
    [FieldOffset(0xD0)] public Vector4 Unk_D0;
    [FieldOffset(0xE0)] public Vector4 Unk_E0;
    [FieldOffset(0xF0)] public Vector4 Unk_F0;
    [FieldOffset(0x100)] public byte Unk_100;
    [FieldOffset(0x101)] public byte Unk_101;
    [FieldOffset(0x104)] public float Unk_104;
    [FieldOffset(0x1B0)] public byte Unk_1B0;
    [FieldOffset(0x1C0)] public Vector4 Unk_1C0;
    [FieldOffset(0x1D0)] public uint Unk_1D0;
    [FieldOffset(0x1D4)] public uint Unk_1D4;
    [FieldOffset(0x1D8)] public uint Unk_1D8;
    [FieldOffset(0x1DC)] public byte Unk_1DC;
    [FieldOffset(0x1DE)] public byte Unk_1DE;
}
