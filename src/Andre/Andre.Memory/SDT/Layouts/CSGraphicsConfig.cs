using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSGraphicsConfig. The quality levels of the graphics options.</summary>
[GameClass("NS_SPRJ::CSGraphicsConfig", Vtable = 0x29CBE78, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSGraphicsConfig
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Texture filtering row in use, taken from the texture quality option: 1 low to 4 maximum.</summary>
    [FieldOffset(0x8)]
    [Source("11B8A50 stores the texture quality option; F015D0 hands it to GXRenderingSystem+125DC, which picks the row of Gconfig_TextureFilterQuality (15A190, F82C60)")]
    public int TextureFilterLevel;

    /// <summary>0 without anti-aliasing, 3 with it.</summary>
    [FieldOffset(0xC)]
    [Source("11B8A50 stores 3 when the anti-aliasing option is 1, else 0; F015D0 hands it to GXRenderingSystem+125E0, which picks the row of Gconfig_AAQuality (15A190, F82C60)")]
    public int AntiAliasingLevel;

    /// <summary>Quality level from the graphics options: 0 off, 1 low to 4 maximum.</summary>
    [FieldOffset(0x10)]
    [Source("11B8A50 stores AmbientOcclusionQuality of the options; F015D0 hands it to GXRenderingSystem+125E4, which picks the row of Gconfig_SSAOQuality (15A190, F82C60)")]
    public int SsaoLevel;

    /// <summary>Quality level from the graphics options: 0 off, 1 low to 4 maximum.</summary>
    [FieldOffset(0x14)]
    [Source("11B8A50 stores DepthOfFieldQuality of the options; F015D0 hands it to GXRenderingSystem+125E8, which picks the row of Gconfig_DOFQuality (15A190, F82C60)")]
    public int DepthOfFieldLevel;

    /// <summary>Quality level from the graphics options: 0 off, 1 low to 4 maximum.</summary>
    [FieldOffset(0x18)]
    [Source("11B8A50 stores MotionBlurQuality of the options; F015D0 hands it to GXRenderingSystem+125EC, which picks the row of Gconfig_MotionBlurQuality (15A190, F82C60)")]
    public int MotionBlurLevel;

    /// <summary>Quality level from the graphics options: 1 low to 4 maximum.</summary>
    [FieldOffset(0x1C)]
    [Source("11B8A50 stores ShadowQuality of the options; F015D0 hands it to GXRenderingSystem+125F0, which picks the row of Gconfig_ShadowQuality (15A190, F82C60)")]
    public int ShadowLevel;

    /// <summary>Quality level from the graphics options: 1 low to 4 maximum.</summary>
    [FieldOffset(0x20)]
    [Source("11B8A50 stores LightingQuality of the options; F015D0 hands it to GXRenderingSystem+125F4, which picks the row of Gconfig_LightingQuality (15A190, F82C60)")]
    public int LightingLevel;

    /// <summary>Quality level from the graphics options: 1 low to 4 maximum.</summary>
    [FieldOffset(0x24)]
    [Source("11B8A50 stores EffectsQuality of the options; F015D0 hands it to GXRenderingSystem+125F8, which picks the row of Gconfig_EffectQuality (15A190, F82C60)")]
    public int EffectLevel;

    /// <summary>Row of the decal settings; always 3, because no graphics option sets it.</summary>
    [FieldOffset(0x28)]
    [Source("only the constructor F01550 sets it, to 3; F015D0 hands it to GXRenderingSystem+125FC, which picks the row of Gconfig_DecalQuality (15A190, F82C60)")]
    public int DecalLevel;

    /// <summary>Quality level from the graphics options: 1 low to 4 maximum.</summary>
    [FieldOffset(0x2C)]
    [Source("11B8A50 stores ReflectionQuality of the options; F015D0 hands it to GXRenderingSystem+12600, which picks the row of Gconfig_ReflectionQuality (15A190, F82C60)")]
    public int ReflectionLevel;

    /// <summary>Quality level from the graphics options: 1 low to 4 maximum.</summary>
    [FieldOffset(0x30)]
    [Source("11B8A50 stores WaterSurfaceQuality of the options; F015D0 hands it to GXRenderingSystem+12604, which picks the row of Gconfig_WaterQuality (15A190, F82C60)")]
    public int WaterLevel;

    /// <summary>Quality level from the graphics options: 1 low to 4 maximum.</summary>
    [FieldOffset(0x34)]
    [Source("11B8A50 stores ShaderQuality of the options; F015D0 hands it to GXRenderingSystem+12608, which picks the row of Gconfig_ShaderQuality (15A190, F82C60)")]
    public int ShaderLevel;

    /// <summary>Quality level from the graphics options: 1 low to 4 maximum.</summary>
    [FieldOffset(0x38)]
    [Source("11B8A50 stores VolumetricQuality of the options; F015D0 hands it to GXRenderingSystem+1260C, which picks the row of Gconfig_VolumetricEffectQuality (15A190, F82C60)")]
    public int VolumetricLevel;
}
