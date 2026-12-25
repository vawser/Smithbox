using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWindowImp. Game window: its size, screen mode and graphics settings</summary>
[GameClass("CS::CSWindowImp", Vtable = 0x2C03498, Size = 0x2728)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2728)]
public unsafe struct CSWindowImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the window</summary>
    [FieldOffset(0x8)]
    [Source("handed to every window call; compared with the foreground window (2671EB0)")]
    public nint WindowHandle;

    /// <summary>Text of the title bar</summary>
    [FieldOffset(0x10)]
    [Source("window name argument when the window is made (E9217A)")]
    public nint WindowTitle;

    /// <summary>Name the window class is registered under</summary>
    [FieldOffset(0x18)]
    [Source("class name when the class is registered and the window is made (E92040, E9217E)")]
    public nint WindowClassName;

    /// <summary>Left edge of the window on the desktop</summary>
    [FieldOffset(0x20)]
    [Source("position read from and saved to the user config (E77140)")]
    public int WindowX;

    /// <summary>Top edge of the window on the desktop</summary>
    [FieldOffset(0x24)]
    [Source("position read from and saved to the user config (E77140)")]
    public int WindowY;

    /// <summary>Width in pixels of the current screen mode</summary>
    [FieldOffset(0x28)]
    [Source("set from the size of the chosen screen mode (E94870)")]
    public int Width;

    /// <summary>Height in pixels of the current screen mode</summary>
    [FieldOffset(0x2C)]
    [Source("set from the size of the chosen screen mode (E94870)")]
    public int Height;

    /// <summary>Windows module the window belongs to</summary>
    [FieldOffset(0x30)]
    [Source("passed as the module when the window class, icon and cursor are made (E912D0)")]
    public nint ModuleHandle;

    [FieldOffset(0x38)]
    public CSScreenModeCtrl* ScreenModeCtrl;

    /// <summary>Mouse cursor of the window</summary>
    [FieldOffset(0x40)]
    [Source("loaded in E912D0; set again on the WM_SETCURSOR message")]
    public nint Cursor;

    /// <summary>True to go to borderless instead of exclusive fullscreen</summary>
    [FieldOffset(0x48)]
    [Source("Alt+Enter goes to mode 2 when set, else to mode 1 (E93D80)")]
    public bool IsBorderlessPreferred;

    /// <summary>True while the user drags or resizes the window</summary>
    [FieldOffset(0x49)]
    [Source("set by WM_ENTERSIZEMOVE, cleared by WM_EXITSIZEMOVE")]
    public bool IsMovingOrSizing;

    /// <summary>True when Alt+Enter was pressed</summary>
    [FieldOffset(0x4C)]
    [Source("set by Alt+Enter (E930A0), handled and cleared by the update")]
    public bool IsScreenModeToggleAsked;

    /// <summary>Not named yet. Seen: compared with the result of E8C9F0; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Width in pixels the game draws at</summary>
    [FieldOffset(0x58)]
    [Source("E95450 sets it with the size it gives the graphics; E952F0 compares the window with it")]
    public int DrawWidth;

    /// <summary>Height in pixels the game draws at</summary>
    [FieldOffset(0x5C)]
    [Source("E95450 sets it with the size it gives the graphics; E952F0 compares the window with it")]
    public int DrawHeight;

    /// <summary>True while a timer keeps the game running during a window drag</summary>
    [FieldOffset(0x60)]
    [Source("set with SetTimer (E91100), cleared with KillTimer (E922D0)")]
    public bool IsUpdateTimerRunning;

    /// <summary>True if the window had the focus when the desktop size was last checked</summary>
    [FieldOffset(0x61)]
    [Source("compared with the focus of this frame in the update")]
    public bool HadFocusOnUpdate;

    /// <summary>True when the window really is in exclusive fullscreen</summary>
    [FieldOffset(0x62)]
    [Source("result of the fullscreen query of the swap chain (E93D80)")]
    public bool IsExclusiveFullscreen;

    /// <summary>True if the window had the focus in the last frame</summary>
    [FieldOffset(0x63)]
    [Source("focus of the last frame, compared each frame (E93D80)")]
    public bool HadFocus;

    /// <summary>True in the frame the window gets the focus back</summary>
    [FieldOffset(0x64)]
    [Source("set when the focus is there now and was not before; read by the pad code")]
    public bool HasJustGainedFocus;

    /// <summary>True when the drawing size must follow the new window size</summary>
    [FieldOffset(0x65)]
    [Source("set by the size messages, handled by E95450")]
    public bool IsResizeAsked;

    /// <summary>Monitor the window is on, as an index</summary>
    [FieldOffset(0x66)]
    [Source("picks the monitor whose rectangle is used (E9AE20)")]
    public byte MonitorIndex;

    /// <summary>Frames in a row in which the window has its final size and mode; stops at 2, which counts as settled</summary>
    [FieldOffset(0x68)]
    [Source("E93D80 raises it while E952F0 finds that the window and drawing size are as asked for, holds it at 2, and sets 0 as soon as they are not")]
    public short SizeMatchFrames;

    /// <summary>Width in pixels in windowed mode (in use)</summary>
    [FieldOffset(0x6C)]
    [Source("config member 0, saved to GraphicsConfig.xml as Resolution-WindowScreenWidth")]
    public int WindowedWidth;

    /// <summary>Height in pixels in windowed mode (in use)</summary>
    [FieldOffset(0x70)]
    [Source("config member 4, saved to GraphicsConfig.xml as Resolution-WindowScreenHeight")]
    public int WindowedHeight;

    /// <summary>Width in pixels in fullscreen mode (in use)</summary>
    [FieldOffset(0x74)]
    [Source("config member 8, saved to GraphicsConfig.xml as Resolution-FullScreenWidth")]
    public int FullscreenWidth;

    /// <summary>Height in pixels in fullscreen mode (in use)</summary>
    [FieldOffset(0x78)]
    [Source("config member C, saved to GraphicsConfig.xml as Resolution-FullScreenHeight")]
    public int FullscreenHeight;

    /// <summary>Width in pixels in borderless mode (in use)</summary>
    [FieldOffset(0x7C)]
    [Source("config member 10, saved to GraphicsConfig.xml as Resolution-BorderlessScreenWidth")]
    public int BorderlessWidth;

    /// <summary>Height in pixels in borderless mode (in use)</summary>
    [FieldOffset(0x80)]
    [Source("config member 14, saved to GraphicsConfig.xml as Resolution-BorderlessScreenHeight")]
    public int BorderlessHeight;

    /// <summary>Screen mode; 0 windowed, 1 fullscreen, 2 borderless (in use)</summary>
    [FieldOffset(0x84)]
    [Source("config member 18, saved to GraphicsConfig.xml as ScreenMode")]
    public int ScreenMode;

    /// <summary>1 when the game picks the rendering settings itself; also turns on the graphics load balancer (in use)</summary>
    [FieldOffset(0x88)]
    [Source("config member 1C, saved to GraphicsConfig.xml as Auto-detectBestRenderingSettings")]
    public int IsAutoDetectOn;

    /// <summary>Frame rate limit; 0 is 30, 1 is 60, 2 is 85, 3 is 120 frames per second; not saved, 1 at every start (in use)</summary>
    [FieldOffset(0x8C)]
    [Source("config member 20; function E85F20 picks the frame time from it; E96BD0 doesn't write it to GraphicsConfig.xml")]
    public int FrameRateLimit;

    /// <summary>Quality preset; 1 low, 2 medium, 3 high, 4 maximum, 5 custom (in use)</summary>
    [FieldOffset(0x90)]
    [Source("config member 24, saved to GraphicsConfig.xml as QualitySetting")]
    public int QualityPreset;

    /// <summary>Texture quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0x94)]
    [Source("config member 28, saved to GraphicsConfig.xml as TextureQuality")]
    public int TextureQuality;

    /// <summary>Antialiasing quality; 0 off, 1 low, 3 high (in use)</summary>
    [FieldOffset(0x98)]
    [Source("config member 2C, saved to GraphicsConfig.xml as Antialiasing")]
    public int Antialiasing;

    /// <summary>Ambient occlusion quality; 0 off, 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0x9C)]
    [Source("config member 30, saved to GraphicsConfig.xml as SSAO")]
    public int AmbientOcclusion;

    /// <summary>Depth of field quality; 0 off, 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xA0)]
    [Source("config member 34, saved to GraphicsConfig.xml as DepthOfField")]
    public int DepthOfField;

    /// <summary>Motion blur quality; 0 off, 1 low, 2 medium, 3 high (in use)</summary>
    [FieldOffset(0xA4)]
    [Source("config member 38, saved to GraphicsConfig.xml as MotionBlur")]
    public int MotionBlur;

    /// <summary>Shadow quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xA8)]
    [Source("config member 3C, saved to GraphicsConfig.xml as ShadowQuality")]
    public int ShadowQuality;

    /// <summary>Lighting quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xAC)]
    [Source("config member 40, saved to GraphicsConfig.xml as LightingQuality")]
    public int LightingQuality;

    /// <summary>Effects quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xB0)]
    [Source("config member 44, saved to GraphicsConfig.xml as EffectsQuality")]
    public int EffectsQuality;

    /// <summary>Reflection quality; 1 low, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xB4)]
    [Source("config member 48, saved to GraphicsConfig.xml as ReflectionQuality")]
    public int ReflectionQuality;

    /// <summary>Water surface quality; 1 low, 3 high (in use)</summary>
    [FieldOffset(0xB8)]
    [Source("config member 4C, saved to GraphicsConfig.xml as WaterSurfaceQuality")]
    public int WaterSurfaceQuality;

    /// <summary>Shader quality; 1 low, 2 medium, 3 high (in use)</summary>
    [FieldOffset(0xBC)]
    [Source("config member 50, saved to GraphicsConfig.xml as ShadeQuality")]
    public int ShaderQuality;

    /// <summary>Volumetric effect quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xC0)]
    [Source("config member 54, saved to GraphicsConfig.xml as VolumetricEffectQuality")]
    public int VolumetricQuality;

    /// <summary>Ray tracing quality; 0 off, 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xC4)]
    [Source("config member 58, saved to GraphicsConfig.xml as RaytracingQuality")]
    public int RayTracingQuality;

    /// <summary>Global illumination quality; 1 low, 2 medium, 3 high (in use)</summary>
    [FieldOffset(0xC8)]
    [Source("config member 5C, saved to GraphicsConfig.xml as GIDataQuality")]
    public int GlobalIllumination;

    /// <summary>Grass quality; 2 medium, 3 high, 4 maximum (in use)</summary>
    [FieldOffset(0xCC)]
    [Source("config member 60, saved to GraphicsConfig.xml as GrassQuality")]
    public int GrassQuality;

    /// <summary>Width in pixels in windowed mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xD0)]
    [Source("config member 0, read from GraphicsConfig.xml as Resolution-WindowScreenWidth")]
    public int WantedWindowedWidth;

    /// <summary>Height in pixels in windowed mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xD4)]
    [Source("config member 4, read from GraphicsConfig.xml as Resolution-WindowScreenHeight")]
    public int WantedWindowedHeight;

    /// <summary>Width in pixels in fullscreen mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xD8)]
    [Source("config member 8, read from GraphicsConfig.xml as Resolution-FullScreenWidth")]
    public int WantedFullscreenWidth;

    /// <summary>Height in pixels in fullscreen mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xDC)]
    [Source("config member C, read from GraphicsConfig.xml as Resolution-FullScreenHeight")]
    public int WantedFullscreenHeight;

    /// <summary>Width in pixels in borderless mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xE0)]
    [Source("config member 10, read from GraphicsConfig.xml as Resolution-BorderlessScreenWidth")]
    public int WantedBorderlessWidth;

    /// <summary>Height in pixels in borderless mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xE4)]
    [Source("config member 14, read from GraphicsConfig.xml as Resolution-BorderlessScreenHeight")]
    public int WantedBorderlessHeight;

    /// <summary>Screen mode; 0 windowed, 1 fullscreen, 2 borderless (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xE8)]
    [Source("config member 18, read from GraphicsConfig.xml as ScreenMode")]
    public int WantedScreenMode;

    /// <summary>1 when the game picks the rendering settings itself; also turns on the graphics load balancer (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xEC)]
    [Source("config member 1C, read from GraphicsConfig.xml as Auto-detectBestRenderingSettings")]
    public int WantedIsAutoDetectOn;

    /// <summary>Frame rate limit; 0 is 30, 1 is 60, 2 is 85, 3 is 120 frames per second; not saved, 1 at every start (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xF0)]
    [Source("config member 20; 78C2F0 stores the choice of the options, E912D0 and 78BB70 lower it to what the monitor's refresh rate allows; not read from GraphicsConfig.xml")]
    public int WantedFrameRateLimit;

    /// <summary>Quality preset; 1 low, 2 medium, 3 high, 4 maximum, 5 custom (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xF4)]
    [Source("config member 24, read from GraphicsConfig.xml as QualitySetting")]
    public int WantedQualityPreset;

    /// <summary>Texture quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xF8)]
    [Source("config member 28, read from GraphicsConfig.xml as TextureQuality")]
    public int WantedTextureQuality;

    /// <summary>Antialiasing quality; 0 off, 1 low, 3 high (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xFC)]
    [Source("config member 2C, read from GraphicsConfig.xml as Antialiasing")]
    public int WantedAntialiasing;

    /// <summary>Ambient occlusion quality; 0 off, 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x100)]
    [Source("config member 30, read from GraphicsConfig.xml as SSAO")]
    public int WantedAmbientOcclusion;

    /// <summary>Depth of field quality; 0 off, 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x104)]
    [Source("config member 34, read from GraphicsConfig.xml as DepthOfField")]
    public int WantedDepthOfField;

    /// <summary>Motion blur quality; 0 off, 1 low, 2 medium, 3 high (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x108)]
    [Source("config member 38, read from GraphicsConfig.xml as MotionBlur")]
    public int WantedMotionBlur;

    /// <summary>Shadow quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x10C)]
    [Source("config member 3C, read from GraphicsConfig.xml as ShadowQuality")]
    public int WantedShadowQuality;

    /// <summary>Lighting quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x110)]
    [Source("config member 40, read from GraphicsConfig.xml as LightingQuality")]
    public int WantedLightingQuality;

    /// <summary>Effects quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x114)]
    [Source("config member 44, read from GraphicsConfig.xml as EffectsQuality")]
    public int WantedEffectsQuality;

    /// <summary>Reflection quality; 1 low, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x118)]
    [Source("config member 48, read from GraphicsConfig.xml as ReflectionQuality")]
    public int WantedReflectionQuality;

    /// <summary>Water surface quality; 1 low, 3 high (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x11C)]
    [Source("config member 4C, read from GraphicsConfig.xml as WaterSurfaceQuality")]
    public int WantedWaterSurfaceQuality;

    /// <summary>Shader quality; 1 low, 2 medium, 3 high (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x120)]
    [Source("config member 50, read from GraphicsConfig.xml as ShadeQuality")]
    public int WantedShaderQuality;

    /// <summary>Volumetric effect quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x124)]
    [Source("config member 54, read from GraphicsConfig.xml as VolumetricEffectQuality")]
    public int WantedVolumetricQuality;

    /// <summary>Ray tracing quality; 0 off, 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x128)]
    [Source("config member 58, read from GraphicsConfig.xml as RaytracingQuality")]
    public int WantedRayTracingQuality;

    /// <summary>Global illumination quality; 1 low, 2 medium, 3 high (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x12C)]
    [Source("config member 5C, read from GraphicsConfig.xml as GIDataQuality")]
    public int WantedGlobalIllumination;

    /// <summary>Grass quality; 2 medium, 3 high, 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x130)]
    [Source("config member 60, read from GraphicsConfig.xml as GrassQuality")]
    public int WantedGrassQuality;

    /// <summary>Function called with each file dropped on the window; null in the normal game</summary>
    [FieldOffset(0x138)]
    [Source("called for each file name of a WM_DROPFILES message")]
    public nint FileDropCallback;

    /// <summary>Resolutions offered in windowed mode</summary>
    [FieldOffset(0x140)]
    [Source("mode 0 picks this list (E95000)")]
    public WindowedModeList* WindowedModes;

    /// <summary>Resolutions and refresh rates offered in fullscreen mode</summary>
    [FieldOffset(0x148)]
    [Source("mode 1 picks this list (E95000)")]
    public FullscreenModeList* FullscreenModes;

    /// <summary>Resolutions offered in borderless mode</summary>
    [FieldOffset(0x150)]
    [Source("mode 2 picks this list (E95000)")]
    public BorderlessModeList* BorderlessModes;

    /// <summary>Not named yet. Seen: compared with argument rdx; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x2718)]
    public ulong Unk_2718;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x2720)]
    public byte Unk_2720;
}
