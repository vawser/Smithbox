using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXSkySimulation points to at 0x20. It has no vtable, so the game doesn't tell its name. Fog calculated in a 3D grid in front of the camera, lit by the sun and by local lights.</summary>
[GameClass("GXSR::GXSkySimulation+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2FC)]
public unsafe struct GXVolumetricFog
{
    [FieldOffset(0x0)]
    [Source("1C62BB0 makes the textures with it")]
    public nint Allocator;

    /// <summary>Compute shaders of the steps.</summary>
    [FieldOffset(0x8)]
    [Source("1C61E70 loads \"GXVolumetricFog_\" names: WriteInScattering, its Shadowed and PreShadowed versions, SolveVolumetricFog, WriteLocalDensityBox, WriteLocalLightPoint and Spot, ClearDensityAndLightBuffer, GenerateSceneMaxDepth, its H and V steps, DirLightShadow, DirLightShadowReproj, one never loaded, DirLightShadowPostFilter")]
    public fixed ulong ComputeShaders[15];

    [FieldOffset(0x80)]
    [Source("1C61E70 loads \"GXVolumetricFog_FullScreenQuad\"")]
    public nint VertexShader;

    /// <summary>Puts the fog on the scene.</summary>
    [FieldOffset(0x88)]
    [Source("1C61E70 loads \"GXVolumetricFog_SceneComposite\"")]
    public nint CompositePixelShader;

    [FieldOffset(0x90)]
    [Source("1C61E70 loads \"GXVolumetricFog_SceneComposite_Transmittance\"")]
    public nint CompositeTransmittancePixelShader;

    [FieldOffset(0x98)]
    [Source("1C61E70 loads \"GXVolumetricFog_SceneComposite_InScattering\"")]
    public nint CompositeInScatteringPixelShader;

    [FieldOffset(0xA0)]
    [Source("1C61E70 loads \"GXVolumetricFog_CancelInScattering\"")]
    public nint CancelInScatteringPixelShader;

    /// <summary>Width of the fog grid.</summary>
    [FieldOffset(0xB4)]
    [Source("1C62BB0 makes the 3D textures with it, at most 280h")]
    public int GridWidth;

    [FieldOffset(0xB8)]
    [Source("1C62BB0 makes the 3D textures with it, at most 280h")]
    public int GridHeight;

    /// <summary>Depth slices of the fog grid.</summary>
    [FieldOffset(0xBC)]
    [Source("1C62BB0 makes the 3D textures with it, at least 4")]
    public int GridDepth;

    [FieldOffset(0xC0)]
    [Source("1C61E70 makes it from VertexShader")]
    public nint InputLayout;

    /// <summary>The finished fog.</summary>
    [FieldOffset(0xC8)]
    [Source("1C62BB0 names it VolumeFogTex")]
    public GXTexture3D* VolumeFogTexture;

    [FieldOffset(0xD0)]
    [Source("1C62BB0 names it AccScatterTex")]
    public GXTexture3D* ScatterTexture;

    /// <summary>Farthest scene depth of each column of the grid.</summary>
    [FieldOffset(0xD8)]
    [Source("1C62BB0 names it SceneMaxDepth")]
    public GXTexture2D* SceneMaxDepthTexture;

    /// <summary>Work image between the horizontal and the vertical step.</summary>
    [FieldOffset(0xE0)]
    [Source("1C62BB0 names it SceneMaxDepthH")]
    public GXTexture2D* SceneMaxDepthHTexture;

    [FieldOffset(0xE8)]
    [Source("1C5E1B0 makes it with 4C0h bytes; 1C5E320 fills it each frame")]
    public nint ConstantBuffer;

    [FieldOffset(0x108)]
    [Source("1C5E1B0 makes it with 80h bytes; 1C63FE0 fills it for each local light")]
    public nint LocalLightConstantBuffer;

    [FieldOffset(0x118)]
    [Source("1C62BB0 names it DensityAccTex")]
    public GXTexture3D* DensityTexture;

    [FieldOffset(0x120)]
    [Source("1C62BB0 names it LocalLightRGAccTex")]
    public GXTexture3D* LocalLightTexture;

    /// <summary>Sunlight shadow in the fog, of this and of the last frame.</summary>
    [FieldOffset(0x128)]
    [Source("1C62BB0 names them LightShadow; 1C5E320 writes one and reads the other, by the frame's index")]
    public fixed ulong LightShadowTextures[2];

    [FieldOffset(0x138)]
    [Source("1C62BB0 names it LightShadowResult")]
    public GXTexture3D* LightShadowResultTexture;

    [FieldOffset(0x140)]
    [Source("1C62BB0 names it LightShadowResultFiltered")]
    public GXTexture3D* FilteredLightShadowTexture;

    /// <summary>Density added by the fog volumes placed in the map.</summary>
    [FieldOffset(0x150)]
    [Source("1C62BB0 names them FogVolumeDensityAcc and a number")]
    public fixed ulong FogVolumeDensityTextures[2];

    [FieldOffset(0x1D2)]
    [Source("1C5E1B0 and 1C5E2F0 copy VolumetricFogEnabled of the quality settings")]
    public bool IsEnabled;

    [FieldOffset(0x2F3)]
    [Source("1C61A20 runs DirLightShadowPostFilter while it is set, and the shadow is then read from FilteredLightShadowTexture")]
    public bool FiltersLightShadow;

    [FieldOffset(0x2F8)]
    [Source("1C63FE0 adds the groups of cells each local light is written to")]
    public int LocalLightCellCount;
}
