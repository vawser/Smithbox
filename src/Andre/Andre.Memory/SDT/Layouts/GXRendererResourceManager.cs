using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXRendererResourceManager</summary>
[GameClass("GXSR::GXRendererResourceManager", Vtable = 0x325A988, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXRendererResourceManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("2E97E0 marks it as in a request and 2E9810 gives every texture back")]
    public GXRenderTexturePool* TexturePool;

    [FieldOffset(0x10)]
    [Source("constructor argument, given by 15A190")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("2E97E0 takes it when a request begins and 2E9810 releases it when it ends")]
    public DLPlainSpinLock Lock;
}
