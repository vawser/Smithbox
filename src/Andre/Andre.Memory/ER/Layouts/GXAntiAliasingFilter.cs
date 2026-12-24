using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXAntiAliasingFilter. Its size isn't known: the struct ends at the last field found. Anti-aliasing: FXAA, DLAA and temporal anti-aliasing (TempAA) with their settings and history images.</summary>
[GameClass("GXBS::GXAntiAliasingFilter", Vtable = 0x2F26558)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x228)]
public unsafe struct GXAntiAliasingFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>When true, the settings below keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x8)]
    [Source("1ADA680 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresSettings;

    [FieldOffset(0x9)]
    [Source("1ADA680; label Enable in 1C38F70; 1AD9090 skips drawing when 0")]
    public bool IsEnabled;

    [FieldOffset(0xA)]
    [Source("1AD7D30 creates the images and sets it, 1AD8900 releases them and clears it")]
    public bool AreTargetsCreated;

    /// <summary>0 FXAA2, 1 FXAA3, 2 FXAA3 HQ, 3 DLAA, 4 TempAA. One lower than the value in the GPARAM.</summary>
    [FieldOffset(0xC)]
    [Source("1ADA680 stores the setting minus 1; value list in 1C38F70")]
    public int AntiAliasType;

    [FieldOffset(0x28)]
    [Source("1ADA680; label in 1C38F70")]
    public float FxaaAlpha;

    [FieldOffset(0x2C)]
    [Source("1ADA680; label in 1C38F70")]
    public float FxaaReduceMin;

    [FieldOffset(0x30)]
    [Source("1ADA680; label in 1C38F70")]
    public float FxaaReduceMul;

    [FieldOffset(0x34)]
    [Source("1ADA680; label in 1C38F70")]
    public float FxaaSpanMax;

    [FieldOffset(0x40)]
    [Source("1ADA680; label in 1C38F70")]
    public float DlaaThreshold;

    [FieldOffset(0x44)]
    [Source("1ADA680; label DlaaRamda in 1C38F70")]
    public float DlaaLambda;

    [FieldOffset(0x48)]
    [Source("1ADA680; label in 1C38F70")]
    public float DlaaEpsilon;

    /// <summary>How much of the earlier frames TempAA keeps.</summary>
    [FieldOffset(0x5C)]
    [Source("1ADA680; label in 1C38F70")]
    public float FeedbackWeight;

    [FieldOffset(0x60)]
    public float Unk_60;

    /// <summary>Number of sub-pixel camera positions TempAA cycles through.</summary>
    [FieldOffset(0x64)]
    [Source("1ADA680; label in 1C38F70")]
    public int JitterCount;

    [FieldOffset(0x68)]
    [Source("1ADA680; label EnableDitherSwitch")]
    public bool IsDitherSwitchEnabled;

    [FieldOffset(0x69)]
    [Source("1ADA680; label EnableStencilMask; 1AD7D30 creates StencilMaskTexture0 and 1 when set")]
    public bool IsStencilMaskEnabled;

    /// <summary>Widens moving edges so their pixels use the moving object's motion.</summary>
    [FieldOffset(0x6A)]
    [Source("1ADA680; label EnableMotionVectorDilation")]
    public bool IsMotionVectorDilationEnabled;

    [FieldOffset(0x6C)]
    [Source("1ADA680; label in 1C38F70; 1AD9090 runs the sharpen pass when above 0")]
    public float SharpenIntensity;

    [FieldOffset(0x70)]
    [Source("1ADA680; label in 1C38F70")]
    public float SharpenRangeMin;

    [FieldOffset(0x74)]
    [Source("1ADA680; label in 1C38F70")]
    public float SharpenRangeMax;

    [FieldOffset(0x78)]
    [Source("1ADA680; label in 1C38F70")]
    public float SubpixelFeedbackFactor;

    /// <summary>Feedback weight of pixels that were drawn this frame in checkerboard rendering.</summary>
    [FieldOffset(0x7C)]
    [Source("1ADA680; label CBFeedbackWeightSampled")]
    public float CheckerboardWeightSampled;

    /// <summary>Feedback weight of pixels that were filled in by checkerboard rendering.</summary>
    [FieldOffset(0x80)]
    [Source("1ADA680; label CBFeedbackWeightFiltered")]
    public float CheckerboardWeightFiltered;

    /// <summary>Blur of pixels whose history could not be used.</summary>
    [FieldOffset(0x84)]
    [Source("1ADA680; label in 1C38F70")]
    public float RejectedPixelBlurIntensity;

    /// <summary>Feedback weight scale of pixels without a stencil mask.</summary>
    [FieldOffset(0x88)]
    [Source("1ADA680; label FBWeightScale(None)")]
    public float FeedbackScaleNoMask;

    /// <summary>Feedback weight scale for each of the three stencil masks.</summary>
    [FieldOffset(0x8C)]
    [Source("1ADA680; labels FBWeightScale(0) to (2)")]
    public fixed float FeedbackScaleByMask[3];

    /// <summary>How much the feedback scale is cancelled in each of the four depth ranges.</summary>
    [FieldOffset(0x98)]
    [Source("1ADA680; labels FBWeightCancelByDepth(0) to (3)")]
    public fixed float FeedbackCancelByDepth[4];

    /// <summary>Depths that separate the four ranges.</summary>
    [FieldOffset(0xA8)]
    [Source("1ADA680; labels FBWeightBorderDepth(0) to (2)")]
    public fixed float FeedbackBorderDepths[3];

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>The image TempAA carries from frame to frame. The two textures swap roles every frame.</summary>
    [FieldOffset(0xF0)]
    [Source("1AD7D30 creates the pair; 1AD9090 picks one with HistoryIndex")]
    public GXRenderTarget2D* HistoryTexture0;

    [FieldOffset(0xF8)]
    [Source("second of the pair at F0, picked with HistoryIndex")]
    public GXRenderTarget2D* HistoryTexture1;

    /// <summary>Motion vectors TempAA compares with, of this frame or the last. Without dilation it always holds the last frame.</summary>
    [FieldOffset(0x100)]
    [Source("1AD7D30 creates it; picked with HistoryIndex when IsMotionVectorDilationEnabled is set")]
    public GXRenderTarget2D* MotionTexture0;

    /// <summary>Widened motion vectors of this frame or the last. Only used with motion vector dilation.</summary>
    [FieldOffset(0x108)]
    [Source("second of the pair at 100, picked with HistoryIndex; 1AD7D30 creates it only when IsMotionVectorDilationEnabled is set")]
    public GXRenderTarget2D* MotionTexture1;

    /// <summary>Stencil mask of this frame or the last. The two textures swap roles every frame.</summary>
    [FieldOffset(0x110)]
    [Source("1AD7D30 creates the pair when IsStencilMaskEnabled is set and releases it otherwise; picked with HistoryIndex")]
    public GXRenderTarget2D* StencilMaskTexture0;

    [FieldOffset(0x118)]
    [Source("second of the pair at 110")]
    public GXRenderTarget2D* StencilMaskTexture1;

    /// <summary>Which of the two history textures is used this frame, 0 or 1.</summary>
    [FieldOffset(0x120)]
    [Source("1AD9090 indexes F0 with it and stores 1 minus it at the end of the frame")]
    public uint HistoryIndex;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x210)]
    public ulong Unk_210;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x220)]
    public ulong Unk_220;
}
