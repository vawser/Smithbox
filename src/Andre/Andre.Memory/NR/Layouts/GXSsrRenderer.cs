using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXSceneContext points to at 0xC380. It has no vtable, so the game doesn't tell its name. Screen space reflections.</summary>
[GameClass("GXSR::GXSceneContext+C380", Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct GXSsrRenderer
{
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>Reflections are switched on by the GPARAM row.</summary>
    [FieldOffset(0x1C)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Enable\"")]
    public bool GparamEnabled;

    [FieldOffset(0x20)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"TraverseMode\"")]
    public int TraverseMode;

    [FieldOffset(0x24)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Ray Trace Step Scale Min\"")]
    public float RayTraceStepScaleMin;

    [FieldOffset(0x28)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Ray Trace Step Scale Max\"")]
    public float RayTraceStepScaleMax;

    [FieldOffset(0x2C)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Depth Reject Threshold\"")]
    public float DepthRejectThreshold;

    [FieldOffset(0x30)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Shininess Reject Threshold\"")]
    public float ShininessRejectThreshold;

    [FieldOffset(0x34)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Fade To Viewer Start\"")]
    public float FadeToViewerStart;

    [FieldOffset(0x38)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Fresnel Reject Threshold\"")]
    public float FresnelRejectThreshold;

    [FieldOffset(0x3C)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Geom Crack Detect Factor\"")]
    public float GeomCrackDetectFactor;

    [FieldOffset(0x44)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Depth Fade Range\"")]
    public float DepthFadeRange;

    [FieldOffset(0x48)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Display Mip Scale\"")]
    public float DisplayMipScale;

    [FieldOffset(0x4C)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Display Mip Offset\"")]
    public float DisplayMipOffset;

    [FieldOffset(0x50)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Tex Blur Sigma\"")]
    public float TexBlurSigma;

    [FieldOffset(0x54)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Tex Blur Sigma for Mip\"")]
    public float TexBlurSigmaForMip;

    [FieldOffset(0x58)]
    [Source("function 1DB9460 copies the SSR GPARAM value \"Alpha Boost\"")]
    public float AlphaBoost;

    [FieldOffset(0x70)]
    [Source("function 1BBE100 reports reflections only when this and GparamEnabled are on; starts as on")]
    public bool IsEnabled;

    [FieldOffset(0x71)]
    public byte Unk_71;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x78)]
    [Source("function 1DB9460 fetches the first SSR row with it")]
    public fixed int ConfigFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0x80)]
    [Source("function 1DB9460 fetches the second SSR row with it")]
    public fixed int ConfigTo[2];

    [FieldOffset(0x88)]
    [Source("function 1DB9460 passes it as the weight between the two rows")]
    public float ConfigBlend;

    [FieldOffset(0x90)]
    [Source("constructed in place at 1DB8E77")]
    public GXDepthStencilBuffer DepthBuffer;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    [Source("class known from its constructor")]
    public GXRenderTarget2D* RenderTarget;
}
