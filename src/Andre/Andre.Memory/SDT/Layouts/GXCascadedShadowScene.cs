using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXCascadedShadowScene. Its size isn't known: the struct ends at the last field found. The sun's shadows, drawn as up to four shadow maps (cascades) that cover growing distances from the camera.</summary>
[GameClass("GXSR::GXCascadedShadowScene", Vtable = 0x32489B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50E0)]
public unsafe struct GXCascadedShadowScene
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("201E60 stores its argument; 202610 makes the shadow maps from it")]
    public nint Allocator;

    /// <summary>The shadow map all cascades are drawn into.</summary>
    [FieldOffset(0x10)]
    [Source("RTTI of the embedded object")]
    public GXShadowMap ShadowMap;

    /// <summary>Shadow map of the first cascade, kept between frames.</summary>
    [FieldOffset(0x150)]
    [Source("202610 makes one per cascade; 202B90 releases them")]
    public GXShadowMap* CachedShadowMap0;

    [FieldOffset(0x158)]
    [Source("202610 makes one per cascade")]
    public GXShadowMap* CachedShadowMap1;

    [FieldOffset(0x160)]
    [Source("202610 makes one per cascade")]
    public GXShadowMap* CachedShadowMap2;

    [FieldOffset(0x168)]
    [Source("202610 makes one per cascade")]
    public GXShadowMap* CachedShadowMap3;

    /// <summary>Shadow map the kept cascades are drawn into.</summary>
    [FieldOffset(0x170)]
    [Source("202610 makes it after the kept shadow maps; 205BF0 draws with it")]
    public GXShadowMap* CacheRenderShadowMap;

    /// <summary>Copies the depth of the kept shadow maps.</summary>
    [FieldOffset(0x900)]
    [Source("202610 makes it; 200B60 loads \"GXRend_CopyShadowMapDepth\"")]
    public nint DepthCopier;

    /// <summary>Settings of shadow cascade 0, 0 being the nearest.</summary>
    [FieldOffset(0x908)]
    [Source("202D00 fills the four blocks of 0x58 bytes")]
    public ShadowCascadeSettings CascadeSettings0;

    /// <summary>Settings of shadow cascade 1, 0 being the nearest.</summary>
    [FieldOffset(0x960)]
    [Source("202D00 fills the four blocks of 0x58 bytes")]
    public ShadowCascadeSettings CascadeSettings1;

    /// <summary>Settings of shadow cascade 2, 0 being the nearest.</summary>
    [FieldOffset(0x9B8)]
    [Source("202D00 fills the four blocks of 0x58 bytes")]
    public ShadowCascadeSettings CascadeSettings2;

    /// <summary>Settings of shadow cascade 3, 0 being the nearest.</summary>
    [FieldOffset(0xA10)]
    [Source("202D00 fills the four blocks of 0x58 bytes")]
    public ShadowCascadeSettings CascadeSettings3;

    [FieldOffset(0xA68)]
    [Source("202610 makes it with 1B0h bytes; 202B90 releases it")]
    public nint ConstantBuffer;

    /// <summary>Distance in metres where shadows start.</summary>
    [FieldOffset(0xA78)]
    [Source("202D00; label Near in 2B9330")]
    public float Near;

    /// <summary>Distance in metres where shadows start to fade out.</summary>
    [FieldOffset(0xA7C)]
    [Source("202D00; label Far Fade Start, at least the last cascade's end + 0.1")]
    public float FarFadeStart;

    /// <summary>Metres over which shadows fade out.</summary>
    [FieldOffset(0xA80)]
    [Source("202D00; label Far Fade Dist")]
    public float FarFadeDistance;

    /// <summary>Distances in metres where one cascade ends and the next begins.</summary>
    [FieldOffset(0xA84)]
    [Source("202D00; labels Cascade Dist 0->1, 1->2 and 2->3")]
    public fixed float CascadeSplits[3];

    /// <summary>Metres over which one cascade blends into the next.</summary>
    [FieldOffset(0xA90)]
    [Source("202D00: each split * Cascade Fade Range Scale")]
    public fixed float CascadeFadeRanges[3];

    /// <summary>Width of one cascade in pixels.</summary>
    [FieldOffset(0xDE0)]
    [Source("202D00 compares it with the wanted size and makes the maps again; 205BF0 draws each cascade in this width")]
    public int CascadeWidth;

    [FieldOffset(0xDE4)]
    [Source("202D00 compares it with the wanted size and makes the maps again; 205BF0 draws each cascade in this height")]
    public int CascadeHeight;

    /// <summary>Each cascade gets its own shadow map instead of an area of the shared one.</summary>
    [FieldOffset(0xDE9)]
    [Source("202610 makes a shadow map per cascade when it is set; 205BF0 then draws no areas inside one map")]
    public bool UsesSeparateMaps;

    /// <summary>Two cascades lie next to each other in the map instead of four in a square.</summary>
    [FieldOffset(0xDEA)]
    [Source("202610 doubles only the width and uses 2 cascades when it is set")]
    public bool UsesSideBySideCascades;

    /// <summary>Seconds one cascade takes to fade to a new shadow map; 0 switches at once.</summary>
    [FieldOffset(0xDF0)]
    [Source("labels \"Cas 0\" to \"Cas 3\" under \"FadeTime\" in 207220; 27D9F0 reads one per cascade as the length of the fade in ScreenSpaceShadow")]
    public fixed float CascadeFadeTimes[4];

    /// <summary>Not named yet. Seen: copied to GXSR::GXCascadedShadowScene+5100; set to 0.</summary>
    [FieldOffset(0xE00)]
    public ulong Unk_E00;

    [FieldOffset(0xE10)]
    [Source("202B90 clears it after releasing everything")]
    public bool IsCreated;

    /// <summary>Whether each cascade is drawn this frame.</summary>
    [FieldOffset(0xE17)]
    [Source("204580 clears it for each cascade and sets it when its map has to be drawn; 202610 sets all without separate maps")]
    public fixed bool DrawsCascade[4];

    /// <summary>Frames each cascade has waited for its drawing.</summary>
    [FieldOffset(0xE1B)]
    [Source("204580 counts it up while a cascade waits and keeps only the longest waiting one; 204B10 clears it when a map is done")]
    public fixed byte WaitingFrames[4];

    [FieldOffset(0xE20)]
    [Source("201E60 and 204580 step through four blocks of 620h bytes")]
    public KeptCascadeState KeptCascade0;

    [FieldOffset(0x1440)]
    [Source("204580, second block of 620h bytes")]
    public KeptCascadeState KeptCascade1;

    [FieldOffset(0x1A60)]
    [Source("204580, third block of 620h bytes")]
    public KeptCascadeState KeptCascade2;

    [FieldOffset(0x2080)]
    [Source("204580, fourth block of 620h bytes")]
    public KeptCascadeState KeptCascade3;

    /// <summary>Number of frames the drawing of each kept map is spread over.</summary>
    [FieldOffset(0x27A0)]
    [Source("label \"divisionNum\" in 207220; 204B10 finishes a map when DrawStep reaches it; the constructor sets 1")]
    public fixed int DrawStepCounts[4];

    /// <summary>Angle in radians the light has to turn before a kept map is drawn anew.</summary>
    [FieldOffset(0x27B0)]
    [Source("labels \"Cascade 0 [Deg]\" to 3 under \"LightDirInvalidationThreshold\" in 207220; 204580 takes the cosine and compares it with the light's turn; the constructor sets 0.1 degrees")]
    public fixed float RedrawAngles[4];

    /// <summary>Number of cascades in use, 1 to 4.</summary>
    [FieldOffset(0x27C0)]
    [Source("202610 stores the count it is given, or 2 for the double width layout; 204580 loops over it")]
    public int CascadeCount;

    [FieldOffset(0x27C8)]
    [Source("202610 makes it in the size of one cascade, which is half the width and height of the shared shadow map; label \"ESMTexture\" in 207220")]
    public GXTexture2D* EsmTexture;

    [FieldOffset(0x27D0)]
    [Source("202610 makes it like EsmTexture; label \"ESMWorkTexture\" in 207220")]
    public GXTexture2D* EsmWorkTexture;

    [FieldOffset(0x27D8)]
    [Source("201E60 constructs it; 203450 locks it while a kept map is swapped")]
    public DLPlainSpinLock Lock;

    /// <summary>Copy of ShadowMap for the frame being drawn.</summary>
    [FieldOffset(0x27F0)]
    [Source("205BF0 copies ShadowMap here")]
    public GXShadowMap RenderShadowMap;

    [FieldOffset(0x2E30)]
    [Source("205BF0 copies CacheRenderShadowMap here")]
    public GXShadowMap RenderCacheShadowMap;

    /// <summary>Not named yet. Seen: set to GXSR::GXCascadedShadowScene+27C8 EsmTexture; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x50D0)]
    public ulong Unk_50D0;

    /// <summary>Not named yet. Seen: set to GXSR::GXCascadedShadowScene+27D0 EsmWorkTexture; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x50D8)]
    public ulong Unk_50D8;
}
