using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0x13A60. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+13A60")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct GXRenderingSystem_13A60
{
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0x9)] public byte Unk_9;
    [FieldOffset(0xA)] public byte Unk_A;
    [FieldOffset(0xB)] public byte Unk_B;
    [FieldOffset(0xC)] public byte Unk_C;
    [FieldOffset(0xD)] public byte Unk_D;
    [FieldOffset(0xE)] public byte Unk_E;
    [FieldOffset(0xF)] public byte Unk_F;
    [FieldOffset(0x10)] public byte Unk_10;
    [FieldOffset(0x14)] public byte Unk_14;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x1C)] public uint Unk_1C;
    [FieldOffset(0x20)] public Vector4 Unk_20;
    [FieldOffset(0x34)] public Vector4 Unk_34;
    [FieldOffset(0x44)] public uint Unk_44;
    [FieldOffset(0x48)] public uint Unk_48;
    [FieldOffset(0x4C)] public uint Unk_4C;
    [FieldOffset(0x54)] public byte Unk_54;
    [FieldOffset(0x55)] public byte Unk_55;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x5C)] public Vector4 Unk_5C;
    [FieldOffset(0x6C)] public Vector4 Unk_6C;
    [FieldOffset(0x80)] public float Unk_80;
    [FieldOffset(0x84)] public byte Unk_84;
    [FieldOffset(0x88)] public byte Unk_88;
    [FieldOffset(0x89)] public byte Unk_89;
    [FieldOffset(0x8A)] public byte Unk_8A;
    [FieldOffset(0xA4)] public byte Unk_A4;
    [FieldOffset(0xA5)] public ushort Unk_A5;
    [FieldOffset(0xA7)] public byte Unk_A7;
    [FieldOffset(0xA8)] public byte Unk_A8;
    [FieldOffset(0xA9)] public byte Unk_A9;
    [FieldOffset(0xAC)] public uint Unk_AC;
    [FieldOffset(0xB0)] public float Unk_B0;
    [FieldOffset(0xB4)] public uint Unk_B4;
    [FieldOffset(0xB8)] public Vector4 Unk_B8;
    [FieldOffset(0xC8)] public uint Unk_C8;
    [FieldOffset(0xCC)] public Vector4 Unk_CC;
    [FieldOffset(0xE4)] public float Unk_E4;
}
