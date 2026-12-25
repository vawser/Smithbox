using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXTexture2D</summary>
[GameClass("GXBS::GXTexture2D", Vtable = 0x3E53BE0, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXTexture2D
{
    [FieldOffset(0x0)]
    public GXTextureBase Base;

    /// <summary>The D3D12 resource.</summary>
    [FieldOffset(0x40)]
    [Source("2385250 reads its size and format, released in 2385470")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("2384E50 creates it")]
    public nint ShaderResourceView;

    /// <summary>Views used to write the texture in compute shaders, one per mip level.</summary>
    [FieldOffset(0x50)]
    [Source("2385780 creates one CGUnorderedAccessView per mip level")]
    public nint UnorderedAccessViews;

    /// <summary>Not named yet. Seen: set to the result of 2384B80; returned by D78E50 virtual GXBS::GXTexture2D[68]; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x60)]
    [Source("2385470 frees every view with it")]
    public nint Allocator;
}
