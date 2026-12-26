using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXLensSimulationFilter2. Depth of field, calculated from a camera lens or from fixed near and far distances.</summary>
[GameClass("GXBS::GXLensSimulationFilter2", Vtable = 0x3250068, Size = 0x220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
public unsafe struct GXLensSimulationFilter2
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("259A50 sets it after creating the images; 25A1A0 checks it before releasing them")]
    public bool AreTargetsCreated;

    [FieldOffset(0xC)]
    [Source("label Enable in 25EAA0; 25A4B0 draws nothing when it is 0")]
    public bool IsEnabled;

    /// <summary>Distance in metres where the far blur starts.</summary>
    [FieldOffset(0x10)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public float FarStart;

    /// <summary>Distance in metres where the far blur is strongest.</summary>
    [FieldOffset(0x14)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public float FarEnd;

    /// <summary>Distance in metres where the near blur starts.</summary>
    [FieldOffset(0x18)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public float NearStart;

    /// <summary>Distance in metres where the near blur is strongest.</summary>
    [FieldOffset(0x1C)]
    [Source("label NearEnd in 25EAA0; 25A4B0 hands it on for the frame")]
    public float NearEnd;

    /// <summary>Distance in metres that is in focus.</summary>
    [FieldOffset(0x20)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public float FocusDistance;

    [FieldOffset(0x28)]
    [Source("label SkyMaskRate in 25EAA0")]
    public float SkyMaskRate;

    /// <summary>The lens's f-number.</summary>
    [FieldOffset(0x2C)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public float LensF;

    /// <summary>Aperture value. Multiplies LensF, so a higher value gives less blur.</summary>
    [FieldOffset(0x30)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public float Av;

    /// <summary>0 Circle, 1 Hexagon.</summary>
    [FieldOffset(0x34)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public int ApertureShape;

    /// <summary>Rotation of the aperture shape.</summary>
    [FieldOffset(0x38)]
    [Source("label DiaphragmRotate in 25EAA0")]
    public float DiaphragmRotation;

    /// <summary>Height of the film. The value is in metres, although the editor label says millimetres.</summary>
    [FieldOffset(0x40)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public float FilmSize;

    /// <summary>Size of the near blur in linear mode.</summary>
    [FieldOffset(0x44)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public float LinearCocFactorNear;

    /// <summary>Size of the far blur in linear mode.</summary>
    [FieldOffset(0x48)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public float LinearCocFactorFar;

    [FieldOffset(0x4C)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public int CocBlurCountPreMask;

    [FieldOffset(0x50)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public int CocBlurCount1;

    [FieldOffset(0x54)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public int CocBlurCount2;

    [FieldOffset(0x58)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public int MaxBlurLevel;

    /// <summary>How the blur size is found: 0 Linear (from the near and far distances), 1 Lens (from the lens values).</summary>
    [FieldOffset(0x5C)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public int CocMode;

    [FieldOffset(0x60)]
    [Source("label NearCoCMode Linear in 25EAA0")]
    public bool IsNearCocLinear;

    [FieldOffset(0x61)]
    [Source("label FarCoCMode Linear in 25EAA0")]
    public bool IsFarCocLinear;

    [FieldOffset(0x62)]
    [Source("label HiResolutionBlur in 25EAA0")]
    public bool IsHighResolutionBlur;

    /// <summary>Blurs the near and the far part separately.</summary>
    [FieldOffset(0x63)]
    [Source("label NearFarSeparetedBlur in 25EAA0; 25AC90 blurs in a second pass with it")]
    public bool IsNearFarSeparated;

    [FieldOffset(0x64)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public bool UsePreTempAA;

    /// <summary>How much of the last frame's blur is kept.</summary>
    [FieldOffset(0x68)]
    [Source("label TemporalFeedbackWeight in 25EAA0; the constructor sets 0.9")]
    public float TemporalFeedbackWeight;

    /// <summary>Test view: 0 None, 1 Blur, 2 Blur2, 3 CoC, 4 CoC2, 5 NearBokeh, 6 FarBokeh.</summary>
    [FieldOffset(0x6C)]
    [Source("label DebugMode and its value list in 25EAA0; the constructor sets 0")]
    public int DebugMode;

    [FieldOffset(0x70)]
    [Source("label in 25EAA0; 25A4B0 hands it on for the frame")]
    public bool UseCameraFocus;

    /// <summary>Focal length in millimetres, calculated from the field of view, FilmSize and the focus distance.</summary>
    [FieldOffset(0x74)]
    [Source("25AC90: 1 / (1 / ImageDistance + 1 / focus distance), times 1000")]
    public float FocalLength;

    /// <summary>Distance from lens to film in millimetres.</summary>
    [FieldOffset(0x78)]
    [Source("25AC90: half of FilmSize divided by the tangent of half the field of view, times 1000")]
    public float ImageDistance;

    [FieldOffset(0x7C)]
    [Source("25AC90 stores the focus distance it used")]
    public float CurrentFocusDistance;

    /// <summary>The camera's field of view in degrees.</summary>
    [FieldOffset(0x80)]
    [Source("25AC90 converts the camera's angle to degrees")]
    public float FieldOfView;

    /// <summary>Width of the full size image in pixels.</summary>
    [FieldOffset(0x84)]
    [Source("259A50 copies the size it creates the images with")]
    public uint Width;

    [FieldOffset(0x88)]
    [Source("259A50 copies the size it creates the images with")]
    public uint Height;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x95)]
    public byte Unk_95;

    [FieldOffset(0x98)]
    [Source("259A50 makes it with the full size")]
    public GXRenderTarget2D* FullScreenTexture;

    /// <summary>Half size work image.</summary>
    [FieldOffset(0xA0)]
    [Source("259A50 makes four of half the size")]
    public GXRenderTarget2D* HalfTexture0;

    [FieldOffset(0xA8)]
    [Source("259A50 makes four of half the size")]
    public GXRenderTarget2D* HalfTexture1;

    [FieldOffset(0xB0)]
    [Source("259A50 makes four of half the size")]
    public GXRenderTarget2D* HalfTexture2;

    [FieldOffset(0xB8)]
    [Source("259A50 makes four of half the size")]
    public GXRenderTarget2D* HalfTexture3;

    /// <summary>Quarter size work image.</summary>
    [FieldOffset(0xC0)]
    [Source("259A50 makes four of a quarter of the size")]
    public GXRenderTarget2D* QuarterTexture0;

    [FieldOffset(0xC8)]
    [Source("259A50 makes four of a quarter of the size")]
    public GXRenderTarget2D* QuarterTexture1;

    [FieldOffset(0xD0)]
    [Source("259A50 makes four of a quarter of the size")]
    public GXRenderTarget2D* QuarterTexture2;

    [FieldOffset(0xD8)]
    [Source("259A50 makes four of a quarter of the size")]
    public GXRenderTarget2D* QuarterTexture3;

    /// <summary>Blur size of each pixel (circle of confusion).</summary>
    [FieldOffset(0xE0)]
    [Source("259A50 makes it; 25AC90 draws the blur sizes with it")]
    public GXRenderTarget2D* CocTexture0;

    [FieldOffset(0xE8)]
    [Source("259A50 makes it; 25AC90 draws the blur sizes with it")]
    public GXRenderTarget2D* CocTexture1;

    [FieldOffset(0xF0)]
    [Source("259A50 makes it after CocTexture1; 25AC90 draws with it")]
    public GXRenderTarget2D* HalfCocTexture0;

    [FieldOffset(0xF8)]
    [Source("259A50 makes it after CocTexture1; 25AC90 draws with it")]
    public GXRenderTarget2D* HalfCocTexture1;

    /// <summary>Blurred image of the last and of this frame.</summary>
    [FieldOffset(0x100)]
    [Source("25AC90 swaps them each frame around the LensSimu2_ScaledTemporal pass of the settings")]
    public fixed ulong TempAAHistoryTextures[2];

    /// <summary>A second pair of history images, for the pass the renderer asks for itself.</summary>
    [FieldOffset(0x110)]
    [Source("25AC90 swaps them each frame when the caller asks for the temporal pass instead of the settings")]
    public fixed ulong AlternateHistoryTextures[2];

    /// <summary>The history image read this frame.</summary>
    [FieldOffset(0x120)]
    [Source("25AC90 picks one of TempAAHistoryTextures and sets it to 1 minus itself")]
    public int TempAAHistoryIndex;

    [FieldOffset(0x124)]
    [Source("25AC90 picks one of AlternateHistoryTextures and sets it to 1 minus itself")]
    public int AlternateHistoryIndex;

    [FieldOffset(0x130)]
    [Source("259A50 makes it with C0h bytes; every pass fills it")]
    public nint ConstantBuffer;

    [FieldOffset(0x140)]
    [Source("259A50 makes it with 400h bytes; 25DAE0 fills it")]
    public nint BlurSamplesConstantBuffer;

    /// <summary>When true, the settings above keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x150)]
    [Source("label IgnoreParamFromOutside in 25EAA0; the constructor sets 0")]
    public bool IgnoresSettings;

    /// <summary>Pixel shaders of the passes.</summary>
    [FieldOffset(0x158)]
    [Source("259A50 loads the 23 names listed at 3114C20")]
    public fixed ulong PixelShaders[23];

    [FieldOffset(0x210)]
    [Source("259A50 loads \"LendsSimu_MakeMotionBlurBuffer\", the first of two names in the table at 3114C10")]
    public nint MotionBlurBufferPixelShader;

    [FieldOffset(0x218)]
    [Source("259A50 loads \"LendsSimu_MakeMotionBlurBufferNoMask\", the second of two names in the table at 3114C10")]
    public nint MotionBlurBufferNoMaskPixelShader;
}
