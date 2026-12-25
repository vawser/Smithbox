using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXCascadedShadowScene points to at 0x918. It has no vtable, so the game doesn't tell its name. Settings of one shadow cascade, as the GPARAM shadow editor shows them.</summary>
[GameClass("GXSR::GXCascadedShadowScene+918", Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct ShadowCascadeSettings
{
    /// <summary>How the shadow edge is smoothed: 0 PCF4, 1 PCF9, 2 soft.</summary>
    [FieldOffset(0x4)]
    [Source("23F60A0 copies the value 23F9EB0 labels Shadow Map FilterMode, with PCF4, PCF9 and SOFT")]
    public int FilterMode;

    /// <summary>Distance in metres where shadows start to fade out.</summary>
    [FieldOffset(0xC)]
    [Source("23F60A0 copies FarFadeStart of the scene")]
    public float FarFadeStart;

    /// <summary>Metres over which shadows fade out.</summary>
    [FieldOffset(0x10)]
    [Source("23F60A0 copies FarFadeDistance of the scene")]
    public float FarFadeDistance;

    [FieldOffset(0x14)]
    [Source("23F60A0; editor label Depth Offset in 23F9EB0")]
    public Vector4 DepthOffset;

    /// <summary>Depth of the box the shadow is drawn from.</summary>
    [FieldOffset(0x24)]
    [Source("23F60A0; editor label Volume Depth in 23F9EB0")]
    public float VolumeDepth;

    [FieldOffset(0x2C)]
    [Source("23F60A0; editor label Depth Bias in 23F9EB0")]
    public int DepthBias;

    [FieldOffset(0x30)]
    [Source("23F60A0; editor label Slope Scaled Depth Bias in 23F9EB0")]
    public float SlopeScaledDepthBias;

    /// <summary>Draws the back faces of models into the shadow map.</summary>
    [FieldOffset(0x34)]
    [Source("23F60A0; editor label Shadow Model Cull Flip in 23F9EB0")]
    public bool ModelCullFlip;

    /// <summary>Moves the cascade in whole texels so shadow edges do not shimmer.</summary>
    [FieldOffset(0x35)]
    [Source("23F60A0; editor label AlignTexel in 23F9EB0")]
    public bool AlignTexel;

    [FieldOffset(0x38)]
    [Source("23F60A0; editor label DepthRate in 23F9EB0")]
    public float DepthRate;

    [FieldOffset(0x3C)]
    [Source("23F60A0; editor label DepthScale in 23F9EB0")]
    public float DepthScale;

    [FieldOffset(0x40)]
    [Source("23F60A0; editor label KernelScale in 23F9EB0")]
    public float KernelScale;

    [FieldOffset(0x44)]
    [Source("23F60A0; editor label DepthOffsetScale in 23F9EB0")]
    public float DepthOffsetScale;

    [FieldOffset(0x48)]
    [Source("23F60A0; editor label Blur Count in 23F9EB0, plus the quality setting ShadowBlurCountBias")]
    public int BlurCount;

    [FieldOffset(0x4C)]
    [Source("23F60A0; editor label Blur Radius in 23F9EB0")]
    public float BlurRadius;

    [FieldOffset(0x50)]
    [Source("23F60A0; editor label TempAA Auto Jitter in 23F9EB0")]
    public bool TempAAAutoJitter;
}
