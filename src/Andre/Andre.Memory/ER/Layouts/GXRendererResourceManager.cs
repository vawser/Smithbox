using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXRendererResourceManager</summary>
[GameClass("GXSR::GXRendererResourceManager", Vtable = 0x3035BE0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXRendererResourceManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("same constructor as the renderer's texture pool")]
    public GXRenderTexturePool* TexturePool;

    [FieldOffset(0x10)]
    [Source("constructor argument")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("critical section, taken when a request begins and released when it ends")]
    public nint Lock;
}
