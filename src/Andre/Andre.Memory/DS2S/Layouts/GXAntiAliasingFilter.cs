using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXAntiAliasingFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXAntiAliasingFilter", Vtable = 0x11E04C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xFE)]
public unsafe struct GXAntiAliasingFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x1C)]
    public ushort Unk_1C;

    [FieldOffset(0x68)]
    public Texture2D Texture2D;

    [FieldOffset(0xE8)]
    public uint Unk_E8;

    [FieldOffset(0xFD)]
    public byte Unk_FD;
}
