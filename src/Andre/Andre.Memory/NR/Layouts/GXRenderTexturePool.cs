using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem points to at 0xDA58. It has no vtable, so the game doesn't tell its name. Render targets, depth buffers and textures that passes borrow and give back, so that memory is reused.</summary>
[GameClass("GXSR::GXRenderingSystem+DA58", Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct GXRenderTexturePool
{
    [FieldOffset(0x0)]
    [Source("used for the three lists")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("1D39930 frees the list RenderTargetsBegin with it")]
    public nint RenderTargetsAllocator;

    /// <summary>Pooled render targets.</summary>
    [FieldOffset(0x10)]
    [Source("entries are made as GXRenderTarget2D and marked while in use")]
    public nint RenderTargetsBegin;

    [FieldOffset(0x18)]
    [Source("end of the same list")]
    public nint RenderTargetsEnd;

    [FieldOffset(0x20)]
    [Source("the list grows when the end reaches it")]
    public nint RenderTargetsCapacityEnd;

    [FieldOffset(0x28)]
    [Source("1D39930 frees the list DepthBuffersBegin with it")]
    public nint DepthBuffersAllocator;

    /// <summary>Pooled depth buffers.</summary>
    [FieldOffset(0x30)]
    [Source("entries are made as GXDepthStencilBuffer and marked while in use")]
    public nint DepthBuffersBegin;

    [FieldOffset(0x38)]
    [Source("end of the same list")]
    public nint DepthBuffersEnd;

    [FieldOffset(0x40)]
    [Source("the list grows when the end reaches it")]
    public nint DepthBuffersCapacityEnd;

    [FieldOffset(0x48)]
    [Source("1D39930 frees the list TexturesBegin with it")]
    public nint TexturesAllocator;

    /// <summary>Pooled 2D textures.</summary>
    [FieldOffset(0x50)]
    [Source("entries are made as GXTexture2D and marked while in use")]
    public nint TexturesBegin;

    [FieldOffset(0x58)]
    [Source("end of the same list")]
    public nint TexturesEnd;

    [FieldOffset(0x60)]
    [Source("the list grows when the end reaches it")]
    public nint TexturesCapacityEnd;

    /// <summary>Size of the heap in bytes, 0 for none.</summary>
    [FieldOffset(0x68)]
    [Source("functions 1C464A0 and 1D3A320 set it; the allocator gets this much memory")]
    public ulong HeapSize;

    [FieldOffset(0x70)]
    [Source("places textures in the heap one after the other")]
    public GXLinearAllocator HeapAllocator;

    [FieldOffset(0xE0)]
    [Source("set when a heap size other than 0 is given; textures are then placed in the heap")]
    public bool UsesHeap;

    [FieldOffset(0xE1)]
    [Source("set by the begin call and cleared by the reset call")]
    public bool IsFrameOpen;

    /// <summary>Bytes borrowed since the last reset.</summary>
    [FieldOffset(0xE8)]
    [Source("size of each borrowed texture is added, cleared at reset")]
    public ulong UsedBytes;

    [FieldOffset(0xF0)]
    [Source("highest UsedBytes seen")]
    public ulong PeakUsedBytes;

    /// <summary>Bytes of all textures made so far.</summary>
    [FieldOffset(0xF8)]
    [Source("size added only when a new texture is made")]
    public ulong AllocatedBytes;

    [FieldOffset(0x100)]
    [Source("highest AllocatedBytes seen")]
    public ulong PeakAllocatedBytes;

    [FieldOffset(0x108)]
    [Source("highest fill of the heap allocator seen")]
    public ulong PeakHeapBytes;
}
