using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXRenderToTexture</summary>
[GameClass("GXBS::GXRenderToTexture", Vtable = 0x3E76A20, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct GXRenderToTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("24A8960 allocates the targets from it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("set at the end of 24A7F20 and 24A8960, cleared by 24A7DC0")]
    public bool IsCreated;

    /// <summary>The colour texture is borrowed from TexturePool.</summary>
    [FieldOffset(0x11)]
    [Source("24A7DC0 gives the texture back to TexturePool when set")]
    public bool IsColorPooled;

    /// <summary>The depth texture is borrowed from TexturePool.</summary>
    [FieldOffset(0x12)]
    [Source("24A7DC0 gives the texture back to TexturePool when set")]
    public bool IsDepthPooled;

    [FieldOffset(0x13)]
    [Source("24A7F20 sets it when it takes the colour texture from RenderTargetPool; 24A7DC0 gives it back there")]
    public bool IsColorFromTargetPool;

    [FieldOffset(0x14)]
    [Source("24A7F20 sets it when it takes the depth texture from RenderTargetPool; 24A7DC0 gives it back there")]
    public bool IsDepthFromTargetPool;

    [FieldOffset(0x18)]
    [Source("24A8960 creates it")]
    public GXRenderTarget2D* ColorTexture;

    [FieldOffset(0x20)]
    [Source("24A8960 creates it")]
    public GXDepthStencilBuffer* DepthTexture;

    /// <summary>View used to read the colour texture in shaders.</summary>
    [FieldOffset(0x28)]
    [Source("24A8960 copies it from ColorTexture's ShaderResourceView")]
    public nint ColorShaderResourceView;

    [FieldOffset(0x30)]
    [Source("24A8DD0 binds it as the render target")]
    public nint RenderTargetView;

    /// <summary>View used to read the depth texture in shaders.</summary>
    [FieldOffset(0x38)]
    [Source("24A8960 copies it from DepthTexture's ShaderResourceView")]
    public nint DepthShaderResourceView;

    [FieldOffset(0x40)]
    [Source("24A8DD0 binds it as the depth target")]
    public nint DepthStencilView;

    /// <summary>Depth view that does not write depth.</summary>
    [FieldOffset(0x48)]
    [Source("24A8960 gets it with 2472370 from DepthTexture")]
    public nint ReadOnlyDepthView;

    [FieldOffset(0x50)]
    [Source("24A8960 size argument used to create both textures")]
    public int Width;

    [FieldOffset(0x54)]
    [Source("24A8960 size argument used to create both textures")]
    public int Height;

    /// <summary>Pool of temporary textures the targets are borrowed from.</summary>
    [FieldOffset(0x58)]
    [Source("24A7DC0 returns the pooled textures to it")]
    public nint TexturePool;

    /// <summary>A second pool the targets can come from.</summary>
    [FieldOffset(0x60)]
    [Source("24A7DC0 returns the textures to it (2415DF0, 2415C20)")]
    public nint RenderTargetPool;
}
