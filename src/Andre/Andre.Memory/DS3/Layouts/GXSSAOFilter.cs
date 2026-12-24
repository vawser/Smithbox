using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXSSAOFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXSSAOFilter", Vtable = 0x3D5CED8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x290)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0xB0)]
    public GXRenderToTexture GXRenderToTexture_B0;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x15C)]
    public float Unk_15C;

    [FieldOffset(0x160)]
    public byte Unk_160;

    [FieldOffset(0x161)]
    public ushort Unk_161;

    [FieldOffset(0x164)]
    public float Unk_164;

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
    public ulong Unk_184;

    [FieldOffset(0x190)]
    public byte Unk_190;

    [FieldOffset(0x194)]
    public float Unk_194;

    [FieldOffset(0x198)]
    public float Unk_198;

    [FieldOffset(0x19C)]
    public float Unk_19C;

    [FieldOffset(0x224)]
    public uint Unk_224;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x288)]
    public ulong Unk_288;
}
