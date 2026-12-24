using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXDepthScaleFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXDepthScaleFilter", Vtable = 0x324DEB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct GXDepthScaleFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x70)]
    public GXRenderToTexture GXRenderToTexture_70;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;
}
