using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXTextureCube</summary>
[GameClass("GXBS::GXTextureCube", Vtable = 0x2F0FFB8, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXTextureCube
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The D3D12 resource.</summary>
    [FieldOffset(0x40)]
    [Source("1A06760 and 1A065B0 create the views from it; 1A064B0 releases it")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("1A06760 creates it through 1E8A3E0; getter 1A06D00")]
    public nint ShaderResourceView;

    /// <summary>Views used to write the texture in compute shaders, one per mip level.</summary>
    [FieldOffset(0x50)]
    [Source("1A06A60 releases one per mip level, as many as the member at 60 says")]
    public nint UnorderedAccessViews;

    /// <summary>Not named yet. Seen: set to the result of 1A06570; returned by 1A06CA0 virtual GXBS::GXTextureCube[68]; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;

    /// <summary>Number of entries in UnorderedAccessViews.</summary>
    [FieldOffset(0x60)]
    [Source("1A06A60 counts through UnorderedAccessViews up to it")]
    public int UnorderedAccessViewCount;
}
