using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSScreenModeCtrl. Changes the window between window, full screen and borderless</summary>
[GameClass("CS::CSScreenModeCtrl", Vtable = 0x3B79628, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSScreenModeCtrl
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSScreenModeCtrl Base;

    /// <summary>Mode in force: 0 window, 1 full screen, 2 borderless, -1 none yet</summary>
    [FieldOffset(0xA8)]
    [Source("takes RequestedMode after the window style is changed; starts at -1; seen in 176A4D0 and 176B160")]
    public int CurrentMode;

    /// <summary>Mode asked for: 0 window, 1 full screen, 2 borderless; -1 none</summary>
    [FieldOffset(0xAC)]
    [Source("written by the request; each step branches on it; seen in 176B150 and 176B4D0")]
    public int RequestedMode;

    /// <summary>Left edge of the window, in pixels</summary>
    [FieldOffset(0xB0)]
    [Source("written by the request, given to the window call in window mode; seen in 176A4D0 and 176B4D0")]
    public int WindowX;

    /// <summary>Top edge of the window, in pixels</summary>
    [FieldOffset(0xB4)]
    [Source("176B4D0 stores it together with WindowX")]
    public int WindowY;

    /// <summary>True until the full screen state has been set for the request</summary>
    [FieldOffset(0xB8)]
    [Source("set by the request; the full screen step clears it; seen in 176A4D0 and 176B4D0")]
    public bool IsChangePending;

    /// <summary>Frames left before the screen mode is checked again</summary>
    [FieldOffset(0xBC)]
    [Source("set to 10 after a change, counted down before the next try; seen in 176A4D0")]
    public int WaitFrames;

    /// <summary>Width of the picture, in pixels</summary>
    [FieldOffset(0xC0)]
    [Source("multiplied by ResolutionScale and saved as the setting; seen in 176A4D0 and 176B4D0")]
    public uint Width;

    /// <summary>Height of the picture, in pixels</summary>
    [FieldOffset(0xC4)]
    [Source("176B4D0 stores it together with Width")]
    public uint Height;

    /// <summary>Refresh rate, upper number of the fraction</summary>
    [FieldOffset(0xC8)]
    [Source("starts at 60, or 120 in the 120 fps test; saved with the full screen size; seen in 176A4D0")]
    public uint RefreshRateNumerator;

    /// <summary>Refresh rate, lower number of the fraction</summary>
    [FieldOffset(0xCC)]
    [Source("constructor 176A4D0 sets 1; part of the block from Width that 176B5D0 passes to the full screen call")]
    public uint RefreshRateDenominator;

    /// <summary>Factor between the picture and the saved resolution</summary>
    [FieldOffset(0xE0)]
    [Source("starts at 1; Width and Height are multiplied by it before they are saved in borderless mode; seen in 176A4D0 and 176B4D0")]
    public float ResolutionScale;
}
