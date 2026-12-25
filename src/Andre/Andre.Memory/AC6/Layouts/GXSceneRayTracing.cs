using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXSceneContext points to at 0xC148. It has no vtable, so the game doesn't tell its name. Ray tracing textures and settings of a scene.</summary>
[GameClass("GXSR::GXSceneContext+C148")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1BC)]
public unsafe struct GXSceneRayTracing
{
    [FieldOffset(0x0)]
    [Source("function 25D3D30 makes the ambient occlusion textures only when it is set")]
    public bool MakesAoTextures;

    [FieldOffset(0x1)]
    [Source("function 25D3D30 makes the sun shadow textures only when it is set")]
    public bool MakesSunShadowTextures;

    [FieldOffset(0x2)]
    [Source("function 25D3D30 halves the width and height of the sun shadow texture when set")]
    public bool IsSunShadowHalfSize;

    [FieldOffset(0x4)]
    [Source("function 25D3800 stores the new size and makes the textures again")]
    public uint Width;

    [FieldOffset(0x8)]
    [Source("function 25D3800 stores the new size and makes the textures again")]
    public uint Height;

    /// <summary>Ray-traced ambient occlusion, at half size.</summary>
    [FieldOffset(0x10)]
    [Source("function 25D3070 hands it out while ambient occlusion is on")]
    public GXTexture2D* AoTexture;

    /// <summary>Ray-traced sun shadow.</summary>
    [FieldOffset(0x18)]
    [Source("function 25D3540 hands it out while the sun shadow is on")]
    public GXTexture2D* SunShadowTexture;

    [FieldOffset(0x20)]
    public GXTexture2D* GXTexture2D;

    [FieldOffset(0x28)]
    public GXTexture2D* GXTexture2D_28;

    [FieldOffset(0x30)]
    public GXTexture2D* GXTexture2D_30;

    [FieldOffset(0x40)]
    public GXTexture2D* GXTexture2D_40;

    /// <summary>Ray tracing is on for this scene.</summary>
    [FieldOffset(0x50)]
    [Source("function 25D3720 needs it and the RaytracingEnabled quality setting")]
    public bool IsEnabled;

    /// <summary>Ambient occlusion is ray traced, if RaytracedAoEnabled allows it too.</summary>
    [FieldOffset(0x54)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"Enable AO\"; the values stand in the order of the debug page 25C66A0")]
    public bool AoEnabled;

    /// <summary>The sun shadow is ray traced, if RaytracedSunShadowEnabled allows it too.</summary>
    [FieldOffset(0x55)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"Enable DirLightShadow\"; the values stand in the order of the debug page 25C66A0")]
    public bool SunShadowEnabled;

    [FieldOffset(0x58)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"DirLightShadow Ray LengthMin\"; the values stand in the order of the debug page 25C66A0")]
    public float SunShadowRayMinLength;

    [FieldOffset(0x5C)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"DirLightShadow Ray LengthMax\"; the values stand in the order of the debug page 25C66A0")]
    public float SunShadowRayMaxLength;

    /// <summary>Rays per pixel for the sun shadow, before the quality setting.</summary>
    [FieldOffset(0x60)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"DirLightShadow Ray SampleCount\"; the values stand in the order of the debug page 25C66A0")]
    public int SunShadowRayCount;

    /// <summary>Rays respect the transparent parts of textures.</summary>
    [FieldOffset(0x64)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"DirLightShadow Ray EnableAlpha\"; the values stand in the order of the debug page 25C66A0")]
    public bool SunShadowRayAlpha;

    /// <summary>Size of the cone the sun shadow rays spread over.</summary>
    [FieldOffset(0x68)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"DirLightShadow ConeRadius\"; the values stand in the order of the debug page 25C66A0")]
    public float SunShadowConeRadius;

    [FieldOffset(0x6C)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"DirLightShadow AdjustRayStartPosition\"; the values stand in the order of the debug page 25C66A0")]
    public bool SunShadowAdjustsRayStart;

    [FieldOffset(0x70)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"DirLightShadow PostProcess EnableDenoise\"; the values stand in the order of the debug page 25C66A0")]
    public bool SunShadowDenoise;

    /// <summary>Share of the previous frames kept while denoising.</summary>
    [FieldOffset(0x88)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"DirLightShadow PostProcess FeedbackWeight\"; the values stand in the order of the debug page 25C66A0")]
    public float SunShadowFeedbackWeight;

    /// <summary>Distance at which the ray-traced sun shadow starts to fade.</summary>
    [FieldOffset(0x90)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"DirLightShadow Composite FadeStartDist\"; the values stand in the order of the debug page 25C66A0")]
    public float SunShadowFadeStart;

    /// <summary>Distance over which it fades out.</summary>
    [FieldOffset(0x94)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"DirLightShadow Composite FadeRangeDist\"; the values stand in the order of the debug page 25C66A0")]
    public float SunShadowFadeRange;

    [FieldOffset(0x98)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO Ray LengthMin\"; the values stand in the order of the debug page 25C66A0")]
    public float AoRayMinLength;

    [FieldOffset(0x9C)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO Ray LengthMax\"; the values stand in the order of the debug page 25C66A0")]
    public float AoRayMaxLength;

    /// <summary>Rays per pixel for ambient occlusion, before the quality setting.</summary>
    [FieldOffset(0xA0)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO Ray SampleCount\"; the values stand in the order of the debug page 25C66A0")]
    public int AoRayCount;

    /// <summary>Rays respect the transparent parts of textures.</summary>
    [FieldOffset(0xA4)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO Ray EnableAlpha\"; the values stand in the order of the debug page 25C66A0")]
    public bool AoRayAlpha;

    [FieldOffset(0xA8)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO Scale\"; the values stand in the order of the debug page 25C66A0")]
    public float AoScale;

    [FieldOffset(0xAC)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO Offset\"; the values stand in the order of the debug page 25C66A0")]
    public float AoOffset;

    [FieldOffset(0xB0)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO PostProcess EnableDenoise\"; the values stand in the order of the debug page 25C66A0")]
    public bool AoDenoise;

    /// <summary>Passes of the blur that removes noise.</summary>
    [FieldOffset(0xB4)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO PostProcess ATrousFilterSteps\"; the values stand in the order of the debug page 25C66A0")]
    public float AoFilterSteps;

    /// <summary>Share of the previous frames kept while denoising.</summary>
    [FieldOffset(0xC8)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO PostProcess FeedbackWeight\"; the values stand in the order of the debug page 25C66A0")]
    public float AoFeedbackWeight;

    /// <summary>Distance at which ray-traced ambient occlusion starts to fade.</summary>
    [FieldOffset(0xD0)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO Composite FadeStartDist\"; the values stand in the order of the debug page 25C66A0")]
    public float AoFadeStart;

    /// <summary>Distance over which it fades out.</summary>
    [FieldOffset(0xD4)]
    [Source("function 25D3850 copies the RayTracing GPARAM value \"AO Composite FadeRangeDist\"; the values stand in the order of the debug page 25C66A0")]
    public float AoFadeRange;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x1A8)]
    [Source("getter 25D3370; 2320BD0 looks up the first GPARAM row with it")]
    public fixed int ConfigFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0x1B0)]
    [Source("getter 25D3390; 2320BD0 looks up the second GPARAM row with it")]
    public fixed int ConfigTo[2];

    /// <summary>Weight between the two GPARAM rows.</summary>
    [FieldOffset(0x1B8)]
    [Source("getter 25D33B0; 2320BD0 blends the two rows with it")]
    public float ConfigBlend;
}
