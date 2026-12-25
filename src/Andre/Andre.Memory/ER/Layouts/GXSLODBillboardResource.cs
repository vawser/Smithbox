using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODBillboardResource</summary>
[GameClass("GXSR::GXSLODBillboardResource", Vtable = 0x305C318, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXSLODBillboardResource
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("1C720C0 sets it at the end and does nothing when it is already set")]
    public bool IsReady;

    [FieldOffset(0x18)]
    [Source("1C720C0 stores it and creates the texture object from it")]
    public nint Allocator;

    [FieldOffset(0x20)]
    public GXSLODResourceMetaData GXSLODResourceMetaData;

    [FieldOffset(0x130)]
    public GXSLODBillboardTexture* GXSLODBillboardTexture;
}
