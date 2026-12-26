using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODBillboardResource</summary>
[GameClass("GXSR::GXSLODBillboardResource", Vtable = 0x32663A0, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct GXSLODBillboardResource
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("3C0940 sets it at the end and does nothing when it is already set")]
    public bool IsReady;

    [FieldOffset(0x10)]
    [Source("3C0940 stores it and creates the texture object from it")]
    public nint Allocator;

    /// <summary>Layout of the billboard.</summary>
    [FieldOffset(0x18)]
    [Source("3C0940 copies the layout into it with 3BABE0; 3C3170 reads the angles and tiles from it")]
    public GXSLODBillboardResourceMetaDataBase MetaData;

    [FieldOffset(0xC8)]
    [Source("3C0940 makes it")]
    public GXSLODBillboardTexture* Texture;
}
