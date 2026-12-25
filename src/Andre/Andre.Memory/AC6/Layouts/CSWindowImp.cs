using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWindowImp. Its size isn't known: the struct ends at the last field found. Game window: its size, screen mode and graphics settings</summary>
[GameClass("CS::CSWindowImp", Vtable = 0x3B7BEC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A1)]
public unsafe struct CSWindowImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the window</summary>
    [FieldOffset(0x8)]
    [Source("handed to every window call; compared with the foreground window (3251C50)")]
    public nint WindowHandle;

    /// <summary>Text of the title bar</summary>
    [FieldOffset(0x10)]
    [Source("3251ED0 stores it, 3251D30 hands it over when it makes the window")]
    public nint WindowTitle;

    /// <summary>Name the window class is registered under</summary>
    [FieldOffset(0x18)]
    [Source("3251ED0 stores it, 3251D30 puts it in the class name of the window class")]
    public nint WindowClassName;

    /// <summary>Left edge of the window on the desktop</summary>
    [FieldOffset(0x20)]
    [Source("17738D0 reads it from the user's config, 17760F0 stores the place of the window")]
    public int WindowX;

    /// <summary>Top edge of the window on the desktop</summary>
    [FieldOffset(0x24)]
    [Source("17738D0 reads it from the user's config, 17760F0 stores the place of the window")]
    public int WindowY;

    /// <summary>Width in pixels of the current screen mode</summary>
    [FieldOffset(0x28)]
    [Source("set from the size of the chosen screen mode (1777B60)")]
    public int Width;

    /// <summary>Height in pixels of the current screen mode</summary>
    [FieldOffset(0x2C)]
    [Source("set from the size of the chosen screen mode (1777B60)")]
    public int Height;

    /// <summary>Windows module the window belongs to</summary>
    [FieldOffset(0x30)]
    [Source("constructor 1773170 stores what 167D900 returns")]
    public nint ModuleHandle;

    [FieldOffset(0x38)]
    public CSScreenModeCtrl* ScreenModeCtrl;

    /// <summary>Mouse cursor of the window; 0 for none</summary>
    [FieldOffset(0x40)]
    [Source("1775A60 sets it as the cursor on message 20; 0 in the constructor")]
    public nint Cursor;

    /// <summary>True while the user drags or resizes the window</summary>
    [FieldOffset(0x48)]
    [Source("the window function 1775A60 sets it on message 231 (move or size begins) and clears it on 232")]
    public bool IsMovingOrSizing;

    /// <summary>True when Alt+Enter was pressed</summary>
    [FieldOffset(0x4C)]
    [Source("set by Alt+Enter (17759A0), handled and cleared by the update")]
    public bool IsScreenModeToggleAsked;

    /// <summary>Width in pixels the game draws at</summary>
    [FieldOffset(0x58)]
    [Source("17760F0 sets it with the size it gives the graphics; 1778DC0 compares the window with it")]
    public int DrawWidth;

    /// <summary>Height in pixels the game draws at</summary>
    [FieldOffset(0x5C)]
    [Source("17760F0 sets it with the size it gives the graphics; 1778DC0 compares the window with it")]
    public int DrawHeight;

    /// <summary>True while a timer keeps the game running during a window drag or while the window is minimized</summary>
    [FieldOffset(0x60)]
    [Source("set with SetTimer (1773680), cleared with KillTimer (17747F0); 1775A60 starts it when the window is minimized, moved or sized")]
    public bool IsUpdateTimerRunning;

    /// <summary>True if the window had the focus when the desktop size was last checked</summary>
    [FieldOffset(0x61)]
    [Source("compared with the focus of this frame in the update")]
    public bool HadFocusOnUpdate;

    /// <summary>True when the window really is in exclusive fullscreen</summary>
    [FieldOffset(0x62)]
    [Source("result of the fullscreen query of the swap chain (1776EB0)")]
    public bool IsExclusiveFullscreen;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x63)]
    public byte Unk_63;

    /// <summary>True when the drawing size must follow the new window size</summary>
    [FieldOffset(0x64)]
    [Source("set by the size messages, handled by 17760F0")]
    public bool IsResizeAsked;

    /// <summary>Not named yet. Seen: compared with the result of 22DB260; returned by 1778DC0; set to 0.</summary>
    [FieldOffset(0x65)]
    public byte Unk_65;

    /// <summary>Not named yet. Seen: returned by 1778DC0; set to 0.</summary>
    [FieldOffset(0x66)]
    public byte Unk_66;

    /// <summary>Monitor the window is on, as an index</summary>
    [FieldOffset(0x67)]
    [Source("picks the monitor whose rectangle is used (177E9A0)")]
    public byte MonitorIndex;

    /// <summary>Frames in a row in which the window has its final size and mode; stops at 2, which counts as settled</summary>
    [FieldOffset(0x68)]
    [Source("1776EB0 raises it while 1778DC0 finds that the window and drawing size are as asked for, holds it at 2, and sets 0 as soon as they are not")]
    public short SizeMatchFrames;

    /// <summary>Width in pixels in windowed mode (in use)</summary>
    [FieldOffset(0x6C)]
    [Source("config member 0, Resolution-WindowScreenWidth in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int WindowedWidth;

    /// <summary>Height in pixels in windowed mode (in use)</summary>
    [FieldOffset(0x70)]
    [Source("config member 4, Resolution-WindowScreenHeight in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int WindowedHeight;

    /// <summary>Width in pixels in fullscreen mode (in use)</summary>
    [FieldOffset(0x74)]
    [Source("config member 8, Resolution-FullScreenWidth in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int FullscreenWidth;

    /// <summary>Height in pixels in fullscreen mode (in use)</summary>
    [FieldOffset(0x78)]
    [Source("config member C, Resolution-FullScreenHeight in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int FullscreenHeight;

    /// <summary>Width in pixels in borderless mode (in use)</summary>
    [FieldOffset(0x7C)]
    [Source("config member 10, Resolution-BorderlessScreenWidth in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int BorderlessWidth;

    /// <summary>Height in pixels in borderless mode (in use)</summary>
    [FieldOffset(0x80)]
    [Source("config member 14, Resolution-BorderlessScreenHeight in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int BorderlessHeight;

    /// <summary>Screen mode; 0 windowed, 1 fullscreen, 2 borderless (in use)</summary>
    [FieldOffset(0x84)]
    [Source("config member 18, ScreenMode in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int ScreenMode;

    /// <summary>Frame rate limit; 0 is 30, 1 is 60, 2 is 90, 3 is 120 frames per second (in use)</summary>
    [FieldOffset(0x88)]
    [Source("config member 1C, FpsType in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int FrameRateLimit;

    /// <summary>1 when the game waits for the screen refresh, 0 when not (in use)</summary>
    [FieldOffset(0x8C)]
    [Source("config member 20, VSync in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int VSync;

    /// <summary>1 when the game picks the rendering settings itself (in use)</summary>
    [FieldOffset(0x90)]
    [Source("config member 24, Auto-detectBestRenderingSettings in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int IsAutoDetectOn;

    /// <summary>Quality preset; 1 low, 2 medium, 3 high, 4 maximum, 5 custom (in use)</summary>
    [FieldOffset(0x94)]
    [Source("config member 28, QualitySetting in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int QualityPreset;

    /// <summary>Texture quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0x98)]
    [Source("config member 2C, TextureQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int TextureQuality;

    /// <summary>Antialiasing quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0x9C)]
    [Source("config member 30, Antialiasing in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int Antialiasing;

    /// <summary>Ambient occlusion quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xA0)]
    [Source("config member 34, SSAO in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int AmbientOcclusion;

    /// <summary>Depth of field quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xA4)]
    [Source("config member 38, DepthOfField in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int DepthOfField;

    /// <summary>Motion blur quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xA8)]
    [Source("config member 3C, MotionBlur in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int MotionBlur;

    /// <summary>Shadow quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xAC)]
    [Source("config member 40, ShadowQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int ShadowQuality;

    /// <summary>Lighting quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xB0)]
    [Source("config member 44, LightingQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int LightingQuality;

    /// <summary>Effects quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xB4)]
    [Source("config member 48, EffectsQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int EffectsQuality;

    /// <summary>Quality of bullet holes and other decals; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xB8)]
    [Source("config member 4C, DecalQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int DecalQuality;

    /// <summary>Reflection quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xBC)]
    [Source("config member 50, ReflectionQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int ReflectionQuality;

    /// <summary>Water surface quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xC0)]
    [Source("config member 54, WaterSurfaceQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int WaterSurfaceQuality;

    /// <summary>Shader quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xC4)]
    [Source("config member 58, ShadeQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int ShaderQuality;

    /// <summary>Volumetric effect quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xC8)]
    [Source("config member 5C, VolumetricEffectQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int VolumetricQuality;

    /// <summary>Ray tracing quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xCC)]
    [Source("config member 60, RaytracingQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int RayTracingQuality;

    /// <summary>Global illumination quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xD0)]
    [Source("config member 64, GIDataQuality in GraphicsConfig.xml (177A620); 17795F0 copies the block at D4 here")]
    public int GlobalIllumination;

    /// <summary>Width in pixels in windowed mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xD4)]
    [Source("config member 0, Resolution-WindowScreenWidth in GraphicsConfig.xml (177A620)")]
    public int WantedWindowedWidth;

    /// <summary>Height in pixels in windowed mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xD8)]
    [Source("config member 4, Resolution-WindowScreenHeight in GraphicsConfig.xml (177A620)")]
    public int WantedWindowedHeight;

    /// <summary>Width in pixels in fullscreen mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xDC)]
    [Source("config member 8, Resolution-FullScreenWidth in GraphicsConfig.xml (177A620)")]
    public int WantedFullscreenWidth;

    /// <summary>Height in pixels in fullscreen mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xE0)]
    [Source("config member C, Resolution-FullScreenHeight in GraphicsConfig.xml (177A620)")]
    public int WantedFullscreenHeight;

    /// <summary>Width in pixels in borderless mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xE4)]
    [Source("config member 10, Resolution-BorderlessScreenWidth in GraphicsConfig.xml (177A620)")]
    public int WantedBorderlessWidth;

    /// <summary>Height in pixels in borderless mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xE8)]
    [Source("config member 14, Resolution-BorderlessScreenHeight in GraphicsConfig.xml (177A620)")]
    public int WantedBorderlessHeight;

    /// <summary>Screen mode; 0 windowed, 1 fullscreen, 2 borderless (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xEC)]
    [Source("config member 18, ScreenMode in GraphicsConfig.xml (177A620)")]
    public int WantedScreenMode;

    /// <summary>Frame rate limit; 0 is 30, 1 is 60, 2 is 90, 3 is 120 frames per second (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xF0)]
    [Source("config member 1C, FpsType in GraphicsConfig.xml (177A620)")]
    public int WantedFrameRateLimit;

    /// <summary>1 when the game waits for the screen refresh, 0 when not (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xF4)]
    [Source("config member 20, VSync in GraphicsConfig.xml (177A620)")]
    public int WantedVSync;

    /// <summary>1 when the game picks the rendering settings itself (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xF8)]
    [Source("config member 24, Auto-detectBestRenderingSettings in GraphicsConfig.xml (177A620)")]
    public int WantedIsAutoDetectOn;

    /// <summary>Quality preset; 1 low, 2 medium, 3 high, 4 maximum, 5 custom (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xFC)]
    [Source("config member 28, QualitySetting in GraphicsConfig.xml (177A620)")]
    public int WantedQualityPreset;

    /// <summary>Texture quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x100)]
    [Source("config member 2C, TextureQuality in GraphicsConfig.xml (177A620)")]
    public int WantedTextureQuality;

    /// <summary>Antialiasing quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x104)]
    [Source("config member 30, Antialiasing in GraphicsConfig.xml (177A620)")]
    public int WantedAntialiasing;

    /// <summary>Ambient occlusion quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x108)]
    [Source("config member 34, SSAO in GraphicsConfig.xml (177A620)")]
    public int WantedAmbientOcclusion;

    /// <summary>Depth of field quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x10C)]
    [Source("config member 38, DepthOfField in GraphicsConfig.xml (177A620)")]
    public int WantedDepthOfField;

    /// <summary>Motion blur quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x110)]
    [Source("config member 3C, MotionBlur in GraphicsConfig.xml (177A620)")]
    public int WantedMotionBlur;

    /// <summary>Shadow quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x114)]
    [Source("config member 40, ShadowQuality in GraphicsConfig.xml (177A620)")]
    public int WantedShadowQuality;

    /// <summary>Lighting quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x118)]
    [Source("config member 44, LightingQuality in GraphicsConfig.xml (177A620)")]
    public int WantedLightingQuality;

    /// <summary>Effects quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x11C)]
    [Source("config member 48, EffectsQuality in GraphicsConfig.xml (177A620)")]
    public int WantedEffectsQuality;

    /// <summary>Quality of bullet holes and other decals; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x120)]
    [Source("config member 4C, DecalQuality in GraphicsConfig.xml (177A620)")]
    public int WantedDecalQuality;

    /// <summary>Reflection quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x124)]
    [Source("config member 50, ReflectionQuality in GraphicsConfig.xml (177A620)")]
    public int WantedReflectionQuality;

    /// <summary>Water surface quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x128)]
    [Source("config member 54, WaterSurfaceQuality in GraphicsConfig.xml (177A620)")]
    public int WantedWaterSurfaceQuality;

    /// <summary>Shader quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x12C)]
    [Source("config member 58, ShadeQuality in GraphicsConfig.xml (177A620)")]
    public int WantedShaderQuality;

    /// <summary>Volumetric effect quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x130)]
    [Source("config member 5C, VolumetricEffectQuality in GraphicsConfig.xml (177A620)")]
    public int WantedVolumetricQuality;

    /// <summary>Ray tracing quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x134)]
    [Source("config member 60, RaytracingQuality in GraphicsConfig.xml (177A620)")]
    public int WantedRayTracingQuality;

    /// <summary>Global illumination quality; 0 off, 1 low, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x138)]
    [Source("config member 64, GIDataQuality in GraphicsConfig.xml (177A620)")]
    public int WantedGlobalIllumination;

    /// <summary>Function called with each file dropped on the window; null in the normal game</summary>
    [FieldOffset(0x140)]
    [Source("called for each file name of a WM_DROPFILES message")]
    public nint FileDropCallback;

    /// <summary>Not named yet. Seen: set to a new object of 30h bytes; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x148)]
    public FullscreenModeList* Unk_148;

    /// <summary>Resolutions offered in windowed mode</summary>
    [FieldOffset(0x150)]
    [Source("mode 0 picks this list (1778BA0)")]
    public WindowedModeList* WindowedModes;

    /// <summary>Resolutions offered in borderless mode</summary>
    [FieldOffset(0x158)]
    [Source("mode 2 picks this list (1778BA0)")]
    public BorderlessModeList* BorderlessModes;

    /// <summary>Not named yet. Seen: compared with argument rdx; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1A0)]
    public byte Unk_1A0;
}
