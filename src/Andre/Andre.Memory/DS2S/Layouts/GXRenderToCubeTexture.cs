using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXRenderToCubeTexture. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXRenderToCubeTexture", Vtable = 0x11E04B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3B0)]
public unsafe struct GXRenderToCubeTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public TextureCube TextureCube;

    [FieldOffset(0x28)]
    public TextureCube TextureCube_28;

    [FieldOffset(0xB0)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x3A8)]
    public ulong Unk_3A8;
}
