using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXTextureCube</summary>
[GameClass("GXBS::GXTextureCube", Vtable = 0x31120F8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXTextureCube
{
    [FieldOffset(0x0)]
    public GXTextureBase Base;

    /// <summary>The texture in graphics memory.</summary>
    [FieldOffset(0x40)]
    [Source("126120 and 125FA0 create the views from it; 125E00 releases it")]
    public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)]
    [Source("126120 creates it; 125BD0 returns it")]
    public nint ShaderResourceView;

    /// <summary>View used to write the texture in compute shaders.</summary>
    [FieldOffset(0x50)]
    [Source("125BE0 returns it; 125EB0 releases it")]
    public nint UnorderedAccessView;

    /// <summary>Not named yet. Seen: returned by 125D30 virtual GXBS::GXTextureCube[58]; set to 0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;
}
