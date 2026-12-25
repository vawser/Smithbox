using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXTexture3D</summary>
[GameClass("GXBS::GXTexture3D", Vtable = 0x2F0FEE0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXTexture3D
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The D3D12 resource.</summary>
    [FieldOffset(0x40)]
    [Source("same functions as GXTexture2D")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("same functions as GXTexture2D")]
    public nint ShaderResourceView;

    /// <summary>View used to write the texture in compute shaders.</summary>
    [FieldOffset(0x50)]
    [Source("1A063F0 creates one, for the last mip level; no loop")]
    public nint UnorderedAccessView;

    /// <summary>Not named yet. Seen: returned by 1A06120 virtual GXBS::GXTexture3D[68]; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;
}
