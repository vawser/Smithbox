using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXRenderingSystem</summary>
[GameClass("GXSR::GXRenderingSystem", Vtable = 0x2F10500, Size = 0x13A80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x13A80)]
public unsafe struct GXRenderingSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::GXSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXSystemMessageListener;

    [FieldOffset(0x10)]
    [Source("passed to every sub-object at construction")]
    public nint Allocator;

    [FieldOffset(0x20)]
    [Source("created at initialisation")]
    public GXDrawSceneManager* DrawSceneManager;

    [FieldOffset(0x28)]
    [Source("1A07BA0 frees the list FreeSceneManagersBegin with it")]
    public nint FreeSceneManagersAllocator;

    /// <summary>Draw scene managers that wait to be used again.</summary>
    [FieldOffset(0x30)]
    [Source("a request takes the last entry and makes a new manager only when the list is empty")]
    public nint FreeSceneManagersBegin;

    [FieldOffset(0x38)]
    [Source("end of the same list")]
    public nint FreeSceneManagersEnd;

    [FieldOffset(0x40)]
    [Source("third pointer of the list FreeSceneManagersBegin; 1A07BA0 clears it, 1A0DC80 compares it when adding")]
    public nint FreeSceneManagersCapacityEnd;

    /// <summary>Frame in which the draw scene manager was last emptied.</summary>
    [FieldOffset(0x48)]
    [Source("1A08180 compares it with the frame counter of the graphics core and empties the draw scene manager lists only once per frame")]
    public ulong LastResetFrame;

    [FieldOffset(0x50)]
    [Source("scene context created with the renderer's own init config")]
    public GXSceneContext MainContext;

    [FieldOffset(0xC500)]
    [Source("constructed in place")]
    public GXEnvironmentManager EnvironmentManager;

    /// <summary>Draws the models.</summary>
    [FieldOffset(0xD400)]
    [Source("made by the renderer factory, which returns a CSFlverDrawSystem")]
    public CSFlverDrawSystem* FlverDrawSystem;

    /// <summary>Runs the post-processing filters.</summary>
    [FieldOffset(0xD408)]
    [Source("made by the renderer factory, which returns a CSPostProcessManager")]
    public CSPostProcessManager* PostProcessManager;

    /// <summary>Lights the scene from the G-buffer.</summary>
    [FieldOffset(0xD410)]
    [Source("holds the GXDeferred, GXLightAcc and GXSss shader users")]
    public GXDeferredRenderer* DeferredRenderer;

    /// <summary>Render targets, depth buffers and textures that are reused between passes.</summary>
    [FieldOffset(0xD418)]
    [Source("created before the resource manager, which points at the same class")]
    public GXRenderTexturePool* TexturePool;

    [FieldOffset(0xD420)]
    [Source("class known from its vtable")]
    public GXRendererResourceManager* ResourceManager;

    /// <summary>Reusable GPU visibility queries.</summary>
    [FieldOffset(0xD428)]
    [Source("hands out GXVisibilityQuery objects")]
    public GXVisibilityQueryPool* VisibilityQueryPool;

    /// <summary>Objects told when the quality settings change.</summary>
    [FieldOffset(0xD430)]
    [Source("scene contexts add and remove themselves here")]
    public GXQualityListenerList* QualityListeners;

    /// <summary>Not named yet. Seen: compared with 0; set to 10101h.</summary>
    [FieldOffset(0xD440)]
    public uint Unk_D440;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xD445)]
    public byte Unk_D445;

    /// <summary>Not named yet. Seen: set to argument rcx; set to 0.</summary>
    [FieldOffset(0xD446)]
    public byte Unk_D446;

    [FieldOffset(0xD448)]
    [Source("set by the first timer update, which first copies the game clock to the real clock")]
    public bool TimerStarted;

    /// <summary>Seconds of game time since the renderer started.</summary>
    [FieldOffset(0xD450)]
    [Source("frame time added every frame; sent to shaders as the time")]
    public double TotalTime;

    [FieldOffset(0xD458)]
    [Source("SmoothedFrameTime added every frame")]
    public double SmoothedTotalTime;

    /// <summary>Average of the last three frame times in seconds.</summary>
    [FieldOffset(0xD460)]
    [Source("sum of the last three frame times divided by 3")]
    public float SmoothedFrameTime;

    /// <summary>Seconds of real time since the renderer started.</summary>
    [FieldOffset(0xD468)]
    [Source("performance counter difference divided by its frequency, added every frame")]
    public double RealTotalTime;

    [FieldOffset(0xD470)]
    [Source("SmoothedRealFrameTime added every frame")]
    public double SmoothedRealTotalTime;

    /// <summary>Real length of the last frame in seconds.</summary>
    [FieldOffset(0xD478)]
    [Source("performance counter difference divided by its frequency")]
    public float RealFrameTime;

    [FieldOffset(0xD47C)]
    [Source("sum of the last three real frame times divided by 3")]
    public float SmoothedRealFrameTime;

    /// <summary>Length of the last frame in game seconds.</summary>
    [FieldOffset(0xD480)]
    [Source("frame time given to the renderer's update")]
    public float FrameTime;

    [FieldOffset(0xD488)]
    [Source("performance counter value of the previous frame, subtracted from the new one")]
    public ulong LastCounter;

    /// <summary>Running sums used to average three frames.</summary>
    [FieldOffset(0xD490)]
    [Source("a third of each frame time is added to all three, one is read and cleared per frame")]
    public fixed float FrameTimeSums[3];

    [FieldOffset(0xD49C)]
    [Source("same as FrameTimeSums, for the real frame time")]
    public fixed float RealFrameTimeSums[3];

    [FieldOffset(0xD4A8)]
    [Source("goes 0, 1, 2 and picks the sum that is read")]
    public int FrameTimeSumIndex;

    /// <summary>Stops time-driven shader animation.</summary>
    [FieldOffset(0xD4AC)]
    [Source("shaders get time 0 instead of TotalTime when set")]
    public bool UseZeroTime;

    /// <summary>Not named yet. Seen: is an index into a table; used in add with GXSR::GXRenderingSystem+D4D4; add GXSR::GXRenderingSystem+D4D4.</summary>
    [FieldOffset(0xD4D4)]
    public uint Unk_D4D4;

    [FieldOffset(0xD4EC)]
    public uint Unk_D4EC;

    [FieldOffset(0xD4F0)]
    public Vector4 Unk_D4F0;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); inc.</summary>
    [FieldOffset(0x13978)]
    public ulong Unk_13978;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x13980)]
    public ulong Unk_13980;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x13988)]
    public ulong Unk_13988;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x13990)]
    public ulong Unk_13990;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x13998)]
    public ulong Unk_13998;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x139A0)]
    public ulong Unk_139A0;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x139A8)]
    public ulong Unk_139A8;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x139B0)]
    public ulong Unk_139B0;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x139B8)]
    public ulong Unk_139B8;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x139C0)]
    public ulong Unk_139C0;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x139C8)]
    public ulong Unk_139C8;

    /// <summary>Captures the environment map from the scene.</summary>
    [FieldOffset(0x139D0)]
    [Source("draws the six cube faces and filters them")]
    public GXEnvironmentMapCapture* EnvironmentMapCapture;

    [FieldOffset(0x139D8)]
    [Source("created only if the init config asks for it")]
    public GXSLODDataMaker* SlodDataMaker;

    /// <summary>Quality level in use for each of the 14 graphics options.</summary>
    [FieldOffset(0x139E0)]
    [Source("copy of the requested levels made when they are applied")]
    public fixed int AppliedQualityLevels[14];

    /// <summary>Requested texture filtering quality level (0-4).</summary>
    [FieldOffset(0x13A18)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int TextureFilterLevel;

    /// <summary>Requested anti-aliasing quality level (0-4).</summary>
    [FieldOffset(0x13A1C)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int AntiAliasingLevel;

    /// <summary>Requested SSAO quality level (0-4).</summary>
    [FieldOffset(0x13A20)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int SsaoLevel;

    /// <summary>Requested depth of field quality level (0-4).</summary>
    [FieldOffset(0x13A24)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int DepthOfFieldLevel;

    /// <summary>Requested motion blur quality level (0-4).</summary>
    [FieldOffset(0x13A28)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int MotionBlurLevel;

    /// <summary>Requested shadow quality level (0-4).</summary>
    [FieldOffset(0x13A2C)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int ShadowLevel;

    /// <summary>Requested lighting quality level (0-4).</summary>
    [FieldOffset(0x13A30)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int LightingLevel;

    /// <summary>Requested effects quality level (0-4); 0 works like 1.</summary>
    [FieldOffset(0x13A34)]
    [Source("chosen from the graphics options; 0 is raised to 1 when it is applied")]
    public int EffectLevel;

    /// <summary>Requested decal quality level (0-4).</summary>
    [FieldOffset(0x13A38)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int DecalLevel;

    /// <summary>Requested reflection quality level (0-4).</summary>
    [FieldOffset(0x13A3C)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int ReflectionLevel;

    /// <summary>Requested water surface quality level (0-4).</summary>
    [FieldOffset(0x13A40)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int WaterLevel;

    /// <summary>Requested shader quality level (0-4).</summary>
    [FieldOffset(0x13A44)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int ShaderLevel;

    /// <summary>Requested volumetric quality level (0-4).</summary>
    [FieldOffset(0x13A48)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int VolumetricLevel;

    /// <summary>Requested ray tracing quality level (0-4).</summary>
    [FieldOffset(0x13A4C)]
    [Source("chosen from the graphics options, picks the Gconfig row")]
    public int RaytracingLevel;

    /// <summary>The graphics options can no longer change the quality levels.</summary>
    [FieldOffset(0x13A50)]
    [Source("the option setter leaves the levels alone when set")]
    public bool AreLevelsLocked;

    [FieldOffset(0x13A58)]
    [Source("tables the Gconfig rows of every quality level are read into")]
    public nint QualityLevelTables;

    /// <summary>Quality settings in use.</summary>
    [FieldOffset(0x13A60)]
    [Source("rebuilt from the tables when the levels are applied")]
    public GXQualitySettings* QualitySettings;

    /// <summary>Switches features off when frames take too long.</summary>
    [FieldOffset(0x13A68)]
    [Source("updated with the frame time every frame")]
    public GXLoadBalancer* LoadBalancer;

    /// <summary>Lowers the render resolution when frames take too long.</summary>
    [FieldOffset(0x13A70)]
    [Source("holds the target frame milliseconds and the lowest and highest scale")]
    public nint DynamicResolution;

    [FieldOffset(0x13A7E)]
    public byte Unk_13A7E;
}
