using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXMotionBlurFilter. Motion blur. The scene uses one for the camera and objects and a second one, FurBlur, for fur.</summary>
[GameClass("GXBS::GXMotionBlurFilter", Vtable = 0x324C778, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct GXMotionBlurFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("13DD90 stores it")]
    public GXPostProcessManager* PostProcessManager;

    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x10)]
    [Source("13DD90 fills it from the scene's size; 238F40 makes the images with it")]
    public int Width;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x14)]
    [Source("13DD90 fills it from the scene's size; 238F40 makes the images with it")]
    public int Height;

    /// <summary>Pixel format of the picture (DXGI number).</summary>
    [FieldOffset(0x18)]
    [Source("13DD90 picks the format from the scene's setup; 238F40 makes BlurTarget0 and 1 with it")]
    public int ColorFormat;

    /// <summary>Width in pixels of the image with the movement of each pixel.</summary>
    [FieldOffset(0x1C)]
    [Source("13DD90 stores the width of the scene's velocity image here, in front of VelocityHeight, when it sets the filter up")]
    public int VelocityWidth;

    [FieldOffset(0x20)]
    [Source("13DD90 stores it behind the width; 236590 reads it")]
    public int VelocityHeight;

    /// <summary>Pixel format of the image with the movement of each pixel (DXGI number).</summary>
    [FieldOffset(0x24)]
    [Source("13DD90 stores it behind the width; 236590 reads it")]
    public int VelocityFormat;

    [FieldOffset(0x28)]
    [Source("235030 clears it, 13DD90 fills it with the setup; 238F40 makes no images when it is set")]
    public bool SkipsTargets;

    [FieldOffset(0x2C)]
    [Source("13DD90 sets it after loading the shaders; 235350 clears it")]
    public bool IsCreated;

    /// <summary>Pixel shaders, counted from 0: 0 plain blur, 1-2 camera movement, 3 old widening, 4-7 packing and shrinking the movement image, 8-12 widening it, 13-20 the blur, each kind normal and in both directions.</summary>
    [FieldOffset(0x30)]
    [Source("13DD90 loads the 21 names listed at 3114950")]
    public fixed ulong PixelShaders[21];

    /// <summary>First of two images the blur is drawn into in turn.</summary>
    [FieldOffset(0x160)]
    [Source("238F40 makes it at full size")]
    public GXRenderTarget2D* BlurTarget0;

    /// <summary>Second of two images the blur is drawn into in turn.</summary>
    [FieldOffset(0x168)]
    [Source("238F40 makes it at full size")]
    public GXRenderTarget2D* BlurTarget1;

    /// <summary>Movement and depth of each pixel.</summary>
    [FieldOffset(0x170)]
    [Source("238F40 makes it at the size of the movement image, or half of it when that is full size and ForceScaledVelocityBuffer is on; label Velocity Depth Pack in 239A10")]
    public GXRenderTarget2D* VelocityTarget;

    /// <summary>First of two small movement images, widened in turn.</summary>
    [FieldOffset(0x178)]
    [Source("238F40 makes it at half the size of VelocityTarget; label Coarse Velocity in 239A10")]
    public GXRenderTarget2D* SmallVelocityTarget0;

    /// <summary>Second of two small movement images, widened in turn.</summary>
    [FieldOffset(0x180)]
    [Source("238F40 makes it after SmallVelocityTarget0")]
    public GXRenderTarget2D* SmallVelocityTarget1;

    /// <summary>When true, the settings below keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x188)]
    [Source("140FA0 copies the settings only while it is 0; the constructor sets 0; label IgnoreParamFromOutside in 239A10")]
    public bool IgnoresSettings;

    [FieldOffset(0x18C)]
    [Source("140FA0 copies the setting; label Enable in 295E70")]
    public bool IsEnabled;

    /// <summary>0 Simple, 1 FrontMask, 2 FrontBackMask, 3 Reconstruction.</summary>
    [FieldOffset(0x190)]
    [Source("label Mode and its value list in 239260; the constructor sets 3")]
    public int Mode;

    [FieldOffset(0x194)]
    [Source("140FA0 copies the setting; label in 239260")]
    public float Intensity;

    /// <summary>Old setting, marked as deprecated by the game itself.</summary>
    [FieldOffset(0x198)]
    [Source("label (Deprecated)Object Blur Intensity in 239260; the constructor sets 1")]
    public float ObjectBlurIntensity;

    /// <summary>Old setting, marked as deprecated by the game itself.</summary>
    [FieldOffset(0x19C)]
    [Source("label (Deprecated)Camera Blur Intensity in 239260; the constructor sets 1")]
    public float CameraBlurIntensity;

    [FieldOffset(0x1A0)]
    [Source("140FA0 copies the setting; label in 239260")]
    public float BlurMaxLength;

    [FieldOffset(0x1A4)]
    [Source("140FA0 copies the setting; label in 239260")]
    public float ShutterSpeed;

    /// <summary>Samples taken along the blur of each pixel.</summary>
    [FieldOffset(0x1A8)]
    [Source("140FA0 copies the setting; label in 239260")]
    public int SampleCount;

    /// <summary>How many times the blur pass is repeated.</summary>
    [FieldOffset(0x1AC)]
    [Source("140FA0 copies the setting; label in 239260")]
    public int BlurRecurrenceCount;

    /// <summary>Blurs both ahead of and behind the movement.</summary>
    [FieldOffset(0x1B4)]
    [Source("140FA0 copies the setting; label in 239260")]
    public bool IsBidirectional;

    /// <summary>Scales the blur by the real time measured between frames instead of the game's own frame time.</summary>
    [FieldOffset(0x1B5)]
    [Source("140FA0 copies the setting and picks the measured time when set, else the game's frame time; label in 239260")]
    public bool UseInnerSimulationTime;

    /// <summary>Uses the smoothed real frame time. Only has an effect together with UseInnerSimulationTime.</summary>
    [FieldOffset(0x1B6)]
    [Source("140FA0; label Enable Average Inner Simulation Time in 239260")]
    public bool UseAverageSimulationTime;

    /// <summary>Uses 1 / ShutterSpeed as the simulation time. Overrides the two switches before it.</summary>
    [FieldOffset(0x1B7)]
    [Source("140FA0; label Enable Fixed Inner Simulation Time in 239260")]
    public bool UseFixedSimulationTime;

    /// <summary>Blurs shorter than this many pixels are skipped.</summary>
    [FieldOffset(0x1BC)]
    [Source("140FA0 copies the setting; label in 239260")]
    public float BlurCutoffPixels;

    /// <summary>Seconds of movement the blur stands for this frame.</summary>
    [FieldOffset(0x1C0)]
    [Source("140FA0 stores the chosen time")]
    public float SimulationTime;

    /// <summary>Test switch that shows the pixels BlurCutoffPixels leaves out.</summary>
    [FieldOffset(0x1C4)]
    [Source("label Show Cutoff Pixels in 239260; the constructor sets 0")]
    public bool ShowsCutoffPixels;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0x1C8)]
    public byte Unk_1C8;

    /// <summary>Constant buffer of the motion blur shaders.</summary>
    [FieldOffset(0x1D0)]
    [Source("13DD90 makes it with 140h bytes; 237690 fills it")]
    public nint ConstantBuffer;
}
