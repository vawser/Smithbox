using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXSSAOFilter. Ambient occlusion: darkens creases and contact areas, calculated in screen space.</summary>
[GameClass("GXBS::GXSSAOFilter", Vtable = 0x303CDE8, Size = 0x2A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A0)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The texture whose size the filter is made for.</summary>
    [FieldOffset(0x8)]
    [Source("first word of the setup 1B876D0 copies; it takes the width and height from this texture")]
    public nint SizeSourceTexture;

    /// <summary>Varies the samples from frame to frame when reprojection is off.</summary>
    [FieldOffset(0x10)]
    [Source("inferred: 1B890F0 sets FrameParity from the frame counter only when it is not 0; the constructor sets 0")]
    public bool AlternatesSamples;

    /// <summary>Half size work image.</summary>
    [FieldOffset(0x18)]
    [Source("1B876D0 takes it from the pool, half the size")]
    public GXRenderTarget2D* HalfTexture0;

    [FieldOffset(0x20)]
    [Source("1B876D0 takes it from the pool, half the size")]
    public GXRenderTarget2D* HalfTexture1;

    /// <summary>Half size depth.</summary>
    [FieldOffset(0x28)]
    [Source("1B876D0 makes it half size with one float per pixel; 1B890F0 uses it when the caller gives no depth")]
    public GXRenderTarget2D* HalfDepthTexture;

    [FieldOffset(0x30)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x98)]
    public GXRenderToTexture GXRenderToTexture_98;

    [FieldOffset(0x100)]
    [Source("1B876D0 makes it with 30h bytes; 1B890F0 fills it once and binds it for all passes")]
    public nint CommonConstantBuffer;

    [FieldOffset(0x110)]
    [Source("1B876D0 makes it with 100h bytes; 1B87F60, the pass that calculates the occlusion, fills it")]
    public nint AoConstantBuffer;

    [FieldOffset(0x120)]
    [Source("1B876D0 makes it with 130h bytes; 1B890F0 fills it with the settings")]
    public nint SettingsConstantBuffer;

    [FieldOffset(0x134)]
    [Source("same layout and defaults as the SSAO settings labelled in 1C360A0")]
    public bool UseNormal;

    /// <summary>Reuses the last frame's result.</summary>
    [FieldOffset(0x135)]
    [Source("same layout as the settings; label UseReProj")]
    public bool UseReprojection;

    /// <summary>Reduces trails left by reprojection.</summary>
    [FieldOffset(0x136)]
    [Source("same layout as the settings in 1C360A0")]
    public bool PreventGhost;

    [FieldOffset(0x138)]
    [Source("same layout and default (4) as the settings; label Sample Offset")]
    public float SampleOffset;

    /// <summary>Strength of the darkening.</summary>
    [FieldOffset(0x13C)]
    [Source("same layout and default (1); label AO Scale")]
    public float AoScale;

    [FieldOffset(0x140)]
    [Source("same layout as the settings; label AO Offset")]
    public float AoOffset;

    [FieldOffset(0x144)]
    [Source("same layout and default (10); label Kernel Scale Base Dist")]
    public float KernelScaleBaseDistance;

    [FieldOffset(0x148)]
    [Source("same layout and default (0.2); label Kernel Scale Min")]
    public float KernelScaleMin;

    [FieldOffset(0x14C)]
    [Source("same layout and default (2); label Kernel Scale Max")]
    public float KernelScaleMax;

    /// <summary>How much of the last frame's result is kept.</summary>
    [FieldOffset(0x150)]
    [Source("same layout and default (0.7); label PrevFrame Strength")]
    public float PrevFrameStrength;

    [FieldOffset(0x154)]
    [Source("same layout and default (1); label PrevFrame Depth Aware")]
    public float PrevFrameDepthAware;

    /// <summary>Depth difference, as a rate, above which the last frame is not reused.</summary>
    [FieldOffset(0x158)]
    [Source("same layout and default (0.02); label PrevFrame Depth Reject Rate")]
    public float PrevFrameDepthRejectRate;

    [FieldOffset(0x15C)]
    [Source("same layout as the settings; label Geom Bent Offset")]
    public float GeomBentOffset;

    /// <summary>Calculates at a lower resolution and scales the result up.</summary>
    [FieldOffset(0x164)]
    [Source("1B87660 reads it as the scene's upscale request; label EnableUpScale")]
    public bool IsUpscaleEnabled;

    /// <summary>Distance in metres where the effect starts to fade out.</summary>
    [FieldOffset(0x168)]
    [Source("same layout and default (3800); label DepthFadeStart")]
    public float DepthFadeStart;

    /// <summary>Metres over which the effect fades out.</summary>
    [FieldOffset(0x16C)]
    [Source("same layout and default (200); label DepthFadeRange")]
    public float DepthFadeRange;

    [FieldOffset(0x170)]
    [Source("same layout and default (4000); label PrecisionDepth")]
    public float PrecisionDepth;

    /// <summary>Height the filter was made for, in pixels.</summary>
    [FieldOffset(0x174)]
    [Source("1B876D0 stores the height of SizeSourceTexture; 1B890F0 divides it by 1080")]
    public int Height;

    /// <summary>Alternates 0 and 1 to vary the samples between frames.</summary>
    [FieldOffset(0x204)]
    [Source("1B890F0 stores the frame counter's lowest bit, or 0 when AlternatesSamples is 0; not written while reprojection is used")]
    public uint FrameParity;

    /// <summary>Pixel shaders of the passes.</summary>
    [FieldOffset(0x208)]
    [Source("1B876D0 loads the 18 names listed at 3C2C6D0, from DepthScale2x2 to CopyExternalAOTExtureReProj")]
    public fixed ulong PixelShaders[18];
}
