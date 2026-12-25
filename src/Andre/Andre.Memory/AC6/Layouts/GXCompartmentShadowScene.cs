using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXCompartmentShadowScene. Shadows of a scene drawn for a box given by the game, for example in a cutscene, with up to four cascades.</summary>
[GameClass("GXSR::GXCompartmentShadowScene", Vtable = 0x3F97A68, Size = 0x2310)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2310)]
public unsafe struct GXCompartmentShadowScene
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("25879B0 makes the cascades' shadow maps with it")]
    public nint Allocator;

    /// <summary>The shadow map all cascades are drawn into.</summary>
    [FieldOffset(0x10)]
    [Source("25867B0 builds it with the constructor of ShadowMap in GXCascadedShadowScene (263D080); 25876F0 releases it with the function of GXShadowMap (263F930)")]
    public GXShadowMap ShadowMap;

    [FieldOffset(0x160)]
    [Source("25879B0 stores the new GXShadowMap of each cascade here, by its index")]
    public fixed ulong CascadeShadowMaps[4];

    /// <summary>Same place as in GXCascadedShadowScene, seemingly unused here.</summary>
    [FieldOffset(0x180)]
    [Source("2588410 copies it into CacheRenderShadowMap of RenderData (23EFE70); 25876F0 frees it; the constructor sets 0 and nothing was found that makes one")]
    public GXShadowMap* CacheRenderShadowMap;

    /// <summary>Smallest corner of the box that gets shadows.</summary>
    [FieldOffset(0x590)]
    [Source("2588410 copies the two corners from the scene; 2589710 uses their middle and size to place the shadow camera")]
    public Vector4 BoundsMin;

    [FieldOffset(0x5A0)]
    [Source("see BoundsMin")]
    public Vector4 BoundsMax;

    [FieldOffset(0x5B0)]
    public GXViewVolume GXViewVolume;

    /// <summary>Settings of shadow cascade 0, the nearest.</summary>
    [FieldOffset(0x8D0)]
    [Source("25892A0 fills four blocks of 58h bytes like 23F60A0 does; the constructor sets the same defaults")]
    public ShadowCascadeSettings CascadeSettings0;

    /// <summary>Settings of shadow cascade 1.</summary>
    [FieldOffset(0x928)]
    [Source("25892A0, second of the four blocks")]
    public ShadowCascadeSettings CascadeSettings1;

    /// <summary>Settings of shadow cascade 2.</summary>
    [FieldOffset(0x980)]
    [Source("25892A0, third of the four blocks")]
    public ShadowCascadeSettings CascadeSettings2;

    /// <summary>Settings of shadow cascade 3, the farthest.</summary>
    [FieldOffset(0x9D8)]
    [Source("25892A0, last of the four blocks")]
    public ShadowCascadeSettings CascadeSettings3;

    /// <summary>Distance in metres where shadows start.</summary>
    [FieldOffset(0xA30)]
    [Source("25892A0 copies the settings in the same order as 23F60A0 does for the cascaded scene")]
    public float Near;

    /// <summary>Distance in metres where shadows start to fade out.</summary>
    [FieldOffset(0xA34)]
    [Source("25892A0: at least the last cascade's end + 0.1")]
    public float FarFadeStart;

    /// <summary>Metres over which shadows fade out.</summary>
    [FieldOffset(0xA38)]
    [Source("25892A0 adds it to FarFadeStart for the far end")]
    public float FarFadeDistance;

    /// <summary>Distances in metres where one cascade ends and the next begins.</summary>
    [FieldOffset(0xA3C)]
    [Source("25892A0: each at least 0.1 more than the one before; the unused ones hold the far end")]
    public fixed float CascadeSplits[3];

    /// <summary>Metres over which one cascade blends into the next.</summary>
    [FieldOffset(0xA48)]
    [Source("25892A0: each split times the fade scale, at most the length of the next cascade")]
    public fixed float CascadeFadeRanges[3];

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E50; address passed as rcx to 306E660.</summary>
    [FieldOffset(0xA60)]
    public Vector4 Unk_A60;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E60.</summary>
    [FieldOffset(0xA70)]
    public Vector4 Unk_A70;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E70.</summary>
    [FieldOffset(0xA80)]
    public Vector4 Unk_A80;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E80.</summary>
    [FieldOffset(0xA90)]
    public Vector4 Unk_A90;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E90.</summary>
    [FieldOffset(0xAA0)]
    public Vector4 Unk_AA0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1EA0.</summary>
    [FieldOffset(0xAB0)]
    public Vector4 Unk_AB0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1EB0.</summary>
    [FieldOffset(0xAC0)]
    public Vector4 Unk_AC0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1EC0.</summary>
    [FieldOffset(0xAD0)]
    public Vector4 Unk_AD0;

    /// <summary>One matrix of 16 numbers per cascade, from the world to its shadow map.</summary>
    [FieldOffset(0xAE0)]
    [Source("2588410 writes one matrix per cascade")]
    public fixed float CascadeMatrices[64];

    /// <summary>Four numbers per cascade: width, height, x and y of its area, as shares of the shadow map.</summary>
    [FieldOffset(0xC40)]
    [Source("25879B0 stores the size and the place of each cascade's area divided by the size of the shadow map; 2588410 scales each cascade's matrix with the first two and moves it with the others")]
    public fixed float CascadeUvRects[16];

    [FieldOffset(0xC80)]
    [Source("25892A0 makes the shadow maps again when the wanted size differs")]
    public int Width;

    /// <summary>Height of the shadow map in pixels.</summary>
    [FieldOffset(0xC84)]
    [Source("25892A0 makes the shadow maps again when the wanted size differs from it; it stores the same number as in Width")]
    public int Height;

    [FieldOffset(0xCB0)]
    [Source("25879B0 sets it at the end; 25876F0 releases only while it is set")]
    public bool IsCreated;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1FF0.</summary>
    [FieldOffset(0xCC0)]
    public Vector4 Unk_CC0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2000.</summary>
    [FieldOffset(0xCD0)]
    public Vector4 Unk_CD0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2010.</summary>
    [FieldOffset(0xCE0)]
    public Vector4 Unk_CE0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2020.</summary>
    [FieldOffset(0xCF0)]
    public Vector4 Unk_CF0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2030.</summary>
    [FieldOffset(0xD00)]
    public Vector4 Unk_D00;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2040.</summary>
    [FieldOffset(0xD10)]
    public Vector4 Unk_D10;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2050.</summary>
    [FieldOffset(0xD20)]
    public Vector4 Unk_D20;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2060; passed as xmm1 to 29235B0.</summary>
    [FieldOffset(0xD30)]
    public Vector4 Unk_D30;

    /// <summary>Number of cascades in use, 1 to 4.</summary>
    [FieldOffset(0x11E4)]
    [Source("25879B0 stores it and makes that many shadow maps")]
    public int CascadeCount;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2300; compared with GXSR::GXCompartmentShadowScene+2300; points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x11F0)]
    public ulong Unk_11F0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2308; compared with GXSR::GXCompartmentShadowScene+2308; points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x11F8)]
    public ulong Unk_11F8;

    [FieldOffset(0x1200)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x1230)]
    [Source("25879B0 stores the argument and takes the areas of the cascades from it")]
    public nint ShadowAtlas;

    /// <summary>Copy of the shadow data the renderer works with while the next frame is prepared.</summary>
    [FieldOffset(0x1240)]
    [Source("25867B0 constructs it; 2588410 copies shadow map and shader values into it")]
    public CompartmentShadowRenderData RenderData;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; set to GXSR::GXCompartmentShadowScene+11F0.</summary>
    [FieldOffset(0x2300)]
    public ulong Unk_2300;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; set to GXSR::GXCompartmentShadowScene+11F8.</summary>
    [FieldOffset(0x2308)]
    public ulong Unk_2308;
}
