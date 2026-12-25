using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXRenderTarget2D</summary>
[GameClass("GXBS::GXRenderTarget2D", Vtable = 0x3E534B8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXRenderTarget2D
{
    [FieldOffset(0x0)]
    public GXTexture2D Base;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 8 of GXBS::GXRenderTarget2D; address passed as rcx to virtual 0 of GXBS::GXRenderTarget2D.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Views used to draw into the texture.</summary>
    [FieldOffset(0x78)]
    [Source("23828E0 allocates the array and creates one per slice and mip; 2381970 releases them")]
    public nint RenderTargetViews;
}
