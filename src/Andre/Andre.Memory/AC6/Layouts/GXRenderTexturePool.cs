using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD608. It has no vtable, so the game doesn't tell its name. Render targets, depth buffers and textures that passes borrow and give back, so that memory is reused.</summary>
[GameClass("GXSR::GXRenderingSystem+D608")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct GXRenderTexturePool
{
    [FieldOffset(0x0)]
    [Source("functions 2415130 and 24155C0 make new targets and textures with it")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("2414BA0 frees the list RenderTargetsBegin with it; 2416320 grows it")]
    public nint RenderTargetsAllocator;

    /// <summary>Pooled render targets.</summary>
    [FieldOffset(0x10)]
    [Source("function 2415130 looks here for a free target and makes a GXRenderTarget2D if there is none")]
    public nint RenderTargetsBegin;

    [FieldOffset(0x18)]
    [Source("function 2415130 adds the new target here")]
    public nint RenderTargetsEnd;

    [FieldOffset(0x20)]
    [Source("function 2415130 makes the list longer when RenderTargetsEnd reaches it")]
    public nint RenderTargetsCapacityEnd;

    [FieldOffset(0x28)]
    [Source("inferred: 2414BA0 frees the list DepthBuffersBegin with it; no code was found that adds to the list")]
    public nint DepthBuffersAllocator;

    /// <summary>Pooled depth buffers. The list seems to stay empty.</summary>
    [FieldOffset(0x30)]
    [Source("inferred: third list beside targets and textures; 2415A90 clears the in-use mark (+28) of every entry; no code was found that adds one")]
    public nint DepthBuffersBegin;

    [FieldOffset(0x38)]
    [Source("inferred: 2415A90 goes from DepthBuffersBegin to here")]
    public nint DepthBuffersEnd;

    [FieldOffset(0x40)]
    [Source("inferred: destructor 2414BA0 clears it with DepthBuffersBegin and DepthBuffersEnd")]
    public nint DepthBuffersCapacityEnd;

    [FieldOffset(0x48)]
    [Source("2414BA0 frees the list TexturesBegin with it; 24163B0 grows it")]
    public nint TexturesAllocator;

    /// <summary>Pooled 2D textures.</summary>
    [FieldOffset(0x50)]
    [Source("function 24155C0 looks here for a free texture and makes a GXTexture2D if there is none")]
    public nint TexturesBegin;

    [FieldOffset(0x58)]
    [Source("function 24155C0 adds the new texture here")]
    public nint TexturesEnd;

    [FieldOffset(0x60)]
    [Source("function 24155C0 makes the list longer when TexturesEnd reaches it")]
    public nint TexturesCapacityEnd;

    /// <summary>Size in bytes of the heap shared by pooled textures, or 0 for none.</summary>
    [FieldOffset(0x68)]
    [Source("function 2415BD0 stores its argument after setting HeapAllocator up with it; the graphics setup 22E8C20 passes 0, so no heap is made")]
    public ulong HeapSize;

    [FieldOffset(0x70)]
    [Source("function 2415BD0 sets it up in place; 2415130 and 24155C0 place new textures with it")]
    public GXLinearAllocator HeapAllocator;

    /// <summary>Textures are placed in the shared heap.</summary>
    [FieldOffset(0xE0)]
    [Source("function 2415BD0 sets it when a heap size other than 0 is given; 2415130 and 24155C0 then use HeapAllocator")]
    public bool UsesHeap;

    /// <summary>Bytes borrowed since the last reset.</summary>
    [FieldOffset(0xE8)]
    [Source("functions 2415130 and 24155C0 add the size of each borrowed texture; 2415A90 clears it")]
    public ulong UsedBytes;

    [FieldOffset(0xF0)]
    [Source("function 2415A90 keeps the highest UsedBytes")]
    public ulong PeakUsedBytes;

    /// <summary>Bytes of the pooled textures that exist now, without those in the heap.</summary>
    [FieldOffset(0xF8)]
    [Source("functions 2415130 and 24155C0 add a size when they make a new texture outside the heap; 2415DF0 and 2415F50 take it away when a pooled one is released")]
    public ulong AllocatedBytes;

    [FieldOffset(0x100)]
    [Source("function 2415A90 keeps the highest AllocatedBytes")]
    public ulong PeakAllocatedBytes;

    [FieldOffset(0x108)]
    [Source("function 2415A90 keeps the highest fill of HeapAllocator")]
    public ulong PeakHeapBytes;
}
