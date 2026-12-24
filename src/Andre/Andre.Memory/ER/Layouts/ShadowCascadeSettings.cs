using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXCascadedShadowScene points to at 0x918. It has no vtable, so the game doesn't tell its name. Settings of one shadow cascade, as the GPARAM shadow editor shows them.</summary>
[GameClass("GXSR::GXCascadedShadowScene+918", Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct ShadowCascadeSettings
{
    /// <summary>How the shadow edge is smoothed: 0 PCF4, 1 PCF9, 2 soft.</summary>
    [FieldOffset(0x4)]
    [Source("1AE82D0; label with PCF4, PCF9, SOFT")]
    public int FilterMode;

    /// <summary>Distance in metres where shadows start to fade out.</summary>
    [FieldOffset(0xC)]
    [Source("1AE82D0 copies the scene's Far Fade Start here, right before the fade distance")]
    public float FarFadeStart;

    [FieldOffset(0x10)]
    [Source("1AE82D0; editor label")]
    public float FarFadeDistance;

    [FieldOffset(0x14)]
    [Source("1AE82D0; editor label")]
    public Vector4 DepthOffset;

    /// <summary>Depth of the box the shadow is drawn from.</summary>
    [FieldOffset(0x24)]
    [Source("1AE82D0; editor label")]
    public float VolumeDepth;

    [FieldOffset(0x2C)]
    [Source("1AE82D0; editor label")]
    public int DepthBias;

    [FieldOffset(0x30)]
    [Source("1AE82D0; editor label")]
    public float SlopeScaledDepthBias;

    /// <summary>Draws the back faces of models into the shadow map.</summary>
    [FieldOffset(0x34)]
    [Source("1AE82D0; editor label")]
    public bool ModelCullFlip;

    /// <summary>Moves the cascade in whole texels so shadow edges do not shimmer.</summary>
    [FieldOffset(0x35)]
    [Source("1AE82D0; editor label")]
    public bool AlignTexel;

    [FieldOffset(0x38)]
    [Source("1AE82D0; editor label")]
    public float DepthRate;

    [FieldOffset(0x3C)]
    [Source("1AE82D0; editor label")]
    public float DepthScale;

    [FieldOffset(0x40)]
    [Source("1AE82D0; editor label")]
    public float KernelScale;

    [FieldOffset(0x44)]
    [Source("1AE82D0; editor label")]
    public float DepthOffsetScale;

    [FieldOffset(0x48)]
    [Source("1AE82D0; editor label, plus the quality setting ShadowBlurCountBias")]
    public int BlurCount;

    [FieldOffset(0x4C)]
    [Source("1AE82D0; editor label")]
    public float BlurRadius;

    /// <summary>Colour of the shadow, one byte per channel.</summary>
    [FieldOffset(0x54)]
    [Source("1AE82D0; editor label")]
    public uint ShadowColor;
}
