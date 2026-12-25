using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem+DA50 points to at 0x8. It has no vtable, so the game doesn't tell its name. Adds up the light of every light source.</summary>
[GameClass("GXSR::GXRenderingSystem+DA50+8", Size = 0x468)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x468)]
public unsafe struct GXLightingSystem
{
    /// <summary>Buffer from which the graphics card reads how many groups to run for lights with shadows.</summary>
    [FieldOffset(0x238)]
    [Source("1CF1E90 creates it and names its buffer \"GXLightingSystem: LightingShadowedDispatchIndirectArgsArray\"")]
    public nint ShadowedDispatchArgs;

    /// <summary>The graphics card can run the light shaders that use wave operations.</summary>
    [FieldOffset(0x408)]
    [Source("1CF1E90 asks the D3D12 device for its options (feature 8) and sets it when wave operations work with 32 to 64 lanes")]
    public bool SupportsWaveOps;
}
