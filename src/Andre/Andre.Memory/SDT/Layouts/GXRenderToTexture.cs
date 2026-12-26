using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXRenderToTexture</summary>
[GameClass("GXBS::GXRenderToTexture", Vtable = 0x324A880, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct GXRenderToTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("225B00 allocates both textures from it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("set at the end of 225DA0 and 225B00, cleared by 2264C0")]
    public bool IsCreated;

    /// <summary>The colour texture is borrowed from TexturePool.</summary>
    [FieldOffset(0x11)]
    [Source("2264C0 gives the texture back to TexturePool when set")]
    public bool IsColorPooled;

    /// <summary>The depth texture is borrowed from TexturePool.</summary>
    [FieldOffset(0x12)]
    [Source("2264C0 gives the texture back to TexturePool when set")]
    public bool IsDepthPooled;

    [FieldOffset(0x13)]
    [Source("225DA0 sets it when it takes the colour texture from RenderTargetPool; 2264C0 gives it back there")]
    public bool IsColorFromTargetPool;

    [FieldOffset(0x14)]
    [Source("2264C0 gives DepthTexture back to RenderTargetPool when set")]
    public bool IsDepthFromTargetPool;

    [FieldOffset(0x18)]
    [Source("225B00 and 225DA0 create or borrow it; 2264C0 releases it")]
    public GXRenderTarget2D* ColorTexture;

    [FieldOffset(0x20)]
    [Source("225B00 and 225DA0 create or borrow it; 2264C0 releases it")]
    public GXDepthStencilBuffer* DepthTexture;

    /// <summary>View used to read the colour texture in shaders.</summary>
    [FieldOffset(0x28)]
    [Source("225B00 copies it from ColorTexture")]
    public nint ColorShaderResourceView;

    [FieldOffset(0x30)]
    [Source("225B00 takes it from the first view of ColorTexture; 226B10 binds it")]
    public nint RenderTargetView;

    /// <summary>View used to read the depth texture in shaders.</summary>
    [FieldOffset(0x38)]
    [Source("225B00 copies it from DepthTexture")]
    public nint DepthShaderResourceView;

    /// <summary>Depth view that is bound while drawing into the textures.</summary>
    [FieldOffset(0x40)]
    [Source("225B00 takes it from the first view of DepthTexture; 226B10 binds it with RenderTargetView")]
    public nint DepthStencilView;

    /// <summary>Depth view that does not write depth.</summary>
    [FieldOffset(0x48)]
    [Source("225B00 takes it from the first read only view of DepthTexture")]
    public nint ReadOnlyDepthView;

    [FieldOffset(0x50)]
    [Source("225B00 size argument used to create both textures")]
    public int Width;

    [FieldOffset(0x54)]
    [Source("225B00 size argument used to create both textures")]
    public int Height;

    /// <summary>Pool of temporary textures the targets are borrowed from.</summary>
    [FieldOffset(0x58)]
    [Source("2264C0 gives the borrowed textures back to it")]
    public nint TexturePool;

    /// <summary>Second pool the targets can be borrowed from.</summary>
    [FieldOffset(0x60)]
    [Source("2264C0 gives the borrowed textures back to it with 28D8E0 and 28DC80")]
    public nint RenderTargetPool;
}
