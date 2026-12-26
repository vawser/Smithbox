using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSFD4ModelItemMaterialParamModifier</summary>
[GameClass("NS_SPRJ::CSFD4ModelItemMaterialParamModifier", Vtable = 0x2B55A10, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSFD4ModelItemMaterialParamModifier
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public GXMaterialParamModifier GXMaterialParamModifier;
}
