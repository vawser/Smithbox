using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXAntiAliasingFilter. Anti-aliasing: FXAA, DLAA and temporal anti-aliasing (TempAA) with their settings and history images.</summary>
[GameClass("GXBS::GXAntiAliasingFilter", Vtable = 0x324D6C8, Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct GXAntiAliasingFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>When true, the settings below keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x8)]
    [Source("2D7C68 copies the settings only while it is 0; label IgnoreParamFromOutside in 242BE0")]
    public bool IgnoresSettings;

    [FieldOffset(0x9)]
    [Source("2429F0 copies it; label Enable in 242BE0; 241400 draws nothing when it is 0")]
    public bool IsEnabled;

    /// <summary>0 FXAA2, 1 FXAA3, 2 FXAA3 HQ, 3 DLAA, 4 TempAA. One lower than the value in the GPARAM.</summary>
    [FieldOffset(0xC)]
    [Source("2429F0 stores the setting minus 1; value list in 242BE0; 241400 picks PixelShaders with it")]
    public int AntiAliasType;

    [FieldOffset(0x10)]
    [Source("2402E0 copies it from the setup; 240730 doubles JitterCount with it")]
    public bool DoublesJitterCount;

    [FieldOffset(0x18)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float FxaaAlpha;

    [FieldOffset(0x1C)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float FxaaReduceMin;

    [FieldOffset(0x20)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float FxaaReduceMul;

    [FieldOffset(0x24)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float FxaaSpanMax;

    [FieldOffset(0x30)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float DlaaThreshold;

    [FieldOffset(0x34)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float DlaaLambda;

    [FieldOffset(0x38)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float DlaaEpsilon;

    /// <summary>Whether TempAA follows the movement of the camera when it mixes in earlier frames.</summary>
    [FieldOffset(0x48)]
    [Source("label EnableReproj in 242BE0; 240730 builds the matrix to the last frame only when it is set")]
    public bool UsesReprojection;

    /// <summary>How much of the earlier frames TempAA keeps.</summary>
    [FieldOffset(0x4C)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float FeedbackWeight;

    /// <summary>How much the movement of a pixel changes the weight of the earlier frames.</summary>
    [FieldOffset(0x50)]
    [Source("label VelocityWeightFactor in 242BE0; 241400 hands it to the TempAA shader; 23FF30 default 0.001")]
    public float VelocityWeightFactor;

    /// <summary>Number of sub-pixel camera positions TempAA cycles through.</summary>
    [FieldOffset(0x54)]
    [Source("2429F0 copies it; label JitterCount in 242BE0; default 8")]
    public int JitterCount;

    [FieldOffset(0x58)]
    [Source("2429F0; label EnableDitherSwitch in 242BE0")]
    public bool IsDitherSwitchEnabled;

    [FieldOffset(0x59)]
    [Source("2429F0; label EnableStencilMask in 242BE0; 240730 draws the mask only when it is set")]
    public bool IsStencilMaskEnabled;

    /// <summary>Widens moving edges so their pixels use the moving object's motion.</summary>
    [FieldOffset(0x5A)]
    [Source("2429F0; label EnableMotionVectorDilation in 242BE0; 240730 draws the wider motion vectors only when it is set")]
    public bool IsMotionVectorDilationEnabled;

    [FieldOffset(0x5C)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float SharpenIntensity;

    [FieldOffset(0x60)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float SharpenRangeMin;

    [FieldOffset(0x64)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float SharpenRangeMax;

    [FieldOffset(0x68)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float SubpixelFeedbackFactor;

    /// <summary>Feedback weight of pixels that were drawn this frame in checkerboard rendering.</summary>
    [FieldOffset(0x6C)]
    [Source("2429F0; label CBFeedbackWeightSampled in 242BE0; default 0.8")]
    public float CheckerboardWeightSampled;

    /// <summary>Feedback weight of pixels that were filled in by checkerboard rendering.</summary>
    [FieldOffset(0x70)]
    [Source("2429F0; label CBFeedbackWeightFiltered in 242BE0; default 0.9")]
    public float CheckerboardWeightFiltered;

    /// <summary>Blur of pixels whose history could not be used.</summary>
    [FieldOffset(0x74)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float RejectedPixelBlurIntensity;

    /// <summary>Feedback weight scale of pixels without a stencil mask.</summary>
    [FieldOffset(0x78)]
    [Source("2429F0 copies it; label in 242BE0")]
    public float FeedbackScaleNoMask;

    /// <summary>Feedback weight scale for each of the three stencil masks.</summary>
    [FieldOffset(0x7C)]
    [Source("2429F0; labels FBWeightScale(0) to (2) in 348A20")]
    public fixed float FeedbackScaleByMask[3];

    /// <summary>How much the feedback scale is cancelled in each of the four depth ranges.</summary>
    [FieldOffset(0x88)]
    [Source("2429F0 copies it; label in 242BE0")]
    public fixed float FeedbackCancelByDepth[4];

    /// <summary>Depths that separate the four ranges.</summary>
    [FieldOffset(0x98)]
    [Source("2429F0 copies it; label in 242BE0")]
    public fixed float FeedbackBorderDepths[3];

    /// <summary>Constant buffer of the TempAA shaders.</summary>
    [FieldOffset(0xA8)]
    [Source("function 2402E0 makes it with F0h bytes; 241400 fills it from the TempAA settings")]
    public nint TempAAConstantBuffer;

    /// <summary>Constant buffer shared by all modes.</summary>
    [FieldOffset(0xB8)]
    [Source("function 2402E0 makes it with A0h bytes; 241400 fills it for every mode")]
    public nint ConstantBuffer;

    /// <summary>Work image of the same size and format as the picture.</summary>
    [FieldOffset(0xC8)]
    [Source("2402E0 makes it with the size and format of the picture; 241400 uses it as the second image beside the scene while it draws")]
    public GXRenderTarget2D* SceneCopyTexture;

    [FieldOffset(0xD0)]
    [Source("function 2402E0 makes it from FxaaVertexShader")]
    public nint FxaaInputLayout;

    /// <summary>The image TempAA carries from frame to frame. The two textures swap roles every frame.</summary>
    [FieldOffset(0xD8)]
    [Source("label TempAA Copy Buff[0] in 242BE0; 241400 draws into the one HistoryIndex picks")]
    public GXRenderTarget2D* HistoryTexture0;

    /// <summary>The other of the two images TempAA carries from frame to frame.</summary>
    [FieldOffset(0xE0)]
    [Source("label TempAA Copy Buff[1] in 242BE0; picked with HistoryIndex")]
    public GXRenderTarget2D* HistoryTexture1;

    /// <summary>Motion vectors TempAA compares with, of this frame or the last. Without dilation it always holds the last frame.</summary>
    [FieldOffset(0xE8)]
    [Source("label Motion Vector[0] in 242BE0; 240730 makes it")]
    public GXRenderTarget2D* MotionTexture0;

    /// <summary>Widened motion vectors of this frame or the last. Only used with motion vector dilation.</summary>
    [FieldOffset(0xF0)]
    [Source("label Motion Vector[1] in 242BE0; 241280 releases it")]
    public GXRenderTarget2D* MotionTexture1;

    /// <summary>Stencil mask of this frame or the last. The two textures swap roles every frame.</summary>
    [FieldOffset(0xF8)]
    [Source("240040 constructs a pair of pointers here; 240580 releases them")]
    public GXRenderTarget2D* StencilMaskTexture0;

    [FieldOffset(0x100)]
    [Source("second of the pair at F8; 240580 releases it")]
    public GXRenderTarget2D* StencilMaskTexture1;

    /// <summary>Which of the two history textures is used this frame, 0 or 1.</summary>
    [FieldOffset(0x108)]
    [Source("240730 and 241400 pick the texture with it; 241400 stores 1 minus it at the end")]
    public uint HistoryIndex;

    /// <summary>Which sub-pixel camera position is used.</summary>
    [FieldOffset(0x10C)]
    [Source("240730 raises it each frame and starts at 0 again when it reaches JitterCount, or twice that with DoublesJitterCount")]
    public uint JitterIndex;

    [FieldOffset(0x110)]
    [Source("240730 goes to the other value each frame while IsDitherSwitchEnabled is set, else 0")]
    public uint DitherPhase;

    /// <summary>False when there is no earlier image to mix in, so the next frame starts anew.</summary>
    [FieldOffset(0x120)]
    [Source("240730 sets it after a TempAA frame and clears it when anti-aliasing is off; 240580 clears it")]
    public bool HasHistory;

    /// <summary>Projection of the last frame's camera.</summary>
    [FieldOffset(0x130)]
    [Source("240730 stores the camera's projection at the end and reprojects with the old one")]
    public Matrix4x4 LastProjectionMatrix;

    /// <summary>View of the last frame's camera.</summary>
    [FieldOffset(0x170)]
    [Source("240730 stores the camera's view at the end and reprojects with the old one")]
    public Matrix4x4 LastViewMatrix;

    [FieldOffset(0x1B0)]
    [Source("function 2402E0 loads \"FXAA.vpo\"; 241400 uses it for every mode but TempAA")]
    public nint FxaaVertexShader;

    /// <summary>Pixel shaders in this order: FXAA, FXAA3, FXAA3HQ, DLAA, TempAA, TempAA with stencil mask, sharpen, stencil copy, stencil preparation, motion vector widening, stencil and motion preparation.</summary>
    [FieldOffset(0x1B8)]
    [Source("2402E0 loads the 11 names listed at 3114A90")]
    public fixed ulong PixelShaders[11];
}
