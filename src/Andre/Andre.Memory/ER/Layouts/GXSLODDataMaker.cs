using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODDataMaker</summary>
[GameClass("GXSR::GXSLODDataMaker", Vtable = 0x3039B50, Size = 0x700)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x700)]
public unsafe struct GXSLODDataMaker
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public byte Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x78)] public ulong Unk_78;

    /// <summary>Points to a GXSR::GXSLODBillboardResource</summary>
    [FieldOffset(0x90)] public nint GXSLODBillboardResource;

    /// <summary>Points to a GXSR::GXSLODBillboardResource</summary>
    [FieldOffset(0x98)] public nint GXSLODBillboardResource_98;

    /// <summary>vtable of an embedded GXSR::GXSLODBillboardResourceMetaDataBase, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)] public nint GXSLODBillboardResourceMetaDataBase;

    /// <summary>vtable of an embedded GXSR::GXSLODBillboardResourceMetaDataBase, whose own fields aren't traced</summary>
    [FieldOffset(0x1B0)] public nint GXSLODBillboardResourceMetaDataBase_1B0;

    /// <summary>Points to a GXSR::GXSLODBillboardTexProjectionOperator</summary>
    [FieldOffset(0x2C0)] public nint GXSLODBillboardTexProjectionOperator;

    /// <summary>Points to a GXSR::GXSLODProxyTexProjectionOperator</summary>
    [FieldOffset(0x2C8)] public nint GXSLODProxyTexProjectionOperator;

    /// <summary>Points to a GXSR::GXSLODItemProjector</summary>
    [FieldOffset(0x2D0)] public nint GXSLODItemProjector;

    /// <summary>Points to a GXSR::GXSLODDataMakerGUI</summary>
    [FieldOffset(0x2D8)] public nint GXSLODDataMakerGUI;
    [FieldOffset(0x2E0)] public GXSLODPreviewer GXSLODPreviewer;
    [FieldOffset(0x580)] public GXSLODCaptureOperator GXSLODCaptureOperator;

    /// <summary>vtable of an embedded GXBS::GXModelMaterialPatch, whose own fields aren't traced</summary>
    [FieldOffset(0x6F0)] public nint GXModelMaterialPatch;
}
