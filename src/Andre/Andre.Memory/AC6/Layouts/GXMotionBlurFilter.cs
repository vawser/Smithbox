using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXMotionBlurFilter. Its size isn't known: the struct ends at the last field found. Motion blur. The scene uses one for the camera and objects and a second one, FurBlur, for fur.</summary>
[GameClass("GXBS::GXMotionBlurFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F8)]
public unsafe struct GXMotionBlurFilter
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    [Source("function 232F770 stores its argument; the caller passes GXRenderingSystem.PostProcessManager")]
    public GXPostProcessManager* PostProcessManager;

    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x10)]
    [Source("function 232F770 copies its options here; 2331120 makes BlurTarget0 and 1 with it")]
    public int Width;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x14)]
    [Source("232F770 copies its options here; 2331120 takes the size of BlurTarget0 and 1 from the options")]
    public int Height;

    /// <summary>Pixel format of the picture (DXGI number).</summary>
    [FieldOffset(0x18)]
    [Source("function 232F770; 2331120 makes BlurTarget0 and 1 with it")]
    public int ColorFormat;

    /// <summary>Width of the image with the movement of each pixel.</summary>
    [FieldOffset(0x1C)]
    [Source("232F770 copies its options here; 2331120 makes VelocityTarget with it")]
    public int VelocityWidth;

    [FieldOffset(0x20)]
    [Source("function 232F770; 2331120 makes VelocityTarget with it")]
    public int VelocityHeight;

    /// <summary>Pixel format of the image with the movement of each pixel (DXGI number).</summary>
    [FieldOffset(0x24)]
    [Source("function 232F770 copies it; 23277A0 passes 22h (two 16 bit floats) for both filters")]
    public int VelocityFormat;

    [FieldOffset(0x28)]
    [Source("function 2331120 makes no targets when it is set")]
    public bool SkipsTargets;

    /// <summary>Set for the second filter, which blurs fur.</summary>
    [FieldOffset(0x29)]
    [Source("function 23277A0 sets it in the options of GXSceneContext.MotionBlurFilter2 only")]
    public bool IsFurBlur;

    [FieldOffset(0x2C)]
    [Source("function 232F770 sets it at its end")]
    public bool IsCreated;

    /// <summary>Pixel shaders, counted from 0: 0-1 camera movement, 2-5 packing and shrinking the movement image, 6-10 widening it, 11-18 the blur, each also as a two-sided variant.</summary>
    [FieldOffset(0x30)]
    [Source("232F770 loads the 19 shaders listed at 4D6D930; two of the list in ER are gone")]
    public fixed ulong PixelShaders[19];

    /// <summary>Debug: compares every frame with the same old camera.</summary>
    [FieldOffset(0xC8)]
    [Source("label PrevCameraFixed in 232E300; 232E860 then uses the stored matrices and does not renew them")]
    public bool KeepsLastCamera;

    /// <summary>View of the last frame's camera.</summary>
    [FieldOffset(0xD0)]
    [Source("232E860 stores the camera's first matrix here after comparing the picture with the old one")]
    public Matrix4x4 LastViewMatrix;

    /// <summary>Projection of the last frame's camera.</summary>
    [FieldOffset(0x110)]
    [Source("232E860 stores the camera's converted projection (23A7790) here")]
    public Matrix4x4 LastProjectionMatrix;

    /// <summary>First of two images the blur is drawn into in turn.</summary>
    [FieldOffset(0x150)]
    [Source("2331120 makes it at the size of the picture")]
    public GXRenderTarget2D* BlurTarget0;

    /// <summary>Second of two images the blur is drawn into in turn.</summary>
    [FieldOffset(0x158)]
    [Source("2331120 makes it like BlurTarget0")]
    public GXRenderTarget2D* BlurTarget1;

    /// <summary>Movement and depth of each pixel.</summary>
    [FieldOffset(0x160)]
    [Source("2331120 makes it at the velocity size; 23314E0 draws movement and depth into it")]
    public GXRenderTarget2D* VelocityTarget;

    /// <summary>First of two small movement images, widened in turn.</summary>
    [FieldOffset(0x168)]
    [Source("2331120 makes it half as big as VelocityTarget; 2330B50 shrinks VelocityTarget into it")]
    public GXRenderTarget2D* SmallVelocityTarget0;

    /// <summary>Second of two small movement images, widened in turn.</summary>
    [FieldOffset(0x170)]
    [Source("2331120 makes it like SmallVelocityTarget0; 23307F0 and 2330530 widen the movement into it")]
    public GXRenderTarget2D* SmallVelocityTarget1;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXAtomicReferenceCountObject+0 (on GXBS::GXRenderTarget2D); compared with the result of 24154B0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x178)]
    public ulong Unk_178;

    /// <summary>Not named yet. Seen: passed as rcx to 247A9B0; address passed as rdx to 23A9660; tested for 0.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    /// <summary>Not named yet. Seen: passed as rcx to 247A9B0; address passed as rdx to 23A9660; copied to another object.</summary>
    [FieldOffset(0x188)]
    public ulong Unk_188;

    /// <summary>Not named yet. Seen: passed as rcx to 247A9B0; address passed as rdx to 23A9660; copied to another object.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>When true, the settings below keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x198)]
    [Source("label IgnoreParamFromOutside in 232E300; 232FCD0 does nothing while it is set")]
    public bool IgnoresSettings;

    [FieldOffset(0x19C)]
    [Source("232D730 labels it Enable; 232FCD0 copies it")]
    public bool IsEnabled;

    [FieldOffset(0x1A4)]
    [Source("232D730 labels it Motion Blur Intensity; 232FCD0 copies it from the settings")]
    public float Intensity;

    [FieldOffset(0x1B0)]
    [Source("232D730 labels it Blur Max Length; 232FCD0 copies it from the settings")]
    public float BlurMaxLength;

    /// <summary>The exposure time is 1 divided by this value, in seconds.</summary>
    [FieldOffset(0x1B4)]
    [Source("232D730 labels it Shutter Speed; 232FCD0 copies it; 232FE7F uses 1 divided by it as the time")]
    public float ShutterSpeed;

    /// <summary>Samples taken along the blur of each pixel.</summary>
    [FieldOffset(0x1B8)]
    [Source("232D730 labels it Sample Count; 232FCD0 copies it from the settings")]
    public int SampleCount;

    /// <summary>How many times the blur pass is repeated.</summary>
    [FieldOffset(0x1BC)]
    [Source("232D730 labels it Recurrence Count; 232FCD0 copies it from the settings")]
    public int BlurRecurrenceCount;

    /// <summary>Blurs both ahead of and behind the movement.</summary>
    [FieldOffset(0x1C4)]
    [Source("232D730 labels it Bidirectional Blur; 232FCD0 copies it from the settings")]
    public bool IsBidirectional;

    /// <summary>Scales the blur by the real time measured between frames instead of the game's own frame time.</summary>
    [FieldOffset(0x1C5)]
    [Source("232FCD0 copies it from the block the editor 234AE10 labels Use Inner Simulation Time; 232FE7F takes the measured time when set, else the game's frame time")]
    public bool UseInnerSimulationTime;

    /// <summary>Uses the smoothed real frame time. Only read while UseInnerSimulationTime is set.</summary>
    [FieldOffset(0x1C6)]
    [Source("232FCD0; label Enable Average Inner Simulation Time in 234AE10; 232FE7F takes the smoothed one of the two measured times when set")]
    public bool UseAverageSimulationTime;

    /// <summary>Uses 1 / ShutterSpeed as the simulation time. Overrides the other two choices.</summary>
    [FieldOffset(0x1C7)]
    [Source("232FCD0; label Enable Fixed Inner Simulation Time in 234AE10; 232FE7F takes 1 / ShutterSpeed when set")]
    public bool UseFixedSimulationTime;

    /// <summary>Blurs shorter than this many pixels are skipped.</summary>
    [FieldOffset(0x1CC)]
    [Source("232FCD0; label Blur Cutoff threshold in Pixel in 234AE10; 0.5 by default, 232CEE0")]
    public float BlurCutoffPixels;

    /// <summary>Photo mode: blurs the picture as if the camera moved by CameraOffset. New in Armored Core VI.</summary>
    [FieldOffset(0x1D0)]
    [Source("232E860 moves the old camera by CameraOffset and draws the camera blur with it when set; 232FE7F uses the fixed time then; 0 by default")]
    public bool UsesCameraOffset;

    /// <summary>Movement the camera is given for UsesCameraOffset, in view space.</summary>
    [FieldOffset(0x1D4)]
    [Source("232E860 takes it off the position in the old view matrix; A54230 turns CSPhotoModeMan's vector by the camera and passes it")]
    public fixed float CameraOffset[3];

    /// <summary>Seconds of movement the blur stands for this frame.</summary>
    [FieldOffset(0x1E0)]
    [Source("232FE7F stores the chosen time")]
    public float SimulationTime;

    /// <summary>Constant buffer of the motion blur shaders.</summary>
    [FieldOffset(0x1F0)]
    [Source("232F770 makes it with 140h bytes; 23307F0 fills it")]
    public nint ConstantBuffer;
}
