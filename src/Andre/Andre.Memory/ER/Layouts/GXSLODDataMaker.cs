using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODDataMaker</summary>
[GameClass("GXSR::GXSLODDataMaker", Vtable = 0x3039B50, Size = 0x700)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x700)]
public unsafe struct GXSLODDataMaker
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("set at the end of 1B59F50, cleared by 1B59D50")]
    public bool IsInitialized;

    [FieldOffset(0x18)]
    [Source("every sub-object is allocated from it")]
    public nint Allocator;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x90)]
    public GXSLODBillboardResource* GXSLODBillboardResource;

    [FieldOffset(0x98)]
    public GXSLODBillboardResource* GXSLODBillboardResource_98;

    /// <summary>vtable of an embedded GXSR::GXSLODBillboardResourceMetaDataBase, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint GXSLODBillboardResourceMetaDataBase;

    /// <summary>vtable of an embedded GXSR::GXSLODBillboardResourceMetaDataBase, whose own fields aren't traced</summary>
    [FieldOffset(0x1B0)]
    public nint GXSLODBillboardResourceMetaDataBase_1B0;

    [FieldOffset(0x2C0)]
    public GXSLODBillboardTexProjectionOperator* GXSLODBillboardTexProjectionOperator;

    [FieldOffset(0x2C8)]
    public GXSLODProxyTexProjectionOperator* GXSLODProxyTexProjectionOperator;

    [FieldOffset(0x2D0)]
    public GXSLODItemProjector* GXSLODItemProjector;

    [FieldOffset(0x2D8)]
    public GXSLODDataMakerGUI* GXSLODDataMakerGUI;

    [FieldOffset(0x2E0)]
    public GXSLODPreviewer GXSLODPreviewer;

    [FieldOffset(0x580)]
    public GXSLODCaptureOperator GXSLODCaptureOperator;

    /// <summary>vtable of an embedded GXBS::GXModelMaterialPatch, whose own fields aren't traced</summary>
    [FieldOffset(0x6F0)]
    public nint GXModelMaterialPatch;
}
