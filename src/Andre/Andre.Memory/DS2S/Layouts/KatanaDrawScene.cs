using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>KatanaDrawScene. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("KatanaDrawScene", Vtable = 0x10F53D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C60)]
public unsafe struct KatanaDrawScene
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x60)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0xF8)]
    public GXRenderToTexture GXRenderToTexture_F8;

    [FieldOffset(0x190)]
    public GXRenderToTexture GXRenderToTexture_190;

    [FieldOffset(0x228)]
    public GXRenderToTexture GXRenderToTexture_228;

    [FieldOffset(0x2C0)]
    public GXRenderToTexture GXRenderToTexture_2C0;

    [FieldOffset(0x358)]
    public GXRenderToTexture GXRenderToTexture_358;

    [FieldOffset(0x3F0)]
    public GXRenderToTexture GXRenderToTexture_3F0;

    [FieldOffset(0x488)]
    public GXRenderToTexture GXRenderToTexture_488;

    [FieldOffset(0x520)]
    public GXRenderToTexture GXRenderToTexture_520;

    [FieldOffset(0x5B8)]
    public GXRenderToTexture GXRenderToTexture_5B8;

    [FieldOffset(0x650)]
    public GXRenderToTexture GXRenderToTexture_650;

    [FieldOffset(0x6E8)]
    public GXRenderToTexture GXRenderToTexture_6E8;

    [FieldOffset(0x780)]
    public GXRenderToTexture GXRenderToTexture_780;

    [FieldOffset(0x818)]
    public GXRenderToTexture GXRenderToTexture_818;

    [FieldOffset(0x8B0)]
    public GXRenderToTexture GXRenderToTexture_8B0;

    [FieldOffset(0x950)]
    public GXSSAOFilter GXSSAOFilter;

    [FieldOffset(0xC00)]
    public GXCascadedShadowScene GXCascadedShadowScene;

    [FieldOffset(0x1730)]
    public AppScreenSpaceShadow AppScreenSpaceShadow;

    [FieldOffset(0x17D0)]
    public GXAntiAliasingFilter GXAntiAliasingFilter;

    /// <summary>Points to a GXToneMapFilter</summary>
    [FieldOffset(0x18D0)]
    public nint GXToneMapFilter;

    [FieldOffset(0x18D8)]
    public GXDepthScaleFilter GXDepthScaleFilter;

    /// <summary>Points to a GXLensSimulationFilter</summary>
    [FieldOffset(0x1A18)]
    public nint GXLensSimulationFilter;

    /// <summary>Points to a GXLensFlareFilter</summary>
    [FieldOffset(0x1A20)]
    public nint GXLensFlareFilter;

    /// <summary>Points to a AppFogFilter</summary>
    [FieldOffset(0x1A28)]
    public nint AppFogFilter;

    /// <summary>Points to a AppVolumeFogFilter</summary>
    [FieldOffset(0x1A30)]
    public nint AppVolumeFogFilter;

    /// <summary>Points to a AppLightFilter</summary>
    [FieldOffset(0x1A38)]
    public nint AppLightFilter;

    /// <summary>Points to a AppVignettingFilter</summary>
    [FieldOffset(0x1A40)]
    public nint AppVignettingFilter;

    /// <summary>Points to a AppBlackOutFilter</summary>
    [FieldOffset(0x1A48)]
    public nint AppBlackOutFilter;

    [FieldOffset(0x1A50)]
    public nint Unk_1A50;

    [FieldOffset(0x1A58)]
    public ulong Unk_1A58;

    [FieldOffset(0x1C40)]
    public ulong Unk_1C40;

    [FieldOffset(0x1C50)]
    public ulong Unk_1C50;

    /// <summary>vtable of an embedded GXDrawPixelQueryItem, whose own fields aren't traced</summary>
    [FieldOffset(0x1C58)]
    public nint GXDrawPixelQueryItem;
}
