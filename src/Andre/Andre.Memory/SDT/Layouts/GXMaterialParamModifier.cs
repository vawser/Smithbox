using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXMaterialParamModifier. Replaces material values of one model or decal.</summary>
[GameClass("GXBS::GXMaterialParamModifier", Vtable = 0x323D778, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXMaterialParamModifier
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List of the replaced values.</summary>
    [FieldOffset(0x8)]
    [Source("1619A0 makes it; 161B40 adds a value to it, such as \"BlendRate\" (87A280); 354EE0 hands it to the drawing of a decal")]
    public GXMaterialParamOverrides* Overrides;
}
