using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSNetManImp points to at 0xA8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSNetManImp+A8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x109)]
public unsafe struct CSNetMan_A8
{
    [FieldOffset(0x0)] public byte Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x38)] public Vector4 Unk_38;
    [FieldOffset(0x48)] public Vector4 Unk_48;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public uint Unk_A0;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xE0)] public uint Unk_E0;
    [FieldOffset(0x108)] public byte Unk_108;
}
