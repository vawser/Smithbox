using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjFfxFlverContainer</summary>
[GameClass("NS_SPRJ::SprjFfxFlverContainer", Vtable = 0x2956F68, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct SprjFfxFlverContainer
{
    [FieldOffset(0x0)]
    public GXFfxFlverContainer Base;
}
