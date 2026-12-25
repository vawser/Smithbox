using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXSceneContext points to at 0xC530. It has no vtable, so the game doesn't tell its name. Ray tracing textures and settings of a scene.</summary>
[GameClass("GXSR::GXSceneContext+C530", Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct GXSceneRayTracing
{
    [FieldOffset(0x0)]
    [Source("function 1BFE390 makes AoTexture only when it is set")]
    public bool MakesAoTextures;

    [FieldOffset(0x1)]
    [Source("function 1BFE390 makes SunShadowTexture only when it is set")]
    public bool MakesSunShadowTextures;

    [FieldOffset(0x2)]
    [Source("function 1BFE390 halves the width and height of SunShadowTexture when set")]
    public bool IsSunShadowHalfSize;

    [FieldOffset(0x8)]
    [Source("textures are made again when it changes")]
    public uint Width;

    [FieldOffset(0xC)]
    [Source("textures are made again when it changes")]
    public uint Height;

    /// <summary>Ray-traced ambient occlusion, at half size.</summary>
    [FieldOffset(0x10)]
    [Source("function 1BFD590 hands it out while AO is on")]
    public GXTexture2D* AoTexture;

    /// <summary>Ray-traced sun shadow.</summary>
    [FieldOffset(0x18)]
    [Source("function 1BFDCE0 hands it out while the sun shadow is on")]
    public GXTexture2D* SunShadowTexture;

    [FieldOffset(0x20)]
    public GXTexture2D* GXTexture2D;

    /// <summary>Not named yet. Seen: set to a new object of 70h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of GXSR::GXSceneContext+C530+28.</summary>
    [FieldOffset(0x28)]
    public GXSceneRayTracing_28* Unk_28;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXTexture2D+0; compared with the result of 1C46070; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public GXTexture2D* GXTexture2D_38;

    [FieldOffset(0x48)]
    public GXTexture2D* GXTexture2D_48;

    /// <summary>Ray tracing is on for this scene.</summary>
    [FieldOffset(0x58)]
    [Source("function 1BFDFE0 needs it and the RaytracingEnabled quality setting")]
    public bool IsEnabled;

    [FieldOffset(0x5C)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"Enable AO\"; tested together with RaytracedAoEnabled")]
    public bool AoEnabled;

    [FieldOffset(0x5D)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"Enable DirLightShadow\"; tested together with RaytracedSunShadowEnabled")]
    public bool SunShadowEnabled;

    [FieldOffset(0x60)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"DirLightShadow Ray LengthMin\"")]
    public float SunShadowRayMinLength;

    [FieldOffset(0x64)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"DirLightShadow Ray LengthMax\"")]
    public float SunShadowRayMaxLength;

    /// <summary>Rays per pixel for the sun shadow, before the quality setting.</summary>
    [FieldOffset(0x68)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"DirLightShadow Ray SampleCount\"")]
    public int SunShadowRayCount;

    /// <summary>Rays respect the transparent parts of textures.</summary>
    [FieldOffset(0x6C)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"DirLightShadow Ray EnableAlpha\"")]
    public bool SunShadowRayAlpha;

    /// <summary>Size of the cone the sun shadow rays spread over.</summary>
    [FieldOffset(0x70)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"DirLightShadow ConeRadius\"")]
    public float SunShadowConeRadius;

    [FieldOffset(0x74)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"DirLightShadow AdjustRayStartPosition\"")]
    public bool SunShadowAdjustsRayStart;

    [FieldOffset(0x78)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"DirLightShadow PostProcess EnableDenoise\"")]
    public bool SunShadowDenoise;

    /// <summary>Share of the previous frames kept while denoising.</summary>
    [FieldOffset(0x90)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"DirLightShadow PostProcess FeedbackWeight\"")]
    public float SunShadowFeedbackWeight;

    /// <summary>Distance at which the ray-traced sun shadow starts to fade.</summary>
    [FieldOffset(0x98)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"DirLightShadow Composite FadeStartDist\"")]
    public float SunShadowFadeStart;

    /// <summary>Distance over which it fades out.</summary>
    [FieldOffset(0x9C)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"DirLightShadow Composite FadeRangeDist\"")]
    public float SunShadowFadeRange;

    [FieldOffset(0xA0)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO Ray LengthMin\"")]
    public float AoRayMinLength;

    [FieldOffset(0xA4)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO Ray LengthMax\"")]
    public float AoRayMaxLength;

    /// <summary>Rays per pixel for ambient occlusion, before the quality setting.</summary>
    [FieldOffset(0xA8)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO Ray SampleCount\"")]
    public int AoRayCount;

    /// <summary>Rays respect the transparent parts of textures.</summary>
    [FieldOffset(0xAC)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO Ray EnableAlpha\"")]
    public bool AoRayAlpha;

    [FieldOffset(0xB0)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO Scale\"")]
    public float AoScale;

    [FieldOffset(0xB4)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO Offset\"")]
    public float AoOffset;

    [FieldOffset(0xB8)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO PostProcess EnableDenoise\"")]
    public bool AoDenoise;

    /// <summary>Passes of the blur that removes noise.</summary>
    [FieldOffset(0xBC)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO PostProcess ATrousFilterSteps\"")]
    public float AoFilterSteps;

    /// <summary>Share of the previous frames kept while denoising.</summary>
    [FieldOffset(0xD0)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO PostProcess FeedbackWeight\"")]
    public float AoFeedbackWeight;

    /// <summary>Distance at which ray-traced ambient occlusion starts to fade.</summary>
    [FieldOffset(0xD8)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO Composite FadeStartDist\"")]
    public float AoFadeStart;

    /// <summary>Distance over which it fades out.</summary>
    [FieldOffset(0xDC)]
    [Source("function 1BFE054 copies the RayTracing GPARAM value \"AO Composite FadeRangeDist\"")]
    public float AoFadeRange;
}
