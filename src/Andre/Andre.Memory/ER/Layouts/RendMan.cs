using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::RendManImp</summary>
[GameClass("CS::RendManImp", Vtable = 0x2BA44E8, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct RendMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List of the scenes that are drawn.</summary>
    [FieldOffset(0x8)]
    [Source("CCA810 passes it to the constructor of StageRend, which keeps it as SceneList")]
    public RendMan_8* SceneList;

    [FieldOffset(0x10)]
    public StageRend* StageRend;

    [FieldOffset(0x18)]
    public GXSgLayerFlat* GXSgLayerFlat;

    /// <summary>Debug drawing that is part of the scene.</summary>
    [FieldOffset(0x20)]
    [Source("CCA810 adds it to the layer at 18")]
    public CSSgEzDraw* SgEzDraw;

    /// <summary>Debug lines and text drawn in the world.</summary>
    [FieldOffset(0x28)]
    [Source("CC9F40 draws it with the camera of the stage")]
    public CSEzDraw* EzDraw;

    [FieldOffset(0x30)]
    public CSEzDraw* EzDraw_30;

    /// <summary>Debug lines and text drawn just before the interface.</summary>
    [FieldOffset(0x38)]
    [Source("CC9E80 draws it right before the interface pass")]
    public CSEzDraw* BeforeUiEzDraw;

    /// <summary>Debug lines and text drawn on top of the interface.</summary>
    [FieldOffset(0x40)]
    [Source("CC9D80 draws it after the interface and before screen captures")]
    public CSEzDraw* AfterUiEzDraw;

    [FieldOffset(0x48)]
    public CSEzDraw* EzDraw_48;

    [FieldOffset(0x50)]
    public CSEzDraw* EzDraw_50;

    [FieldOffset(0x58)]
    public CSEzDraw* EzDraw_58;

    /// <summary>Debug drawing that comes after everything else.</summary>
    [FieldOffset(0x78)]
    [Source("CC9B90 draws it after every other pass")]
    public CSEzDraw* LastEzDraw;

    [FieldOffset(0x80)]
    public CSEzDraw* EzDraw_80;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 5529D4D.</summary>
    [FieldOffset(0x88)]
    public RendMan_88* Unk_88;

    /// <summary>Turns off the interface and the debug drawing around it. No game code sets it.</summary>
    [FieldOffset(0x90)]
    [Source("CC9A30, CCB5A0, CC9D80 and CC9E80 skip Scaleform and the overlay drawing when set")]
    public bool IsUiHidden;

    /// <summary>Brightness option from -1 to 1, 0 being neutral. Rewritten every frame.</summary>
    [FieldOffset(0x94)]
    [Source("6808D0 writes the brightness option every frame; CCB5A0 uses 2.2 + 0.4 * value as gamma")]
    public float Brightness;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xA0)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int TextureFilterLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xA4)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int AntiAliasingLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xA8)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int SsaoLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xAC)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int DepthOfFieldLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xB0)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int MotionBlurLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xB4)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int ShadowLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xB8)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int LightingLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xBC)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int EffectLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xC0)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int DecalLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xC4)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int ReflectionLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xC8)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int WaterLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xCC)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int ShaderLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xD0)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int VolumetricLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xD4)]
    [Source("67BBD0 copies the player option; B14440 hands it to the renderer (same order as GXRenderingSystem)")]
    public int RaytracingLevel;

    /// <summary>The graphics card and the game settings allow ray tracing.</summary>
    [FieldOffset(0xD8)]
    [Source("set when ray tracing is supported and the ray tracing system exists; every ray tracing check reads it")]
    public bool IsRayTracingAvailable;
}
