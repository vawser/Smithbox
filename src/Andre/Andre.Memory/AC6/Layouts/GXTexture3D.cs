using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXTexture3D</summary>
[GameClass("GXBS::GXTexture3D", Vtable = 0x3E6FA10, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXTexture3D
{
    [FieldOffset(0x0)]
    public GXTextureBase Base;

    /// <summary>The D3D12 resource.</summary>
    [FieldOffset(0x40)]
    [Source("getter 2461040; 2460F30 releases it")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("getter 2461180; 2460990 makes it")]
    public nint ShaderResourceView;

    /// <summary>View used to write the texture in compute shaders.</summary>
    [FieldOffset(0x50)]
    [Source("getter 24612C0; 2461460 creates one, for the last mip level; no loop")]
    public nint UnorderedAccessView;

    /// <summary>Not named yet. Seen: returned by 2461130 virtual GXBS::GXTexture3D[68]; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;
}
