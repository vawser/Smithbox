using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWindowImp. Game window: its size, screen mode and graphics settings</summary>
[GameClass("CS::CSWindowImp", Vtable = 0x2CDCFA0, Size = 0x1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct CSWindowImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the window</summary>
    [FieldOffset(0x8)]
    [Source("handed to every window call; compared with the foreground window (27F59B0)")]
    public nint WindowHandle;

    /// <summary>Text of the title bar</summary>
    [FieldOffset(0x10)]
    [Source("window name argument when the window is made (FC32DE)")]
    public nint WindowTitle;

    /// <summary>Name the window class is registered under</summary>
    [FieldOffset(0x18)]
    [Source("class name when the class is registered and the window is made (FC3158, FC32E2)")]
    public nint WindowClassName;

    /// <summary>Left edge of the window on the desktop</summary>
    [FieldOffset(0x20)]
    [Source("read from the user config, address handed to FA4C30 (FC2320)")]
    public int WindowX;

    /// <summary>Top edge of the window on the desktop</summary>
    [FieldOffset(0x24)]
    [Source("read from the user config, address handed to FA4C30 (FC2320)")]
    public int WindowY;

    /// <summary>Width in pixels of the current screen mode</summary>
    [FieldOffset(0x28)]
    [Source("set from the wanted size of the chosen screen mode (FC25A3)")]
    public int Width;

    /// <summary>Height in pixels of the current screen mode</summary>
    [FieldOffset(0x2C)]
    [Source("set from the wanted size of the chosen screen mode (FC25AA)")]
    public int Height;

    /// <summary>Windows module the window belongs to</summary>
    [FieldOffset(0x30)]
    [Source("passed as the module when the window class, icon and cursor are made (FC2320)")]
    public nint ModuleHandle;

    [FieldOffset(0x38)]
    public CSScreenModeCtrl* ScreenModeCtrl;

    /// <summary>Mouse cursor of the window</summary>
    [FieldOffset(0x40)]
    [Source("handed to the set cursor call on the mouse move message (FC4E15)")]
    public nint Cursor;

    /// <summary>True while the user drags or resizes the window</summary>
    [FieldOffset(0x48)]
    [Source("set by message 231, cleared by message 232, which also asks for the new size (FC4DEA, FC4DFB)")]
    public bool IsMovingOrSizing;

    /// <summary>True when Alt+Enter was pressed</summary>
    [FieldOffset(0x49)]
    [Source("set by Alt+Enter (FC4B35), handled and cleared by the update (FC42A9)")]
    public bool IsScreenModeToggleAsked;

    /// <summary>Width of the largest offered resolution when the window last got the focus</summary>
    [FieldOffset(0x4C)]
    [Source("compared with the size of the last list entry when the focus comes back, then stored (FC44C4)")]
    public int LastModeWidth;

    /// <summary>Height of the largest offered resolution when the window last got the focus</summary>
    [FieldOffset(0x50)]
    [Source("compared with the size of the last list entry when the focus comes back, then stored (FC44CB)")]
    public int LastModeHeight;

    /// <summary>Width in pixels the game draws at</summary>
    [FieldOffset(0x54)]
    [Source("FC6000 sets it with the size it gives the graphics; FC5C90 compares the window with it")]
    public int DrawWidth;

    /// <summary>Height in pixels the game draws at</summary>
    [FieldOffset(0x58)]
    [Source("FC6000 sets it with the size it gives the graphics; FC5C90 compares the window with it")]
    public int DrawHeight;

    /// <summary>True while a timer keeps the game running during a window drag</summary>
    [FieldOffset(0x5C)]
    [Source("set with SetTimer (FC2200), cleared with KillTimer (FC3540)")]
    public bool IsUpdateTimerRunning;

    /// <summary>True if the window had the focus in the last window update</summary>
    [FieldOffset(0x5D)]
    [Source("compared with the focus of this frame, then set to it (FC4487, FC44E8)")]
    public bool HadFocusOnUpdate;

    /// <summary>True in the frame the window gets the focus back</summary>
    [FieldOffset(0x5F)]
    [Source("inferred: no code that sets it was found; used as in ER, where the window sets the same member: FC3C60 returns it to PadManipulator 3B6FC0, which then drops the held actions")]
    public bool HasJustGainedFocus;

    /// <summary>True when the drawing size must follow the new window size</summary>
    [FieldOffset(0x60)]
    [Source("set by the size message and the end of a drag (FC4CD7, FC4DFF), handled by FC6000")]
    public bool IsResizeAsked;

    /// <summary>Not named yet. Seen: compared with 0; set to argument rdx.</summary>
    [FieldOffset(0x61)]
    public byte Unk_61;

    /// <summary>Monitor the game is shown on, as an index</summary>
    [FieldOffset(0x64)]
    [Source("handed to the mode list constructor FCA070; saved as OutputMonitor in GraphicsConfig.xml (FC3A10, FC74C0)")]
    public int MonitorIndex;

    /// <summary>Frames in a row in which the window has its final size and mode; stops at 2, which counts as settled</summary>
    [FieldOffset(0x68)]
    [Source("raised while FC5C90 finds that the screen mode, the monitor and the drawing size are all as asked for, held at 2, 0 as soon as one isn't (FC46F6); FC3CD0 tests it for more than 1")]
    public short SizeMatchFrames;

    /// <summary>Width in pixels in windowed mode (in use)</summary>
    [FieldOffset(0x6C)]
    [Source("config member 0, copied from the wanted value (FC6620); Resolution-WindowScreenWidth in GraphicsConfig.xml (FC74C0)")]
    public int WindowedWidth;

    /// <summary>Height in pixels in windowed mode (in use)</summary>
    [FieldOffset(0x70)]
    [Source("config member 4, copied from the wanted value (FC6620); Resolution-WindowScreenHeight in GraphicsConfig.xml (FC74C0)")]
    public int WindowedHeight;

    /// <summary>Width in pixels in fullscreen mode (in use)</summary>
    [FieldOffset(0x74)]
    [Source("config member 8, copied from the wanted value (FC6620); Resolution-FullScreenWidth in GraphicsConfig.xml (FC74C0)")]
    public int FullscreenWidth;

    /// <summary>Height in pixels in fullscreen mode (in use)</summary>
    [FieldOffset(0x78)]
    [Source("config member C, copied from the wanted value (FC6620); Resolution-FullScreenHeight in GraphicsConfig.xml (FC74C0)")]
    public int FullscreenHeight;

    /// <summary>Width in pixels in borderless mode (in use)</summary>
    [FieldOffset(0x7C)]
    [Source("config member 10, copied from the wanted value (FC6620); Resolution-BorderlessScreenWidth in GraphicsConfig.xml (FC74C0)")]
    public int BorderlessWidth;

    /// <summary>Height in pixels in borderless mode (in use)</summary>
    [FieldOffset(0x80)]
    [Source("config member 14, copied from the wanted value (FC6620); Resolution-BorderlessScreenHeight in GraphicsConfig.xml (FC74C0)")]
    public int BorderlessHeight;

    /// <summary>Screen mode; 0 windowed, 1 fullscreen, 2 borderless (in use)</summary>
    [FieldOffset(0x84)]
    [Source("config member 18, copied from the wanted value (FC6620); ScreenMode in GraphicsConfig.xml (FC74C0)")]
    public int ScreenMode;

    /// <summary>Monitor the game is shown on, as an index (in use)</summary>
    [FieldOffset(0x88)]
    [Source("config member 1C, copied from the wanted value (FC6620); OutputMonitor in GraphicsConfig.xml (FC74C0)")]
    public int OutputMonitor;

    /// <summary>Not 0 when the mouse cursor is kept inside the window (in use)</summary>
    [FieldOffset(0x8C)]
    [Source("config member 20, copied from the wanted value (FC6620); ClipCursor in GraphicsConfig.xml (FC74C0)")]
    public int IsCursorClipped;

    /// <summary>Whether the game picks the rendering settings itself (in use)</summary>
    [FieldOffset(0x90)]
    [Source("config member 24, copied from the wanted value (FC6620); Auto-detectBestRenderingSettings in GraphicsConfig.xml (FC74C0)")]
    public int IsAutoDetectOn;

    /// <summary>Quality preset; 1 low, 2 medium, 3 high, 4 maximum, 5 custom (in use)</summary>
    [FieldOffset(0x94)]
    [Source("config member 28, copied from the wanted value (FC6620); QualitySetting in GraphicsConfig.xml (FC74C0)")]
    public int QualityPreset;

    /// <summary>Texture quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0x98)]
    [Source("config member 2C, copied from the wanted value (FC6620); TextureQuality in GraphicsConfig.xml (FC74C0)")]
    public int TextureQuality;

    /// <summary>Antialiasing quality; 0 off, up to 4 maximum (in use)</summary>
    [FieldOffset(0x9C)]
    [Source("config member 30, copied from the wanted value (FC6620); Antialiasing in GraphicsConfig.xml (FC74C0)")]
    public int Antialiasing;

    /// <summary>Ambient occlusion quality; 0 off, up to 4 maximum (in use)</summary>
    [FieldOffset(0xA0)]
    [Source("config member 34, copied from the wanted value (FC6620); SSAO in GraphicsConfig.xml (FC74C0)")]
    public int AmbientOcclusion;

    /// <summary>Depth of field quality; 0 off, up to 4 maximum (in use)</summary>
    [FieldOffset(0xA4)]
    [Source("config member 38, copied from the wanted value (FC6620); DepthOfField in GraphicsConfig.xml (FC74C0)")]
    public int DepthOfField;

    /// <summary>Motion blur quality; 0 off, up to 4 maximum (in use)</summary>
    [FieldOffset(0xA8)]
    [Source("config member 3C, copied from the wanted value (FC6620); MotionBlur in GraphicsConfig.xml (FC74C0)")]
    public int MotionBlur;

    /// <summary>Shadow quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xAC)]
    [Source("config member 40, copied from the wanted value (FC6620); ShadowQuality in GraphicsConfig.xml (FC74C0)")]
    public int ShadowQuality;

    /// <summary>Lighting quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xB0)]
    [Source("config member 44, copied from the wanted value (FC6620); LightingQuality in GraphicsConfig.xml (FC74C0)")]
    public int LightingQuality;

    /// <summary>Effects quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xB4)]
    [Source("config member 48, copied from the wanted value (FC6620); EffectsQuality in GraphicsConfig.xml (FC74C0)")]
    public int EffectsQuality;

    /// <summary>Reflection quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xB8)]
    [Source("config member 4C, copied from the wanted value (FC6620); ReflectionQuality in GraphicsConfig.xml (FC74C0)")]
    public int ReflectionQuality;

    /// <summary>Water surface quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xBC)]
    [Source("config member 50, copied from the wanted value (FC6620); WaterSurfaceQuality in GraphicsConfig.xml (FC74C0)")]
    public int WaterSurfaceQuality;

    /// <summary>Shader quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xC0)]
    [Source("config member 54, copied from the wanted value (FC6620); ShadeQuality in GraphicsConfig.xml (FC74C0)")]
    public int ShaderQuality;

    /// <summary>Volumetric effect quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xC4)]
    [Source("config member 58, copied from the wanted value (FC6620); VolumetricEffectQuality in GraphicsConfig.xml (FC74C0)")]
    public int VolumetricQuality;

    /// <summary>Ray tracing quality; 0 off, up to 4 maximum (in use)</summary>
    [FieldOffset(0xC8)]
    [Source("config member 5C, copied from the wanted value (FC6620); read from RaytracingQuality in GraphicsConfig.xml (FC8250), which isn't written back")]
    public int RayTracingQuality;

    /// <summary>Global illumination quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xCC)]
    [Source("config member 60, copied from the wanted value (FC6620); GIDataQuality in GraphicsConfig.xml (FC74C0)")]
    public int GlobalIllumination;

    /// <summary>Grass quality; 1 low to 4 maximum (in use)</summary>
    [FieldOffset(0xD0)]
    [Source("config member 64, copied from the wanted value (FC6620); GrassQuality in GraphicsConfig.xml (FC74C0)")]
    public int GrassQuality;

    /// <summary>Width in pixels in windowed mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xD4)]
    [Source("config member 0; Resolution-WindowScreenWidth in GraphicsConfig.xml (FC74C0)")]
    public int WantedWindowedWidth;

    /// <summary>Height in pixels in windowed mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xD8)]
    [Source("config member 4; Resolution-WindowScreenHeight in GraphicsConfig.xml (FC74C0)")]
    public int WantedWindowedHeight;

    /// <summary>Width in pixels in fullscreen mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xDC)]
    [Source("config member 8; Resolution-FullScreenWidth in GraphicsConfig.xml (FC74C0)")]
    public int WantedFullscreenWidth;

    /// <summary>Height in pixels in fullscreen mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xE0)]
    [Source("config member C; Resolution-FullScreenHeight in GraphicsConfig.xml (FC74C0)")]
    public int WantedFullscreenHeight;

    /// <summary>Width in pixels in borderless mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xE4)]
    [Source("config member 10; Resolution-BorderlessScreenWidth in GraphicsConfig.xml (FC74C0)")]
    public int WantedBorderlessWidth;

    /// <summary>Height in pixels in borderless mode (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xE8)]
    [Source("config member 14; Resolution-BorderlessScreenHeight in GraphicsConfig.xml (FC74C0)")]
    public int WantedBorderlessHeight;

    /// <summary>Screen mode; 0 windowed, 1 fullscreen, 2 borderless (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xEC)]
    [Source("config member 18; ScreenMode in GraphicsConfig.xml (FC74C0)")]
    public int WantedScreenMode;

    /// <summary>Monitor the game is shown on, as an index (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xF0)]
    [Source("config member 1C; OutputMonitor in GraphicsConfig.xml (FC74C0)")]
    public int WantedOutputMonitor;

    /// <summary>Not 0 when the mouse cursor is kept inside the window (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xF4)]
    [Source("config member 20; ClipCursor in GraphicsConfig.xml (FC74C0)")]
    public int WantedIsCursorClipped;

    /// <summary>Whether the game picks the rendering settings itself (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xF8)]
    [Source("config member 24; Auto-detectBestRenderingSettings in GraphicsConfig.xml (FC74C0)")]
    public int WantedIsAutoDetectOn;

    /// <summary>Quality preset; 1 low, 2 medium, 3 high, 4 maximum, 5 custom (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0xFC)]
    [Source("config member 28; QualitySetting in GraphicsConfig.xml (FC74C0)")]
    public int WantedQualityPreset;

    /// <summary>Texture quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x100)]
    [Source("config member 2C; TextureQuality in GraphicsConfig.xml (FC74C0)")]
    public int WantedTextureQuality;

    /// <summary>Antialiasing quality; 0 off, up to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x104)]
    [Source("config member 30; Antialiasing in GraphicsConfig.xml (FC74C0)")]
    public int WantedAntialiasing;

    /// <summary>Ambient occlusion quality; 0 off, up to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x108)]
    [Source("config member 34; SSAO in GraphicsConfig.xml (FC74C0)")]
    public int WantedAmbientOcclusion;

    /// <summary>Depth of field quality; 0 off, up to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x10C)]
    [Source("config member 38; DepthOfField in GraphicsConfig.xml (FC74C0)")]
    public int WantedDepthOfField;

    /// <summary>Motion blur quality; 0 off, up to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x110)]
    [Source("config member 3C; MotionBlur in GraphicsConfig.xml (FC74C0)")]
    public int WantedMotionBlur;

    /// <summary>Shadow quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x114)]
    [Source("config member 40; ShadowQuality in GraphicsConfig.xml (FC74C0)")]
    public int WantedShadowQuality;

    /// <summary>Lighting quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x118)]
    [Source("config member 44; LightingQuality in GraphicsConfig.xml (FC74C0)")]
    public int WantedLightingQuality;

    /// <summary>Effects quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x11C)]
    [Source("config member 48; EffectsQuality in GraphicsConfig.xml (FC74C0)")]
    public int WantedEffectsQuality;

    /// <summary>Reflection quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x120)]
    [Source("config member 4C; ReflectionQuality in GraphicsConfig.xml (FC74C0)")]
    public int WantedReflectionQuality;

    /// <summary>Water surface quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x124)]
    [Source("config member 50; WaterSurfaceQuality in GraphicsConfig.xml (FC74C0)")]
    public int WantedWaterSurfaceQuality;

    /// <summary>Shader quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x128)]
    [Source("config member 54; ShadeQuality in GraphicsConfig.xml (FC74C0)")]
    public int WantedShaderQuality;

    /// <summary>Volumetric effect quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x12C)]
    [Source("config member 58; VolumetricEffectQuality in GraphicsConfig.xml (FC74C0)")]
    public int WantedVolumetricQuality;

    /// <summary>Ray tracing quality; 0 off, up to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x130)]
    [Source("config member 5C; read from RaytracingQuality in GraphicsConfig.xml (FC8250), which isn't written back")]
    public int WantedRayTracingQuality;

    /// <summary>Global illumination quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x134)]
    [Source("config member 60; GIDataQuality in GraphicsConfig.xml (FC74C0)")]
    public int WantedGlobalIllumination;

    /// <summary>Grass quality; 1 low to 4 maximum (as chosen in the options; copied to the value in use at the next window update)</summary>
    [FieldOffset(0x138)]
    [Source("config member 64; GrassQuality in GraphicsConfig.xml (FC74C0)")]
    public int WantedGrassQuality;

    /// <summary>Resolutions offered in windowed mode</summary>
    [FieldOffset(0x140)]
    [Source("made with mode 0, its last entry gives the windowed size (FC4039, FC405D)")]
    public WindowedModeList* WindowedModes;

    /// <summary>Resolutions and refresh rates offered in fullscreen mode</summary>
    [FieldOffset(0x148)]
    [Source("made with mode 1, its last entry gives the fullscreen size (FC3F34, FC3F68)")]
    public FullscreenModeList* FullscreenModes;

    /// <summary>Resolutions offered in borderless mode</summary>
    [FieldOffset(0x150)]
    [Source("made with mode 2, its last entry gives the borderless size (FC3E41, FC3E65)")]
    public BorderlessModeList* BorderlessModes;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>True after the game minimized its fullscreen window because it can't stay in front</summary>
    [FieldOffset(0x199)]
    [Source("set when the update minimizes the window itself in exclusive fullscreen (FC4466)")]
    public bool IsMinimizedByGame;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x19A)]
    public byte Unk_19A;
}
