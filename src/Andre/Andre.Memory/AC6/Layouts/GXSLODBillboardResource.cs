using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODBillboardResource. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODBillboardResource")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct GXSLODBillboardResource
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    [Source("254E9E0 sets it at the end and does nothing when it is already set")]
    public bool IsReady;

    [FieldOffset(0x18)]
    [Source("254E9E0 stores it and creates the texture object from it")]
    public nint Allocator;

    /// <summary>Layout of the billboard's textures.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 254E400 makes it with 254B610; 254E9E0 fills it")]
    public GXSLODBillboardResourceMetaDataBase MetaData;

    /// <summary>Textures of the billboard.</summary>
    [FieldOffset(0x150)]
    [Source("254E9E0 makes it with 254EBC0 and sets it up with 254F610")]
    public GXSLODBillboardTexture* Texture;
}
