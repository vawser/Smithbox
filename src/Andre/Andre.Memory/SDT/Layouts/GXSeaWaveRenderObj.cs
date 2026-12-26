using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSeaWaveRenderObj</summary>
[GameClass("GXSR::GXSeaWaveRenderObj", Vtable = 0x324DD58, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GXSeaWaveRenderObj
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map's settings no longer change the sea.</summary>
    [FieldOffset(0x8)]
    [Source("label \"IgnoreParamFromOutside\" in 24B8B0")]
    public bool IgnoresSettings;

    [FieldOffset(0x10)]
    [Source("24B580 stores its argument and allocates the terrain and the renderer with it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("24B740 makes it; 24BBB0 draws with it")]
    public GXSeaWaveRenderer* Renderer;

    [FieldOffset(0x20)]
    [Source("24B740 makes it; 24BAD0 updates it")]
    public GXWaveTerrain* Terrain;

    /// <summary>Place and turn of the whole sea in the world.</summary>
    [FieldOffset(0x30)]
    [Source("24B580 sets the unit matrix; 24BAD0 hands a copy to 2477C0, which multiplies it with the BasisHeight move and the camera matrix for the draw")]
    public Matrix4x4 Transform;

    [FieldOffset(0x70)]
    [Source("24BA60 takes it off the current time to get DeltaTime and stores the current time")]
    public float LastTime;

    [FieldOffset(0x74)]
    [Source("24BA60 works it out; 24BAD0 moves the waves by it")]
    public float DeltaTime;

    [FieldOffset(0x78)]
    [Source("label \"Use Inner Simulation Time\" in 24B8B0; starts on")]
    public bool UsesInnerTime;

    [FieldOffset(0x79)]
    [Source("label \"Enable Average Inner Simulation Time\" in 24B8B0; starts on")]
    public bool UsesAverageTime;

    [FieldOffset(0x7A)]
    [Source("label \"Enable Fixed Inner Simulation Time\" in 24B8B0; 24BA60 then moves the waves by 1 divided by FixedFps")]
    public bool UsesFixedTime;

    [FieldOffset(0x7C)]
    [Source("label \"Fix Fps\" in 24B8B0; starts at 30")]
    public float FixedFps;
}
