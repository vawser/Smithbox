using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GXAntiAliasingFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXAntiAliasingFilter", Vtable = 0xF5A9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct GXAntiAliasingFilter
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x8)]
    public float Unk_8;
}
