using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSWindowImp. Game window: its size, screen mode and graphics settings</summary>
[GameClass("NS_SPRJ::CSWindowImp", Vtable = 0x2BD0C30, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSWindowImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the window</summary>
    [FieldOffset(0x8)]
    [Source("handed to every window call; compared with the foreground window (26088E0)")]
    public nint WindowHandle;

    /// <summary>Text of the title bar</summary>
    [FieldOffset(0x10)]
    [Source("window name argument when the window is made (11B3DA4)")]
    public nint WindowTitle;

    /// <summary>Name the window class is registered under</summary>
    [FieldOffset(0x18)]
    [Source("class name when the class is registered and the window is made (11B3C1C, 11B3DA8)")]
    public nint WindowClassName;

    /// <summary>Left edge the window is made at; not updated when the window moves</summary>
    [FieldOffset(0x20)]
    [Source("11B3670 makes the window at it")]
    public int WindowX;

    /// <summary>Top edge the window is made at; not updated when the window moves</summary>
    [FieldOffset(0x24)]
    [Source("11B3670 makes the window at it")]
    public int WindowY;

    /// <summary>Width in pixels the window was made with</summary>
    [FieldOffset(0x28)]
    [Source("11B3670 takes it from the windowed or the fullscreen size and makes the window with it")]
    public int Width;

    /// <summary>Height in pixels the window was made with</summary>
    [FieldOffset(0x2C)]
    [Source("11B3670 takes it from the windowed or the fullscreen size and makes the window with it")]
    public int Height;

    /// <summary>Windows module the window belongs to</summary>
    [FieldOffset(0x30)]
    [Source("passed as the module when the window class, icon and cursor are made (11B3670)")]
    public nint ModuleHandle;

    /// <summary>Switches between windowed, fullscreen and borderless mode</summary>
    [FieldOffset(0x38)]
    [Source("made in the constructor 11B30E0 (11AF0C0), updated in 11B4F30")]
    public CSScreenModeCtrl* ScreenModeControl;

    /// <summary>Number of the monitor used for fullscreen</summary>
    [FieldOffset(0x40)]
    [Source("property \"SPRJ.WIN64.FullScreenMonitorIndex\", held to the number of monitors (11B3670)")]
    public int MonitorIndex;

    /// <summary>True to go to borderless instead of exclusive fullscreen</summary>
    [FieldOffset(0x44)]
    [Source("property SPRJ.WIN64.isFakeFullScreen; 11B56E0 goes to mode 2 when set, else to mode 1")]
    public bool IsBorderlessPreferred;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0x45)]
    public byte Unk_45;

    /// <summary>True when Alt+Enter was pressed</summary>
    [FieldOffset(0x48)]
    [Source("set by 11B5B40; 11B4F30 then changes the screen mode and clears it")]
    public bool IsScreenModeToggleAsked;

    /// <summary>Width in pixels of the desktop when it was last checked</summary>
    [FieldOffset(0x58)]
    [Source("11B4F30 stores the largest resolution of the monitor and reacts when it changes")]
    public int DesktopWidth;

    /// <summary>Height in pixels of the desktop when it was last checked</summary>
    [FieldOffset(0x5C)]
    [Source("11B4F30 stores the largest resolution of the monitor and reacts when it changes")]
    public int DesktopHeight;

    /// <summary>Width in pixels the game draws at</summary>
    [FieldOffset(0x60)]
    [Source("set in 11B3670; 11B4F30 compares it with the size of the picture")]
    public int DrawWidth;

    /// <summary>Height in pixels the game draws at</summary>
    [FieldOffset(0x64)]
    [Source("set in 11B3670; 11B4F30 compares it with the size of the picture")]
    public int DrawHeight;

    /// <summary>True while a timer keeps the game running during a window drag</summary>
    [FieldOffset(0x68)]
    [Source("set with SetTimer (11B3490), cleared with KillTimer (11B3EE0)")]
    public bool IsUpdateTimerRunning;

    /// <summary>True if the window had the focus when the desktop size was last checked</summary>
    [FieldOffset(0x69)]
    [Source("compared with the focus of this frame in the update")]
    public bool HadFocusOnUpdate;

    /// <summary>Not named yet. Seen: set to the result of 12E8F0; compared with the result of 12E8F0.</summary>
    [FieldOffset(0x6A)]
    public byte Unk_6A;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x6B)]
    public byte Unk_6B;

    /// <summary>Not named yet. Seen: set to the result of 979720; compared with 0.</summary>
    [FieldOffset(0x6C)]
    public byte Unk_6C;

    /// <summary>Frames in a row in which the window has its final size and mode; stops at 2, which counts as settled</summary>
    [FieldOffset(0x6E)]
    [Source("11B4F30 adds 1 while the size of the picture is DrawWidth and DrawHeight, up to 2; set to 0 when it changes")]
    public short SizeMatchFrames;

    /// <summary>Width in pixels in windowed mode, as in use</summary>
    [FieldOffset(0x70)]
    [Source("11B8EB0 reads Resolution-WindowScreenWidth of GraphicsConfig.xml")]
    public int WindowedWidth;

    /// <summary>Height in pixels in windowed mode, as in use</summary>
    [FieldOffset(0x74)]
    [Source("11B8EB0 reads Resolution-WindowScreenHeight of GraphicsConfig.xml")]
    public int WindowedHeight;

    /// <summary>Width in pixels in fullscreen mode, as in use</summary>
    [FieldOffset(0x78)]
    [Source("11B8EB0 reads Resolution-FullScreenWidth of GraphicsConfig.xml")]
    public int FullscreenWidth;

    /// <summary>Height in pixels in fullscreen mode, as in use</summary>
    [FieldOffset(0x7C)]
    [Source("11B8EB0 reads Resolution-FullScreenHeight of GraphicsConfig.xml")]
    public int FullscreenHeight;

    /// <summary>Screen mode in use: 0 windowed, 1 fullscreen</summary>
    [FieldOffset(0x80)]
    [Source("11B8EB0 reads ScreenMode of GraphicsConfig.xml with the table 2BD0EF0")]
    public int ScreenMode;

    /// <summary>1 when the game picks the rendering settings itself, as in use</summary>
    [FieldOffset(0x84)]
    [Source("11B8EB0 reads Auto-detectBestRenderingSettings of GraphicsConfig.xml")]
    public int IsAutoDetectOn;

    /// <summary>Overall quality setting: 1 low, 2 medium, 3 high, 4 maximum, 5 custom</summary>
    [FieldOffset(0x88)]
    [Source("11B8EB0 reads QualitySetting of GraphicsConfig.xml with the table 2BD0E70")]
    public int QualityPreset;

    /// <summary>Texture quality in use; 1 low to 4 maximum</summary>
    [FieldOffset(0x8C)]
    [Source("11B8EB0 reads TextureQuality of GraphicsConfig.xml with the table 2BD0E70")]
    public int TextureQuality;

    /// <summary>Anti-aliasing in use; 0 off, 1 on</summary>
    [FieldOffset(0x90)]
    [Source("11B8EB0 reads Antialiasing of GraphicsConfig.xml with the table 2BD0ED0")]
    public int AntiAliasing;

    /// <summary>Ambient occlusion quality in use; 0 off, 1 low to 4 maximum</summary>
    [FieldOffset(0x94)]
    [Source("11B8EB0 reads SSAO of GraphicsConfig.xml with the table 2BD0E70")]
    public int AmbientOcclusionQuality;

    /// <summary>Depth of field quality in use; 0 off, 1 low to 4 maximum</summary>
    [FieldOffset(0x98)]
    [Source("11B8EB0 reads DepthOfField of GraphicsConfig.xml with the table 2BD0E70")]
    public int DepthOfFieldQuality;

    /// <summary>Motion blur quality in use; 0 off, 1 low to 4 maximum</summary>
    [FieldOffset(0x9C)]
    [Source("11B8EB0 reads MotionBlur of GraphicsConfig.xml with the table 2BD0E70")]
    public int MotionBlurQuality;

    /// <summary>Shadow quality in use; 1 low to 4 maximum</summary>
    [FieldOffset(0xA0)]
    [Source("11B8EB0 reads ShadowQuality of GraphicsConfig.xml with the table 2BD0E70")]
    public int ShadowQuality;

    /// <summary>Lighting quality in use; 1 low to 4 maximum</summary>
    [FieldOffset(0xA4)]
    [Source("11B8EB0 reads LightingQuality of GraphicsConfig.xml with the table 2BD0E70")]
    public int LightingQuality;

    /// <summary>Effects quality in use; 1 low to 4 maximum</summary>
    [FieldOffset(0xA8)]
    [Source("11B8EB0 reads EffectsQuality of GraphicsConfig.xml with the table 2BD0E70")]
    public int EffectsQuality;

    /// <summary>Reflection quality in use; 1 low to 4 maximum</summary>
    [FieldOffset(0xAC)]
    [Source("11B8EB0 reads ReflectionQuality of GraphicsConfig.xml with the table 2BD0E70")]
    public int ReflectionQuality;

    /// <summary>Water surface quality in use; 1 low to 4 maximum</summary>
    [FieldOffset(0xB0)]
    [Source("11B8EB0 reads WaterSurfaceQuality of GraphicsConfig.xml with the table 2BD0E70")]
    public int WaterSurfaceQuality;

    /// <summary>Shader quality in use; 1 low to 4 maximum</summary>
    [FieldOffset(0xB4)]
    [Source("11B8EB0 reads ShadeQuality of GraphicsConfig.xml with the table 2BD0E70")]
    public int ShaderQuality;

    /// <summary>Volumetric effect quality in use; 1 low to 4 maximum</summary>
    [FieldOffset(0xB8)]
    [Source("11B8EB0 reads VolumetricEffectQuality of GraphicsConfig.xml with the table 2BD0E70")]
    public int VolumetricQuality;

    /// <summary>Level of detail quality in use; 1 low to 4 maximum</summary>
    [FieldOffset(0xBC)]
    [Source("11B8EB0 reads LodQuality of GraphicsConfig.xml with the table 2BD0E70")]
    public int LodQuality;

    /// <summary>Width in pixels in windowed mode, as chosen; the settings in use follow in the next window update</summary>
    [FieldOffset(0xC0)]
    [Source("11B4F30 compares this block of settings with the one at 70 (11B7B80) and copies it there (11B6DC0)")]
    public int WantedWindowedWidth;

    /// <summary>Height in pixels in windowed mode, as chosen</summary>
    [FieldOffset(0xC4)]
    [Source("same block, compared in 11B7B80")]
    public int WantedWindowedHeight;

    /// <summary>Width in pixels in fullscreen mode, as chosen</summary>
    [FieldOffset(0xC8)]
    [Source("same block, compared in 11B7B80; set by 11B4AA0")]
    public int WantedFullscreenWidth;

    /// <summary>Height in pixels in fullscreen mode, as chosen</summary>
    [FieldOffset(0xCC)]
    [Source("same block, compared in 11B7B80; set by 11B4AA0")]
    public int WantedFullscreenHeight;

    /// <summary>Screen mode as chosen: 0 windowed, 1 fullscreen</summary>
    [FieldOffset(0xD0)]
    [Source("same block, compared in 11B7B80; set by 11B4C40")]
    public int WantedScreenMode;

    /// <summary>1 when the game shall pick the rendering settings itself</summary>
    [FieldOffset(0xD4)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int IsAutoDetectWanted;

    /// <summary>Overall quality setting as chosen</summary>
    [FieldOffset(0xD8)]
    [Source("same block; set by 7BD400")]
    public int WantedQualityPreset;

    /// <summary>Texture quality as chosen</summary>
    [FieldOffset(0xDC)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedTextureQuality;

    /// <summary>Anti-aliasing as chosen</summary>
    [FieldOffset(0xE0)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedAntiAliasing;

    /// <summary>Ambient occlusion quality as chosen</summary>
    [FieldOffset(0xE4)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedAmbientOcclusionQuality;

    /// <summary>Depth of field quality as chosen</summary>
    [FieldOffset(0xE8)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedDepthOfFieldQuality;

    /// <summary>Motion blur quality as chosen</summary>
    [FieldOffset(0xEC)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedMotionBlurQuality;

    /// <summary>Shadow quality as chosen</summary>
    [FieldOffset(0xF0)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedShadowQuality;

    /// <summary>Lighting quality as chosen</summary>
    [FieldOffset(0xF4)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedLightingQuality;

    /// <summary>Effects quality as chosen</summary>
    [FieldOffset(0xF8)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedEffectsQuality;

    /// <summary>Reflection quality as chosen</summary>
    [FieldOffset(0xFC)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedReflectionQuality;

    /// <summary>Water surface quality as chosen</summary>
    [FieldOffset(0x100)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedWaterSurfaceQuality;

    /// <summary>Shader quality as chosen</summary>
    [FieldOffset(0x104)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedShaderQuality;

    /// <summary>Volumetric effect quality as chosen</summary>
    [FieldOffset(0x108)]
    [Source("same block, compared in 11B7B80; set by 7BD400")]
    public int WantedVolumetricQuality;

    /// <summary>Level of detail quality as chosen</summary>
    [FieldOffset(0x10C)]
    [Source("same block, compared in 11B7B80")]
    public int WantedLodQuality;

    /// <summary>Resolutions offered in fullscreen mode</summary>
    [FieldOffset(0x110)]
    [Source("11B5D00 builds it from the modes of the monitor (11B9CF0), freed in the destructor 11B31D0")]
    public FullscreenModeList* FullscreenModeList;

    /// <summary>Resolutions offered in windowed mode</summary>
    [FieldOffset(0x118)]
    [Source("11B5D00 builds it from the fixed table 3B1D730 (11B9CF0), freed in the destructor 11B31D0")]
    public WindowedModeList* WindowedModeList;
}
