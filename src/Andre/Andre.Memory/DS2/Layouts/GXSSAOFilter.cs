using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GXSSAOFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSSAOFilter", Vtable = 0xF5A694)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD1)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x84)]
    public float Unk_84;

    [FieldOffset(0x8C)]
    public float Unk_8C;

    [FieldOffset(0x94)]
    public float Unk_94;

    [FieldOffset(0x98)]
    public float Unk_98;

    [FieldOffset(0x9C)]
    public float Unk_9C;

    [FieldOffset(0xA0)]
    public float Unk_A0;

    [FieldOffset(0xA4)]
    public float Unk_A4;

    [FieldOffset(0xA8)]
    public float Unk_A8;

    [FieldOffset(0xAC)]
    public float Unk_AC;

    [FieldOffset(0xB0)]
    public float Unk_B0;

    [FieldOffset(0xB4)]
    public float Unk_B4;

    [FieldOffset(0xB8)]
    public float Unk_B8;

    [FieldOffset(0xBC)]
    public float Unk_BC;

    [FieldOffset(0xC0)]
    public float Unk_C0;

    [FieldOffset(0xC4)]
    public float Unk_C4;

    [FieldOffset(0xC8)]
    public float Unk_C8;

    [FieldOffset(0xCC)]
    public float Unk_CC;

    [FieldOffset(0xD0)]
    public byte Unk_D0;
}
