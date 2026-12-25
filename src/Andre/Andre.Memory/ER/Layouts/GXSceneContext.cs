using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSceneContext</summary>
[GameClass("GXSR::GXSceneContext", Vtable = 0x2F12638, Size = 0xC4B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC4B0)]
public unsafe struct GXSceneContext
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::GXSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXSystemMessageListener;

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

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x50)]
    public byte Unk_50;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x53)]
    public byte Unk_53;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x54)]
    public byte Unk_54;

    /// <summary>The render targets and filters have been created.</summary>
    [FieldOffset(0x98)]
    [Source("set at the end of target creation, guards registration of the listeners")]
    public bool IsCreated;

    /// <summary>Packed background colour of the scene, red in the lowest byte. Only the entry blended from is used.</summary>
    [FieldOffset(0x9C)]
    [Source("written from the SettingInfo GPARAM \"BG Color\"; the same entry is looked up for both ends of the blend")]
    public uint BackgroundColor;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xA4)]
    public uint Unk_A4;

    /// <summary>Smaller context that is rendered along with this one.</summary>
    [FieldOffset(0x240)]
    [Source("half-size context made with the parent's allocator and given the parent's shadows")]
    public GXSceneContext* ChildContext;

    /// <summary>Target that receives the finished picture.</summary>
    [FieldOffset(0x248)]
    [Source("first target created, or replaced by the back buffer")]
    public GXRenderToTexture OutputTarget;

    /// <summary>Scene colour before tone mapping.</summary>
    [FieldOffset(0x2B0)]
    [Source("debug name \"HDR RenderTarget\"")]
    public GXRenderToTexture HdrTarget;

    /// <summary>Scene depth.</summary>
    [FieldOffset(0x318)]
    [Source("created with the output target's size and bound as depth of every G-buffer target")]
    public GXRenderToTexture DepthTarget;

    [FieldOffset(0x380)]
    [Source("debug name \"GBufferRT0\"")]
    public GXRenderToTexture GBuffer0;

    [FieldOffset(0x3E8)]
    [Source("debug name \"GBufferRT1\"")]
    public GXRenderToTexture GBuffer1;

    [FieldOffset(0x450)]
    [Source("debug name \"GBufferRT2\"")]
    public GXRenderToTexture GBuffer2;

    [FieldOffset(0x4B8)]
    [Source("debug name \"GBufferRT3\"")]
    public GXRenderToTexture GBuffer3;

    /// <summary>Accumulated diffuse global illumination.</summary>
    [FieldOffset(0x520)]
    [Source("debug name \"giDiffuseAccTarget\"")]
    public GXRenderToTexture GiDiffuseTarget;

    /// <summary>Accumulated specular global illumination.</summary>
    [FieldOffset(0x588)]
    [Source("debug name \"giSpecularAccTarget\"")]
    public GXRenderToTexture GiSpecularTarget;

    /// <summary>Accumulated diffuse light.</summary>
    [FieldOffset(0x5F0)]
    [Source("debug name \"diffuseAccTarget\"")]
    public GXRenderToTexture DiffuseLightTarget;

    /// <summary>Accumulated specular light.</summary>
    [FieldOffset(0x658)]
    [Source("debug name \"specularAccTarget\"")]
    public GXRenderToTexture SpecularLightTarget;

    [FieldOffset(0x6C0)]
    [Source("debug name \"EmissiveRT\"")]
    public GXRenderToTexture EmissiveTarget;

    /// <summary>The output goes straight to the swap chain's back buffer.</summary>
    [FieldOffset(0x790)]
    [Source("output texture is then taken from the graphics device")]
    public bool UsesBackBuffer;

    /// <summary>Per-pixel motion used by motion blur.</summary>
    [FieldOffset(0x798)]
    [Source("debug name \"VelocityRT\", given to the first motion blur filter")]
    public GXRenderToTexture VelocityTarget;

    [FieldOffset(0x800)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x868)]
    public GXRenderToTexture GXRenderToTexture_868;

    [FieldOffset(0x8D0)]
    public GXRenderToTexture GXRenderToTexture_8D0;

    [FieldOffset(0x938)]
    public GXRenderToTexture GXRenderToTexture_938;

    [FieldOffset(0x9A0)]
    public GXRenderToTexture GXRenderToTexture_9A0;

    [FieldOffset(0xA08)]
    public GXRenderToTexture GXRenderToTexture_A08;

    [FieldOffset(0xA70)]
    [Source("points at the same buffer as the owned \"DepthTexture\"")]
    public GXDepthStencilBuffer* CurrentDepthTexture;

    [FieldOffset(0xA78)]
    [Source("debug name \"DepthTileTexture\", one texel per 16x16 pixels")]
    public GXTexture2D* DepthTileTexture;

    [FieldOffset(0xA80)]
    [Source("debug name \"HiZTexture\"")]
    public GXTexture2D* HiZTexture;

    [FieldOffset(0xA88)]
    [Source("debug name \"DepthTexture\"")]
    public GXDepthStencilBuffer* DepthTexture;

    [FieldOffset(0xA98)]
    public GXRenderToTexture GXRenderToTexture_A98;

    [FieldOffset(0xB00)]
    public GXRenderToTexture GXRenderToTexture_B00;

    [FieldOffset(0xB68)]
    public GXRenderToTexture GXRenderToTexture_B68;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xBD0)]
    public ulong Unk_BD0;

    [FieldOffset(0xBD8)]
    public GXRenderTarget2D* GXRenderTarget2D;

    [FieldOffset(0xBE0)]
    public GXRenderTarget2D* GXRenderTarget2D_BE0;

    [FieldOffset(0xBE8)]
    public GXRenderTarget2D* GXRenderTarget2D_BE8;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXAtomicReferenceCountObject+0 (on GXBS::GXRenderTarget2D); compared with the result of 1B50230; compared with 0.</summary>
    [FieldOffset(0xBF0)]
    public ulong Unk_BF0;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXAtomicReferenceCountObject+0 (on GXBS::GXRenderTarget2D); compared with the result of 1B50230; compared with 0.</summary>
    [FieldOffset(0xBF8)]
    public ulong Unk_BF8;

    [FieldOffset(0xC00)]
    public GXRenderToTexture GXRenderToTexture_C00;

    [FieldOffset(0xC68)]
    public GXRenderToTexture GXRenderToTexture_C68;

    [FieldOffset(0xCD0)]
    public GXRenderToTexture GXRenderToTexture_CD0;

    [FieldOffset(0xD40)]
    public GXSSAOFilter GXSSAOFilter;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 1B55DF0.</summary>
    [FieldOffset(0xFE0)]
    public ulong Unk_FE0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xFE8)]
    public ulong Unk_FE8;

    [FieldOffset(0x12A0)]
    public GXCascadedShadowScene GXCascadedShadowScene;

    [FieldOffset(0x3E70)]
    public GXCascadedShadowScene GXCascadedShadowScene_3E70;

    [FieldOffset(0x6A40)]
    public GXCompartmentShadowScene GXCompartmentShadowScene;

    [FieldOffset(0x8D30)]
    public GXAboveShadowManager GXAboveShadowManager;

    [FieldOffset(0xBA18)]
    [Source("child context gets the address of the parent's first cascaded shadow scene")]
    public GXCascadedShadowScene* ParentCascadedShadow;

    [FieldOffset(0xBA20)]
    [Source("child context gets the address of the parent's second cascaded shadow scene")]
    public GXCascadedShadowScene* ParentCascadedShadow2;

    [FieldOffset(0xBA28)]
    public GXScreenSpaceShadow GXScreenSpaceShadow;

    [FieldOffset(0xBA70)]
    public GXScreenSpaceShadowImpl* GXScreenSpaceShadowImpl;

    [FieldOffset(0xBA78)]
    public GXViewSpaceShadowVolume GXViewSpaceShadowVolume;

    [FieldOffset(0xBAC0)]
    public GXAntiAliasingFilter GXAntiAliasingFilter;

    [FieldOffset(0xBCF0)]
    public GXGlowFilter GXGlowFilter;

    [FieldOffset(0xBDA0)]
    public GXSeaWaveRenderObj GXSeaWaveRenderObj;

    [FieldOffset(0xBE20)]
    public GXWaterInteractionManager GXWaterInteractionManager;

    /// <summary>Screen space reflections.</summary>
    [FieldOffset(0xBF18)]
    [Source("1BD69F0 and 1BD7050 work on it when IsSsrActive is set")]
    public GXSsrRenderer* SsrRenderer;

    [FieldOffset(0xBF20)]
    public GXSkySimulation GXSkySimulation;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; passed as rcx to 1AEBC10; tested for 0.</summary>
    [FieldOffset(0xBF48)]
    public GXSceneContext_BF48* Unk_BF48;

    [FieldOffset(0xBF50)]
    public GXToneMapFilter* GXToneMapFilter;

    [FieldOffset(0xBF88)]
    public GXOutlineFilter* GXOutlineFilter;

    [FieldOffset(0xBF90)]
    public GXSceneBokehFilter* GXSceneBokehFilter;

    [FieldOffset(0xBF98)]
    public GXDepthScaleFilter GXDepthScaleFilter;

    [FieldOffset(0xC090)]
    public GXLensSimulationFilter2* GXLensSimulationFilter2;

    [FieldOffset(0xC098)]
    [Source("function 1A1BF80 releases it and 1A20880 makes its targets; gets the blended rows of the first motion blur slot")]
    public GXMotionBlurFilter* MotionBlurFilter;

    [FieldOffset(0xC0A0)]
    [Source("released and updated beside the first one in 1A1BF80 and 1A1F2D0")]
    public GXMotionBlurFilter* MotionBlurFilter2;

    /// <summary>Draws wet surfaces.</summary>
    [FieldOffset(0xC0B0)]
    [Source("1A20880 creates it when the feature is on; 1B516C0 loads the GXRend_Wet shaders")]
    public GXWetRenderer* WetRenderer;

    [FieldOffset(0xC0B8)]
    public GXCloudShadow* GXCloudShadow;

    /// <summary>Ray tracing textures and settings.</summary>
    [FieldOffset(0xC0C0)]
    [Source("1A1F5C0 and 1A20210 work on it")]
    public GXSceneRayTracing* RayTracing;

    [FieldOffset(0xC0CA)]
    [Source("cleared when the SSAO feature bit is off")]
    public bool IsSSAOActive;

    [FieldOffset(0xC0CB)]
    [Source("cleared when the motion blur feature bit is off; gates its GPARAM update")]
    public bool IsMotionBlurActive;

    [FieldOffset(0xC0CC)]
    [Source("cleared when the second motion blur's feature bit is off; gates its GPARAM update")]
    public bool IsMotionBlur2Active;

    [FieldOffset(0xC0CD)]
    [Source("cleared when the anti-aliasing filter is not created")]
    public bool IsAntiAliasingActive;

    [FieldOffset(0xC0CE)]
    [Source("set once the shadow atlas and cascades are created, cleared without them")]
    public bool IsShadowActive;

    [FieldOffset(0xC0CF)]
    [Source("set when the second cascaded shadow scene is set up, else cleared")]
    public bool IsCascadedShadow2Active;

    [FieldOffset(0xC0D0)]
    [Source("set after the compartment shadow scene is created")]
    public bool IsCompartmentShadowActive;

    [FieldOffset(0xC0D1)]
    [Source("set after the above shadow manager is created")]
    public bool IsAboveShadowActive;

    [FieldOffset(0xC0D4)]
    [Source("set when the depth scale filter is created, else cleared")]
    public bool IsDepthScaleActive;

    [FieldOffset(0xC0D6)]
    [Source("set after the lens simulation filter is created")]
    public bool IsLensSimulationActive;

    [FieldOffset(0xC0D9)]
    [Source("set when the screen space reflection object is created; gates its GPARAM update")]
    public bool IsSsrActive;

    [FieldOffset(0xC0DA)]
    [Source("set after the diffuse and specular accumulation targets are created")]
    public bool HasLightTargets;

    [FieldOffset(0xC0DC)]
    [Source("set after the water interaction manager is created; gates its GPARAM update")]
    public bool IsWaterInteractionActive;

    [FieldOffset(0xC0DD)]
    [Source("set when the glow filter is created")]
    public bool IsGlowActive;

    [FieldOffset(0xC0DF)]
    [Source("set when the sea wave render object is created")]
    public bool IsSeaWaveActive;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (unpcklps a calculation with GXSR::GXSceneContext+C120).</summary>
    [FieldOffset(0xC120)]
    public Vector4 Unk_C120;

    /// <summary>Sum of the shifts of the world origin so far.</summary>
    [FieldOffset(0xC130)]
    [Source("1A1F2D0 adds every shift of the world origin to it, the same shift that the shadow scenes and the sky get")]
    public Vector4 WorldShift;

    /// <summary>Fourteen pairs of GPARAM id and time id to blend from, one pair per GPARAM type.</summary>
    [FieldOffset(0xC248)]
    [Source("pairs of GPARAM id and time read by the GPARAM update")]
    public fixed int GparamFromIds[28];

    /// <summary>Fourteen pairs of GPARAM id and time id to blend to.</summary>
    [FieldOffset(0xC2B8)]
    [Source("second set of pairs, blended by the matching weight")]
    public fixed int GparamToIds[28];

    /// <summary>Blend weight between the from and to entries.</summary>
    [FieldOffset(0xC328)]
    [Source("weight passed with each from/to pair")]
    public fixed float GparamBlends[14];

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0xC378)]
    [Source("passed to the water interaction parameter lookup")]
    public fixed int WaterInteractionFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0xC380)]
    [Source("passed to the water interaction parameter lookup")]
    public fixed int WaterInteractionTo[2];

    [FieldOffset(0xC388)]
    [Source("weight for the water interaction pair")]
    public float WaterInteractionBlend;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0xC3A8)]
    [Source("passed to the cloud shadow object")]
    public fixed int CloudShadowFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0xC3B0)]
    [Source("passed to the cloud shadow object")]
    public fixed int CloudShadowTo[2];

    [FieldOffset(0xC3B8)]
    [Source("weight for the cloud shadow pair")]
    public float CloudShadowBlend;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0xC3C0)]
    [Source("passed to the screen space reflection object")]
    public fixed int SsrFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0xC3C8)]
    [Source("passed to the screen space reflection object")]
    public fixed int SsrTo[2];

    [FieldOffset(0xC3D0)]
    [Source("weight for the screen space reflection pair")]
    public float SsrBlend;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0xC3D8)]
    [Source("passed to the EnvironmentConfig lookup")]
    public fixed int EnvironmentConfigFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0xC3E0)]
    [Source("passed to the EnvironmentConfig lookup")]
    public fixed int EnvironmentConfigTo[2];

    [FieldOffset(0xC3E8)]
    [Source("weight for the EnvironmentConfig pair")]
    public float EnvironmentConfigBlend;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0xC3F0)]
    [Source("passed to the ray tracing object")]
    public fixed int RayTracingFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0xC3F8)]
    [Source("passed to the ray tracing object")]
    public fixed int RayTracingTo[2];

    [FieldOffset(0xC400)]
    [Source("weight for the ray tracing pair")]
    public float RayTracingBlend;

    /// <summary>Not named yet. Seen: copied to GXSR::GXSceneContext+C405; set to 0.</summary>
    [FieldOffset(0xC404)]
    public byte Unk_C404;

    /// <summary>The background colour is not taken from the GPARAM.</summary>
    [FieldOffset(0xC40C)]
    [Source("skips the SettingInfo background colour when set")]
    public bool KeepsBackgroundColor;

    [FieldOffset(0xC425)]
    public byte Unk_C425;

    /// <summary>Exposure is worked out from the tone mapping.</summary>
    [FieldOffset(0xC427)]
    [Source("1A1F5C0 then sets Exposure from the tone map filter each update")]
    public bool ExposureFollowsToneMap;

    /// <summary>Added to the exposure, in stops.</summary>
    [FieldOffset(0xC428)]
    [Source("1A1F5C0 adds it to the base 2 logarithm of the tone map filter's ExposureScale")]
    public float ExposureBias;

    /// <summary>Test switch: the exposure changes at random every frame.</summary>
    [FieldOffset(0xC42C)]
    [Source("1A1F5C0 sets Exposure to a random number from -8 to 8 each update when it is set")]
    public bool RandomizesExposure;

    /// <summary>Exposure in stops.</summary>
    [FieldOffset(0xC430)]
    [Source("base 2 logarithm of the tone map filter's ExposureScale plus ExposureBias, 1A1F5C0; copied to the child context")]
    public float Exposure;

    /// <summary>Sum of all moves of the world origin, wrapped at BaseShiftLength.</summary>
    [FieldOffset(0xC440)]
    [Source("1A1F2D0 adds the move of the world origin it is given, wraps the sum at BaseShiftLength and hands the same move to the shadows and the water")]
    public Vector4 WrappedWorldShift;

    /// <summary>WrappedWorldShift starts again from 0 at this value, in metres.</summary>
    [FieldOffset(0xC450)]
    [Source("the constructor 1A1B370 sets 128; 1A1F2D0 wraps WrappedWorldShift at it")]
    public float BaseShiftLength;

    /// <summary>Sum of all moves of the world origin.</summary>
    [FieldOffset(0xC460)]
    [Source("1A1F2D0 adds the move of the world origin without wrapping; 1A1D880 copies it into the shader values of the scene")]
    public Vector4 TotalWorldShift;

    /// <summary>The environment map colour is not taken from the GPARAM.</summary>
    [FieldOffset(0xC498)]
    [Source("1A1F5C0 leaves the environment map colour values at C470 to C497 alone when set")]
    public bool KeepsEnvMapColor;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0xC4A8)]
    public ulong Unk_C4A8;
}
