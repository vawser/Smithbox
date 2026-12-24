using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GXRenderToCubeTexture. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXRenderToCubeTexture", Vtable = 0xF5A44C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct GXRenderToCubeTexture
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public TextureCube TextureCube;

    [FieldOffset(0x18)]
    public TextureCube TextureCube_18;

    [FieldOffset(0x60)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x22C)]
    public uint Unk_22C;
}
