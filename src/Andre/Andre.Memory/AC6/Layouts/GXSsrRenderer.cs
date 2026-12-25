using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXSceneContext points to at 0xBFA0. It has no vtable, so the game doesn't tell its name. Screen space reflections.</summary>
[GameClass("GXSR::GXSceneContext+BFA0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct GXSsrRenderer
{
    [FieldOffset(0x0)]
    [Source("function 25CA850 copies it from its setup argument")]
    public uint Width;

    [FieldOffset(0x4)]
    [Source("function 25CA850 copies it from its setup argument")]
    public uint Height;

    /// <summary>The textures for the reflections were made.</summary>
    [FieldOffset(0x8)]
    [Source("function 25CA850 sets it once it has made the textures; 25C9E00 does nothing without it")]
    public bool HasTextures;

    [FieldOffset(0x10)]
    [Source("function 25CA850 makes a table with one shader resource view for each mip level of the texture it is given")]
    public nint MipViews;

    [FieldOffset(0x18)]
    [Source("function 25CA850 makes and 25CA590 releases that many entries of MipViews")]
    public uint MipCount;

    /// <summary>Reflections are switched on by the GPARAM row.</summary>
    [FieldOffset(0x1C)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Enable\"")]
    public bool GparamEnabled;

    [FieldOffset(0x20)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"TraverseMode\"")]
    public int TraverseMode;

    [FieldOffset(0x24)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Ray Trace Step Scale Min\"")]
    public float RayTraceStepScaleMin;

    [FieldOffset(0x28)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Ray Trace Step Scale Max\"")]
    public float RayTraceStepScaleMax;

    [FieldOffset(0x2C)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Depth Reject Threshold\"")]
    public float DepthRejectThreshold;

    [FieldOffset(0x30)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Shininess Reject Threshold\"")]
    public float ShininessRejectThreshold;

    [FieldOffset(0x34)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Fade To Viewer Start\"")]
    public float FadeToViewerStart;

    [FieldOffset(0x38)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Fresnel Reject Threshold\"")]
    public float FresnelRejectThreshold;

    [FieldOffset(0x3C)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Geom Crack Detect Factor\"")]
    public float GeomCrackDetectFactor;

    [FieldOffset(0x44)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Depth Fade Range\"")]
    public float DepthFadeRange;

    [FieldOffset(0x48)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Display Mip Scale\"")]
    public float DisplayMipScale;

    [FieldOffset(0x4C)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Display Mip Offset\"")]
    public float DisplayMipOffset;

    [FieldOffset(0x50)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Tex Blur Sigma\"")]
    public float TexBlurSigma;

    [FieldOffset(0x54)]
    [Source("function 25C9E00 copies the blended SSR GPARAM value \"Tex Blur Sigma for Mip\"")]
    public float TexBlurSigmaForMip;

    [FieldOffset(0x6C)]
    [Source("function 25CA850 copies it from ReflectionEnabled of the quality settings")]
    public bool IsEnabled;

    /// <summary>The settings are not taken from the GPARAM.</summary>
    [FieldOffset(0x6D)]
    [Source("function 25C9E00 does not copy the GPARAM values when it is set")]
    public bool KeepsSettings;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x78)]
    [Source("function 25C9E00 looks up the first GPARAM row with it")]
    public fixed int ConfigFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0x80)]
    [Source("function 25C9E00 looks up the second GPARAM row with it")]
    public fixed int ConfigTo[2];

    /// <summary>Weight between the two GPARAM rows.</summary>
    [FieldOffset(0x88)]
    [Source("function 25C9E00 blends the two rows with it")]
    public float ConfigBlend;

    [FieldOffset(0x90)]
    [Source("function 25CA850 sets it up in place")]
    public GXDepthStencilBuffer DepthBuffer;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXAtomicReferenceCountObject+0 (on GXBS::GXRenderTarget2D); compared with the result of 24154B0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXAtomicReferenceCountObject+0 (on GXBS::GXRenderTarget2D); compared with the result of 24154B0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    [Source("function 25CA850 makes it with constructor 23812A0")]
    public GXRenderTarget2D* RenderTarget;
}
