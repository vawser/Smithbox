using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem+D600 points to at 0x8. It has no vtable, so the game doesn't tell its name. Adds up the light of every light source.</summary>
[GameClass("GXSR::GXRenderingSystem+D600+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5CD)]
public unsafe struct GXLightingSystem
{
    /// <summary>Lights are first sorted into screen tiles.</summary>
    [FieldOffset(0x0)]
    [Source("debug menu 24CC230 edits it as \"OrganizeLight\"")]
    public bool OrganizesLights;

    /// <summary>How lights are found and drawn: 0 culled by the processor, 1 by a compute shader with shadows, 3 by a compute shader without shadows.</summary>
    [FieldOffset(0x1)]
    [Source("debug menu 24CC230 edits it as \"LightingTechnique\" with the values 0, 1 and 3; constructor 24C9870 sets 3; 24D63B0 tests it")]
    public byte LightingTechnique;

    [FieldOffset(0x8)]
    [Source("function 24CE040 loads \"GXLightAcc\" as a vertex shader and makes InputLayout from it")]
    public nint LightVertexShader;

    [FieldOffset(0x10)]
    [Source("function 24CE040 creates it through 24189D0")]
    public nint InputLayout;

    /// <summary>One shader for each number of lights drawn at once.</summary>
    [FieldOffset(0x18)]
    [Source("function 24CE040 loads \"GXLightAcc_DPointLight%d\" with the numbers from 1")]
    public fixed ulong PointLightShaders[12];

    /// <summary>One shader for each number of lights drawn at once.</summary>
    [FieldOffset(0x78)]
    [Source("function 24CE040 loads \"GXLightAcc_DPointLightShadowed%d\" with the numbers from 1")]
    public fixed ulong PointLightShadowedShaders[4];

    /// <summary>One shader for each number of lights drawn at once.</summary>
    [FieldOffset(0x98)]
    [Source("function 24CE040 loads \"GXLightAcc_DSpotLight%d\" with the numbers from 1")]
    public fixed ulong SpotLightShaders[4];

    /// <summary>One shader for each number of lights drawn at once.</summary>
    [FieldOffset(0xB8)]
    [Source("function 24CE040 loads \"GXLightAcc_DSpotLightShadowed%d\" with the numbers from 1")]
    public fixed ulong SpotLightShadowedShaders[4];

    [FieldOffset(0xD8)]
    [Source("function 24CE040 loads \"GXLightAcc_SpotLightMask1\"")]
    public nint SpotLightMaskShader;

    [FieldOffset(0xE0)]
    [Source("function 24CE040 loads \"GXLightAcc_SpotLightMaskShadowed1\"")]
    public nint SpotLightMaskShadowedShader;

    [FieldOffset(0xE8)]
    [Source("function 24CE040 loads \"GXLightAcc_DDirLight1\"")]
    public nint DirLightShader;

    [FieldOffset(0xF0)]
    [Source("function 24CE040 loads \"GXLightAcc_DDirLightShadowed1\"")]
    public nint DirLightShadowedShader;

    [FieldOffset(0xF8)]
    [Source("function 24CE040 loads \"GXLightAcc_DDirLightShadowed1_Cloud\"")]
    public nint DirLightCloudShadowShader;

    [FieldOffset(0x100)]
    [Source("function 24CE040 loads \"GXRend_TileBasedLighting\"")]
    public nint TileLightingShader;

    [FieldOffset(0x108)]
    [Source("function 24CE040 loads \"GXRend_TileBasedLightingSdw\"")]
    public nint TileLightingShadowedShader;

    [FieldOffset(0x110)]
    [Source("function 24CE040 loads \"GXRend_TileBasedLightingLIM\"")]
    public nint TileLightingLimitedShader;

    /// <summary>Lights are always worked out at half resolution.</summary>
    [FieldOffset(0x120)]
    [Source("debug menu 24CC230 edits it as \"Force Enable\" on the page HalfResolutionLighting")]
    public bool ForcesHalfResolution;

    /// <summary>Width and height of the pixel groups for half resolution lighting.</summary>
    [FieldOffset(0x124)]
    [Source("debug menu 24CC230 edits it as \"ComputeThreadGroupSize\" with 8x4 or 8x8")]
    public fixed int ComputeThreadGroupSize[2];

    [FieldOffset(0x12C)]
    [Source("debug menu 24CC230 edits it as \"DepthDiffExponent\", from 0.001 to 16")]
    public float DepthDiffExponent;

    /// <summary>Not named yet. Seen: set to the result of 24622F0; passed as rcx to 2462300; tested for 0.</summary>
    [FieldOffset(0x130)]
    public nint Unk_130;

    [FieldOffset(0x138)]
    [Source("function 24CE040 loads GXRend_2ScaledTileBasedLighting8x4, Sdw8x4, 8x8 and Sdw8x8 from the table 4D70260")]
    public fixed ulong HalfResolutionShaders[4];

    /// <summary>Only the two shaders without shadows are loaded; the second and fourth place stay empty.</summary>
    [FieldOffset(0x158)]
    [Source("function 24CE040 loads the names of HalfResolutionShaders again with LIM added, but only for the first and third")]
    public fixed ulong HalfResolutionLimitedShaders[4];

    /// <summary>Bring half resolution lighting back to full size; one for each WeightType.</summary>
    [FieldOffset(0x178)]
    [Source("function 24CE040 loads GXRend_PathThroughOrInterpolateDepth, Color, DepthColor and Linear from the table 4D70280")]
    public fixed ulong UpscaleShaders[4];

    [FieldOffset(0x198)]
    [Source("function 24CE040 loads the names of UpscaleShaders again with LIM added")]
    public fixed ulong UpscaleLimitedShaders[4];

    /// <summary>What decides how strongly half resolution pixels are blended.</summary>
    [FieldOffset(0x1B8)]
    [Source("debug menu 24CC230 edits it as \"WeightComputingType\": Depth, Color, Depth & Color, Linear")]
    public byte WeightType;

    /// <summary>Not named yet. Seen: passed as rcx to 247A9B0; address passed as rdx to 23A9660; tested for 0.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: passed as rcx to 247A9B0; address passed as rdx to 23A9660; tested for 0.</summary>
    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1D0)]
    [Source("function 24CD3A0 creates it through 23A9660; the _RenderLights functions such as 24C7980 set it")]
    public nint DepthStencilState;

    /// <summary>Not named yet. Seen: passed as rcx to 247A9B0; address passed as rdx to 23A9660; tested for 0.</summary>
    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x1E0)]
    [Source("function 24CD3A0 makes it with entries of 1A0h bytes; 24BFDC0 and 24D55A0 fill it for lighting")]
    public nint LightingConstantBuffer;

    [FieldOffset(0x1E8)]
    [Source("function 24CD3A0 makes it with entries of 20h bytes; 24D0730 writes four of the numbers of its two arguments into it")]
    public nint LightTransformBuffer;

    [FieldOffset(0x1F0)]
    [Source("function 24CD3A0 makes it with entries of 10h bytes; 24C7980, 24C7CF0 and 24C8060 fill it when they draw lights")]
    public nint LightDrawConstantBuffer;

    [FieldOffset(0x1F8)]
    [Source("function 24CD3A0 makes it with entries of 50h bytes; the _RenderShapeLights functions 24C83D0 and 24C8740 fill it for each light")]
    public nint ShapeLightBuffer;

    [FieldOffset(0x200)]
    [Source("function 24CD3A0 makes twelve with entries of D0h bytes; the _RenderShapeLights functions 24C83D0 and 24C8740 hand them to the shaders")]
    public fixed ulong ShapeConstantBuffers[12];

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 2462300; tested for 0.</summary>
    [FieldOffset(0x260)]
    public nint Unk_260;

    /// <summary>Stays empty: the game stores the corners of the sphere in SpotMeshVertexBuffer.</summary>
    [FieldOffset(0x2C0)]
    [Source("function 24C83D0 (_RenderShapeLights for point lights) passes the GXShapeMesh here to 24CCBA0, which sets its first pointer as the vertex buffer; 24CD3A0 fills the rest of this mesh but not this pointer")]
    public nint PointMeshVertexBuffer;

    [FieldOffset(0x2C8)]
    [Source("function 24CD3A0 makes it from the sphere of 24CBF20; 24CCBA0 sets it as the index buffer")]
    public nint PointMeshIndexBuffer;

    [FieldOffset(0x2D0)]
    [Source("function 24CD3A0 stores the number of corners of the sphere it made with 24CBF20")]
    public uint PointMeshVertexCount;

    [FieldOffset(0x2D4)]
    [Source("function 24CD3A0 stores it with the index buffer; 24CCBA0 draws that many")]
    public uint PointMeshIndexCount;

    /// <summary>Holds the corners of the sphere, although it belongs to the box.</summary>
    [FieldOffset(0x2D8)]
    [Source("function 24C8740 (_RenderShapeLights for spot lights) passes the GXShapeMesh here to 24CCBA0, which sets its first pointer as the vertex buffer; 24CD3A0 stores the buffer of the box here and then that of the sphere over it")]
    public nint SpotMeshVertexBuffer;

    [FieldOffset(0x2E0)]
    [Source("function 24CD3A0 makes it from 1Ch bytes of index data; 24CCBA0 sets it as the index buffer")]
    public nint SpotMeshIndexBuffer;

    [FieldOffset(0x2E8)]
    [Source("function 24CD3A0 stores 8 for the box it makes")]
    public uint SpotMeshVertexCount;

    [FieldOffset(0x2EC)]
    [Source("function 24CD3A0 stores 14 for the box it makes; 24CCBA0 draws that many")]
    public uint SpotMeshIndexCount;

    [FieldOffset(0x2F0)]
    [Source("function 24CE040 loads \"GXLightAccTransform\"")]
    public nint LightTransformShader;

    [FieldOffset(0x2F8)]
    [Source("function 24CE040 creates it from LightTransformShader through 24189D0")]
    public nint ShapeInputLayout;

    [FieldOffset(0x300)]
    public TGXStructuredBuffer_FramebufferFlatElement* TGXStructuredBuffer_FramebufferFlatElement;

    /// <summary>Not named yet. Seen: set to a new object of 30h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 24CB950.</summary>
    [FieldOffset(0x308)]
    public GXLightingSystem_308* Unk_308;

    /// <summary>Not named yet. Seen: set to a new object of 30h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 24CB7A0.</summary>
    [FieldOffset(0x310)]
    public GXLightingSystem_310* Unk_310;

    /// <summary>Not named yet. Seen: set to a new object of 30h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of GXSR::GXRenderingSystem+D600+8+318.</summary>
    [FieldOffset(0x318)]
    public GXLightingSystem_318* Unk_318;

    /// <summary>Diffuse light at half width.</summary>
    [FieldOffset(0x320)]
    [Source("debug menu 24CC230 shows it as \"1/2DiffuseTexture\"; 24D3C60 makes it")]
    public GXTexture2D* HalfDiffuseTexture;

    /// <summary>Specular light at half width.</summary>
    [FieldOffset(0x328)]
    [Source("debug menu 24CC230 shows it as \"1/2SpecularTexture\"; 24D3C60 makes it")]
    public GXTexture2D* HalfSpecularTexture;

    [FieldOffset(0x330)]
    [Source("function 24D3EE0 makes it with LightsPerTile entries for every tile")]
    public TGXStructuredBuffer_FramebufferFlatElement* TileLightBuffer;

    [FieldOffset(0x338)]
    [Source("function 24D3EE0 makes it with one LIGHT_INDICES_ST for every tile")]
    public TGXStructuredBuffer_LIGHT_INDICES_ST* LightIndexBuffer;

    [FieldOffset(0x340)]
    [Source("function 24D3EE0 makes it with one POINTLIGHT_SHADOW_ST")]
    public TGXStructuredBuffer_POINTLIGHT_SHADOW_ST* PointLightShadowBuffer;

    [FieldOffset(0x348)]
    [Source("function 24D3EE0 makes it with one SPOTLIGHT_SHADOW_ST for every tile")]
    public TGXStructuredBuffer_SPOTLIGHT_SHADOW_ST* SpotLightShadowBuffer;

    [FieldOffset(0x350)]
    [Source("function 24D3EE0 names the buffer \"ClusterGridBuffer\"")]
    public TGXStructuredBuffer_DEBUG_INFO* ClusterGridBuffer;

    [FieldOffset(0x358)]
    [Source("function 24D3EE0 names the buffer \"TileAttrBuffer\"")]
    public TGXStructuredBuffer_WORK_DATA* TileAttributeBuffer;

    [FieldOffset(0x360)]
    [Source("function 24D3EE0 names the buffer \"LightClassificationBuffer\"")]
    public TGXStructuredBuffer_LOOKUP_ST* LightClassificationBuffer;

    /// <summary>Compute shaders that sort the lights into tiles.</summary>
    [FieldOffset(0x398)]
    [Source("function 24CE040 loads 14 names from the table 4D701E0 (GXLightOrganize8 to GXLightOrganize8Sdw_point_v4_aabb_spot_v4), each first plain and then with _noopt added; the place is twice the number of the name, plus one for _noopt")]
    public fixed ulong OrganizeShaders[28];

    [FieldOffset(0x478)]
    [Source("function 24CE040 loads the names of OrganizeShaders again with _LIM added, in the same order")]
    public fixed ulong OrganizeLimitedShaders[28];

    /// <summary>The graphics card can run the light shaders that use wave operations.</summary>
    [FieldOffset(0x558)]
    [Source("debug menu 24CC230 edits it as \"Support WaveCount32\"; 24CD3A0 asks the D3D12 device for its options (feature 8) and sets it")]
    public bool SupportsWaveOps;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 2462300; tested for 0.</summary>
    [FieldOffset(0x570)]
    public nint Unk_570;

    [FieldOffset(0x578)]
    [Source("function 24D3EE0 stores the most tiles any scene needs and makes the buffers again when it changes")]
    public uint TileCount;

    [FieldOffset(0x57C)]
    [Source("function 24D3EE0 stores the most pixels any scene has and makes the buffers again when it changes")]
    public uint PixelCount;

    [FieldOffset(0x580)]
    [Source("function 24D3C60 stores half the widest scene and makes the half resolution textures again when it changes")]
    public uint HalfWidth;

    /// <summary>Height of the half resolution textures; only their width is halved.</summary>
    [FieldOffset(0x584)]
    [Source("function 24D3C60 stores the height of the tallest scene, not halved, and makes the half resolution textures again when it changes")]
    public uint HalfHeight;

    [FieldOffset(0x588)]
    [Source("24CDDD0 grows the list that starts here; constructor 24C9870 stores the allocator")]
    public nint ScenesAllocator;

    /// <summary>Scenes the buffers must be large enough for, 16 bytes each.</summary>
    [FieldOffset(0x590)]
    [Source("function 24CDDD0 adds a scene context with its width and height here; 24D3EE0 goes through them")]
    public nint ScenesBegin;

    [FieldOffset(0x598)]
    [Source("function 24CDDD0 writes the new scene here and moves it on")]
    public nint ScenesEnd;

    [FieldOffset(0x5A0)]
    [Source("function 24CDDD0 makes the list longer when ScenesEnd reaches it")]
    public nint ScenesCapacityEnd;

    /// <summary>Scale from distance to depth slice of the light grid.</summary>
    [FieldOffset(0x5A8)]
    [Source("debug menu 24CC230 edits it as \"SliceScale\"")]
    public float SliceScale;

    /// <summary>Added when a distance is turned into a depth slice of the light grid.</summary>
    [FieldOffset(0x5AC)]
    [Source("debug menu 24CC230 edits it as \"SliceBias\"")]
    public float SliceBias;

    /// <summary>Width in pixels of the tiles the processor sorts lights into.</summary>
    [FieldOffset(0x5B4)]
    [Source("constructor 24C9870 sets 128; 24BE250 divides the screen width by it, rounded up")]
    public uint OrganizeTileWidth;

    /// <summary>Height in pixels of the tiles the processor sorts lights into.</summary>
    [FieldOffset(0x5B8)]
    [Source("constructor 24C9870 sets 128; 24BE250 divides the screen height by it, rounded up")]
    public uint OrganizeTileHeight;

    /// <summary>Size in pixels of the tiles the compute shader sorts lights into.</summary>
    [FieldOffset(0x5BC)]
    [Source("debug menu 24CC230 edits it as \"DynamicLightTileSize\": 8, 16 or 32; 24D3EE0 divides the screen by it")]
    public uint DynamicLightTileSize;

    [FieldOffset(0x5C4)]
    [Source("debug menu 24CC230 edits it as \"ComputeLightThreadSize\"")]
    public uint ComputeLightThreadSize;

    /// <summary>Lights that fit in one tile.</summary>
    [FieldOffset(0x5C8)]
    [Source("debug menu 24CC230 edits it as \"LightCount Per Tile\"; 24D3EE0 makes TileLightBuffer that much larger")]
    public uint LightsPerTile;

    /// <summary>Shapes the lights are tested with when they are sorted into tiles.</summary>
    [FieldOffset(0x5CC)]
    [Source("debug menu 24CC230 edits it as \"LightCullingType\" with seven shapes for point and spot lights")]
    public byte LightCullingType;
}
