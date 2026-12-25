using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::RendManImp</summary>
[GameClass("CS::RendManImp", Vtable = 0x2CA4C48, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct RendMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List of the scenes that are drawn.</summary>
    [FieldOffset(0x8)]
    [Source("E13CF0 passes it to the constructor of StageRend, which keeps it as SceneList")]
    public RendMan_8* SceneList;

    [FieldOffset(0x10)]
    public StageRend* StageRend;

    [FieldOffset(0x18)]
    [Source("E13CF0 adds SgEzDraw to it through its virtual 10; same place and use in Elden Ring (CC9120)")]
    public GXSgLayerFlat* GXSgLayerFlat;

    /// <summary>Debug drawing that is part of the scene.</summary>
    [FieldOffset(0x20)]
    [Source("E13CF0 adds it to the layer")]
    public CSSgEzDraw* SgEzDraw;

    /// <summary>Debug lines and text drawn in the world.</summary>
    [FieldOffset(0x28)]
    [Source("E13490 draws it with the stage's camera (E16710); the 27D21B0 family adds to it all over the game")]
    public CSEzDraw* EzDraw;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); compared with 0; points to an object: reads its +20 (Int32).</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Debug lines and text drawn just before the interface.</summary>
    [FieldOffset(0x38)]
    [Source("E133D0 draws it; C52E90 calls that right before the interface pass E13210")]
    public CSEzDraw* BeforeUiEzDraw;

    /// <summary>Debug lines and text drawn on top of the interface.</summary>
    [FieldOffset(0x40)]
    [Source("E132E0 draws it; C52E90 calls that right after the interface pass E13210")]
    public CSEzDraw* AfterUiEzDraw;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); points to an object: reads its +20 (Int32); points to an object: reads its +20 (UInt32).</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: passed as rcx to CF7590; passed as rcx to CF7610.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Debug drawing that comes after nearly everything else.</summary>
    [FieldOffset(0x78)]
    [Source("E13230 draws it, near the end of C52E90")]
    public CSEzDraw* LastEzDraw;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to 6BE3FC6; passed as rcx to 1351F65.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Turns off the interface and the debug drawing around it.</summary>
    [FieldOffset(0x90)]
    [Source("E13210, E133D0 and E132E0 skip their drawing when set")]
    public bool IsUiHidden;

    /// <summary>Brightness option from -1 to 1, 0 being neutral. Rewritten every frame.</summary>
    [FieldOffset(0x94)]
    [Source("6BD2D0 and 25CF80 write it from the player option, kept between -1 and 1")]
    public float Brightness;

    /// <summary>Quality level of the texture quality option in the graphics options.</summary>
    [FieldOffset(0xA0)]
    [Source("FC8180 fills the option block from the config entry TextureQuality, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int TextureFilterLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xA4)]
    [Source("FC8180 fills the option block from the config entry Antialiasing, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int AntiAliasingLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xA8)]
    [Source("FC8180 fills the option block from the config entry SSAO, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int SsaoLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xAC)]
    [Source("FC8180 fills the option block from the config entry DepthOfField, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int DepthOfFieldLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xB0)]
    [Source("FC8180 fills the option block from the config entry MotionBlur, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int MotionBlurLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xB4)]
    [Source("FC8180 fills the option block from the config entry ShadowQuality, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int ShadowLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xB8)]
    [Source("FC8180 fills the option block from the config entry LightingQuality, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int LightingLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xBC)]
    [Source("FC8180 fills the option block from the config entry EffectsQuality, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int EffectLevel;

    /// <summary>Quality level of decals. No graphics option sets it, so it keeps its default of 3.</summary>
    [FieldOffset(0xC0)]
    [Source("6BD2D0 copies it from +28 of the option block; 72C1D6E and 1BACB30 hand it to the renderer. FC8180 has no config entry for it, so it keeps the 3 of 728B390")]
    public int DecalLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xC4)]
    [Source("FC8180 fills the option block from the config entry ReflectionQuality, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int ReflectionLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xC8)]
    [Source("FC8180 fills the option block from the config entry WaterSurface, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int WaterLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xCC)]
    [Source("FC8180 fills the option block from the config entry Shade, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int ShaderLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xD0)]
    [Source("FC8180 fills the option block from the config entry VolumetricEffect, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int VolumetricLevel;

    /// <summary>Quality level chosen in the graphics options.</summary>
    [FieldOffset(0xD4)]
    [Source("FC8180 fills the option block from the config entry Raytracing, 6BD2D0 copies it here; C50850 hands it to the renderer")]
    public int RaytracingLevel;

    /// <summary>The graphics card and the game settings allow ray tracing.</summary>
    [FieldOffset(0xD8)]
    [Source("C6D510, C6D5D0, 207470, 207790 and A2E730 do their ray tracing work only when it is set")]
    public bool IsRayTracingAvailable;

    /// <summary>Not named yet. Seen: set to a new object of 88h bytes; compared with 0; returned by E13B30.</summary>
    [FieldOffset(0xE0)]
    public RendMan_E0* Unk_E0;

    /// <summary>Not named yet. Seen: set to the result of 13E537E; compared with 0; returned by E13B20.</summary>
    [FieldOffset(0xE8)]
    public RendMan_E8* Unk_E8;
}
