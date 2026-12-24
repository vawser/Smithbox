using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXSSAOFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXSSAOFilter", Vtable = 0x324CEF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A8)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x98)]
    public GXRenderToTexture GXRenderToTexture_98;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x164)]
    public byte Unk_164;

    [FieldOffset(0x165)]
    public ushort Unk_165;

    [FieldOffset(0x168)]
    public float Unk_168;

    [FieldOffset(0x16C)]
    public float Unk_16C;

    [FieldOffset(0x170)]
    public float Unk_170;

    [FieldOffset(0x174)]
    public float Unk_174;

    [FieldOffset(0x178)]
    public float Unk_178;

    [FieldOffset(0x17C)]
    public float Unk_17C;

    [FieldOffset(0x180)]
    public float Unk_180;

    [FieldOffset(0x184)]
    public float Unk_184;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x194)]
    public byte Unk_194;

    [FieldOffset(0x198)]
    public float Unk_198;

    [FieldOffset(0x19C)]
    public float Unk_19C;

    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    [FieldOffset(0x234)]
    public uint Unk_234;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x298)]
    public ulong Unk_298;

    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;
}
