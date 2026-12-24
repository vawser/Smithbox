using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXSceneContext</summary>
[GameClass("GXSR::GXSceneContext", Vtable = 0x3D466B8, Size = 0x4170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4170)]
public unsafe struct GXSceneContext
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::GXSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXSystemMessageListener;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public byte Unk_68;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x1D0)]
    public GXSceneContext* Unk_1D0;

    [FieldOffset(0x1D8)]
    public GXSceneContext* Unk_1D8;

    [FieldOffset(0x1E0)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    [FieldOffset(0x7E8)]
    public GXRenderToTexture GXRenderToTexture_7E8;

    [FieldOffset(0x8C8)]
    public ulong Unk_8C8;

    [FieldOffset(0xDF0)]
    public GXRenderToTexture GXRenderToTexture_DF0;

    [FieldOffset(0xE50)]
    public GXRenderToTexture GXRenderToTexture_E50;

    [FieldOffset(0xEB0)]
    public GXRenderToTexture GXRenderToTexture_EB0;

    [FieldOffset(0xF10)]
    public GXRenderToTexture GXRenderToTexture_F10;

    [FieldOffset(0xF70)]
    public GXRenderToTexture GXRenderToTexture_F70;

    [FieldOffset(0xFD0)]
    public GXTextureBase* GXTextureBase;

    [FieldOffset(0xFD8)]
    public GXTextureBase* GXTextureBase_FD8;

    [FieldOffset(0xFE0)]
    public GXRenderToTexture GXRenderToTexture_FE0;

    [FieldOffset(0x1040)]
    public GXRenderToTexture GXRenderToTexture_1040;

    [FieldOffset(0x10A0)]
    public GXRenderToTexture GXRenderToTexture_10A0;

    [FieldOffset(0x1100)]
    public GXTextureBase* GXTextureBase_1100;

    [FieldOffset(0x1108)]
    public GXTextureBase* GXTextureBase_1108;

    [FieldOffset(0x1110)]
    public GXTextureBase* GXTextureBase_1110;

    [FieldOffset(0x1118)]
    public GXRenderTarget2D* GXRenderTarget2D;

    [FieldOffset(0x1120)]
    public GXRenderToTexture GXRenderToTexture_1120;

    [FieldOffset(0x1180)]
    public GXRenderToTexture GXRenderToTexture_1180;

    [FieldOffset(0x11E0)]
    public GXRenderToTexture GXRenderToTexture_11E0;

    [FieldOffset(0x1240)]
    public GXSSAOFilter GXSSAOFilter;

    [FieldOffset(0x14F0)]
    public ulong Unk_14F0;

    [FieldOffset(0x14F8)]
    public ulong Unk_14F8;

    [FieldOffset(0x1520)]
    public GXCascadedShadowScene GXCascadedShadowScene;

    [FieldOffset(0x2D78)]
    public byte Unk_2D78;

    [FieldOffset(0x2DB8)]
    public GXScreenSpaceShadow GXScreenSpaceShadow;

    [FieldOffset(0x2DF0)]
    public GXScreenSpaceShadowImpl* GXScreenSpaceShadowImpl;

    /// <summary>vtable of an embedded GXBS::GXPostProcessEffect, whose own fields aren't traced</summary>
    [FieldOffset(0x2DF8)]
    public nint GXPostProcessEffect;

    [FieldOffset(0x2E48)]
    public ulong Unk_2E48;

    [FieldOffset(0x2E80)]
    public GXGlowFilter GXGlowFilter;

    /// <summary>vtable of an embedded GXBS::GXPostProcessEffect, whose own fields aren't traced</summary>
    [FieldOffset(0x2ED8)]
    public nint GXPostProcessEffect_2ED8;

    [FieldOffset(0x2EE0)]
    public ulong Unk_2EE0;

    [FieldOffset(0x2F00)]
    public GXSeaWaveRenderObj GXSeaWaveRenderObj;

    [FieldOffset(0x2F80)]
    public GXWaterInteractionManager GXWaterInteractionManager;

    [FieldOffset(0x3060)]
    public GXToneMapFilter GXToneMapFilter;

    /// <summary>vtable of an embedded GXBS::GXPostProcessEffect, whose own fields aren't traced</summary>
    [FieldOffset(0x3830)]
    public nint GXPostProcessEffect_3830;

    [FieldOffset(0x3958)]
    public GXDepthScaleFilter GXDepthScaleFilter;

    [FieldOffset(0x3A40)]
    public GXLensSimulationFilter GXLensSimulationFilter;

    [FieldOffset(0x3BF0)]
    public GXLensSimulationFilter2 GXLensSimulationFilter2;

    [FieldOffset(0x3D70)]
    public GXMotionBlurFilter GXMotionBlurFilter;

    [FieldOffset(0x3EB9)]
    public byte Unk_3EB9;

    [FieldOffset(0x3EC8)]
    public byte Unk_3EC8;

    [FieldOffset(0x3F10)]
    public Vector4 Unk_3F10;

    [FieldOffset(0x3F20)]
    public Vector4 Unk_3F20;

    [FieldOffset(0x40A8)]
    public float Unk_40A8;

    [FieldOffset(0x40C0)]
    public float Unk_40C0;

    [FieldOffset(0x413C)]
    public byte Unk_413C;

    [FieldOffset(0x4144)]
    public ushort Unk_4144;

    [FieldOffset(0x415B)]
    public byte Unk_415B;
}
