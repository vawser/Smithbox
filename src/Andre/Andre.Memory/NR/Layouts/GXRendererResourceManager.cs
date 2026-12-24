using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXRendererResourceManager. Lends textures to the renderer.</summary>
[GameClass("GXSR::GXRendererResourceManager", Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct GXRendererResourceManager
{
    [FieldOffset(0x8)]
    [Source("same constructor as the renderer's texture pool")]
    public GXRenderTexturePool* TexturePool;

    [FieldOffset(0x10)]
    [Source("function 1CFAE70 makes the texture pool with it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("critical section, taken when a request begins and released when it ends")]
    public nint Lock;
}
