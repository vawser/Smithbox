using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXAntiAliasingFilter. Anti-aliasing: FXAA, DLAA and temporal anti-aliasing (TempAA) with their settings and history images.</summary>
[GameClass("GXBS::GXAntiAliasingFilter", Vtable = 0x3E60038, Size = 0x230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct GXAntiAliasingFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>When true, the settings below keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x8)]
    [Source("label IgnoreParamFromOutside in 23E6AC0")]
    public bool IgnoresSettings;

    [FieldOffset(0x9)]
    [Source("label Enable in 23E6AC0; 23E8FF0 and 23E8E60 test it")]
    public bool IsEnabled;

    [FieldOffset(0xA)]
    [Source("23E7AB0 creates the images and sets it, 23E86F0 releases them and clears it")]
    public bool AreTargetsCreated;

    /// <summary>0 FXAA2, 1 FXAA3, 2 FXAA3 HQ, 3 DLAA, 4 TempAA. One lower than the value in the GPARAM.</summary>
    [FieldOffset(0xC)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public int AntiAliasType;

    [FieldOffset(0x10)]
    [Source("23E7AB0 doubles JitterCount when it is set")]
    public bool DoublesJitterCount;

    /// <summary>Picture the filter works on.</summary>
    [FieldOffset(0x18)]
    [Source("function 23E8BD0 copies it from its options and makes WorkTarget like it")]
    public GXRenderTarget2D* ResultTarget;

    /// <summary>The scene is drawn in checkerboard rendering.</summary>
    [FieldOffset(0x20)]
    [Source("23E8BD0 copies its options here; 23277A0 puts the checkerboard option there, the same value 23E8BD0 also stores in DoublesJitterCount")]
    public bool IsCheckerboardRendering;

    /// <summary>Temporal anti-aliasing was asked for when the filter was set up.</summary>
    [FieldOffset(0x21)]
    [Source("23E7AB0 skips TempAA when it is 0; 23E8E60 returns false without it")]
    public bool AllowsTempAA;

    [FieldOffset(0x28)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float FxaaAlpha;

    [FieldOffset(0x2C)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float FxaaReduceMin;

    [FieldOffset(0x30)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float FxaaReduceMul;

    [FieldOffset(0x34)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float FxaaSpanMax;

    [FieldOffset(0x40)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float DlaaThreshold;

    [FieldOffset(0x44)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float DlaaLambda;

    [FieldOffset(0x48)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float DlaaEpsilon;

    /// <summary>Whether TempAA follows the movement of the camera when it mixes in earlier frames.</summary>
    [FieldOffset(0x58)]
    [Source("function 23E7AB0 hands the shader a matrix from the last camera only while it is set, else one that changes nothing; starts at 1")]
    public bool UsesReprojection;

    /// <summary>How much of the earlier frames TempAA keeps.</summary>
    [FieldOffset(0x5C)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float FeedbackWeight;

    [FieldOffset(0x60)]
    [Source("label VelocityWeightFactor in 23E6AC0; 0.001 by default, 23E79A0")]
    public float VelocityWeightFactor;

    /// <summary>Number of sub-pixel camera positions TempAA cycles through.</summary>
    [FieldOffset(0x64)]
    [Source("label JitterCount in 23E6AC0; 23E7AB0 counts JitterIndex up to it")]
    public int JitterCount;

    [FieldOffset(0x68)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public bool IsDitherSwitchEnabled;

    [FieldOffset(0x69)]
    [Source("label EnableStencilMask in 23E6AC0; 23E7AB0 creates StencilMaskTexture0 and 1 when set")]
    public bool IsStencilMaskEnabled;

    /// <summary>Widens moving edges so their pixels use the moving object's motion.</summary>
    [FieldOffset(0x6A)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public bool IsMotionVectorDilationEnabled;

    [FieldOffset(0x6C)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float SharpenIntensity;

    [FieldOffset(0x70)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float SharpenRangeMin;

    [FieldOffset(0x74)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float SharpenRangeMax;

    [FieldOffset(0x78)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float SubpixelFeedbackFactor;

    /// <summary>Feedback weight of pixels that were drawn this frame in checkerboard rendering.</summary>
    [FieldOffset(0x7C)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float CheckerboardWeightSampled;

    /// <summary>Feedback weight of pixels that were filled in by checkerboard rendering.</summary>
    [FieldOffset(0x80)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float CheckerboardWeightFiltered;

    /// <summary>Blur of pixels whose history could not be used.</summary>
    [FieldOffset(0x84)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float RejectedPixelBlurIntensity;

    /// <summary>Feedback weight scale of pixels without a stencil mask.</summary>
    [FieldOffset(0x88)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public float FeedbackScaleNoMask;

    /// <summary>Feedback weight scale for each of the three stencil masks.</summary>
    [FieldOffset(0x8C)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public fixed float FeedbackScaleByMask[3];

    /// <summary>How much the feedback scale is cancelled in each of the four depth ranges.</summary>
    [FieldOffset(0x98)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public fixed float FeedbackCancelByDepth[4];

    /// <summary>Depths that separate the four ranges.</summary>
    [FieldOffset(0xA8)]
    [Source("label in 23E6AC0; 23EA670 copies the GPARAM value")]
    public fixed float FeedbackBorderDepths[3];

    /// <summary>Constant buffer of the TempAA shaders.</summary>
    [FieldOffset(0xB8)]
    [Source("function 23E8BD0 makes it with 110h bytes; 23E8FF0 fills it from the TempAA settings")]
    public nint TempAAConstantBuffer;

    /// <summary>Constant buffer shared by all modes.</summary>
    [FieldOffset(0xC8)]
    [Source("function 23E8BD0 makes it with A0h bytes; 23E8FF0 fills it for every mode")]
    public nint ConstantBuffer;

    [FieldOffset(0xD8)]
    [Source("function 23E8BD0 takes it from the target pool with the size and format of ResultTarget; 23E8FF0 draws into it")]
    public GXRenderTarget2D* WorkTarget;

    [FieldOffset(0xE0)]
    [Source("function 23E8BD0 makes it from FxaaVertexShader")]
    public nint FxaaInputLayout;

    [FieldOffset(0xE8)]
    [Source("function 23E8BD0 makes it from TempAAVertexShader")]
    public nint TempAAInputLayout;

    /// <summary>The image TempAA carries from frame to frame. The two textures swap roles every frame.</summary>
    [FieldOffset(0xF0)]
    [Source("23E7AB0 creates the pair; 23E8FF0 picks one with HistoryIndex")]
    public GXRenderTarget2D* HistoryTexture0;

    [FieldOffset(0xF8)]
    [Source("second of the pair at F0; label TempAA Copy Buff[1] in 23E6AC0")]
    public GXRenderTarget2D* HistoryTexture1;

    /// <summary>Motion vectors TempAA compares with, of this frame or the last. Without dilation it always holds the last frame.</summary>
    [FieldOffset(0x100)]
    [Source("23E7AB0 creates it; picked with HistoryIndex when IsMotionVectorDilationEnabled is set")]
    public GXRenderTarget2D* MotionTexture0;

    /// <summary>Widened motion vectors of this frame or the last. Only used with motion vector dilation.</summary>
    [FieldOffset(0x108)]
    [Source("second of the pair at 100, picked with HistoryIndex; 23E7AB0 creates it only when IsMotionVectorDilationEnabled is set")]
    public GXRenderTarget2D* MotionTexture1;

    /// <summary>Stencil mask of this frame or the last. The two textures swap roles every frame.</summary>
    [FieldOffset(0x110)]
    [Source("23E7AB0 creates the pair when IsStencilMaskEnabled is set and releases it otherwise; picked with HistoryIndex")]
    public GXRenderTarget2D* StencilMaskTexture0;

    [FieldOffset(0x118)]
    [Source("second of the pair at 110")]
    public GXRenderTarget2D* StencilMaskTexture1;

    /// <summary>Which of the two history textures is used this frame, 0 or 1.</summary>
    [FieldOffset(0x120)]
    [Source("23E8FF0 indexes F0 with it and stores 1 minus it at the end of the frame")]
    public uint HistoryIndex;

    /// <summary>Which sub-pixel camera position is used this frame.</summary>
    [FieldOffset(0x124)]
    [Source("23E7AB0 raises it each frame and starts again at 0 when it reaches JitterCount, twice that in checkerboard rendering")]
    public uint JitterIndex;

    /// <summary>Switches between 0 and 1 from frame to frame.</summary>
    [FieldOffset(0x128)]
    [Source("23E7AB0 sets it to 1 minus itself each frame while UsesDitherSwitch at 68 is on, else to 0")]
    public uint DitherPhase;

    /// <summary>Frames TempAA has collected since the history began.</summary>
    [FieldOffset(0x12C)]
    [Source("23E7AB0 sets 0 when the history starts anew, then adds 1 per frame up to 255; the first frame uses the \"TempAAFirstFrame\" shader")]
    public uint HistoryFrameCount;

    /// <summary>False when there is no earlier image to mix in, so the next frame starts anew.</summary>
    [FieldOffset(0x130)]
    [Source("23E7AB0 sets it after TempAA ran and clears it for the other modes")]
    public bool HasHistory;

    /// <summary>Exposure of the last frame, to match the brightness of the history.</summary>
    [FieldOffset(0x134)]
    [Source("inferred: 23E7AB0 divides 4DC of the render context, the exposure, by it and stores that one")]
    public float LastExposure;

    /// <summary>Projection of the last frame's camera.</summary>
    [FieldOffset(0x140)]
    [Source("23E7AB0 stores the camera's first matrix after building the reprojection from the old one")]
    public Matrix4x4 LastProjectionMatrix;

    /// <summary>View of the last frame's camera.</summary>
    [FieldOffset(0x180)]
    [Source("23E7AB0 stores the camera's second matrix after building the reprojection from the old one")]
    public Matrix4x4 LastViewMatrix;

    [FieldOffset(0x1C0)]
    [Source("function 23E8BD0 loads \"FXAA.vpo\"; 23E8FF0 uses it for every mode but TempAA")]
    public nint FxaaVertexShader;

    [FieldOffset(0x1C8)]
    [Source("function 23E8BD0 loads \"TempAA.vpo\"")]
    public nint TempAAVertexShader;

    /// <summary>Pixel shaders in this order: FXAA, FXAA3, FXAA3HQ, DLAA, TempAA, TempAA with stencil mask, TempAA first frame, sharpen, stencil copy, stencil preparation, motion vector widening, stencil and motion preparation.</summary>
    [FieldOffset(0x1D0)]
    [Source("23E8BD0 loads the shaders listed at 4D6E3A0")]
    public fixed ulong PixelShaders[12];
}
