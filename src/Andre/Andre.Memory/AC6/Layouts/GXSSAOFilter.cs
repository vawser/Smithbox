using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXSSAOFilter. Ambient occlusion: darkens creases and contact areas, calculated in screen space. Drawing uses the settings the scene hands over; of the copies kept here it only looks at IsUpscaleEnabled.</summary>
[GameClass("GXBS::GXSSAOFilter", Vtable = 0x3F97E78, Size = 0x2A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A0)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The texture whose size the filter is made for.</summary>
    [FieldOffset(0x8)]
    [Source("first word of the setup 25902C0 copies; it takes the width and height from this texture")]
    public nint SizeSourceTexture;

    /// <summary>Varies the samples from frame to frame when reprojection is off.</summary>
    [FieldOffset(0x10)]
    [Source("inferred: 2591CD0 sets FrameParity from the frame counter only when it is not 0; the constructor sets 0")]
    public bool AlternatesSamples;

    /// <summary>Half size work image.</summary>
    [FieldOffset(0x18)]
    [Source("25902C0 takes it from the pool, half the size")]
    public GXRenderTarget2D* HalfTexture0;

    [FieldOffset(0x20)]
    [Source("25902C0 takes it from the pool, half the size")]
    public GXRenderTarget2D* HalfTexture1;

    /// <summary>Half size depth.</summary>
    [FieldOffset(0x28)]
    [Source("25902C0 makes it half size with one float per pixel; 2591CD0 uses it when the caller gives no depth")]
    public GXRenderTarget2D* HalfDepthTexture;

    [FieldOffset(0x30)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x98)]
    public GXRenderToTexture GXRenderToTexture_98;

    [FieldOffset(0x100)]
    [Source("25902C0 makes it with 30h bytes; 2591CD0 fills it once and binds it for all passes")]
    public nint CommonConstantBuffer;

    [FieldOffset(0x110)]
    [Source("25902C0 makes it with 100h bytes; 2590B90, the pass that calculates the occlusion, fills it")]
    public nint AoConstantBuffer;

    [FieldOffset(0x120)]
    [Source("25902C0 makes it with 140h bytes; 2591CD0 fills it with the settings")]
    public nint SettingsConstantBuffer;

    /// <summary>When true, the settings keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x130)]
    [Source("label Ignore setup from outside in 258F070")]
    public bool IgnoresSettings;

    [FieldOffset(0x134)]
    [Source("label UseNormal in its menu 258F070")]
    public bool UseNormal;

    /// <summary>Reuses the last frame's result.</summary>
    [FieldOffset(0x135)]
    [Source("label UseReProj in its menu 258F070")]
    public bool UseReprojection;

    /// <summary>Reduces trails left by reprojection.</summary>
    [FieldOffset(0x136)]
    [Source("label PreventGhost in 258F070")]
    public bool PreventGhost;

    [FieldOffset(0x138)]
    [Source("label Ver2 Sample Offset in its menu 258F070; default 4 in 258ECC0")]
    public float SampleOffset;

    /// <summary>Strength of the darkening.</summary>
    [FieldOffset(0x13C)]
    [Source("label AO Scale in its menu 258F070; default 1 in 258ECC0")]
    public float AoScale;

    [FieldOffset(0x140)]
    [Source("label Ver2 AO Offset in 258F070")]
    public float AoOffset;

    [FieldOffset(0x144)]
    [Source("label Kernel Scale Base Dist in its menu 258F070; default 10 in 258ECC0")]
    public float KernelScaleBaseDistance;

    [FieldOffset(0x148)]
    [Source("label Kernel Scale Min in its menu 258F070; default 0.2 in 258ECC0")]
    public float KernelScaleMin;

    [FieldOffset(0x14C)]
    [Source("label Kernel Scale Max in its menu 258F070; default 2 in 258ECC0")]
    public float KernelScaleMax;

    /// <summary>How much of the last frame's result is kept.</summary>
    [FieldOffset(0x150)]
    [Source("label PrevFrame Strength in its menu 258F070; default 0.7 in 258ECC0")]
    public float PrevFrameStrength;

    [FieldOffset(0x154)]
    [Source("label PrevFrame Depth Aware in its menu 258F070; default 1 in 258ECC0")]
    public float PrevFrameDepthAware;

    /// <summary>Depth difference, as a rate, above which the last frame is not reused.</summary>
    [FieldOffset(0x158)]
    [Source("label PrevFrame Depth Reject Rate in its menu 258F070; default 0.02 in 258ECC0")]
    public float PrevFrameDepthRejectRate;

    [FieldOffset(0x15C)]
    [Source("label Geom Bent Offset in its menu 258F070")]
    public float GeomBentOffset;

    /// <summary>Calculates at a lower resolution and scales the result up.</summary>
    [FieldOffset(0x164)]
    [Source("259024D reads it as the scene's upscale request; label EnableUpScale in its menu 258F070")]
    public bool IsUpscaleEnabled;

    /// <summary>Distance in metres where the effect starts to fade out.</summary>
    [FieldOffset(0x168)]
    [Source("label DepthFadeStart in its menu 258F070; default 3800 in 258ECC0")]
    public float DepthFadeStart;

    /// <summary>Metres over which the effect fades out.</summary>
    [FieldOffset(0x16C)]
    [Source("label DepthFadeRange in its menu 258F070; default 200 in 258ECC0")]
    public float DepthFadeRange;

    [FieldOffset(0x170)]
    [Source("label Ver2 PrecisionDepth(Deprecated) in its menu 258F070; default 4000 in 258ECC0")]
    public float PrecisionDepth;

    /// <summary>Height the filter was made for, in pixels.</summary>
    [FieldOffset(0x174)]
    [Source("25902C0 stores the height of SizeSourceTexture; 2591CD0 divides it by 1080")]
    public int Height;

    /// <summary>Alternates 0 and 1 to vary the samples between frames.</summary>
    [FieldOffset(0x204)]
    [Source("2591CD0 stores the frame counter's lowest bit, or 0 when AlternatesSamples is 0; not written while reprojection is used")]
    public uint FrameParity;

    /// <summary>Pixel shaders of the passes.</summary>
    [FieldOffset(0x208)]
    [Source("25902C0 loads the 13h shaders listed at 4D70A90, from \"DepthScale2x2\" to \"CopyExternalAOTExtureReProj\"; 258ECC0 clears as many")]
    public fixed ulong PixelShaders[19];
}
