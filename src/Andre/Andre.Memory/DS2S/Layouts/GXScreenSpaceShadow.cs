using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXScreenSpaceShadow. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXScreenSpaceShadow", Vtable = 0x11E0478)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct GXScreenSpaceShadow
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x38)]
    public Texture2D Texture2D;

    [FieldOffset(0x58)]
    public byte Unk_58;

    [FieldOffset(0x59)]
    public byte Unk_59;

    [FieldOffset(0x65)]
    public byte Unk_65;

    [FieldOffset(0x70)]
    public Texture2D Texture2D_70;
}
