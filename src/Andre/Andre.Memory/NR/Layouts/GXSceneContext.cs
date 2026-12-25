using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSceneContext. Everything needed to draw one view of the world: render targets, shadow maps, post-processing filters and the GPARAM rows in use.</summary>
[GameClass("GXSR::GXSceneContext", Size = 0xCA80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCA80)]
public unsafe struct GXSceneContext
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Allocator used for the context and its sub-objects.</summary>
    [FieldOffset(0x18)]
    [Source("constructor argument, passed on to the child context")]
    public nint Allocator;

    /// <summary>Render width in pixels.</summary>
    [FieldOffset(0x20)]
    [Source("size passed to every render target creation")]
    public uint Width;

    /// <summary>Render height in pixels.</summary>
    [FieldOffset(0x24)]
    [Source("size passed to every render target creation")]
    public uint Height;

    /// <summary>Which effects this context is allowed to use, one bit per effect.</summary>
    [FieldOffset(0x48)]
    [Source("tested bit by bit when creating targets and filters")]
    public ulong FeatureFlags;

    /// <summary>The render targets and filters have been created.</summary>
    [FieldOffset(0x98)]
    [Source("set at the end of target creation, guards registration of the listeners")]
    public bool IsCreated;

    /// <summary>Packed background colour of the scene, red in the lowest byte.</summary>
    [FieldOffset(0x9C)]
    [Source("written from the SettingInfo GPARAM \"BG Color\", blended between the rows of slot 0")]
    public uint BackgroundColor;

    /// <summary>Smaller context that is rendered along with this one.</summary>
    [FieldOffset(0x290)]
    [Source("half-size context made with the parent's allocator and given the parent's shadows")]
    public GXSceneContext* ChildContext;

    /// <summary>Target that receives the finished picture.</summary>
    [FieldOffset(0x298)]
    [Source("first target created, or replaced by the back buffer")]
    public GXRenderToTexture OutputTarget;

    /// <summary>Scene colour before tone mapping.</summary>
    [FieldOffset(0x300)]
    [Source("function 1BC4760 makes it and calls its texture \"HDR RenderTarget\"")]
    public GXRenderToTexture HdrTarget;

    /// <summary>Scene depth.</summary>
    [FieldOffset(0x368)]
    [Source("its depth texture at 388 is bound to every G-buffer target")]
    public GXRenderToTexture DepthTarget;

    [FieldOffset(0x3D0)]
    [Source("debug name \"GBufferRT0\"")]
    public GXRenderToTexture GBuffer0;

    [FieldOffset(0x438)]
    [Source("function 1BC3B50 calls its texture at 450 \"GBufferRT1\"")]
    public GXRenderToTexture GBuffer1;

    [FieldOffset(0x4A0)]
    [Source("debug name \"GBufferRT2\"")]
    public GXRenderToTexture GBuffer2;

    [FieldOffset(0x508)]
    [Source("debug name \"GBufferRT3\"")]
    public GXRenderToTexture GBuffer3;

    /// <summary>Accumulated diffuse global illumination.</summary>
    [FieldOffset(0x570)]
    [Source("debug name \"giDiffuseAccTarget\"")]
    public GXRenderToTexture GiDiffuseTarget;

    /// <summary>Accumulated specular global illumination.</summary>
    [FieldOffset(0x5D8)]
    [Source("debug name \"giSpecuarAccTarget\"")]
    public GXRenderToTexture GiSpecularTarget;

    /// <summary>Accumulated diffuse light.</summary>
    [FieldOffset(0x640)]
    [Source("debug name \"diffuseAccTarget\"")]
    public GXRenderToTexture DiffuseLightTarget;

    /// <summary>Accumulated specular light.</summary>
    [FieldOffset(0x6A8)]
    [Source("debug name \"specularAccTarget\"")]
    public GXRenderToTexture SpecularLightTarget;

    [FieldOffset(0x710)]
    [Source("debug name \"EmissiveRT\"")]
    public GXRenderToTexture EmissiveTarget;

    /// <summary>Per-pixel motion used by motion blur.</summary>
    [FieldOffset(0x7E0)]
    [Source("function 1BC3B50 calls its texture at 7F8 \"VelocityRT\"")]
    public GXRenderToTexture VelocityTarget;

    /// <summary>The output goes straight to the swap chain's back buffer.</summary>
    [FieldOffset(0x848)]
    [Source("when set function 1BC16C0 takes the output texture from the graphics device")]
    public bool UsesBackBuffer;

    [FieldOffset(0xAC0)]
    [Source("points at the same buffer as the owned \"DepthTexture\"")]
    public GXDepthStencilBuffer* CurrentDepthTexture;

    [FieldOffset(0xAC8)]
    [Source("debug name \"DepthTileTexture\"")]
    public GXTexture2D* DepthTileTexture;

    [FieldOffset(0xAD0)]
    [Source("function 1BC4AE0 makes it and calls it \"HiZTexture\"")]
    public GXTexture2D* HiZTexture;

    [FieldOffset(0xAD8)]
    [Source("function 1BC16C0 makes it and calls it \"DepthTexture\"")]
    public GXDepthStencilBuffer* DepthTexture;

    /// <summary>Not named yet. Seen: passed as rcx to 1D2EB70; tested for 0.</summary>
    [FieldOffset(0xEC0)]
    public ulong Unk_EC0;

    /// <summary>The first cascaded shadow scene has been set up.</summary>
    [FieldOffset(0x1EA0)]
    [Source("1BBFA20 moves the shadow scene at F90 with the world only when it is set")]
    public bool IsCascadedShadowCreated;

    /// <summary>The second cascaded shadow scene has been set up.</summary>
    [FieldOffset(0x4C30)]
    [Source("1BBFA20 moves the shadow scene at 3D20 with the world only when it is set")]
    public bool IsCascadedShadow2Created;

    /// <summary>The shadow map seen from above has been set up.</summary>
    [FieldOffset(0x9E70)]
    [Source("1BBFA20 moves the above shadow manager at 8F40 with the world only when it is set")]
    public bool IsAboveShadowCreated;

    /// <summary>Points to a GXSR::GXCascadedShadowScene</summary>
    [FieldOffset(0xBE18)]
    [Source("child context gets the address of the parent's first cascaded shadow scene")]
    public nint ParentCascadedShadow;

    /// <summary>Points to a GXSR::GXCascadedShadowScene</summary>
    [FieldOffset(0xBE20)]
    [Source("child context gets the address of the parent's second cascaded shadow scene")]
    public nint ParentCascadedShadow2;

    [FieldOffset(0xBEDC)]
    [Source("1BBFA20 passes the shift to the view space shadow volume at BEB8 only when it is set")]
    public bool IsShadowVolumeCreated;

    [FieldOffset(0xC260)]
    [Source("6830h-byte object; function 1BBFE00 gives it the blended \"Snow Interaction\" GPARAM rows of slot 35")]
    public nint SnowInteraction;

    [FieldOffset(0xC398)]
    [Source("1BBFA20 passes the shift to the volumetric fog at C388 only when it is set")]
    public bool IsVolumetricFogCreated;

    [FieldOffset(0xC3B8)]
    [Source("gets the blended rows of slot 1")]
    public GXToneMapFilter* ToneMapFilter;

    /// <summary>Points to a GXBS::GXOutlineFilter</summary>
    [FieldOffset(0xC3F0)]
    [Source("set up by 1C41A70 when feature bit 34 is on")]
    public nint OutlineFilter;

    [FieldOffset(0xC3F8)]
    [Source("set up by 1DC0D60 when feature bit 36 is on")]
    public GXSceneBokehFilter* SceneBokehFilter;

    [FieldOffset(0xC4F8)]
    [Source("set up by 1DBDC60 when feature bit 44 is on")]
    public GXLensSimulationFilter2* LensSimulationFilter;

    [FieldOffset(0xC500)]
    [Source("gets the blended rows of slot 6")]
    public GXMotionBlurFilter* MotionBlurFilter;

    [FieldOffset(0xC508)]
    [Source("gets the blended rows of slot 29")]
    public GXMotionBlurFilter* MotionBlurFilter2;

    [FieldOffset(0xC520)]
    [Source("160h-byte object; function 1BBFE00 gives it the blended \"PlayAreaEffect\" GPARAM rows of slot 36")]
    public nint PlayAreaEffect;

    [FieldOffset(0xC528)]
    [Source("gets the blended rows of slot 14")]
    public GXCloudShadow* CloudShadow;

    /// <summary>Ray tracing textures and settings.</summary>
    [FieldOffset(0xC530)]
    [Source("made by 1BFCC80 when a ray tracing feature bit is on and the hardware supports it")]
    public GXSceneRayTracing* RayTracing;

    [FieldOffset(0xC53A)]
    [Source("cleared when the SSAO feature bit is off")]
    public bool IsSSAOActive;

    [FieldOffset(0xC53B)]
    [Source("cleared when the motion blur feature bit is off; gates its GPARAM update")]
    public bool IsMotionBlurActive;

    [FieldOffset(0xC53C)]
    [Source("cleared when the second motion blur's feature bit is off; gates its GPARAM update")]
    public bool IsMotionBlur2Active;

    [FieldOffset(0xC53D)]
    [Source("cleared when the anti-aliasing filter is not created")]
    public bool IsAntiAliasingActive;

    [FieldOffset(0xC53F)]
    [Source("set once the shadow atlas and cascades are created, cleared without them")]
    public bool IsShadowActive;

    [FieldOffset(0xC540)]
    [Source("function 1BC16C0 sets it after setting up the cascaded shadow scene at 3D20, else clears it")]
    public bool IsCascadedShadow2Active;

    [FieldOffset(0xC541)]
    [Source("set after the compartment shadow scene is created")]
    public bool IsCompartmentShadowActive;

    [FieldOffset(0xC542)]
    [Source("set after the above shadow manager is created")]
    public bool IsAboveShadowActive;

    [FieldOffset(0xC545)]
    [Source("function 1BC16C0 sets it after making the depth scale filter at C400, else clears it")]
    public bool IsDepthScaleActive;

    [FieldOffset(0xC547)]
    [Source("function 1BBE610 stores it when feature bit 44 is set, from the result of the filter's set-up")]
    public bool IsLensSimulationActive;

    [FieldOffset(0xC54A)]
    [Source("set when the screen space reflection object is created")]
    public bool IsSsrActive;

    [FieldOffset(0xC54B)]
    [Source("set after the diffuse and specular accumulation targets are created")]
    public bool HasLightTargets;

    [FieldOffset(0xC54C)]
    [Source("function 1BC16C0 sets it after making SnowInteraction; gates its GPARAM update")]
    public bool IsSnowInteractionActive;

    [FieldOffset(0xC54D)]
    [Source("function 1BC16C0 sets it after setting up the water interaction at C270; gates its GPARAM update")]
    public bool IsWaterInteractionActive;

    [FieldOffset(0xC54E)]
    [Source("set when the glow filter is created")]
    public bool IsGlowActive;

    [FieldOffset(0xC550)]
    [Source("set when the sea wave render object at C1E0 is created")]
    public bool IsSeaWaveActive;

    [FieldOffset(0xC553)]
    [Source("function 1BC16C0 sets it when making PlayAreaEffect; gates its GPARAM update")]
    public bool IsPlayAreaEffectActive;

    [FieldOffset(0xC590)]
    public Vector4 Unk_C590;

    /// <summary>Sum of the shifts of the world origin so far.</summary>
    [FieldOffset(0xC5A0)]
    [Source("1BBFA20 adds every shift of the world origin to it, the same shift that the shadow scenes get")]
    public Vector4 WorldShift;

    /// <summary>37 pairs of GPARAM id and time id to blend from, one per GPARAM type: 0 SettingInfo, 1 tone map, 3 bloom, 4 colour grading, 6 and 29 motion blur, 9 light shaft, 14 cloud shadow, 17 water interaction, 28 volumetric fog, 31 EnvironmentConfig, 34 colour correction, 35 snow interaction, 36 play area effect.</summary>
    [FieldOffset(0xC6C8)]
    [Source("function 1BBFE00 reads the id at C6C8 and the time id at C6CC, 8 bytes further for each slot; function 1BBEE90 fills them all")]
    public fixed int GparamFromIds[74];

    /// <summary>37 pairs of GPARAM id and time id to blend to, in the same order as GparamFromIds.</summary>
    [FieldOffset(0xC7F0)]
    [Source("function 1BBFE00 reads them next to GparamFromIds")]
    public fixed int GparamToIds[74];

    /// <summary>Blend weight from the first row to the second, 0 to 1, one per slot of GparamFromIds.</summary>
    [FieldOffset(0xC918)]
    [Source("function 1BBFE00 reads one per slot and passes it to the blend of the two rows")]
    public fixed float GparamBlends[37];

    /// <summary>The background colour is not taken from the GPARAM.</summary>
    [FieldOffset(0xC9B4)]
    [Source("skips the SettingInfo background colour when set")]
    public bool KeepsBackgroundColor;

    /// <summary>Exposure is worked out from the tone map filter.</summary>
    [FieldOffset(0xC9EF)]
    [Source("function 1BBFE00 then sets Exposure from the tone map filter each update; cleared for the child context")]
    public bool ExposureFollowsToneMap;

    /// <summary>Added to the exposure, in stops.</summary>
    [FieldOffset(0xC9F0)]
    [Source("function 1BBFE00 adds it to the base 2 logarithm of the tone map filter's value")]
    public float ExposureBias;

    /// <summary>Exposure in stops.</summary>
    [FieldOffset(0xC9F8)]
    [Source("base 2 logarithm of the tone map filter's value plus ExposureBias; copied to the child context")]
    public float Exposure;

    /// <summary>Sum of all moves of the world origin, wrapped at BaseShiftLength.</summary>
    [FieldOffset(0xCA00)]
    [Source("1BBFA20 adds the move of the world origin it is given and wraps the sum at BaseShiftLength; 1BBD760 copies it into the shader values of the scene")]
    public Vector4 WrappedWorldShift;

    /// <summary>WrappedWorldShift starts again from 0 at this value, in metres.</summary>
    [FieldOffset(0xCA10)]
    [Source("the constructor 1BBA7B0 sets 128; 1BBFA20 divides WrappedWorldShift by it and keeps the remainder")]
    public float BaseShiftLength;

    /// <summary>Sum of all moves of the world origin.</summary>
    [FieldOffset(0xCA20)]
    [Source("1BBFA20 adds the move of the world origin without wrapping; 1BBD760 copies it into the shader values of the scene")]
    public Vector4 TotalWorldShift;

    /// <summary>Hue shift of the environment map, in radians.</summary>
    [FieldOffset(0xCA30)]
    [Source("first value of the blended EnvironmentConfig GPARAM row, \"EnvMapColorConvert Hue\"")]
    public float EnvMapHue;

    /// <summary>Saturation of the environment map, 1 for unchanged.</summary>
    [FieldOffset(0xCA34)]
    [Source("second value of the row, \"EnvMapColorConvert Saturate\"; starts at 1")]
    public float EnvMapSaturation;

    /// <summary>Shift of each colour channel of the environment map.</summary>
    [FieldOffset(0xCA38)]
    [Source("bytes 10h of the row, \"EnvMapColorConvert Shift\"")]
    public Vector4 EnvMapColorShift;

    /// <summary>Scale of each colour channel of the environment map.</summary>
    [FieldOffset(0xCA48)]
    [Source("bytes 20h of the row, \"EnvMapColorConvert Scale\"")]
    public Vector4 EnvMapColorScale;

    /// <summary>The environment map colour is not taken from the GPARAM.</summary>
    [FieldOffset(0xCA58)]
    [Source("function 1BBFE00 leaves the four values before it alone when set")]
    public bool KeepsEnvMapColor;
}
