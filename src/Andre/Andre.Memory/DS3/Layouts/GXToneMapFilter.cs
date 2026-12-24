using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXToneMapFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXToneMapFilter", Vtable = 0x3D5DE88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6F0)]
public unsafe struct GXToneMapFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x2D8)]
    public byte Unk_2D8;

    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    [FieldOffset(0x300)]
    public ulong Unk_300;

    [FieldOffset(0x308)]
    public ulong Unk_308;

    [FieldOffset(0x310)]
    public ulong Unk_310;

    [FieldOffset(0x318)]
    public ulong Unk_318;

    [FieldOffset(0x320)]
    public ulong Unk_320;

    [FieldOffset(0x338)]
    public ulong Unk_338;

    [FieldOffset(0x340)]
    public GXRenderTarget2D GXRenderTarget2D;

    [FieldOffset(0x3E0)]
    public GXRenderTarget2D GXRenderTarget2D_3E0;

    [FieldOffset(0x480)]
    public GXTexture2D GXTexture2D;

    [FieldOffset(0x4F0)]
    public GXTexture3D GXTexture3D;

    [FieldOffset(0x550)]
    public GXTexture3D GXTexture3D_550;

    [FieldOffset(0x5B0)]
    public GXTexture2D GXTexture2D_5B0;

    [FieldOffset(0x620)]
    public ulong Unk_620;

    [FieldOffset(0x630)]
    public ulong Unk_630;

    [FieldOffset(0x638)]
    public ulong Unk_638;

    [FieldOffset(0x640)]
    public ulong Unk_640;

    [FieldOffset(0x648)]
    public ulong Unk_648;

    [FieldOffset(0x6C0)]
    public ulong Unk_6C0;

    [FieldOffset(0x6E8)]
    public ulong Unk_6E8;
}
