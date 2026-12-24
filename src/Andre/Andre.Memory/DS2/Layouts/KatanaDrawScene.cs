using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>KatanaDrawScene. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("KatanaDrawScene", Vtable = 0xEE4A14)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x13A0)]
public unsafe struct KatanaDrawScene
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x54)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0xB0)]
    public GXRenderToTexture GXRenderToTexture_B0;

    [FieldOffset(0x10C)]
    public GXRenderToTexture GXRenderToTexture_10C;

    [FieldOffset(0x168)]
    public GXRenderToTexture GXRenderToTexture_168;

    [FieldOffset(0x1C4)]
    public GXRenderToTexture GXRenderToTexture_1C4;

    [FieldOffset(0x220)]
    public GXRenderToTexture GXRenderToTexture_220;

    [FieldOffset(0x27C)]
    public GXRenderToTexture GXRenderToTexture_27C;

    [FieldOffset(0x2D8)]
    public GXRenderToTexture GXRenderToTexture_2D8;

    [FieldOffset(0x334)]
    public GXRenderToTexture GXRenderToTexture_334;

    [FieldOffset(0x390)]
    public GXRenderToTexture GXRenderToTexture_390;

    [FieldOffset(0x3EC)]
    public GXRenderToTexture GXRenderToTexture_3EC;

    [FieldOffset(0x448)]
    public GXSSAOFilter GXSSAOFilter;

    [FieldOffset(0x520)]
    public GXCascadedShadowScene GXCascadedShadowScene;

    [FieldOffset(0x1030)]
    public AppScreenSpaceShadow AppScreenSpaceShadow;

    [FieldOffset(0x10B0)]
    public GXAntiAliasingFilter GXAntiAliasingFilter;

    /// <summary>Points to a GXToneMapFilter</summary>
    [FieldOffset(0x10D8)]
    public uint GXToneMapFilter;

    [FieldOffset(0x10DC)]
    public GXDepthScaleFilter GXDepthScaleFilter;

    /// <summary>Points to a GXLensSimulationFilter</summary>
    [FieldOffset(0x119C)]
    public uint GXLensSimulationFilter;

    /// <summary>Points to a GXLensFlareFilter</summary>
    [FieldOffset(0x11A0)]
    public uint GXLensFlareFilter;

    /// <summary>Points to a AppFogFilter</summary>
    [FieldOffset(0x11A4)]
    public uint AppFogFilter;

    /// <summary>Points to a AppVolumeFogFilter</summary>
    [FieldOffset(0x11A8)]
    public uint AppVolumeFogFilter;

    /// <summary>Points to a AppLightFilter</summary>
    [FieldOffset(0x11AC)]
    public uint AppLightFilter;

    /// <summary>Points to a AppVignettingFilter</summary>
    [FieldOffset(0x11B0)]
    public uint AppVignettingFilter;

    /// <summary>Points to a AppBlackOutFilter</summary>
    [FieldOffset(0x11B4)]
    public uint AppBlackOutFilter;

    [FieldOffset(0x11B8)]
    public uint Unk_11B8;

    /// <summary>Points to a GXMSAAScaleRender</summary>
    [FieldOffset(0x11BC)]
    public uint GXMSAAScaleRender;

    /// <summary>vtable of an embedded GXDrawPixelQueryItem, whose own fields aren't traced</summary>
    [FieldOffset(0x139C)]
    public uint GXDrawPixelQueryItem;
}
