using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXTexture2D</summary>
[GameClass("GXBS::GXTexture2D", Vtable = 0x3111F98, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXTexture2D
{
    [FieldOffset(0x0)]
    public GXTextureBase Base;

    /// <summary>The texture of the graphics API.</summary>
    [FieldOffset(0x40)]
    [Source("124AB0 makes it as CGTexture2D; 125030 reads its size and format; 124850 releases it")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("124AB0 makes it as CGShaderResourceView; 16E150 binds it")]
    public nint ShaderResourceView;

    /// <summary>Views used to write the texture in compute shaders, one per mip level.</summary>
    [FieldOffset(0x50)]
    [Source("124850 releases one per mip level; 124AB0 makes them as CGUnorderedAccessView")]
    public nint UnorderedAccessViews;

    /// <summary>Not named yet. Seen: set to the result of 125250; returned by 124700 virtual GXBS::GXTexture2D[58]; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x60)]
    [Source("124AB0 stores it; 124850 frees every view with it")]
    public nint Allocator;
}
