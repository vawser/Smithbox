using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXRenderingSystem. The renderer: frame timing, quality settings and the systems that draw a scene.</summary>
[GameClass("GXSR::GXRenderingSystem", Vtable = 0x3E3D3E0, Size = 0x13CF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x13CF0)]
public unsafe struct GXRenderingSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::GXSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXSystemMessageListener;

    [FieldOffset(0x10)]
    [Source("constructor 22E3440 argument; 22E8C20 makes every sub-object with it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    [Source("function 22E8C20 makes it with 340h bytes")]
    public GXDrawSceneManager* DrawSceneManager;

    [FieldOffset(0x28)]
    [Source("allocator of the list FreeSceneManagersBegin, set by constructor 22E3440")]
    public nint FreeSceneManagersAllocator;

    /// <summary>Draw scene managers that wait to be used again.</summary>
    [FieldOffset(0x30)]
    [Source("function 22E4EA0 takes the last entry and makes a new manager only when the list is empty")]
    public nint FreeSceneManagersBegin;

    [FieldOffset(0x38)]
    [Source("end of the same list, 22E4EA0")]
    public nint FreeSceneManagersEnd;

    [FieldOffset(0x40)]
    [Source("cleared with the list by 22E3440, released with it by 22E4250")]
    public nint FreeSceneManagersCapacityEnd;

    /// <summary>Number of the frame the renderer last began.</summary>
    [FieldOffset(0x48)]
    [Source("function 22E52F0 (BeginFrame) starts a new frame when the caller's number differs, then stores it")]
    public ulong LastFrameCount;

    [FieldOffset(0x50)]
    [Source("constructor 22E3440 builds it in place; 22E8C20 sets it up with the renderer's own settings")]
    public GXSceneContext MainContext;

    /// <summary>Lights, environment maps, fog volumes and the GPARAM values.</summary>
    [FieldOffset(0xC690)]
    [Source("constructor 22E3440 builds it in place")]
    public GXEnvironmentManager EnvironmentManager;

    /// <summary>Draws the models.</summary>
    [FieldOffset(0xD5F0)]
    [Source("function 22E8C20 gets it from the first function of CSRendererFactory (130AFE0)")]
    public CSFlverDrawSystem* FlverDrawSystem;

    /// <summary>Runs the post-processing filters.</summary>
    [FieldOffset(0xD5F8)]
    [Source("function 22E8C20 gets it from the second function of CSRendererFactory (130B030)")]
    public CSPostProcessManager* PostProcessManager;

    /// <summary>Lights the scene from the G-buffer.</summary>
    [FieldOffset(0xD600)]
    [Source("function 22E8C20 makes it with D30h bytes, constructor 24B4010")]
    public GXDeferredRenderer* DeferredRenderer;

    /// <summary>Render targets, depth buffers and textures that are reused between passes.</summary>
    [FieldOffset(0xD608)]
    [Source("function 22E8C20 makes it with 110h bytes, constructor 2414990")]
    public GXRenderTexturePool* TexturePool;

    [FieldOffset(0xD610)]
    [Source("function 22E8C20 makes it with 48h bytes, constructor 24D7F10")]
    public GXRendererResourceManager* ResourceManager;

    /// <summary>Reusable GPU visibility queries.</summary>
    [FieldOffset(0xD618)]
    [Source("function 22E8C20 makes it with F0h bytes, constructor 24F9770")]
    public GXVisibilityQueryPool* VisibilityQueryPool;

    /// <summary>Objects told when the quality settings change.</summary>
    [FieldOffset(0xD620)]
    [Source("function 22E8C20 makes it; 22E9930 tells every entry about new settings")]
    public GXQualityListenerList* QualityListeners;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0xD628)]
    public byte Unk_D628;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xD62C)]
    public uint Unk_D62C;

    /// <summary>Not named yet. Seen: compared with 0; set to 10101h.</summary>
    [FieldOffset(0xD630)]
    public uint Unk_D630;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xD635)]
    public byte Unk_D635;

    /// <summary>Not named yet. Seen: set to argument rcx; set to 0.</summary>
    [FieldOffset(0xD636)]
    public byte Unk_D636;

    /// <summary>Game time in the renderer goes on.</summary>
    [FieldOffset(0xD638)]
    [Source("timer update 23A5BA0 adds the frame time only while it is set; constructor 23A5420 sets it")]
    public bool IsGameTimeRunning;

    /// <summary>Seconds of game time since the renderer started.</summary>
    [FieldOffset(0xD640)]
    [Source("timer update 23A5BA0 adds the frame time")]
    public double TotalTime;

    /// <summary>Length of the last frame in game seconds.</summary>
    [FieldOffset(0xD648)]
    [Source("timer update 23A5BA0: the frame time, or 0 while time stands still")]
    public float FrameTime;

    [FieldOffset(0xD650)]
    [Source("timer update 23A5BA0 adds SmoothedFrameTime every frame")]
    public double SmoothedTotalTime;

    /// <summary>Average of the last three frame times in seconds.</summary>
    [FieldOffset(0xD658)]
    [Source("timer update 23A5BA0: sum of the last three frame times divided by 3")]
    public float SmoothedFrameTime;

    /// <summary>Which entry of FrameTimeSums is used next.</summary>
    [FieldOffset(0xD65C)]
    [Source("timer update 23A5BA0 steps it through 0, 1 and 2")]
    public int FrameTimeSumIndex;

    /// <summary>Running sums used to average three frames.</summary>
    [FieldOffset(0xD660)]
    [Source("timer update 23A5BA0 adds a third of each frame time to all three, then reads and clears one")]
    public fixed float FrameTimeSums[3];

    [FieldOffset(0xD670)]
    [Source("set by the first timer update 23A5BA0, which first copies the game clock to the real clock")]
    public bool IsRealTimeStarted;

    /// <summary>Seconds of real time since the renderer started.</summary>
    [FieldOffset(0xD678)]
    [Source("timer update 23A5BA0 adds RealFrameTime")]
    public double RealTotalTime;

    /// <summary>Real length of the last frame in seconds.</summary>
    [FieldOffset(0xD680)]
    [Source("timer update 23A5BA0: performance counter difference divided by its frequency")]
    public float RealFrameTime;

    [FieldOffset(0xD688)]
    [Source("timer update 23A5BA0 adds SmoothedRealFrameTime every frame")]
    public double SmoothedRealTotalTime;

    [FieldOffset(0xD690)]
    [Source("timer update 23A5BA0: sum of the last three real frame times divided by 3")]
    public float SmoothedRealFrameTime;

    [FieldOffset(0xD694)]
    [Source("timer update 23A5BA0 steps it through 0, 1 and 2")]
    public int RealFrameTimeSumIndex;

    [FieldOffset(0xD698)]
    [Source("timer update 23A5BA0, the same as FrameTimeSums for the real frame time")]
    public fixed float RealFrameTimeSums[3];

    [FieldOffset(0xD6A8)]
    [Source("timer update 23A5BA0 subtracts it from the new performance counter value")]
    public ulong LastCounter;

    /// <summary>Stops time-driven shader animation.</summary>
    [FieldOffset(0xD6B0)]
    [Source("functions 23768B0, 244C450, 268F6D0 and 26AAD20 give shaders 0 instead of TotalTime when it is set")]
    public bool UseZeroTime;

    /// <summary>Not named yet. Seen: compared with 3; compared with 4; set through 22EB640 to 2, by 4CF730.</summary>
    [FieldOffset(0xD6BC)]
    public uint Unk_D6BC;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 22EDCC0.</summary>
    [FieldOffset(0xD6C0)]
    public ulong Unk_D6C0;

    /// <summary>Not named yet. Seen: used in sub with GXRenderingSystem&lt;GXSR::GXRenderingSystem&gt;+D6D8; tested for 0; set to 0.</summary>
    [FieldOffset(0xD6C8)]
    public ulong Unk_D6C8;

    /// <summary>Not named yet. Seen: sub GXRenderingSystem&lt;GXSR::GXRenderingSystem&gt;+D6C8; set to 0.</summary>
    [FieldOffset(0xD6D8)]
    public ulong Unk_D6D8;

    /// <summary>Not named yet. Seen: set to a new object of 48h bytes; passed as rcx to 24EACA0; tested for 0.</summary>
    [FieldOffset(0xD6E0)]
    public GXRenderingSystem_D6E0* Unk_D6E0;

    /// <summary>Not named yet. Seen: set to 100h.</summary>
    [FieldOffset(0xD6E8)]
    public byte Unk_D6E8;

    /// <summary>Not named yet. Seen: is an index into a table; used in add with GXRenderingSystem&lt;GXSR::GXRenderingSystem&gt;+D710; add GXRenderingSystem&lt;GXSR::GXRenderingSystem&gt;+D710.</summary>
    [FieldOffset(0xD710)]
    public uint Unk_D710;

    [FieldOffset(0xD728)]
    public uint Unk_D728;

    /// <summary>Not named yet. Seen: set to 19000h.</summary>
    [FieldOffset(0xD72C)]
    public uint Unk_D72C;

    /// <summary>Not named yet. Seen: compared with 1; set to 0.</summary>
    [FieldOffset(0xD778)]
    public uint Unk_D778;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); inc.</summary>
    [FieldOffset(0x13BD8)]
    public ulong Unk_13BD8;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x13BE0)]
    public ulong Unk_13BE0;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x13BE8)]
    public ulong Unk_13BE8;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x13BF0)]
    public ulong Unk_13BF0;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x13BF8)]
    public ulong Unk_13BF8;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x13C00)]
    public ulong Unk_13C00;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x13C08)]
    public ulong Unk_13C08;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x13C10)]
    public ulong Unk_13C10;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x13C18)]
    public ulong Unk_13C18;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x13C20)]
    public ulong Unk_13C20;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 290DE0.</summary>
    [FieldOffset(0x13C28)]
    public ulong Unk_13C28;

    /// <summary>Captures the environment map from the scene.</summary>
    [FieldOffset(0x13C30)]
    [Source("function 22E8C20 makes it with 18E00h bytes if the settings ask for it")]
    public GXEnvironmentMapCapture* EnvironmentMapCapture;

    [FieldOffset(0x13C38)]
    [Source("function 22E8C20 makes it with 6B0h bytes only if the settings ask for it; text \"Default.slod\"")]
    public GXSLODDataMaker* SlodDataMaker;

    /// <summary>Quality level in use for each of the 14 graphics options.</summary>
    [FieldOffset(0x13C40)]
    [Source("functions 22E8C20 and 22E55F0 copy the requested levels here when they are applied")]
    public fixed int AppliedQualityLevels[14];

    /// <summary>Requested texture filtering quality level (0-4).</summary>
    [FieldOffset(0x13C78)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int TextureFilterLevel;

    /// <summary>Requested anti-aliasing quality level (0-4).</summary>
    [FieldOffset(0x13C7C)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int AntiAliasingLevel;

    /// <summary>Requested SSAO quality level (0-4).</summary>
    [FieldOffset(0x13C80)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int SsaoLevel;

    /// <summary>Requested depth of field quality level (0-4).</summary>
    [FieldOffset(0x13C84)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int DepthOfFieldLevel;

    /// <summary>Requested motion blur quality level (0-4).</summary>
    [FieldOffset(0x13C88)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int MotionBlurLevel;

    /// <summary>Requested shadow quality level (0-4).</summary>
    [FieldOffset(0x13C8C)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int ShadowLevel;

    /// <summary>Requested lighting quality level (0-4).</summary>
    [FieldOffset(0x13C90)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int LightingLevel;

    /// <summary>Requested effects quality level (0-4); 0 works like 1.</summary>
    [FieldOffset(0x13C94)]
    [Source("function 22E8C20 raises 0 to 1 before it picks the row of QualityLevelTables")]
    public int EffectLevel;

    /// <summary>Requested decal quality level (0-4).</summary>
    [FieldOffset(0x13C98)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int DecalLevel;

    /// <summary>Requested reflection quality level (0-4).</summary>
    [FieldOffset(0x13C9C)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int ReflectionLevel;

    /// <summary>Requested water surface quality level (0-4).</summary>
    [FieldOffset(0x13CA0)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int WaterLevel;

    /// <summary>Requested shader quality level (0-4).</summary>
    [FieldOffset(0x13CA4)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int ShaderLevel;

    /// <summary>Requested volumetric quality level (0-4).</summary>
    [FieldOffset(0x13CA8)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int VolumetricLevel;

    /// <summary>Requested ray tracing quality level (0-4).</summary>
    [FieldOffset(0x13CAC)]
    [Source("function 22E55F0 picks the row of QualityLevelTables with it")]
    public int RaytracingLevel;

    /// <summary>The graphics options can no longer change the quality levels.</summary>
    [FieldOffset(0x13CB0)]
    [Source("function 22EB850 leaves the levels alone when it is set")]
    public bool AreLevelsLocked;

    /// <summary>The settings of every quality level of every graphics option.</summary>
    [FieldOffset(0x13CB8)]
    [Source("function 22E8C20 copies 470h bytes of tables that 1297FD0 fills from the GraphicsConfig params")]
    public nint QualityLevelTables;

    /// <summary>Quality settings in use.</summary>
    [FieldOffset(0x13CC0)]
    [Source("functions 22E8C20 and 22E55F0 fill it from QualityLevelTables")]
    public GXQualitySettings* QualitySettings;

    /// <summary>Switches features off when frames take too long.</summary>
    [FieldOffset(0x13CC8)]
    [Source("function 22EBF80 updates it with the frame time every frame")]
    public GXLoadBalancer* LoadBalancer;

    /// <summary>Lowers the render resolution when frames take too long.</summary>
    [FieldOffset(0x13CD0)]
    [Source("function 22E8C20 makes it with 38h bytes; 24D8880 updates it")]
    public GXDynamicResolution* DynamicResolution;

    /// <summary>Not named yet. Seen: copied to global 4D702A0; set to 1010101h.</summary>
    [FieldOffset(0x13CD8)]
    public uint Unk_13CD8;

    /// <summary>Not named yet. Seen: copied to global 4D702A4; set to 1.</summary>
    [FieldOffset(0x13CDC)]
    public ushort Unk_13CDC;

    /// <summary>Game time in the renderer stands still, as in photo mode or in the archive dialog.</summary>
    [FieldOffset(0x13CDE)]
    [Source("function 129D380 sets it every frame to what 1298F50 returns: true in photo mode or the archive dialog (A53AC0) unless one of six menu flags is set; the timer update 23A5BA0 then adds nothing")]
    public bool IsTimeStopped;

    /// <summary>Not named yet. Seen: set to a new object of 20h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of GXSR::GXRenderingSystem+13CE0.</summary>
    [FieldOffset(0x13CE0)]
    public GXRenderingSystem_13CE0* Unk_13CE0;

    /// <summary>Not named yet. Seen: set to the result of 23E8E60; set to 0.</summary>
    [FieldOffset(0x13CE8)]
    public byte Unk_13CE8;

    /// <summary>The environment map capture has had its turn this frame.</summary>
    [FieldOffset(0x13CE9)]
    [Source("function 22E55F0 clears it when the frame number changes, sets it after updating EnvironmentMapCapture and does that only while it is clear")]
    public bool IsEnvironmentMapUpdated;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x13CEB)]
    public byte Unk_13CEB;
}
