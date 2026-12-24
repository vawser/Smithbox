using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXSSAOFilter. Its size isn't known: the struct ends at the last field found. Ambient occlusion: darkens creases and contact areas, calculated in screen space.</summary>
[GameClass("GXBS::GXSSAOFilter", Vtable = 0x303CDE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Varies the samples from frame to frame when reprojection is off.</summary>
    [FieldOffset(0x10)]
    [Source("inferred: 1B890F0 sets FrameParity from the frame counter only when it is not 0; the constructor sets 0")]
    public bool AlternatesSamples;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x98)]
    public GXRenderToTexture GXRenderToTexture_98;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x120)]
    public ulong Unk_120;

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

    [FieldOffset(0x174)]
    public uint Unk_174;

    /// <summary>Alternates 0 and 1 to vary the samples between frames.</summary>
    [FieldOffset(0x204)]
    [Source("1B890F0 stores the frame counter's lowest bit, or 0 when AlternatesSamples is 0; not written while reprojection is used")]
    public uint FrameParity;

    [FieldOffset(0x228)]
    public ulong Unk_228;

    [FieldOffset(0x260)]
    public ulong Unk_260;
}
