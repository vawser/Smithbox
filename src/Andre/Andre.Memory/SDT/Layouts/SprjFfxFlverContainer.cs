using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFfxFlverContainer</summary>
[GameClass("NS_SPRJ::SprjFfxFlverContainer", Vtable = 0x2B5E0D8, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct SprjFfxFlverContainer
{
    [FieldOffset(0x0)]
    public GXFfxFlverContainer Base;
}
