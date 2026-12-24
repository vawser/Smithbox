using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXTexture2D</summary>
[GameClass("GXBS::GXTexture2D", Vtable = 0x2F0AD28, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXTexture2D
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The D3D12 resource.</summary>
    [FieldOffset(0x40)]
    [Source("19F3850 reads its size and format, released in 19F3A70")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("bound to shaders by the filters")]
    public nint ShaderResourceView;

    /// <summary>Views used to write the texture in compute shaders, one per mip level.</summary>
    [FieldOffset(0x50)]
    [Source("19F3FB0 creates one CGUnorderedAccessView per mip level")]
    public nint UnorderedAccessViews;

    [FieldOffset(0x60)]
    [Source("19F3A70 frees every view with it")]
    public nint Allocator;
}
