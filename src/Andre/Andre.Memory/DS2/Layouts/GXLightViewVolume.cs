using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GXLightViewVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXLightViewVolume", Vtable = 0xF5D804)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF4)]
public unsafe struct GXLightViewVolume
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0xF0)]
    public uint Unk_F0;
}
