using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXTexture3D. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXTexture3D")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct GXTexture3D
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The D3D12 resource.</summary>
    [FieldOffset(0x40)]
    [Source("1BA29A0 creates the texture and then the views from it")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("1BA29A0 creates it (1BA2B8A)")]
    public nint ShaderResourceView;

    /// <summary>View used to write the texture in compute shaders.</summary>
    [FieldOffset(0x50)]
    [Source("1BA29A0 creates one (1BA2BE6), for the last mip level; no loop")]
    public nint UnorderedAccessView;
}
