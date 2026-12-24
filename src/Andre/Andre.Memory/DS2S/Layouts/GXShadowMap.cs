using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXShadowMap. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXShadowMap", Vtable = 0x11E25D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct GXShadowMap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xE0)]
    public Texture2D Texture2D;

    [FieldOffset(0x110)]
    public Texture2D Texture2D_110;
}
