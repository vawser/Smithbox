using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSeaWaveRenderObj</summary>
[GameClass("GXSR::GXSeaWaveRenderObj", Vtable = 0x303F5B0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GXSeaWaveRenderObj
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("1B9AA80 stores its argument and allocates the terrain and the renderer with it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    public GXSeaWaveRenderer* GXSeaWaveRenderer;

    [FieldOffset(0x20)]
    public GXWaveTerrain* GXWaveTerrain;
}
