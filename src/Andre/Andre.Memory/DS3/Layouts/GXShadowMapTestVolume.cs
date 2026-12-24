using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXShadowMapTestVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXShadowMapTestVolume", Vtable = 0x3D5D168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD1)]
public unsafe struct GXShadowMapTestVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xD0)]
    public byte Unk_D0;
}
