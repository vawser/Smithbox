using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXRenderToTexture. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXRenderToTexture", Vtable = 0x11E0498)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct GXRenderToTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public Texture2D Texture2D;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public Texture2D Texture2D_40;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public Texture2D Texture2D_68;
}
