using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0x13A68. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+13A68")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21C)]
public unsafe struct GXRenderingSystem_13A68
{
    [FieldOffset(0x30)] public byte Unk_30;
    [FieldOffset(0x34)] public byte Unk_34;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x60)] public float Unk_60;
    [FieldOffset(0x78)] public float Unk_78;
    [FieldOffset(0x90)] public float Unk_90;
    [FieldOffset(0xA8)] public float Unk_A8;
    [FieldOffset(0xC0)] public float Unk_C0;
    [FieldOffset(0xD8)] public float Unk_D8;
    [FieldOffset(0xF0)] public float Unk_F0;
    [FieldOffset(0x108)] public float Unk_108;
    [FieldOffset(0x150)] public float Unk_150;
    [FieldOffset(0x180)] public float Unk_180;
    [FieldOffset(0x198)] public float Unk_198;
    [FieldOffset(0x1B0)] public float Unk_1B0;
    [FieldOffset(0x218)] public uint Unk_218;
}
