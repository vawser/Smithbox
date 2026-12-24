using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXSeaWaveRenderer</summary>
[GameClass("GXSR::GXSeaWaveRenderer", Vtable = 0x3D5D5C8, Size = 0xC580)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC580)]
public unsafe struct GXSeaWaveRenderer
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public GXFftDisplacementTexture GXFftDisplacementTexture;
    [FieldOffset(0xC140)] public ulong Unk_C140;
    [FieldOffset(0xC148)] public ulong Unk_C148;
    [FieldOffset(0xC534)] public float Unk_C534;
    [FieldOffset(0xC540)] public byte Unk_C540;
    [FieldOffset(0xC548)] public ulong Unk_C548;
}
