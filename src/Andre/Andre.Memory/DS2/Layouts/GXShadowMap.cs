using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GXShadowMap. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXShadowMap", Vtable = 0xF5D654)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11C)]
public unsafe struct GXShadowMap
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xEC)]
    public Texture2D Texture2D;

    [FieldOffset(0x108)]
    public Texture2D Texture2D_108;
}
