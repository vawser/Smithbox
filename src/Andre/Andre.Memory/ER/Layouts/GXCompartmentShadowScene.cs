using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXCompartmentShadowScene. Shadows of a scene drawn for a box given by the game, for example in a cutscene, with up to four cascades.</summary>
[GameClass("GXSR::GXCompartmentShadowScene", Vtable = 0x303CAB8, Size = 0x22F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x22F0)]
public unsafe struct GXCompartmentShadowScene
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1B81890 makes the cascades' shadow maps with it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    public GXShadowMap GXShadowMap;

    [FieldOffset(0x160)]
    [Source("1B81890 makes one GXShadowMap per cascade")]
    public fixed ulong CascadeShadowMaps[4];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rdx to 1AE3A90.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    /// <summary>Smallest corner of the box that gets shadows.</summary>
    [FieldOffset(0x590)]
    [Source("1B81EF0 copies the two corners from the scene; 1B83150 uses their middle and size to place the shadow camera")]
    public Vector4 BoundsMin;

    [FieldOffset(0x5A0)]
    [Source("see BoundsMin")]
    public Vector4 BoundsMax;

    [FieldOffset(0x5B0)]
    public GXViewVolume GXViewVolume;

    /// <summary>Settings of shadow cascade 0, 0 being the nearest.</summary>
    [FieldOffset(0x8D0)]
    [Source("the constructor 1B80B90 sets the same defaults as in the cascaded scene, 1B82CA0 fills it")]
    public ShadowCascadeSettings CascadeSettings0;

    /// <summary>Settings of shadow cascade 1.</summary>
    [FieldOffset(0x928)]
    [Source("1B80B90, second of four")]
    public ShadowCascadeSettings CascadeSettings1;

    /// <summary>Settings of shadow cascade 2.</summary>
    [FieldOffset(0x980)]
    [Source("1B80B90, third of four")]
    public ShadowCascadeSettings CascadeSettings2;

    /// <summary>Settings of shadow cascade 3.</summary>
    [FieldOffset(0x9D8)]
    [Source("1B80B90, fourth of four")]
    public ShadowCascadeSettings CascadeSettings3;

    /// <summary>Distance in metres where shadows start.</summary>
    [FieldOffset(0xA30)]
    [Source("1B82CA0 copies the settings in the same order as 1AE82D0 does for the cascaded scene")]
    public float Near;

    /// <summary>Distance in metres where shadows start to fade out.</summary>
    [FieldOffset(0xA34)]
    [Source("1B82CA0: at least the last cascade's end + 0.1")]
    public float FarFadeStart;

    /// <summary>Metres over which shadows fade out.</summary>
    [FieldOffset(0xA38)]
    [Source("1B82CA0 adds it to FarFadeStart for the far end")]
    public float FarFadeDistance;

    /// <summary>Distances in metres where one cascade ends and the next begins.</summary>
    [FieldOffset(0xA3C)]
    [Source("1B82CA0: each at least 0.1 more than the one before; the unused ones hold the far end")]
    public fixed float CascadeSplits[3];

    /// <summary>Metres over which one cascade blends into the next.</summary>
    [FieldOffset(0xA48)]
    [Source("1B82CA0: each split times the fade scale, at most the length of the next cascade")]
    public fixed float CascadeFadeRanges[3];

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E30; address passed as rcx to 2520290.</summary>
    [FieldOffset(0xA60)]
    public Vector4 Unk_A60;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E40.</summary>
    [FieldOffset(0xA70)]
    public Vector4 Unk_A70;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E50.</summary>
    [FieldOffset(0xA80)]
    public Vector4 Unk_A80;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E60.</summary>
    [FieldOffset(0xA90)]
    public Vector4 Unk_A90;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E70.</summary>
    [FieldOffset(0xAA0)]
    public Vector4 Unk_AA0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E80.</summary>
    [FieldOffset(0xAB0)]
    public Vector4 Unk_AB0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1E90.</summary>
    [FieldOffset(0xAC0)]
    public Vector4 Unk_AC0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1EA0.</summary>
    [FieldOffset(0xAD0)]
    public Vector4 Unk_AD0;

    /// <summary>One matrix of 16 numbers per cascade, from the world to its shadow map.</summary>
    [FieldOffset(0xAE0)]
    [Source("1B81EF0 writes one matrix per cascade")]
    public fixed float CascadeMatrices[64];

    /// <summary>Four numbers per cascade, its size and then its offset inside the shadow map.</summary>
    [FieldOffset(0xC40)]
    [Source("1B81EF0 scales each cascade's matrix with the first two and moves it with the last two; the far edge is offset plus size")]
    public fixed float CascadeUvRects[16];

    [FieldOffset(0xC80)]
    [Source("1B82CA0 makes the shadow maps again when the wanted size differs")]
    public int Width;

    [FieldOffset(0xC84)]
    [Source("1B82CA0 makes the shadow maps again when the wanted size differs")]
    public int Height;

    [FieldOffset(0xCB0)]
    [Source("1B81890 sets it at the end; 1B816F0 releases only while it is set")]
    public bool IsCreated;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1FD0.</summary>
    [FieldOffset(0xCC0)]
    public Vector4 Unk_CC0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1FE0.</summary>
    [FieldOffset(0xCD0)]
    public Vector4 Unk_CD0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+1FF0.</summary>
    [FieldOffset(0xCE0)]
    public Vector4 Unk_CE0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2000.</summary>
    [FieldOffset(0xCF0)]
    public Vector4 Unk_CF0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2010.</summary>
    [FieldOffset(0xD00)]
    public Vector4 Unk_D00;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2020.</summary>
    [FieldOffset(0xD10)]
    public Vector4 Unk_D10;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2030.</summary>
    [FieldOffset(0xD20)]
    public Vector4 Unk_D20;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+2040; passed as xmm1 to 1EBD760.</summary>
    [FieldOffset(0xD30)]
    public Vector4 Unk_D30;

    /// <summary>Number of cascades in use, 1 to 4.</summary>
    [FieldOffset(0x11E4)]
    [Source("1B81890 stores it and makes that many shadow maps")]
    public int CascadeCount;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+22E0; compared with GXSR::GXCompartmentShadowScene+22E0; points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x11F0)]
    public ulong Unk_11F0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXCompartmentShadowScene+22E8; compared with GXSR::GXCompartmentShadowScene+22E8; points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x11F8)]
    public ulong Unk_11F8;

    [FieldOffset(0x1200)]
    [Source("made by 1F0C790 like ChangedAreaLock of CSHkAiWorld")]
    public DLPlainSpinLock Lock;

    [FieldOffset(0x1210)]
    [Source("1B81890 stores the argument and takes the areas of the cascades from it")]
    public nint ShadowAtlas;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; set to GXSR::GXCompartmentShadowScene+11F0.</summary>
    [FieldOffset(0x22E0)]
    public ulong Unk_22E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; set to GXSR::GXCompartmentShadowScene+11F8.</summary>
    [FieldOffset(0x22E8)]
    public ulong Unk_22E8;
}
