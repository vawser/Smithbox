using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXAntiAliasingFilter. Its size isn't known: the struct ends at the last field found. Anti-aliasing: FXAA, DLAA and temporal anti-aliasing (TempAA) with their settings and history images.</summary>
[GameClass("GXBS::GXAntiAliasingFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct GXAntiAliasingFilter
{
    /// <summary>When true, the settings below keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x8)]
    [Source("1C8D5A0 copies the settings only while it is 0")]
    public bool IgnoresSettings;

    [FieldOffset(0x9)]
    [Source("1C8D5A0; label Enable in 1E1A4B0; 1C8BCD0 tests it")]
    public bool IsEnabled;

    [FieldOffset(0xA)]
    [Source("1C8A88F sets it once the targets are created; 1C8A6C0 and 1C8B4E8 test it")]
    public bool AreTargetsCreated;

    /// <summary>0 FXAA2, 1 FXAA3, 2 FXAA3 HQ, 3 DLAA, 4 TempAA. One lower than the value in the GPARAM.</summary>
    [FieldOffset(0xC)]
    [Source("1C8D5A0 stores the setting minus 1; value list in 1E1A4B0")]
    public int AntiAliasType;

    [FieldOffset(0x10)]
    [Source("1C8B3EB doubles JitterCount when it is set")]
    public bool DoublesJitterCount;

    /// <summary>Picture the filter works on.</summary>
    [FieldOffset(0x18)]
    [Source("function 1C8B910 copies it from its options and makes WorkTarget like it")]
    public GXRenderTarget2D* ResultTarget;

    [FieldOffset(0x28)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float FxaaAlpha;

    [FieldOffset(0x2C)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float FxaaReduceMin;

    [FieldOffset(0x30)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float FxaaReduceMul;

    [FieldOffset(0x34)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float FxaaSpanMax;

    [FieldOffset(0x40)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float DlaaThreshold;

    [FieldOffset(0x44)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float DlaaLambda;

    [FieldOffset(0x48)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float DlaaEpsilon;

    /// <summary>Whether TempAA follows the movement of the camera when it mixes in earlier frames.</summary>
    [FieldOffset(0x58)]
    [Source("function 1C8A3F0 hands the shader a matrix from the last camera only while it is set, else one that changes nothing; starts at 1")]
    public bool UsesReprojection;

    /// <summary>How much of the earlier frames TempAA keeps.</summary>
    [FieldOffset(0x5C)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float FeedbackWeight;

    /// <summary>Number of sub-pixel camera positions TempAA cycles through.</summary>
    [FieldOffset(0x64)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public int JitterCount;

    [FieldOffset(0x68)]
    [Source("1C8D5A0; label EnableDitherSwitch")]
    public bool IsDitherSwitchEnabled;

    [FieldOffset(0x69)]
    [Source("1C8D5A0; label EnableStencilMask; 1C8A906 creates StencilMaskTexture0 and 1 when set")]
    public bool IsStencilMaskEnabled;

    /// <summary>Widens moving edges so their pixels use the moving object's motion.</summary>
    [FieldOffset(0x6A)]
    [Source("1C8D5A0; label EnableMotionVectorDilation")]
    public bool IsMotionVectorDilationEnabled;

    [FieldOffset(0x6C)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float SharpenIntensity;

    [FieldOffset(0x70)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float SharpenRangeMin;

    [FieldOffset(0x74)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float SharpenRangeMax;

    [FieldOffset(0x78)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float SubpixelFeedbackFactor;

    /// <summary>Feedback weight of pixels that were drawn this frame in checkerboard rendering.</summary>
    [FieldOffset(0x7C)]
    [Source("1C8D5A0; label CBFeedbackWeightSampled")]
    public float CheckerboardWeightSampled;

    /// <summary>Feedback weight of pixels that were filled in by checkerboard rendering.</summary>
    [FieldOffset(0x80)]
    [Source("1C8D5A0; label CBFeedbackWeightFiltered")]
    public float CheckerboardWeightFiltered;

    /// <summary>Blur of pixels whose history could not be used.</summary>
    [FieldOffset(0x84)]
    [Source("1C8D5A0; label in 1E1A4B0")]
    public float RejectedPixelBlurIntensity;

    /// <summary>Feedback weight scale of pixels without a stencil mask.</summary>
    [FieldOffset(0x88)]
    [Source("1C8D5A0; label FBWeightScale(None)")]
    public float FeedbackScaleNoMask;

    /// <summary>Feedback weight scale for each of the three stencil masks.</summary>
    [FieldOffset(0x8C)]
    [Source("1C8D5A0; labels FBWeightScale(0) to (2)")]
    public fixed float FeedbackScaleByMask[3];

    /// <summary>How much the feedback scale is cancelled in each of the four depth ranges.</summary>
    [FieldOffset(0x98)]
    [Source("1C8D5A0; labels FBWeightCancelByDepth(0) to (3)")]
    public fixed float FeedbackCancelByDepth[4];

    /// <summary>Depths that separate the four ranges.</summary>
    [FieldOffset(0xA8)]
    [Source("1C8D5A0; labels FBWeightBorderDepth(0) to (2)")]
    public fixed float FeedbackBorderDepths[3];

    /// <summary>Constant buffer of the TempAA shaders.</summary>
    [FieldOffset(0xB8)]
    [Source("function 1C8B910 makes it with 110h bytes; 1C8BCD0 fills it from the TempAA settings")]
    public nint TempAAConstantBuffer;

    /// <summary>Constant buffer shared by all modes.</summary>
    [FieldOffset(0xC8)]
    [Source("function 1C8B910 makes it with A0h bytes; 1C8BCD0 fills it for every mode")]
    public nint ConstantBuffer;

    [FieldOffset(0xD8)]
    [Source("function 1C8B910 takes it from the target pool with the size and format of ResultTarget; 1C8BCD0 draws into it")]
    public GXRenderTarget2D* WorkTarget;

    [FieldOffset(0xE0)]
    [Source("function 1C8B910 makes it from FxaaVertexShader")]
    public nint FxaaInputLayout;

    [FieldOffset(0xE8)]
    [Source("function 1C8B910 makes it from TempAAVertexShader")]
    public nint TempAAInputLayout;

    /// <summary>The image TempAA carries from frame to frame. The two textures swap roles every frame.</summary>
    [FieldOffset(0xF0)]
    [Source("1C8A3F0 creates the pair; 1C8BCD0 picks one with HistoryIndex")]
    public GXRenderTarget2D* HistoryTexture0;

    [FieldOffset(0xF8)]
    [Source("second of the pair at F0, picked with HistoryIndex in 1C8BCD0")]
    public GXRenderTarget2D* HistoryTexture1;

    /// <summary>Motion vectors TempAA compares with, of this frame or the last. Without dilation it always holds the last frame.</summary>
    [FieldOffset(0x100)]
    [Source("1C8A3F0 creates it; picked with HistoryIndex when IsMotionVectorDilationEnabled is set")]
    public GXRenderTarget2D* MotionTexture0;

    /// <summary>Widened motion vectors of this frame or the last. Only used with motion vector dilation.</summary>
    [FieldOffset(0x108)]
    [Source("second of the pair at 100; 1C8AA25 creates it only when IsMotionVectorDilationEnabled is set")]
    public GXRenderTarget2D* MotionTexture1;

    /// <summary>Stencil mask of this frame or the last. The two textures swap roles every frame.</summary>
    [FieldOffset(0x110)]
    [Source("1C8A3F0 creates the pair when IsStencilMaskEnabled is set and releases it otherwise; picked with HistoryIndex")]
    public GXRenderTarget2D* StencilMaskTexture0;

    [FieldOffset(0x118)]
    [Source("second of the pair at 110; 1C8A906 creates both")]
    public GXRenderTarget2D* StencilMaskTexture1;

    /// <summary>Which of the two history textures is used this frame, 0 or 1.</summary>
    [FieldOffset(0x120)]
    [Source("1C8BCD0 indexes F0 with it and stores 1 minus it at the end of the frame")]
    public uint HistoryIndex;

    /// <summary>Which of the sub-pixel camera positions this frame uses.</summary>
    [FieldOffset(0x124)]
    [Source("1C8A3F0 adds 1 each frame and starts over at JitterCount")]
    public uint JitterIndex;

    [FieldOffset(0x128)]
    [Source("725127C switches it between 0 and 1 while IsDitherSwitchEnabled is set, else 0")]
    public uint DitherPhase;

    /// <summary>Frames the current history image has been built from.</summary>
    [FieldOffset(0x12C)]
    [Source("1C8A3F0 counts up to 255 and starts over without history")]
    public uint HistoryFrameCount;

    /// <summary>False when there is no earlier image to mix in, so the next frame starts afresh.</summary>
    [FieldOffset(0x130)]
    [Source("set after TempAA ran and cleared by the other modes; 1C8ACFF tests it")]
    public bool HasHistory;

    /// <summary>Exposure of the last frame.</summary>
    [FieldOffset(0x134)]
    [Source("1C8B255 passes the current exposure divided by it, then stores the current one")]
    public float LastExposure;

    /// <summary>Projection of the last frame's camera.</summary>
    [FieldOffset(0x140)]
    [Source("function 1C8A3F0 stores the camera's projection at the end and builds the reprojection matrix with the old one")]
    public Matrix4x4 LastProjectionMatrix;

    /// <summary>View of the last frame's camera.</summary>
    [FieldOffset(0x180)]
    [Source("function 1C8A3F0 stores the camera's view at the end and builds the reprojection matrix with the old one")]
    public Matrix4x4 LastViewMatrix;

    [FieldOffset(0x1C0)]
    [Source("function 1C8B910 loads \"FXAA.vpo\"; 1C8BCD0 uses it for every mode but TempAA")]
    public nint FxaaVertexShader;

    [FieldOffset(0x1C8)]
    [Source("function 1C8B910 loads \"TempAA.vpo\"")]
    public nint TempAAVertexShader;

    /// <summary>Pixel shaders in this order: FXAA, FXAA3, FXAA3HQ, DLAA, TempAA, TempAA with stencil mask, TempAA first frame, sharpen, stencil copy, stencil preparation, motion vector widening, stencil and motion preparation.</summary>
    [FieldOffset(0x1D0)]
    [Source("function 1C8B910 loads the names listed at 3AB0180; 1C8BCD0 picks the first five by AntiAliasType")]
    public fixed ulong PixelShaders[12];
}
