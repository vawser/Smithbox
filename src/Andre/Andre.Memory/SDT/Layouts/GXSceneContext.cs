using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSceneContext</summary>
[GameClass("GXSR::GXSceneContext", Vtable = 0x323C8E0, Size = 0x112E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x112E0)]
public unsafe struct GXSceneContext
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::GXSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXSystemMessageListener;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public byte Unk_58;

    [FieldOffset(0x5B)]
    public byte Unk_5B;

    [FieldOffset(0x5C)]
    public byte Unk_5C;

    [FieldOffset(0x88)]
    public byte Unk_88;

    [FieldOffset(0x90)]
    public byte Unk_90;

    [FieldOffset(0x9C)]
    public uint Unk_9C;

    [FieldOffset(0x210)]
    public GXSceneContext* Unk_210;

    [FieldOffset(0x218)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x308)]
    public ulong Unk_308;

    [FieldOffset(0x640)]
    public ulong Unk_640;

    [FieldOffset(0x7C8)]
    public byte Unk_7C8;

    [FieldOffset(0x7D0)]
    public GXRenderToTexture GXRenderToTexture_7D0;

    [FieldOffset(0x8C0)]
    public ulong Unk_8C0;

    [FieldOffset(0xBF8)]
    public ulong Unk_BF8;

    [FieldOffset(0xD88)]
    public GXRenderToTexture GXRenderToTexture_D88;

    [FieldOffset(0xDF0)]
    public GXRenderToTexture GXRenderToTexture_DF0;

    [FieldOffset(0xE58)]
    public GXRenderToTexture GXRenderToTexture_E58;

    [FieldOffset(0xEC0)]
    public GXRenderToTexture GXRenderToTexture_EC0;

    [FieldOffset(0xF28)]
    public GXRenderToTexture GXRenderToTexture_F28;

    [FieldOffset(0xF90)]
    public GXDepthStencilBuffer* GXDepthStencilBuffer;

    [FieldOffset(0xF98)]
    public GXDepthStencilBuffer* GXDepthStencilBuffer_F98;

    [FieldOffset(0xFA8)]
    public GXRenderToTexture GXRenderToTexture_FA8;

    [FieldOffset(0x1010)]
    public GXRenderToTexture GXRenderToTexture_1010;

    [FieldOffset(0x1078)]
    public GXRenderToTexture GXRenderToTexture_1078;

    [FieldOffset(0x10E0)]
    public ulong Unk_10E0;

    [FieldOffset(0x10E8)]
    public GXRenderTarget2D* GXRenderTarget2D;

    [FieldOffset(0x10F0)]
    public GXRenderTarget2D* GXRenderTarget2D_10F0;

    [FieldOffset(0x10F8)]
    public GXRenderTarget2D* GXRenderTarget2D_10F8;

    [FieldOffset(0x1100)]
    public ulong Unk_1100;

    [FieldOffset(0x1108)]
    public GXRenderToTexture GXRenderToTexture_1108;

    [FieldOffset(0x1170)]
    public GXRenderToTexture GXRenderToTexture_1170;

    [FieldOffset(0x11D8)]
    public GXRenderToTexture GXRenderToTexture_11D8;

    [FieldOffset(0x1240)]
    public GXSSAOFilter GXSSAOFilter;

    [FieldOffset(0x1510)]
    public ulong Unk_1510;

    [FieldOffset(0x1518)]
    public ulong Unk_1518;

    [FieldOffset(0x1540)]
    public GXCascadedShadowScene GXCascadedShadowScene;

    [FieldOffset(0x6660)]
    public GXCascadedShadowScene GXCascadedShadowScene_6660;

    [FieldOffset(0xB780)]
    public GXAboveShadowManager GXAboveShadowManager;

    [FieldOffset(0x109A8)]
    public GXScreenSpaceShadow GXScreenSpaceShadow;

    [FieldOffset(0x109F0)]
    public GXScreenSpaceShadowImpl* GXScreenSpaceShadowImpl;

    [FieldOffset(0x109F8)]
    public GXViewSpaceShadowVolume GXViewSpaceShadowVolume;

    [FieldOffset(0x10A40)]
    public GXAntiAliasingFilter GXAntiAliasingFilter;

    [FieldOffset(0x10C50)]
    public GXGlowFilter GXGlowFilter;

    [FieldOffset(0x10D00)]
    public GXSeaWaveRenderObj GXSeaWaveRenderObj;

    [FieldOffset(0x10D80)]
    public GXWaterInteractionManager GXWaterInteractionManager;

    [FieldOffset(0x10E48)]
    public GXSceneContext_10E48* Unk_10E48;

    [FieldOffset(0x10E50)]
    public GXSkySimulation GXSkySimulation;

    [FieldOffset(0x10E78)]
    public GXToneMapFilter* GXToneMapFilter;

    [FieldOffset(0x10EB0)]
    public GXOutlineFilter* GXOutlineFilter;

    [FieldOffset(0x10EB8)]
    public GXSceneBokehFilter* GXSceneBokehFilter;

    [FieldOffset(0x10EC0)]
    public GXDepthScaleFilter GXDepthScaleFilter;

    [FieldOffset(0x10FB8)]
    public GXLensSimulationFilter2* GXLensSimulationFilter2;

    [FieldOffset(0x10FC0)]
    public GXMotionBlurFilter* GXMotionBlurFilter;

    [FieldOffset(0x10FD0)]
    public GXSceneContext_10FD0* Unk_10FD0;

    [FieldOffset(0x10FD8)]
    public GXCloudShadow* GXCloudShadow;

    [FieldOffset(0x10FE3)]
    public byte Unk_10FE3;

    [FieldOffset(0x10FF0)]
    public byte Unk_10FF0;

    [FieldOffset(0x10FF3)]
    public byte Unk_10FF3;

    [FieldOffset(0x11030)]
    public Vector4 Unk_11030;

    [FieldOffset(0x11040)]
    public float Unk_11040;

    [FieldOffset(0x11044)]
    public float Unk_11044;

    [FieldOffset(0x11048)]
    public float Unk_11048;

    [FieldOffset(0x1104C)]
    public float Unk_1104C;

    [FieldOffset(0x111B8)]
    public float Unk_111B8;

    [FieldOffset(0x111BC)]
    public float Unk_111BC;

    [FieldOffset(0x111C4)]
    public float Unk_111C4;

    [FieldOffset(0x111C8)]
    public ulong Unk_111C8;

    [FieldOffset(0x111D0)]
    public ulong Unk_111D0;

    [FieldOffset(0x111DC)]
    public float Unk_111DC;

    [FieldOffset(0x11238)]
    public ulong Unk_11238;

    [FieldOffset(0x11240)]
    public ulong Unk_11240;

    [FieldOffset(0x11248)]
    public float Unk_11248;

    [FieldOffset(0x11278)]
    public float Unk_11278;

    [FieldOffset(0x1127C)]
    public byte Unk_1127C;

    [FieldOffset(0x11284)]
    public ushort Unk_11284;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0x11288)]
    public nint DLPlainSpinLock;

    [FieldOffset(0x1129D)]
    public byte Unk_1129D;

    [FieldOffset(0x1129F)]
    public byte Unk_1129F;

    [FieldOffset(0x112A0)]
    public byte Unk_112A0;

    [FieldOffset(0x112A4)]
    public float Unk_112A4;

    [FieldOffset(0x112B0)]
    public Vector4 Unk_112B0;

    [FieldOffset(0x112C0)]
    public float Unk_112C0;

    [FieldOffset(0x112D0)]
    public ulong Unk_112D0;
}
