using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSkySimulation. Holds the volumetric fog of a scene, despite the name of the class.</summary>
[GameClass("GXSR::GXSkySimulation", Vtable = 0x2F2B718, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXSkySimulation
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1B0EBF0 stores it and hands it to the fog, which makes its textures with it (1C62BB0)")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("1B0F140 sets it after setting up the fog; 1B0EF20 clears it")]
    public bool IsCreated;

    /// <summary>The volumetric fog while it is set up, null when not.</summary>
    [FieldOffset(0x18)]
    [Source("1B0F140 sets it to the fog at 20; 1B0F240 draws it")]
    public nint ActiveVolumetricFog;

    /// <summary>Not named yet. Seen: set to the result of 1C5CA30; passed as rcx to 1C5CDE0; tested for 0.</summary>
    [FieldOffset(0x20)]
    public GXVolumetricFog* Unk_20;
}
