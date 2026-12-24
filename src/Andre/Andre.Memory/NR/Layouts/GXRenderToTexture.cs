using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXRenderToTexture. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXRenderToTexture")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXRenderToTexture
{
    [FieldOffset(0x8)]
    [Source("1CB7360 allocates the targets from it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("1CB67D0 clears it; 1CB6BD0 returns at once when it is set")]
    public bool IsCreated;

    /// <summary>The colour texture is borrowed from TexturePool.</summary>
    [FieldOffset(0x11)]
    [Source("1CB6BD0 sets it when it takes the colour texture from TexturePool")]
    public bool IsColorPooled;

    /// <summary>The depth texture is borrowed from TexturePool.</summary>
    [FieldOffset(0x12)]
    [Source("1CB6BD0 sets it when it takes the depth texture from TexturePool")]
    public bool IsDepthPooled;

    [FieldOffset(0x18)]
    [Source("1CB7360 creates it")]
    public GXRenderTarget2D* ColorTexture;

    [FieldOffset(0x20)]
    [Source("1CB7360 creates it")]
    public GXDepthStencilBuffer* DepthTexture;

    /// <summary>View used to read the colour texture in shaders.</summary>
    [FieldOffset(0x28)]
    [Source("copied from ColorTexture")]
    public nint ColorShaderResourceView;

    [FieldOffset(0x30)]
    [Source("1CB7360 fills it from ColorTexture")]
    public nint RenderTargetView;

    /// <summary>View used to read the depth texture in shaders.</summary>
    [FieldOffset(0x38)]
    [Source("copied from DepthTexture")]
    public nint DepthShaderResourceView;

    [FieldOffset(0x40)]
    [Source("1CB7360 fills it from DepthTexture")]
    public nint DepthStencilView;

    /// <summary>Depth view that does not write depth.</summary>
    [FieldOffset(0x48)]
    [Source("1CA33C0 of DepthTexture")]
    public nint ReadOnlyDepthView;

    [FieldOffset(0x50)]
    [Source("1CB7360 size argument used to create both textures")]
    public int Width;

    [FieldOffset(0x54)]
    [Source("1CB7360 size argument used to create both textures")]
    public int Height;

    /// <summary>Pool of temporary textures the targets are borrowed from.</summary>
    [FieldOffset(0x58)]
    [Source("1CB6BD0 borrows the textures from it")]
    public nint TexturePool;
}
