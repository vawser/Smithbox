using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXCascadedShadowScene. Its size isn't known: the struct ends at the last field found. The sun's shadows, drawn as up to four shadow maps (cascades) that cover growing distances from the camera.</summary>
[GameClass("GXSR::GXCascadedShadowScene", Vtable = 0x2F27B78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B80)]
public unsafe struct GXCascadedShadowScene
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>The shadow map all cascades are drawn into.</summary>
    [FieldOffset(0x10)]
    [Source("RTTI of the embedded object")]
    public GXShadowMap ShadowMap;

    /// <summary>Shadow map of the first cascade, kept between frames.</summary>
    [FieldOffset(0x160)]
    [Source("1AE5DF0 creates one per cascade, text CacheShadowMap")]
    public GXShadowMap* CachedShadowMap0;

    [FieldOffset(0x168)]
    [Source("1AE5DF0, text CacheShadowMap")]
    public GXShadowMap* CachedShadowMap1;

    [FieldOffset(0x170)]
    [Source("1AE5DF0, text CacheShadowMap")]
    public GXShadowMap* CachedShadowMap2;

    [FieldOffset(0x178)]
    [Source("1AE5DF0, text CacheShadowMap")]
    public GXShadowMap* CachedShadowMap3;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x910)]
    public ulong Unk_910;

    /// <summary>Settings of shadow cascade 0, 0 being the nearest.</summary>
    [FieldOffset(0x918)]
    [Source("1AE82D0 fills the four blocks of 0x58 bytes")]
    public ShadowCascadeSettings CascadeSettings0;

    /// <summary>Settings of shadow cascade 1, 0 being the nearest.</summary>
    [FieldOffset(0x970)]
    [Source("1AE82D0 fills the four blocks of 0x58 bytes")]
    public ShadowCascadeSettings CascadeSettings1;

    /// <summary>Settings of shadow cascade 2, 0 being the nearest.</summary>
    [FieldOffset(0x9C8)]
    [Source("1AE82D0 fills the four blocks of 0x58 bytes")]
    public ShadowCascadeSettings CascadeSettings2;

    /// <summary>Settings of shadow cascade 3, 0 being the nearest.</summary>
    [FieldOffset(0xA20)]
    [Source("1AE82D0 fills the four blocks of 0x58 bytes")]
    public ShadowCascadeSettings CascadeSettings3;

    /// <summary>Distance in metres where shadows start.</summary>
    [FieldOffset(0xA78)]
    [Source("1AE82D0; label Near in 1BB6070")]
    public float Near;

    /// <summary>Distance in metres where shadows start to fade out.</summary>
    [FieldOffset(0xA7C)]
    [Source("1AE82D0; label Far Fade Start, at least the last cascade's end + 0.1")]
    public float FarFadeStart;

    /// <summary>Metres over which shadows fade out.</summary>
    [FieldOffset(0xA80)]
    [Source("1AE82D0; label Far Fade Dist")]
    public float FarFadeDistance;

    /// <summary>Distances in metres where one cascade ends and the next begins.</summary>
    [FieldOffset(0xA84)]
    [Source("1AE82D0; labels Cascade Dist 0->1, 1->2 and 2->3")]
    public fixed float CascadeSplits[3];

    /// <summary>Metres over which one cascade blends into the next.</summary>
    [FieldOffset(0xA90)]
    [Source("1AE82D0: each split * Cascade Fade Range Scale")]
    public fixed float CascadeFadeRanges[3];

    [FieldOffset(0xBE0)]
    public Vector4 Unk_BE0;

    [FieldOffset(0xBF0)]
    public Vector4 Unk_BF0;

    [FieldOffset(0xC00)]
    public Vector4 Unk_C00;

    [FieldOffset(0xC10)]
    public Vector4 Unk_C10;

    [FieldOffset(0xC20)]
    public Vector4 Unk_C20;

    [FieldOffset(0xC30)]
    public Vector4 Unk_C30;

    [FieldOffset(0xC40)]
    public Vector4 Unk_C40;

    [FieldOffset(0xC50)]
    public Vector4 Unk_C50;

    [FieldOffset(0xC60)]
    public Vector4 Unk_C60;

    /// <summary>Area of the first cascade in the shadow map: left, top, right, bottom in pixels.</summary>
    [FieldOffset(0xD70)]
    [Source("1AE4720 passes four numbers per cascade as the drawing area with text ShadowBuffer")]
    public fixed int CascadeRect0[4];

    [FieldOffset(0xD80)]
    [Source("1AE4720, second of four")]
    public fixed int CascadeRect1[4];

    [FieldOffset(0xD90)]
    [Source("1AE4720, third of four")]
    public fixed int CascadeRect2[4];

    [FieldOffset(0xDA0)]
    [Source("1AE4720, fourth of four")]
    public fixed int CascadeRect3[4];

    [FieldOffset(0xE12)]
    public byte Unk_E12;

    [FieldOffset(0xE38)]
    public byte Unk_E38;

    [FieldOffset(0xE50)]
    public Vector4 Unk_E50;

    [FieldOffset(0xE60)]
    public Vector4 Unk_E60;

    [FieldOffset(0xE70)]
    public Vector4 Unk_E70;

    [FieldOffset(0xE80)]
    public Vector4 Unk_E80;

    [FieldOffset(0xE90)]
    public Vector4 Unk_E90;

    [FieldOffset(0xEA0)]
    public Vector4 Unk_EA0;

    [FieldOffset(0xEB0)]
    public Vector4 Unk_EB0;

    [FieldOffset(0xEC0)]
    public Vector4 Unk_EC0;

    /// <summary>Number of cascades in use, 1 to 4.</summary>
    [FieldOffset(0x16F4)]
    [Source("1AE82D0; label Cascade Count; 1AE4720 loops over it")]
    public int CascadeCount;

    [FieldOffset(0x1700)]
    public ulong Unk_1700;

    [FieldOffset(0x1708)]
    public ulong Unk_1708;

    [FieldOffset(0x2B70)]
    public ulong Unk_2B70;

    [FieldOffset(0x2B78)]
    public ulong Unk_2B78;
}
