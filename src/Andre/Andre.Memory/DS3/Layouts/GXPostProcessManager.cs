using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXPostProcessManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXPostProcessManager", Vtable = 0x3D43848)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCC8)]
public unsafe struct GXPostProcessManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x30)]
    public GXTexture2D GXTexture2D;

    [FieldOffset(0xA0)]
    public GXTexture2D GXTexture2D_A0;

    [FieldOffset(0x110)]
    public GXTexture2D GXTexture2D_110;

    [FieldOffset(0x180)]
    public GXTexture2D GXTexture2D_180;

    [FieldOffset(0x1F0)]
    public GXTexture2D GXTexture2D_1F0;

    [FieldOffset(0x260)]
    public GXTexture2D GXTexture2D_260;

    [FieldOffset(0x2D0)]
    public GXTexture2D GXTexture2D_2D0;

    [FieldOffset(0x340)]
    public GXTexture2D GXTexture2D_340;

    [FieldOffset(0x730)]
    public GXTexture2D GXTexture2D_730;

    [FieldOffset(0x7A0)]
    public GXRenderTarget2D GXRenderTarget2D;

    [FieldOffset(0x840)]
    public GXRenderTarget2D GXRenderTarget2D_840;

    [FieldOffset(0x8E0)]
    public GXRenderTarget2D GXRenderTarget2D_8E0;

    [FieldOffset(0x980)]
    public GXRenderTarget2D GXRenderTarget2D_980;

    [FieldOffset(0xA20)]
    public GXRenderTarget2D GXRenderTarget2D_A20;

    [FieldOffset(0xB10)]
    public ulong Unk_B10;

    [FieldOffset(0xB58)]
    public ulong Unk_B58;

    [FieldOffset(0xC58)]
    public ulong Unk_C58;

    [FieldOffset(0xC60)]
    public ulong Unk_C60;

    [FieldOffset(0xC78)]
    public ulong Unk_C78;

    [FieldOffset(0xC80)]
    public ulong Unk_C80;

    /// <summary>Points to a GXBS::GXYebis2Filter</summary>
    [FieldOffset(0xCB8)]
    public nint GXYebis2Filter;

    [FieldOffset(0xCC0)]
    public ulong Unk_CC0;
}
