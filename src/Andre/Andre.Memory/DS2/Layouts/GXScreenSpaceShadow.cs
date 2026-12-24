using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GXScreenSpaceShadow. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXScreenSpaceShadow", Vtable = 0xF5A2D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXScreenSpaceShadow
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x34)]
    public Texture2D Texture2D;

    [FieldOffset(0x48)]
    public byte Unk_48;

    [FieldOffset(0x49)]
    public byte Unk_49;

    [FieldOffset(0x55)]
    public byte Unk_55;

    [FieldOffset(0x5C)]
    public Texture2D Texture2D_5C;
}
