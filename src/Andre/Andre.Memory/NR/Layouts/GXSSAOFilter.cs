using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXSSAOFilter. Its size isn't known: the struct ends at the last field found. Ambient occlusion: darkens creases and contact areas, calculated in screen space.</summary>
[GameClass("GXBS::GXSSAOFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x134)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0xC0)]
    [Source("1D5E170, the pass that calculates the occlusion (ER 1B87F60), fills it")]
    public nint AoConstantBuffer;

    [FieldOffset(0xF4)]
    [Source("CE4C75 sets the defaults of the whole block; label UseNormal in 1E177D0, whose block has the same order")]
    public bool UseNormal;

    /// <summary>Reuses the last frame's result.</summary>
    [FieldOffset(0xF5)]
    [Source("label UseReProj in 1E177D0 at the same place in the block")]
    public bool UseReprojection;

    /// <summary>Reduces trails left by reprojection.</summary>
    [FieldOffset(0xF6)]
    [Source("same place in the block as in the settings panel 1E177D0")]
    public bool PreventGhost;

    [FieldOffset(0xF8)]
    [Source("CE4C75 default 4; label Sample Offset in 1E177D0")]
    public float SampleOffset;

    /// <summary>Strength of the darkening.</summary>
    [FieldOffset(0xFC)]
    [Source("CE4C75 default 1; label AO Scale in 1E177D0")]
    public float AoScale;

    [FieldOffset(0x100)]
    [Source("label AO Offset in 1E177D0 at the same place in the block")]
    public float AoOffset;

    [FieldOffset(0x104)]
    [Source("label Kernel Scale Base Dist in 1E177D0")]
    public float KernelScaleBaseDistance;

    [FieldOffset(0x108)]
    [Source("label Kernel Scale Min in 1E177D0")]
    public float KernelScaleMin;

    [FieldOffset(0x10C)]
    [Source("label Kernel Scale Max in 1E177D0")]
    public float KernelScaleMax;

    /// <summary>How much of the last frame's result is kept.</summary>
    [FieldOffset(0x110)]
    [Source("label PrevFrame Strength in 1E177D0")]
    public float PrevFrameStrength;

    [FieldOffset(0x114)]
    [Source("label PrevFrame Depth Aware in 1E177D0")]
    public float PrevFrameDepthAware;

    /// <summary>Depth difference, as a rate, above which the last frame is not reused.</summary>
    [FieldOffset(0x118)]
    [Source("label PrevFrame Depth Reject Rate in 1E177D0")]
    public float PrevFrameDepthRejectRate;

    [FieldOffset(0x11C)]
    [Source("label Geom Bent Offset in 1E177D0")]
    public float GeomBentOffset;

    /// <summary>Calculates at a lower resolution and scales the result up.</summary>
    [FieldOffset(0x124)]
    [Source("1D5D630 reads it as the upscale request; label EnableUpScale in 1E177D0")]
    public bool IsUpscaleEnabled;

    /// <summary>Distance in metres where the effect starts to fade out.</summary>
    [FieldOffset(0x128)]
    [Source("CE4C75 default 3800; label DepthFadeStart in 1E177D0")]
    public float DepthFadeStart;

    /// <summary>Metres over which the effect fades out.</summary>
    [FieldOffset(0x12C)]
    [Source("CE4C75 default 200; label DepthFadeRange in 1E177D0")]
    public float DepthFadeRange;

    /// <summary>Marked as no longer used in the game's own editor.</summary>
    [FieldOffset(0x130)]
    [Source("CE4C75 default 4000; label [Deprecated]PrecisionDepth in 1E177D0")]
    public float PrecisionDepth;
}
