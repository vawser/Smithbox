using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSceneContext. Everything needed to draw one view of the world: render targets, shadow maps, post-processing filters and the GPARAM rows in use.</summary>
[GameClass("GXSR::GXSceneContext", Vtable = 0x3E44D90, Size = 0xC640)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC640)]
public unsafe struct GXSceneContext
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::GXSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXSystemMessageListener;

    /// <summary>Allocator used for the context and its sub-objects.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 2319220 argument, passed on to the child context")]
    public nint Allocator;

    /// <summary>Render width in pixels.</summary>
    [FieldOffset(0x20)]
    [Source("function 23277A0 passes it to every render target creation")]
    public uint Width;

    /// <summary>Render height in pixels.</summary>
    [FieldOffset(0x24)]
    [Source("function 23277A0 passes it to every render target creation")]
    public uint Height;

    /// <summary>Which effects this context is made for, one bit each: 0 shadows, 2 screen space shadow, 3 SSAO, 4 anti-aliasing, 5 motion blur, 11 screen space reflections, 13 deferred shading, 14 child context, 15 water ripples, 16 water interaction, 20 glow, 22 subsurface scattering, 23 sea waves, 26 ambient occlusion fields, 27 environment map regions, 28 static shadow cache, 30 wet surfaces, 32 above shadow, 34 outline, 35 sky simulation, 36 scene bokeh, 38 fur motion blur, 39 compartment shadow, 40 fog volumes, 44 lens simulation, 57 to 61 ray tracing.</summary>
    [FieldOffset(0x48)]
    [Source("function 23277A0 tests it bit by bit when creating targets and filters")]
    public ulong FeatureFlags;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x50)]
    public byte Unk_50;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x53)]
    public byte Unk_53;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x54)]
    public byte Unk_54;

    /// <summary>HDR colour is kept in 11/11/10 bit floats.</summary>
    [FieldOffset(0x5C)]
    [Source("debug menu \"Use R11G11B10F HDRFormat\" (2322830), read by 232A960")]
    public bool UsesR11G11B10Hdr;

    /// <summary>The render targets and filters have been created.</summary>
    [FieldOffset(0x98)]
    [Source("set at the end of 23277A0, guards registration of the listeners")]
    public bool IsCreated;

    /// <summary>Packed background colour of the scene, red in the lowest byte.</summary>
    [FieldOffset(0x9C)]
    [Source("written by 2320BD0 from the SettingInfo GPARAM, blended between the rows of slot 0; debug menu \"BG Color\"")]
    public uint BackgroundColor;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xA4)]
    public uint Unk_A4;

    /// <summary>0 forward shading, 1 deferred shading.</summary>
    [FieldOffset(0xA8)]
    [Source("debug menu \"Shading Mode\" (2322830) with its two entries")]
    public int ShadingMode;

    /// <summary>0 none, 1 looked up while drawing a model, 3 screen space.</summary>
    [FieldOffset(0xAC)]
    [Source("debug menu \"Shadow Mode\" (2322830); set by 23277A0")]
    public int ShadowMode;

    /// <summary>The context is drawn with dynamic resolution.</summary>
    [FieldOffset(0xB0)]
    [Source("debug menu \"Dynamic Resolution\" (2322830)")]
    public bool IsDynamicResolution;

    /// <summary>0 normal, 1 flipped, 2 none.</summary>
    [FieldOffset(0xB1)]
    [Source("debug menu \"Cull Mode\" (2322830)")]
    public byte CullMode;

    [FieldOffset(0xB2)]
    [Source("debug menu \"DepthTest - ExcludeEqual\" (2322830)")]
    public bool DepthTestExcludesEqual;

    /// <summary>Models close to the camera dissolve.</summary>
    [FieldOffset(0xB3)]
    [Source("debug menu \"Camera (Dither) Fade Enable\" (2322830), 1 after construction")]
    public bool IsCameraFadeEnabled;

    /// <summary>GPARAM bank of the light that casts the shadow.</summary>
    [FieldOffset(0xE0)]
    [Source("debug menu \"Shadow Light Bank Id\" (2322830)")]
    public int ShadowLightBankId;

    /// <summary>ID of the light that casts the shadow.</summary>
    [FieldOffset(0xE4)]
    [Source("debug menu \"Shadow Light Id\" (2322830)")]
    public int ShadowLightId;

    /// <summary>Smaller context that is rendered along with this one.</summary>
    [FieldOffset(0x240)]
    [Source("23277A0 makes it with the parent's allocator and gives it the parent's shadows")]
    public GXSceneContext* ChildContext;

    /// <summary>Target that receives the finished picture.</summary>
    [FieldOffset(0x248)]
    [Source("first target made in 23277A0, or replaced by the back buffer")]
    public GXRenderToTexture OutputTarget;

    /// <summary>Scene colour before tone mapping.</summary>
    [FieldOffset(0x2B0)]
    [Source("function 232A960, \"HDR RenderTarget\"")]
    public GXRenderToTexture HdrTarget;

    /// <summary>Scene depth.</summary>
    [FieldOffset(0x318)]
    [Source("function 23277A0 makes it; debug menu \"DepthRenderTarget\" shows its texture")]
    public GXRenderToTexture DepthTarget;

    [FieldOffset(0x380)]
    [Source("function 2329D80 names it \"GBufferRT0\"")]
    public GXRenderToTexture GBuffer0;

    [FieldOffset(0x3E8)]
    [Source("function 2329D80 names it \"GBufferRT1\"")]
    public GXRenderToTexture GBuffer1;

    [FieldOffset(0x450)]
    [Source("function 2329D80 names it \"GBufferRT2\"")]
    public GXRenderToTexture GBuffer2;

    [FieldOffset(0x4B8)]
    [Source("function 2329D80 names it \"GBufferRT3\"")]
    public GXRenderToTexture GBuffer3;

    /// <summary>Accumulated diffuse global illumination.</summary>
    [FieldOffset(0x520)]
    [Source("function 232AE20, \"giDiffuseAccTarget\"")]
    public GXRenderToTexture GiDiffuseTarget;

    /// <summary>Accumulated specular global illumination.</summary>
    [FieldOffset(0x588)]
    [Source("function 232AE20, \"giSpecuarAccTarget\"")]
    public GXRenderToTexture GiSpecularTarget;

    /// <summary>Accumulated diffuse light.</summary>
    [FieldOffset(0x5F0)]
    [Source("function 232AE20, \"diffuseAccTarget\"")]
    public GXRenderToTexture DiffuseLightTarget;

    /// <summary>Accumulated specular light.</summary>
    [FieldOffset(0x658)]
    [Source("function 232AE20, \"specularAccTarget\"")]
    public GXRenderToTexture SpecularLightTarget;

    [FieldOffset(0x6C0)]
    [Source("function 2329D80 names it \"EmissiveRT\"")]
    public GXRenderToTexture EmissiveTarget;

    [FieldOffset(0x728)]
    [Source("debug menu \"Glow\" (2322830) shows its texture; made in 232A960 or 232AE20")]
    public GXRenderToTexture GlowTarget;

    /// <summary>The output goes straight to the swap chain's back buffer.</summary>
    [FieldOffset(0x790)]
    [Source("function 23277A0 sets it; the output texture is then taken from the graphics device")]
    public bool UsesBackBuffer;

    /// <summary>Per-pixel motion used by motion blur.</summary>
    [FieldOffset(0x798)]
    [Source("function 23277A0, \"VelocityRT\"")]
    public GXRenderToTexture VelocityTarget;

    /// <summary>Direction in which fur is blurred.</summary>
    [FieldOffset(0x800)]
    [Source("debug menu \"FurDirectionTarget\" (2322830) shows its texture; made with MotionBlurFilter2")]
    public GXRenderToTexture FurDirectionTarget;

    /// <summary>Screen space reflections.</summary>
    [FieldOffset(0x868)]
    [Source("debug menu \"Screen Space Reflections\" (2322830) shows its texture; 23277A0 hands it to the reflection object")]
    public GXRenderToTexture SsrTarget;

    [FieldOffset(0x8D0)]
    public GXRenderToTexture GXRenderToTexture;

    /// <summary>Smaller buffer for effects drawn at reduced resolution.</summary>
    [FieldOffset(0x938)]
    [Source("debug menu \"ScaleRenderTarget\" (2322830) shows its texture")]
    public GXRenderToTexture ScaleTarget;

    /// <summary>Glow of what is drawn into ScaleTarget.</summary>
    [FieldOffset(0x9A0)]
    [Source("debug menu \"ScaleGlowRenderTarget\" (2322830) shows its texture")]
    public GXRenderToTexture ScaleGlowTarget;

    /// <summary>Buffer for effects drawn at a quarter of the resolution.</summary>
    [FieldOffset(0xA08)]
    [Source("debug menu \"Scale4x4RenderTarget\" (2322830) shows its texture")]
    public GXRenderToTexture Scale4x4Target;

    [FieldOffset(0xA70)]
    [Source("function 23277A0 points it at the \"DepthTexture\" it made; debug menu \"ResolveDepthTexture\"")]
    public GXDepthStencilBuffer* CurrentDepthTexture;

    [FieldOffset(0xA78)]
    [Source("function 23277A0 names it \"DepthTileTexture\"")]
    public GXTexture2D* DepthTileTexture;

    [FieldOffset(0xA80)]
    [Source("function 232ACC0 names it \"HiZTexture\"")]
    public GXTexture2D* HiZTexture;

    [FieldOffset(0xA88)]
    [Source("function 23277A0 names it \"DepthTexture\"")]
    public GXDepthStencilBuffer* DepthTexture;

    [FieldOffset(0xA90)]
    [Source("debug menu \"WaterWaveTarget\" (2322830) shows its texture")]
    public GXRenderToTexture WaterWaveTarget;

    [FieldOffset(0xAF8)]
    public GXRenderToTexture GXRenderToTexture_AF8;

    [FieldOffset(0xB60)]
    public GXRenderToTexture GXRenderToTexture_B60;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xBC8)]
    public ulong Unk_BC8;

    /// <summary>Copy of the scene colour that shaders can read.</summary>
    [FieldOffset(0xBD0)]
    [Source("debug menu \"ResolveRenderTarget\" (2322830)")]
    public GXRenderTarget2D* ResolveTarget;

    [FieldOffset(0xBD8)]
    [Source("function 2329D80 makes it; debug menu \"GBuffer0\" (2322830)")]
    public GXRenderTarget2D* GBuffer0Copy;

    [FieldOffset(0xBE0)]
    [Source("function 2329D80 makes it; debug menu \"GBuffer1\" (2322830)")]
    public GXRenderTarget2D* GBuffer1Copy;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXAtomicReferenceCountObject+0 (on GXBS::GXRenderTarget2D); compared with the result of 2415530; compared with 0.</summary>
    [FieldOffset(0xBE8)]
    public ulong Unk_BE8;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXAtomicReferenceCountObject+0 (on GXBS::GXRenderTarget2D); compared with the result of 2415530; compared with 0.</summary>
    [FieldOffset(0xBF0)]
    public ulong Unk_BF0;

    /// <summary>Scene colour of the previous frame.</summary>
    [FieldOffset(0xBF8)]
    [Source("debug menu \"Prev HDR\" (2322830) shows its texture")]
    public GXRenderToTexture PreviousHdrTarget;

    [FieldOffset(0xC60)]
    [Source("debug menu \"AOFields RenderTarget\" (2322830) shows its texture")]
    public GXRenderToTexture AOFieldsTarget;

    [FieldOffset(0xCC8)]
    [Source("debug menu \"AOFields Receiver\" (2322830) shows its texture")]
    public GXRenderToTexture AOFieldsReceiverTarget;

    [FieldOffset(0xD30)]
    [Source("constructor 2319220")]
    public GXSSAOFilter SsaoFilter;

    /// <summary>Preview of an irradiance volume capture; only made on request.</summary>
    [FieldOffset(0xFD0)]
    [Source("function 2320500 makes it for the debug menu's \"Irradiance Volume Capture Preview\" (231EDC0)")]
    public nint IrradianceVolumeCapture;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xFD8)]
    public ulong Unk_FD8;

    /// <summary>Shadows of the directional light.</summary>
    [FieldOffset(0x1290)]
    [Source("constructor 2319220; debug menu \"Cascade Shadow\" (2322830)")]
    public GXCascadedShadowScene CascadedShadow;

    /// <summary>Directional shadows of things that don't move, kept between frames.</summary>
    [FieldOffset(0x3E80)]
    [Source("constructor 2319220; debug menu \"Static Shadow Cache\" (2322830)")]
    public GXCascadedShadowScene StaticShadowCache;

    [FieldOffset(0x6A70)]
    [Source("constructor 2319220; debug menu \"Compartment Shadow\" (2322830)")]
    public GXCompartmentShadowScene CompartmentShadow;

    /// <summary>Shadow map seen from above.</summary>
    [FieldOffset(0x8D80)]
    [Source("constructor 2319220; debug menu \"Above Shadow\" (231D050)")]
    public GXAboveShadowManager AboveShadow;

    [FieldOffset(0xBA88)]
    [Source("function 23277A0 gives the child context the address of the parent's CascadedShadow")]
    public GXCascadedShadowScene* ParentCascadedShadow;

    [FieldOffset(0xBA90)]
    [Source("function 23277A0 gives the child context the address of the parent's StaticShadowCache")]
    public GXCascadedShadowScene* ParentStaticShadowCache;

    /// <summary>Shadow of the directional light collected in screen space.</summary>
    [FieldOffset(0xBA98)]
    [Source("constructor 2319220; debug menu \"Screen Space Shadow\" (2322830)")]
    public GXScreenSpaceShadow ScreenSpaceShadow;

    [FieldOffset(0xBAE0)]
    [Source("function 23277A0 makes it")]
    public GXScreenSpaceShadowImpl* ScreenSpaceShadowImpl;

    [FieldOffset(0xBAE8)]
    [Source("constructor 2319220; debug menu \"View Space Shadow Volume\" (2322830)")]
    public GXViewSpaceShadowVolume ViewSpaceShadowVolume;

    [FieldOffset(0xBB30)]
    [Source("constructor 2319220")]
    public GXAntiAliasingFilter AntiAliasingFilter;

    [FieldOffset(0xBD60)]
    [Source("constructor 2319220")]
    public GXGlowFilter GlowFilter;

    [FieldOffset(0xBE10)]
    [Source("constructor 2319220; debug menu \"Sea Wave\" (231D050)")]
    public GXSeaWaveRenderObj SeaWave;

    /// <summary>Ripples made by things that move in water.</summary>
    [FieldOffset(0xBE90)]
    [Source("constructor 2319220; debug menu \"Water Interaction Simulation\" (231D050)")]
    public GXWaterInteractionManager WaterInteraction;

    /// <summary>Screen space reflections.</summary>
    [FieldOffset(0xBFA0)]
    [Source("25C9E00 and 25CA850 work on it when IsSsrActive is set")]
    public GXSsrRenderer* SsrRenderer;

    [FieldOffset(0xBFA8)]
    [Source("constructor 2319220; debug menu \"SkySimulation\" (231D050)")]
    public GXSkySimulation SkySimulation;

    /// <summary>Settings of the fog volumes and the half and quarter size buffers they are drawn into.</summary>
    [FieldOffset(0xBFD0)]
    [Source("function 23277A0 makes it with 20h bytes when bit 40 of FeatureFlags is set; its debug page (25C90D0) is called \"FogVolumeSceneParameter\"")]
    public nint FogVolumeSceneParameter;

    [FieldOffset(0xBFD8)]
    [Source("constructor 2319220")]
    public GXToneMapFilter* ToneMapFilter;

    [FieldOffset(0xC010)]
    [Source("constructor 2319220; 23277A0 sets it up")]
    public GXOutlineFilter* OutlineFilter;

    [FieldOffset(0xC018)]
    [Source("constructor 2319220")]
    public GXSceneBokehFilter* SceneBokehFilter;

    /// <summary>Makes smaller copies of the scene depth.</summary>
    [FieldOffset(0xC020)]
    [Source("constructor 2319220")]
    public GXDepthScaleFilter DepthScaleFilter;

    /// <summary>Depth of field.</summary>
    [FieldOffset(0xC118)]
    [Source("constructor 2319220")]
    public GXLensSimulationFilter2* LensSimulationFilter;

    [FieldOffset(0xC120)]
    [Source("constructor 2319220; 2320BD0 gives it the blended rows of slot 6")]
    public GXMotionBlurFilter* MotionBlurFilter;

    /// <summary>Motion blur of fur.</summary>
    [FieldOffset(0xC128)]
    [Source("constructor 2319220; debug menu \"Fur Motion Blur\" (2322830); 2320BD0 gives it the blended rows of slot 29")]
    public GXMotionBlurFilter* MotionBlurFilter2;

    /// <summary>Draws wet surfaces.</summary>
    [FieldOffset(0xC138)]
    [Source("23277A0 creates it when the feature is on; 24FABC0 loads the GXRend_Wet shaders")]
    public GXWetRenderer* WetRenderer;

    /// <summary>Shadows of clouds on the ground.</summary>
    [FieldOffset(0xC140)]
    [Source("function 23277A0 makes it; 2320BD0 gives it the blended rows of slot 14")]
    public GXCloudShadow* CloudShadow;

    /// <summary>Ray tracing textures and settings.</summary>
    [FieldOffset(0xC148)]
    [Source("2320BD0 and 2326AF0 work on it; debug menu \"RayTracing\"")]
    public GXSceneRayTracing* RayTracing;

    /// <summary>The camera is under water.</summary>
    [FieldOffset(0xC150)]
    [Source("debug menu \"Inside Water Mode\" (2322830); 231CD40 hands it to the shaders")]
    public bool IsInsideWater;

    /// <summary>IsInsideWater keeps its value.</summary>
    [FieldOffset(0xC151)]
    [Source("debug menu \"Ignore Set Inside Water Mode\" (2322830)")]
    public bool IgnoresInsideWater;

    [FieldOffset(0xC152)]
    [Source("debug menu \"Enable SSAO\" (231C530)")]
    public bool IsSSAOActive;

    [FieldOffset(0xC153)]
    [Source("debug menu \"Enable Motion Blur\" (231C530); gates its GPARAM update in 2320BD0")]
    public bool IsMotionBlurActive;

    /// <summary>Motion blur of fur is on.</summary>
    [FieldOffset(0xC154)]
    [Source("function 2320BD0 updates MotionBlurFilter2 only when it is set")]
    public bool IsMotionBlur2Active;

    [FieldOffset(0xC155)]
    [Source("debug menu \"Enable AntiAliasing\" (231C530)")]
    public bool IsAntiAliasingActive;

    [FieldOffset(0xC156)]
    [Source("debug menu \"Enable Directional Shadow\" (231C530)")]
    public bool IsShadowActive;

    [FieldOffset(0xC157)]
    [Source("debug menu \"Enable Static Shadow Cache\" (231C530)")]
    public bool IsStaticShadowCacheActive;

    [FieldOffset(0xC158)]
    [Source("debug menu \"Enable Compartment Shadow\" (231C530)")]
    public bool IsCompartmentShadowActive;

    [FieldOffset(0xC159)]
    [Source("debug menu \"Enable Above Shadow\" (231C530)")]
    public bool IsAboveShadowActive;

    [FieldOffset(0xC15A)]
    [Source("debug menu \"Enable Dynamic Lights\" (231C530); function 24B6D10 tests it")]
    public bool AreDynamicLightsActive;

    [FieldOffset(0xC15B)]
    [Source("debug menu \"Enable Dynamic Light Shadows\" (231C530); function 24BE250 tests it")]
    public bool AreDynamicLightShadowsActive;

    [FieldOffset(0xC15C)]
    [Source("function 23277A0 sets it when DepthScaleFilter has been set up, else clears it")]
    public bool IsDepthScaleActive;

    [FieldOffset(0xC15D)]
    [Source("debug menu \"Enable Lens Simulation\" (231C530); 23277A0 clears it when it makes the newer filter")]
    public bool IsOldLensSimulationActive;

    [FieldOffset(0xC15E)]
    [Source("debug menu \"Enable Lens Simulation2\" (231C530); set by 23277A0 together with clearing C15Dh when it sets up LensSimulationFilter")]
    public bool IsLensSimulationActive;

    /// <summary>Effects may be drawn into the smaller buffer.</summary>
    [FieldOffset(0xC15F)]
    [Source("debug menu \"Enable Scale Render\" (231C530)")]
    public bool IsScaleRenderActive;

    [FieldOffset(0xC161)]
    [Source("debug menu \"Enable Screen Space Reflections\" (231C530); gates its GPARAM update in 2320BD0")]
    public bool IsSsrActive;

    [FieldOffset(0xC162)]
    [Source("debug menu \"Enable SSS\" (231C530); set by 232AE20 when bit 22 of FeatureFlags is set, tested by 24C1E90")]
    public bool IsSubsurfaceScatteringActive;

    [FieldOffset(0xC163)]
    [Source("debug menu \"Enable Water Ripple Effect\" (231C530)")]
    public bool IsWaterRippleActive;

    [FieldOffset(0xC164)]
    [Source("debug menu \"Enable Water Interaction Simulation\" (231C530); gates its GPARAM update in 2320BD0")]
    public bool IsWaterInteractionActive;

    [FieldOffset(0xC165)]
    [Source("function 23277A0 sets it when GlowFilter has been set up")]
    public bool IsGlowActive;

    [FieldOffset(0xC167)]
    [Source("debug menu \"Enable Sea Wave\" (231C530)")]
    public bool IsSeaWaveActive;

    [FieldOffset(0xC168)]
    [Source("debug menu \"Enable AO Fields\" (231C530)")]
    public bool AreAOFieldsActive;

    [FieldOffset(0xC169)]
    [Source("debug menu \"Enable EnvMap Region\" (231C530)")]
    public bool IsEnvMapRegionActive;

    [FieldOffset(0xC16A)]
    [Source("debug menu \"Enable Wet\" (231C530)")]
    public bool IsWetActive;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (unpcklps a calculation with GXSceneContext&lt;GXSR::GXSceneContext&gt;+C1A0).</summary>
    [FieldOffset(0xC1A0)]
    public Vector4 Unk_C1A0;

    /// <summary>Sum of the shifts of the world origin so far.</summary>
    [FieldOffset(0xC1B0)]
    [Source("23205C0 adds every shift of the world origin to it, the same shift that the shadow scenes and the sky get")]
    public Vector4 WorldShift;

    [FieldOffset(0xC240)]
    [Source("debug menu \"Camera Blur (for Test)\" (231C530)")]
    public bool IsCameraBlurTest;

    /// <summary>35 pairs of GPARAM bank and ID to blend from, one per GPARAM type: 0 SettingInfo, 1 tone map, 2 depth of field, 3 bloom, 4 colour grading, 5 feedback blur, 6 motion blur, 7 anti-aliasing, 8 SSAO, 9 light shaft, 10 shadow, 11 glow filter, 12 paraffin filter, 14 cloud shadow, 15 sea wave, 17 water interaction, 19 ambient occlusion fields, 26 wet, 28 volumetric fog (given to SkySimulation), 29 fur motion blur, 31 EnvironmentConfig, 32 above shadow, 34 HDR colour correction.</summary>
    [FieldOffset(0xC2B0)]
    [Source("the debug menu (2322830) names the pairs; 2320BD0 looks up the GPARAM rows with them")]
    public fixed int GparamFromIds[70];

    /// <summary>35 pairs of GPARAM bank and ID to blend to, in the same order as GparamFromIds.</summary>
    [FieldOffset(0xC3C8)]
    [Source("second set of pairs, blended by the matching weight in 2320BD0")]
    public fixed int GparamToIds[70];

    /// <summary>Blend weight from the first row to the second, 0 to 1, one per slot of GparamFromIds.</summary>
    [FieldOffset(0xC4E0)]
    [Source("debug menu \"InterpRatio\" (2322830), one per type")]
    public fixed float GparamBlends[35];

    /// <summary>Not named yet. Seen: copied to GXSceneContext&lt;GXSR::GXSceneContext&gt;+C56D; set to 0.</summary>
    [FieldOffset(0xC56C)]
    public byte Unk_C56C;

    /// <summary>The background colour is not taken from the GPARAM.</summary>
    [FieldOffset(0xC574)]
    [Source("function 2320BD0 leaves BackgroundColor alone when it is set")]
    public bool KeepsBackgroundColor;

    /// <summary>IsCameraFadeEnabled keeps its value.</summary>
    [FieldOffset(0xC575)]
    [Source("debug menu \"Ignore Set Camera (Dither) Fade Enable\" (2322830)")]
    public bool IgnoresCameraFadeChanges;

    [FieldOffset(0xC578)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Depth is copied again after the forward opaque pass.</summary>
    [FieldOffset(0xC5A8)]
    [Source("debug menu \"Post ForwardOpaque - DepthResolve\" (2322830); 24B6D10 tests it")]
    public bool ResolvesDepthAfterOpaque;

    /// <summary>Smaller depth is made again after the forward opaque pass.</summary>
    [FieldOffset(0xC5A9)]
    [Source("debug menu \" - Post ForwardOpaque - DepthScale\" (2322830)")]
    public bool ScalesDepthAfterOpaque;

    /// <summary>Depth is copied again after the transparent pass.</summary>
    [FieldOffset(0xC5AA)]
    [Source("debug menu (2322830) lists it above \" - Post Transparent - DepthScale\"; 24B6D10 tests it")]
    public bool ResolvesDepthAfterTransparent;

    /// <summary>Smaller depth is made again after the transparent pass.</summary>
    [FieldOffset(0xC5AB)]
    [Source("debug menu \" - Post Transparent - DepthScale\" (2322830)")]
    public bool ScalesDepthAfterTransparent;

    /// <summary>Checkerboard rendering copies depth at full resolution.</summary>
    [FieldOffset(0xC5AC)]
    [Source("debug menu \"CB Full Resolution Depth Resolve\" (2322830)")]
    public bool UsesFullResolutionDepth;

    [FieldOffset(0xC5AD)]
    public byte Unk_C5AD;

    /// <summary>Effects from the smaller buffer are upscaled along depth edges, where EffectUpscaleAllowed permits it.</summary>
    [FieldOffset(0xC5AE)]
    [Source("debug menu \"ScaleRender : Bilateral UpScale\" (2322830); function 24C1F50 tests it")]
    public bool UsesBilateralUpscale;

    /// <summary>Exposure is worked out from the tone mapping.</summary>
    [FieldOffset(0xC5AF)]
    [Source("debug menu \"AutoAdjustPreExposure\"; 2320BD0 then sets Exposure from the tone map filter each update")]
    public bool ExposureFollowsToneMap;

    /// <summary>Added to the exposure, in stops.</summary>
    [FieldOffset(0xC5B0)]
    [Source("debug menu \"AutoAdjustPreExposureOffset\"; 2320BD0 adds it to the base 2 logarithm of the tone map filter's ExposureScale")]
    public float ExposureBias;

    /// <summary>Test switch: the exposure changes at random every frame.</summary>
    [FieldOffset(0xC5B4)]
    [Source("debug menu \"PreExposureRandomTest\"; 2320BD0 sets Exposure to a random number from -8 to 8 each update when it is set")]
    public bool RandomizesExposure;

    /// <summary>Exposure in stops.</summary>
    [FieldOffset(0xC5B8)]
    [Source("debug menu \"PreExposure(Test)\"; base 2 logarithm of the tone map filter's ExposureScale plus ExposureBias, 2320BD0; copied to the child context")]
    public float Exposure;

    [FieldOffset(0xC5BC)]
    [Source("debug menu \"TimeOfDay\" (2322830); 231CD40 hands it to the shaders")]
    public float TimeOfDay;

    /// <summary>Shift of the world origin so far, modulo BaseShiftLength, so that patterns tied to the world stay in place.</summary>
    [FieldOffset(0xC5C0)]
    [Source("function 23205C0 adds each shift of the world origin and wraps it at BaseShiftLength; 231CD40 hands it to the shaders")]
    public Vector4 WrappedWorldShift;

    /// <summary>Distance after which WrappedWorldShift starts again.</summary>
    [FieldOffset(0xC5D0)]
    [Source("debug menu \"BaseShiftAmount\" (2322830); 23205C0 wraps WrappedWorldShift at it; starts at 128")]
    public float BaseShiftLength;

    [FieldOffset(0xC5D5)]
    [Source("debug menu \"Disable Object Motion Blur\" (2322830); 231CD40 hands it to the shaders")]
    public bool DisablesObjectMotionBlur;

    /// <summary>What the height of the volumetric fog is measured from: the first entry is the camera, the second FogReferencePosition.</summary>
    [FieldOffset(0xC5D8)]
    [Source("debug menu \"VFogHeightRefMode\" (2322830)")]
    public int FogHeightMode;

    /// <summary>Position the volumetric fog's height is measured from.</summary>
    [FieldOffset(0xC5E0)]
    [Source("debug menu \"VFogRefPosition\" (2322830); moved with the world origin by 23205C0")]
    public Vector4 FogReferencePosition;

    /// <summary>Hue shift of the environment map, in radians.</summary>
    [FieldOffset(0xC5F0)]
    [Source("debug menu \"Hue\" under \"EnvMapColorConvert\" (2322830); 2320BD0 copies it from the EnvironmentConfig GPARAM")]
    public float EnvMapHue;

    /// <summary>Saturation of the environment map, 1 for unchanged.</summary>
    [FieldOffset(0xC5F4)]
    [Source("debug menu \"Saturate\"; 2320BD0 copies it from the EnvironmentConfig GPARAM")]
    public float EnvMapSaturation;

    /// <summary>Shift of each colour channel of the environment map.</summary>
    [FieldOffset(0xC5F8)]
    [Source("debug menu \"Shift\"; 2320BD0 copies it from the EnvironmentConfig GPARAM")]
    public Vector4 EnvMapColorShift;

    /// <summary>Scale of each colour channel of the environment map.</summary>
    [FieldOffset(0xC608)]
    [Source("debug menu \"Scale\"; 2320BD0 copies it from the EnvironmentConfig GPARAM")]
    public Vector4 EnvMapColorScale;

    /// <summary>The environment map colour is not taken from the GPARAM.</summary>
    [FieldOffset(0xC618)]
    [Source("debug menu \"Ignore Set FromOutside\"; 2320BD0 leaves the colour members alone when it is set")]
    public bool KeepsEnvMapColor;

    /// <summary>Direction of the light that casts the shadow.</summary>
    [FieldOffset(0xC61C)]
    [Source("debug menu \"Angle\" under \"Shadow Param\" (2322830)")]
    public Vector2 ShadowLightAngle;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0xC628)]
    public ulong Unk_C628;

    /// <summary>Not named yet. Seen: set to a new object of 68h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of GXSR::GXSceneContext+C630.</summary>
    [FieldOffset(0xC630)]
    public GXSceneContext_C630* Unk_C630;
}
