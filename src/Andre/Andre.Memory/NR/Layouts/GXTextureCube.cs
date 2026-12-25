using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXTextureCube. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXTextureCube")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x64)]
public unsafe struct GXTextureCube
{
    /// <summary>Not named yet. Seen: passed as rdx to virtual 38 of GXBS::GXTextureCube.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The D3D12 resource.</summary>
    [FieldOffset(0x40)]
    [Source("1BA3250 creates and releases it; same constructor steps as the 2D texture")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("1BA3250 stores the view it creates; 1BA3790 releases it")]
    public nint ShaderResourceView;

    /// <summary>Views used to write the texture in compute shaders, one per mip level.</summary>
    [FieldOffset(0x50)]
    [Source("1BA3790 releases one per mip level, as many as the member at 60 says")]
    public nint UnorderedAccessViews;

    /// <summary>Number of entries in UnorderedAccessViews.</summary>
    [FieldOffset(0x60)]
    [Source("1BA3790 counts through UnorderedAccessViews up to it")]
    public int UnorderedAccessViewCount;
}
