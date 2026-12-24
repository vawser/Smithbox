using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXFlverResourceFactory. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXFlverResourceFactory", Vtable = 0x3D44118)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct GXFlverResourceFactory
{
    [FieldOffset(0x0)]
    public GXModelResourceFactory Base;
}
