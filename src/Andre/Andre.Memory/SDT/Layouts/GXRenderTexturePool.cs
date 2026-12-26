using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRendererResourceManager points to at 0x8. It has no vtable, so the game doesn't tell its name. Render targets, depth buffers and textures that passes borrow and give back, so that memory is reused.</summary>
[GameClass("GXSR::GXRendererResourceManager+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x49)]
public unsafe struct GXRenderTexturePool
{
    [FieldOffset(0x0)]
    [Source("28D640 and 28D9B0 make the pooled objects with it; 28D580 frees them")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("28D580 frees the list RenderTargetsBegin with it")]
    public nint RenderTargetsAllocator;

    /// <summary>Pooled render targets.</summary>
    [FieldOffset(0x10)]
    [Source("28D640 looks for a free one and makes a new one as GXRenderTarget2D otherwise")]
    public nint RenderTargetsBegin;

    [FieldOffset(0x18)]
    [Source("end of the list at +10, 28D640")]
    public nint RenderTargetsEnd;

    [FieldOffset(0x20)]
    [Source("28D640 grows the list when the end reaches it")]
    public nint RenderTargetsCapacityEnd;

    [FieldOffset(0x28)]
    [Source("28D580 frees the list DepthBuffersBegin with it")]
    public nint DepthBuffersAllocator;

    /// <summary>Pooled depth buffers.</summary>
    [FieldOffset(0x30)]
    [Source("28D9B0 looks for a free one and makes a new one as GXDepthStencilBuffer otherwise")]
    public nint DepthBuffersBegin;

    [FieldOffset(0x38)]
    [Source("end of the list at +30, 28D9B0")]
    public nint DepthBuffersEnd;

    [FieldOffset(0x40)]
    [Source("28D9B0 grows the list when the end reaches it")]
    public nint DepthBuffersCapacityEnd;

    /// <summary>A pass is borrowing targets now.</summary>
    [FieldOffset(0x48)]
    [Source("2E97E0 sets it after taking the lock of the resource manager; 2E9810 clears it")]
    public bool IsInRequest;
}
