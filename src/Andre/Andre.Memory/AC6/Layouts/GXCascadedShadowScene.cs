using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXCascadedShadowScene. Its size isn't known: the struct ends at the last field found. The sun's shadows, drawn as up to four shadow maps (cascades) that cover growing distances from the camera.</summary>
[GameClass("GXSR::GXCascadedShadowScene")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2BE4)]
public unsafe struct GXCascadedShadowScene
{
    [FieldOffset(0x8)]
    [Source("23F3940 makes the shadow maps with it")]
    public nint Allocator;

    /// <summary>The shadow map all cascades are drawn into.</summary>
    [FieldOffset(0x10)]
    [Source("the constructor 23EF590 calls 263D080, the constructor of GXShadowMap, on it")]
    public GXShadowMap ShadowMap;

    /// <summary>Shadow map of the first cascade, kept between frames.</summary>
    [FieldOffset(0x160)]
    [Source("23F3940 creates one per cascade, text CacheShadowMap")]
    public GXShadowMap* CachedShadowMap0;

    [FieldOffset(0x168)]
    [Source("23F3940, text CacheShadowMap")]
    public GXShadowMap* CachedShadowMap1;

    [FieldOffset(0x170)]
    [Source("23F3940, text CacheShadowMap")]
    public GXShadowMap* CachedShadowMap2;

    [FieldOffset(0x178)]
    [Source("23F3940, text CacheShadowMap")]
    public GXShadowMap* CachedShadowMap3;

    /// <summary>Shadow map the kept cascades are drawn into.</summary>
    [FieldOffset(0x180)]
    [Source("23F3940 names its texture CacheRenderShadowMap")]
    public GXShadowMap* CacheRenderShadowMap;

    /// <summary>Copies the depth of the kept shadow maps.</summary>
    [FieldOffset(0x910)]
    [Source("23F3940 makes it and loads \"GXRend_CopyShadowMapDepth\" for it (23F4470)")]
    public nint DepthCopier;

    /// <summary>Settings of shadow cascade 0, the nearest.</summary>
    [FieldOffset(0x918)]
    [Source("23F60A0 fills the four blocks of 58h bytes and copies each into the kept shadow map of its cascade")]
    public ShadowCascadeSettings CascadeSettings0;

    /// <summary>Settings of shadow cascade 1.</summary>
    [FieldOffset(0x970)]
    [Source("23F60A0, second of the four blocks")]
    public ShadowCascadeSettings CascadeSettings1;

    /// <summary>Settings of shadow cascade 2.</summary>
    [FieldOffset(0x9C8)]
    [Source("23F60A0, third of the four blocks")]
    public ShadowCascadeSettings CascadeSettings2;

    /// <summary>Settings of shadow cascade 3, the farthest.</summary>
    [FieldOffset(0xA20)]
    [Source("23F60A0, last of the four blocks")]
    public ShadowCascadeSettings CascadeSettings3;

    /// <summary>Distance in metres where shadows start.</summary>
    [FieldOffset(0xA78)]
    [Source("23F60A0 and 23F02A0 fill it from the settings; label Near in 23F9EB0")]
    public float Near;

    /// <summary>Distance in metres where shadows start to fade out.</summary>
    [FieldOffset(0xA7C)]
    [Source("23F02A0; label Far Fade Start in 23F9EB0, at least the last cascade's end + 0.1")]
    public float FarFadeStart;

    /// <summary>Metres over which shadows fade out.</summary>
    [FieldOffset(0xA80)]
    [Source("23F02A0; label Far Fade Dist in 23F9EB0")]
    public float FarFadeDistance;

    /// <summary>Distances in metres where one cascade ends and the next begins.</summary>
    [FieldOffset(0xA84)]
    [Source("23F02A0; labels Cascade Dist 0->1, 1->2 and 2->3 in 23F9EB0")]
    public fixed float CascadeSplits[3];

    /// <summary>Metres over which one cascade blends into the next.</summary>
    [FieldOffset(0xA90)]
    [Source("23F02A0: each split * Cascade Fade Range Scale, at most the distance to the next split")]
    public fixed float CascadeFadeRanges[3];

    /// <summary>A kept shadow map is moved along with the camera and only the new part is drawn.</summary>
    [FieldOffset(0xA9C)]
    [Source("label Enable CacheSlide in 23F0CB0; 23F22C0 reuses the old shadow map only when it is set")]
    public bool AllowsCacheSlide;

    /// <summary>Only one cascade that needs it is drawn again per frame.</summary>
    [FieldOffset(0xA9D)]
    [Source("label UpdateCull in 23F0CB0; 23F66A0 redraws every waiting cascade at once when it is not set")]
    public bool CullsUpdates;

    /// <summary>Debug values, one per cascade.</summary>
    [FieldOffset(0xAA0)]
    [Source("labels CopyIdx 0 to 3 in 23F0CB0")]
    public fixed int CopyIndices[4];

    /// <summary>Frames after which even a turn of the light below LightAngleThresholds has a cascade drawn again.</summary>
    [FieldOffset(0xBD0)]
    [Source("label ForceUpdateWaitFrame in 23F0CB0; 23F66A0 asks for a redraw at any change of the light once a cascade has waited this many frames")]
    public int ForceUpdateWaitFrames;

    /// <summary>Fits the shadow maps to a fixed field of view.</summary>
    [FieldOffset(0xBD4)]
    [Source("label Enabled under Fixed Fov in 23F0CB0; 23F66A0 then puts FixedFov in the camera")]
    public bool UsesFixedFov;

    /// <summary>Field of view for UsesFixedFov.</summary>
    [FieldOffset(0xBD8)]
    [Source("label Fov under Fixed Fov in 23F0CB0; 23F66A0 uses it in place of the camera's own")]
    public float FixedFov;

    /// <summary>One matrix of 16 numbers per cascade, from the world to its shadow map.</summary>
    [FieldOffset(0xC60)]
    [Source("23F4BB0 copies the 190h bytes at BE0 for the renderer, the matrices lie 80h bytes in; 2588410 fills the same block of GXCompartmentShadowScene")]
    public fixed float CascadeMatrices[64];

    /// <summary>Area of the first cascade in the shadow map: left, top, right, bottom in pixels.</summary>
    [FieldOffset(0xD70)]
    [Source("23F22C0 passes four numbers per cascade as the drawing area with text ShadowBuffer")]
    public fixed int CascadeRect0[4];

    [FieldOffset(0xD80)]
    [Source("23F22C0, second of four")]
    public fixed int CascadeRect1[4];

    [FieldOffset(0xD90)]
    [Source("23F22C0, third of four")]
    public fixed int CascadeRect2[4];

    [FieldOffset(0xDA0)]
    [Source("23F22C0, fourth of four")]
    public fixed int CascadeRect3[4];

    /// <summary>Width and height of the shadow map of each cascade.</summary>
    [FieldOffset(0xDF0)]
    [Source("23F60A0 makes the shadow maps again when the resolution of a cascade differs and stores it here twice")]
    public fixed int CascadeMapSizes[8];

    /// <summary>Shadow maps are kept over several frames and only redrawn when needed.</summary>
    [FieldOffset(0xE11)]
    [Source("23F66A0 picks the cascades to redraw only when it is set, and 23F22C0 tests it")]
    public bool KeepsShadowMaps;

    /// <summary>Seconds the change from an old to a new shadow map takes, one per cascade.</summary>
    [FieldOffset(0xE18)]
    [Source("labels Cas 0 to 3 under FadeTime in 23F0CB0; 25D09E0 starts its fade with them")]
    public fixed float CascadeFadeTimes[4];

    [FieldOffset(0xE34)]
    [Source("23F60A0 stores the cascade count of the settings when it makes the shadow maps again")]
    public int CreatedCascadeCount;

    [FieldOffset(0xE38)]
    [Source("23F3940 sets it at the end")]
    public bool IsCreated;

    /// <summary>Cascades that are drawn again this frame.</summary>
    [FieldOffset(0xE3B)]
    [Source("23F66A0 sets it for a cascade whose kept shadow map is missing or no longer fits, else clears it; with CullsUpdates it stays set only for the one that waited longest")]
    public fixed bool CascadeNeedsRedraw[4];

    /// <summary>One counter per cascade.</summary>
    [FieldOffset(0xE3F)]
    [Source("23F66A0 raises it each frame a cascade waits for its redraw and sets 0 when it is drawn")]
    public fixed byte RedrawWaitFrames[4];

    /// <summary>State of the kept shadow map of cascade 0.</summary>
    [FieldOffset(0xE50)]
    [Source("23F66A0 goes through four blocks of 1A0h bytes")]
    public ShadowCascadeCache CascadeCache0;

    /// <summary>State of the kept shadow map of cascade 1.</summary>
    [FieldOffset(0xFF0)]
    [Source("23F66A0, second of the four blocks")]
    public ShadowCascadeCache CascadeCache1;

    /// <summary>State of the kept shadow map of cascade 2.</summary>
    [FieldOffset(0x1190)]
    [Source("23F66A0, third of the four blocks")]
    public ShadowCascadeCache CascadeCache2;

    /// <summary>State of the kept shadow map of cascade 3.</summary>
    [FieldOffset(0x1330)]
    [Source("23F66A0, last of the four blocks")]
    public ShadowCascadeCache CascadeCache3;

    /// <summary>Part of the shadow map that is drawn this frame.</summary>
    [FieldOffset(0x14D4)]
    [Source("23F66A0 sets 0 when it starts a redraw in parts, adds 1 per frame and ends at the last of DivisionCounts")]
    public int DrawnPart;

    [FieldOffset(0x15C0)]
    [Source("23F66A0 sets it when the last part of a shadow map is reached and clears it otherwise")]
    public bool IsRedrawFinished;

    [FieldOffset(0x15D0)]
    [Source("23F66A0 stores the cascade it redraws in parts, -1 while there is none; starts at -1")]
    public int RedrawnCascade;

    /// <summary>Parts a shadow map is drawn in, one part per frame.</summary>
    [FieldOffset(0x16D4)]
    [Source("label divisionNum in 23F0CB0, one per cascade; 23F66A0 spreads the redraw over this many frames")]
    public fixed int DivisionCounts[4];

    /// <summary>How far the light may turn before the shadow map of a cascade is drawn again.</summary>
    [FieldOffset(0x16E4)]
    [Source("labels Cascade 0 to 3 [Deg] under LightDirInvalidationThreshold in 23F0CB0; 23F66A0 compares the light's direction with it")]
    public fixed float LightAngleThresholds[4];

    /// <summary>Number of cascades in use, 1 to 4.</summary>
    [FieldOffset(0x16F4)]
    [Source("23F3940 stores it from the setup; 23F22C0 loops over it")]
    public int CascadeCount;

    [FieldOffset(0x1710)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x1740)]
    [Source("23F3940 stores the argument and takes the areas of the cascades from it")]
    public nint ShadowAtlas;

    /// <summary>Changes the resolution of the shadow maps in steps.</summary>
    [FieldOffset(0x1748)]
    [Source("label Gradually Scaling Enabled in 23F0CB0")]
    public bool ScalesGradually;

    /// <summary>Pixels per step for ScalesGradually.</summary>
    [FieldOffset(0x174C)]
    [Source("label Scaling Step[pix] in 23F0CB0; 128 by default, 23EF590")]
    public int ScalingStep;

    /// <summary>Copy of the shadow data the renderer works with while the next frame is prepared.</summary>
    [FieldOffset(0x1760)]
    [Source("23EF590 constructs it; 23F4BB0 copies shadow maps, caches and shader values into it")]
    public CascadedShadowRenderData RenderData;
}
