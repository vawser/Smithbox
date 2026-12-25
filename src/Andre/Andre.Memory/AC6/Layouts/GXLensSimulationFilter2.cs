using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXLensSimulationFilter2. Depth of field, calculated from a camera lens or from fixed near and far distances.</summary>
[GameClass("GXBS::GXLensSimulationFilter2", Vtable = 0x3E49600, Size = 0x208)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x208)]
public unsafe struct GXLensSimulationFilter2
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("233A1F0 sets it after creating the images; 2339D00 checks it before releasing them")]
    public bool AreTargetsCreated;

    [FieldOffset(0xC)]
    [Source("233CE80; label Enable in 2352120")]
    public bool IsEnabled;

    /// <summary>Distance in metres where the far blur starts.</summary>
    [FieldOffset(0x10)]
    [Source("233CE80; label FarStart")]
    public float FarStart;

    /// <summary>Distance in metres where the far blur is strongest.</summary>
    [FieldOffset(0x14)]
    [Source("233CE80; label FarEnd")]
    public float FarEnd;

    /// <summary>Distance in metres where the near blur starts.</summary>
    [FieldOffset(0x18)]
    [Source("233CE80; label NearStart")]
    public float NearStart;

    /// <summary>Distance in metres where the near blur is strongest.</summary>
    [FieldOffset(0x1C)]
    [Source("233CE80; label NearEnd in 23369F0")]
    public float NearEnd;

    /// <summary>Distance in metres that is in focus.</summary>
    [FieldOffset(0x20)]
    [Source("233CE80; label FocusDist")]
    public float FocusDistance;

    [FieldOffset(0x24)]
    [Source("label SkyMaskDist in 23369F0")]
    public float SkyMaskDistance;

    [FieldOffset(0x28)]
    [Source("233CE80; label SkyMaskRate in 23369F0")]
    public float SkyMaskRate;

    /// <summary>The lens's f-number.</summary>
    [FieldOffset(0x2C)]
    [Source("233CE80; label Lens F")]
    public float LensF;

    /// <summary>Aperture value. Multiplies LensF, so a higher value gives less blur.</summary>
    [FieldOffset(0x30)]
    [Source("233CE80; label Av; 23380B0 divides the focal length by Av * LensF to get the aperture")]
    public float Av;

    /// <summary>0 Circle, 1 Hexagon.</summary>
    [FieldOffset(0x34)]
    [Source("233CE80; label ApertureShape and its value list")]
    public int ApertureShape;

    /// <summary>Rotation of the aperture shape.</summary>
    [FieldOffset(0x38)]
    [Source("233CE80; label DiaphragmRotate in 23369F0")]
    public float DiaphragmRotation;

    /// <summary>Height of the film. The value is in metres, although the editor label says millimetres.</summary>
    [FieldOffset(0x40)]
    [Source("233CE80; label FilmSize(mm), default 0.024")]
    public float FilmSize;

    /// <summary>Size of the near blur in linear mode.</summary>
    [FieldOffset(0x44)]
    [Source("233CE80; label LinearCoCFactorNear")]
    public float LinearCocFactorNear;

    /// <summary>Size of the far blur in linear mode.</summary>
    [FieldOffset(0x48)]
    [Source("233CE80; label LinearCoCFactorFar")]
    public float LinearCocFactorFar;

    [FieldOffset(0x4C)]
    [Source("233CE80; label CoCBlurCountPreMask")]
    public int CocBlurCountPreMask;

    [FieldOffset(0x50)]
    [Source("233CE80; label CoCBlurCount(1)")]
    public int CocBlurCount1;

    [FieldOffset(0x54)]
    [Source("233CE80; label CoCBlurCount(2)")]
    public int CocBlurCount2;

    [FieldOffset(0x58)]
    [Source("233CE80; label MaxBlurLevel")]
    public int MaxBlurLevel;

    /// <summary>How the blur size is found: 0 Linear (from the near and far distances), 1 Lens (from the lens values).</summary>
    [FieldOffset(0x5C)]
    [Source("233CE80; label CoCMode and its value list")]
    public int CocMode;

    [FieldOffset(0x60)]
    [Source("233CE80; label NearCoCMode Linear in 23369F0")]
    public bool IsNearCocLinear;

    [FieldOffset(0x61)]
    [Source("233CE80; label FarCoCMode Linear in 23369F0")]
    public bool IsFarCocLinear;

    [FieldOffset(0x62)]
    [Source("233CE80; label HiResolutionBlur in 23369F0")]
    public bool IsHighResolutionBlur;

    /// <summary>Blurs the near and the far part separately.</summary>
    [FieldOffset(0x63)]
    [Source("233CE80; label NearFarSeparatedBlur in 23369F0")]
    public bool IsNearFarSeparated;

    [FieldOffset(0x64)]
    [Source("233CE80; label PreTempAA")]
    public bool UsePreTempAA;

    /// <summary>How much of the last frame's blur is kept.</summary>
    [FieldOffset(0x68)]
    [Source("233CE80; label TemporalFeedbackWeight")]
    public float TemporalFeedbackWeight;

    [FieldOffset(0x6C)]
    [Source("233CE80; label AffectedByTransparentDepth")]
    public bool IsAffectedByTransparentDepth;

    [FieldOffset(0x70)]
    [Source("label DebugMode in 23369F0")]
    public int DebugMode;

    [FieldOffset(0x74)]
    [Source("233CE80; label UseCameraFocus")]
    public bool UseCameraFocus;

    /// <summary>Focal length in millimetres, calculated from the field of view, FilmSize and the focus distance.</summary>
    [FieldOffset(0x78)]
    [Source("23380B0: 1 / (1 / ImageDistance + 1 / focus distance), times 1000")]
    public float FocalLength;

    /// <summary>Distance from lens to film in millimetres.</summary>
    [FieldOffset(0x7C)]
    [Source("23380B0: half of FilmSize divided by the tangent of half the field of view, times 1000")]
    public float ImageDistance;

    [FieldOffset(0x80)]
    [Source("23380B0 stores the focus distance it used")]
    public float CurrentFocusDistance;

    /// <summary>The camera's field of view in degrees.</summary>
    [FieldOffset(0x84)]
    [Source("23380B0 converts the camera's angle to degrees")]
    public float FieldOfView;

    /// <summary>Width of the full size image in pixels.</summary>
    [FieldOffset(0x88)]
    [Source("233A1F0 copies the size it creates the images with")]
    public uint Width;

    [FieldOffset(0x8C)]
    [Source("233A1F0 copies the size it creates the images with")]
    public uint Height;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x99)]
    public byte Unk_99;

    [FieldOffset(0xA0)]
    [Source("233A1F0 names it LensSim FullScreenTexture")]
    public GXRenderTarget2D* FullScreenTexture;

    /// <summary>Half size work image.</summary>
    [FieldOffset(0xA8)]
    [Source("233A1F0 names it LensSim 2x2Texture[0]")]
    public GXRenderTarget2D* HalfTexture0;

    [FieldOffset(0xB0)]
    [Source("233A1F0 names it LensSim 2x2Texture[1]")]
    public GXRenderTarget2D* HalfTexture1;

    [FieldOffset(0xB8)]
    [Source("233A1F0 names it LensSim 2x2Texture[2]")]
    public GXRenderTarget2D* HalfTexture2;

    [FieldOffset(0xC0)]
    [Source("233A1F0 names it LensSim 2x2Texture[3]")]
    public GXRenderTarget2D* HalfTexture3;

    /// <summary>Quarter size work image.</summary>
    [FieldOffset(0xC8)]
    [Source("233A1F0 names it LensSim 4x4Texture[0]")]
    public GXRenderTarget2D* QuarterTexture0;

    [FieldOffset(0xD0)]
    [Source("233A1F0 names it LensSim 4x4Texture[1]")]
    public GXRenderTarget2D* QuarterTexture1;

    [FieldOffset(0xD8)]
    [Source("233A1F0 names it LensSim 4x4Texture[2]")]
    public GXRenderTarget2D* QuarterTexture2;

    [FieldOffset(0xE0)]
    [Source("233A1F0 names it LensSim 4x4Texture[3]")]
    public GXRenderTarget2D* QuarterTexture3;

    /// <summary>Blur size of each pixel (circle of confusion).</summary>
    [FieldOffset(0xE8)]
    [Source("233A1F0 names it LensSim CoCTexture[0]")]
    public GXRenderTarget2D* CocTexture0;

    [FieldOffset(0xF0)]
    [Source("233A1F0 names it LensSim CoCTexture[1]")]
    public GXRenderTarget2D* CocTexture1;

    [FieldOffset(0xF8)]
    [Source("233A1F0 names it LensSim 2x2CoCTexture[0]")]
    public GXRenderTarget2D* HalfCocTexture0;

    [FieldOffset(0x100)]
    [Source("233A1F0 names it LensSim 2x2CoCTexture[1]")]
    public GXRenderTarget2D* HalfCocTexture1;

    /// <summary>Blurred image of the last and of this frame.</summary>
    [FieldOffset(0x108)]
    [Source("23380B0 indexes the two with TempAAHistoryIndex, reads that one and writes the other around the LensSimu2_ScaledTemporal pass of the settings")]
    public fixed ulong TempAAHistoryTextures[2];

    /// <summary>A second pair of history images, for the pass the renderer asks for itself.</summary>
    [FieldOffset(0x118)]
    [Source("23380B0 indexes the two with AlternateHistoryIndex when the caller asks for the temporal pass instead of the settings")]
    public fixed ulong AlternateHistoryTextures[2];

    /// <summary>The history image read this frame.</summary>
    [FieldOffset(0x128)]
    [Source("23380B0 picks one of TempAAHistoryTextures and sets it to 1 minus itself")]
    public int TempAAHistoryIndex;

    [FieldOffset(0x12C)]
    [Source("23380B0 picks one of AlternateHistoryTextures and sets it to 1 minus itself")]
    public int AlternateHistoryIndex;

    [FieldOffset(0x138)]
    [Source("233A1F0 makes it with C0h bytes; every pass fills it")]
    public nint ConstantBuffer;

    [FieldOffset(0x148)]
    [Source("233A1F0 makes it")]
    public nint BlurSamplesConstantBuffer;

    /// <summary>When true, the settings above keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x158)]
    [Source("233CE80 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresSettings;

    /// <summary>Pixel shaders of the passes.</summary>
    [FieldOffset(0x160)]
    [Source("233A1F0 loads 15h shaders in a loop")]
    public fixed ulong PixelShaders[21];
}
