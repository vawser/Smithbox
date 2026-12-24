using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSoundImp points to at 0x248. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSSoundImp+248")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x16F0)]
public unsafe struct CSSound_248
{
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0x9)] public byte Unk_9;
    [FieldOffset(0xA)] public byte Unk_A;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x10)] public float Unk_10;
    [FieldOffset(0x14)] public float Unk_14;
    [FieldOffset(0x18)] public float Unk_18;
    [FieldOffset(0x20)] public float Unk_20;
    [FieldOffset(0x24)] public float Unk_24;
    [FieldOffset(0x28)] public float Unk_28;
    [FieldOffset(0x2C)] public float Unk_2C;
    [FieldOffset(0x30)] public Vector4 Unk_30;
    [FieldOffset(0x40)] public float Unk_40;
    [FieldOffset(0x48)] public float Unk_48;
    [FieldOffset(0x7C)] public float Unk_7C;
    [FieldOffset(0x80)] public uint Unk_80;
    [FieldOffset(0x84)] public uint Unk_84;
    [FieldOffset(0x88)] public uint Unk_88;
    [FieldOffset(0x8C)] public uint Unk_8C;
    [FieldOffset(0x90)] public float Unk_90;
    [FieldOffset(0x94)] public float Unk_94;
    [FieldOffset(0x98)] public float Unk_98;
    [FieldOffset(0x9C)] public uint Unk_9C;
    [FieldOffset(0xA0)] public float Unk_A0;
    [FieldOffset(0xA4)] public float Unk_A4;
    [FieldOffset(0xA8)] public float Unk_A8;
    [FieldOffset(0xAC)] public float Unk_AC;
    [FieldOffset(0xB0)] public float Unk_B0;
    [FieldOffset(0xB4)] public float Unk_B4;
    [FieldOffset(0xB8)] public float Unk_B8;
    [FieldOffset(0xE0)] public uint Unk_E0;
    [FieldOffset(0x16C0)] public uint Unk_16C0;
    [FieldOffset(0x16C4)] public uint Unk_16C4;
    [FieldOffset(0x16D0)] public ulong Unk_16D0;
    [FieldOffset(0x16D8)] public ulong Unk_16D8;
    [FieldOffset(0x16E0)] public float Unk_16E0;
    [FieldOffset(0x16E4)] public float Unk_16E4;
    [FieldOffset(0x16E8)] public float Unk_16E8;
    [FieldOffset(0x16EC)] public float Unk_16EC;
}
