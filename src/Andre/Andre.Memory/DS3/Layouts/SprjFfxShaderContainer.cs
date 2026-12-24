using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjFfxShaderContainer</summary>
[GameClass("NS_SPRJ::SprjFfxShaderContainer", Vtable = 0x2957138, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjFfxShaderContainer
{
    [FieldOffset(0x0)]
    public GXShaderContainer Base;
}
