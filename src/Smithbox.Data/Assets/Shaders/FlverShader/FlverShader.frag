#version 450
#extension GL_GOOGLE_include_directive : require
#extension GL_EXT_nonuniform_qualifier : require
#extension GL_EXT_shader_explicit_arithmetic_types_int64 : enable

// Fragment stage of the flver shader.
//
// Macros (set by the variant list in FlverShader.json):
//   MATERIAL_BLEND       - the material has more than one texture layer
//   MATERIAL_BLEND_MASK  - layer weights come from a blend mask texture instead of the vertex colors
//   MATERIAL_UV3         - with MATERIAL_BLEND: a third UV set, a DES multi texture material's lightmap UV
//   MATERIAL_DEFORM      - the mesh has the TEXCOORD1-3 attributes, which can hold the layer weight
//   SELECTED             - used for selected objects: adds selection dithering and tinting
//   OUTLINE              - only draws the selection outline, for meshes with a deformer to outline
//   FOCUS                - used for maps that are out of focus: dithers and greys out the object
//   WIREFRAME            - the wireframe view: lines along the triangles' edges, from the barycentrics of the
//                          geometry stage (FlverShader.geom, Wireframe.glsl), over the surface or alone
//
// Lighting: one sun (LIGHTING.sun, see SceneLighting.glsl) plus up to MAX_SCENE_LIGHTS point, spot or
// directional lights from the scene's light list.
//
// Blending: a material can have up to MAX_LAYERS layers of albedo (and optionally normal, specular and
// shininess). Layer weights are "splat" weights:
//     layer k (k >= 1) = channel k-1 of the weight source, layer 0 = whatever is left over.
// With two layers this is exactly mix(layer0, layer1, channel0).
// Weight source:
//     MATERIAL_BLEND_MASK  -> blend mask texture, channels r, g, b
//     c_blendFromTexCoord  -> TEXCOORD1.x, for two layers
//     c_blendFromRecipe    -> worked out as the game's shader does, see ComputeRecipeWeights
//     otherwise            -> vertex color, channels a, r, g

// The game (constant 0) and its family
#include "../GameFamily.glsl"

#ifdef MATERIAL_BLEND
layout (constant_id = 1) const bool c_blendNormal = false;
layout (constant_id = 2) const bool c_blendSpecular = false;
layout (constant_id = 3) const bool c_blendShininess = false;
layout (constant_id = 4) const int c_layerCount = 2;
layout (constant_id = 5) const bool c_blendFromTexCoord = false;
layout (constant_id = 7) const bool c_blendFromRecipe = false;
#endif

layout (constant_id = 6) const bool c_transparent = false;

// The material's MaterialBlending: 0 opaque, 1 alpha, 2 add, 3 subtract
layout (constant_id = 11) const int c_blending = 0;
// Elden Ring and later: the specular slot holds the metallic map, see FlverResource.ProcessMaterialTexture
layout (constant_id = 12) const bool c_metallic = false;
// ER's ChrCustomize hair, beards, brows and lashes: the cut-out is the normal map's alpha, see MaterialSlotRecipe
layout (constant_id = 13) const bool c_alphaFromNormal = false;
// A ChrCustomize colouring (MaterialCustomize): 0 none, 1 hair (root darkness, white hairs), 2 skin (re-tinted)
layout (constant_id = 14) const int c_customize = 0;
// A DES or DS1 "Col" shader (MaterialDefinition.VertexColor): 0 no, 1 the diffuse times the vertex color, 2 also an
// alpha blended material's opacity times its alpha, 3 only the opacity times its alpha (DS3's single-layer GXFlver
// materials faded by vertex alpha, FlverMaterial.VertexAlphaOpacity)
layout (constant_id = 15) const int c_vertexColor = 0;
// How a Dark Souls Remastered material reads its specular map, as DS1R's FRPG_Phn shaders do by gFC_MaterialWorkflow
// (FlverResource.DsrSpecularLayout): 0 not one, 1 RGB the specular color and A the roughness, 2 R roughness, G metallic,
// B reflectance (× 0.2) and A occlusion, as data. c_dsrSpecularScale is their gFC_SpcMapMulCol, as one value
layout (constant_id = 16) const int c_dsrSpecular = 0;
layout (constant_id = 17) const float c_dsrSpecularScale = 1.0;
#define DSR_SPECULAR_COLOR 1
#define DSR_SPECULAR_PACKED 2
#define BLENDING_ALPHA 1
// MaterialBlending.Multiply: the scene is multiplied by the unlit albedo
#define BLENDING_MULTIPLY 4
layout (constant_id = 8) const bool c_detail = false;
layout (constant_id = 9) const bool c_magma = false;
layout (constant_id = 10) const int c_surface = 0;
layout (constant_id = 99) const bool c_picking = false;

// True when drawn into the HDR scene target, where the output is linear light, see SceneTarget.cs
layout (constant_id = 97) const bool c_linearOutput = false;

// True for the sun's shadow map, which takes depth alone: only the alpha test is done, see ShadowCascades.cs
layout (constant_id = 98) const bool c_shadowPass = false;

#define FEATURE_WIND 1u
#define FEATURE_VERTEX_ANIMATION 2u
#define FEATURE_SWAY 4u
#define FEATURE_BIRDS 8u
#define FEATURE_LAYER_BLENDING 16u
#define FEATURE_OVERLAYS 32u
#define FEATURE_MAGMA 64u
#define FEATURE_EMISSIVE 128u
#define FEATURE_UV_SCROLL 256u
#define FEATURE_UNLIT 512u
#define FEATURE_WATER 1024u
#define FEATURE_FUR 2048u

#define SURFACE_UNLIT 1
#define SURFACE_WATER 2
#define SURFACE_FUR 3
#define SURFACE_SNOW 4
#define SURFACE_REFLECT_WATER 5
#define SURFACE_LASER 6

#define MAX_LAYERS 4
#define MAX_SCENE_LIGHTS 16

// The share of pixels kept for a map that is out of focus
#define FOCUS_OPACITY 0.4

#define LIGHT_DIRECTIONAL 0
#define LIGHT_POINT 1
#define LIGHT_SPOT 2

layout(location = 0) in vec2 fsin_texcoord;
layout(location = 1) in vec3 fsin_worldpos;
layout(location = 2) in mat3 fsin_worldToTangent;
layout(location = 7) in vec4 fsin_color;
layout(location = 8, component = 0) flat in uint fsin_mat;
layout(location = 8, component = 1) flat in uint fsin_entityid;
#ifdef MATERIAL_BLEND
	layout(location = 0, component = 2) in vec2 fsin_texcoord2;
#endif
#ifdef MATERIAL_DEFORM
	layout(location = 10) in vec4 fsin_vertexBlend;
	// An AC6 energy effect's (LaserSurface): xyz TEXCOORD3, w the instance's scale
	layout(location = 11) in vec4 fsin_laser;
#endif
// 1: the instance receives no shadows, an MSB part's IsShadowDest
layout(location = 8, component = 2) flat in uint fsin_flags;
#ifdef MATERIAL_BLEND
	// DS3's lightmaps: the entry in lightmapdata plus 1 (0 for none), and the model's rotation into the world
	layout(location = 8, component = 3) flat in uint fsin_lightmap;
	layout(location = 12) flat in mat3 fsin_modelToWorld;
#endif
// The lighting set the instance is lit by, see g_lightingSet
layout(location = 15) flat in uvec4 fsin_lightingSet; // x: the lighting set, y: the fade, zw: the tint (InstanceData.glsl)
#ifdef MATERIAL_UV3
	// The third UV set, a DES multi texture material's lightmap UV (FlverResource.LookupDesLightmap)
	layout(location = 6) in vec2 fsin_texcoord3;
#endif
// The instance's origin in the world, where Bloodborne samples its light probe for the whole object
layout(location = 5) flat in vec3 fsin_instanceOrigin;

#define INSTANCE_NO_SHADOW 1u

layout(location = 0) out vec4 fsout_color;

// Beside the color in the HDR target, for the screen space effects, see SceneTarget.cs. Only opaque draws have them
// written; elsewhere the pipeline leaves them alone, or there is no attachment for them.
layout(location = 1) out vec4 fsout_surface;  // xy: normal, octahedral, z: roughness, w: specular
layout(location = 2) out vec4 fsout_indirect; // rgb: the indirect diffuse light in the color
layout(location = 3) out vec4 fsout_reflection; // rgb: the environment's reflection (indirect specular) in the color
layout(location = 4) out vec4 fsout_glow;       // rgb: the light the surface gives off itself, emissive and magma

#include "../SceneParams.glsl"
// LIGHTING reads the instance's own lighting set, g_lightingSet, set at the start of main
#define LIGHTING_SET_INDEX g_lightingSet
#include "../SceneLighting.glsl"

layout(set = 0, binding = 0) uniform SceneParamBuffer
{
    sceneParams sceneparam;
};

#ifdef WIREFRAME
#include "../Wireframe.glsl"

// Selected objects take the selection color for their lines, so the selection shows without its outline
vec3 WireframeLineColor()
{
#ifdef SELECTED
	return sceneparam.selectionColor.rgb;
#else
	return sceneparam.wireframeColor.rgb;
#endif
}
#endif

layout(set = 2, binding = 0) uniform texture2D globalTextures[];
layout(set = 3, binding = 0) uniform textureCube globalTexturesCube[];

// The irradiance volumes of AC6, ER and NR maps, sharing the cube textures' set
layout(set = 3, binding = 1) uniform texture3D globalTexturesVolume[];

// Texture indices into globalTextures, stored as 16 bit values packed two to a 32 bit word.
// Six rows of four values:
//   row 0: albedo, layers 0-3          row 3: shininess, layers 0-3
//   row 1: normal, layers 0-3          row 4: x blend mask, y emissive, z lightmap, w lightmap 2
//   row 2: specular, layers 0-3        row 5: the UV set (0 or 1) used by layer 0-3
struct materialData
{
	uvec4 words0;
	uvec4 words1;
	uvec4 words2;
};

layout(set = 4, binding = 0, std140) buffer materials
{
    readonly materialData matdata[];
};

// An irradiance volume, laid out as IrradianceVolumeData. The table is an allocation of the material buffer,
// starting at entry sceneparam.irradianceVolumeStart.
struct irradianceVolumeData
{
	vec4 boundsMin;         // xyz: world bounds of the box, tested first
	vec4 boundsMax;
	mat4 worldToLocal;      // world to the volume's box, -1 to 1 on each axis
	vec4 extentsFade;       // xyz: half the box size in metres, w: 1 / fade distance
	vec4 voxelCountsScale;  // xyz: voxel counts, w: diffuse scale
	uvec4 bake0;            // X, Y, Z, W in globalTexturesVolume
	uvec4 bake1;            // the same for the bake blended towards
	vec4 shLuminance0;      // the IVINFO of each bake, its average light
	vec4 shLuminance1;
	vec4 info;              // x: volume ID, y: bake, z: bake blended towards, w: how far towards it
	vec4 params;            // x: reflection scale
	vec4 reserved0;
	vec4 reserved1;
};

// A lightmap of a part (DS3's DOL textures), laid out as LightmapData. Entry 0 holds the GPARAM's Dominant Light
// Map values: uvScaleOffset.x the sharpness offset, hdrScale.rgb the color scale. See LightmapTable.
struct lightmapData
{
	uvec4 textures;      // x: DOL 1 (color, sun shadow in alpha), y: DOL 2 (direction, sharpness in alpha)
	vec4 uvScaleOffset;  // the second UV set's scale (xy) and offset (zw) into the texture
	vec4 hdrScale;       // rgb: DOL 1's HDR scale
};

layout(set = 4, binding = 0, std140) buffer lightmaps
{
    readonly lightmapData lightmapdata[];
};

layout(set = 4, binding = 0, std140) buffer irradianceVolumes
{
    readonly irradianceVolumeData volumedata[];
};

// A light of the map, with its own highlights and spot cone
#include "../MapLight.glsl"

// The map's lights near the camera, in the same buffer, see SceneLightTable
layout(set = 4, binding = 0, std140) buffer mapLights
{
    readonly mapLight maplightdata[];
};

// The light cluster grid, in the same buffer: the lights and volumes that may reach each cluster of the view, see
// LightClusterPass
#include "../LightClusters.glsl"

layout(set = 4, binding = 0, std140) buffer lightClusters
{
    readonly uvec4 clusterdata[];
};

// The first row of the cluster a point lies in, in clusterdata, or LIGHT_CLUSTER_NONE when the grid isn't built
// this frame or the point is outside the view: then the whole tables are looped over
uint LightClusterRow(vec3 P)
{
	if (sceneparam.lightClusters.y == 0u)
		return LIGHT_CLUSTER_NONE;

	uint cluster = LightClusterAt(sceneparam.projection, sceneparam.view, sceneparam.lightClusterDepth, P);
	return cluster == LIGHT_CLUSTER_NONE ? LIGHT_CLUSTER_NONE : sceneparam.lightClusters.x + cluster * LIGHT_CLUSTER_STRIDE;
}

// The entry after a material in the same buffer
struct shadingData
{
	vec4 diffuseAlpha; // xyz: multiplies the albedo, w: alpha below which a pixel is discarded
	vec4 tiling;       // xy: albedo of layer 0, zw: normal of layer 0
	vec4 tiling2;      // xy: albedo of layer 1, zw: normal of layer 1
};

layout(set = 4, binding = 0, std140) buffer materialShading
{
    readonly shadingData shadingdata[];
};

// Three entries after a material, in the deform entry's place, for ChrCustomize colourings (c_customize)
struct customizeData
{
	vec4 color;      // rgb: the colour, w: hair's root darkness
	vec4 params;     // hair: x white density, y root mask channel (1 y, 2 z), z 1 if the root is masked;
	                 // skin: x stubble amount, yz stubble tiling
	vec2 maskTiling;
	uint maskTex;    // 0 until it loads, read as white
	uint pad;        // skin: the stubble texture, 0 for none
};

layout(set = 4, binding = 0, std140) buffer materialCustomize
{
    readonly customizeData customizedata[];
};

// Four entries after a material, after customizeData (MaterialCustomizeExtra)
struct customizeExtraData
{
	vec4 a; // eye: rgb the cataract colour, w the iris scale
	vec4 b; // hair: x the shininess (gloss scale), below 0 for none
	vec4 c;
};

layout(set = 4, binding = 0, std140) buffer materialCustomizeExtra
{
    readonly customizeExtraData customizeextradata[];
};

// Entries 3 to 17 after a material, in the customize entries' place: an AC6 paint material (c_customize 10,
// MaterialPaint), read as 45 vec4s by PaintVec and PaintBits
struct paintEntryData
{
	vec4 v[3];
};

struct paintEntryBits
{
	uvec4 v[3];
};

layout(set = 4, binding = 0, std140) buffer materialPaint
{
    readonly paintEntryData paintdata[];
};

layout(set = 4, binding = 0, std140) buffer materialPaintBits
{
    readonly paintEntryBits paintbits[];
};

// Seven entries after a material: the makeup's masks and layout (MaterialMakeup). Its six layers (rgb colour, w amount)
// are entries five and six, read as customizeExtraData
struct makeupInfoData
{
	uvec4 info;    // x, y: the two masks' textures (0 until loaded); z: 5 bits a layer (mask, channel, kind); w: layers
	vec4 tiling;   // xy: the first mask's tiling, zw: the second's
	uvec4 decal;   // x: the decal's texture (set at run time, 0 for none), y: its mask's; z, w: the burn scar's albedo, normal
};

layout(set = 4, binding = 0, std140) buffer materialMakeupInfo
{
    readonly makeupInfoData makeupinfodata[];
};

// Eight entries after a material, for materials with an overlay
struct detailData
{
	vec4 tiling;        // xy: albedo, zw: normal
	vec4 colorStrength; // rgb: multiplies the albedo, w: strength of the normal
	uvec4 textures;     // x: albedo, y: normal, 0 if there is none
};

layout(set = 4, binding = 0, std140) buffer materialDetail
{
    readonly detailData detaildata[];
};

// Fifteen to eighteen entries after a material, for a detail stack (C[DetailBlend]): the details lerped over the
// first, by sat(pow(weight.x * map[weight.w & 3] + weight.y, weight.z)). The number of them is in detailData.textures.z
// from bit 8, see MaterialDetailStackEntry. weight.w adds 4 for a layer that takes one minus its weight, and 8 for one
// lerped over the finished albedo, and 16 for one weighed by its own albedo's alpha. Entry nineteen is what back faces
// are drawn with, if its textures aren't 0
struct detailStackData
{
	vec4 color;   // rgb: multiplies the albedo
	vec4 weight;  // x: scale, y: bias, z: power, w: channel of the weight map
	vec2 tiling;  // the albedo's and normal's
	uint textures;  // albedo in the low 16 bits, normal in the high, 0 for none
	uint weightTex; // the weight map, sampled as the base normal is
};

layout(set = 4, binding = 0, std140) buffer materialDetailStack
{
    readonly detailStackData detailstackdata[];
};

#define DETAIL_ALBEDO_MODE_MASK 0xFFu
#define DETAIL_STACK_SHIFT 8u
#define DETAIL_HAS_STACK 2048u

// Nine and ten entries after a material, for materials with a glow
struct magmaFlowData
{
	vec4 flow0;   // xy: UV movement of the first sample each second, zw: its UV scale
	vec4 flow1;   // xy: UV movement of the second sample each second, zw: its UV scale
	vec4 tiling;  // xy: tiling, z: strength, w: power
};

struct magmaColorData
{
	vec4 distort; // xy: how far the red bends the third sample
	vec4 color;   // rgb: color, w: the most it can give off
	uvec4 info;   // x: texture index, y: which sample has the red
};

layout(set = 4, binding = 0, std140) buffer materialMagmaFlow
{
    readonly magmaFlowData magmaflowdata[];
};

layout(set = 4, binding = 0, std140) buffer materialMagmaColor
{
    readonly magmaColorData magmacolordata[];
};

// Eleven and twelve entries after a material, for water
struct waterDetailData
{
	vec4 tiling; // xy: tiling of the second normal, zw: UV movement each second
	vec4 bend;   // xy: how far the first normal's blue bends its UVs, z: its strength, w: gloss
	vec4 tint;   // rgb: multiplies the scattered light, w: 1 if the color comes from the volume
};

struct waterVolumeData
{
	vec4 scatter;    // rgb: scattering, w: what depth is multiplied by to fade in at the shore
	vec4 absorption; // rgb: absorption
	vec4 unused;
};

layout(set = 4, binding = 0, std140) buffer materialWaterDetail
{
    readonly waterDetailData waterdetaildata[];
};

layout(set = 4, binding = 0, std140) buffer materialWaterVolume
{
    readonly waterVolumeData watervolumedata[];
};

// The snow of a material (MaterialSnow), in water's first entry: a material is never both
struct snowData
{
	vec4 color;   // rgb: the snow's color, linear, w: its roughness
	vec4 surface; // x: how much of a metal it is, y: its F0, z: the vertex alpha the cover starts at, w: what multiplies the alpha above it
	vec4 detail;  // xy: tiling of the finer normal (the second normal), z: its strength
};

layout(set = 4, binding = 0, std140) buffer materialSnow
{
    readonly snowData snowdata[];
};

// DS1R's water (MaterialReflectWater), in water's first entry the same way
struct reflectWaterData
{
	vec4 color;        // rgb: g_WaterColor, linear, w: its alpha
	vec4 fresnel;      // x: g_FresnelPow, y: g_FresnelBias, z: g_FresnelScale, w: g_SpecularPower
	vec4 fresnelColor; // rgb: g_FresnelColor, linear, w: g_WaterWaveHeight
};

layout(set = 4, binding = 0, std140) buffer materialReflectWater
{
    readonly reflectWaterData reflectwaterdata[];
};

// The entry after either: the height the snow's cover is found from, or the water's waves (MaterialLayeredHeight).
// The movements are two halves each (packHalf2x16)
struct layeredHeightData
{
	vec4 tiling; // xyz: tiling of the three samples, w: the first's movement each second
	vec4 blend;  // xyz: weights of the three samples, w: the second's movement
	vec4 extra;  // x: the third's movement, yzw: the surface's own (water: y g_WaterFadeBegin)
};

layout(set = 4, binding = 0, std140) buffer materialLayeredHeight
{
    readonly layeredHeightData layeredheightdata[];
};

// The entry after that
struct effectsData
{
	vec4 emissiveColor;  // xyz: multiplies the emissive texture, w: how far the dither moves the alpha of fur
	vec4 emissiveTiling; // xy: tiling, zw: UV movement each second
	vec4 scroll;         // xy: UV movement of layer 0's albedo each second, zw: of its normal
};

layout(set = 4, binding = 0, std140) buffer materialEffects
{
    readonly effectsData effectsdata[];
};

#ifdef MATERIAL_BLEND
// The entries after the deform entry, for materials with a blend recipe
struct layerTilingData
{
	vec4 tiling3;    // xy: albedo of layer 2, zw: normal of layer 2
	vec4 tiling4;    // xy: albedo of layer 3, zw: normal of layer 3
	vec4 maskTiling; // xy: blend mask, zw: detail mask
};

struct blendData
{
	vec4 sharpness; // xyz: layers 1 to 3, w: bias of the detail mask
	vec4 detail;    // xyz: layers 1 to 3, w: scale of the weights
	uvec4 sources;  // xyz: layers 1 to 3 as below, w: texture index of the detail mask
};

struct layerTintData
{
	vec4 tint[3];   // rgb: layers 1 to 3, and the three w are layer 0
};

struct layerScrollData
{
	vec4 scroll[3]; // layers 1 to 3, xy: albedo, zw: normal
};

layout(set = 4, binding = 0, std140) buffer materialLayerTiling
{
    readonly layerTilingData layertilingdata[];
};

layout(set = 4, binding = 0, std140) buffer materialBlend
{
    readonly blendData blenddata[];
};

layout(set = 4, binding = 0, std140) buffer materialLayerTint
{
    readonly layerTintData layertintdata[];
};

layout(set = 4, binding = 0, std140) buffer materialLayerScroll
{
    readonly layerScrollData layerscrolldata[];
};

// A source is a channel: 0-2 the blend mask, 3-5 TEXCOORD1, 6 the vertex color, 7 the x of the second vertex
// attribute. On top of that are these flags, and an extended layer's detail mask texture from bit 16
#define SOURCE_CHANNEL_MASK 7u
#define SOURCE_INVERT 8u
#define SOURCE_SOFT 16u
#define SOURCE_EXTENDED 32u
#define SOURCE_DETAIL_SECOND_UV 64u
// The [MbN_ColorAdjust] form (MaterialResolvedBlend): a vertex value added (its channel from bit 8), the vertex
// color's alpha over it, the lerp to the hard weight, and on the first source, that the form's entries are there
#define SOURCE_ADD 128u
#define SOURCE_ADD_SHIFT 8u
#define SOURCE_SCALE_ALPHA 2048u
#define SOURCE_MIXED 4096u
#define SOURCE_SCALED 8192u
#define SOURCE_BIAS 32768u
// Snow: the value is the facing one, its vertex value's channel from bit 17 (the extended form's bits otherwise)
#define SOURCE_FACING 65536u
#define SOURCE_FACING_SHIFT 17u
#define SOURCE_ADJUSTED 16384u

// The extended form (AC6's [MS] blends), the two entries after water for layers 1 to 3: what multiplies each
// channel of the layer's own detail mask, and x the detail bias, y what multiplies a soft weight, zw the mask's tiling
struct layerDetailData
{
	vec4 channels[3];
};

struct layerDetailExtraData
{
	vec4 layer[3];
};

layout(set = 4, binding = 0, std140) buffer materialLayerDetail
{
    readonly layerDetailData layerdetaildata[];
};

layout(set = 4, binding = 0, std140) buffer materialLayerDetailExtra
{
    readonly layerDetailExtraData layerdetailextradata[];
};
#endif

layout(set = 5, binding = 0) uniform sampler linearSampler;
layout(set = 5, binding = 1) uniform sampler anisoLinearSampler;
layout(set = 5, binding = 2) uniform sampler pointClampSampler; // nearest, clamped: gathers from the D32 shadow map

float Epsilon = 0.00001;

float LdotNPower = 0.1;

struct updatePickingBuffer
{
	uint depth;
	uint pad;
	uint64_t identifier;
};

layout(set = 6, binding = 0, std140) buffer pickingBuffer
{
	volatile updatePickingBuffer pb;
};

void UpdatePickingBuffer(ivec2 pos, uint64_t identity, float z)
{
	if (sceneparam.curserPosition.x != pos.x || sceneparam.curserPosition.y != pos.y)
	{
		return;
	}

	uint d = floatBitsToUint(z);
	if (d <= pb.depth)
	{
		return;
	}
	pb.depth = d;
	pb.identifier = fsin_entityid;
}

// ---------------------------------------------------------------------------------------------
// Texture sampling
// ---------------------------------------------------------------------------------------------

// State shared by the sampling helpers, set once at the start of main
uint g_mat;
bool g_modelLit = false; // lit by the model set of the map's GPARAM, see ModelLit
uint g_lightingSet = 0u;  // the lighting set LIGHTING reads: the instance's under map lighting, else the view's own (0)
bool g_envLit = false;    // a Demon's Souls map material lit by env cubemaps in place of the sun, see EnvLit
float g_sunShadow = 1.0;  // how much of the sun reaches here, for the env light's shadows
vec2 g_uv[2];
vec3 g_indirectDiffuse = vec3(0.0); // the diffuse part of IndirectLight, before the scene multipliers
vec3 g_indirectSpecular = vec3(0.0); // and its specular part
float g_probeSunMask = 1.0; // the share of the sun DS3 and Bloodborne's light probes let through here
// For the lighting debug view: where the light from around came from (0 the hemisphere or environment map, 1 the
// volumes or light probes, 2 a lightmap, 3 a lightmapped material without its lightmap), and that light
uint g_lightSource = 0u;
vec3 g_ambientRaw = vec3(0.0);
vec2 g_dx[2];
vec2 g_dy[2];
float g_weight[MAX_LAYERS];

#define ROW_ALBEDO 0
#define ROW_NORMAL 1
#define ROW_SPECULAR 2
#define ROW_SHININESS 3
#define ROW_EXTRA 4
#define ROW_UVSET 5

// In the second layer's UV set value: the blend mask's tiling is in the blend entries (Material.MaskTilingFlag)
#define MATERIAL_MASK_TILING 0x100u
// And with it: a GXFlver mask blend, weighed by the vertex alpha the mask pushes (Material.MaskBlendFlag)
#define MATERIAL_MASK_BLEND 0x200u
// In the second layer's UV set value: a double face material, front faces layer 1, back faces layer 2 (Material.DoubleFaceFlag)
#define MATERIAL_DOUBLE_FACE 0x400u
// In the third layer's UV set value: an opacity blend, its alpha times two opacity masks and the fade (Material.OpacityFlag)
#define MATERIAL_OPACITY 0x100u
// And there: an unlit fog card, whose albedo slot is a density mask: its red is the alpha (Material.MaskAlphaFlag)
#define MATERIAL_MASK_ALPHA 0x200u

// One of the 16 bit values of the current material
uint MaterialValue(int row, int index)
{
	uint word = uint(row * 2 + (index >> 1));
	uint packed;
	if (word < 4u)
	{
		packed = matdata[g_mat].words0[word];
	}
	else if (word < 8u)
	{
		packed = matdata[g_mat].words1[word - 4u];
	}
	else
	{
		packed = matdata[g_mat].words2[word - 8u];
	}

	return (packed >> uint((index & 1) * 16)) & 0xFFFFu;
}

// What is switched on in the viewport, see MaterialFeatures
bool HasFeature(uint feature)
{
	return (sceneparam.materialFeatures & feature) != 0u;
}

// TextureIndex, CubeTextureIndex, VolumeTextureIndex
#include "../TexturePools.glsl"

// Samples with explicit derivatives, so a layer can be skipped without making derivatives undefined
vec4 SampleAt(uint tex, int uvSet, vec2 tiling, vec2 scroll)
{
	// Worked out before the sampler is made: a ternary among the arguments puts the sampled image and its use in
	// different blocks, which is invalid SPIR-V (VUID 08737), and some drivers compile it wrongly
	vec2 uv = (g_uv[uvSet] + (HasFeature(FEATURE_UV_SCROLL) ? scroll * sceneparam.materialTime : vec2(0.0))) * tiling;
	return textureGrad(
		sampler2D(globalTextures[nonuniformEXT(TextureIndex(tex))], anisoLinearSampler),
		uv, g_dx[uvSet] * tiling, g_dy[uvSet] * tiling);
}

// One makeup layer of a material: rgb its colour, w its amount
vec4 MakeupLayer(uint i)
{
	customizeExtraData entry = customizeextradata[g_mat + 5u + i / 3u];
	uint k = i % 3u;
	return k == 0u ? entry.a : k == 1u ? entry.b : entry.c;
}

// The eye's iris parallax (ER's [Eye]): the iris sits below the cornea by its height map (0.8·r + 0.05·a of the
// second texture), so the UVs move back along the view, 32 steps through the depth, to where the height rises above
// the ray, refined between the last two steps. The offset at full depth is depth · (V·B, V·T) / (V·N), u along the
// bitangent as the game has it. The derivatives stay those of the surface, as the game's
void ApplyIrisParallax(vec3 viewVec)
{
	customizeData cz = customizedata[g_mat + 3u];
	vec4 b = customizeextradata[g_mat + 4u].b;
	float depth = b.y;

	if (cz.pad == 0u || depth <= 0.0)
	{
		return;
	}

	vec3 T = normalize(fsin_worldToTangent[0]);
	vec3 B = normalize(fsin_worldToTangent[1]);
	vec3 N = normalize(fsin_worldToTangent[2]);
	float vn = max(dot(viewVec, N), 0.05);
	vec2 offset = depth * vec2(dot(viewVec, B), dot(viewVec, T)) / vn;
	vec2 tiling = b.zw;

	float layer = 1.0;
	float height = 1.0;
	float previousLayer = 1.0;
	float previousHeight = 1.0;
	vec2 uv = g_uv[0];

	for (int i = 1; i <= 32; i++)
	{
		previousLayer = layer;
		previousHeight = height;
		layer = 1.0 - float(i) / 32.0;
		uv = g_uv[0] - offset * (float(i) / 32.0);
		vec4 h = textureGrad(sampler2D(globalTextures[nonuniformEXT(TextureIndex(cz.pad))], anisoLinearSampler),
			clamp(uv, 0.0, 1.0) * tiling, g_dx[0] * tiling, g_dy[0] * tiling);
		height = 0.8 * h.r + 0.05 * h.a;
		if (height > layer)
		{
			break;
		}
	}

	// Where the ray met the height, between the last two steps
	float before = previousHeight - previousLayer;
	float after = height - layer;
	float t = abs(after - before) > 1e-5 ? clamp(before / (before - after), 0.0, 1.0) : 1.0;
	float travelled = (1.0 - previousLayer) + t * (previousLayer - layer);
	vec2 parallaxUv = clamp(g_uv[0] - offset * travelled, 0.0, 1.0);

	g_uv[0] = parallaxUv;
	g_uv[1] = parallaxUv;
}

// A skin's scars (c_customize 2): the burn's normal mixed in by its shape times its amount, and the decal's added where
// it is. Both are on the second UV set, whose tangent frame no vertex carries (the game's TANGENT_2), so it is made
// from the screen derivatives of the position and that UV set (a cotangent frame). The decal's normal is turned back
// from its rotated, mirrored space into the UV set's
vec3 SkinRelief(vec3 N)
{
	makeupInfoData mk = makeupinfodata[g_mat + 7u];
	customizeExtraData place = customizeextradata[g_mat + 4u];
	bool hasDecal = mk.decal.x != 0u;
	bool hasBurn = mk.decal.z != 0u && mk.decal.w != 0u;

	if (!hasDecal && !hasBurn)
	{
		return N;
	}

	vec3 dp1 = dFdx(fsin_worldpos);
	vec3 dp2 = dFdy(fsin_worldpos);
	vec3 dp2perp = cross(dp2, N);
	vec3 dp1perp = cross(N, dp1);
	vec3 T = dp2perp * g_dx[1].x + dp1perp * g_dy[1].x;
	vec3 B = dp2perp * g_dx[1].y + dp1perp * g_dy[1].y;
	float lengthSq = max(dot(T, T), dot(B, B));

	if (lengthSq <= 1e-20)
	{
		return N;
	}

	float inverseLength = inversesqrt(lengthSq);
	T *= inverseLength;
	B *= inverseLength;

	if (hasBurn)
	{
		vec4 burn = SampleAt(mk.decal.w, 1, place.c.zw, vec2(0.0));
		vec2 xy = burn.xy * 2.0 - 1.0;
		vec3 burnNormal = normalize(xy.x * T + xy.y * B + sqrt(max(1.0 - dot(xy, xy), 0.0)) * N);
		N = normalize(mix(N, burnNormal, clamp(burn.a * place.b.y, 0.0, 1.0)));
	}

	if (hasDecal)
	{
		// The decal's placement, as for its albedo (ApplyCustomize)
		float scale = place.a.w;
		float mirror = place.b.w;
		float s = sin(place.b.z);
		float c = cos(place.b.z);
		mat2 rotate = mat2(c, s, -s, c);
		vec2 p = vec2(mirror * scale * (g_uv[1].x - 0.5 + place.b.x), scale * (g_uv[1].y - 0.5 + place.b.y));
		vec2 decalUv = clamp(rotate * p + 0.5, 0.0, 1.0) * place.c.zw;
		vec2 dx = rotate * (vec2(mirror * scale, scale) * g_dx[1]) * place.c.zw;
		vec2 dy = rotate * (vec2(mirror * scale, scale) * g_dy[1]) * place.c.zw;
		vec4 decal = textureGrad(sampler2D(globalTextures[nonuniformEXT(TextureIndex(mk.decal.x))], anisoLinearSampler),
			decalUv, dx, dy);

		vec2 xy = transpose(rotate) * (decal.xy * 2.0 - 1.0);
		xy.x *= mirror;
		float decalMask = mk.decal.y != 0u ? SampleAt(mk.decal.y, 0, place.c.xy, vec2(0.0)).x : 1.0;
		N = normalize(N + clamp(decalMask * decal.a, 0.0, 1.0) * (xy.x * T + xy.y * B));
	}

	return N;
}

// Body hair's density (c_customize 5), for its cut-out after the albedo
float g_customizeDensity = 1.0;

// The customize mask as sampled for the albedo, for the hair's gloss later
vec4 g_customizeMask = vec4(1.0);

// ---------------------------------------------------------------------------------------------
// AC6 paint materials (c_customize 10): the ColorMaterial shaders, see MaterialPaint and
// Claude/Documentation/Materials and Textures.md (Material fidelity). PaintSurface works out the albedo, and the normal, gloss and metallic
// for later, in one go
// ---------------------------------------------------------------------------------------------

#define CUSTOMIZE_PAINT 10

vec3 g_paintNormal = vec3(0.0, 0.0, 1.0); // tangent space, before the family's axes
float g_paintGloss = 0.0;
float g_paintMetallic = 0.0;

vec4 PaintVec(uint i)
{
	return paintdata[g_mat + 3u + i / 3u].v[i % 3u];
}

uvec4 PaintBits(uint i)
{
	return paintbits[g_mat + 3u + i / 3u].v[i % 3u];
}

// The game's pow, exp2(log2(x) * p): 0 for x <= 0, where its NaN goes through min and max as 0
float PaintPow(float x, float p)
{
	return x > 0.0 ? exp2(log2(x) * p) : 0.0;
}

// A texture of the paint, the low (albedo) or high (normal) half of a texture word, or a stand-in until it loads
vec4 PaintSample(uint packedTex, bool high, vec4 tiling, vec4 standIn)
{
	uint tex = high ? packedTex >> 16u : packedTex & 0xFFFFu;
	return tex != 0u ? SampleAt(tex, 0, high ? tiling.zw : tiling.xy, vec2(0.0)) : standIn;
}

// A layer's weight (MaterialPaintWeight): kind in bits 0-7, shape 8-15, post 16-23. w: factor, exponent, scale, power.
// n is the own normal, a the own albedo's alpha, u the wear curve, g the mask's green
float PaintWeight(uint bits, vec4 w, vec4 n, float a, float u, float g)
{
	uint kind = bits & 0xFFu;
	if (kind == 0u)
	{
		return 0.0;
	}

	float x;
	if (kind == 1u)      x = 1.0 - w.x * u * n.b;
	else if (kind == 2u) x = 1.0 - w.x * u * u * n.b;
	else if (kind == 3u) x = 1.0 - w.x * n.b * PaintPow(1.0 - a, w.y);
	else if (kind == 4u) x = w.x * a;
	else if (kind == 5u) x = w.x * n.b;
	else if (kind == 6u) x = w.x * (1.0 - n.b);
	else                 x = w.x * n.a;

	float v = ((bits >> 8u) & 0xFFu) == 0u ? PaintPow(w.z * x, w.w) : PaintPow(x, w.w) * w.z;
	v = clamp(v, 0.0, 1.0);

	uint post = (bits >> 16u) & 0xFFu;
	if (post == 1u)      v = mix(n.a, v, g);
	else if (post == 2u) v *= g;
	else if (post == 3u) v = 1.0 - v;
	return v;
}

vec4 SampleLayer(int row, int layer);
vec3 StoredFromSrgb(vec3 c);

// The game's G-buffer shader, from the own albedo (diffuseColor, layer 0) and the own normal (normal layer 0)
void PaintSurface(inout vec4 diffuseColor)
{
	vec4 own = diffuseColor;
	vec4 ownNormal = SampleLayer(ROW_NORMAL, 0);
	uvec4 tex0 = PaintBits(0u);
	uvec4 tex1 = PaintBits(1u);
	vec4 values = PaintVec(2u);
	vec4 maskTiling = PaintVec(3u);

	// The mask: red picks the paint slot (and the base layer, counted the other way), green how much paint there is.
	// No paint until it loads
	vec4 mask = PaintSample(tex0.x, false, maskTiling, vec4(0.0));

	// Its codes are linear; a legacy DXT1 mask is read as sRGB (MaterialPaint.FlagMaskSrgb), which is undone
	if ((tex1.z & 2u) != 0u)
	{
		mask.rgb = StoredFromSrgb(mask.rgb);
	}

	float slot = (mask.r - 0.025) * 8.0;
	uint i = uint(clamp(roundEven(slot), 0.0, 5.0));
	uint k = uint(clamp(roundEven(5.0 - slot), 0.0, 4.0));

	vec4 unpainted = PaintVec(9u);
	float u = 1.0 - unpainted.w * PaintPow(ownNormal.a, PaintVec(10u).x);

	vec4 slotPaint = PaintVec(27u + i);
	vec3 paint = slotPaint.rgb;
	if ((tex1.z & 1u) != 0u && (tex0.x >> 16u) != 0u)
	{
		float camo = PaintSample(tex0.x, true, maskTiling, vec4(0.0)).r;
		if ((tex1.z & 4u) != 0u)
		{
			camo = StoredFromSrgb(vec3(camo)).r;
		}
		uint j = uint(clamp(roundEven((camo - 0.025) * 8.0), 0.0, 5.0));
		paint += values.w * slotPaint.w * (PaintVec(33u + j).rgb - paint);
	}

	vec4 baseTiling = PaintVec(4u);
	vec4 base = PaintSample(tex0.y, false, baseTiling, vec4(1.0));
	vec4 baseNormal = PaintSample(tex0.y, true, baseTiling, vec4(0.5, 0.5, 0.0, 1.0));

	vec4 metal0 = PaintVec(11u);
	vec4 metal1 = PaintVec(12u);
	vec4 gloss1 = PaintVec(13u);
	float baseMetallic[5] = float[5](metal0.x, metal0.y, metal0.z, metal0.w, metal1.x);
	float baseGloss[5] = float[5](metal1.y, metal1.z, metal1.w, gloss1.x, gloss1.y);

	vec3 color = mix(unpainted.rgb, paint, mask.g) * base.rgb;
	float metallic = baseMetallic[k];
	float gloss = baseNormal.b + baseGloss[k];
	vec2 normal = baseNormal.rg;

	uvec4 kinds = PaintBits(25u);
	vec4 layerGloss = PaintVec(19u);
	uint layerTex[4] = uint[4](tex0.z, tex0.w, tex1.x, tex1.y);

	// Wear, dirt, damage and the top layer, each lerped over what is below by its weight
	for (uint l = 0u; l < 4u; l++)
	{
		float w = PaintWeight(kinds[l], PaintVec(21u + l), ownNormal, own.a, u, mask.g);
		if (w > 0.0)
		{
			vec4 tiling = PaintVec(5u + l);
			vec4 layerColor = PaintVec(15u + l);
			vec4 albedo = PaintSample(layerTex[l], false, tiling, vec4(1.0));
			vec4 layerNormal = PaintSample(layerTex[l], true, tiling, vec4(0.5, 0.5, 0.0, 1.0));
			color = mix(color, layerColor.rgb * albedo.rgb, w);
			metallic = mix(metallic, layerColor.w, w);
			gloss = mix(gloss, layerGloss[l] + layerNormal.b, w);
			normal = mix(normal, layerNormal.rg, w);
		}

		// After the second layer (the dirt), the gloss takes from the own normal's blue
		if (l == 1u)
		{
			gloss = mix(gloss, 2.0 * ownNormal.b * gloss, values.z);
		}
	}

	vec3 glow = PaintVec(39u + i).rgb;
	diffuseColor = vec4(clamp(glow * mask.g + values.x * own.rgb * color, 0.0, 1.0), 1.0);

	// The layers' normal, its z taken before the own normal's offset is added
	vec2 xy = normal * 2.0 - 1.0;
	float z = sqrt(1.0 - clamp(dot(xy, xy), 0.0, 1.0));
	xy += values.y * (ownNormal.rg * 2.0 - 1.0);
	g_paintNormal = vec3(xy, z);
	g_paintGloss = clamp(gloss, 0.0, 1.0);
	g_paintMetallic = clamp(metallic, 0.0, 1.0);
}

// The game's ChrCustomize colourings (ER's P[ChrCustomize] _Gbuf shaders), over the sampled albedo
void ApplyCustomize(inout vec4 diffuseColor)
{
	if (c_customize == CUSTOMIZE_PAINT)
	{
		PaintSurface(diffuseColor);
		return;
	}

	customizeData cz = customizedata[g_mat + 3u];

	// Until the mask loads: no roots, white hair or tint (white), and for an eye no pupil or sclera (black)
	vec4 mask = cz.maskTex != 0u ? SampleAt(cz.maskTex, 0, cz.maskTiling, vec2(0.0)) : vec4(c_customize == 3 ? 0.0 : 1.0);
	g_customizeMask = mask;

	if (c_customize == 1)
	{
		// Hair: darker towards the roots (the mask's y or z, times the vertex colour), and white hairs where the
		// mask's x and the density say
		float root = cz.params.z != 0.0 ? (cz.params.y < 1.5 ? mask.y : mask.z) : 1.0;
		vec3 base = clamp(root * fsin_color.rgb + 1.0 - cz.color.w, 0.0, 1.0) * cz.color.rgb;
		float white = clamp(pow(max(cz.params.x * 2.5 * mask.x, 0.0), 5.0), 0.0, 1.0);
		diffuseColor.rgb = clamp(mix(base, vec3(0.797109, 0.759483, 0.722847), white), 0.0, 1.0);
	}
	else if (c_customize == 2)
	{
		// Skin: the texture's skin tone (0.2234, 0.1276, 0.0892) is made the colour, where the mask's z is 0
		vec3 tinted = diffuseColor.rgb * cz.color.rgb * vec3(4.476997, 7.839386, 11.208877);
		vec3 skin = mix(tinted, diffuseColor.rgb, mask.z);

		// The makeup, layer by layer: multiplied, mixed, or mixed by the eighth power (the eyeliner), each weighed by its
		// mask channel times its amount. No layer shows until its mask loads
		makeupInfoData mk = makeupinfodata[g_mat + 7u];
		vec4 masks[2];
		masks[0] = mk.info.x != 0u ? SampleAt(mk.info.x, 0, mk.tiling.xy, vec2(0.0)) : vec4(0.0);
		masks[1] = mk.info.y != 0u ? SampleAt(mk.info.y, 0, mk.tiling.zw, vec2(0.0)) : vec4(0.0);

		for (uint i = 0u; i < min(mk.info.w, 6u); i++)
		{
			uint bits = (mk.info.z >> (5u * i)) & 31u;
			float weight = masks[bits & 1u][(bits >> 1u) & 3u];
			uint kind = (bits >> 3u) & 3u;
			vec4 layer = MakeupLayer(i);

			if (kind == 0u)
			{
				skin *= mix(vec3(1.0), layer.rgb, clamp(layer.w * weight, 0.0, 1.0));
			}
			else if (kind == 1u)
			{
				skin = mix(skin, layer.rgb, clamp(layer.w * weight, 0.0, 1.0));
			}
			else
			{
				skin = mix(skin, layer.rgb, clamp(pow(max(layer.w * weight, 0.0), 8.0), 0.0, 1.0));
			}
		}

		// Beard stubble, where the mask's y says, as much as the amount says
		if (cz.pad != 0u)
		{
			vec3 stubble = SampleAt(cz.pad, 0, cz.params.yz, vec2(0.0)).rgb;
			skin *= mix(vec3(1.0), stubble, clamp(cz.params.x, 0.0, 1.0) * mask.y);
		}

		// The decal: placed on the second UV set (offset, mirrored, scaled, then rotated about its centre), its alpha
		// times the mask's x mixing the skin to its colour. Only the blend variant has the second UV set
#ifdef MATERIAL_BLEND
		if (mk.decal.x != 0u)
		{
			customizeExtraData place = customizeextradata[g_mat + 4u];
			float scale = place.a.w;
			float mirror = place.b.w;
			float s = sin(place.b.z);
			float c = cos(place.b.z);
			mat2 rotate = mat2(c, s, -s, c);

			vec2 p = vec2(mirror * scale * (g_uv[1].x - 0.5 + place.b.x), scale * (g_uv[1].y - 0.5 + place.b.y));
			vec2 decalUv = clamp(rotate * p + 0.5, 0.0, 1.0) * place.c.zw;
			vec2 dx = rotate * (vec2(mirror * scale, scale) * g_dx[1]) * place.c.zw;
			vec2 dy = rotate * (vec2(mirror * scale, scale) * g_dy[1]) * place.c.zw;
			float shape = textureGrad(sampler2D(globalTextures[nonuniformEXT(TextureIndex(mk.decal.x))], anisoLinearSampler),
				decalUv, dx, dy).a;

			float decalMask = mk.decal.y != 0u ? SampleAt(mk.decal.y, 0, place.c.xy, vec2(0.0)).x : 1.0;
			skin = mix(skin, place.a.rgb, clamp(decalMask * shape, 0.0, 1.0));
		}

		// The burn scar (the body's): its albedo where its normal map's alpha times the amount says, on the second UV
		// set. No burn until both textures load
		if (mk.decal.z != 0u && mk.decal.w != 0u)
		{
			customizeExtraData burn = customizeextradata[g_mat + 4u];
			vec3 burnAlbedo = SampleAt(mk.decal.z, 1, burn.c.xy, vec2(0.0)).rgb;
			float burnShape = SampleAt(mk.decal.w, 1, burn.c.zw, vec2(0.0)).a;
			skin = mix(skin, burnAlbedo, clamp(burnShape * burn.b.y, 0.0, 1.0));
		}
#endif

		diffuseColor.rgb = clamp(skin, 0.0, 1.0);
	}
	else if (c_customize == 3)
	{
		// Eye: the texture times the sclera colour, the pupil (mask y) its value, the iris (mask x) its colour, and
		// the cataract over the pupil. The UVs were scaled by the iris scale in main
		vec3 eye = diffuseColor.rgb * cz.color.rgb;
		eye = mix(eye, vec3(cz.params.w), mask.y);
		eye = mix(eye, cz.params.rgb, mask.x);
		eye = mix(eye, customizeextradata[g_mat + 4u].a.rgb, cz.color.w * mask.y);
		diffuseColor.rgb = clamp(eye, 0.0, 1.0);
	}
	else if (c_customize == 5)
	{
		// Body hair: a flat colour, its density from the mask's x and the amount (below 0 it thins, above it thickens)
		diffuseColor.rgb = cz.color.rgb;
		float amount = cz.params.x;
		g_customizeDensity = amount < 0.0 ? mask.x * (1.0 + 4.0 * amount) : mask.x + amount;
	}
	else if (c_customize == 4)
	{
		// Shade (the eyes' [EyeAO]): a multiplier from the colour (its darkest) up to 1, by the texture
		diffuseColor.rgb = mix(cz.color.rgb, vec3(1.0), diffuseColor.rgb);
	}
	else if (c_customize == 7)
	{
		// FaceGen skin (DS3's GXFlver_FgFace*): the face's FaceGen texture (UV 0; the mask's slot, read above) and the
		// body's skin texture (UV 1), each offset by the skin colour in square-root space, mixed by the vertex colour's
		// alpha. The material's own albedo stands in for a texture not there yet
		vec3 face = cz.maskTex != 0u ? mask.rgb : diffuseColor.rgb;
#ifdef MATERIAL_BLEND
		vec3 body = cz.pad != 0u ? SampleAt(cz.pad, 1, cz.params.yz, vec2(0.0)).rgb : face;
#else
		vec3 body = face;
#endif
		// An eye adds its colour only where the albedo's alpha (the iris) is
		vec3 offset = cz.color.rgb * (cz.params.x > 0.5 ? diffuseColor.a : 1.0);
		vec3 faceSkin = clamp(sqrt(max(face, vec3(0.0))) + offset, 0.0, 1.0);
		vec3 bodySkin = clamp(sqrt(max(body, vec3(0.0))) + offset, 0.0, 1.0);
		// Only a face skin (one with a body texture) blends; a plain skin or an eye is its own albedo
		diffuseColor.rgb = mix(faceSkin * faceSkin, bodySkin * bodySkin, cz.pad != 0u ? clamp(fsin_color.a, 0.0, 1.0) : 0.0);
	}
	else if (c_customize == 9)
	{
		// Eye tint (DS1's FRPG_Phn_FaceEye): the eye colour multiplies the texture where its alpha (the iris) is
		diffuseColor.rgb = mix(diffuseColor.rgb, diffuseColor.rgb * cz.color.rgb, clamp(diffuseColor.a, 0.0, 1.0));
	}
	else if (c_customize == 8)
	{
		// Hair tint (DS3's SAT_HairIbl2): the hair colour multiplies the texture in square-root space
		vec3 hair = clamp(sqrt(max(diffuseColor.rgb, vec3(0.0))) * cz.color.rgb, 0.0, 1.0);
		diffuseColor.rgb = hair * hair;
	}
	else if (c_customize == 6)
	{
		// Eye patch ([EyePatch]): the patch's albedo, coloured (three times the colour) where the mask's x is its cloth
		// or leather, under that cloth or leather's albedo times 4.55 (1 until it loads)
		vec3 detail = cz.pad != 0u ? SampleAt(cz.pad, 0, cz.params.yz, vec2(0.0)).rgb * 4.55 : vec3(1.0);
		vec3 coloured = mix(diffuseColor.rgb, diffuseColor.rgb * 3.0 * cz.color.rgb, mask.x);
		diffuseColor.rgb = clamp(detail * coloured, 0.0, 1.0);
	}
}

// The number of details stacked over the first, 0 for none
uint DetailStackCount()
{
	return (detaildata[g_mat + 8u].textures.z >> DETAIL_STACK_SHIFT) & 7u;
}

// The material has the stack entries, 15 to 19: stack layers or a back face
bool HasDetailStack()
{
	return (detaildata[g_mat + 8u].textures.z & DETAIL_HAS_STACK) != 0u;
}

// Whether a stack layer is lerped over the finished albedo, replacing its color (MaterialDetailStackEntry.Replacing)
bool DetailStackReplaces(uint i)
{
	return (int(detailstackdata[g_mat + 15u + i].weight.w) & 8) != 0;
}

// The weight of each stack layer, from the map they read (the base normal's blue and alpha), sampled as the base normal
// is. A layer that was the bottom of its lerp takes one minus it
vec4 DetailStackWeights(uint count)
{
	vec4 weights = vec4(0.0);
	if (count == 0u)
	{
		return weights;
	}

	// Until the map loads, layers weighed by it stay out
	uint mapTex = detailstackdata[g_mat + 15u].weightTex;
	shadingData shading = shadingdata[g_mat + 1u];
	vec4 map = mapTex != 0u ? SampleAt(mapTex, 0, shading.tiling.zw, vec2(0.0)) : vec4(0.0);
	for (uint i = 0u; i < count; i++)
	{
		detailStackData layer = detailstackdata[g_mat + 15u + i];
		vec4 w = layer.weight;
		int flags = int(w.w);

		// A layer weighed by its own albedo's alpha ([S2]); without its albedo it isn't there
		uint albedoTex = layer.textures & 0xFFFFu;
		if ((flags & 16) != 0)
		{
			weights[i] = albedoTex != 0u ? SampleAt(albedoTex, 0, layer.tiling, vec2(0.0)).a : 0.0;
			continue;
		}
		if (mapTex == 0u)
		{
			continue;
		}

		float x = map[flags & 3];
		float weight = clamp(pow(max(w.x * x + w.y, 0.0), w.z), 0.0, 1.0);
		weights[i] = (flags & 4) != 0 ? 1.0 - weight : weight;
	}
	return weights;
}

// A stacked detail's back faces are drawn with an albedo and normal of their own, in entry 19, if it has them
bool DetailBackFace()
{
	return !gl_FrontFacing && HasDetailStack() && detailstackdata[g_mat + 19u].textures != 0u;
}

// Layers past the first only scroll with a blend recipe. Specular and shininess follow the albedo
vec2 LayerScroll(int row, int layer)
{
	if (layer != 0)
	{
#ifdef MATERIAL_BLEND
		if (c_blendFromRecipe)
		{
			vec4 layerScroll = layerscrolldata[g_mat + 7u].scroll[layer - 1];
			return row == ROW_NORMAL ? layerScroll.zw : layerScroll.xy;
		}
#endif
		return vec2(0.0);
	}

	vec4 scroll = effectsdata[g_mat + 2u].scroll;
	return row == ROW_NORMAL ? scroll.zw : scroll.xy;
}

// Specular and shininess follow the albedo of their layer. Layers after the first two need a blend recipe
vec2 LayerTiling(int row, int layer)
{
	if (layer > 1)
	{
#ifdef MATERIAL_BLEND
		if (c_blendFromRecipe)
		{
			vec4 upper = layer == 2 ? layertilingdata[g_mat + 4u].tiling3 : layertilingdata[g_mat + 4u].tiling4;
			return row == ROW_NORMAL ? upper.zw : upper.xy;
		}
#endif
		return vec2(1.0);
	}

	vec4 tiling = layer == 0 ? shadingdata[g_mat + 1u].tiling : shadingdata[g_mat + 1u].tiling2;
	return row == ROW_NORMAL ? tiling.zw : tiling.xy;
}

// One layer of a texture row, using the UV set that layer is authored against
vec4 SampleLayer(int row, int layer)
{
	int uvSet = clamp(int(MaterialValue(ROW_UVSET, layer) & 0xFFu), 0, 1);
	return SampleAt(MaterialValue(row, layer), uvSet, LayerTiling(row, layer), LayerScroll(row, layer));
}

// A layer's metallic as the game's shaders work it out: sat(MetallicMap.r + offset), where the offset is a
// param of the shader (M[AMSN]'s snp_0_float_0). The metallic path keeps the offsets in row 3 as half floats
float MetallicLayer(int layer)
{
	float offset = unpackHalf2x16(MaterialValue(ROW_SHININESS, layer)).x;
	return clamp(SampleLayer(ROW_SPECULAR, layer).r + offset, 0.0, 1.0);
}

#ifdef MATERIAL_BLEND
// The color adjust of a layer, or -1 where its albedo is multiplied by its tint (MaterialResolvedBlend.ColorAdjust)
float LayerColorAdjust(int layer)
{
	if ((blenddata[g_mat + 5u].sources.x & SOURCE_ADJUSTED) == 0u)
	{
		return -1.0;
	}
	vec4 channels[3] = layerdetaildata[g_mat + 13u].channels;
	return layer == 0 ? channels[0].y : channels[layer - 1].x;
}

vec3 LayerTint(int layer)
{
	vec4 tints[3] = layertintdata[g_mat + 6u].tint;

	return layer == 0 ? vec3(tints[0].w, tints[1].w, tints[2].w) : tints[layer - 1].rgb;
}
#endif

// Either layer 0 only, or all layers mixed by their weights
vec4 SampleLayered(int row, bool blendLayers)
{
#ifdef MATERIAL_BLEND
	if (blendLayers)
	{
		vec4 result = vec4(0.0);
		for (int i = 0; i < MAX_LAYERS; i++)
		{
			if (i < c_layerCount && g_weight[i] > 0.0)
			{
				vec4 layerColor = SampleLayer(row, i);
				if (c_blendFromRecipe && row == ROW_ALBEDO)
				{
					// The [MbN_ColorAdjust] form lerps toward the tint where its bool is set, rather than multiply
					float adjust = LayerColorAdjust(i);
					layerColor.rgb = adjust >= 0.0 ? mix(layerColor.rgb, LayerTint(i), adjust) : layerColor.rgb * LayerTint(i);
				}
				result += layerColor * g_weight[i];
			}
		}
		return result;
	}
#endif
	return SampleLayer(row, 0);
}

#ifdef MATERIAL_BLEND
// The game's shaders mix each layer over the ones before it. The rest of this
// file adds up layers by weight, so each mix takes its share from the layers below
// A family's own tangent space for a normal map's value, before fsin_worldToTangent (Families.glsl, included further down)
void FamilyTangentNormal(inout vec3 n);
// A normal map's stored sample, before x and y are read from it (Families.glsl)
void FamilyNormalSample(inout vec4 c);

void ComputeRecipeWeights()
{
	layerTilingData tiling = layertilingdata[g_mat + 4u];
	blendData blend = blenddata[g_mat + 5u];

	vec3 mask = SampleAt(MaterialValue(ROW_EXTRA, 0), 0, tiling.maskTiling.xy, vec2(0.0)).rgb;
	float detailMask = SampleAt(blend.sources.w, 0, tiling.maskTiling.zw, vec2(0.0)).r;

	g_weight[0] = 1.0;

	for (int i = 1; i < MAX_LAYERS; i++)
	{
		g_weight[i] = 0.0;

		if (i >= c_layerCount)
		{
			continue;
		}

		uint source = blend.sources[i - 1];
		uint channel = source & SOURCE_CHANNEL_MASK;

		float value = 0.0;
		if (channel < 3u)
		{
			value = mask[channel];
		}
		else if (channel == 6u)
		{
			value = fsin_color.r;
		}
  #ifdef MATERIAL_DEFORM
		else if (channel == 7u)
		{
			value = fsin_vertexBlend.w;
		}
		else
		{
			value = fsin_vertexBlend[channel - 3u];
		}
  #endif

		// Snow: how much the bottom layer's normal faces a direction, sat(bias + dot(N, dir)), times a vertex value
		if ((source & SOURCE_FACING) != 0u && (blend.sources.x & SOURCE_ADJUSTED) != 0u)
		{
			vec3 n;
			n.xy = SampleLayer(ROW_NORMAL, 0).xy * 2.0 - 1.0;
			n.z = sqrt(1.0 - min(dot(n.xy, n.xy), 1.0));
			FamilyTangentNormal(n);
			n = normalize(fsin_worldToTangent * n);
			vec3 direction = layerdetaildata[g_mat + 13u].channels[1].yzw;
			value = clamp(layerdetailextradata[g_mat + 14u].layer[i - 1].w + dot(n, direction), 0.0, 1.0);
  #ifdef MATERIAL_DEFORM
			uint facingChannel = (source >> SOURCE_FACING_SHIFT) & SOURCE_CHANNEL_MASK;
			if (facingChannel >= 3u)
			{
				value *= fsin_vertexBlend[clamp(int(facingChannel) - 3, 0, 2)];
			}
  #endif
		}

		// The [MbN_ColorAdjust] form: a vertex value added before saturating, and the vertex color's alpha over it
  #ifdef MATERIAL_DEFORM
		if ((source & SOURCE_ADD) != 0u)
		{
			uint addChannel = (source >> SOURCE_ADD_SHIFT) & SOURCE_CHANNEL_MASK;
			value = clamp(value + fsin_vertexBlend[clamp(int(addChannel) - 3, 0, 2)], 0.0, 1.0);
		}
  #endif
		if ((source & SOURCE_SCALE_ALPHA) != 0u)
		{
			value *= fsin_color.a;
		}
		float rawValue = value;

		if ((source & SOURCE_INVERT) != 0u)
		{
			value = 1.0 - value;
		}

		float sharpness = blend.sharpness[i - 1];
		// A layer with a detail bias of its own (the ColorAdjust form's entries, z of its extra)
		float detailBias = (source & SOURCE_BIAS) != 0u && (blend.sources.x & SOURCE_ADJUSTED) != 0u
			? layerdetailextradata[g_mat + 14u].layer[i - 1].z : blend.sharpness.w;
		float detail = blend.detail[i - 1] * detailMask + detailBias;
		float softScale = 1.0;
		float hardScale = blend.detail.w;

		// The extended form: the layer's own detail mask, the sum of its channels by the layer's weights plus a bias.
		// Its sharpness already has the scale in it
		if ((source & SOURCE_EXTENDED) != 0u)
		{
			vec4 extra = layerdetailextradata[g_mat + 14u].layer[i - 1];
			int maskUv = (source & SOURCE_DETAIL_SECOND_UV) != 0u ? 1 : 0;
			vec4 layerMask = SampleAt(source >> 16u, maskUv, extra.zw, vec2(0.0));
			detail = dot(layerMask, layerdetaildata[g_mat + 13u].channels[i - 1]) + extra.x;
			softScale = extra.y;
			hardScale = 1.0;
		}

		float weight;

		if ((source & SOURCE_SOFT) != 0u)
		{
			weight = clamp((value - sharpness * (1.0 - value) * (detail + 0.01)) * softScale, 0.0, 1.0);
		}
		else
		{
			weight = clamp(1.0 - hardScale * sharpness * (2.0 * value - detail), 0.0, 1.0);
		}

		// The [MbN_ColorAdjust] form lerps from the value itself, not inverted, to that hard weight, by a param
		if ((source & SOURCE_MIXED) != 0u && (blend.sources.x & SOURCE_ADJUSTED) != 0u)
		{
			weight = mix(rawValue, weight, layerdetailextradata[g_mat + 14u].layer[i - 1].x);
		}

		// A weight scaled by a param as a whole (M[Cave_001])
		if ((source & SOURCE_SCALED) != 0u && (blend.sources.x & SOURCE_ADJUSTED) != 0u)
		{
			weight = clamp(weight * layerdetailextradata[g_mat + 14u].layer[i - 1].y, 0.0, 1.0);
		}

		for (int j = 0; j < i; j++)
		{
			g_weight[j] *= 1.0 - weight;
		}
		g_weight[i] = weight;
	}
}

void ComputeLayerWeights()
{
	// Fur only uses the second layer for its strands, which main puts on top of the first itself
	if (c_surface == SURFACE_FUR)
	{
		g_weight = float[MAX_LAYERS](1.0, 0.0, 0.0, 0.0);
		return;
	}

	if (c_blendFromRecipe)
	{
		if (HasFeature(FEATURE_LAYER_BLENDING))
		{
			ComputeRecipeWeights();
		}
		else
		{
			g_weight = float[MAX_LAYERS](1.0, 0.0, 0.0, 0.0);
		}
		return;
	}

  #ifdef MATERIAL_DEFORM
	if (c_blendFromTexCoord)
	{
		g_weight[1] = clamp(fsin_vertexBlend.x, 0.0, 1.0);
		g_weight[0] = 1.0 - g_weight[1];
		g_weight[2] = 0.0;
		g_weight[3] = 0.0;
		return;
	}
  #endif

	// A GXFlver double face shader (BB's _Df, MaterialDefinition.DoubleFace): the outside of a coat on its front faces,
	// the inside (g_DiffuseTexture2) on its back faces. Its vertex alpha (1) isn't a weight
	if ((MaterialValue(ROW_UVSET, 1) & MATERIAL_DOUBLE_FACE) != 0u)
	{
		bool inside = !gl_FrontFacing && c_layerCount > 1;
		g_weight = float[MAX_LAYERS](inside ? 0.0 : 1.0, inside ? 1.0 : 0.0, 0.0, 0.0);
		return;
	}

	vec3 channels;
  #if defined(MATERIAL_BLEND_MASK) && defined(MATERIAL_UV3)
	// A GXFlver mask blend (MaterialResolvedMaskBlend, Material.MaskBlendFlag), as DS3's GXFlver_ColDifSpcBumpMulMaskDOL
	// weighs it: the vertex alpha scaled up by 1 + k for k = mask.r * P.x + P.z above 0 (FC_BlendMaskParam, in the
	// blend entries), or pulled toward k below it, smoothstepped. Alpha 0 stays layer 1 and alpha 1 layer 2 either way:
	// the mask only shapes the transition. The mask is on its own UV set, in the third slot
	if ((MaterialValue(ROW_UVSET, 1) & MATERIAL_MASK_BLEND) != 0u)
	{
		vec2 tiling = layertilingdata[g_mat + 4u].maskTiling.xy;
		vec2 maskUv = fsin_texcoord3 * tiling;
		float maskValue = textureGrad(sampler2D(globalTextures[nonuniformEXT(TextureIndex(MaterialValue(ROW_EXTRA, 0)))], anisoLinearSampler),
			maskUv, dFdx(fsin_texcoord3) * tiling, dFdy(fsin_texcoord3) * tiling).r;
		blendData param = blenddata[g_mat + 5u];
		float k = maskValue * param.sharpness.x + param.detail.x;
		float a = clamp(fsin_color.a, 0.0, 1.0);
		float w = clamp(k > 0.0 ? a * (1.0 + k) : a + k * (1.0 - a), 0.0, 1.0);
		w = w * w * (3.0 - 2.0 * w);
		g_weight = float[MAX_LAYERS](1.0 - w, c_layerCount > 1 ? w : 0.0, 0.0, 0.0);
		if (c_layerCount <= 1)
		{
			g_weight[0] = 1.0;
		}
		return;
	}
  #endif
  #ifdef MATERIAL_BLEND_MASK
	// The mask's tiling, where the material has the blend entries for it (Material.MaskTilingFlag): DS2's FLVER tiling
	vec2 maskTiling = (MaterialValue(ROW_UVSET, 1) & MATERIAL_MASK_TILING) != 0u ? layertilingdata[g_mat + 4u].maskTiling.xy : vec2(1.0);
	channels = SampleAt(MaterialValue(ROW_EXTRA, 0), 0, maskTiling, vec2(0.0)).rgb;
  #else
	channels = vec3(fsin_color.a, fsin_color.r, fsin_color.g);
  #endif
	channels = clamp(channels, 0.0, 1.0);

	// If the weights add up to more than one, scale them down so the layers don't over-brighten
	float total = 0.0;
	for (int i = 1; i < MAX_LAYERS; i++)
	{
		if (i < c_layerCount)
		{
			total += channels[i - 1];
		}
	}
	float scale = total > 1.0 ? 1.0 / total : 1.0;

	float used = 0.0;
	for (int i = 1; i < MAX_LAYERS; i++)
	{
		float w = i < c_layerCount ? channels[i - 1] * scale : 0.0;
		g_weight[i] = w;
		used += w;
	}
	g_weight[0] = max(1.0 - used, 0.0);
}
#endif

// The flowing glow of [magma] shaders. See MaterialMagmaRecipe
vec3 MagmaGlow()
{
	magmaFlowData flow = magmaflowdata[g_mat + 9u];
	magmaColorData magma = magmacolordata[g_mat + 10u];

	uint tex = magma.info.x;
	if (tex == 0u)
	{
		return vec3(0.0);
	}

	vec2 tiling = flow.tiling.xy;

	vec4 sample0 = SampleAt(tex, 0, tiling * flow.flow0.zw, flow.flow0.xy);
	vec4 sample1 = SampleAt(tex, 0, tiling * flow.flow1.zw, flow.flow1.xy);

	float red = magma.info.y == 0u ? sample0.r : sample1.r;
	float green = magma.info.y == 0u ? sample1.g : sample0.g;

	vec2 bent = (g_uv[0] + magma.distort.xy * red) * tiling;
	float blue = textureGrad(sampler2D(globalTextures[nonuniformEXT(TextureIndex(tex))], anisoLinearSampler), bent, g_dx[0] * tiling, g_dy[0] * tiling).b;

	float glow = red * green * pow(max(flow.tiling.z * blue, 0.001), (green + 0.5) * flow.tiling.w);

	return min(glow * magma.color.rgb, vec3(magma.color.w));
}

// ---------------------------------------------------------------------------------------------
// Lighting
// ---------------------------------------------------------------------------------------------

// A unit vector folded onto the octahedron and flattened to -1..1 on each axis
vec2 OctahedralEncode(vec3 n)
{
	n /= abs(n.x) + abs(n.y) + abs(n.z);
	vec2 folded = (1.0 - abs(n.yx)) * vec2(n.x >= 0.0 ? 1.0 : -1.0, n.y >= 0.0 ? 1.0 : -1.0);
	return n.z >= 0.0 ? n.xy : folded;
}

struct Surface
{
	vec3 diffuse;
	vec3 F0;
	float roughness;
	vec3 N;
	vec3 V;
};

// A family's own lighting model, if it has one (Families.glsl, included further down)
bool FamilyShadeLight(Surface s, float LdotN, float NdotH, vec3 radiance, vec3 specularRadiance, out vec3 light);

// Light arriving from direction L (pointing from the surface towards the light), with the radiance it lights
// surfaces with and the radiance of its highlights, which a GPARAM sun gives separately
vec3 ShadeLight(Surface s, vec3 L, vec3 radiance, vec3 specularRadiance)
{
	float LdotN = clamp(dot(s.N, L), 0.0, 1.0);

	vec3 halfway = L + s.V;
	vec3 H = dot(halfway, halfway) > 1e-8 ? normalize(halfway) : s.N;
	float NdotH = clamp(dot(H, s.N), 0.0, 1.0);

	// Legacy: Phong
	vec3 familyLight;
	if (FamilyShadeLight(s, LdotN, NdotH, radiance, specularRadiance, familyLight))
		return familyLight;

	// PBR model
	float VdotH = clamp(dot(H, s.V), 0.0, 1.0);
	vec3 F = pow(1.0 - VdotH, 5.0) * (1.0 - s.F0) + s.F0;

	float specPower = exp2((1.0 - s.roughness) * 13.0);
	specPower = max(1.0, specPower / (specPower * 0.01 + 1.0));
	float D = pow(NdotH, specPower) * (specPower * 0.125 + 0.25);

	vec3 specular = D * F * pow(LdotN, LdotNPower);
	vec3 diffuse = s.diffuse * LdotN * (1.0 - s.F0);

	return diffuse * radiance + specular * specularRadiance;
}

// Works out the direction to a scene light at a point in the world, and how much of its light reaches it, from
// its distance and cone, leaving out its color
// The falloff of a light with distance, without a spot light's cone
float LightDistanceAttenuation(sceneLight light, vec3 worldPos, out vec3 L)
{
	int type = int(light.directionType.w + 0.5);

	if (type == LIGHT_DIRECTIONAL)
	{
		L = -normalize(light.directionType.xyz);
		return 1.0;
	}

	vec3 toLight = light.positionRange.xyz - worldPos;
	float dist = length(toLight);
	L = toLight / max(dist, 1e-4);

	float attenuation;
	float range = light.positionRange.w;
	if (c_gameID == GAME_BLOODBORNE && range > 0.0)
	{
		// Bloodborne's point lights (fs 370174f7): inverse square less its value at the radius
		attenuation = max(0.0, 1.0 / max(dist * dist, 1e-3) - 1.0 / (range * range));
	}
	else if (light.spot.z > 0.5 && range > 0.0)
	{
		// full strength out to spot.w (0 for most lights: at the light), fading away to the light's range
		float fade = clamp((range - dist) / max(range - light.spot.w, 1e-4), 0.0, 1.0);
		// spot.z 2: a straight fade (Demon's Souls' point lights), 1: its square
		attenuation = light.spot.z > 1.5 ? fade : fade * fade;
	}
	else
	{
		// inverse square falloff, windowed to zero at the light's range
		attenuation = 1.0 / (dist * dist + 1.0);
		if (range > 0.0)
		{
			float window = clamp(1.0 - pow(dist / range, 4.0), 0.0, 1.0);
			attenuation *= window * window;
		}
	}

	return attenuation;
}

float LightAttenuation(sceneLight light, vec3 worldPos, out vec3 L)
{
	float attenuation = LightDistanceAttenuation(light, worldPos, L);

	if (int(light.directionType.w + 0.5) == LIGHT_SPOT)
	{
		float cosAngle = dot(-L, normalize(light.directionType.xyz));
		attenuation *= smoothstep(light.spot.y, light.spot.x, cosAngle);
	}

	return attenuation;
}

// Works out the direction to, and the radiance from, a scene light at a point in the world
vec3 LightRadiance(sceneLight light, vec3 worldPos, out vec3 L)
{
	return light.colorIntensity.rgb * light.colorIntensity.a * LightAttenuation(light, worldPos, L);
}

// ---------------------------------------------------------------------------------------------
// Irradiance volumes (AC6, ER, NR), as the game's GXEnvMapRegion and forward flver shaders read them.
// See Claude/Documentation/Lighting.md §1.3 Shading.
// ---------------------------------------------------------------------------------------------

// A texel holds one band of the light's spherical harmonics for each color channel, signed around 0.5,
// with alpha as a base 2 exponent
vec3 DecodeVolumeTexel(vec4 t)
{
	return (t.rgb - 0.5) * (exp2((t.a - 0.5) * 20.0) * 2.0);
}

vec4 SampleVolume(uint tex, vec3 uvw)
{
	return textureLod(sampler3D(globalTexturesVolume[nonuniformEXT(VolumeTextureIndex(tex))], linearSampler), uvw, 0.0);
}

// The game's non-linear evaluation of L1 spherical harmonics for one channel, which stays positive and
// keeps the contrast of a strongly directional light
float EvaluateSHChannel(float L0, vec3 L1, vec3 N)
{
	L0 = max(L0, 0.0);

	float len = length(L1);
	vec3 dir = len > 0.0 ? L1 / len : vec3(0.0);

	float q = clamp((dot(N, dir) + 1.0) * 0.5, 0.0, 1.0);
	float R1 = clamp(len / (L0 + 1e-5), 0.0, 1.0);
	float p = 1.0 + 2.0 * R1;
	float a = clamp((1.0 - R1) / (1.0 + R1), 0.0, 1.0);

	return max(L0 * (a + (1.0 - a) * (p + 1.0) * pow(q, p)), 0.0);
}

// The light of one bake of a volume at uvw, and how much its reflections are scaled by, as the game's
// GXEnvMapRegion pass does: the luminance of the light here, from the cheap linear evaluation, over the volume's
// average from its IVINFO (none if the IVINFO's L0 is 0 or less)
vec3 SampleVolumeBake(uvec4 tex, vec3 uvw, vec3 N, vec4 shLuminance, out float reflectionScale)
{
	// The L1 bands are stored at twice their value
	vec3 X = DecodeVolumeTexel(SampleVolume(tex.x, uvw)) * 0.5;
	vec3 Y = DecodeVolumeTexel(SampleVolume(tex.y, uvw)) * 0.5;
	vec3 Z = DecodeVolumeTexel(SampleVolume(tex.z, uvw)) * 0.5;
	vec3 W = DecodeVolumeTexel(SampleVolume(tex.w, uvw));

	reflectionScale = 1.0;

	if (shLuminance.w > 0.0)
	{
		vec3 linearLight = max(W + X * N.x + Y * N.y + Z * N.z, vec3(0.0));
		float luminance = dot(linearLight, vec3(0.299, 0.587, 0.114));
		float average = max(dot(shLuminance, vec4(0.5 * N, 1.0)), 0.0);
		reflectionScale = luminance / (average + 1e-5);
	}

	return vec3(
		EvaluateSHChannel(W.r, vec3(X.r, Y.r, Z.r), N),
		EvaluateSHChannel(W.g, vec3(X.g, Y.g, Z.g), N),
		EvaluateSHChannel(W.b, vec3(X.b, Y.b, Z.b), N));
}

// Defined below, for the light probe grids
bool MapLighting();
vec3 Hemisphere(vec3 D);

// The light arriving at a point from the volumes around it, how much of it is covered by them, and how much
// the reflections there are scaled by. Volumes are in drawing order, coarse first, and each fades in over the
// ones before it.
vec3 VolumeIrradiance(vec3 P, vec3 N, out float coverage, out float reflectionScale)
{
	vec3 E = vec3(0.0);
	coverage = 0.0;
	reflectionScale = 1.0;

	// Only the volumes listed for the point's cluster, where it has a list, in the same order
	uint clusterRow = LightClusterRow(P);
	uint clusterVolumes = clusterRow != LIGHT_CLUSTER_NONE ? clusterdata[clusterRow].y : LIGHT_CLUSTER_OVERFLOW;
	bool clustered = clusterVolumes != LIGHT_CLUSTER_OVERFLOW;
	uint volumeLoop = clustered ? min(clusterVolumes, LIGHT_CLUSTER_MAX_VOLUMES) : sceneparam.irradianceVolumeCount;
	uint volumeRows = clusterRow + 1u + LIGHT_CLUSTER_LIGHT_ROWS;

	for (uint n = 0u; n < volumeLoop; n++)
	{
		uvec4 listRow = clustered ? clusterdata[volumeRows + (n >> 3u)] : uvec4(0u);
		uint i = clustered ? LightClusterUnpack(listRow, n) : n;
		if (i >= sceneparam.irradianceVolumeCount)
			continue;
		uint index = sceneparam.irradianceVolumeStart + i;

		// Most volumes are far from any given point, so only their bounds are read for those
		if (any(lessThan(P, volumedata[index].boundsMin.xyz)) || any(greaterThan(P, volumedata[index].boundsMax.xyz)))
			continue;

		irradianceVolumeData v = volumedata[index];

		vec3 local = (v.worldToLocal * vec4(P, 1.0)).xyz;

		// Fade in from the faces, over the distance in metres the box gives
		vec3 d3 = (1.0 - abs(local)) * v.extentsFade.xyz;
		float d = min(d3.x, min(d3.y, d3.z));

		if (d < 0.0)
			continue;

		float fade = smoothstep(0.0, 1.0, clamp(d * v.extentsFade.w, 0.0, 1.0));

		// One voxel along the normal, so a surface isn't lit by the voxels behind it, then held to the outer
		// voxel centres, as the game does and as the repeating sampler needs
		vec3 counts = max(v.voxelCountsScale.xyz, vec3(1.0));
		vec3 uvw = local * 0.5 + 0.5;
		uvw += normalize(mat3(v.worldToLocal) * N) / counts;
		uvw = clamp(uvw, 0.5 / counts, 1.0 - 0.5 / counts);

		// A light probe grid (DS3, Bloodborne; see LightProbeGridBank): plain float bands, read linearly as the
		// game's GXEnvMapRegion_IvDiff does, with the share of the sun that reaches it in W's alpha
		if (v.params.y > 0.5)
		{
			vec4 W = SampleVolume(v.bake0.w, uvw);
			vec3 X = SampleVolume(v.bake0.x, uvw).rgb;
			vec3 Y = SampleVolume(v.bake0.y, uvw).rgb;
			vec3 Z = SampleVolume(v.bake0.z, uvw).rgb;
			// Times the GPARAM's Dominant Light Map SH color, which the entry keeps where a volume keeps its IVINFO
			vec3 Ep = max(W.rgb + X * N.x + Y * N.y + Z * N.z, vec3(0.0)) * v.voxelCountsScale.w * v.shLuminance0.rgb;

			// Reflections stand in for the game's cubemaps with the hemisphere, so they follow how bright the
			// probes are here against it, darkening indoors
			float kp = 1.0;
			if (MapLighting())
			{
				float hemi = dot(Hemisphere(N), vec3(0.299, 0.587, 0.114));
				float probe = dot(Ep * sceneparam.irradianceVolumeExposure, vec3(0.299, 0.587, 0.114));
				kp = clamp(probe / max(hemi, 1e-4), 0.0, 2.0);
			}

			E = mix(E, Ep, fade);
			reflectionScale = mix(reflectionScale, kp, fade);
			coverage = mix(coverage, 1.0, fade);
			g_probeSunMask = mix(g_probeSunMask, clamp(W.a, 0.0, 1.0), fade);
			continue;
		}

		float k;
		vec3 Ev = SampleVolumeBake(v.bake0, uvw, N, v.shLuminance0, k);

		// Blend towards a second bake, as the game does between times of day
		if (v.info.w > 0.0)
		{
			float k1;
			vec3 E1 = SampleVolumeBake(v.bake1, uvw, N, v.shLuminance1, k1);
			Ev = mix(Ev, E1, v.info.w);
			k = mix(k, k1, v.info.w);
		}

		E = mix(E, Ev * v.voxelCountsScale.w, fade);
		reflectionScale = mix(reflectionScale, k * v.params.x, fade);
		coverage = mix(coverage, 1.0, fade);
	}

	return E * sceneparam.irradianceVolumeExposure;
}

// Whether the map's GPARAMs light the scene, see GparamLighting
bool MapLighting()
{
	return (sceneparam.mapLightingFlags & 1u) != 0u;
}

// The lighting set the draw is lit by (SceneLighting.glsl, LIGHTING): the sun, hemisphere and model lights. Always
// the view's own set (entry 0) until per-part sets are drawn, see Lighting.md §5.1 Light set design. Every read is of a
// single field: no lighting struct is copied out of the buffer.

// The direction the sun's light travels in, normalized
vec3 SunTravel()
{
	vec3 travel = LIGHTING.sun.direction.xyz;
	return dot(travel, travel) > 1e-10 ? normalize(travel) : vec3(0.0, -1.0, 0.0);
}

// The sun's color and intensity (a), and its highlights'
vec4 SunColor()
{
	return LIGHTING.sun.color;
}

vec4 SunSpecColor()
{
	return LIGHTING.sun.specColor;
}

// One of the model set's four lights: the direction its light travels in, its color and its highlights'
vec4 ModelLightDirection(uint i)
{
	return LIGHTING.modelLights[i].direction;
}

vec4 ModelLightColor(uint i)
{
	return LIGHTING.modelLights[i].color;
}

vec4 ModelLightSpecColor(uint i)
{
	return LIGHTING.modelLights[i].specColor;
}

// The map's GPARAM hemisphere light arriving from direction D: its up color from above, its down color from below
// Characters take the model set's hemisphere
vec3 Hemisphere(vec3 D)
{
	vec3 up = g_modelLit ? LIGHTING.modelHemiUp.rgb : LIGHTING.hemiUp.rgb;
	vec3 down = g_modelLit ? LIGHTING.modelHemiDown.rgb : LIGHTING.hemiDown.rgb;
	return mix(down, up, clamp(D.y * 0.5 + 0.5, 0.0, 1.0));
}

// Whether the current material is a character's lit by the model set of the map's GPARAM LightSet: its own sun,
// the fill lights, and its hemisphere. The flag is above the first UV set, see Material.ModelLightingFlag.
bool ModelLit()
{
	return MapLighting() && (sceneparam.mapLightingFlags & 4u) != 0u && (MaterialValue(ROW_UVSET, 0) & 0x100u) != 0u;
}

// Material.EnvLightingFlag and the bits above it, in the first UV set's value
#define MATERIAL_ENV_LIT 0x200u

// Whether the material is a Demon's Souls map material (its MTD's g_LightingType 3) and its lighting set has env
// cubemaps: then it is lit as the game's HemEnv shaders light it, by the hemisphere and the cubemaps, without the sun.
// The cubemaps are in the draw's lighting set (SceneLighting.glsl); envDiffuseScale.w is 0 in every other game.
bool EnvLit()
{
	return MapLighting() && (MaterialValue(ROW_UVSET, 0) & MATERIAL_ENV_LIT) != 0u &&
		LIGHTING.envDiffuseScale.w > 0.5;
}

// A cube pool texture by its index, sampled at direction D in the game's space, as the env maps of the other games
vec3 EnvCube(uint index, vec3 D)
{
	if (index == 0xFFFFFFFFu)
		return vec3(0.0);

	return textureLod(samplerCube(globalTexturesCube[nonuniformEXT(CubeTextureIndex(index))], linearSampler), D * vec3(1, 1, -1), 0.0).rgb;
}

// The env light of a HemEnv material: EnvDif towards N, and the specular cubemap its MTD's g_EnvSpcSlotNo names
// towards R, which already holds the highlight's shape at that slot's power. Its shadows take g_ShadowPowMul of it.
// Each field is read from the lighting set on its own; the set is never copied into a local.
void EnvLight(vec3 N, vec3 R, out vec3 diffuse, out vec3 specular)
{
	uint flags = MaterialValue(ROW_UVSET, 0);
	uint slot = (flags >> 10u) & 3u;
	float shadowPow = float((flags >> 12u) & 15u) / 15.0;
	float shadow = mix(1.0, g_sunShadow, shadowPow);

	uint spcIndex = slot == 0u ? LIGHTING.envTextures.y
		: slot == 1u ? LIGHTING.envTextures.z
		: slot == 2u ? LIGHTING.envTextures.w
		: LIGHTING.envTextures2.x;

	diffuse = EnvCube(LIGHTING.envTextures.x, N) * LIGHTING.envDiffuseScale.rgb * shadow;
	specular = EnvCube(spcIndex, R) * LIGHTING.envSpecularScale.rgb * shadow;
}

// Ambient light from direction N where there are no volumes: the map's hemisphere when its GPARAMs light the
// scene, otherwise the environment map
vec3 AmbientBase(vec3 N)
{
	if (MapLighting())
		return Hemisphere(N);

	return textureLod(
		samplerCube(globalTexturesCube[nonuniformEXT(CubeTextureIndex(sceneparam.envmap))], linearSampler),
		vec3(N * vec3(1, 1, -1)), 5).xyz;
}

// The family hooks, after the helpers they use
#include "Families.glsl"

#ifdef MATERIAL_BLEND
// fsin_lightmap of a lightmapped material whose part found no lightmap: InstanceData.MissingLightmap plus 1
#define LIGHTMAP_MISSING 0x40000000u

// The light of a DS3 map piece's lightmap at the pixel, as the game's GXFlver_*DOL* shaders read it (DS3 DXBC): DOL 1's
// color squared, times its HDR scale and the GPARAM's Dominant Light Map color; DOL 2's direction (the model's space,
// x 2 - 1) and its sharpness plus the GPARAM's offset, which splits the light into a part from that direction and a
// part from all around. DOL 1's alpha is how much of the sun reaches here, which the game scales the sun by.
// Bloodborne (its G-buffer and forward shaders, read from the PS4 shaders): DOL 2's direction as it is, in the world's
// space without the model's rotation, and the directional part times (1 - F0) on top of the (1 - F0) of all indirect
// diffuse light.
vec3 LightmapIrradiance(vec3 N, vec3 F0, out float sunMask)
{
	lightmapData lm = lightmapdata[sceneparam.lightmapStart + fsin_lightmap - 1u];
	lightmapData globals = lightmapdata[sceneparam.lightmapStart];

	vec2 uv = g_uv[1] * lm.uvScaleOffset.xy + lm.uvScaleOffset.zw;

	vec4 dol1 = texture(sampler2D(globalTextures[nonuniformEXT(TextureIndex(lm.textures.x))], linearSampler), uv);
	vec4 dol2 = texture(sampler2D(globalTextures[nonuniformEXT(TextureIndex(lm.textures.y))], linearSampler), uv);

	sunMask = clamp(dol1.a, 0.0, 1.0);

	vec3 color = dol1.rgb * dol1.rgb * lm.hdrScale.rgb * globals.hdrScale.rgb;

	bool bloodborne = c_gameID == GAME_BLOODBORNE;
	vec3 dir = dol2.rgb * 2.0 - 1.0;
	if (!bloodborne)
		dir = fsin_modelToWorld * dir;
	dir = dot(dir, dir) > 1e-8 ? normalize(dir) : N;

	float sharpness = clamp(dol2.a + globals.uvScaleOffset.x, 0.0, 1.0);

	vec3 directional = color * sharpness * clamp(dot(dir, N), 0.0, 1.0);
	if (bloodborne)
		directional *= 1.0 - F0;

	vec3 E = directional + color * (1.0 - sharpness);
	return E * sceneparam.irradianceVolumeExposure;
}
#endif

// Light from the environment map or the map's hemisphere, or the irradiance volumes where there are some
vec3 IndirectLight(Surface s)
{
	vec3 ambientDiffuse = AmbientBase(s.N);

	// Where there are volumes, reflections are scaled by how bright the volumes' light is there compared with
	// their average, so they darken in shadow; reflectionScale is already 1 outside every volume
	float reflectionScale = 1.0;

	if (sceneparam.irradianceVolumeCount > 0u)
	{
		float coverage;
		// Bloodborne lights a whole object by one probe value, the one at its origin (per-instance constants of its
		// shaders, e.g. fs e21e283a), not per pixel
		vec3 probePoint = c_gameID == GAME_BLOODBORNE ? fsin_instanceOrigin : fsin_worldpos;
		vec3 volumeLight = VolumeIrradiance(probePoint, s.N, coverage, reflectionScale);

		// Unknown whether the game adds the hemisphere inside the volumes too, so it is a choice
		if (MapLighting() && (sceneparam.mapLightingFlags & 2u) != 0u)
			volumeLight += Hemisphere(s.N);

		ambientDiffuse = mix(ambientDiffuse, volumeLight, coverage);

		if (coverage > 0.5)
			g_lightSource = 1u;

		if ((sceneparam.irradianceVolumeFlags & 1u) == 0u)
			reflectionScale = 1.0;
	}

#ifdef MATERIAL_BLEND
	// A DS3 map piece's lightmap is all of its light from around, in place of the probes or the hemisphere, and
	// its shadow of the sun replaces theirs
	if (fsin_lightmap == LIGHTMAP_MISSING)
	{
		g_lightSource = 3u;

		// Bloodborne draws such a part with a 1x1 placeholder lightmap: a constant light (lightmap globals' y)
		if (c_gameID == GAME_BLOODBORNE)
		{
			float missingLight = lightmapdata[sceneparam.lightmapStart].uvScaleOffset.y;
			if (missingLight > 0.0)
				ambientDiffuse = vec3(missingLight) * sceneparam.irradianceVolumeExposure;
		}
	}
	else if (fsin_lightmap != 0u)
	{
		float sunMask;
		ambientDiffuse = LightmapIrradiance(s.N, s.F0, sunMask);
		g_probeSunMask = sunMask;
		g_lightSource = 2u;

		// Reflections follow how bright the lightmap is against the hemisphere they stand in for
		reflectionScale = 1.0;
		if (MapLighting() && (sceneparam.irradianceVolumeFlags & 1u) != 0u)
		{
			float hemi = dot(Hemisphere(s.N), vec3(0.299, 0.587, 0.114));
			reflectionScale = clamp(dot(ambientDiffuse, vec3(0.299, 0.587, 0.114)) / max(hemi, 1e-4), 0.0, 2.0);
		}
	}

	// A material's own baked light (Legacy: a DES g_Lightmap)
	FamilyBakedAmbient(s, ambientDiffuse);
#endif

	g_ambientRaw = ambientDiffuse;
	ambientDiffuse *= sceneparam.ambientLightMult;

	// Legacy: the hemisphere, with HemEnv's env cubemaps
	vec3 familyIndirect;
	if (FamilyIndirectLight(s, ambientDiffuse, familyIndirect))
		return familyIndirect;

	// PBR model
	float envMip = min(6.0, -(1.0 - s.roughness) * 6.5 + 6.5);
	vec3 reflectVec = reflect(-s.V, s.N);
	vec3 ambientSpec;

	if (MapLighting())
	{
		// The hemisphere stands in for the map's environment maps, which aren't loaded, with the GPARAM's
		// color conversion of them: towards grey by the saturation, then scaled
		ambientSpec = Hemisphere(reflectVec);
		float luminance = dot(ambientSpec, vec3(0.299, 0.587, 0.114));
		ambientSpec = mix(vec3(luminance), ambientSpec, sceneparam.envMapSaturate) * sceneparam.envMapScale.rgb;
	}
	else
	{
		ambientSpec = textureLod(
			samplerCube(globalTexturesCube[nonuniformEXT(CubeTextureIndex(sceneparam.envmap))], linearSampler),
			vec3(reflectVec * vec3(1, 1, -1)), envMip).xyz;
	}

	ambientSpec *= sceneparam.ambientLightMult * reflectionScale;

	float NdotV = max(abs(clamp(dot(s.V, s.N), 0.0, 1.0)), Epsilon);
	float gloss = 1.0 - s.roughness;
	vec3 aF = pow(1.0 - NdotV, 5.0) * gloss * gloss * (1.0 - s.F0) + s.F0;

	vec3 indirectDiffuse = s.diffuse * ambientDiffuse * (1.0 - s.F0);
	g_indirectDiffuse = indirectDiffuse;
	vec3 indirectSpecular = ambientSpec * aF;
	float reflectionThing = clamp(dot(reflectVec, s.N) + 1.0, 0.0, 1.0);
	indirectSpecular *= reflectionThing * reflectionThing;
	g_indirectSpecular = indirectSpecular;

	return indirectDiffuse + indirectSpecular;
}

// ---------------------------------------------------------------------------------------------
// Water
// ---------------------------------------------------------------------------------------------

// How deep water is taken to be where the scene behind it can't be read, in meters
#define WATER_ASSUMED_DEPTH 2.0
#define WATER_OPAQUE_DEPTH 10000.0

// The share of the light that scattering sends back up: the shaders' 1 / (4 pi), times the pi lighting leaves out here
#define WATER_SCATTER_PHASE 0.25

// ---------------------------------------------------------------------------------------------
// Fog on transparent draws
// ---------------------------------------------------------------------------------------------

// The volumetric fog between the camera and this transparent pixel, as VolumetricFog.frag finds it for the opaque
// scene: the froxel volume at the pixel's own depth, and past the volume's far depth the same fog marched out to the
// pixel. rgb: light scattered towards the camera, a: the share of the pixel let through.

float FogDensity(float y)
{
	float height = clamp(-sceneparam.fogDensity.z * (y - sceneparam.fogDensity.w), -80.0, 80.0);
	return clamp(sceneparam.fogDensity.x + sceneparam.fogDensity.y * exp(height), 0.0, 4.0);
}

float FogPhase(float cosAngle, float g)
{
	float gg = g * g;
	float peak = (1.0 - gg) / pow(max(1.0 - g, 1e-3), 3.0);
	return (1.0 - gg) / pow(max(1.0 + gg - 2.0 * g * cosAngle, 1e-6), 1.5) / peak;
}

float FogHeightAttenuation(float y, float attenuation)
{
	return exp(-max(attenuation, 0.0) * max(y - sceneparam.fogDensity.w, 0.0));
}

#define FOG_FAR_STEPS 8

vec4 FogAtPixel(vec3 worldPos)
{
	uint index = sceneparam.fogVolumeTexture;
	if (index == 0u || index >= 2048u)
		return vec4(0.0, 0.0, 0.0, 1.0);

	float depth = abs((sceneparam.view * vec4(worldPos, 1.0)).z);
	float far = sceneparam.fogRange.x;
	float slices = max(sceneparam.fogSlices, 1.0);

	// The volume at min(depth, far): slice i holds the fog up to its far side, faded in from the camera before the
	// first. The sampler wraps, so the coordinates are kept half a texel inside.
	float s = log(max(min(depth, far), sceneparam.fogNear) / sceneparam.fogNear) / max(sceneparam.fogLogRatio, 1e-6) * slices;
	float sliceIndex = clamp(s - 1.0, 0.0, slices - 1.0);

	vec3 size = vec3(textureSize(sampler3D(globalTexturesVolume[nonuniformEXT(VolumeTextureIndex(index))], linearSampler), 0));
	vec3 uvw = vec3(gl_FragCoord.xy / max(sceneparam.fogRange.zw, vec2(1.0)), (sliceIndex + 0.5) / slices);
	uvw = clamp(uvw, 0.5 / size, 1.0 - 0.5 / size);

	vec4 fog = textureLod(sampler3D(globalTexturesVolume[nonuniformEXT(VolumeTextureIndex(index))], linearSampler), uvw, 0.0);
	fog = s < 1.0 ? mix(vec4(0.0, 0.0, 0.0, 1.0), fog, clamp(s, 0.0, 1.0)) : fog;

	// With EnableAnalyticalFog, marched on from the far depth to the pixel, lit by the sky and the unshadowed sun
	float end = sceneparam.fogRange.y;
	if (end > far && depth > far)
	{
		vec3 eye = sceneparam.eye.xyz;
		vec3 toPixel = worldPos - eye;
		vec3 rayDir = normalize(toPixel);
		float rayScale = length(toPixel) / max(depth, 1e-4);

		vec3 sunTravel = dot(sceneparam.fogSun.xyz, sceneparam.fogSun.xyz) > 1e-10
			? normalize(sceneparam.fogSun.xyz) : vec3(0.0, -1.0, 0.0);
		vec3 sunColor = mix(sceneparam.fogOpposite.rgb, sceneparam.fogDirect.rgb,
			FogPhase(dot(rayDir, -sunTravel), sceneparam.fogOpposite.w));

		float to = min(depth, end);
		float stepDepth = (to - far) / float(FOG_FAR_STEPS);
		vec3 scattered = vec3(0.0);
		float transmittance = 1.0;

		for (int i = 0; i < FOG_FAR_STEPS; i++)
		{
			float d = far + (float(i) + 0.5) * stepDepth;
			vec3 p = eye + toPixel * (d / max(depth, 1e-4));
			float density = FogDensity(p.y);

			vec3 light = sceneparam.fogSky.rgb * FogHeightAttenuation(p.y, sceneparam.fogSky.w) +
				sunColor * FogHeightAttenuation(p.y, sceneparam.fogDirect.w);

			float extinction = density * (1.0 + sceneparam.fogExtinction.x);
			float stepTransmittance = exp(-extinction * stepDepth * rayScale);
			scattered += transmittance * light * density * (1.0 - stepTransmittance) / max(extinction, 1e-6);
			transmittance *= stepTransmittance;
		}

		fog = vec4(fog.rgb + fog.a * scattered, fog.a * transmittance);
	}

	return fog;
}

bool IsWater()
{
	return c_surface == SURFACE_WATER && HasFeature(FEATURE_WATER);
}

// A texture's values as stored, where the sampler decoded them as sRGB: the older games' shaders read their
// textures as data and decode colors themselves
vec3 StoredFromSrgb(vec3 c)
{
	return mix(c * 12.92, 1.055 * pow(max(c, vec3(0.0)), vec3(1.0 / 2.4)) - 0.055, step(vec3(0.0031308), c));
}

// A height as DS1R's FRPG_Snow_HeightMap and FRPG_Water_HeightMap draw it into the game's screen space target: the
// average of the height texture's RGB (as stored) at three tilings, each moving, weighed and summed, at the first UV
// set moved by offset. A material without the texture is at full height
float LayeredHeight(vec2 offset)
{
	uint tex = MaterialValue(ROW_NORMAL, 2);
	if (tex == 1u)
	{
		return 1.0;
	}

	layeredHeightData h = layeredheightdata[g_mat + 12u];
	vec2 scrolls[3] = vec2[3](unpackHalf2x16(floatBitsToUint(h.tiling.w)), unpackHalf2x16(floatBitsToUint(h.blend.w)),
		unpackHalf2x16(floatBitsToUint(h.extra.x)));
	float time = HasFeature(FEATURE_UV_SCROLL) ? sceneparam.materialTime : 0.0;

	float height = 0.0;
	for (int i = 0; i < 3; i++)
	{
		if (h.blend[i] != 0.0)
		{
			float tiling = h.tiling[i];
			vec2 uv = (g_uv[0] + offset) * tiling + scrolls[i] * time;
			vec3 rgb = StoredFromSrgb(textureGrad(
				sampler2D(globalTextures[nonuniformEXT(TextureIndex(tex))], anisoLinearSampler),
				uv, g_dx[0] * tiling, g_dy[0] * tiling).rgb);
			height += (rgb.r + rgb.g + rgb.b) / 3.0 * h.blend[i];
		}
	}

	return height;
}

bool IsReflectWater()
{
	return c_surface == SURFACE_REFLECT_WATER && HasFeature(FEATURE_WATER);
}

// DS1R's water's waves: the slope of its height × g_WaterWaveHeight, bending the mesh's own normal. The game finds the
// slope between screen space samples of its height target; here it is the height's slope over the UVs, carried onto
// the surface by its screen derivatives (a surface gradient)
vec3 ReflectWaterNormal()
{
	const float delta = 1.0 / 1024.0;
	float h = LayeredHeight(vec2(0.0));
	vec2 slopeUv = vec2(LayeredHeight(vec2(delta, 0.0)) - h, LayeredHeight(vec2(0.0, delta)) - h) / delta;
	slopeUv *= reflectwaterdata[g_mat + 11u].fresnelColor.w;

	vec3 N = normalize(fsin_worldToTangent[2]);
	vec3 dPdx = dFdx(fsin_worldpos);
	vec3 dPdy = dFdy(fsin_worldpos);
	float dHdx = dot(slopeUv, dFdx(g_uv[0]));
	float dHdy = dot(slopeUv, dFdy(g_uv[0]));

	vec3 r1 = cross(dPdy, N);
	vec3 r2 = cross(N, dPdx);
	float det = dot(dPdx, r1);
	if (abs(det) < 1e-12)
	{
		return N;
	}

	vec3 gradient = (dHdx * r1 + dHdy * r2) / det;
	return normalize(N - gradient);
}

// DS1R's water's color and alpha (FRPG_Water_Reflect, FRPG_Water_Env): the scene behind takes on the water's color by
// vertex alpha × its alpha, then the reflection (and the sun's highlight) covers that by the fresnel. Blending does
// the scene's share, so what is left is put in the color and alpha. The vertex alpha also fades it in from the edge
vec4 ReflectWaterColor(Surface s, vec3 reflection)
{
	reflectWaterData w = reflectwaterdata[g_mat + 11u];
	float fadeBegin = max(layeredheightdata[g_mat + 12u].extra.y, 1e-4);

	float NdotV = max(dot(s.N, s.V), 0.0);
	float p = pow(max(1.0 - NdotV, 0.0), w.fresnel.x);
	float fresnel = clamp((p + w.fresnel.y * (1.0 - p)) * w.fresnel.z, 0.0, 1.0);

	vec3 R = reflect(-s.V, s.N);
	vec4 sun = SunSpecColor();
	vec3 highlight = pow(max(dot(R, -SunTravel()), 0.0), w.fresnel.w) * sun.rgb * sun.a *
		sceneparam.directLightMult * sceneparam.sceneBrightness;

	float tint = clamp(fsin_color.a * w.color.a, 0.0, 1.0);
	vec3 color = (1.0 - fresnel) * tint * w.color.rgb * sceneparam.sceneBrightness +
		fresnel * reflection * w.fresnelColor.rgb + highlight;
	color *= fsin_color.rgb;

	float alpha = 1.0 - (1.0 - tint) * (1.0 - fresnel);
	float edge = clamp(min(fsin_color.a, fadeBegin) / fadeBegin, 0.0, 1.0);

	return vec4(color / max(alpha, 1e-4), alpha * edge);
}

// DS1R's FRPG_Snow (MaterialResolvedSnow): a plain surface of the snow's color, with a finer normal, covers the
// material's own where the vertex alpha times the snow's height rises above the start
void SnowCover(inout vec3 albedo, inout vec3 F0, inout float roughness, inout vec3 normal)
{
	snowData snow = snowdata[g_mat + 11u];
	float cover = clamp((fsin_color.a * LayeredHeight(vec2(0.0)) - snow.surface.z) * snow.surface.w, 0.0, 1.0);
	if (cover <= 0.0)
	{
		return;
	}

	vec2 detail = vec2(0.0);
	uint tex = MaterialValue(ROW_NORMAL, 1);
	if (tex != 1u)
	{
		detail = (SampleAt(tex, 0, snow.detail.xy, vec2(0.0)).xy * 2.0 - 1.0) * snow.detail.z;
	}

	vec3 snowNormal = normalize(fsin_worldToTangent * normalize(vec3(detail, 1.0)));
	float metal = snow.surface.x;

	albedo = mix(albedo, snow.color.rgb * (1.0 - metal), cover);
	F0 = mix(F0, mix(vec3(snow.surface.y), snow.color.rgb, metal), cover);
	roughness = mix(roughness, snow.color.w, cover);
	normal = normalize(mix(normal, snowNormal, cover));
}

// The finer ripples, on top of the first normal, whose blue bends them. Only the first normal's scroll is in its row
vec2 WaterRipples(float height)
{
	waterDetailData water = waterdetaildata[g_mat + 11u];

	vec2 scroll = HasFeature(FEATURE_UV_SCROLL) ? water.tiling.zw * sceneparam.materialTime : vec2(0.0);
	vec2 uv = (g_uv[0] + scroll + water.bend.xy * clamp(height, 0.0, 1.0)) * water.tiling.xy;

	vec2 ripple = textureGrad(
		sampler2D(globalTextures[nonuniformEXT(TextureIndex(MaterialValue(ROW_NORMAL, 1)))], anisoLinearSampler),
		uv, g_dx[0] * water.tiling.xy, g_dy[0] * water.tiling.xy).xy;

	return (ripple - 0.5) * water.bend.z;
}

// Distance from the camera along its axis of a value in the depth buffer
float ViewDepth(float depth)
{
	mat4 projection = sceneparam.projection;

	// Orthographic cameras keep w at 1. Their slab reaches behind the camera, so the depth is signed there, which
	// keeps differences between two depths right
	if (abs(projection[2][3]) < 1e-6)
	{
		return (depth - projection[3][2]) / projection[2][2];
	}

	return abs(projection[3][2] / (depth * projection[2][3] - projection[2][2]));
}

// How much water the view passes through before it reaches the scene. Only transparent
// draws can ask, as the depth is copied after everything opaque has been drawn
float WaterThickness()
{
	if (!c_transparent)
	{
		return WATER_OPAQUE_DEPTH;
	}

	if (sceneparam.sceneDepthTexture == 0u)
	{
		return WATER_ASSUMED_DEPTH;
	}

	// Kept within the texture bound, which can be the 1x1 default or an older, smaller copy, see ShadowCompare
	ivec2 size = textureSize(
		sampler2D(globalTextures[nonuniformEXT(TextureIndex(sceneparam.sceneDepthTexture))], linearSampler), 0);
	float stored = texelFetch(
		sampler2D(globalTextures[nonuniformEXT(TextureIndex(sceneparam.sceneDepthTexture))], linearSampler),
		clamp(ivec2(gl_FragCoord.xy), ivec2(0), size - 1), 0).r;

	return max(ViewDepth(stored) - ViewDepth(gl_FragCoord.z), 0.0);
}

// The color and alpha of water, from what its surface reflects. Blending can only let the same amount of each color
// through, so the amount of the color that gets through the least is left to it, and the rest of what gets
// through is added here. That can't know what is behind the water, so it takes the sky's light to be close enough
vec4 WaterVolume(Surface s, vec3 reflection, float thickness)
{
	waterDetailData detail = waterdetaildata[g_mat + 11u];
	waterVolumeData volume = watervolumedata[g_mat + 12u];

	vec3 scatter = volume.scatter.rgb;
	vec3 extinction = scatter + volume.absorption.rgb;
	vec3 transmitted = exp(-extinction * thickness);

	float NdotV = clamp(dot(s.N, s.V), 0.0, 1.0);
	float fresnel = 0.02 + 0.98 * pow(1.0 - NdotV, 5.0);

	vec3 sky = AmbientBase(s.N) * sceneparam.ambientLightMult * sceneparam.indirectLightMult;

	vec3 sunDir = SunTravel();
	vec4 sunColor = SunColor();
	vec3 sun = sunColor.rgb * sunColor.a * sceneparam.directLightMult
		* clamp(dot(s.N, -sunDir), 0.0, 1.0);

	vec3 light = (sky + sun) * sceneparam.sceneBrightness;

	vec3 albedo = detail.tint.rgb * scatter / max(extinction, vec3(1e-4));
	vec3 scattered = albedo * light * WATER_SCATTER_PHASE * (1.0 - transmitted);

	vec3 through = transmitted * (1.0 - fresnel);
	float blended = min(through.r, min(through.g, through.b));

	vec3 color = reflection + scattered * (1.0 - fresnel) + (through - blended) * sky * sceneparam.sceneBrightness;

	float alpha = max(1.0 - blended, 0.001);

	return vec4(color / alpha, alpha);
}

// Water thins out to nothing where it meets the shore
float WaterEdge(float thickness)
{
	return clamp(thickness * watervolumedata[g_mat + 12u].scatter.w, 0.0, 1.0);
}

// 4x4 Bayer ordered dither, from 0 up to 1
float OrderedDither()
{
	mat4 bayerMatrix = mat4(
		 0.0/16.0,  8.0/16.0,  2.0/16.0, 10.0/16.0,
		12.0/16.0,  4.0/16.0, 14.0/16.0,  6.0/16.0,
		 3.0/16.0, 11.0/16.0,  1.0/16.0,  9.0/16.0,
		15.0/16.0,  7.0/16.0, 13.0/16.0,  5.0/16.0
	);

	ivec2 pixelCoord = ivec2(gl_FragCoord.xy) % 4;
	return bayerMatrix[pixelCoord.x][pixelCoord.y];
}

bool IsFur()
{
	return c_surface == SURFACE_FUR && HasFeature(FEATURE_FUR);
}

// 1 if the shadow map texel is no nearer the sun than depth, kept within the cascade's square of the map
// Also kept within the texture's size, passed in as the callers query it once (the index is the same for the whole
// draw, so it needs no nonuniformEXT). The slot can hold the 1x1 default until the map's descriptor is written, and
// fetching outside an image reads past it, which loses the device.
float ShadowCompare(ivec2 texel, ivec2 low, ivec2 high, ivec2 size, float depth)
{
	texel = clamp(clamp(texel, low, high), ivec2(0), size - 1);
	float stored = texelFetch(sampler2D(globalTextures[TextureIndex(sceneparam.shadowTexture)], linearSampler),
		texel, 0).r;

	return depth >= stored ? 1.0 : 0.0;
}

// 1 if the rain map's texel is no higher than depth: nothing above the point. last: the last texel that may be read,
// within both the map and the texture, see ShadowCompare
float RainCompare(ivec2 texel, ivec2 last, float depth)
{
	texel = clamp(texel, ivec2(0), last);
	float stored = texelFetch(sampler2D(globalTextures[TextureIndex(sceneparam.rainTexture)], linearSampler),
		texel, 0).r;

	return depth >= stored ? 1.0 : 0.0;
}

// How much rain reaches a point, from 0 under cover to 1 in the open, from the scene's depth seen from above (see
// RainOcclusion.cs). The point is moved out along its face by a texel and a half, so a wall reads the ground in front of
// it rather than its own top, and half a meter up, plus more on slopes, so a surface doesn't cover itself. Filtered over
// 2x2 texels, and faded to 1 (open) over the last tenth of the square, past which nothing is known.
float RainExposure(vec3 worldPos, vec3 faceNormal)
{
	if (sceneparam.rainTexture == 0u)
	{
		return 1.0;
	}

	vec3 offsetPos = worldPos + faceNormal * sceneparam.rainTexelSize * 1.5;
	vec3 map = (sceneparam.rainMatrix * vec4(offsetPos, 1.0)).xyz;
	float edge = max(abs(map.x), abs(map.y));

	// Outside the square, or above or below the height it covers
	if (edge >= 1.0 || map.z > 1.0 || map.z < 0.0)
	{
		return 1.0;
	}

	float up = clamp(faceNormal.y, 0.0, 1.0);
	float slope = clamp(sqrt(1.0 - up * up) / max(up, 0.05), 0.0, 8.0);
	float depth = map.z + (0.5 + sceneparam.rainTexelSize * slope) * sceneparam.rainDepthScale;

	vec2 coord = (map.xy * 0.5 + 0.5) * sceneparam.rainMapSize - 0.5;
	ivec2 base = ivec2(floor(coord));
	vec2 f = coord - vec2(base);

	ivec2 size = textureSize(sampler2D(globalTextures[TextureIndex(sceneparam.rainTexture)], linearSampler), 0);
	ivec2 last = min(ivec2(int(sceneparam.rainMapSize) - 1), size - 1);

	float exposed = mix(
		mix(RainCompare(base, last, depth), RainCompare(base + ivec2(1, 0), last, depth), f.x),
		mix(RainCompare(base + ivec2(0, 1), last, depth), RainCompare(base + ivec2(1, 1), last, depth), f.x),
		f.y);

	return mix(exposed, 1.0, smoothstep(0.9, 1.0, edge));
}

// How lit a point is in one cascade, from 0 in shadow to 1. Filtered over a 3x3 texel tent, made of 4x4 fetches
// weighted by where the point falls between texels, so the edges are smooth however the camera moves.
float SampleCascade(int cascade, vec3 worldPos, float bias)
{
	vec4 clip = sceneparam.shadowMatrices[cascade] * vec4(worldPos, 1.0);
	vec3 ndc = clip.xyz / clip.w;

	// Outside the cascade, or past where it reaches towards the sun, nothing is known to shade the point
	if (any(greaterThan(abs(ndc.xy), vec2(1.0))) || ndc.z > 1.0)
	{
		return 1.0;
	}

	int size = int(sceneparam.shadowMapSize) / 2;
	ivec2 low = ivec2(cascade % 2, cascade / 2) * size;
	ivec2 high = low + size - 1;

	vec2 coord = (ndc.xy * 0.5 + 0.5) * float(size) + vec2(low) - 0.5;
	ivec2 base = ivec2(floor(coord));
	vec2 f = coord - vec2(base);

	float wx[4] = float[](1.0 - f.x, 1.0, 1.0, f.x);
	float wy[4] = float[](1.0 - f.y, 1.0, 1.0, f.y);
	float depth = ndc.z + bias;
	float lit = 0.0;

	ivec2 mapSize = textureSize(sampler2D(globalTextures[TextureIndex(sceneparam.shadowTexture)], pointClampSampler), 0);

	// The 4x4 texels from base - 1, as four gathers of 2x2 when they all lie inside the cascade's square (and so the
	// texture): the same texels and weights as the fetches below, a quarter of the reads. A gather at the corner its
	// four texels share returns them as w (0, 0), z (1, 0), x (0, 1), y (1, 1).
	if (all(greaterThanEqual(base - 1, low)) && all(lessThanEqual(base + 2, high)) && all(lessThan(high, mapSize)))
	{
		vec2 texelSize = 1.0 / vec2(mapSize);

		for (int by = 0; by < 2; by++)
		{
			for (int bx = 0; bx < 2; bx++)
			{
				ivec2 corner = base + ivec2(bx * 2, by * 2);
				vec4 stored = textureGather(sampler2D(globalTextures[TextureIndex(sceneparam.shadowTexture)],
					pointClampSampler), vec2(corner) * texelSize, 0);

				int x = bx * 2;
				int y = by * 2;
				lit += wx[x] * wy[y] * step(stored.w, depth) + wx[x + 1] * wy[y] * step(stored.z, depth) +
					wx[x] * wy[y + 1] * step(stored.x, depth) + wx[x + 1] * wy[y + 1] * step(stored.y, depth);
			}
		}

		return lit / 9.0;
	}

	for (int y = 0; y < 4; y++)
	{
		for (int x = 0; x < 4; x++)
		{
			lit += wx[x] * wy[y] * ShadowCompare(base + ivec2(x - 1, y - 1), low, high, mapSize, depth);
		}
	}

	return lit / 9.0;
}

// The point in one cascade, moved off its surface by the GPARAM's bias, here in texels of the cascade: the depth bias
// along the normal, and the slope scaled bias towards the sun, more where the sun grazes the surface
float ShadowInCascade(int cascade, vec3 worldPos, vec3 geometryNormal, float slope)
{
	float texel = sceneparam.shadowTexelSizes[cascade];
	vec3 offsetPos = worldPos + geometryNormal * texel * 0.5 * sceneparam.shadowDepthBias;
	float bias = texel * 0.5 * sceneparam.shadowSlopeBias * slope * sceneparam.shadowDepthScales[cascade];

	return SampleCascade(cascade, offsetPos, bias);
}

// How much of the sun reaches a point, from 1 - shadowStrength in shadow to 1. sunTravel is the direction the
// sun's light travels in; geometryNormal faces the side being drawn.
float SunShadow(vec3 worldPos, vec3 geometryNormal, vec3 sunTravel)
{
	if (sceneparam.shadowTexture == 0u || sceneparam.shadowCascadeCount == 0u || (fsin_flags & INSTANCE_NO_SHADOW) != 0u)
	{
		return 1.0;
	}

	float viewDepth = (sceneparam.view * vec4(worldPos, 1.0)).z;

	if (viewDepth >= sceneparam.shadowFadeEnd)
	{
		return 1.0;
	}

	int count = int(min(sceneparam.shadowCascadeCount, 4u));
	int cascade = count - 1;

	for (int i = 0; i < count; i++)
	{
		if (viewDepth < sceneparam.shadowSplits[i])
		{
			cascade = i;
			break;
		}
	}

	float NdotL = clamp(dot(geometryNormal, -sunTravel), 0.0, 1.0);
	float slope = clamp(sqrt(1.0 - NdotL * NdotL) / max(NdotL, 0.05), 0.0, 8.0);

	float lit = ShadowInCascade(cascade, worldPos, geometryNormal, slope);

	// The end of each cascade's range blends into the next, so the change in detail doesn't show as a line
	if (cascade + 1 < count && sceneparam.shadowCascadeFade > 0.0)
	{
		float start = cascade > 0 ? sceneparam.shadowSplits[cascade - 1] : 0.0;
		float end = sceneparam.shadowSplits[cascade];
		float blendStart = end - (end - start) * sceneparam.shadowCascadeFade;

		if (viewDepth > blendStart)
		{
			float next = ShadowInCascade(cascade + 1, worldPos, geometryNormal, slope);
			lit = mix(lit, next, clamp((viewDepth - blendStart) / max(end - blendStart, 1e-4), 0.0, 1.0));
		}
	}

	lit = mix(lit, 1.0, smoothstep(sceneparam.shadowFadeStart, sceneparam.shadowFadeEnd, viewDepth));

	return mix(1.0, lit, sceneparam.shadowStrength);
}

// The lighting debug view values that draw Editor mode, see SceneParam.LightingDebugView and RenderMode. Both light
// the whole surface by the view's sun and the environment map, without shadows or the light loops; they draw the
// same, EDITOR_SURFACE being what Texturing (Normal) sends.
#define LIGHTING_VIEW_EDITOR 4u
#define LIGHTING_VIEW_EDITOR_SURFACE 5u
// The material oracle: the mesh drawn in UV space with a fixed frame (FlverShader.vert), writing its material's values
// instead of light. Only set by the --material-oracle run (MaterialOracleTool)
#define LIGHTING_VIEW_ORACLE 6u

#ifdef MATERIAL_DEFORM
// AC6's energy effects (c_surface 6, P[LaserBlade]_001: laser blades, energy wings, thrusters), entries 4 to 9 after the
// material (MaterialLaser), read as 18 vec4s. Its vertices are swelled by FlverShader.vert's DeformLaser.
// See Claude/Documentation/Rendering.md (Per-game material and model fixes)
vec4 LaserVec(uint i)
{
	return paintdata[g_mat + 4u + i / 3u].v[i % 3u];
}

uvec4 LaserBits(uint i)
{
	return paintbits[g_mat + 4u + i / 3u].v[i % 3u];
}

#define LASER_RIM 1u
#define LASER_EXTRA 2u

// The derivatives of the first UV set, taken where control flow is uniform
vec2 g_laserDx;
vec2 g_laserDy;

// One texture of an energy effect at uv, tiled: black until it loads, and as stored where the GPU decoded it as sRGB
// (MaterialLaser.SrgbShift). scale is what uv was scaled by, for the derivatives
vec4 LaserTexture(uint packedTex, bool high, uint srgbBit, vec2 uv, vec2 tiling, float scale)
{
	uint tex = high ? packedTex >> 16u : packedTex & 0xFFFFu;
	if (tex == 0u)
	{
		return vec4(0.0);
	}

	vec4 c = textureGrad(sampler2D(globalTextures[nonuniformEXT(TextureIndex(tex))], anisoLinearSampler),
		uv * tiling, g_laserDx * scale * tiling, g_laserDy * scale * tiling);

	if ((LaserBits(0u).w & (1u << srgbBit)) != 0u)
	{
		c.rgb = StoredFromSrgb(c.rgb);
	}

	return c;
}

// The game samples its flowing textures twice, a distortion apart at two phases half a cycle apart, and fades between
// them, so the distortion never jumps back
vec4 LaserFlowing(uint packedTex, bool high, uint srgbBit, vec2 uv, vec2 tiling, float scale, vec2 off1, vec2 off2, float b)
{
	return mix(LaserTexture(packedTex, high, srgbBit, uv + off1, tiling, scale),
		LaserTexture(packedTex, high, srgbBit, uv + off2, tiling, scale), b);
}

// The light (rgb) and the alpha of an energy effect, as P[LaserBlade]_001's forward pixel shader makes them. The
// additive blend (SrcAlpha, One) is the game's g_BlendMode 4. The game divides by the scene's exposure, which the
// other glows here leave out as well
vec4 LaserSurface(vec3 viewVec)
{
	uvec4 bits = LaserBits(0u); // edge | core, distort | flow, mask | extra, flags
	vec4 tilingEdgeCore = LaserVec(1u);
	vec4 tilingDistortFlow = LaserVec(2u);
	vec4 tilingMaskExtra = LaserVec(3u);
	vec4 core = LaserVec(4u);   // w: intensity
	vec4 edge = LaserVec(5u);   // w: speed
	vec4 flow = LaserVec(6u);   // w: flow strength
	vec4 extra = LaserVec(7u);  // w: the edge's share of the alpha curve with the extra texture
	vec4 rim = LaserVec(8u);    // w: rim base
	vec4 vertexColor = LaserVec(9u); // w: rim gain
	vec4 v0 = LaserVec(10u);    // pulse floor, pulse offset, pulse rate, distortion strength
	vec4 v1 = LaserVec(11u);    // distortion rate, facing power, facing offset, edge offset
	vec4 v2 = LaserVec(12u);    // edge power, fade near, fade far, soft depth
	vec4 v3 = LaserVec(13u);    // opacity, cutoff, curve middle, curve contrast
	vec4 v4 = LaserVec(14u);    // curve gain, rim power, rim offset
	vec4 scrollMaskEdge = LaserVec(15u);
	vec4 scrollCoreDistort = LaserVec(16u);
	vec4 scrollFlowExtra = LaserVec(17u);
	bool withExtra = (bits.w & LASER_EXTRA) != 0u;

	float time = HasFeature(FEATURE_UV_SCROLL) ? sceneparam.materialTime : 0.0;
	float t = edge.w * time;
	vec2 uv = fsin_texcoord;
	float scale = fsin_laser.w;
	vec2 scaled = uv * scale;

	// The distortion, by a texture scrolled by time alone, applied at two phases
	vec4 distortion = LaserTexture(bits.y, false, 4u, uv + scrollCoreDistort.zw * time, tilingDistortFlow.xy, 1.0);
	float phase = fract(2.0 * time * v1.x);
	float phase2 = fract(2.0 * time * v1.x + 0.5);
	vec2 offset = vec2(-v0.w * (distortion.x * 0.5 - 0.25), (distortion.y * 0.5 - 0.25) * v0.w);
	vec2 off1 = offset * phase;
	vec2 off2 = offset * phase2;
	float b = abs(phase * 2.0 - 1.0);

	vec4 coreTex = LaserFlowing(bits.x, true, 3u, scaled + t * scrollCoreDistort.xy, tilingEdgeCore.zw, scale, off1, off2, b);
	vec4 edgeTex = LaserFlowing(bits.x, false, 2u, uv + t * scrollMaskEdge.zw, tilingEdgeCore.xy, 1.0, off1, off2, b);
	vec3 extraColor = withExtra
		? LaserFlowing(bits.z, true, 7u, scaled + t * scrollFlowExtra.zw, tilingMaskExtra.zw, scale, off1, off2, b).rgb * extra.rgb
		: vec3(0.0);

	// How solid it is: the core (and with the extra texture, the edge) through a contrast curve set by the vertex alpha
	float a = (withExtra ? edgeTex.x * extra.w + extraColor.x * coreTex.x : coreTex.x) * v4.x;
	float c = fsin_color.a;
	float upper = c < 0.5 ? 0.0 : 1.0;
	float k = v3.w * ((2.0 * c * (1.0 - upper) * a - 0.5) + (1.0 - 2.0 * (1.0 - c) * (1.0 - a)) * upper);
	k = clamp(v3.z + k * (k > 0.0 ? v3.z : 1.0 - v3.z), 0.0, 1.0);

	// Faded by distance, by the angle of view at its edges and face on, and where it meets the scene
	vec3 N = normalize(fsin_worldToTangent[2]) * (gl_FrontFacing ? 1.0 : -1.0);
	float facing = dot(viewVec, N);
	float fade = clamp((distance(sceneparam.eye.xyz, fsin_worldpos) - v2.y) / max(v2.z - v2.y, 0.01), 0.0, 1.0);
	float shown = k * k * fade * (3.0 - 2.0 * k)
		* PaintPow(1.0 - clamp(facing - v1.w, 0.0, 1.0), max(v2.x, 0.001))
		* (1.0 - PaintPow(1.0 - clamp(facing - v1.z, 0.0, 1.0), max(v1.y, 0.001)));

	// With no copy of the scene's depth nothing is known to be in front, so nothing fades
	float soft = 0.0;
	if (c_transparent && sceneparam.sceneDepthTexture != 0u)
	{
		soft = clamp(1.0 - clamp(WaterThickness() / v2.w, 0.0, 1.0), 0.0, 1.0);
	}
	float coverage = (shown - soft * soft * (3.0 - 2.0 * soft) * shown) * (fsin_vertexBlend.w < v3.y ? 1.0 : 0.0) * v3.x;

	// The colour: the core, lerped to the edge by TEXCOORD3 and to the vertex colour by TEXCOORD1, then the pulsing
	// flow over it where the mask is
	vec3 color = mix(core.rgb * coreTex.rgb, edge.rgb * edgeTex.rgb, fsin_laser.xyz) + extraColor;
	color = mix(color, vertexColor.rgb, fsin_vertexBlend.xyz);

	float pulseWave = clamp(abs(fract(v0.z * time) * 2.0 - 1.0), 0.0, 1.0);
	float pulse = clamp((pulseWave * pulseWave * (3.0 - 2.0 * pulseWave) - v0.x) / max(1.0 - v0.x, 0.001), 0.0, 1.0) - v0.y;
	vec3 flowTex = LaserFlowing(bits.y, true, 5u, uv + t * scrollFlowExtra.xy, tilingDistortFlow.zw, 1.0, off1, off2, b).rgb;
	float mask = LaserFlowing(bits.z, false, 6u, scaled + t * scrollMaskEdge.xy, tilingMaskExtra.xy, scale, off1, off2, b).r;
	color += mask * flow.w * (flowTex * flow.rgb * pulse - color);

	// The alpha takes the red of the colour, before the rim
	float alpha = clamp(coverage * color.r, 0.0, 1.0);

	if ((bits.w & LASER_RIM) != 0u)
	{
		float rimShare = PaintPow(1.0 - clamp(facing - v4.z, 0.0, 1.0), max(v4.y, 0.001));
		color += rim.w + rimShare * (vertexColor.w * rim.rgb - rim.w);
	}

	return vec4(max(color * core.w * sceneparam.emissiveMapMult, vec3(0.0)), alpha);
}
#endif

// The end of every pixel: the selection tint, the fog on transparents, the display curve and the outputs.
// litColor already has the glow added; the indirect outputs are from g_indirectDiffuse and g_indirectSpecular.
void WritePixel(vec3 litColor, float alpha, vec3 glow, vec3 N, float roughness, float F0max, float wireCoverage)
{
#ifdef SELECTED
	if (sceneparam.EnableTinting == 1)
	{
		vec3 tint = sceneparam.selectionColor.rgb;
		float strength = sceneparam.selectionColor.a;
		litColor = mix(litColor, litColor * tint, strength);
	}
#endif

	// Transparents are drawn over the fogged scene, so they fog themselves to their own depth. Alpha blending
	// lets the fog's light through by the alpha, as the scene behind has it; an additive or subtractive one only
	// dims, as its light would be added again on each layer.
	if (c_transparent && c_linearOutput && sceneparam.fogVolumeTexture != 0u)
	{
		vec4 fog = FogAtPixel(fsin_worldpos);
		litColor = max(litColor, vec3(0.0)) * fog.a + (c_blending == BLENDING_ALPHA ? fog.rgb : vec3(0.0));
	}

	vec3 finalColor = sqrt(max(litColor, vec3(0.0)));

#ifdef FOCUS
	finalColor = mix(vec3(dot(finalColor, vec3(0.299, 0.587, 0.114))), vec3(0.5), 0.5);
#endif

#ifdef WIREFRAME
	// In display color, as the lines' color is given
	finalColor = WireframeOver(finalColor, WireframeLineColor(), wireCoverage);
#endif

	// In the HDR target the tone map applies the square root, so it is undone: what is left is linear light, kept
	// above 1 for the tone map to bring down
	if (c_linearOutput)
	{
		finalColor *= finalColor;
	}

	// A fading instance (a character's SetOpacityKeyframe) is drawn blended, so its alpha takes the fade
	alpha *= 1.0 - uintBitsToFloat(fsin_lightingSet.y);

	fsout_color = vec4(finalColor, alpha);

	// Unlit surfaces take no ambient light, so ambient occlusion has nothing to take from them
	bool unlit = c_surface == SURFACE_UNLIT && HasFeature(FEATURE_UNLIT);
	fsout_surface = vec4(OctahedralEncode(N), roughness, F0max);
	fsout_indirect = vec4(unlit ? vec3(0.0) :
		max(g_indirectDiffuse, vec3(0.0)) * sceneparam.indirectLightMult * sceneparam.sceneBrightness, 1.0);
	fsout_reflection = vec4(unlit ? vec3(0.0) :
		max(g_indirectSpecular, vec3(0.0)) * sceneparam.indirectLightMult * sceneparam.sceneBrightness, 1.0);
	fsout_glow = vec4(max(glow, vec3(0.0)), 1.0);
}

void main()
{
	// Before the outline, so a clipped part loses its outline as well
	CAMERA_CLIP(fsin_worldpos);

#ifdef OUTLINE
	fsout_color = sceneparam.outlineColor;
	if (c_linearOutput)
		fsout_color.rgb *= fsout_color.rgb;
	return;
#endif

#ifdef WIREFRAME
	// Before anything that discards, as it takes derivatives
	float wireCoverage = WireframeCoverage();
#else
	float wireCoverage = 0.0;
#endif

#ifdef WIREFRAME

	// The lines alone, unlit, so what is behind the surfaces shows through between them
	if (WireframeOnly())
	{
		if (!WireframeKeeps(wireCoverage))
		{
			discard;
		}

		vec3 line = WireframeLineColor();
#ifdef FOCUS
		line = mix(vec3(dot(line, vec3(0.299, 0.587, 0.114))), vec3(0.5), 0.5);
#endif
		if (c_linearOutput)
		{
			line *= line;
		}

		// No light to speak of for the screen space effects: rough, not reflective, nothing indirect or glowing
		fsout_color = vec4(line, 1.0);
		fsout_surface = vec4(OctahedralEncode(normalize(fsin_worldToTangent[2])), 1.0, 0.0);
		fsout_indirect = vec4(0.0, 0.0, 0.0, 1.0);
		fsout_reflection = vec4(0.0, 0.0, 0.0, 1.0);
		fsout_glow = vec4(0.0, 0.0, 0.0, 1.0);
		return;
	}
#endif

	g_mat = fsin_mat;
	// The instance's own lighting set only exists under map lighting; it is 0 (the view's own) otherwise
	g_lightingSet = MapLighting() ? fsin_lightingSet.x : 0u;
	g_modelLit = ModelLit();
	g_envLit = !g_modelLit && EnvLit();

	vec3 viewVec = VIEW_DIRECTION(fsin_worldpos);

#ifdef MATERIAL_DEFORM
	// An AC6 energy effect, drawn whole by its own path: unlit light, no surface. Shown in both render modes, as the
	// other shader types are (MaterialClock.Features); Editor mode holds its time still
	if (c_surface == SURFACE_LASER && HasFeature(FEATURE_UNLIT))
	{
		g_laserDx = dFdx(fsin_texcoord);
		g_laserDy = dFdy(fsin_texcoord);

		// Casts no shadow, and has nothing for the material oracle's G-buffer (it is forward only in the game)
		if (c_shadowPass || sceneparam.lightingDebugView == LIGHTING_VIEW_ORACLE)
		{
			discard;
		}

		vec4 laser = LaserSurface(viewVec);

		if (c_picking)
		{
			ivec2 coord = ivec2(gl_FragCoord.xy - vec2(0.49, 0.49));
			UpdatePickingBuffer(coord, uint64_t(fsin_entityid), gl_FragCoord.z);
		}

		WritePixel(laser.rgb, laser.a, laser.rgb, normalize(fsin_worldToTangent[2]), 1.0, 0.0, wireCoverage);
		return;
	}
#endif

	// The shadow pass (and the depth prepass, which shares it) only needs the alpha test, and a material without one
	// (threshold 0: an alpha is never below it) keeps every pixel, so the albedo below, worked out only for that test,
	// is skipped. The threshold is read from the material each time, so an edit to it takes effect at once.
	if (c_shadowPass && shadingdata[g_mat + 1u].diffuseAlpha.w <= 0.0)
	{
		fsout_color = vec4(0.0);
		return;
	}

	vec3 sunDir = SunTravel();

	// Texture coordinates and their derivatives, taken before any branching
	g_uv[0] = fsin_texcoord;
#ifdef MATERIAL_BLEND
	g_uv[1] = fsin_texcoord2;
#else
	g_uv[1] = fsin_texcoord;
#endif

	// An eye's iris scale scales all its UVs about the centre, clamped as the game's clamp sampler does
	if (c_customize == 3)
	{
		float irisScale = customizeextradata[g_mat + 4u].a.w;
		for (int i = 0; i < 2; i++)
		{
			g_uv[i] = clamp(irisScale * (g_uv[i] - 0.5) + 0.5, 0.0, 1.0);
		}
	}

	for (int i = 0; i < 2; i++)
	{
		g_dx[i] = dFdx(g_uv[i]);
		g_dy[i] = dFdy(g_uv[i]);
	}

	// An eye's iris, below its cornea (after the derivatives, which stay the surface's)
	if (c_customize == 3)
	{
		ApplyIrisParallax(viewVec);
	}

#ifdef MATERIAL_BLEND
	ComputeLayerWeights();
	vec4 diffuseColor = SampleLayered(ROW_ALBEDO, true);
#else
	vec4 diffuseColor = SampleLayer(ROW_ALBEDO, 0);
#endif

	// A fog card (SDT's M[LandScape]_CloudFog and _GroundFog, MaterialDefinition.MaskAlpha): the texture is how much fog
	// there is, and the color is the material's alone
	if ((MaterialValue(ROW_UVSET, 2) & MATERIAL_MASK_ALPHA) != 0u)
	{
		diffuseColor = vec4(1.0, 1.0, 1.0, diffuseColor.r);
	}

	FamilyAlbedo(diffuseColor);

	// An effect's RichModel particle (InstanceData.Tint) takes the effect's colour on its albedo, as the game's
	// G-buffer shaders multiply it by the instance colour; zw are half floats (rg, ba), both 0 for no tint
	if (fsin_lightingSet.z != 0u || fsin_lightingSet.w != 0u)
	{
		vec4 tint = vec4(unpackHalf2x16(fsin_lightingSet.z), unpackHalf2x16(fsin_lightingSet.w));
		diffuseColor = clamp(diffuseColor * tint, 0.0, 1.0);
	}

	// DES's and DS1's "Col" shaders take the vertex color: their fur shells (DS1R c1200) are darkened toward the roots
	// by its color and faded out at their edges by its alpha
	if (c_vertexColor == 1 || c_vertexColor == 2)
	{
		diffuseColor.rgb *= fsin_color.rgb;
	}

	// 3: DS3's GXFlver G-buffer shaders blend by albedo.a * COLOR1.w (FlverMaterial.VertexAlphaOpacity); its color
	// isn't used (often a magenta placeholder)
	if (c_vertexColor == 2 || c_vertexColor == 3)
	{
		diffuseColor.a *= fsin_color.a;
	}

	if (c_customize != 0)
	{
		ApplyCustomize(diffuseColor);
	}

	vec4 diffuseAlpha = shadingdata[g_mat + 1u].diffuseAlpha;

#ifdef MATERIAL_BLEND
	// The shape of fur comes from its strands alone, which are as dark on average as the overlays below
	if (IsFur())
	{
		vec4 strands = SampleLayer(ROW_ALBEDO, 1);

		vec3 furColor = diffuseColor.rgb * strands.rgb * 4.55;

		// A further layer shown where a mask's red says (MaterialFurMask): 4.55 * lerp(0.2196, layer.r, mask.r), which
		// is 1 where the mask is 0. The layer is in the third albedo slot, the mask in the blend mask's
		uint furMask = MaterialValue(ROW_EXTRA, 0);
		uint furMasked = MaterialValue(ROW_ALBEDO, 2);
		if (furMask > 3u && furMasked > 3u)
		{
			vec2 tiling = shadingdata[g_mat + 1u].tiling.xy;
			float shown = SampleAt(furMask, 0, tiling, vec2(0.0)).r;
			furColor *= 4.55 * mix(0.2196, SampleAt(furMasked, 0, tiling, vec2(0.0)).r, shown);
		}
		diffuseColor.rgb = clamp(furColor, 0.0, 1.0);
		diffuseColor.w = strands.w * fsin_color.a
			+ (OrderedDither() - 0.5) * effectsdata[g_mat + 2u].emissiveColor.w;
	}
#endif

	// These textures average about 0.22, so 4.55 leaves the albedo as it was on average
	if (c_detail && HasFeature(FEATURE_OVERLAYS) && DetailBackFace())
	{
		// A back face of its own: the color is its albedo alone, tinted, with no base or details
		detailStackData back = detailstackdata[g_mat + 19u];
		uint tex = back.textures & 0xFFFFu;
		if (tex != 0u)
		{
			diffuseColor.rgb = clamp(SampleAt(tex, 0, back.tiling, vec2(0.0)).rgb * back.color.rgb, 0.0, 1.0);
		}
	}
	else if (c_detail && HasFeature(FEATURE_OVERLAYS) && (detaildata[g_mat + 8u].textures.x != 0u || DetailStackCount() > 0u))
	{
		detailData overlay = detaildata[g_mat + 8u];
		// A detail with no texture is the neutral 1 / 4.55, so a stack layer over it still shows
		vec3 overlayColor = overlay.textures.x != 0u ? SampleAt(overlay.textures.x, 0, overlay.tiling.xy, vec2(0.0)).rgb : vec3(1.0 / 4.55);

		// A detail stack: each detail layer lerped over the details below, tinted by its own color. The bottom's tint
		// is folded in here, so the multiply below takes a color of 1. Whole-albedo layers come after the multiply
		uint stackCount = DetailStackCount();
		vec4 weights = DetailStackWeights(stackCount);
		if (stackCount > 0u)
		{
			overlayColor *= overlay.colorStrength.rgb;
			for (uint i = 0u; i < stackCount; i++)
			{
				detailStackData layer = detailstackdata[g_mat + 15u + i];
				uint tex = layer.textures & 0xFFFFu;
				if (DetailStackReplaces(i))
				{
					continue;
				}
				vec3 layerColor = tex != 0u ? SampleAt(tex, 0, layer.tiling, vec2(0.0)).rgb : vec3(1.0 / 4.55);
				overlayColor = mix(overlayColor, layerColor * layer.color.rgb, weights[i]);
			}
			overlay.colorStrength.rgb = vec3(1.0);
		}

		// The [Ov_AN] overlay, laid over in gamma space by a strength (MaterialDetail.AlbedoOverlay):
		// x = A + s(g - 0.5)(O - A), then sat(x + s(0.5 - g)(O - x)), g = O^0.454. Otherwise it multiplies
		if ((overlay.textures.z & DETAIL_ALBEDO_MODE_MASK) == 1u)
		{
			float s = uintBitsToFloat(overlay.textures.w);
			vec3 g = pow(max(overlayColor, vec3(0.0)), vec3(0.454));
			vec3 x = diffuseColor.rgb + s * (g - 0.5) * (overlayColor - diffuseColor.rgb);
			diffuseColor.rgb = clamp(x + s * (0.5 - g) * (overlayColor - x), 0.0, 1.0);
		}
		else
		{
			// The game saturates once, after the whole-albedo layers
			vec3 detailed = diffuseColor.rgb * overlayColor * 4.55 * overlay.colorStrength.rgb;

			// Whole-albedo layers, over the finished albedo: they replace its color where they weigh. One with no
			// texture is left out, as a stand-in color would paint over the material
			for (uint i = 0u; i < stackCount; i++)
			{
				detailStackData layer = detailstackdata[g_mat + 15u + i];
				uint tex = layer.textures & 0xFFFFu;
				if (DetailStackReplaces(i) && tex != 0u)
				{
					detailed = mix(detailed, SampleAt(tex, 0, layer.tiling, vec2(0.0)).rgb * layer.color.rgb, weights[i]);
				}
			}

			diffuseColor.rgb = clamp(detailed, 0.0, 1.0);
		}
	}

	// Hair-type strands: their alpha is in the normal map, the albedo being a flat color (c_alphaFromNormal)
	if (c_alphaFromNormal)
	{
		diffuseColor.w = SampleLayer(ROW_NORMAL, 0).w;
	}

	// Body hair: the normal map's alpha, thinned or thickened by the density (c_customize 5)
	if (c_customize == 5)
	{
		diffuseColor.w = clamp(SampleLayer(ROW_NORMAL, 0).w * g_customizeDensity, 0.0, 1.0);
	}

#ifdef MATERIAL_UV3
	// DS3's Fujir_*_OpacityBlend (Material.OpacityFlag, FlverMaterial.OpacityFadeUvIndex): the alpha is
	// OpacityTexture1.r (blend mask slot, second UV) * OpacityTexture2.r (detail mask, third UV) * the fade (vertex alpha)
	if ((MaterialValue(ROW_UVSET, 2) & MATERIAL_OPACITY) != 0u)
	{
		vec4 opacityTiling = layertilingdata[g_mat + 4u].maskTiling;
		float opacity1 = SampleAt(MaterialValue(ROW_EXTRA, 0), 1, opacityTiling.xy, vec2(0.0)).r;
		uint opacity2Tex = blenddata[g_mat + 5u].sources.w;
		float opacity2 = textureGrad(sampler2D(globalTextures[nonuniformEXT(TextureIndex(opacity2Tex))], anisoLinearSampler),
			fsin_texcoord3 * opacityTiling.zw, dFdx(fsin_texcoord3) * opacityTiling.zw, dFdy(fsin_texcoord3) * opacityTiling.zw).r;
		diffuseColor.w *= opacity1 * opacity2 * clamp(fsin_color.a, 0.0, 1.0);
	}
#endif

	if (diffuseColor.w < diffuseAlpha.w)
	{
		discard;
	}

	// The shadow map has no color, so all it needs is which pixels the alpha test keeps
	if (c_shadowPass)
	{
		fsout_color = vec4(0.0);
		return;
	}

#ifdef SELECTED
	if (sceneparam.EnableDithering == 1)
	{
		if (sceneparam.ditherOpacity < OrderedDither())
		{
			discard;
		}
	}
#endif

	// Do picking after discard
	if (c_picking)
	{
		ivec2 coord = ivec2(gl_FragCoord.xy - vec2(0.49, 0.49));
		UpdatePickingBuffer(coord, uint64_t(fsin_entityid), gl_FragCoord.z);
	}

#ifdef FOCUS
	// After picking, so the gaps in the dither can still be clicked
	if (FOCUS_OPACITY < OrderedDither())
	{
		discard;
	}
#endif

	// A multiplying material (MaterialBlending.Multiply) is unlit: the scene is multiplied by its albedo. In the
	// display-space target the scene's color is the square root of the light, so the multiplier is too
	if (c_blending == BLENDING_MULTIPLY)
	{
		vec3 multiplier = clamp(diffuseColor.rgb * diffuseAlpha.rgb, 0.0, 1.0);
		fsout_color = vec4(c_linearOutput ? multiplier : sqrt(multiplier), 1.0);
		return;
	}

	// Editor mode's lighting, see RenderMode: the whole surface (normal maps, specular, metallic), lit by the view's
	// sun and the environment map alone, without shadows or the light loops
	bool editorLighting = sceneparam.lightingDebugView == LIGHTING_VIEW_EDITOR ||
		sceneparam.lightingDebugView == LIGHTING_VIEW_EDITOR_SURFACE;

#ifdef MATERIAL_BLEND
	vec4 normalSample = SampleLayered(ROW_NORMAL, c_blendNormal);
	FamilyNormalSample(normalSample);
	vec3 normalColor = normalSample.xyz;
	vec3 F0 = SampleLayered(ROW_SPECULAR, c_blendSpecular).xyz;

	// Each strand bends the normal underneath it, and knows how glossy it is. Index 1 is the default normal
	// (flat and matte since 2026-11-21; before then it leaned along the tangent): most fur only has the strands' normals
	if (IsFur())
	{
		if (MaterialValue(ROW_NORMAL, 0) == 1u)
		{
			normalColor.xy = vec2(0.5);
		}

		if (MaterialValue(ROW_NORMAL, 1) != 1u)
		{
			vec3 strandNormal = SampleLayer(ROW_NORMAL, 1).xyz;
			normalColor.xy += strandNormal.xy - 0.5;
			normalColor.z = strandNormal.z;
		}
	}
#else
	vec4 normalSample = SampleLayer(ROW_NORMAL, 0);
	FamilyNormalSample(normalSample);
	vec3 normalColor = normalSample.xyz;
	vec3 F0 = SampleLayer(ROW_SPECULAR, 0).xyz;
#endif

	bool volumeWater = false;

	if (IsWater())
	{
		normalColor.xy += WaterRipples(normalColor.z);
		normalColor.z = waterdetaildata[g_mat + 11u].bend.w;
		F0 = vec3(0.02);
		volumeWater = waterdetaildata[g_mat + 11u].tint.w > 0.5;
	}

	float roughness;
	if (c_roughnessFromShininess)
	{
#ifdef MATERIAL_BLEND
		vec4 shininessColor = SampleLayered(ROW_SHININESS, c_blendShininess);
#else
		vec4 shininessColor = SampleLayer(ROW_SHININESS, 0);
#endif
		roughness = 1.0 - shininessColor.r;
	}
	else
	{
		roughness = 1.0 - normalColor.z;
	}

	// Dark Souls Remastered's specular map (c_dsrSpecular), as FRPG_Phn_DifSpcBmp reads it. The packed one is data the
	// game reads as it is stored, so the sampler's sRGB decode is undone; the color one the game decodes with 2.2
	float dsrMetallic = 0.0;
	float dsrReflectance = 0.04;
	float dsrOcclusion = 1.0;
	if (c_dsrSpecular != 0)
	{
#ifdef MATERIAL_BLEND
		vec4 dsr = SampleLayered(ROW_SPECULAR, c_blendSpecular);
#else
		vec4 dsr = SampleLayer(ROW_SPECULAR, 0);
#endif
		if (c_dsrSpecular == DSR_SPECULAR_COLOR)
		{
			F0 = clamp(dsr.rgb * pow(c_dsrSpecularScale, 2.2), 0.0, 1.0);
			roughness = dsr.a;
		}
		else
		{
			vec3 stored = StoredFromSrgb(dsr.rgb);
			roughness = stored.r;
			dsrMetallic = stored.g;
			dsrReflectance = clamp(stored.b * 0.2 * c_dsrSpecularScale, 0.0, 1.0);
			dsrOcclusion = dsr.a;
		}
	}

	// Hair (c_customize 1): the game's gloss, sat(k·(1 − mask.z))·shininess, k 2 or 5 by the root channel switch
	if (c_customize == 1)
	{
		float shininess = customizeextradata[g_mat + 4u].b.x;
		if (shininess >= 0.0)
		{
			roughness = 1.0 - clamp((customizedata[g_mat + 3u].params.y < 1.5 ? 2.0 : 5.0) * (1.0 - g_customizeMask.z), 0.0, 1.0) * shininess;
		}
	}

	// A paint material's gloss, from its layers (PaintSurface)
	if (c_customize == CUSTOMIZE_PAINT)
	{
		roughness = 1.0 - g_paintGloss;
	}
	roughness = clamp(roughness, 0.0, 1.0);

	vec3 normalMap;
	normalMap.xy = normalColor.xy * 2.0 - 1.0;

	if (c_detail && HasFeature(FEATURE_OVERLAYS) && DetailBackFace())
	{
		// A back face of its own adds its normal's offset as it is, in place of the details'
		uint tex = detailstackdata[g_mat + 19u].textures >> 16u;
		if (tex != 0u)
		{
			normalMap.xy += SampleAt(tex, 0, detailstackdata[g_mat + 19u].tiling, vec2(0.0)).xy * 2.0 - 1.0;
		}
	}
	else if (c_detail && HasFeature(FEATURE_OVERLAYS) && (detaildata[g_mat + 8u].textures.y != 0u || DetailStackCount() > 0u))
	{
		detailData overlay = detaildata[g_mat + 8u];
		// A missing normal is flat, so the layers over it still show
		vec2 overlayNormal = overlay.textures.y != 0u ? SampleAt(overlay.textures.y, 0, overlay.tiling.zw, vec2(0.0)).xy : vec2(0.5);

		// A detail stack's normals are lerped by the same weights as its albedos, before the offset is taken
		uint stackCount = DetailStackCount();
		if (stackCount > 0u)
		{
			vec4 weights = DetailStackWeights(stackCount);
			for (uint i = 0u; i < stackCount; i++)
			{
				detailStackData layer = detailstackdata[g_mat + 15u + i];
				uint tex = layer.textures >> 16u;
				vec2 layerNormal = tex != 0u ? SampleAt(tex, 0, layer.tiling, vec2(0.0)).xy : vec2(0.5);
				overlayNormal = mix(overlayNormal, layerNormal, weights[i]);
			}
		}

		normalMap.xy += (overlayNormal * 2.0 - 1.0) * overlay.colorStrength.w;
	}

	normalMap.z = sqrt(1.0 - min(dot(normalMap.xy, normalMap.xy), 1.0));

	// A paint material's normal is its layers' and its own, as PaintSurface made it
	if (c_customize == CUSTOMIZE_PAINT)
	{
		normalMap = g_paintNormal;
	}

	normalMap = normalize(normalMap);
	FamilyTangentNormal(normalMap);
	normalMap = normalize(fsin_worldToTangent * normalMap);

	// A skin's scars: the burn's and the decal's normals, on the second UV set (c_customize 2)
#ifdef MATERIAL_BLEND
	if (c_customize == 2)
	{
		normalMap = SkinRelief(normalMap);
	}
#endif

	// In rain, what faces the sky darkens and turns glossier, walls half as much, and what faces down not at all.
	// What is under a roof stays dry, by the rain map.
	vec3 albedo = diffuseColor.xyz * diffuseAlpha.xyz;

	// The material oracle's values, before the weather and the metal take their share (see LIGHTING_VIEW_ORACLE)
	vec3 oracleAlbedo = albedo;
	float oracleMetallic = 0.0;
	vec3 oracleNormal = normalMap;
	float oracleRoughness = roughness;

	if (sceneparam.wetAlbedo.a > 0.0 || sceneparam.wetShininess.y > 0.0)
	{
		vec3 faceNormal = normalize(fsin_worldToTangent[2]) * (gl_FrontFacing ? 1.0 : -1.0);
		float exposed = (IsWater() || (c_surface == SURFACE_UNLIT && HasFeature(FEATURE_UNLIT)))
			? 0.0 : smoothstep(-0.3, 0.3, faceNormal.y);

		if (exposed > 0.0)
		{
			exposed *= RainExposure(fsin_worldpos, faceNormal);
		}

		albedo = mix(albedo, sceneparam.wetAlbedo.rgb, sceneparam.wetAlbedo.a * exposed);
		roughness = 1.0 - mix(1.0 - roughness, clamp(sceneparam.wetShininess.x, 0.0, 1.0),
			sceneparam.wetShininess.y * exposed);
	}

	// As the game's own shaders do (M[AMSN]_Fwd): a metal reflects its albedo and has no diffuse,
	// anything else reflects 4%. Water keeps its own F0
	if (c_metallic && !IsWater())
	{
		// A paint material's is its base layer's and its layers' (PaintSurface)
		float metallic = c_customize == CUSTOMIZE_PAINT ? g_paintMetallic : MetallicLayer(0);
#ifdef MATERIAL_BLEND
		// Each layer's own, by the weights its albedo has
		if (c_blendSpecular)
		{
			metallic = 0.0;
			for (int i = 0; i < MAX_LAYERS; i++)
			{
				if (i < c_layerCount && g_weight[i] > 0.0)
				{
					metallic += MetallicLayer(i) * g_weight[i];
				}
			}
		}
#endif
		F0 = mix(vec3(0.04), albedo, metallic);
		albedo *= 1.0 - metallic;
		oracleMetallic = metallic;
	}

	// DSR's packed specular map: a metal reflects its albedo, anything else its reflectance, and the occlusion takes
	// from both, as FRPG_Phn_DifSpcBmp's workflow 0
	if (c_dsrSpecular == DSR_SPECULAR_PACKED && !IsWater())
	{
		F0 = mix(vec3(dsrReflectance), albedo, dsrMetallic) * dsrOcclusion;
		albedo *= (1.0 - dsrMetallic) * dsrOcclusion;
		oracleMetallic = dsrMetallic;
	}

	// The snow covers what the material's own maps made, as the game lerps to it last
	if (c_surface == SURFACE_SNOW)
	{
		SnowCover(albedo, F0, roughness, normalMap);
	}

	// DS1R's water is a mirror over its waves, so the indirect light found below is its reflection
	if (IsReflectWater())
	{
		normalMap = ReflectWaterNormal();
		albedo = vec3(0.0);
		F0 = vec3(1.0);
		roughness = 0.0;
	}

	Surface surface;
	// The color of water comes from its volume, so all that is lit here is what its surface reflects
	surface.diffuse = volumeWater ? vec3(0.0) : albedo;
	surface.F0 = F0;
	surface.roughness = roughness;
	surface.N = (gl_FrontFacing ? normalMap : -normalMap);
	surface.V = viewVec;

	// Editor mode lights with the cheap part alone, so the normal, specular and metallic maps still read: the view's
	// own sun and the environment map's ambient and reflections. The shadow lookup and the light loops are Game mode's.
	// (RenderMode also leaves the shadows, volumes, map lighting and lights off on the CPU side in Editor mode.)
	float sunShadow = 1.0;
	if (!editorLighting)
	{
		// The sun's shadow is found with the mesh's own normal, which the normal map doesn't bend, facing the side drawn
		vec3 geometryNormal = normalize(fsin_worldToTangent[2]);
		geometryNormal = gl_FrontFacing ? geometryNormal : -geometryNormal;
		sunShadow = SunShadow(fsin_worldpos, geometryNormal, sunDir);
	}
	g_sunShadow = sunShadow;

	// The indirect light first, as DS3 and Bloodborne's light probes found with it also say how much of the sun
	// reaches here (their LightMask, as the game's shaders scale the sun by ShLightMask)
	vec3 indirect = IndirectLight(surface);
	sunShadow *= g_probeSunMask;

	// The sun, then every light in the scene
	vec3 direct = vec3(0.0);

	if (g_modelLit)
	{
		// The model set's sun and fill lights. Its sun is the one that casts the shadows.
		for (uint i = 0u; i < 4u; i++)
		{
			vec4 lightColor = ModelLightColor(i);
			vec4 lightSpecColor = ModelLightSpecColor(i);
			if (lightColor.a <= 0.0 && lightSpecColor.a <= 0.0)
				continue;

			vec3 travel = ModelLightDirection(i).xyz;
			travel = dot(travel, travel) > 1e-10 ? normalize(travel) : vec3(0.0, -1.0, 0.0);
			direct += ShadeLight(surface, -travel, lightColor.rgb * lightColor.a, lightSpecColor.rgb * lightSpecColor.a) *
				(i == 0u ? sunShadow : 1.0);
		}
	}
	else if (!g_envLit)
	{
		// A HemEnv material has no sun: the env cubemaps hold its light
		vec4 sunColor = SunColor();
		vec4 sunSpecColor = SunSpecColor();
		direct = ShadeLight(surface, -sunDir, sunColor.rgb * sunColor.a, sunSpecColor.rgb * sunSpecColor.a) * sunShadow;
	}

	if (!editorLighting)
	{
	uint lightCount = min(sceneparam.lightCount, uint(MAX_SCENE_LIGHTS));
	for (uint i = 0; i < lightCount; i++)
	{
		vec3 L;
		vec3 radiance = LightRadiance(sceneparam.lights[i], fsin_worldpos, L);
		if (dot(radiance, radiance) > 0.0)
		{
			direct += ShadeLight(surface, L, radiance, radiance);
		}
	}

	// The map's lights near the camera: those listed for the pixel's cluster, where it has a list, otherwise all of
	// them. Most are still out of range of any given pixel, so only their position and range are read for those.
	uint clusterRow = LightClusterRow(fsin_worldpos);
	uint clusterLights = clusterRow != LIGHT_CLUSTER_NONE ? clusterdata[clusterRow].x : LIGHT_CLUSTER_OVERFLOW;
	bool clustered = clusterLights != LIGHT_CLUSTER_OVERFLOW;
	uint mapLightLoop = clustered ? min(clusterLights, LIGHT_CLUSTER_MAX_LIGHTS) : sceneparam.mapLightCount;

	for (uint n = 0u; n < mapLightLoop; n++)
	{
		uvec4 listRow = clustered ? clusterdata[clusterRow + 1u + (n >> 3u)] : uvec4(0u);
		uint i = clustered ? LightClusterUnpack(listRow, n) : n;
		if (i >= sceneparam.mapLightCount)
			continue;
		uint index = sceneparam.mapLightStart + i;
		vec4 positionRange = maplightdata[index].light.positionRange;
		vec3 toLight = positionRange.xyz - fsin_worldpos;

		if (positionRange.w > 0.0 && dot(toLight, toLight) > positionRange.w * positionRange.w &&
			int(maplightdata[index].light.directionType.w + 0.5) != LIGHT_DIRECTIONAL)
			continue;

		// Copied out, as the buffer's readonly entries can't be passed to a function
		mapLight light = maplightdata[index];

		vec3 L;
		float attenuation = LightDistanceAttenuation(light.light, fsin_worldpos, L);

		// A spot light's cone may be wider one way than the other, see MapSpotCone
		if (attenuation > 0.0 && int(light.light.directionType.w + 0.5) == LIGHT_SPOT)
			attenuation *= MapSpotCone(light, fsin_worldpos - light.light.positionRange.xyz);

		if (attenuation > 0.0)
		{
			vec3 radiance = light.light.colorIntensity.rgb * light.light.colorIntensity.a * attenuation;
			vec3 specularRadiance = light.specular.rgb * light.specular.a * attenuation;
			direct += ShadeLight(surface, L, radiance, specularRadiance);
		}
	}
	} // !editorLighting

	vec3 litColor = (direct * sceneparam.directLightMult + indirect * sceneparam.indirectLightMult) *
		sceneparam.sceneBrightness;

	// The lighting debug view, see SceneParam.LightingDebugView
	if (sceneparam.lightingDebugView == 1u)
	{
		const vec3 sources[4] = vec3[4](vec3(1.0, 0.1, 0.1), vec3(0.15, 0.35, 1.0), vec3(0.1, 1.0, 0.1), vec3(1.0, 0.9, 0.0));
		// Shaded a little by facing, so the shapes still read
		litColor = sources[min(g_lightSource, 3u)] * (0.35 + 0.65 * clamp(surface.N.y * 0.5 + 0.5, 0.0, 1.0));
	}
	else if (sceneparam.lightingDebugView == 2u)
	{
		litColor = g_ambientRaw;
	}
	else if (sceneparam.lightingDebugView == 3u)
	{
		litColor = vec3(g_probeSunMask);
	}
	if (c_surface == SURFACE_UNLIT && HasFeature(FEATURE_UNLIT))
	{
		litColor = diffuseColor.rgb * diffuseAlpha.rgb * sceneparam.sceneBrightness * sceneparam.emissiveMapMult;
	}

	float alpha = c_transparent ? diffuseColor.w : 1.0;

	if (IsWater())
	{
		float thickness = WaterThickness();

		if (volumeWater)
		{
			vec4 water = WaterVolume(surface, litColor, thickness);
			litColor = water.rgb;
			alpha = c_transparent ? water.a : 1.0;
		}

		if (c_transparent)
		{
			alpha *= WaterEdge(thickness);
		}
	}

	if (IsReflectWater())
	{
		vec4 water = ReflectWaterColor(surface, indirect * sceneparam.indirectLightMult * sceneparam.sceneBrightness);
		litColor = water.rgb;
		alpha = c_transparent ? water.a : 1.0;
	}

	// What the surface gives off itself, kept apart for the glow filter as well as added to the color.
	// Materials without an emissive texture have the black default, which is index 2.
	vec3 glow = vec3(0.0);

	// Editor mode leaves it out, as it would only wash out the albedo with nothing to tone map it
	uint emissiveTex = MaterialValue(ROW_EXTRA, 1);
	if (emissiveTex != 2u && HasFeature(FEATURE_EMISSIVE) && !editorLighting)
	{
		effectsData effects = effectsdata[g_mat + 2u];
		vec3 emissive = SampleAt(emissiveTex, 0, effects.emissiveTiling.xy, effects.emissiveTiling.zw).rgb;
		// A mask whose red is the glow (MaterialEmissiveMask, w -1)
		if (effects.emissiveColor.w < 0.0)
		{
			emissive = emissive.rrr;
		}
		glow += emissive * effects.emissiveColor.xyz * sceneparam.emissiveMapMult;
	}

	if (c_magma && HasFeature(FEATURE_MAGMA) && !editorLighting)
	{
		glow += MagmaGlow() * sceneparam.emissiveMapMult;
	}

	litColor += glow;

	// The material oracle (Claude/Documentation/Materials and Textures.md (Material fidelity)): the surface's own values, laid out for
	// the targets' precision rather than lit. Color: albedo before the metal's share, a metallic. Surface: the world
	// normal as the game's G-buffer stores it (n * 0.5 + 0.5, unflipped, as the drawing is in UV space), w gloss.
	// Indirect: 1 where a pixel was drawn. Glow: the emissive light.
	if (sceneparam.lightingDebugView == LIGHTING_VIEW_ORACLE)
	{
		fsout_color = vec4(oracleAlbedo, oracleMetallic);
		fsout_surface = vec4(oracleNormal * 0.5 + 0.5, 1.0 - oracleRoughness);
		fsout_indirect = vec4(1.0, 0.0, 0.0, 1.0);
		fsout_reflection = vec4(0.0, 0.0, 0.0, 1.0);
		fsout_glow = vec4(max(glow, vec3(0.0)), 1.0);
		return;
	}

	WritePixel(litColor, alpha, glow, surface.N, surface.roughness, max(F0.r, max(F0.g, F0.b)), wireCoverage);
}
