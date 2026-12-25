using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXLensSimulationFilter2. Its size isn't known: the struct ends at the last field found. Depth of field, calculated from a camera lens or from fixed near and far distances.</summary>
[GameClass("GXBS::GXLensSimulationFilter2")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x208)]
public unsafe struct GXLensSimulationFilter2
{
    [FieldOffset(0x8)]
    [Source("1DBDC60 sets it after creating the images; 1DBD830 checks it before releasing them")]
    public bool AreTargetsCreated;

    [FieldOffset(0xC)]
    [Source("1DC0640; label Enable in 1E20020")]
    public bool IsEnabled;

    /// <summary>Distance in metres where the far blur starts.</summary>
    [FieldOffset(0x10)]
    [Source("1DC0640; label FarStart")]
    public float FarStart;

    /// <summary>Distance in metres where the far blur is strongest.</summary>
    [FieldOffset(0x14)]
    [Source("1DC0640; label FarEnd")]
    public float FarEnd;

    /// <summary>Distance in metres where the near blur starts.</summary>
    [FieldOffset(0x18)]
    [Source("1DC0640; label NearStart")]
    public float NearStart;

    /// <summary>Distance in metres where the near blur is strongest.</summary>
    [FieldOffset(0x1C)]
    [Source("1DC0640; label NearEnd")]
    public float NearEnd;

    /// <summary>Distance in metres that is in focus.</summary>
    [FieldOffset(0x20)]
    [Source("1DC0640; label FocusDist")]
    public float FocusDistance;

    [FieldOffset(0x28)]
    [Source("1DC0640; label in 1E20020")]
    public float SkyMaskRate;

    /// <summary>The lens's f-number.</summary>
    [FieldOffset(0x2C)]
    [Source("1DC0640; label Lens F")]
    public float LensF;

    /// <summary>Aperture value. Multiplies LensF, so a higher value gives less blur.</summary>
    [FieldOffset(0x30)]
    [Source("1DC0640; label Av; 1DBBA30 divides the focal length by Av * LensF to get the aperture")]
    public float Av;

    /// <summary>0 Circle, 1 Hexagon.</summary>
    [FieldOffset(0x34)]
    [Source("1DC0640; label ApertureShape and its value list")]
    public int ApertureShape;

    /// <summary>Rotation of the aperture shape.</summary>
    [FieldOffset(0x38)]
    [Source("1DC0640; label in 1E20020")]
    public float DiaphragmRotation;

    /// <summary>Height of the film. The value is in metres, although the editor label says millimetres.</summary>
    [FieldOffset(0x40)]
    [Source("1DC0640; label FilmSize(mm), default 0.024")]
    public float FilmSize;

    /// <summary>Size of the near blur in linear mode.</summary>
    [FieldOffset(0x44)]
    [Source("1DC0640; label LinearCoCFactorNear")]
    public float LinearCocFactorNear;

    /// <summary>Size of the far blur in linear mode.</summary>
    [FieldOffset(0x48)]
    [Source("1DC0640; label LinearCoCFactorFar")]
    public float LinearCocFactorFar;

    [FieldOffset(0x4C)]
    [Source("1DC0640; label CoCBlurCountPreMask")]
    public int CocBlurCountPreMask;

    [FieldOffset(0x50)]
    [Source("1DC0640; label CoCBlurCount(1)")]
    public int CocBlurCount1;

    [FieldOffset(0x54)]
    [Source("1DC0640; label CoCBlurCount(2)")]
    public int CocBlurCount2;

    [FieldOffset(0x58)]
    [Source("1DC0640; label in 1E20020")]
    public int MaxBlurLevel;

    /// <summary>How the blur size is found: 0 Linear (from the near and far distances), 1 Lens (from the lens values).</summary>
    [FieldOffset(0x5C)]
    [Source("1DC0640; label CoCMode and its value list")]
    public int CocMode;

    [FieldOffset(0x60)]
    [Source("1DC0640; label in 1E20020")]
    public bool IsNearCocLinear;

    [FieldOffset(0x61)]
    [Source("1DC0640; label in 1E20020")]
    public bool IsFarCocLinear;

    [FieldOffset(0x62)]
    [Source("1DC0640; label in 1E20020")]
    public bool IsHighResolutionBlur;

    /// <summary>Blurs the near and the far part separately.</summary>
    [FieldOffset(0x63)]
    [Source("1DC0640; label in 1E20020")]
    public bool IsNearFarSeparated;

    [FieldOffset(0x64)]
    [Source("1DC0640; label PreTempAA")]
    public bool UsePreTempAA;

    /// <summary>How much of the last frame's blur is kept.</summary>
    [FieldOffset(0x68)]
    [Source("1DC0640; label TemporalFeedbackWeight")]
    public float TemporalFeedbackWeight;

    [FieldOffset(0x6C)]
    [Source("1DC0640; label AffectedByTransparentDepth")]
    public bool IsAffectedByTransparentDepth;

    [FieldOffset(0x74)]
    [Source("1DC0640; label UseCameraFocus")]
    public bool UseCameraFocus;

    /// <summary>Focal length in millimetres, calculated from the field of view, FilmSize and the focus distance.</summary>
    [FieldOffset(0x78)]
    [Source("1DBBDE5 stores it")]
    public float FocalLength;

    /// <summary>Distance from lens to film in millimetres.</summary>
    [FieldOffset(0x7C)]
    [Source("1DBBDF6: half of FilmSize divided by the tangent of half the field of view, times 1000")]
    public float ImageDistance;

    [FieldOffset(0x80)]
    [Source("1DBBDED stores the distance the blur was calculated with")]
    public float CurrentFocusDistance;

    /// <summary>The camera's field of view in degrees.</summary>
    [FieldOffset(0x84)]
    [Source("1DBBE19 converts the camera's angle to degrees")]
    public float FieldOfView;

    /// <summary>Width of the full size image in pixels.</summary>
    [FieldOffset(0x88)]
    [Source("1DBDC60 copies the size it creates the images with")]
    public uint Width;

    [FieldOffset(0x8C)]
    [Source("1DBDC60 copies the size it creates the images with")]
    public uint Height;

    [FieldOffset(0xA0)]
    [Source("1DBDC60 names it LensSim FullScreenTexture")]
    public GXRenderTarget2D* FullScreenTexture;

    /// <summary>Half size work image.</summary>
    [FieldOffset(0xA8)]
    [Source("1DBDC60 names it LensSim 2x2Texture[0]")]
    public GXRenderTarget2D* HalfTexture0;

    [FieldOffset(0xB0)]
    [Source("1DBDC60 names it LensSim 2x2Texture[1]")]
    public GXRenderTarget2D* HalfTexture1;

    [FieldOffset(0xB8)]
    [Source("1DBDC60 names it LensSim 2x2Texture[2]")]
    public GXRenderTarget2D* HalfTexture2;

    [FieldOffset(0xC0)]
    [Source("1DBDC60 names it LensSim 2x2Texture[3]")]
    public GXRenderTarget2D* HalfTexture3;

    /// <summary>Quarter size work image.</summary>
    [FieldOffset(0xC8)]
    [Source("1DBDC60 names it LensSim 4x4Texture[0]")]
    public GXRenderTarget2D* QuarterTexture0;

    [FieldOffset(0xD0)]
    [Source("1DBDC60 names it LensSim 4x4Texture[1]")]
    public GXRenderTarget2D* QuarterTexture1;

    [FieldOffset(0xD8)]
    [Source("1DBDC60 names it LensSim 4x4Texture[2]")]
    public GXRenderTarget2D* QuarterTexture2;

    [FieldOffset(0xE0)]
    [Source("1DBDC60 names it LensSim 4x4Texture[3]")]
    public GXRenderTarget2D* QuarterTexture3;

    /// <summary>Blur size of each pixel (circle of confusion).</summary>
    [FieldOffset(0xE8)]
    [Source("1DBDC60 names it LensSim CoCTexture[0]")]
    public GXRenderTarget2D* CocTexture0;

    [FieldOffset(0xF0)]
    [Source("1DBDC60 names it LensSim CoCTexture[1]")]
    public GXRenderTarget2D* CocTexture1;

    [FieldOffset(0xF8)]
    [Source("1DBDC60 names it LensSim 2x2CoCTexture[0]")]
    public GXRenderTarget2D* HalfCocTexture0;

    [FieldOffset(0x100)]
    [Source("1DBDC60 names it LensSim 2x2CoCTexture[1]")]
    public GXRenderTarget2D* HalfCocTexture1;

    [FieldOffset(0x138)]
    [Source("1DBDC60 makes it with C0h bytes; 1DBF2F0 fills it")]
    public nint ConstantBuffer;

    [FieldOffset(0x148)]
    [Source("1DBDC60 makes it with 400h bytes, like Elden Ring's 1BDB200, which fills it with the blur samples")]
    public nint BlurSamplesConstantBuffer;

    /// <summary>When true, the settings above keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x158)]
    [Source("1DC0640 copies the settings only while it is 0")]
    public bool IgnoresSettings;

    /// <summary>Pixel shaders of the passes.</summary>
    [FieldOffset(0x160)]
    [Source("1DBDC60 loads 15h shaders by the names at 3AB1B60")]
    public fixed ulong PixelShaders[21];
}
