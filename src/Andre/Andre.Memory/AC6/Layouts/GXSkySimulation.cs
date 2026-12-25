using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSkySimulation. Holds the volumetric fog of a scene, despite the name of the class.</summary>
[GameClass("GXSR::GXSkySimulation", Vtable = 0x3E77AB0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXSkySimulation
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("24AB070 stores it and hands it to the fog, which makes its textures with it (26672B0)")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("24AB5D0 sets it after setting up the fog; 24AB3B0 clears it")]
    public bool IsCreated;

    /// <summary>The volumetric fog while it is set up, null when not.</summary>
    [FieldOffset(0x18)]
    [Source("24AB5D0 sets it to the fog at 20; 24AB6D0 draws it")]
    public nint ActiveVolumetricFog;

    /// <summary>Not named yet. Seen: set to the result of 265F050; passed as rcx to 265F540; tested for 0.</summary>
    [FieldOffset(0x20)]
    public GXVolumetricFog* Unk_20;
}
