using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODDataMaker</summary>
[GameClass("GXSR::GXSLODDataMaker", Vtable = 0x325AC28, Size = 0x12130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x12130)]
public unsafe struct GXSLODDataMaker
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x21)]
    public byte Unk_21;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public byte Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public uint Unk_88;

    /// <summary>Points to a GXSR::GXSLODBillboardResource</summary>
    [FieldOffset(0x90)]
    public nint GXSLODBillboardResource;

    /// <summary>vtable of an embedded GXSR::GXSLODBillboardResourceMetaDataBase, whose own fields aren't traced</summary>
    [FieldOffset(0x98)]
    public nint GXSLODBillboardResourceMetaDataBase;

    [FieldOffset(0x14C)]
    public ulong Unk_14C;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Points to a GXSR::GXSLODBillboardTexProjectionOperator</summary>
    [FieldOffset(0x178)]
    public nint GXSLODBillboardTexProjectionOperator;

    /// <summary>Points to a GXSR::GXSLODProxyTexProjectionOperator</summary>
    [FieldOffset(0x180)]
    public nint GXSLODProxyTexProjectionOperator;

    /// <summary>Points to a GXSR::GXSLODItemProjector</summary>
    [FieldOffset(0x188)]
    public nint GXSLODItemProjector;

    /// <summary>Points to a GXSR::GXSLODDataMakerGUI</summary>
    [FieldOffset(0x190)]
    public nint GXSLODDataMakerGUI;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    [FieldOffset(0x1A0)]
    public GXSLODPreviewer GXSLODPreviewer;

    [FieldOffset(0x3C0)]
    public ulong Unk_3C0;

    [FieldOffset(0x3C8)]
    public ulong Unk_3C8;

    [FieldOffset(0x3D0)]
    public ulong Unk_3D0;

    [FieldOffset(0x3E0)]
    public GXSceneContext GXSceneContext;

    [FieldOffset(0x11B30)]
    public GXSLODCaptureOperator GXSLODCaptureOperator;

    [FieldOffset(0x11CA0)]
    public GXSLODBillboardTexParamUpdater GXSLODBillboardTexParamUpdater;

    /// <summary>Points to a GXSR::GXSLODBillboardResource</summary>
    [FieldOffset(0x11E10)]
    public nint GXSLODBillboardResource_11E10;

    /// <summary>vtable of an embedded GXSR::GXSLODProxyModelResourceMetaData, whose own fields aren't traced</summary>
    [FieldOffset(0x11E18)]
    public nint GXSLODProxyModelResourceMetaData;

    [FieldOffset(0x11ED8)]
    public ulong Unk_11ED8;

    [FieldOffset(0x11EE0)]
    public ulong Unk_11EE0;

    [FieldOffset(0x11EF8)]
    public uint Unk_11EF8;

    [FieldOffset(0x11EFC)]
    public uint Unk_11EFC;

    [FieldOffset(0x11F00)]
    public uint Unk_11F00;

    /// <summary>vtable of an embedded GXBS::GXModelMaterialPatch, whose own fields aren't traced</summary>
    [FieldOffset(0x11F08)]
    public nint GXModelMaterialPatch;

    [FieldOffset(0x11F28)]
    public ulong Unk_11F28;

    [FieldOffset(0x11F30)]
    public ulong Unk_11F30;

    [FieldOffset(0x11F60)]
    public ulong Unk_11F60;

    [FieldOffset(0x11F68)]
    public ulong Unk_11F68;

    [FieldOffset(0x11FB0)]
    public ulong Unk_11FB0;

    [FieldOffset(0x11FB8)]
    public ulong Unk_11FB8;

    [FieldOffset(0x12010)]
    public ulong Unk_12010;

    [FieldOffset(0x120F0)]
    public ulong Unk_120F0;

    [FieldOffset(0x120F8)]
    public ulong Unk_120F8;

    [FieldOffset(0x12110)]
    public byte Unk_12110;
}
