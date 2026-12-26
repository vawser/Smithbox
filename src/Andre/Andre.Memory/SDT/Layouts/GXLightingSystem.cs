using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRenderingSystem+12060 points to at 0x8. It has no vtable, so the game doesn't tell its name. Adds up the light of every light source.</summary>
[GameClass("GXSR::GXRenderingSystem+12060+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x528)]
public unsafe struct GXLightingSystem
{
    /// <summary>Lights are sorted into tiles even when light volumes are drawn.</summary>
    [FieldOffset(0x0)]
    [Source("286C60; label \"OrganizeLight\"; with LightingTechnique 0, 283040 sorts lights only when this and ForwardPassLightingEnabled of the quality settings are set")]
    public bool OrganizesLights;

    /// <summary>How lights are applied: 0 light volumes, 1 a compute shader sorts them and a pixel shader lights, 4 the same without shadows; with 2, 3, 5 and 6 a compute shader lights as well (5 and 6 without shadows).</summary>
    [FieldOffset(0x1)]
    [Source("286C60; label \"LightingTechnique\" and its value list 0, 1 and 4; 280320 sets 4; 283040, 285CA0 and 2860B0 pick the shaders by it")]
    public byte LightingTechnique;

    [FieldOffset(0x8)]
    [Source("281100 loads \"GXLightAcc\"")]
    public nint LightVertexShader;

    [FieldOffset(0x10)]
    [Source("281100 makes it from LightVertexShader")]
    public nint LightInputLayout;

    /// <summary>Pixel shaders for that many point lights in one draw.</summary>
    [FieldOffset(0x18)]
    [Source("281100 loads \"GXLightAcc_DPointLight%d\" for 1 to 12 lights")]
    public fixed ulong PointLightShaders[12];

    [FieldOffset(0x78)]
    [Source("281100 loads \"GXLightAcc_DPointLightShadowed%d\"")]
    public fixed ulong ShadowedPointLightShaders[4];

    [FieldOffset(0x98)]
    [Source("281100 loads \"GXLightAcc_LegacyDPointLight%d\"")]
    public fixed ulong LegacyPointLightShaders[12];

    [FieldOffset(0xF8)]
    [Source("281100 loads \"GXLightAcc_LegacyDPointLightShadowed%d\"")]
    public fixed ulong LegacyShadowedPointLightShaders[4];

    [FieldOffset(0x118)]
    [Source("281100 loads \"GXLightAcc_DSpotLight%d\"")]
    public fixed ulong SpotLightShaders[4];

    [FieldOffset(0x138)]
    [Source("281100 loads \"GXLightAcc_DSpotLightShadowed%d\"")]
    public fixed ulong ShadowedSpotLightShaders[4];

    /// <summary>Spot light that projects a picture.</summary>
    [FieldOffset(0x158)]
    [Source("281100 loads \"GXLightAcc_SpotLightMask1\"")]
    public nint MaskedSpotLightShader;

    [FieldOffset(0x160)]
    [Source("281100 loads \"GXLightAcc_SpotLightMaskShadowed1\"")]
    public nint ShadowedMaskedSpotLightShader;

    [FieldOffset(0x168)]
    [Source("281100 loads \"GXLightAcc_DDirLight1\"")]
    public nint SunLightShader;

    [FieldOffset(0x170)]
    [Source("281100 loads \"GXLightAcc_DDirLightShadowed1\"")]
    public nint ShadowedSunLightShader;

    [FieldOffset(0x178)]
    [Source("281100 loads \"GXLightAcc_DDirLightShadowed1_Cloud\"")]
    public nint CloudShadowedSunLightShader;

    [FieldOffset(0x180)]
    [Source("281100 loads \"GXLightAcc_DPointLightMS%d\"")]
    public fixed ulong MultisampledPointLightShaders[12];

    [FieldOffset(0x1E0)]
    [Source("281100 loads \"GXLightAcc_DPointLightShadowedMS%d\"")]
    public fixed ulong MultisampledShadowedPointLightShaders[4];

    [FieldOffset(0x200)]
    [Source("281100 loads \"GXLightAcc_LegacyDPointLightMS%d\"")]
    public fixed ulong MultisampledLegacyPointLightShaders[12];

    [FieldOffset(0x260)]
    [Source("281100 loads \"GXLightAcc_LegacyDPointLightShadowedMS%d\"")]
    public fixed ulong MultisampledLegacyShadowedPointLightShaders[4];

    [FieldOffset(0x280)]
    [Source("281100 loads \"GXLightAcc_DSpotLightMS%d\"")]
    public fixed ulong MultisampledSpotLightShaders[4];

    [FieldOffset(0x2A0)]
    [Source("281100 loads \"GXLightAcc_DSpotLightShadowedMS%d\"")]
    public fixed ulong MultisampledShadowedSpotLightShaders[4];

    [FieldOffset(0x2C0)]
    [Source("281100 loads \"GXLightAcc_DDirLight1MS\"")]
    public nint MultisampledSunLightShader;

    [FieldOffset(0x2C8)]
    [Source("281100 loads \"GXLightAcc_DDirLightShadowed1MS\"")]
    public nint MultisampledShadowedSunLightShader;

    [FieldOffset(0x2D0)]
    [Source("281100 loads \"GXRend_TileBasedLighting\"")]
    public nint TileLightingShader;

    [FieldOffset(0x2D8)]
    [Source("281100 loads \"GXRend_TileBasedLightingSdw\"")]
    public nint ShadowedTileLightingShader;

    [FieldOffset(0x2E0)]
    [Source("2805B0 makes the four for the light volumes")]
    public fixed ulong DepthStencilStates[4];

    [FieldOffset(0x300)]
    [Source("2805B0 makes it with 170h bytes; 283040 fills it")]
    public nint LightingConstantBuffer;

    [FieldOffset(0x308)]
    [Source("2805B0 makes it with 10h bytes; 2895A0 uses it when it draws point lights")]
    public nint SmallConstantBuffer;

    [FieldOffset(0x310)]
    [Source("2805B0 makes it with 50h bytes; 288120 and 288B60 fill it for each light volume")]
    public nint TransformConstantBuffer;

    /// <summary>Constant buffers with the values of 1 to 12 lights.</summary>
    [FieldOffset(0x318)]
    [Source("2805B0 makes twelve that grow with the number of lights; 288120 picks one by that number")]
    public fixed ulong LightConstantBuffers[12];

    [FieldOffset(0x378)]
    [Source("2805B0 makes twelve that grow with the number of lights; 288120 picks one by that number")]
    public fixed ulong ShadowConstantBuffers[12];

    /// <summary>Never filled in this game: the setup puts the sphere's vertices into the wrong mesh.</summary>
    [FieldOffset(0x3D8)]
    [Source("280320 clears the mesh from here to SphereIndexCount and 288120 draws it for point lights with shadows; 2805B0 stores the vertices in BoxVertexBuffer instead")]
    public nint SphereVertexBuffer;

    [FieldOffset(0x3E0)]
    [Source("2805B0 makes it with the triangles of a sphere; 288120 draws the mesh for point lights with shadows")]
    public nint SphereIndexBuffer;

    [FieldOffset(0x3E8)]
    [Source("2805B0")]
    public int SphereVertexCount;

    [FieldOffset(0x3EC)]
    [Source("2805B0")]
    public int SphereIndexCount;

    /// <summary>Holds the sphere's vertices once the setup is done.</summary>
    [FieldOffset(0x3F0)]
    [Source("2805B0 makes it with 8 corners and later stores the vertices of the sphere over it; 288B60 draws the mesh for spot lights")]
    public nint BoxVertexBuffer;

    [FieldOffset(0x3F8)]
    [Source("2805B0 makes it with 14 indices")]
    public nint BoxIndexBuffer;

    [FieldOffset(0x400)]
    [Source("2805B0 sets 8")]
    public int BoxVertexCount;

    [FieldOffset(0x404)]
    [Source("2805B0 sets 14")]
    public int BoxIndexCount;

    [FieldOffset(0x408)]
    [Source("281100 loads \"GXLightAccTransform\"")]
    public nint TransformVertexShader;

    [FieldOffset(0x410)]
    [Source("281100 makes it from TransformVertexShader")]
    public nint TransformInputLayout;

    /// <summary>Which lights touch each tile of the picture.</summary>
    [FieldOffset(0x418)]
    [Source("281F10 creates it with 64 entries for each tile")]
    public GXStructuredBuffer_LIGHT_INDICES_ST* LightIndices;

    [FieldOffset(0x420)]
    [Source("281F10 creates it")]
    public GXStructuredBuffer_POINTLIGHT_SHADOW_ST* PointLightShadows;

    [FieldOffset(0x428)]
    [Source("281F10 creates it")]
    public GXStructuredBuffer_SPOTLIGHT_SHADOW_ST* SpotLightShadows;

    [FieldOffset(0x430)]
    [Source("281F10 creates it")]
    public GXStructuredBuffer_DEBUG_INFO* DebugInfo;

    [FieldOffset(0x438)]
    [Source("281F10 creates it")]
    public GXStructuredBuffer_WORK_DATA* WorkData;

    [FieldOffset(0x440)]
    [Source("281F10 creates it")]
    public GXStructuredBuffer_LOOKUP_ST* Lookup;

    /// <summary>Compute shader that lights the picture after the lights are sorted into tiles, 8 by 8 pixels a group.</summary>
    [FieldOffset(0x448)]
    [Source("281100 loads \"GXLight8\"; 2860B0 runs it for technique 5, a group for each ComputeThreadSize pixels")]
    public nint TileLightComputeShader8;

    [FieldOffset(0x450)]
    [Source("281100 loads \"GXLight16\"; 2860B0 picks it when ComputeThreadSize is 16")]
    public nint TileLightComputeShader16;

    [FieldOffset(0x458)]
    [Source("281100 loads \"GXLight\"; 2860B0 picks it when ComputeThreadSize is neither 8 nor 16")]
    public nint TileLightComputeShader32;

    [FieldOffset(0x460)]
    [Source("281100 loads \"GXLight8Sdw\"; 2860B0 picks it for technique 2")]
    public nint ShadowedTileLightComputeShader8;

    [FieldOffset(0x468)]
    [Source("281100 loads \"GXLight16Sdw\"; 2860B0 picks it for technique 2")]
    public nint ShadowedTileLightComputeShader16;

    [FieldOffset(0x470)]
    [Source("281100 loads \"GXLightSdw\"; 2860B0 picks it for technique 2")]
    public nint ShadowedTileLightComputeShader32;

    /// <summary>Compute shader that lights the picture for lighting technique 6, 8 by 8 pixels a group.</summary>
    [FieldOffset(0x478)]
    [Source("281100 loads \"GXLightCompute8\"; 2860B0 runs it for technique 6")]
    public nint LightComputeShader8;

    [FieldOffset(0x480)]
    [Source("281100 loads \"GXLightCompute16\"")]
    public nint LightComputeShader16;

    [FieldOffset(0x488)]
    [Source("281100 loads \"GXLightCompute\"")]
    public nint LightComputeShader32;

    [FieldOffset(0x490)]
    [Source("281100 loads \"GXLightCompute8Sdw\"; 2860B0 picks it for technique 3")]
    public nint ShadowedLightComputeShader8;

    [FieldOffset(0x498)]
    [Source("281100 loads \"GXLightCompute16Sdw\"")]
    public nint ShadowedLightComputeShader16;

    [FieldOffset(0x4A0)]
    [Source("281100 loads \"GXLightComputeSdw\"")]
    public nint ShadowedLightComputeShader32;

    /// <summary>Compute shader that sorts the lights into tiles.</summary>
    [FieldOffset(0x4A8)]
    [Source("281100 loads \"GXLightOrganize\"; 285CA0 picks by ThreadSize and runs one group for each tile")]
    public nint OrganizeShader32;

    [FieldOffset(0x4B0)]
    [Source("281100 loads \"GXLightOrganize16\"")]
    public nint OrganizeShader16;

    [FieldOffset(0x4B8)]
    [Source("281100 loads \"GXLightOrganize8\"")]
    public nint OrganizeShader8;

    [FieldOffset(0x4C0)]
    [Source("281100 loads \"GXLightOrganizeSdw\"")]
    public nint ShadowedOrganizeShader32;

    [FieldOffset(0x4C8)]
    [Source("281100 loads \"GXLightOrganize16Sdw\"")]
    public nint ShadowedOrganizeShader16;

    [FieldOffset(0x4D0)]
    [Source("281100 loads \"GXLightOrganize8Sdw\"")]
    public nint ShadowedOrganizeShader8;

    [FieldOffset(0x4D8)]
    [Source("2805B0 makes it with 10h bytes; 285CA0 and 2860B0 use it for the compute shaders")]
    public nint ComputeConstantBuffer;

    /// <summary>Tiles of TileSize pixels in the largest scene.</summary>
    [FieldOffset(0x4E0)]
    [Source("281F10 makes the buffers again when the number of tiles changes")]
    public int TileCount;

    /// <summary>Pixels of the largest scene.</summary>
    [FieldOffset(0x4E4)]
    [Source("281F10 makes the buffers again when it changes")]
    public int PixelCount;

    [FieldOffset(0x4E8)]
    [Source("2874F0 makes the list below larger with it")]
    public nint SceneContextsAllocator;

    /// <summary>Scene contexts that are lit.</summary>
    [FieldOffset(0x4F0)]
    [Source("281E60 adds a scene context with its width and height; 142A70 takes it out; 10h bytes each")]
    public nint SceneContextsBegin;

    [FieldOffset(0x4F8)]
    [Source("end of the vector at +4F0; 281E60 adds there")]
    public nint SceneContextsEnd;

    [FieldOffset(0x500)]
    [Source("281E60 makes the list larger when SceneContextsEnd reaches it")]
    public nint SceneContextsCapacityEnd;

    /// <summary>Spacing of the depth slices that lights are sorted into.</summary>
    [FieldOffset(0x508)]
    [Source("286C60; label \"SliceScale\"; starts at 0.8; 1C1C00 hands it to the shaders")]
    public float SliceScale;

    [FieldOffset(0x50C)]
    [Source("286C60; label \"SliceBias\"; starts at -2.1; 1C1C00 hands it to the shaders next to SliceScale")]
    public float SliceBias;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x510)]
    public byte Unk_510;

    [FieldOffset(0x512)]
    [Source("283CE0 leaves out point lights when it is 0; starts at 1")]
    public bool PointLightsEnabled;

    [FieldOffset(0x513)]
    [Source("283CE0 leaves out spot lights when it is 0; starts at 1")]
    public bool SpotLightsEnabled;

    /// <summary>Width in pixels of a cell of the light grid.</summary>
    [FieldOffset(0x514)]
    [Source("272910 divides the picture width by it; starts at 128")]
    public int LightGridCellWidth;

    /// <summary>Height in pixels of a cell of the light grid.</summary>
    [FieldOffset(0x518)]
    [Source("272910 divides the picture height by it; starts at 128")]
    public int LightGridCellHeight;

    /// <summary>Width of a tile in pixels: 16 to 256.</summary>
    [FieldOffset(0x51C)]
    [Source("286C60; label \"DynamicLightTileSize\"; starts at 32")]
    public int TileSize;

    /// <summary>Threads across and down in the group that sorts the lights of one tile: 8, 16 or 32.</summary>
    [FieldOffset(0x520)]
    [Source("286C60; label \"DynamicLightThreadSize\"; starts at 16; 285CA0 runs one group for each tile")]
    public int ThreadSize;

    /// <summary>Pixels per thread group while lighting: 8, 16 or 32.</summary>
    [FieldOffset(0x524)]
    [Source("286C60; label \"ComputeLightThreadSize\"; starts at 16")]
    public int ComputeThreadSize;
}
