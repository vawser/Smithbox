using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXRendererResourceManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXRendererResourceManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GXRendererResourceManager
{
    /// <summary>Not named yet. Seen: passed as rdx to virtual 8 of GXSR::GXRendererResourceManager.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    [Source("function 24D80C0 makes it with 2414990, the constructor of the renderer's texture pool")]
    public GXRenderTexturePool* TexturePool;

    [FieldOffset(0x10)]
    [Source("function 24D80C0 makes the texture pool with it")]
    public nint Allocator;
}
