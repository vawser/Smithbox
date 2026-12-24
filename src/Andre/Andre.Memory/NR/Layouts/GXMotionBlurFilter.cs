using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXMotionBlurFilter. Its size isn't known: the struct ends at the last field found. Motion blur. The scene uses one for the camera and objects and a second one, FurBlur, for fur.</summary>
[GameClass("GXBS::GXMotionBlurFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct GXMotionBlurFilter
{
    [FieldOffset(0x29)]
    public byte Unk_29;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x190)]
    public ulong Unk_190;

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

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;
}
