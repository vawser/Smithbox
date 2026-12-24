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
    public ulong Unk_8;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x29)]
    public byte Unk_29;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public ulong Unk_188;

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

    [FieldOffset(0x1D8)]
    public byte Unk_1D8;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;
}
