using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXSceneContext points to at 0x10E48. It has no vtable, so the game doesn't tell its name. Screen space reflections.</summary>
[GameClass("GXSR::GXSceneContext+10E48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct GXSsrRenderer
{
    /// <summary>The textures for the reflections were made.</summary>
    [FieldOffset(0x8)]
    [Source("263040 sets it once it has made the textures; 263920 does nothing without it")]
    public bool HasTextures;

    [FieldOffset(0x10)]
    [Source("263040 makes a table with one shader resource view for each mip level of the texture it is given")]
    public nint MipViews;

    [FieldOffset(0x18)]
    [Source("263040 makes and 2634A0 releases that many entries of MipViews")]
    public uint MipCount;

    /// <summary>Reflections are switched on by the GPARAM row.</summary>
    [FieldOffset(0x1C)]
    [Source("263920 copies the blended SSR GPARAM value \"Enable\"")]
    public bool GparamEnabled;

    [FieldOffset(0x20)]
    [Source("263920 copies the SSR GPARAM value \"TraverseMode\"")]
    public int TraverseMode;

    [FieldOffset(0x24)]
    [Source("263920 copies the SSR GPARAM value \"Ray Trace Step Scale Min\"")]
    public float RayTraceStepScaleMin;

    [FieldOffset(0x28)]
    [Source("263920 copies the SSR GPARAM value \"Ray Trace Step Scale Max\"")]
    public float RayTraceStepScaleMax;

    [FieldOffset(0x2C)]
    [Source("263920 copies the SSR GPARAM value \"Depth Reject Threshold\"")]
    public float DepthRejectThreshold;

    [FieldOffset(0x30)]
    [Source("263920 copies the SSR GPARAM value \"Shininess Reject Threshold\"")]
    public float ShininessRejectThreshold;

    [FieldOffset(0x34)]
    [Source("263920 copies the SSR GPARAM value \"Fade To Viewer Start\"")]
    public float FadeToViewerStart;

    [FieldOffset(0x38)]
    [Source("263920 copies the SSR GPARAM value \"Fresnel Reject Threshold\"")]
    public float FresnelRejectThreshold;

    [FieldOffset(0x3C)]
    [Source("263920 copies the SSR GPARAM value \"Geom Crack Detect Factor\"")]
    public float GeomCrackDetectFactor;

    [FieldOffset(0x44)]
    [Source("263920 copies the SSR GPARAM value \"Depth Fade Range\"")]
    public float DepthFadeRange;

    [FieldOffset(0x48)]
    [Source("263920 copies the SSR GPARAM value \"Display Mip Scale\"")]
    public float DisplayMipScale;

    [FieldOffset(0x4C)]
    [Source("263920 copies the SSR GPARAM value \"Display Mip Offset\"")]
    public float DisplayMipOffset;

    [FieldOffset(0x50)]
    [Source("263920 copies the SSR GPARAM value \"Tex Blur Sigma\"")]
    public float TexBlurSigma;

    [FieldOffset(0x54)]
    [Source("263920 copies the SSR GPARAM value \"Tex Blur Sigma for Mip\"")]
    public float TexBlurSigmaForMip;

    [FieldOffset(0x6C)]
    [Source("263040 copies ReflectionEnabled of the quality settings")]
    public bool IsEnabled;

    /// <summary>The settings are not taken from the GPARAM.</summary>
    [FieldOffset(0x6D)]
    [Source("263920 does not copy the GPARAM values when it is set")]
    public bool KeepsSettings;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x78)]
    [Source("263920 passes it to 2C68F0 to look the GPARAM row up")]
    public fixed int ConfigFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0x80)]
    [Source("263920 looks the second GPARAM row up by it")]
    public fixed int ConfigTo[2];

    /// <summary>Weight between the two GPARAM rows.</summary>
    [FieldOffset(0x88)]
    [Source("263920 passes it as the weight between the rows of ConfigFrom and ConfigTo")]
    public float ConfigBlend;

    [FieldOffset(0x90)]
    [Source("262F80 destroys an object of this class in place; 263040 creates its buffer")]
    public GXDepthStencilBuffer DepthBuffer;

    /// <summary>Not named yet. Seen: set to the result of 28D640; compared with the result of 28D640; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Not named yet. Seen: set to the result of 28D640; compared with the result of 28D640; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    [Source("263040 makes an object with the vtable of this class; 262F80 releases it")]
    public GXRenderTarget2D* RenderTarget;
}
