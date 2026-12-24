using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXSeaWaveRenderObj. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSeaWaveRenderObj", Vtable = 0x3D5D5A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXSeaWaveRenderObj
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public GXSeaWaveRenderer* GXSeaWaveRenderer;

    [FieldOffset(0x20)]
    public GXWaveTerrain* GXWaveTerrain;
}
