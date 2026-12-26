using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXTexture3D</summary>
[GameClass("GXBS::GXTexture3D", Vtable = 0x3112060, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXTexture3D
{
    [FieldOffset(0x0)]
    public GXTextureBase Base;

    /// <summary>The texture of the graphics API.</summary>
    [FieldOffset(0x40)]
    [Source("1256B0 releases it, after the views")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("1256B0 releases it; virtual function 10h returns it")]
    public nint ShaderResourceView;

    /// <summary>View used to write the texture in compute shaders.</summary>
    [FieldOffset(0x50)]
    [Source("1256B0 releases it; virtual function 18h returns it")]
    public nint UnorderedAccessView;

    /// <summary>Not named yet. Seen: returned by 125560 virtual GXBS::GXTexture3D[58]; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;
}
