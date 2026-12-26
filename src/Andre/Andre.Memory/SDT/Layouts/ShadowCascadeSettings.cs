using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXCascadedShadowScene points to at 0x908. It has no vtable, so the game doesn't tell its name. Settings of one shadow cascade, as the debug menu's shadow page shows them.</summary>
[GameClass("GXSR::GXCascadedShadowScene+908", Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct ShadowCascadeSettings
{
    /// <summary>How the shadow edge is smoothed: 0 PCF4, 1 PCF9, 2 soft.</summary>
    [FieldOffset(0x4)]
    [Source("202D00 copies it; label FilterMode with PCF4, PCF9, SOFT in 144E90")]
    public int FilterMode;

    /// <summary>Distance in metres where shadows start to fade out.</summary>
    [FieldOffset(0xC)]
    [Source("202D00 copies the scene's FarFadeStart here")]
    public float FarFadeStart;

    [FieldOffset(0x10)]
    [Source("202D00 copies the scene's FarFadeDistance here")]
    public float FarFadeDistance;

    [FieldOffset(0x14)]
    [Source("202D00 copies it; label Depth Offset in 144E90")]
    public Vector4 DepthOffset;

    /// <summary>Depth of the box the shadow is drawn from.</summary>
    [FieldOffset(0x24)]
    [Source("202D00 copies it; label Volume Depth in 144E90")]
    public float VolumeDepth;

    [FieldOffset(0x2C)]
    [Source("202D00 copies it; label Depth Bias in 144E90; 269EF0 makes the rasterizer state with it")]
    public int DepthBias;

    [FieldOffset(0x30)]
    [Source("202D00 copies it; label Slope Scaled Depth Bias in 144E90; 269EF0 makes the rasterizer state with it")]
    public float SlopeScaledDepthBias;

    /// <summary>Draws the back faces of models into the shadow map.</summary>
    [FieldOffset(0x34)]
    [Source("202D00 copies it; label Shadow Model Cull Flip in 144E90")]
    public bool ModelCullFlip;

    /// <summary>Moves the cascade in whole texels so shadow edges do not shimmer.</summary>
    [FieldOffset(0x35)]
    [Source("202D00 copies it; label AlignTexel in 144E90")]
    public bool AlignTexel;

    [FieldOffset(0x38)]
    [Source("202D00 copies it; label DepthRate in 144E90")]
    public float DepthRate;

    [FieldOffset(0x3C)]
    [Source("202D00 copies it; label DepthScale in 144E90")]
    public float DepthScale;

    [FieldOffset(0x40)]
    [Source("202D00 copies it; label KernelScale in 144E90")]
    public float KernelScale;

    [FieldOffset(0x44)]
    [Source("202D00 copies it; label DepthOffsetScale in 144E90")]
    public float DepthOffsetScale;

    [FieldOffset(0x48)]
    [Source("202D00 adds the quality setting to it; label Blur Count in 144E90")]
    public int BlurCount;

    [FieldOffset(0x4C)]
    [Source("202D00 copies it; label Blur Radius in 144E90")]
    public float BlurRadius;

    /// <summary>Shifts the shadow filter each frame together with the temporal anti-aliasing.</summary>
    [FieldOffset(0x50)]
    [Source("202D00 copies it; label TempAA Auto Jitter in 144E90")]
    public bool UsesTempAAJitter;

    /// <summary>Colour of the shadow, one byte per channel.</summary>
    [FieldOffset(0x54)]
    [Source("202D00 copies it; label Shadow Colour in 144E90")]
    public uint ShadowColor;
}
