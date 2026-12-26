using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXSSAOFilter. Ambient occlusion: darkens creases and contact areas, calculated in screen space.</summary>
[GameClass("GXBS::GXSSAOFilter", Vtable = 0x324CEF8, Size = 0x2D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D0)]
public unsafe struct GXSSAOFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The texture whose size the filter is made for.</summary>
    [FieldOffset(0x8)]
    [Source("first word of the setup 23B450 copies; it takes the width and height from this texture")]
    public nint SizeSourceTexture;

    /// <summary>Varies the samples from frame to frame when reprojection is off.</summary>
    [FieldOffset(0x10)]
    [Source("23B450 copies it from the third word of the setup, which 13DD90 sets for one kind of scene; 23C850 sets FrameParity from the frame counter only when it is not 0")]
    public bool AlternatesSamples;

    /// <summary>Half size work image.</summary>
    [FieldOffset(0x18)]
    [Source("23B450 makes it half the size; label SSAO Tex Temp 0 in 23E5C0")]
    public GXRenderTarget2D* HalfTexture0;

    [FieldOffset(0x20)]
    [Source("23B450 makes it half the size; label SSAO Tex Temp 1 in 23E5C0")]
    public GXRenderTarget2D* HalfTexture1;

    /// <summary>Half size depth.</summary>
    [FieldOffset(0x28)]
    [Source("23B450 makes it half size with one float per pixel; label ScaledDepth 2x2 in 23E5C0")]
    public GXRenderTarget2D* HalfDepthTexture;

    /// <summary>The finished occlusion, at half the size of the picture.</summary>
    [FieldOffset(0x30)]
    [Source("23B450 creates it with half the width and height; label SSAO Tex in 23E5C0; 23B880 returns its texture")]
    public GXRenderToTexture AoTarget;

    /// <summary>The occlusion scaled back up to the size of the picture.</summary>
    [FieldOffset(0x98)]
    [Source("23B450 creates it in full size; 23C850 scales AoTarget up into it with 23E1F0; 23B880 returns it when upscaling is on")]
    public GXRenderToTexture UpscaledAoTarget;

    [FieldOffset(0x130)]
    [Source("23B450 makes it with 30h bytes; 23C850 fills it once and binds it for all passes")]
    public nint CommonConstantBuffer;

    [FieldOffset(0x140)]
    [Source("23B450 makes it with 100h bytes; 23D690, the pass that calculates the occlusion, fills it")]
    public nint AoConstantBuffer;

    [FieldOffset(0x150)]
    [Source("23B450 makes it with 120h bytes; 23C850 fills it with the settings")]
    public nint SettingsConstantBuffer;

    /// <summary>When true, the settings below keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x160)]
    [Source("label Ignore setup from outside in 23E5C0; the constructor sets 0")]
    public bool IgnoresSettings;

    [FieldOffset(0x164)]
    [Source("label UseNormal in 23E5C0; 23C850 picks the shader with it")]
    public bool UseNormal;

    /// <summary>Reuses the last frame's result.</summary>
    [FieldOffset(0x165)]
    [Source("label UseReProj in 23E5C0; 23C850 tests it")]
    public bool UseReprojection;

    /// <summary>Reduces trails left by reprojection.</summary>
    [FieldOffset(0x166)]
    [Source("label PreventGhost in 23E5C0; 23C850 tests it")]
    public bool PreventGhost;

    [FieldOffset(0x168)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float SampleOffset;

    /// <summary>Strength of the darkening.</summary>
    [FieldOffset(0x16C)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float AoScale;

    [FieldOffset(0x170)]
    [Source("label AO Offset in 23E5C0; 23C850 hands it to the shader")]
    public float AoOffset;

    [FieldOffset(0x174)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float KernelScaleBaseDistance;

    [FieldOffset(0x178)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float KernelScaleMin;

    [FieldOffset(0x17C)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float KernelScaleMax;

    /// <summary>How much of the last frame's result is kept.</summary>
    [FieldOffset(0x180)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float PrevFrameStrength;

    [FieldOffset(0x184)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float PrevFrameDepthAware;

    /// <summary>Depth difference, as a rate, above which the last frame is not reused.</summary>
    [FieldOffset(0x188)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float PrevFrameDepthRejectRate;

    [FieldOffset(0x18C)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float GeomBentOffset;

    /// <summary>Calculates at a lower resolution and scales the result up.</summary>
    [FieldOffset(0x194)]
    [Source("label EnableUpScale in 23E5C0; 23B880 then returns UpscaledAoTarget")]
    public bool IsUpscaleEnabled;

    /// <summary>Distance in metres where the effect starts to fade out.</summary>
    [FieldOffset(0x198)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float DepthFadeStart;

    /// <summary>Metres over which the effect fades out.</summary>
    [FieldOffset(0x19C)]
    [Source("label in 23E5C0; 23C850 hands it to the shader")]
    public float DepthFadeRange;

    [FieldOffset(0x1A0)]
    [Source("label PrecisionDepth in 23E5C0; 23C850 hands it to the shader")]
    public float PrecisionDepth;

    /// <summary>Not named yet. Seen: divss 1080f.</summary>
    [FieldOffset(0x1A4)]
    public uint Unk_1A4;

    /// <summary>Alternates 0 and 1 to vary the samples between frames.</summary>
    [FieldOffset(0x234)]
    [Source("23C850 stores the frame counter's lowest bit, or 0 when AlternatesSamples is 0; not written while reprojection is used")]
    public uint FrameParity;

    /// <summary>Pixel shaders of the passes.</summary>
    [FieldOffset(0x238)]
    [Source("23B080 clears it; the 18 names are listed at 3114A10")]
    public fixed ulong PixelShaders[18];
}
