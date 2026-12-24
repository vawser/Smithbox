using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXDepthScaleFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXDepthScaleFilter", Vtable = 0x3D5E070)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct GXDepthScaleFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x68)]
    public GXRenderToTexture GXRenderToTexture_68;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;
}
