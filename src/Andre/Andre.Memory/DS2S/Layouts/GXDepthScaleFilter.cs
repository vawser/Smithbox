using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXDepthScaleFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXDepthScaleFilter", Vtable = 0x11E0628)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct GXDepthScaleFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0xA0)]
    public GXRenderToTexture GXRenderToTexture_A0;
}
