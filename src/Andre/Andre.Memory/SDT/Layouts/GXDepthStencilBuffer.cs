using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXDepthStencilBuffer</summary>
[GameClass("GXBS::GXDepthStencilBuffer", Vtable = 0x3248BD8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXDepthStencilBuffer
{
    [FieldOffset(0x0)]
    public GXTexture2D Base;

    /// <summary>Views used to draw depth into the texture.</summary>
    [FieldOffset(0x70)]
    [Source("20CEA0 creates one per slice; 20D3E0 returns one")]
    public nint DepthStencilViews;

    /// <summary>Views that test depth without writing it, so shaders can read the texture at the same time.</summary>
    [FieldOffset(0x78)]
    [Source("20CEA0 makes one per slice as CGDepthStencilView, with other flags than DepthStencilViews")]
    public nint ReadOnlyDepthViews;

    /// <summary>A second view to read the texture in shaders, in another format.</summary>
    [FieldOffset(0x80)]
    [Source("20CEA0 makes it from the same texture right after the first shader view")]
    public nint SecondShaderResourceView;
}
