using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScreenModeCtrl. Changes the window between window, full screen and borderless</summary>
[GameClass("CS::CSScreenModeCtrl", Vtable = 0x2C028B8, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSScreenModeCtrl
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSScreenModeCtrl Base;

    /// <summary>Mode in force: 0 window, 1 full screen, 2 borderless, -1 none yet</summary>
    [FieldOffset(0xA8)]
    [Source("takes RequestedMode after the window style is changed; starts at -1")]
    public int CurrentMode;

    /// <summary>Mode asked for: 0 window, 1 full screen, 2 borderless; -1 none</summary>
    [FieldOffset(0xAC)]
    [Source("written by the request; each step branches on it")]
    public int RequestedMode;

    /// <summary>Left edge of the window, in pixels</summary>
    [FieldOffset(0xB0)]
    [Source("written by the request, given to the window call in window mode")]
    public int WindowX;

    /// <summary>Top edge of the window, in pixels</summary>
    [FieldOffset(0xB4)]
    [Source("written by the request, given to the window call in window mode")]
    public int WindowY;

    /// <summary>True until the full screen state has been set for the request</summary>
    [FieldOffset(0xB8)]
    [Source("set by the request; the full screen step clears it")]
    public bool IsChangePending;

    /// <summary>True once drawing has begun and the mode may be changed</summary>
    [FieldOffset(0xB9)]
    [Source("set by the first step of drawing; every step waits for it")]
    public bool IsDrawStarted;

    /// <summary>Frames left before the screen mode is checked again</summary>
    [FieldOffset(0xBC)]
    [Source("set to 10 after a change, counted down before the next try")]
    public int WaitFrames;

    /// <summary>Width of the picture, in pixels</summary>
    [FieldOffset(0xC0)]
    [Source("multiplied by ResolutionScale and saved as the setting")]
    public uint Width;

    /// <summary>Height of the picture, in pixels</summary>
    [FieldOffset(0xC4)]
    [Source("multiplied by ResolutionScale and saved as the setting")]
    public uint Height;

    /// <summary>Refresh rate, upper number of the fraction</summary>
    [FieldOffset(0xC8)]
    [Source("starts at 60, or 120 in the 120 fps test; saved with the full screen size")]
    public uint RefreshRateNumerator;

    /// <summary>Refresh rate, lower number of the fraction</summary>
    [FieldOffset(0xCC)]
    [Source("starts at 1")]
    public uint RefreshRateDenominator;

    /// <summary>Number of the display</summary>
    [FieldOffset(0xD4)]
    [Source("in borderless mode the rectangle of this display is used")]
    public int DisplayIndex;

    /// <summary>Factor between the picture and the saved resolution</summary>
    [FieldOffset(0xE0)]
    [Source("starts at 1; Width and Height are multiplied by it before they are saved in borderless mode")]
    public float ResolutionScale;
}
