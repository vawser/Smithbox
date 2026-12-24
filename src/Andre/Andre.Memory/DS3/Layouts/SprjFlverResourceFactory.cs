using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjFlverResourceFactory</summary>
[GameClass("NS_SPRJ::SprjFlverResourceFactory", Vtable = 0x294E6B8, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct SprjFlverResourceFactory
{
    [FieldOffset(0x0)]
    public GXFlverResourceFactory Base;
}
