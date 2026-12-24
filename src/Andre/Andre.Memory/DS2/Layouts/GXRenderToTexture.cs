using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GXRenderToTexture. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXRenderToTexture", Vtable = 0xF5A440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXRenderToTexture
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public Texture2D Texture2D;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public Texture2D Texture2D_24;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public Texture2D Texture2D_3C;
}
