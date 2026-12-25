using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXRenderingSystem. The renderer: frame timing, quality settings and the systems that draw a scene.</summary>
[GameClass("GXSR::GXRenderingSystem", Size = 0x14150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14150)]
public unsafe struct GXRenderingSystem
{
    /// <summary>Not named yet. Seen: nop.</summary>
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x10)]
    [Source("constructor argument, passed to every sub-object it makes")]
    public nint Allocator;

    [FieldOffset(0x20)]
    [Source("function 1BAA6F0 makes it at initialisation")]
    public GXDrawSceneManager* DrawSceneManager;

    /// <summary>Draw scene managers that wait to be used again.</summary>
    [FieldOffset(0x30)]
    [Source("function 1BA6660 takes the last entry and makes a new manager only when the list is empty")]
    public nint FreeSceneManagersBegin;

    [FieldOffset(0x38)]
    [Source("end of the same list")]
    public nint FreeSceneManagersEnd;

    [FieldOffset(0x40)]
    [Source("third pointer of the same list, cleared with the other two by constructor 1BA4950")]
    public nint FreeSceneManagersCapacityEnd;

    /// <summary>Frame in which the draw scene manager was last emptied.</summary>
    [FieldOffset(0x48)]
    [Source("1BA6910 compares it with the frame counter of the graphics core and stores that counter")]
    public ulong LastResetFrame;

    /// <summary>Frame in which the render scale was last worked out.</summary>
    [FieldOffset(0x50)]
    [Source("the graphics device's frame number is stored after dynamic resolution was updated and compared before")]
    public ulong LastResolutionFrame;

    [FieldOffset(0x60)]
    [Source("scene context set up by 1BBE200 with the renderer's own settings")]
    public GXSceneContext MainContext;

    /// <summary>Lights of the loaded maps.</summary>
    [FieldOffset(0xCAF8)]
    [Source("1C3F980 creates it; 1BC5850 gives it the loaded resources")]
    public nint LightManager;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); passed as rcx to 1A163F1.</summary>
    [FieldOffset(0xCB00)]
    public ulong Unk_CB00;

    /// <summary>Keeps and blends the GPARAM values for the directional lights.</summary>
    [FieldOffset(0xCB08)]
    [Source("1C3F980 creates it with 9A0h bytes; 1BCEAC0 names its values \"Angle\" and so on")]
    public nint DirectionalLightParams;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xCBD8)]
    public ulong Unk_CBD8;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0xCC08)]
    public ulong Unk_CC08;

    /// <summary>Not named yet. Seen: compared with argument rdx; compared with GXRenderingSystem&lt;GXSR::GXRenderingSystem&gt;+D2AC.</summary>
    [FieldOffset(0xCC90)]
    public uint Unk_CC90;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xCDF0)]
    public ulong Unk_CDF0;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0xD228)]
    public byte Unk_D228;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0xD248)]
    public ulong Unk_D248;

    [FieldOffset(0xD289)]
    public byte Unk_D289;

    [FieldOffset(0xD2AC)]
    public uint Unk_D2AC;

    /// <summary>Fog volumes placed in the map.</summary>
    [FieldOffset(0xD2C0)]
    [Source("1C3F980 creates it with 238h bytes; 1BDA9C0 is the same function as in ER")]
    public nint FogVolumes;

    /// <summary>Keeps and blends the GPARAM values for the sea waves.</summary>
    [FieldOffset(0xD2C8)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint SeaWaveParams;

    /// <summary>Keeps and blends the GPARAM values for ambient occlusion.</summary>
    [FieldOffset(0xD2D0)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint SsaoParams;

    /// <summary>Keeps and blends the GPARAM values for the general picture settings.</summary>
    [FieldOffset(0xD2D8)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint SettingInfoParams;

    /// <summary>Keeps and blends the GPARAM values for tone mapping.</summary>
    [FieldOffset(0xD2E0)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint ToneParams;

    /// <summary>Keeps and blends the GPARAM values for colour correction of the HDR picture.</summary>
    [FieldOffset(0xD2E8)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it; setup 1D824A0 names \"HDRColorCorrection Param\"")]
    public nint HdrColorCorrectionParams;

    /// <summary>Keeps and blends the GPARAM values for bloom.</summary>
    [FieldOffset(0xD2F0)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint BloomParams;

    /// <summary>Keeps and blends the GPARAM values for light shafts.</summary>
    [FieldOffset(0xD2F8)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint LightShaftParams;

    /// <summary>Keeps and blends the GPARAM values for anti-aliasing.</summary>
    [FieldOffset(0xD300)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint AntiAliasParams;

    /// <summary>Keeps and blends the GPARAM values for motion blur.</summary>
    [FieldOffset(0xD308)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint MotionBlurParams;

    /// <summary>Keeps and blends the GPARAM values for the second motion blur.</summary>
    [FieldOffset(0xD310)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint MotionBlur2Params;

    /// <summary>Keeps and blends the GPARAM values for feedback blur.</summary>
    [FieldOffset(0xD318)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint FeedbackBlurParams;

    /// <summary>Keeps and blends the GPARAM values for colour grading.</summary>
    [FieldOffset(0xD320)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint ColorGradingParams;

    /// <summary>Keeps and blends the GPARAM values for glow.</summary>
    [FieldOffset(0xD328)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint GlowParams;

    /// <summary>Keeps and blends the GPARAM values for depth of field.</summary>
    [FieldOffset(0xD330)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint LensSimulationParams;

    /// <summary>Keeps and blends the GPARAM values for shadows.</summary>
    [FieldOffset(0xD338)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint ShadowParams;

    /// <summary>Keeps and blends the GPARAM values for water ripples.</summary>
    [FieldOffset(0xD340)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it; setup 1D9A300 names \"WaterInteraction Simulation Param\"")]
    public nint WaterInteractionParams;

    /// <summary>Keeps and blends the GPARAM values for marks left in snow.</summary>
    [FieldOffset(0xD348)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it; setup 1DB2A20 names \"Snow Interaction Param\"")]
    public nint SnowInteractionParams;

    /// <summary>Keeps and blends the GPARAM values for cloud shadows.</summary>
    [FieldOffset(0xD350)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint CloudShadowParams;

    /// <summary>Keeps and blends the GPARAM values for wetness.</summary>
    [FieldOffset(0xD358)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint WetParams;

    /// <summary>Keeps and blends the GPARAM values for screen space reflections.</summary>
    [FieldOffset(0xD360)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint SsrParams;

    /// <summary>Keeps and blends the GPARAM values for volumetric fog.</summary>
    [FieldOffset(0xD368)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint VolumetricFogParams;

    /// <summary>Keeps and blends the GPARAM values for fog volumes.</summary>
    [FieldOffset(0xD370)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint FogVolumeParams;

    /// <summary>Keeps and blends the GPARAM values for the environment map setup.</summary>
    [FieldOffset(0xD378)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint EnvironmentConfigParams;

    /// <summary>Keeps and blends the GPARAM values for the shadow map seen from above.</summary>
    [FieldOffset(0xD380)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it; setup 1DAB8E0 names \"AboveShadow Param\"")]
    public nint AboveShadowParams;

    /// <summary>Keeps and blends the GPARAM values for the effect at the border of the play area.</summary>
    [FieldOffset(0xD388)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it; setup 1DB6B80 names \"PlayAreaEffect Param\"")]
    public nint PlayAreaEffectParams;

    /// <summary>Keeps and blends the GPARAM values for ray tracing.</summary>
    [FieldOffset(0xD390)]
    [Source("1C3F980 creates it; 1C3E6F0 loads the groups of a GPARAM file into it")]
    public nint RayTracingParams;

    /// <summary>Loaded GPARAM files and their groups.</summary>
    [FieldOffset(0xD398)]
    [Source("1C3F980 creates it; 1C3E6F0 asks it for the loaded file first and 1BEDF90 looks up groups in it")]
    public nint GparamTable;

    /// <summary>Not named yet. Seen: passed as r8 to 1D64C80; passed as r8 to 334012.</summary>
    [FieldOffset(0xD538)]
    public ulong Unk_D538;

    /// <summary>Not named yet. Seen: passed as r8 to 1E50260.</summary>
    [FieldOffset(0xD540)]
    public ulong Unk_D540;

    /// <summary>Not named yet. Seen: passed as r8 to 1D9BF70; passed as r8 to 1D97C5A; tested for 0.</summary>
    [FieldOffset(0xD548)]
    public ulong Unk_D548;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0xD550)]
    public ulong Unk_D550;

    /// <summary>Not named yet. Seen: used in shufps with GXRenderingSystem&lt;GXSR::GXRenderingSystem&gt;+D560; shufps GXRenderingSystem&lt;GXSR::GXRenderingSystem&gt;+D560.</summary>
    [FieldOffset(0xD560)]
    public Vector4 Unk_D560;

    /// <summary>Not named yet. Seen: address passed as rcx to 214EAE0; tested for 0; set to 0.</summary>
    [FieldOffset(0xD590)]
    public uint Unk_D590;

    /// <summary>Draws the models.</summary>
    [FieldOffset(0xDA40)]
    [Source("made by the first function of the renderer factory CSRendererFactory")]
    public CSFlverDrawSystem* FlverDrawSystem;

    /// <summary>Runs the post-processing filters.</summary>
    [FieldOffset(0xDA48)]
    [Source("made by the second function of the renderer factory CSRendererFactory")]
    public CSPostProcessManager* PostProcessManager;

    /// <summary>Lights the scene from the G-buffer.</summary>
    [FieldOffset(0xDA50)]
    [Source("made by 1CDACB0; loads the GXDeferred, GXLightAcc and GXSss shaders")]
    public GXDeferredRenderer* DeferredRenderer;

    /// <summary>Render targets, depth buffers and textures that are reused between passes.</summary>
    [FieldOffset(0xDA58)]
    [Source("made by 1C45690, which also makes the resource manager's pool")]
    public GXRenderTexturePool* TexturePool;

    [FieldOffset(0xDA68)]
    [Source("made by 1CFAD30, which gives it the class's vtable")]
    public GXRendererResourceManager* ResourceManager;

    /// <summary>Reusable GPU visibility queries.</summary>
    [FieldOffset(0xDA70)]
    [Source("made by 1D28A20; hands out GXVisibilityQueryHandle objects")]
    public GXVisibilityQueryPool* VisibilityQueryPool;

    /// <summary>Objects told when the quality settings change.</summary>
    [FieldOffset(0xDA78)]
    [Source("scene contexts add and remove themselves with 1BA6710 and 1BAC180")]
    public GXQualityListenerList* QualityListeners;

    /// <summary>Not named yet. Seen: copied to another object; set to 1.</summary>
    [FieldOffset(0xDA80)]
    public byte Unk_DA80;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0xDA84)]
    public uint Unk_DA84;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xDA88)]
    public byte Unk_DA88;

    [FieldOffset(0xDA89)]
    public byte Unk_DA89;

    [FieldOffset(0xDA8A)]
    public byte Unk_DA8A;

    /// <summary>Not named yet. Seen: set to argument rcx; set through 1BACB70 to 0, by C57910.</summary>
    [FieldOffset(0xDA8E)]
    public byte Unk_DA8E;

    /// <summary>Game time in the renderer goes on. The real time goes on either way.</summary>
    [FieldOffset(0xDA90)]
    [Source("while it is 0 function 1BF6B50 sets the frame time to 0 and adds nothing to the game time")]
    public bool IsTimeRunning;

    /// <summary>Seconds of game time since the renderer started.</summary>
    [FieldOffset(0xDA98)]
    [Source("frame time added every frame; sent to shaders as the time")]
    public double TotalTime;

    /// <summary>Length of the last frame in game seconds.</summary>
    [FieldOffset(0xDAA0)]
    [Source("frame time given to the renderer's update, or 0 while time stands still")]
    public float FrameTime;

    [FieldOffset(0xDAA8)]
    [Source("SmoothedFrameTime added every frame")]
    public double SmoothedTotalTime;

    /// <summary>Average of the last three frame times in seconds.</summary>
    [FieldOffset(0xDAB0)]
    [Source("sum of the last three frame times divided by 3")]
    public float SmoothedFrameTime;

    [FieldOffset(0xDAB4)]
    [Source("goes 0, 1, 2 and picks the sum that is read")]
    public int FrameTimeSumIndex;

    /// <summary>Running sums used to average three frames.</summary>
    [FieldOffset(0xDAB8)]
    [Source("a third of each frame time is added to all three, one is read and cleared per frame")]
    public fixed float FrameTimeSums[3];

    [FieldOffset(0xDAC8)]
    [Source("set by the first timer update, which first copies the game clock to the real clock")]
    public bool TimerStarted;

    /// <summary>Seconds of real time since the renderer started.</summary>
    [FieldOffset(0xDAD0)]
    [Source("performance counter difference divided by its frequency, added every frame")]
    public double RealTotalTime;

    /// <summary>Real length of the last frame in seconds.</summary>
    [FieldOffset(0xDAD8)]
    [Source("performance counter difference divided by its frequency")]
    public float RealFrameTime;

    [FieldOffset(0xDAE0)]
    [Source("SmoothedRealFrameTime added every frame")]
    public double SmoothedRealTotalTime;

    [FieldOffset(0xDAE8)]
    [Source("sum of the last three real frame times divided by 3")]
    public float SmoothedRealFrameTime;

    [FieldOffset(0xDAEC)]
    [Source("goes 0, 1, 2 and picks the sum that is read")]
    public int RealFrameTimeSumIndex;

    [FieldOffset(0xDAF0)]
    [Source("same as FrameTimeSums, for the real frame time")]
    public fixed float RealFrameTimeSums[3];

    [FieldOffset(0xDB00)]
    [Source("performance counter value of the previous frame, subtracted from the new one")]
    public ulong LastCounter;

    /// <summary>Stops time-driven shader animation.</summary>
    [FieldOffset(0xDB08)]
    [Source("function 1BACE70 and the shader constants take time 0 instead of TotalTime when it is set")]
    public bool UseZeroTime;

    /// <summary>Not named yet. Seen: compared with 0; compared with 1; copied to another object.</summary>
    [FieldOffset(0xDB18)]
    public byte Unk_DB18;

    /// <summary>Not named yet. Seen: used in add with GXRenderingSystem&lt;GXSR::GXRenderingSystem&gt;+DB70; add GXRenderingSystem&lt;GXSR::GXRenderingSystem&gt;+DB70; tested for 0.</summary>
    [FieldOffset(0xDB70)]
    public uint Unk_DB70;

    [FieldOffset(0xDB88)]
    public uint Unk_DB88;

    [FieldOffset(0xDB8C)]
    public uint Unk_DB8C;

    /// <summary>Not named yet. Seen: compared with 1.</summary>
    [FieldOffset(0xDBD8)]
    public uint Unk_DBD8;

    /// <summary>Not named yet. Seen: is an index into a table; tested for 0.</summary>
    [FieldOffset(0x14038)]
    public uint Unk_14038;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 11D620.</summary>
    [FieldOffset(0x14078)]
    public ulong Unk_14078;

    /// <summary>Captures the environment map from the scene.</summary>
    [FieldOffset(0x14090)]
    [Source("made by 1C882F0; draws the six cube faces and filters them")]
    public GXEnvironmentMapCapture* EnvironmentMapCapture;

    [FieldOffset(0x14098)]
    [Source("made by 1D32450")]
    public GXSLODDataMaker* SlodDataMaker;

    /// <summary>Quality level in use for each of the 14 graphics options.</summary>
    [FieldOffset(0x140A0)]
    [Source("function 1BA6CE0 compares them with the requested levels; same order as those")]
    public fixed int AppliedQualityLevels[14];

    /// <summary>Requested texture filtering quality level (0-4).</summary>
    [FieldOffset(0x140D8)]
    [Source("first of the 14 levels that function 1BACB30 takes over from the graphics options")]
    public int TextureFilterLevel;

    /// <summary>Requested anti-aliasing quality level (0-4).</summary>
    [FieldOffset(0x140DC)]
    [Source("taken over by 1BACB30")]
    public int AntiAliasingLevel;

    /// <summary>Requested SSAO quality level (0-4).</summary>
    [FieldOffset(0x140E0)]
    [Source("taken over by 1BACB30")]
    public int SsaoLevel;

    /// <summary>Requested depth of field quality level (0-4).</summary>
    [FieldOffset(0x140E4)]
    [Source("taken over by 1BACB30")]
    public int DepthOfFieldLevel;

    /// <summary>Requested motion blur quality level (0-4).</summary>
    [FieldOffset(0x140E8)]
    [Source("taken over by 1BACB30")]
    public int MotionBlurLevel;

    /// <summary>Requested shadow quality level (0-4).</summary>
    [FieldOffset(0x140EC)]
    [Source("taken over by 1BACB30")]
    public int ShadowLevel;

    /// <summary>Requested lighting quality level (0-4).</summary>
    [FieldOffset(0x140F0)]
    [Source("taken over by 1BACB30")]
    public int LightingLevel;

    /// <summary>Requested effects quality level (0-4).</summary>
    [FieldOffset(0x140F4)]
    [Source("taken over by 1BACB30")]
    public int EffectLevel;

    /// <summary>Requested decal quality level (0-4).</summary>
    [FieldOffset(0x140F8)]
    [Source("taken over by 1BACB30")]
    public int DecalLevel;

    /// <summary>Requested reflection quality level (0-4).</summary>
    [FieldOffset(0x140FC)]
    [Source("taken over by 1BACB30")]
    public int ReflectionLevel;

    /// <summary>Requested water surface quality level (0-4).</summary>
    [FieldOffset(0x14100)]
    [Source("taken over by 1BACB30")]
    public int WaterLevel;

    /// <summary>Requested shader quality level (0-4).</summary>
    [FieldOffset(0x14104)]
    [Source("taken over by 1BACB30")]
    public int ShaderLevel;

    /// <summary>Requested volumetric quality level (0-4).</summary>
    [FieldOffset(0x14108)]
    [Source("taken over by 1BACB30")]
    public int VolumetricLevel;

    /// <summary>Requested ray tracing quality level (0-4).</summary>
    [FieldOffset(0x1410C)]
    [Source("taken over by 1BACB30")]
    public int RaytracingLevel;

    /// <summary>The graphics options can no longer change the quality levels.</summary>
    [FieldOffset(0x14110)]
    [Source("1BACB30 leaves the levels alone when set")]
    public bool AreLevelsLocked;

    /// <summary>Quality settings in use.</summary>
    [FieldOffset(0x14120)]
    [Source("F0h bytes; rebuilt when the levels are applied and given to the listeners")]
    public GXQualitySettings* QualitySettings;

    /// <summary>Switches features off when frames take too long.</summary>
    [FieldOffset(0x14128)]
    [Source("made by 1CD22E0, updated with the frame time every frame")]
    public GXLoadBalancer* LoadBalancer;

    /// <summary>Lowers the render resolution when frames take too long.</summary>
    [FieldOffset(0x14130)]
    [Source("made by 1CFAEE0; function 1CFB100 updates the scale once a frame")]
    public GXDynamicResolution* DynamicResolution;

    /// <summary>Stops game time in the renderer.</summary>
    [FieldOffset(0x1413E)]
    [Source("the timer adds nothing and water interaction is not updated while it is set; nothing was seen that sets it")]
    public bool IsTimeStopped;
}
