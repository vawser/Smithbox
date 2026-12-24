using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GXDepthScaleFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXDepthScaleFilter", Vtable = 0xF5BDC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct GXDepthScaleFilter
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x60)]
    public GXRenderToTexture GXRenderToTexture_60;
}
