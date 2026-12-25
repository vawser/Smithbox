using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXTexture2D. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXTexture2D")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct GXTexture2D
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of GXBS::GXTexture2D.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The D3D12 resource.</summary>
    [FieldOffset(0x40)]
    [Source("1B90130 and 1B90330 create the views from it and release it")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("1B90130 creates it; 1B90330 releases it")]
    public nint ShaderResourceView;

    /// <summary>Views used to write the texture in compute shaders, one per mip level.</summary>
    [FieldOffset(0x50)]
    [Source("1B90880 creates one CGUnorderedAccessView per mip level")]
    public nint UnorderedAccessViews;

    [FieldOffset(0x60)]
    [Source("1B90330 frees the views with it")]
    public nint Allocator;
}
