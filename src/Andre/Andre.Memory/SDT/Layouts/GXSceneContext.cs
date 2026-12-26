using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSceneContext</summary>
[GameClass("GXSR::GXSceneContext", Vtable = 0x323C8E0, Size = 0x112E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x112E0)]
public unsafe struct GXSceneContext
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::GXSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXSystemMessageListener;

    /// <summary>Allocator used for the context and its sub-objects.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 13CB60 stores its argument; 13DD90 passes it on to the child context")]
    public nint Allocator;

    /// <summary>Render width in pixels.</summary>
    [FieldOffset(0x20)]
    [Source("13DD90 copies it from its settings argument and creates every render target with it")]
    public uint Width;

    /// <summary>Render height in pixels.</summary>
    [FieldOffset(0x24)]
    [Source("13DD90 copies it from its settings argument and creates every render target with it")]
    public uint Height;

    /// <summary>Samples per pixel. Above 1 the scene is drawn into the multisampled targets.</summary>
    [FieldOffset(0x30)]
    [Source("13FB90 creates the multisampled targets only when it is above 1")]
    public uint SampleCount;

    [FieldOffset(0x34)]
    [Source("13FB90 passes it with SampleCount when it creates the multisampled targets")]
    public uint SampleQuality;

    /// <summary>Which of the graphics device's outputs the picture is shown on.</summary>
    [FieldOffset(0x3C)]
    [Source("15D4A0 uses it as index into the device's table of outputs to find the back buffer")]
    public uint SwapChainIndex;

    /// <summary>Texture the picture is drawn into instead of the back buffer, or null.</summary>
    [FieldOffset(0x40)]
    [Source("13DD90 copies it from its settings; 15D4A0 treats it as an output of its own instead of the back buffer")]
    public nint OutputTexture;

    /// <summary>Depth buffer that belongs to OutputTexture, or null to make one.</summary>
    [FieldOffset(0x48)]
    [Source("13DD90 copies it from its settings and gives it to OutputTarget as the depth buffer; 15D4A0 checks it beside OutputTexture")]
    public nint OutputDepthTexture;

    /// <summary>Which effects this context may use, one bit per effect: 0 sun shadow, 2 screen space shadow (needs 0 too), 3 ambient occlusion, 4 anti-aliasing, 5 motion blur, 8 scaled effects, 9 haze for each object, 11 screen space reflections, 13 deferred shading, 14 child context, 15 ripples, 16 water interaction, 20 glow, 21 smooth cut-out textures, 22 subsurface scattering, 23 sea waves, 26 occlusion fields, 27 environment map regions, 28 kept shadows, 29 view space shadow volume, 30 wetness, 32 shadow from above, 34 outline, 35 volumetric fog, 36 scene bokeh, 40 depth of field, 41 bloom, 42 colour grading.</summary>
    [FieldOffset(0x50)]
    [Source("13DD90 tests it bit by bit when creating targets and filters; 140FA0 tests bits 41 and 42, 140AA0 bit 22")]
    public ulong FeatureFlags;

    /// <summary>The picture goes to the graphics device's own output.</summary>
    [FieldOffset(0x58)]
    [Source("13DD90: the target textures are then taken from the graphics device's output SwapChainIndex")]
    public bool UsesDeviceOutput;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x5B)]
    public byte Unk_5B;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x5C)]
    public byte Unk_5C;

    /// <summary>The scene colour uses the smaller format without alpha.</summary>
    [FieldOffset(0x62)]
    [Source("1459A0; label \"Use R11G11B10F HDRFormat\"")]
    public bool UsesR11G11B10;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x88)]
    public byte Unk_88;

    /// <summary>The render targets and filters have been created.</summary>
    [FieldOffset(0x90)]
    [Source("13DD90 sets it at the end of target creation; it guards the listeners in 141F00")]
    public bool IsCreated;

    /// <summary>Packed background colour of the scene, red in the lowest byte. Only the entry blended from is used.</summary>
    [FieldOffset(0x94)]
    [Source("140FA0 writes it from the SettingInfo GPARAM; label \"BG Color\" in 1459A0")]
    public uint BackgroundColor;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x9C)]
    public uint Unk_9C;

    /// <summary>How the scene is lit: 0 forward, 1 deferred.</summary>
    [FieldOffset(0xA0)]
    [Source("1459A0; value list")]
    public int ShadingMode;

    /// <summary>How shadows are applied: 1 in the model shaders, 3 in screen space.</summary>
    [FieldOffset(0xA4)]
    [Source("1459A0; value list; the constructor 13CB60 sets 1")]
    public int ShadowMode;

    /// <summary>Edge smoothing for cut-out textures: 0 none, 1 super-sampling, 2 alpha to coverage.</summary>
    [FieldOffset(0xA8)]
    [Source("1459A0; label \"AlphaTest AntiAliasing\" and its value list")]
    public int AlphaTestAntiAliasing;

    /// <summary>Which sides of surfaces are drawn: 0 normal, 1 flipped, 2 both.</summary>
    [FieldOffset(0xAC)]
    [Source("1459A0; label \"Cull Mode\" with the values \"Normal\", \"Flip\" and \"None\"; 13CB60 sets 0")]
    public byte CullMode;

    [FieldOffset(0xAD)]
    [Source("1459A0; label \"DepthTest - ExcludeEqual\"")]
    public bool DepthTestExcludesEqual;

    /// <summary>Things close to the camera fade out in a dot pattern.</summary>
    [FieldOffset(0xAE)]
    [Source("1459A0; label \"Camera (Dither) Fade Enable\"")]
    public bool IsCameraFadeEnabled;

    /// <summary>Direction of the sun shadow as two angles. The members from here to ShadowColor are the blended shadow settings.</summary>
    [FieldOffset(0xB0)]
    [Source("2BCA80 blends it from the two shadow GPARAM entries; 1421C0 passes this block to the shadow scenes")]
    public Vector2 ShadowAngle;

    /// <summary>Direction of the sun shadow. Used when ShadowLightBankId or ShadowLightId is -1.</summary>
    [FieldOffset(0xC0)]
    [Source("2BCA80 works it out from ShadowAngle; 142360 returns it when no light is named")]
    public Vector4 ShadowDirection;

    /// <summary>Light bank id of the light whose direction the sun shadow follows, or -1 to use ShadowDirection. Light to blend from.</summary>
    [FieldOffset(0xD0)]
    [Source("144E90; label \"LightBankId\"; 2BCA80 copies it from the shadow GPARAM entry; 142360 looks the light up in the light bank with it")]
    public int ShadowLightBankId;

    /// <summary>Id of that light in its bank, or -1.</summary>
    [FieldOffset(0xD4)]
    [Source("144E90; label \"LightId\"; 2BCA80 copies it like ShadowLightBankId; 142360 looks the light up with it")]
    public int ShadowLightId;

    /// <summary>Light bank id of the light to blend to.</summary>
    [FieldOffset(0xD8)]
    [Source("2BCA80 takes it from the entry that is blended to; 169080 blends the two lights")]
    public int ShadowLightBankIdTo;

    /// <summary>Id of the light to blend to.</summary>
    [FieldOffset(0xDC)]
    [Source("2BCA80 takes it from the entry that is blended to; 169080 blends the two lights")]
    public int ShadowLightIdTo;

    /// <summary>Weight of the light that is blended to.</summary>
    [FieldOffset(0xE0)]
    [Source("2BCA80 stores the blend weight; 169080 blends the two lights with it")]
    public float ShadowLightBlend;

    [FieldOffset(0xE8)]
    [Source("2BCA80 stores the blend weight it used")]
    public float ShadowBlend;

    /// <summary>Distance in metres where shadows start.</summary>
    [FieldOffset(0xEC)]
    [Source("144E90; label \"Near\"; blended by 2BCA80")]
    public float ShadowNear;

    /// <summary>Distance in metres where shadows start to fade out.</summary>
    [FieldOffset(0xF0)]
    [Source("144E90; label \"Far Fade Start\"; blended by 2BCA80")]
    public float ShadowFarFadeStart;

    /// <summary>Metres over which shadows fade out.</summary>
    [FieldOffset(0xF4)]
    [Source("144E90; label \"Far Fade Dist\"; blended by 2BCA80")]
    public float ShadowFarFadeDistance;

    /// <summary>Distances in metres where one cascade ends and the next begins.</summary>
    [FieldOffset(0xF8)]
    [Source("144E90; labels \"Cascade Dist 0->1\", \"1->2\" and \"2->3\"; blended by 2BCA80")]
    public fixed float ShadowCascadeSplits[3];

    /// <summary>Width of the blend between two cascades, as a part of the split distance.</summary>
    [FieldOffset(0x104)]
    [Source("144E90; label \"Cascade Fade Range Scale\"")]
    public float ShadowCascadeFadeScale;

    /// <summary>How shadow edges are smoothed: 0 PCF4, 1 PCF9, 2 soft.</summary>
    [FieldOffset(0x10C)]
    [Source("144E90; label \"FilterMode\" and its value list; 2BCA80 takes it from the later entry")]
    public int ShadowFilterMode;

    [FieldOffset(0x110)]
    [Source("144E90; label \"Depth Offset\"; blended by 2BCA80")]
    public float ShadowDepthOffset;

    /// <summary>Depth of the box the shadow is drawn from.</summary>
    [FieldOffset(0x120)]
    [Source("144E90; label \"Volume Depth\"; blended by 2BCA80")]
    public float ShadowVolumeDepth;

    [FieldOffset(0x128)]
    [Source("144E90; label \"Depth Bias\"; 2BCA80 blends it as a whole number")]
    public int ShadowDepthBias;

    [FieldOffset(0x12C)]
    [Source("144E90; label \"Slope Scaled Depth Bias\"; 2BCA80 takes it from the later entry")]
    public float ShadowSlopeScaledDepthBias;

    /// <summary>The back sides of models are drawn into the shadow map.</summary>
    [FieldOffset(0x130)]
    [Source("144E90; label \"Shadow Model Cull Flip\"")]
    public bool FlipsShadowModelCulling;

    /// <summary>Moves the cascades in whole texels so shadow edges do not shimmer.</summary>
    [FieldOffset(0x131)]
    [Source("144E90; label \"AlignTexel\"")]
    public bool AlignsShadowTexel;

    [FieldOffset(0x134)]
    [Source("144E90; label \"DepthRate\" of the screen space shadow")]
    public float ScreenSpaceShadowDepthRate;

    [FieldOffset(0x138)]
    [Source("144E90; label \"DepthScale\" of the screen space shadow")]
    public float ScreenSpaceShadowDepthScale;

    [FieldOffset(0x13C)]
    [Source("144E90; label \"KernelScale\" of the screen space shadow")]
    public float ScreenSpaceShadowKernelScale;

    [FieldOffset(0x140)]
    [Source("144E90; label \"DepthOffsetScale\" of the screen space shadow")]
    public float ScreenSpaceShadowOffsetScale;

    [FieldOffset(0x144)]
    [Source("144E90; label \"Blur Count\" of the screen space shadow")]
    public int ScreenSpaceShadowBlurCount;

    [FieldOffset(0x148)]
    [Source("144E90; label \"Blur Radius\" of the screen space shadow")]
    public float ScreenSpaceShadowBlurRadius;

    /// <summary>The shadow samples move each frame and are averaged by the anti-aliasing.</summary>
    [FieldOffset(0x14C)]
    [Source("144E90; label \"TempAA Auto Jitter\" of the screen space shadow")]
    public bool ScreenSpaceShadowAutoJitter;

    /// <summary>Packed shadow colour, opaque black at first. The GPARAM does not change it.</summary>
    [FieldOffset(0x150)]
    [Source("144E90 shows it with the colour editor, label \"Shadow Color\"; 13BAF0 sets FF000000h; 2BCA80 leaves it as it is")]
    public uint ShadowColor;

    /// <summary>Smaller context that is rendered along with this one.</summary>
    [FieldOffset(0x210)]
    [Source("13DD90 makes it with this context's allocator and sets it up with this context as parent")]
    public GXSceneContext* ChildContext;

    /// <summary>Target that receives the finished picture.</summary>
    [FieldOffset(0x218)]
    [Source("13DD90 creates it or replaces it by the back buffer")]
    public GXRenderToTexture OutputTarget;

    /// <summary>Scene colour before tone mapping.</summary>
    [FieldOffset(0x280)]
    [Source("13FB90 creates it; label \"HDRRenderTarget\" in 1459A0")]
    public GXRenderToTexture HdrTarget;

    /// <summary>Scene depth.</summary>
    [FieldOffset(0x2E8)]
    [Source("13DD90 creates it with the depth buffer of OutputTarget")]
    public GXRenderToTexture DepthTarget;

    [FieldOffset(0x350)]
    [Source("13FF90 creates it; label \"GBuffer RT0\" in 1459A0")]
    public GXRenderToTexture GBuffer0;

    [FieldOffset(0x3B8)]
    [Source("13FF90 creates it; label \"GBuffer RT1\" in 1459A0")]
    public GXRenderToTexture GBuffer1;

    [FieldOffset(0x420)]
    [Source("1459A0; label \"GBuffer RT2\"")]
    public GXRenderToTexture GBuffer2;

    [FieldOffset(0x488)]
    [Source("1459A0; label \"GBuffer RT3\"")]
    public GXRenderToTexture GBuffer3;

    /// <summary>Accumulated diffuse light.</summary>
    [FieldOffset(0x4F0)]
    [Source("1459A0; label \"LightAcc\"")]
    public GXRenderToTexture LightTarget;

    /// <summary>Accumulated specular light.</summary>
    [FieldOffset(0x558)]
    [Source("1459A0; label \"SpecAcc\"")]
    public GXRenderToTexture SpecularTarget;

    /// <summary>Work image for the diffuse light.</summary>
    [FieldOffset(0x5C0)]
    [Source("1459A0; label \"Light Acc(DiffWork)\"")]
    public GXRenderToTexture LightWorkTarget;

    /// <summary>Work image for the specular light.</summary>
    [FieldOffset(0x628)]
    [Source("1459A0; label \"Light Acc(SpecWork)\"")]
    public GXRenderToTexture SpecularWorkTarget;

    [FieldOffset(0x690)]
    [Source("13FF90 creates it; label \"Emissive\" in 1459A0")]
    public GXRenderToTexture EmissiveTarget;

    [FieldOffset(0x6F8)]
    [Source("1459A0; label \"Glow\"")]
    public GXRenderToTexture GlowTarget;

    /// <summary>Light that enters the surface, for subsurface scattering.</summary>
    [FieldOffset(0x760)]
    [Source("1459A0; label \"Irradiance(SSS)\"")]
    public GXRenderToTexture IrradianceTarget;

    /// <summary>The output goes straight to the swap chain's back buffer.</summary>
    [FieldOffset(0x7C8)]
    [Source("15D4A0 takes the output texture from the graphics device's output list when it is set")]
    public bool UsesBackBuffer;

    /// <summary>Multisampled counterpart of OutputTarget.</summary>
    [FieldOffset(0x7D0)]
    [Source("13CB60 sets this second set of targets up in the order of the first; 13DD90 creates it")]
    public GXRenderToTexture MultisampledOutputTarget;

    /// <summary>Multisampled counterpart of HdrTarget.</summary>
    [FieldOffset(0x838)]
    [Source("second set of targets (13CB60); 13FB90 creates it when SampleCount is above 1")]
    public GXRenderToTexture MultisampledHdrTarget;

    /// <summary>Multisampled counterpart of DepthTarget.</summary>
    [FieldOffset(0x8A0)]
    [Source("second set of targets (13CB60); 13DD90 creates it")]
    public GXRenderToTexture MultisampledDepthTarget;

    [FieldOffset(0x908)]
    [Source("second set of targets (13CB60); 13FF90 creates it")]
    public GXRenderToTexture MultisampledGBuffer0;

    [FieldOffset(0x970)]
    [Source("second set of targets (13CB60); 13FF90 creates it")]
    public GXRenderToTexture MultisampledGBuffer1;

    [FieldOffset(0x9D8)]
    [Source("second set of targets (13CB60); 13FF90 creates it")]
    public GXRenderToTexture MultisampledGBuffer2;

    [FieldOffset(0xA40)]
    [Source("second set of targets (13CB60); 13FF90 creates it")]
    public GXRenderToTexture MultisampledGBuffer3;

    [FieldOffset(0xAA8)]
    [Source("second set of targets (13CB60); 140AA0 creates it")]
    public GXRenderToTexture MultisampledLightTarget;

    [FieldOffset(0xB10)]
    [Source("second set of targets (13CB60); 140AA0 creates it")]
    public GXRenderToTexture MultisampledSpecularTarget;

    /// <summary>Seems to stay empty: nothing was found that creates it.</summary>
    [FieldOffset(0xB78)]
    [Source("13CB60 sets it up and 149720 releases it in the place that LightWorkTarget has in the first set")]
    public GXRenderToTexture MultisampledLightWorkTarget;

    [FieldOffset(0xBE0)]
    [Source("second set of targets (13CB60); 140AA0 creates it")]
    public GXRenderToTexture MultisampledSpecularWorkTarget;

    [FieldOffset(0xC48)]
    [Source("second set of targets (13CB60); 13FF90 creates it")]
    public GXRenderToTexture MultisampledEmissiveTarget;

    [FieldOffset(0xCB0)]
    [Source("second set of targets (13CB60); 13FB90 or 140AA0 creates it")]
    public GXRenderToTexture MultisampledGlowTarget;

    [FieldOffset(0xD18)]
    [Source("second set of targets (13CB60); 140AA0 creates it")]
    public GXRenderToTexture MultisampledIrradianceTarget;

    /// <summary>Same as UsesBackBuffer, for the multisampled set.</summary>
    [FieldOffset(0xD80)]
    [Source("13DD90 writes it together with UsesBackBuffer")]
    public bool MultisampledUsesBackBuffer;

    /// <summary>Per-pixel motion used by motion blur.</summary>
    [FieldOffset(0xD88)]
    [Source("1459A0; label \"VelomapTarget\"")]
    public GXRenderToTexture VelocityTarget;

    /// <summary>Screen space reflections.</summary>
    [FieldOffset(0xDF0)]
    [Source("1459A0; label \"Screen Space Reflections\"; half size with smaller copies")]
    public GXRenderToTexture SsrTarget;

    [FieldOffset(0xE58)]
    public GXRenderToTexture GXRenderToTexture;

    /// <summary>Smaller image that costly effects are drawn into before it is scaled up.</summary>
    [FieldOffset(0xEC0)]
    [Source("1459A0; label \"ScaleRenderTarget\"")]
    public GXRenderToTexture ScaledEffectTarget;

    /// <summary>Glow drawn at the smaller size.</summary>
    [FieldOffset(0xF28)]
    [Source("1459A0; label \"ScaleGlowRenderTarget\"")]
    public GXRenderToTexture ScaledGlowTarget;

    [FieldOffset(0xF90)]
    [Source("1459A0; label \"DepthRenderTarget\"; 13DD90 points it at DepthTexture")]
    public GXDepthStencilBuffer* CurrentDepthTexture;

    /// <summary>Depth texture that the context owns.</summary>
    [FieldOffset(0xF98)]
    [Source("13DD90 creates it and stores it here; 13D950 releases it")]
    public GXDepthStencilBuffer* DepthTexture;

    /// <summary>Image of the water waves.</summary>
    [FieldOffset(0xFA8)]
    [Source("1459A0; label \"WaterWaveTarget\"")]
    public GXRenderToTexture WaterWaveTarget;

    [FieldOffset(0x1010)]
    public GXRenderToTexture GXRenderToTexture_1010;

    [FieldOffset(0x1078)]
    public GXRenderToTexture GXRenderToTexture_1078;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x10E0)]
    public ulong Unk_10E0;

    /// <summary>Copy of the scene colour that shaders can read.</summary>
    [FieldOffset(0x10E8)]
    [Source("1459A0; label \"ResolveRenderTarget\"")]
    public GXRenderTarget2D* ResolveTexture;

    /// <summary>Copy of GBuffer0 that shaders can read.</summary>
    [FieldOffset(0x10F0)]
    [Source("13FF90 creates it with the format of GBuffer0; label \"GBuffer0\" in 1459A0")]
    public GXRenderTarget2D* GBuffer0Copy;

    /// <summary>Copy of GBuffer1 that shaders can read.</summary>
    [FieldOffset(0x10F8)]
    [Source("13FF90 creates it with the format of GBuffer1; label \"GBuffer1\" in 1459A0")]
    public GXRenderTarget2D* GBuffer1Copy;

    /// <summary>Not named yet. Seen: set to the result of 28D890; compared with the result of 28D890; compared with 0.</summary>
    [FieldOffset(0x1100)]
    public ulong Unk_1100;

    /// <summary>Scene colour of the last frame.</summary>
    [FieldOffset(0x1108)]
    [Source("1459A0; label \"Prev HDR\"; half size")]
    public GXRenderToTexture PreviousHdrTarget;

    /// <summary>Ambient occlusion from the occlusion fields of characters.</summary>
    [FieldOffset(0x1170)]
    [Source("1459A0; label \"AOFields RenderTarget\"; half size")]
    public GXRenderToTexture OcclusionFieldTarget;

    [FieldOffset(0x11D8)]
    [Source("1459A0; label \"AOFields Receiver\"; half size")]
    public GXRenderToTexture OcclusionFieldReceiver;

    /// <summary>Screen space ambient occlusion.</summary>
    [FieldOffset(0x1240)]
    [Source("13CB60 constructs it")]
    public GXSSAOFilter SSAOFilter;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 22CE10.</summary>
    [FieldOffset(0x1510)]
    public ulong Unk_1510;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0x1518)]
    public ulong Unk_1518;

    /// <summary>Sun shadow around the camera.</summary>
    [FieldOffset(0x1540)]
    [Source("13CB60 constructs it")]
    public GXCascadedShadowScene CascadedShadow;

    /// <summary>Second sun shadow, which keeps the shadows of things that do not move.</summary>
    [FieldOffset(0x6660)]
    [Source("13CB60 constructs it; menu title \"Static Shadow Cache\" in 1459A0")]
    public GXCascadedShadowScene CascadedShadow2;

    /// <summary>Shadow map looking straight down, used to keep rain and wetness out from under roofs.</summary>
    [FieldOffset(0xB780)]
    [Source("13CB60 constructs it")]
    public GXAboveShadowManager AboveShadowManager;

    /// <summary>Context this one is a child of, or null.</summary>
    [FieldOffset(0x10990)]
    [Source("13DD90 stores the parent it is given for a child context")]
    public GXSceneContext* ParentContext;

    [FieldOffset(0x10998)]
    [Source("13DD90: a child context gets the address of the parent's CascadedShadow")]
    public GXCascadedShadowScene* ParentCascadedShadow;

    [FieldOffset(0x109A0)]
    [Source("13DD90: a child context gets the address of the parent's CascadedShadow2")]
    public GXCascadedShadowScene* ParentCascadedShadow2;

    /// <summary>Shadow worked out once per pixel before the lighting.</summary>
    [FieldOffset(0x109A8)]
    [Source("13CB60 constructs it")]
    public GXScreenSpaceShadow ScreenSpaceShadow;

    [FieldOffset(0x109F0)]
    public GXScreenSpaceShadowImpl* GXScreenSpaceShadowImpl;

    /// <summary>Shadow stored in a grid in front of the camera.</summary>
    [FieldOffset(0x109F8)]
    [Source("13CB60 constructs it")]
    public GXViewSpaceShadowVolume ViewSpaceShadowVolume;

    [FieldOffset(0x10A40)]
    [Source("13CB60 constructs it")]
    public GXAntiAliasingFilter AntiAliasingFilter;

    [FieldOffset(0x10C50)]
    [Source("13CB60 constructs it")]
    public GXGlowFilter GlowFilter;

    /// <summary>Waves of the sea.</summary>
    [FieldOffset(0x10D00)]
    [Source("13CB60 constructs it")]
    public GXSeaWaveRenderObj SeaWave;

    /// <summary>Waves that characters make in water.</summary>
    [FieldOffset(0x10D80)]
    [Source("13CB60 constructs it")]
    public GXWaterInteractionManager WaterInteraction;

    /// <summary>Screen space reflections.</summary>
    [FieldOffset(0x10E48)]
    [Source("263920 and 263040 work on it when IsSsrActive is set")]
    public GXSsrRenderer* SsrRenderer;

    /// <summary>Holds the volumetric fog of the scene.</summary>
    [FieldOffset(0x10E50)]
    [Source("13CB60 constructs it; 13DD90 sets up the fog in it for feature bit 35")]
    public GXSkySimulation SkySimulation;

    [FieldOffset(0x10E78)]
    [Source("13CB60 creates it; 140FA0 gives it the blended GPARAM rows")]
    public GXToneMapFilter* ToneMapFilter;

    /// <summary>How much of the colour correction below is applied, from 0 to 1.</summary>
    [FieldOffset(0x10E80)]
    [Source("1459A0; label \"BlendRate\"; 107B640 writes the fade of StageRend here")]
    public float ToneBlend;

    [FieldOffset(0x10E84)]
    [Source("1459A0; label \"Hue\"; 107B640 writes 0")]
    public float ToneHue;

    /// <summary>Colour strength per colour channel.</summary>
    [FieldOffset(0x10E88)]
    [Source("1459A0; the constructor 13CB60 sets 1")]
    public Vector3 ToneSaturation;

    /// <summary>Brightness per colour channel.</summary>
    [FieldOffset(0x10E94)]
    [Source("1459A0; the constructor 13CB60 sets 1")]
    public Vector3 ToneBrightness;

    /// <summary>Contrast per colour channel.</summary>
    [FieldOffset(0x10EA0)]
    [Source("1459A0; the constructor 13CB60 sets 1")]
    public Vector3 ToneContrast;

    [FieldOffset(0x10EB0)]
    [Source("13DD90 creates it for feature bit 34")]
    public GXOutlineFilter* OutlineFilter;

    [FieldOffset(0x10EB8)]
    [Source("13DD90 creates it for feature bit 36")]
    public GXSceneBokehFilter* SceneBokehFilter;

    /// <summary>Makes the smaller depth image that scaled effects use.</summary>
    [FieldOffset(0x10EC0)]
    [Source("13CB60 constructs it")]
    public GXDepthScaleFilter DepthScaleFilter;

    /// <summary>Depth of field.</summary>
    [FieldOffset(0x10FB8)]
    [Source("13DD90 creates it for feature bit 40; 2D7BB0 gives it the blended GPARAM rows")]
    public GXLensSimulationFilter2* LensSimulationFilter;

    [FieldOffset(0x10FC0)]
    [Source("13CB60 makes it, 140FA0 gives it the blended GPARAM values, 13D950 releases it")]
    public GXMotionBlurFilter* MotionBlurFilter;

    /// <summary>Draws wet surfaces.</summary>
    [FieldOffset(0x10FD0)]
    [Source("13DD90 creates it when the feature is on; 28C7E0 loads the GXRend_Wet shaders")]
    public GXWetRenderer* WetRenderer;

    /// <summary>Shadows of moving clouds.</summary>
    [FieldOffset(0x10FD8)]
    [Source("13CB60 creates it; 140FA0 gives it the blended GPARAM rows")]
    public GXCloudShadow* CloudShadow;

    /// <summary>The camera is under water.</summary>
    [FieldOffset(0x10FE0)]
    [Source("144480; label \"Inside Water Mode\"; ED5CD0 sets it")]
    public bool IsInsideWater;

    /// <summary>The game cannot change IsInsideWater.</summary>
    [FieldOffset(0x10FE1)]
    [Source("144480; label \"Ignore Set Inside Water Mode\"")]
    public bool KeepsInsideWater;

    [FieldOffset(0x10FE2)]
    [Source("144480; label \"Enable SSAO\"; 13DD90 clears it without feature bit 3")]
    public bool IsSSAOActive;

    [FieldOffset(0x10FE3)]
    [Source("144480; label \"Enable Motion Blur\"; 13DD90 clears it without feature bit 5 unless the setting at +38 is 1; gates its GPARAM update in 140FA0")]
    public bool IsMotionBlurActive;

    [FieldOffset(0x10FE4)]
    [Source("144480; label \"Enable AntiAliasing\"; 13DD90 clears it when the filter is not created")]
    public bool IsAntiAliasingActive;

    /// <summary>The sun casts shadows.</summary>
    [FieldOffset(0x10FE6)]
    [Source("144480; label \"Enable Directional Shadow\"; 13DD90 sets it once the sun shadow is created")]
    public bool IsShadowActive;

    /// <summary>Shadows of things that do not move are kept between frames.</summary>
    [FieldOffset(0x10FE7)]
    [Source("144480; label \"Enable Static Shadow Cache\"; 13DD90 sets it when CascadedShadow2 is set up, else clears it")]
    public bool IsCascadedShadow2Active;

    [FieldOffset(0x10FE8)]
    [Source("144480; label \"Enable Above Shadow\"; 13DD90 sets it after the manager is created")]
    public bool IsAboveShadowActive;

    /// <summary>Light sources light the scene.</summary>
    [FieldOffset(0x10FE9)]
    [Source("144480; label \"Enable Dynamic Lights\"")]
    public bool AreDynamicLightsActive;

    /// <summary>Light sources cast shadows.</summary>
    [FieldOffset(0x10FEA)]
    [Source("144480; label \"Enable Dynamic Light Shadows\"; 13DD90 clears it for a child context")]
    public bool AreLightShadowsActive;

    [FieldOffset(0x10FEB)]
    [Source("144480; label \"Enable DepthScale\"; 13DD90 sets it when the depth scale filter is created, else clears it")]
    public bool IsDepthScaleActive;

    /// <summary>The older depth of field.</summary>
    [FieldOffset(0x10FEC)]
    [Source("144480; label \"Enable Lens Simulation\"; 13DD90 clears it when the newer filter is made")]
    public bool IsOldLensSimulationActive;

    /// <summary>Depth of field.</summary>
    [FieldOffset(0x10FED)]
    [Source("144480; label \"Enable Lens Simulation2\"; 13DD90 sets it after creating LensSimulationFilter")]
    public bool IsLensSimulationActive;

    /// <summary>Costly effects are drawn at a smaller size.</summary>
    [FieldOffset(0x10FEE)]
    [Source("144480; label \"Enable Scale Render\"")]
    public bool IsScaledRenderingActive;

    /// <summary>Haze is worked out for each object while it is drawn.</summary>
    [FieldOffset(0x10FEF)]
    [Source("144480; label \"Enable Per-Object LightScattering\"")]
    public bool IsObjectScatteringActive;

    [FieldOffset(0x10FF0)]
    [Source("144480; label \"Enable Screen Space Reflections\"; gates its GPARAM update in 140FA0")]
    public bool IsSsrActive;

    /// <summary>Light spreads under skin.</summary>
    [FieldOffset(0x10FF1)]
    [Source("144480; label \"Enable SSS\"; 26A560 also needs SubsurfaceScatteringEnabled of the quality settings")]
    public bool IsSubsurfaceScatteringActive;

    [FieldOffset(0x10FF2)]
    [Source("144480; label \"Enable Water Ripple Effect\"")]
    public bool IsWaterRippleActive;

    [FieldOffset(0x10FF3)]
    [Source("144480; label \"Enable Water Interaction Simulation\"; gates its GPARAM update in 140FA0")]
    public bool IsWaterInteractionActive;

    [FieldOffset(0x10FF4)]
    [Source("13DD90 sets it when the glow filter is created")]
    public bool IsGlowActive;

    [FieldOffset(0x10FF6)]
    [Source("144480; label \"Enable AlphaTest AA\"; 13DD90 sets it from feature bit 21; 26A560 then draws into the multisampled targets when SampleCount is above 1")]
    public bool IsAlphaTestAntiAliasingActive;

    [FieldOffset(0x10FF7)]
    [Source("144480; label \"Enable Sea Wave\"; 13DD90 sets it when the object is created")]
    public bool IsSeaWaveActive;

    /// <summary>Characters darken what is close to them.</summary>
    [FieldOffset(0x10FF8)]
    [Source("144480; label \"Enable AO Fields\"")]
    public bool AreOcclusionFieldsActive;

    /// <summary>Each area of the map uses its own environment map.</summary>
    [FieldOffset(0x10FF9)]
    [Source("144480; label \"Enable EnvMap Region\"")]
    public bool AreEnvMapRegionsActive;

    /// <summary>Surfaces can get wet.</summary>
    [FieldOffset(0x10FFA)]
    [Source("144480; label \"Enable Wet\"")]
    public bool IsWetActive;

    /// <summary>The shadow settings are not taken from the GPARAM.</summary>
    [FieldOffset(0x10FFB)]
    [Source("144E90; label \"Ignore setup from outside\"; 1421C0 then leaves the shadow settings alone")]
    public bool KeepsShadowSettings;

    /// <summary>Position and orientation of the camera the scene is drawn from. The members up to CameraAspectRatio belong to it.</summary>
    [FieldOffset(0x11000)]
    [Source("13CB60 calls the camera's constructor at it; 158C20 copies a camera here member by member")]
    public Matrix4x4 CameraMatrix;

    /// <summary>Sum of the shifts of the world origin so far.</summary>
    [FieldOffset(0x11040)]
    [Source("143220 adds every shift of the world origin to it, the same shift that the shadow scenes and the sky get")]
    public Vector4 WorldShift;

    /// <summary>Vertical field of view in radians.</summary>
    [FieldOffset(0x11050)]
    [Source("158C20 copies it from the camera's FieldOfView")]
    public float CameraFieldOfView;

    [FieldOffset(0x11054)]
    [Source("158C20 copies it from the camera's NearClip")]
    public float CameraNearClip;

    [FieldOffset(0x11058)]
    [Source("158C20 copies it from the camera's FarClip")]
    public float CameraFarClip;

    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x1105C)]
    [Source("158C20 copies it from the camera's Width")]
    public uint CameraWidth;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x11060)]
    [Source("158C20 copies it from the camera's Height")]
    public uint CameraHeight;

    /// <summary>Width divided by height, or 0 to take it from the picture size.</summary>
    [FieldOffset(0x11064)]
    [Source("158C20 copies it from the camera's AspectRatio")]
    public float CameraAspectRatio;

    [FieldOffset(0x11090)]
    [Source("144480; label \"Camera Blur (for Test)\"")]
    public bool UsesTestCameraBlur;

    /// <summary>Counts the frames drawn.</summary>
    [FieldOffset(0x11098)]
    [Source("15BA10 adds 1 each time it draws the context")]
    public int FrameIndex;

    /// <summary>A flat mirror surface was seen.</summary>
    [FieldOffset(0x1109C)]
    [Source("2F7250 sets it when a flat reflecting surface was drawn; 2D7590 draws the reflected scene only then")]
    public bool HasReflectionPlane;

    /// <summary>Plane of the closest flat mirror surface.</summary>
    [FieldOffset(0x110B0)]
    [Source("2F7250 stores the one with the smallest ReflectionDistance")]
    public Vector4 ReflectionPlane;

    /// <summary>Distance of the closest flat mirror surface.</summary>
    [FieldOffset(0x110C0)]
    [Source("2F7250 keeps the smallest value; 15BA10 resets it to the largest float")]
    public float ReflectionDistance;

    /// <summary>GPARAM id and time id of the shadow settings to blend from.</summary>
    [FieldOffset(0x110D0)]
    [Source("1420D0 stores it; 1421C0 looks up the shadow GPARAM with it")]
    public fixed int ShadowFrom[2];

    /// <summary>GPARAM id and time id of the shadow settings to blend to.</summary>
    [FieldOffset(0x110D8)]
    [Source("1420D0 stores it; 1421C0 looks up the shadow GPARAM with it")]
    public fixed int ShadowTo[2];

    [FieldOffset(0x110E0)]
    [Source("1421C0 blends the two shadow entries with it; label \"InterpRatio\"")]
    public float ShadowSettingsBlend;

    /// <summary>Thirteen pairs of GPARAM id and time id to blend from: 0 setting info, 1 tone map, 2 old depth of field, 3 bloom, 4 colour grading, 5 feedback blur, 6 motion blur, 7 anti-aliasing, 8 ambient occlusion, 9 light shaft, 10 glow, 11 "Color Paraffin" filter, 12 depth of field.</summary>
    [FieldOffset(0x110E8)]
    [Source("1428B0 fills 13 pairs; read by the GPARAM update 140FA0; order from the labels of 1459A0")]
    public fixed int GparamFromIds[26];

    /// <summary>Thirteen pairs of GPARAM id and time id to blend to, in the order of GparamFromIds.</summary>
    [FieldOffset(0x11150)]
    [Source("1428B0 fills 13 pairs; read by the GPARAM update 140FA0")]
    public fixed int GparamToIds[26];

    /// <summary>Blend weight between the from and to entries, in the order of GparamFromIds.</summary>
    [FieldOffset(0x111B8)]
    [Source("1428B0 stores the weight for each of the 13 pairs")]
    public fixed float GparamBlends[13];

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x111F0)]
    [Source("1428B0; label \"SeaWaveFilterA\" in 1459A0; 26C880 looks the sea wave settings up with it")]
    public fixed int SeaWaveFrom[2];

    /// <summary>GPARAM id and time id to blend to. The water interaction settings are looked up with it too.</summary>
    [FieldOffset(0x111F8)]
    [Source("1428B0; label \"SeaWaveFilterB\" in 1459A0; 26C880 looks the sea wave settings up with it")]
    public fixed int SeaWaveTo[2];

    /// <summary>Weight for the sea wave pair.</summary>
    [FieldOffset(0x11200)]
    [Source("1428B0; 26C880 blends the two sea wave entries with it")]
    public float SeaWaveBlend;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x11208)]
    [Source("1428B0; label \"WaterInteractA\" in 1459A0; 26C880 looks the water interaction settings up with it")]
    public fixed int WaterInteractionFrom[2];

    /// <summary>GPARAM id and time id to blend to. Nothing was found that reads it: the drawing code takes SeaWaveTo instead.</summary>
    [FieldOffset(0x11210)]
    [Source("1428B0; label \"WaterInteractB\" in 1459A0")]
    public fixed int WaterInteractionTo[2];

    /// <summary>Weight for the water interaction pair.</summary>
    [FieldOffset(0x11218)]
    [Source("1428B0; 26C880 blends the two water interaction entries with it")]
    public float WaterInteractionBlend;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x11220)]
    [Source("1428B0; label \"AOFieldsA\" in 1459A0; 26C880 looks the occlusion field settings up with it")]
    public fixed int OcclusionFieldsFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0x11228)]
    [Source("1428B0; label \"AOFieldsB\" in 1459A0; 26C880 looks the occlusion field settings up with it")]
    public fixed int OcclusionFieldsTo[2];

    /// <summary>Weight for the occlusion field pair.</summary>
    [FieldOffset(0x11230)]
    [Source("1428B0; 26C880 blends the two occlusion field entries with it")]
    public float OcclusionFieldsBlend;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x11238)]
    [Source("1428B0; 140FA0 passes it to the cloud shadow object")]
    public fixed int CloudShadowFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0x11240)]
    [Source("1428B0; 140FA0 passes it to the cloud shadow object")]
    public fixed int CloudShadowTo[2];

    [FieldOffset(0x11248)]
    [Source("1428B0; weight for the cloud shadow pair")]
    public float CloudShadowBlend;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x11250)]
    [Source("1428B0; label \"WetA\" in 1459A0; 15BA10 looks the wetness settings for WetRenderer up with it")]
    public fixed int WetFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0x11258)]
    [Source("1428B0; label \"WetB\" in 1459A0; 15BA10 looks the wetness settings for WetRenderer up with it")]
    public fixed int WetTo[2];

    /// <summary>Weight for the wetness pair.</summary>
    [FieldOffset(0x11260)]
    [Source("1428B0; 15BA10 blends the two wetness entries with it")]
    public float WetBlend;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x11268)]
    [Source("1428B0; 140FA0 passes it to the EnvironmentConfig lookup")]
    public fixed int EnvironmentConfigFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0x11270)]
    [Source("1428B0; 140FA0 passes it to the EnvironmentConfig lookup")]
    public fixed int EnvironmentConfigTo[2];

    [FieldOffset(0x11278)]
    [Source("1428B0; weight for the EnvironmentConfig pair")]
    public float EnvironmentConfigBlend;

    /// <summary>A focus distance was set since the last update.</summary>
    [FieldOffset(0x1127C)]
    [Source("142A60 sets it with the distance; 140FA0 moves it to HasFocusDistance and clears it")]
    public bool HasNewFocusDistance;

    /// <summary>The depth of field focuses at FocusDistance.</summary>
    [FieldOffset(0x1127D)]
    [Source("2D7BB0 then focuses at FocusDistance instead of the GPARAM value")]
    public bool HasFocusDistance;

    /// <summary>Distance in metres that is in focus.</summary>
    [FieldOffset(0x11280)]
    [Source("142A60 sets it; 83B150 gives it the distance of the debug camera's focus")]
    public float FocusDistance;

    /// <summary>The background colour is not taken from the GPARAM.</summary>
    [FieldOffset(0x11284)]
    [Source("140FA0 leaves BackgroundColor alone when it is not 0")]
    public bool KeepsBackgroundColor;

    /// <summary>The game cannot change IsCameraFadeEnabled.</summary>
    [FieldOffset(0x11285)]
    [Source("1459A0; label \"Ignore Set Camera (Dither) Fade Enable\"; EC3F00 checks it before setting IsCameraFadeEnabled")]
    public bool KeepsCameraFade;

    [FieldOffset(0x11288)]
    [Source("13CB60 constructs it; 2F7250 holds it while adding the results of a drawing thread")]
    public DLPlainSpinLock Lock;

    [FieldOffset(0x11298)]
    [Source("1459A0; label \"Post ForwardOpaque DepthResolve\"; 26C880 checks it")]
    public bool ResolvesDepthAfterOpaque;

    [FieldOffset(0x11299)]
    [Source("1459A0; label \"Post ForwardOpaque DepthScale\"; 26C880 checks it together with ResolvesDepthAfterOpaque")]
    public bool ScalesDepthAfterOpaque;

    [FieldOffset(0x1129A)]
    [Source("1459A0; label \"Post Transparent DepthResolve\"; 26C880 checks it")]
    public bool ResolvesDepthAfterTransparent;

    [FieldOffset(0x1129B)]
    [Source("1459A0; label \"Post Transparent DepthScale\"; 26C880 checks it together with ResolvesDepthAfterTransparent")]
    public bool ScalesDepthAfterTransparent;

    /// <summary>Nothing was found that reads it.</summary>
    [FieldOffset(0x1129C)]
    [Source("1459A0; label \"CB Full Resolution Depth Resolve\"")]
    public bool ResolvesFullSizeDepth;

    [FieldOffset(0x1129D)]
    public byte Unk_1129D;

    /// <summary>Scaled effects keep sharp edges when they are scaled up.</summary>
    [FieldOffset(0x1129E)]
    [Source("1459A0; label \"ScaleRender : Bilateral UpScale\"")]
    public bool UsesBilateralUpscale;

    /// <summary>Exposure is worked out from the tone mapping.</summary>
    [FieldOffset(0x1129F)]
    [Source("140FA0 then sets Exposure from the tone map filter each update")]
    public bool ExposureFollowsToneMap;

    /// <summary>Test switch: the exposure changes at random every frame.</summary>
    [FieldOffset(0x112A0)]
    [Source("140FA0 sets Exposure to a random number from -8 to 8 each update when it is set")]
    public bool RandomizesExposure;

    /// <summary>Exposure in stops.</summary>
    [FieldOffset(0x112A4)]
    [Source("140FA0 stores the base 2 logarithm of the tone map filter's ExposureScale; copied to the child context")]
    public float Exposure;

    [FieldOffset(0x112A8)]
    [Source("1459A0; label \"TimeOfDay\"")]
    public float TimeOfDay;

    /// <summary>Sum of all moves of the world origin, wrapped at BaseShiftLength.</summary>
    [FieldOffset(0x112B0)]
    [Source("143220 adds the move of the world origin it is given, wraps the sum at BaseShiftLength and hands the same move to the shadows and the water")]
    public Vector4 WrappedWorldShift;

    /// <summary>WrappedWorldShift starts again from 0 at this value, in metres.</summary>
    [FieldOffset(0x112C0)]
    [Source("the constructor 13CB60 sets 128; 143220 wraps WrappedWorldShift at it")]
    public float BaseShiftLength;

    /// <summary>Shadow direction set in the shadow menu, as two angles.</summary>
    [FieldOffset(0x112C4)]
    [Source("144E90; label \"Angle\"; 149590 works out ShadowDirection from it when it is changed; the constructor 13CB60 sets 0")]
    public Vector2 DebugShadowAngle;

    /// <summary>Shadow map size chosen in the menu: 0 default, 1 1024, 2 2048, 3 4096.</summary>
    [FieldOffset(0x112CC)]
    [Source("144E90; label \"Shadow Resolution\" and its value list")]
    public int DebugShadowResolution;

    /// <summary>Not named yet. Seen: passed as rcx to 123500; tested for 0; set to 0.</summary>
    [FieldOffset(0x112D0)]
    public ulong Unk_112D0;
}
