using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD418. It has no vtable, so the game doesn't tell its name. Render targets, depth buffers and textures that passes borrow and give back, so that memory is reused.</summary>
[GameClass("GXSR::GXRenderingSystem+D418", Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct GXRenderTexturePool
{
    [FieldOffset(0x0)]
    [Source("used for the three lists")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("1B4F8A0 frees the list RenderTargetsBegin with it")]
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
    [Source("1B4F8A0 frees the list DepthBuffersBegin with it")]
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
    [Source("1B4F8A0 frees the list TexturesBegin with it; 1B50F60 grows it")]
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

    /// <summary>Size in bytes of the heap shared by pooled textures, or 0 for none.</summary>
    [FieldOffset(0x68)]
    [Source("setup argument, handed to the linear allocator as its size; the graphics setup passes 0, so no heap is made")]
    public ulong HeapSize;

    [FieldOffset(0x70)]
    [Source("places textures in the heap one after the other")]
    public GXLinearAllocator HeapAllocator;

    [FieldOffset(0xC0)]
    [Source("set when a heap size other than 0 is given; textures are then placed in the heap")]
    public bool UsesHeap;

    [FieldOffset(0xC1)]
    [Source("set by the begin call and cleared by the reset call")]
    public bool IsFrameOpen;

    /// <summary>Bytes borrowed since the last reset.</summary>
    [FieldOffset(0xC8)]
    [Source("size of each borrowed texture is added, cleared at reset")]
    public ulong UsedBytes;

    [FieldOffset(0xD0)]
    [Source("highest UsedBytes seen")]
    public ulong PeakUsedBytes;

    /// <summary>Bytes of all textures made so far.</summary>
    [FieldOffset(0xD8)]
    [Source("size added only when a new texture is made")]
    public ulong AllocatedBytes;

    [FieldOffset(0xE0)]
    [Source("highest AllocatedBytes seen")]
    public ulong PeakAllocatedBytes;

    [FieldOffset(0xE8)]
    [Source("highest fill of the heap allocator seen")]
    public ulong PeakHeapBytes;
}
