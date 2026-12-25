using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXTextureCube</summary>
[GameClass("GXBS::GXTextureCube", Vtable = 0x3E6FAE0, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXTextureCube
{
    [FieldOffset(0x0)]
    public GXTextureBase Base;

    /// <summary>The D3D12 resource.</summary>
    [FieldOffset(0x40)]
    [Source("24616B0 stores the new resource and creates the views from it; 2461520 releases it")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("24616B0 creates it from Resource; 2461DE0 releases it")]
    public nint ShaderResourceView;

    /// <summary>Views used to write the texture in compute shaders, one per mip level.</summary>
    [FieldOffset(0x50)]
    [Source("2461DE0 releases one per mip level, as many as the member at 60 says")]
    public nint UnorderedAccessViews;

    /// <summary>Not named yet. Seen: set to the result of 2461670; returned by 2462010 virtual GXBS::GXTextureCube[68]; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    [Source("24616B0 stores the format of the texture's description")]
    public int Format;

    /// <summary>Number of mip levels of the texture.</summary>
    [FieldOffset(0x60)]
    [Source("24616B0 stores the number of mip levels of the texture's description; 2461DE0 releases as many entries of UnorderedAccessViews")]
    public int MipCount;
}
