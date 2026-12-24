using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXSSAOFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSSAOFilter", Vtable = 0x11DFC70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A8)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public uint Unk_18;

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
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0xF8)]
    public uint Unk_F8;

    [FieldOffset(0x100)]
    public GXRenderToTexture GXRenderToTexture_100;

    [FieldOffset(0x198)]
    public float Unk_198;

    [FieldOffset(0x1A0)]
    public uint Unk_1A0;

    [FieldOffset(0x1A4)]
    public float Unk_1A4;

    [FieldOffset(0x1AC)]
    public float Unk_1AC;

    [FieldOffset(0x1B0)]
    public float Unk_1B0;

    [FieldOffset(0x1B4)]
    public float Unk_1B4;

    [FieldOffset(0x1B8)]
    public float Unk_1B8;

    [FieldOffset(0x1BC)]
    public float Unk_1BC;

    [FieldOffset(0x1C0)]
    public float Unk_1C0;

    [FieldOffset(0x1C4)]
    public float Unk_1C4;

    [FieldOffset(0x1C8)]
    public float Unk_1C8;

    [FieldOffset(0x1CC)]
    public float Unk_1CC;

    [FieldOffset(0x1D0)]
    public float Unk_1D0;

    [FieldOffset(0x1D4)]
    public float Unk_1D4;

    [FieldOffset(0x1D8)]
    public float Unk_1D8;

    [FieldOffset(0x1DC)]
    public float Unk_1DC;

    [FieldOffset(0x1E0)]
    public float Unk_1E0;

    [FieldOffset(0x1E4)]
    public float Unk_1E4;

    [FieldOffset(0x1E8)]
    public uint Unk_1E8;

    [FieldOffset(0x1EC)]
    public float Unk_1EC;

    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    [FieldOffset(0x1F8)]
    public float Unk_1F8;

    [FieldOffset(0x1FC)]
    public float Unk_1FC;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x208)]
    public float Unk_208;

    [FieldOffset(0x20C)]
    public float Unk_20C;

    [FieldOffset(0x210)]
    public ulong Unk_210;

    [FieldOffset(0x218)]
    public float Unk_218;

    [FieldOffset(0x21C)]
    public byte Unk_21C;

    [FieldOffset(0x2A4)]
    public uint Unk_2A4;
}
