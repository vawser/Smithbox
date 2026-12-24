using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXTexture3D</summary>
[GameClass("GXBS::GXTexture3D", Vtable = 0x2F0FEE0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXTexture3D
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>The D3D12 resource.</summary>
    [FieldOffset(0x40)] [Source("same functions as GXTexture2D")] public nint Resource;

    /// <summary>View used to read the texture in shaders.</summary>
    [FieldOffset(0x48)] [Source("same functions as GXTexture2D")] public nint ShaderResourceView;

    /// <summary>Views used to write the texture in compute shaders, one per mip level.</summary>
    [FieldOffset(0x50)] [Source("1A063F0 creates one CGUnorderedAccessView per mip level")] public nint UnorderedAccessViews;
    [FieldOffset(0x58)] public uint Unk_58;
}
