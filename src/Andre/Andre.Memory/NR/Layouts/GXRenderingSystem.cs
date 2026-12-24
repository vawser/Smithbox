using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXRenderingSystem. The renderer: frame timing, quality settings and the systems that draw a scene.</summary>
[GameClass("GXSR::GXRenderingSystem", Size = 0x14150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14150)]
public unsafe struct GXRenderingSystem
{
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

    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Frame in which the render scale was last worked out.</summary>
    [FieldOffset(0x50)]
    [Source("the graphics device's frame number is stored after dynamic resolution was updated and compared before")]
    public ulong LastResolutionFrame;

    [FieldOffset(0x60)]
    [Source("scene context set up by 1BBE200 with the renderer's own settings")]
    public GXSceneContext MainContext;

    [FieldOffset(0xCAF8)]
    public ulong Unk_CAF8;

    [FieldOffset(0xCB00)]
    public ulong Unk_CB00;

    [FieldOffset(0xCB08)]
    public ulong Unk_CB08;

    [FieldOffset(0xCBD8)]
    public ulong Unk_CBD8;

    [FieldOffset(0xCC08)]
    public ulong Unk_CC08;

    [FieldOffset(0xCC90)]
    public uint Unk_CC90;

    [FieldOffset(0xCDF0)]
    public ulong Unk_CDF0;

    [FieldOffset(0xD228)]
    public byte Unk_D228;

    [FieldOffset(0xD248)]
    public ulong Unk_D248;

    [FieldOffset(0xD289)]
    public byte Unk_D289;

    [FieldOffset(0xD2AC)]
    public uint Unk_D2AC;

    [FieldOffset(0xD2C0)]
    public ulong Unk_D2C0;

    [FieldOffset(0xD2D8)]
    public ulong Unk_D2D8;

    [FieldOffset(0xD2E0)]
    public ulong Unk_D2E0;

    [FieldOffset(0xD308)]
    public ulong Unk_D308;

    [FieldOffset(0xD310)]
    public ulong Unk_D310;

    [FieldOffset(0xD338)]
    public ulong Unk_D338;

    [FieldOffset(0xD340)]
    public ulong Unk_D340;

    [FieldOffset(0xD348)]
    public ulong Unk_D348;

    [FieldOffset(0xD350)]
    public ulong Unk_D350;

    [FieldOffset(0xD360)]
    public ulong Unk_D360;

    [FieldOffset(0xD368)]
    public ulong Unk_D368;

    [FieldOffset(0xD378)]
    public ulong Unk_D378;

    [FieldOffset(0xD388)]
    public ulong Unk_D388;

    [FieldOffset(0xD398)]
    public ulong Unk_D398;

    [FieldOffset(0xD538)]
    public ulong Unk_D538;

    [FieldOffset(0xD540)]
    public ulong Unk_D540;

    [FieldOffset(0xD548)]
    public ulong Unk_D548;

    [FieldOffset(0xD550)]
    public ulong Unk_D550;

    [FieldOffset(0xD560)]
    public Vector4 Unk_D560;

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

    [FieldOffset(0xDA80)]
    public byte Unk_DA80;

    [FieldOffset(0xDA84)]
    public uint Unk_DA84;

    [FieldOffset(0xDA88)]
    public byte Unk_DA88;

    [FieldOffset(0xDA89)]
    public byte Unk_DA89;

    [FieldOffset(0xDA8A)]
    public byte Unk_DA8A;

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

    [FieldOffset(0xDB18)]
    public byte Unk_DB18;

    [FieldOffset(0xDB70)]
    public uint Unk_DB70;

    [FieldOffset(0xDB88)]
    public uint Unk_DB88;

    [FieldOffset(0xDB8C)]
    public uint Unk_DB8C;

    [FieldOffset(0xDBD8)]
    public uint Unk_DBD8;

    [FieldOffset(0x14038)]
    public uint Unk_14038;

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
