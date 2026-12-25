using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXMotionBlurFilter. Motion blur. The scene uses one for the camera and objects and a second one, FurBlur, for fur.</summary>
[GameClass("GXBS::GXMotionBlurFilter", Vtable = 0x3038128, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct GXMotionBlurFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("function 1B4A240 stores its argument; the caller passes GXRenderingSystem.PostProcessManager")]
    public GXPostProcessManager* PostProcessManager;

    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x10)]
    [Source("function 1B4A240 copies its options here; 1B4B8B0 makes BlurTarget0 and 1 with it")]
    public int Width;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x14)]
    [Source("function 1B4A240; 1B4B8B0 makes BlurTarget0 and 1 with it")]
    public int Height;

    /// <summary>Pixel format of the picture (DXGI number).</summary>
    [FieldOffset(0x18)]
    [Source("function 1B4A240; 1B4B8B0 makes BlurTarget0 and 1 with it")]
    public int ColorFormat;

    /// <summary>Width of the image with the movement of each pixel. Halved when it is as big as the picture and ForceScaledVelocityBuffer is on.</summary>
    [FieldOffset(0x1C)]
    [Source("function 1B4A240; 1B4B8B0 makes VelocityTarget with it")]
    public int VelocityWidth;

    [FieldOffset(0x20)]
    [Source("function 1B4A240; 1B4B8B0 makes VelocityTarget with it")]
    public int VelocityHeight;

    /// <summary>Pixel format of the image with the movement of each pixel (DXGI number).</summary>
    [FieldOffset(0x24)]
    [Source("function 1B4A240; 22h (two 16 bit floats) for the second filter")]
    public int VelocityFormat;

    [FieldOffset(0x28)]
    [Source("function 1B4B8B0 makes no targets when it is set")]
    public bool SkipsTargets;

    /// <summary>Set for the second filter, which blurs fur.</summary>
    [FieldOffset(0x29)]
    [Source("function 1A20880 sets it in the options of GXSceneContext.MotionBlurFilter2 only")]
    public bool IsFurBlur;

    [FieldOffset(0x2C)]
    [Source("function 1B4A240 sets it at its end")]
    public bool IsCreated;

    /// <summary>Pixel shaders in this order: 1 plain blur, 2-3 camera movement, 4 old widening, 5-8 packing and shrinking the movement image, 9-13 widening it, 14-21 the blur, each kind normal and in both directions.</summary>
    [FieldOffset(0x30)]
    [Source("1B4A240 loads the 21 \"MotionBlur\" names listed at 3C2C540")]
    public fixed ulong PixelShaders[21];

    /// <summary>First of two images the blur is drawn into in turn.</summary>
    [FieldOffset(0x160)]
    [Source("1B4B8B0 makes it at full size; 1B4C830 blurs into the two in turn")]
    public GXRenderTarget2D* BlurTarget0;

    /// <summary>Second of two images the blur is drawn into in turn.</summary>
    [FieldOffset(0x168)]
    [Source("1B4B8B0 makes it like BlurTarget0")]
    public GXRenderTarget2D* BlurTarget1;

    /// <summary>Movement and depth of each pixel.</summary>
    [FieldOffset(0x170)]
    [Source("1B4B8B0 makes it at the velocity size; 1B4BBD0 draws movement and depth into it")]
    public GXRenderTarget2D* VelocityTarget;

    /// <summary>First of two small movement images, widened in turn.</summary>
    [FieldOffset(0x178)]
    [Source("1B4B8B0 makes it half as big as VelocityTarget; 1B4B420 shrinks VelocityTarget into it")]
    public GXRenderTarget2D* SmallVelocityTarget0;

    /// <summary>Second of two small movement images, widened in turn.</summary>
    [FieldOffset(0x180)]
    [Source("1B4B8B0 makes it like SmallVelocityTarget0; 1B4B0B0 and 1B4ADF0 widen the movement into it")]
    public GXRenderTarget2D* SmallVelocityTarget1;

    /// <summary>Not named yet. Seen: address passed as rdx to 19F24D0; passed as rcx to 1AF1CA0; tested for 0.</summary>
    [FieldOffset(0x188)]
    public ulong Unk_188;

    /// <summary>Not named yet. Seen: address passed as rdx to 19F24D0; passed as rcx to 1AF1CA0; copied to another object.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>When true, the settings below keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x198)]
    [Source("1B4A6F0 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresSettings;

    [FieldOffset(0x19C)]
    [Source("1B4A6F0; label Enable in 1BAD960")]
    public bool IsEnabled;

    [FieldOffset(0x1A4)]
    [Source("1B4A6F0; label Intensity")]
    public float Intensity;

    [FieldOffset(0x1B0)]
    [Source("1B4A6F0; label Blur Max Length")]
    public float BlurMaxLength;

    [FieldOffset(0x1B4)]
    [Source("1B4A6F0; label Shutter Speed; 1B4A790 uses 1 / value as the fixed simulation time")]
    public float ShutterSpeed;

    /// <summary>Samples taken along the blur of each pixel.</summary>
    [FieldOffset(0x1B8)]
    [Source("1B4A6F0; label Sample Count")]
    public int SampleCount;

    /// <summary>How many times the blur pass is repeated.</summary>
    [FieldOffset(0x1BC)]
    [Source("1B4A6F0; label Blur RecurrenceCount")]
    public int BlurRecurrenceCount;

    /// <summary>Blurs both ahead of and behind the movement.</summary>
    [FieldOffset(0x1C4)]
    [Source("1B4A6F0; label Bidirectional Blur")]
    public bool IsBidirectional;

    /// <summary>Scales the blur by the real time measured between frames instead of the game's own frame time.</summary>
    [FieldOffset(0x1C5)]
    [Source("1B4A6F0; label Use Inner Simulation Time; 1B4A790 picks the measured time when set, else the game's frame time")]
    public bool UseInnerSimulationTime;

    /// <summary>Uses the smoothed real frame time. Only has an effect together with UseInnerSimulationTime.</summary>
    [FieldOffset(0x1C6)]
    [Source("1B4A6F0; label Enable Average Inner Simulation Time; 1B4A790")]
    public bool UseAverageSimulationTime;

    /// <summary>Uses 1 / ShutterSpeed as the simulation time. Overrides the two switches before it.</summary>
    [FieldOffset(0x1C7)]
    [Source("1B4A6F0; label Enable Fixed Inner Simulation Time")]
    public bool UseFixedSimulationTime;

    /// <summary>Blurs shorter than this many pixels are skipped.</summary>
    [FieldOffset(0x1CC)]
    [Source("1B4A6F0; label Blur Cutoff threshold in Pixel")]
    public float BlurCutoffPixels;

    /// <summary>Seconds of movement the blur stands for this frame.</summary>
    [FieldOffset(0x1D0)]
    [Source("1B4A790 stores the chosen time")]
    public float SimulationTime;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0x1D8)]
    public byte Unk_1D8;

    /// <summary>Constant buffer of the motion blur shaders.</summary>
    [FieldOffset(0x1E0)]
    [Source("1B4A240 makes it with 140h bytes; 1B4C830 fills it")]
    public nint ConstantBuffer;
}
