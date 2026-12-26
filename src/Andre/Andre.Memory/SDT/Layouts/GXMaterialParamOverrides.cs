using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXBS::GXMaterialParamModifier points to at 0x8. It has no vtable, so the game doesn't tell its name. List of material values that replace the material's own.</summary>
[GameClass("GXBS::GXMaterialParamModifier+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXMaterialParamOverrides
{
    [FieldOffset(0x0)]
    [Source("161BC0 frees the list with it")]
    public nint EntriesAllocator;

    /// <summary>Replaced values, each with two names.</summary>
    [FieldOffset(0x8)]
    [Source("161BC0 clears each entry of 90h bytes and frees the list; 314020 copies the entries for the drawing")]
    public nint EntriesBegin;

    [FieldOffset(0x10)]
    [Source("end of the vector at +8 (161BC0, 314020)")]
    public nint EntriesEnd;

    [FieldOffset(0x18)]
    [Source("third pointer of the vector at +8, cleared by 1619A0")]
    public nint EntriesCapacityEnd;
}
