using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXWaterInteractionManager. Its size isn't known: the struct ends at the last field found. Simulates the waves characters make when they move through water.</summary>
[GameClass("GXSR::GXWaterInteractionManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF4)]
public unsafe struct GXWaterInteractionManager
{
    [FieldOffset(0x60)]
    [Source("1BB2C40 runs only when this and the WaterInteraction quality setting are on")]
    public bool IsEnabled;

    /// <summary>Metres one pixel of the wave texture covers.</summary>
    [FieldOffset(0x64)]
    [Source("label Texel Size and default 0.02 in 1D9A300")]
    public float TexelSize;

    /// <summary>Width and height of the wave texture in pixels.</summary>
    [FieldOffset(0x68)]
    [Source("label Texture Resolution and default 2048 in 1D9A300")]
    public int TextureResolution;

    [FieldOffset(0x98)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint Lock;

    /// <summary>Advances the waves by TimeStep every frame; off uses the real frame time.</summary>
    [FieldOffset(0xDD)]
    [Source("1BB2C40 passes TimeStep when it is set, else the frame time; the constructor sets 1")]
    public bool UsesFixedTimeStep;

    /// <summary>Seconds the simulation advances per frame while UsesFixedTimeStep is on.</summary>
    [FieldOffset(0xE0)]
    [Source("1BB2C40 passes it to the simulation while UsesFixedTimeStep is set and the frame time otherwise, 1/30 by default")]
    public float TimeStep;

    [FieldOffset(0xE4)]
    [Source("1BB2870 counts IdleTime only while it is set")]
    public bool ResetsWhenIdle;

    /// <summary>Seconds since the last wave.</summary>
    [FieldOffset(0xEC)]
    [Source("1BB2870 adds the frame time; above IdleTimeLimit it resets the count at E8")]
    public float IdleTime;

    /// <summary>Seconds without waves before the simulation resets.</summary>
    [FieldOffset(0xF0)]
    [Source("1BB2870 compares IdleTime with it")]
    public float IdleTimeLimit;
}
