using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXMotionBlurFilter. Its size isn't known: the struct ends at the last field found. Motion blur. The scene uses one for the camera and objects and a second one, FurBlur, for fur.</summary>
[GameClass("GXBS::GXMotionBlurFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct GXMotionBlurFilter
{
    /// <summary>Points to a GXBS::GXPostProcessManager</summary>
    [FieldOffset(0x8)]
    [Source("function 1D23AC0 stores its argument; the caller passes GXRenderingSystem.PostProcessManager")]
    public nint PostProcessManager;

    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x10)]
    [Source("function 1D23AC0 copies its options here; 1D25990 makes BlurTarget0 and 1 with it")]
    public int Width;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x14)]
    [Source("function 1D23AC0; 1D25990 makes BlurTarget0 and 1 with it")]
    public int Height;

    /// <summary>Pixel format of the picture (DXGI number).</summary>
    [FieldOffset(0x18)]
    [Source("function 1D23AC0; 1D25990 makes BlurTarget0 and 1 with it")]
    public int ColorFormat;

    /// <summary>Width of the image with the movement of each pixel. Halved when it is as big as the picture and ForceScaledVelocityBuffer is on.</summary>
    [FieldOffset(0x1C)]
    [Source("function 1D23AC0; 1D25990 makes VelocityTarget with it")]
    public int VelocityWidth;

    [FieldOffset(0x20)]
    [Source("function 1D23AC0; 1D25990 makes VelocityTarget with it")]
    public int VelocityHeight;

    /// <summary>Pixel format of the image with the movement of each pixel (DXGI number).</summary>
    [FieldOffset(0x24)]
    [Source("function 1D23AC0; 22h (two 16 bit floats) for the second filter")]
    public int VelocityFormat;

    [FieldOffset(0x28)]
    [Source("function 1D25990 makes no targets when it is set")]
    public bool SkipsTargets;

    /// <summary>Set for the second filter, which blurs fur.</summary>
    [FieldOffset(0x29)]
    [Source("1BC16C0 sets it in the options of the second filter only; 1D25100 tests it")]
    public bool IsFurBlur;

    [FieldOffset(0x2C)]
    [Source("function 1D23AC0 sets it at its end")]
    public bool IsCreated;

    /// <summary>Pixel shaders in this order: 1-2 camera movement, 3-6 packing and shrinking the movement image, 7-11 widening it, 12-19 the blur, each kind normal and in both directions.</summary>
    [FieldOffset(0x30)]
    [Source("function 1D23AC0 loads the 19 \"MotionBlur\" names listed at 3AB1690")]
    public fixed ulong PixelShaders[19];

    /// <summary>First of two images the blur is drawn into in turn.</summary>
    [FieldOffset(0x150)]
    [Source("function 1D25990 makes it at full size")]
    public GXRenderTarget2D* BlurTarget0;

    /// <summary>Second of two images the blur is drawn into in turn.</summary>
    [FieldOffset(0x158)]
    [Source("function 1D25990 makes it like BlurTarget0")]
    public GXRenderTarget2D* BlurTarget1;

    /// <summary>Movement and depth of each pixel.</summary>
    [FieldOffset(0x160)]
    [Source("function 1D25990 makes it at the velocity size")]
    public GXRenderTarget2D* VelocityTarget;

    /// <summary>First of two small movement images, widened in turn.</summary>
    [FieldOffset(0x168)]
    [Source("function 1D25990 makes it half as big as VelocityTarget")]
    public GXRenderTarget2D* SmallVelocityTarget0;

    /// <summary>Second of two small movement images, widened in turn.</summary>
    [FieldOffset(0x170)]
    [Source("function 1D25990 makes it like SmallVelocityTarget0")]
    public GXRenderTarget2D* SmallVelocityTarget1;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rdx to 1C46740; passed as rcx to virtual 0 of GXBS::GXRenderTarget2D.</summary>
    [FieldOffset(0x178)]
    public ulong Unk_178;

    /// <summary>Not named yet. Seen: address passed as rdx to 1608E5; passed as rcx to 1CAB3A0; tested for 0.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    /// <summary>Not named yet. Seen: address passed as rdx to 1608E5; passed as rcx to 1CAB3A0; tested for 0.</summary>
    [FieldOffset(0x188)]
    public ulong Unk_188;

    /// <summary>Not named yet. Seen: address passed as rdx to 1608E5; passed as rcx to 1CAB3A0; tested for 0.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Not named yet. Seen: address passed as rdx to 1608E5; passed as rcx to 1CAB3A0; tested for 0.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>When true, the settings below keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x1A0)]
    [Source("1D24710 copies the settings only while it is 0")]
    public bool IgnoresSettings;

    [FieldOffset(0x1A4)]
    [Source("1D24710; label Enable in 1D8ABA0")]
    public bool IsEnabled;

    [FieldOffset(0x1AC)]
    [Source("1D24710; label Intensity in 1D8ABA0")]
    public float Intensity;

    [FieldOffset(0x1B8)]
    [Source("1D24710; label Blur Max Length")]
    public float BlurMaxLength;

    [FieldOffset(0x1BC)]
    [Source("1D24710; label Shutter Speed; 1D247E0 uses 1 / value as the fixed simulation time")]
    public float ShutterSpeed;

    /// <summary>Samples taken along the blur of each pixel.</summary>
    [FieldOffset(0x1C0)]
    [Source("1D24710; label Sample Count")]
    public int SampleCount;

    /// <summary>How many times the blur pass is repeated.</summary>
    [FieldOffset(0x1C4)]
    [Source("1D24710; label Blur RecurrenceCount")]
    public int BlurRecurrenceCount;

    /// <summary>Blurs both ahead of and behind the movement.</summary>
    [FieldOffset(0x1CC)]
    [Source("1D24710; label Bidirectional Blur")]
    public bool IsBidirectional;

    /// <summary>Scales the blur by the real time measured between frames instead of the game's own frame time.</summary>
    [FieldOffset(0x1CD)]
    [Source("1D24710; label Use Inner Simulation Time; 1D247E0")]
    public bool UseInnerSimulationTime;

    /// <summary>Uses the smoothed real frame time. Only has an effect together with UseInnerSimulationTime.</summary>
    [FieldOffset(0x1CE)]
    [Source("1D24710; label Enable Average Inner Simulation Time; 1D247E0")]
    public bool UseAverageSimulationTime;

    /// <summary>Uses 1 / ShutterSpeed as the simulation time. Overrides the two switches before it.</summary>
    [FieldOffset(0x1CF)]
    [Source("1D24710; label Enable Fixed Inner Simulation Time")]
    public bool UseFixedSimulationTime;

    /// <summary>Blurs shorter than this many pixels are skipped.</summary>
    [FieldOffset(0x1D4)]
    [Source("1D24710; label Blur Cutoff threshold in Pixel")]
    public float BlurCutoffPixels;

    [FieldOffset(0x1D8)]
    [Source("1D247E0 uses 1 / ShutterSpeed when it is set, whatever UseFixedSimulationTime says")]
    public bool ForcesFixedTime;

    /// <summary>Seconds of movement the blur stands for this frame.</summary>
    [FieldOffset(0x1E8)]
    [Source("1D247E0 stores the chosen time")]
    public float SimulationTime;

    /// <summary>Constant buffer of the motion blur shaders.</summary>
    [FieldOffset(0x1F8)]
    [Source("function 1D23AC0 makes it with 140h bytes; 1D25100 binds it")]
    public nint ConstantBuffer;
}
