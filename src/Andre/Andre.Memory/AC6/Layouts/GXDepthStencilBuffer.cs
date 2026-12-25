using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXDepthStencilBuffer</summary>
[GameClass("GXBS::GXDepthStencilBuffer", Vtable = 0x3E70DF8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXDepthStencilBuffer
{
    [FieldOffset(0x0)]
    public GXTexture2D Base;

    /// <summary>Views used to draw depth into the texture.</summary>
    [FieldOffset(0x70)]
    [Source("2471B80 creates one per slice; 2472330 returns one")]
    public nint DepthStencilViews;

    /// <summary>Views that test depth without writing it, so shaders can read the texture at the same time.</summary>
    [FieldOffset(0x78)]
    [Source("2471B80 creates one per slice with the read-only depth flag set where DepthStencilViews has it off; 2472370 returns one")]
    public nint ReadOnlyDepthViews;

    /// <summary>A second view to read the texture in shaders, in another format.</summary>
    [FieldOffset(0x80)]
    [Source("2471B80 makes it through 2385680, the function that makes ShaderResourceView, when the texture has a second read format")]
    public nint SecondShaderResourceView;
}
