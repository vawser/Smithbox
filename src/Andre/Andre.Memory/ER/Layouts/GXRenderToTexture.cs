using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXRenderToTexture</summary>
[GameClass("GXBS::GXRenderToTexture", Vtable = 0x2F29CB0, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct GXRenderToTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1AFC590 allocates the targets from it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("set at the end of 1AFBE10 and 1AFC590, cleared by 1AFBB90")]
    public bool IsCreated;

    /// <summary>The colour texture is borrowed from TexturePool.</summary>
    [FieldOffset(0x11)]
    [Source("1AFBB90 gives the texture back to TexturePool when set")]
    public bool IsColorPooled;

    /// <summary>The depth texture is borrowed from TexturePool.</summary>
    [FieldOffset(0x12)]
    [Source("1AFBB90 gives the texture back to TexturePool when set")]
    public bool IsDepthPooled;

    [FieldOffset(0x13)]
    [Source("1AFBE10 sets it when it takes the colour texture from RenderTargetPool; 1AFBB90 gives it back there")]
    public bool IsColorFromTargetPool;

    [FieldOffset(0x14)]
    [Source("1AFBE10 sets it when it takes the depth texture from RenderTargetPool; 1AFBB90 gives it back there")]
    public bool IsDepthFromTargetPool;

    [FieldOffset(0x18)]
    [Source("1AFC590 creates it")]
    public GXRenderTarget2D* ColorTexture;

    [FieldOffset(0x20)]
    [Source("1AFC590 creates it")]
    public GXDepthStencilBuffer* DepthTexture;

    /// <summary>View used to read the colour texture in shaders.</summary>
    [FieldOffset(0x28)]
    [Source("copied from ColorTexture")]
    public nint ColorShaderResourceView;

    [FieldOffset(0x30)]
    [Source("1AFCA00 binds it as the render target")]
    public nint RenderTargetView;

    /// <summary>View used to read the depth texture in shaders.</summary>
    [FieldOffset(0x38)]
    [Source("copied from DepthTexture")]
    public nint DepthShaderResourceView;

    [FieldOffset(0x40)]
    [Source("1AFCA00 binds it as the depth target")]
    public nint DepthStencilView;

    /// <summary>Depth view that does not write depth.</summary>
    [FieldOffset(0x48)]
    [Source("1AE2710 of DepthTexture")]
    public nint ReadOnlyDepthView;

    [FieldOffset(0x50)]
    [Source("1AFC590 size argument used to create both textures")]
    public int Width;

    [FieldOffset(0x54)]
    [Source("1AFC590 size argument used to create both textures")]
    public int Height;

    /// <summary>Pool of temporary textures the targets are borrowed from.</summary>
    [FieldOffset(0x58)]
    [Source("1AFBB90 returns the pooled textures to it")]
    public nint TexturePool;

    /// <summary>A second pool the targets can come from.</summary>
    [FieldOffset(0x60)]
    [Source("1AFBB90 returns the textures to it (1B509A0, 1B50790)")]
    public nint RenderTargetPool;
}
