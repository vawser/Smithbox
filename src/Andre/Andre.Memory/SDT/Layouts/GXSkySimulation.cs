using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSkySimulation. Its size isn't known: the struct ends at the last field found. Holds the volumetric fog of a scene, despite the name of the class.</summary>
[GameClass("GXSR::GXSkySimulation", Vtable = 0x324DD90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXSkySimulation
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("24C8F0 clears it; 13DD90 clears it while it makes the fog anew")]
    public bool IsCreated;

    /// <summary>The volumetric fog while it is set up, null when not.</summary>
    [FieldOffset(0x18)]
    [Source("13DD90 stores VolumetricFog here when the feature is on; 24CCC0 draws it")]
    public nint ActiveVolumetricFog;

    /// <summary>Draws the fog of the scene that takes light and shadow.</summary>
    [FieldOffset(0x20)]
    [Source("13CB60 allocates 2C0h bytes, constructs it with 39E9E0 and stores it; 24C8F0 destroys it")]
    public GXVolumetricFog* VolumetricFog;
}
