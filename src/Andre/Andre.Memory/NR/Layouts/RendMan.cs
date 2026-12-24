using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::RendManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::RendManImp", Vtable = 0x2CA4C48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct RendMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public StageRend* StageRend;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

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

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Debug drawing that comes after nearly everything else.</summary>
    [FieldOffset(0x78)]
    [Source("E13230 draws it, near the end of C52E90")]
    public CSEzDraw* LastEzDraw;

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

    [FieldOffset(0xE0)]
    public RendMan_E0* Unk_E0;

    [FieldOffset(0xE8)]
    public RendMan_E8* Unk_E8;
}
