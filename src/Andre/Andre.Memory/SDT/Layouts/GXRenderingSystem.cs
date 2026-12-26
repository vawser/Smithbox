using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXRenderingSystem</summary>
[GameClass("GXSR::GXRenderingSystem", Vtable = 0x323CF00, Size = 0x12670)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x12670)]
public unsafe struct GXRenderingSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::GXSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXSystemMessageListener;

    [FieldOffset(0x10)]
    [Source("constructor 1591E0 stores its argument; 15A190 makes every sub-object with it")]
    public nint Allocator;

    [FieldOffset(0x20)]
    [Source("15A190 makes it through 2E6B50; 15B6D0 lets every other manager share its allocators")]
    public GXDrawSceneManager* DrawSceneManager;

    [FieldOffset(0x28)]
    [Source("159670 frees the list FreeSceneManagersBegin with it")]
    public nint FreeSceneManagersAllocator;

    /// <summary>Draw scene managers that wait to be used again.</summary>
    [FieldOffset(0x30)]
    [Source("15B6D0 takes the last entry and makes a new manager only when the list is empty")]
    public nint FreeSceneManagersBegin;

    [FieldOffset(0x38)]
    [Source("15B6D0 takes the last entry and lowers it")]
    public nint FreeSceneManagersEnd;

    [FieldOffset(0x40)]
    [Source("third pointer of the list FreeSceneManagersBegin; 159670 clears it, 15B7C0 compares it when adding")]
    public nint FreeSceneManagersCapacityEnd;

    /// <summary>Frame in which the draw scene manager was last emptied.</summary>
    [FieldOffset(0x48)]
    [Source("15B960 compares it with the frame counter of the graphics core and empties the draw scene manager lists only once per frame")]
    public ulong LastResetFrame;

    [FieldOffset(0x50)]
    [Source("constructor 1591E0 sets it up in place through 13CB60")]
    public GXSceneContext MainContext;

    [FieldOffset(0x11330)]
    [Source("constructor 1591E0 sets it up in place through 188110")]
    public GXEnvironmentManager EnvironmentManager;

    /// <summary>Draws the models.</summary>
    [FieldOffset(0x12050)]
    [Source("made by the renderer factory (F3CFC0)")]
    public SprjFlverDrawSystem* FlverDrawSystem;

    /// <summary>Runs the post-processing filters.</summary>
    [FieldOffset(0x12058)]
    [Source("made by the renderer factory (F3D010)")]
    public SprjPostProcessManager* PostProcessManager;

    /// <summary>Lights the scene from the G-buffer.</summary>
    [FieldOffset(0x12060)]
    [Source("15A190 makes it through 267650; holds the GXLightAcc and GXSss shader users")]
    public GXDeferredRenderer* DeferredRenderer;

    /// <summary>Render targets, depth buffers and textures that are reused between passes.</summary>
    [FieldOffset(0x12068)]
    [Source("15A190 makes it before the resource manager")]
    public GXRenderTexturePool* TexturePool;

    [FieldOffset(0x12070)]
    [Source("class known from its vtable; 13DD90 begins its requests with 2E97E0")]
    public GXRendererResourceManager* ResourceManager;

    /// <summary>Reusable GPU visibility queries.</summary>
    [FieldOffset(0x12078)]
    [Source("15A190 makes it through 2E98A0")]
    public GXVisibilityQueryPool* VisibilityQueryPool;

    /// <summary>Objects told when the quality settings change.</summary>
    [FieldOffset(0x12080)]
    [Source("cleared by 1591E0; 13DD90 adds the scene context to it")]
    public GXQualityListenerList* QualityListeners;

    [FieldOffset(0x12088)]
    [Source("15E020; label \"MultiThreadRendering\"; 1591E0 sets 1")]
    public bool MultithreadedRenderingEnabled;

    [FieldOffset(0x1208C)]
    [Source("15E020; label \"Rendering Thread Count\"; 1591E0 sets 0")]
    public int RenderingThreadCount;

    /// <summary>Equal models are drawn together.</summary>
    [FieldOffset(0x12090)]
    [Source("15E020; label \"Enable\" under \"Instancing\"; 19EEF0 checks it")]
    public bool InstancingEnabled;

    /// <summary>Animated models are drawn together too.</summary>
    [FieldOffset(0x12091)]
    [Source("15E020; label \"EnableBoneInstancing\"; 19C5E0 checks it")]
    public bool BoneInstancingEnabled;

    [FieldOffset(0x12092)]
    [Source("15E020; label \"TessellationInstancing\"; 19EEF0 checks it")]
    public bool TessellationInstancingEnabled;

    /// <summary>Nothing was found that reads it.</summary>
    [FieldOffset(0x12093)]
    [Source("15E020; label \"Enable Deprecated Model Draw\"; 1591E0 sets 0")]
    public bool OldModelDrawingEnabled;

    /// <summary>Triangles that cannot be seen are left out before drawing. Nothing was found that reads it.</summary>
    [FieldOffset(0x12094)]
    [Source("15E020; label \"Enable Primitive Culling\"; 1591E0 sets 1")]
    public bool PrimitiveCullingEnabled;

    [FieldOffset(0x12095)]
    [Source("15E020; label \"[VisibilityScene] Enable DepthOnly\"; 1969C0 checks it")]
    public bool DepthOnlyVisibilityEnabled;

    /// <summary>The reflected scene leaves out what the visibility test found hidden.</summary>
    [FieldOffset(0x12096)]
    [Source("15E020; label \"Reflection Use VisbleTest Result\"")]
    public bool ReflectionUsesVisibilityResult;

    /// <summary>The renderer's clock has run at least once.</summary>
    [FieldOffset(0x12098)]
    [Source("2E55F0 sets it; the first update copies the game clock to the real clock")]
    public bool TimerStarted;

    /// <summary>Seconds of game time since the renderer started.</summary>
    [FieldOffset(0x1209C)]
    [Source("2E55F0 adds the frame time every frame; 19A690 copies it into shader constants")]
    public float TotalTime;

    [FieldOffset(0x120A0)]
    [Source("2E55F0 adds SmoothedFrameTime every frame")]
    public float SmoothedTotalTime;

    /// <summary>Average of the last three frame times in seconds.</summary>
    [FieldOffset(0x120A4)]
    [Source("2E55F0 adds up a third of each of the last three frame times")]
    public float SmoothedFrameTime;

    /// <summary>Seconds of real time since the renderer started.</summary>
    [FieldOffset(0x120A8)]
    [Source("2E55F0 adds the performance counter difference divided by its frequency every frame")]
    public float RealTotalTime;

    [FieldOffset(0x120AC)]
    [Source("2E55F0 adds SmoothedRealFrameTime every frame")]
    public float SmoothedRealTotalTime;

    /// <summary>Real length of the last frame in seconds.</summary>
    [FieldOffset(0x120B0)]
    [Source("2E55F0 divides the performance counter difference by its frequency")]
    public float RealFrameTime;

    /// <summary>Average of the last three real frame times in seconds.</summary>
    [FieldOffset(0x120B4)]
    [Source("2E55F0 adds up a third of each of the last three real frame times")]
    public float SmoothedRealFrameTime;

    /// <summary>Length of the last frame in game seconds.</summary>
    [FieldOffset(0x120B8)]
    [Source("frame time 15B600 is given, stored by 2E55F0")]
    public float FrameTime;

    [FieldOffset(0x120C0)]
    [Source("performance counter value of the previous frame, subtracted from the new one in 2E55F0")]
    public ulong LastCounter;

    /// <summary>Running sums used to average three frames.</summary>
    [FieldOffset(0x120C8)]
    [Source("2E55F0 adds a third of each frame time to all three, then reads and clears one per frame")]
    public fixed float FrameTimeSums[3];

    [FieldOffset(0x120D4)]
    [Source("same as FrameTimeSums, for the real frame time (2E55F0)")]
    public fixed float RealFrameTimeSums[3];

    [FieldOffset(0x120E0)]
    [Source("2E55F0 moves it 0, 1, 2 and picks the sum that is read")]
    public int FrameTimeSumIndex;

    /// <summary>Settings the renderer was started with.</summary>
    [FieldOffset(0x120E8)]
    [Source("15A190 copies the 70h bytes of its settings argument to it; the members below belong to it too")]
    public fixed byte InitConfig[100];

    [FieldOffset(0x1214C)]
    [Source("15A190 makes EnvironmentMapCapture when this is set in its settings")]
    public bool CreatesEnvironmentMapCapture;

    [FieldOffset(0x1214D)]
    [Source("15A190 makes SlodDataMaker when this is set in its settings")]
    public bool CreatesSlodDataMaker;

    [FieldOffset(0x12150)]
    [Source("15A190 makes SlodDataMaker with it, or with Allocator when it is null")]
    public nint SlodAllocator;

    /// <summary>Debug window of the renderer.</summary>
    [FieldOffset(0x12548)]
    [Source("15DA00 makes a dialog titled \"Rendering System\" and stores it here")]
    public GUITweakerDialog* DebugDialog;

    /// <summary>Debug window with the renderer's settings.</summary>
    [FieldOffset(0x12550)]
    [Source("15F060 makes a dialog titled \"Rendering System:Setting\" and stores it here")]
    public GUITweakerDialog* SettingDialog;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 123500.</summary>
    [FieldOffset(0x12558)]
    public ulong Unk_12558;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 123500.</summary>
    [FieldOffset(0x12560)]
    public ulong Unk_12560;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 123500.</summary>
    [FieldOffset(0x12568)]
    public ulong Unk_12568;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 123500.</summary>
    [FieldOffset(0x12570)]
    public ulong Unk_12570;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 123500.</summary>
    [FieldOffset(0x12578)]
    public ulong Unk_12578;

    /// <summary>Settings part of the debug window.</summary>
    [FieldOffset(0x12580)]
    [Source("15DE50 stores the group titled \"Settings\" here")]
    public GUITweakerGroupItem* SettingsGroup;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 123500.</summary>
    [FieldOffset(0x12588)]
    public ulong Unk_12588;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 123500.</summary>
    [FieldOffset(0x12590)]
    public ulong Unk_12590;

    /// <summary>Captures the environment map from the scene.</summary>
    [FieldOffset(0x12598)]
    [Source("cleared by 1591E0; 15BA10 draws the scene with its context")]
    public GXEnvironmentMapCapture* EnvironmentMapCapture;

    [FieldOffset(0x125A0)]
    [Source("15A190 creates it only if the init config asks for it")]
    public GXSLODDataMaker* SlodDataMaker;

    /// <summary>Quality level in use for each of the 13 graphics options, in the order of the requested ones that follow.</summary>
    [FieldOffset(0x125A8)]
    [Source("15BA10 compares it with the requested levels and copies them here when they are applied")]
    public fixed int AppliedQualityLevels[13];

    /// <summary>Requested texture filtering quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x125DC)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int TextureFilterLevel;

    /// <summary>Requested anti-aliasing quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x125E0)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int AntiAliasingLevel;

    /// <summary>Requested SSAO quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x125E4)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int SsaoLevel;

    /// <summary>Requested depth of field quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x125E8)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int DepthOfFieldLevel;

    /// <summary>Requested motion blur quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x125EC)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int MotionBlurLevel;

    /// <summary>Requested shadow quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x125F0)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int ShadowLevel;

    /// <summary>Requested lighting quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x125F4)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int LightingLevel;

    /// <summary>Requested effects quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra. At start-up 0 gets the settings of 1.</summary>
    [FieldOffset(0x125F8)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020; 15A190 takes at least row 1 at the first fill")]
    public int EffectLevel;

    /// <summary>Requested decal quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x125FC)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int DecalLevel;

    /// <summary>Requested reflection quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x12600)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int ReflectionLevel;

    /// <summary>Requested water surface quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x12604)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int WaterLevel;

    /// <summary>Requested shader quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x12608)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int ShaderLevel;

    /// <summary>Requested volumetric quality level: 0 off, 1 low, 2 medium, 3 high, 4 ultra.</summary>
    [FieldOffset(0x1260C)]
    [Source("chosen from the graphics options, picks the Gconfig row; values from the menu 15E020")]
    public int VolumetricLevel;

    /// <summary>The graphics options can no longer change the quality levels.</summary>
    [FieldOffset(0x12610)]
    [Source("label \"Ignore External Settings\" in 15E020; 15B900, which takes the levels of the options, leaves when it is set")]
    public bool AreLevelsLocked;

    /// <summary>Settings of every quality level: for each graphics option in turn, five rows, one for each level.</summary>
    [FieldOffset(0x12618)]
    [Source("15A190 allocates 364h bytes and copies the values of every Gconfig row into it (filled by F82C60); 15BA10 reads the chosen rows")]
    public nint QualityLevelTables;

    /// <summary>Quality settings in use.</summary>
    [FieldOffset(0x12620)]
    [Source("15A190 fills it from the tables of the chosen levels")]
    public GXQualitySettings* QualitySettings;

    /// <summary>Switches features off when the frame rate drops.</summary>
    [FieldOffset(0x12628)]
    [Source("cleared by 1591E0; its values come from LoadBalancerParam")]
    public GXLoadBalancer* LoadBalancer;
}
