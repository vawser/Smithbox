using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScreenModeCtrl. Changes the window between window, full screen and borderless</summary>
[GameClass("CS::CSScreenModeCtrl", Vtable = 0x2CDC548, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSScreenModeCtrl
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSScreenModeCtrl Base;

    /// <summary>Mode in force: 0 window, 1 full screen, 2 borderless, -1 none yet</summary>
    [FieldOffset(0xA8)]
    [Source("constructor FB99C0 sets -1; the step ChangeWindowStyle (FBAC60) copies RequestedMode here")]
    public int CurrentMode;

    /// <summary>Mode asked for: 0 window, 1 full screen, 2 borderless; -1 none</summary>
    [FieldOffset(0xAC)]
    [Source("FBA990 stores its argument; FC4EF0 passes 1 with the full screen and 2 with the borderless size")]
    public int RequestedMode;

    /// <summary>Number of the display the current mode was set for</summary>
    [FieldOffset(0xB0)]
    [Source("FBAC60 copies DisplayIndex here with the mode; FBA940 reports a change when the wanted display differs")]
    public int CurrentDisplayIndex;

    /// <summary>Left edge of the window, in pixels</summary>
    [FieldOffset(0xB4)]
    [Source("FBA990 stores it; FBAC60 gives it to the window call in window mode")]
    public int WindowX;

    /// <summary>Top edge of the window, in pixels</summary>
    [FieldOffset(0xB8)]
    [Source("FBA990 stores it; FBAC60 gives it to the window call in window mode")]
    public int WindowY;

    /// <summary>True until the full screen state has been set for the request</summary>
    [FieldOffset(0xBC)]
    [Source("FBA990 sets it, the step ChangeScreenMode (FBAAB0) clears it")]
    public bool IsChangePending;

    /// <summary>True once drawing has begun and the mode may be changed</summary>
    [FieldOffset(0xBD)]
    [Source("inferred: the steps FBAA30, FBAAB0 and FBAC60 return at once while it is not set")]
    public bool IsDrawStarted;

    /// <summary>Frames left before the screen mode is checked again</summary>
    [FieldOffset(0xC0)]
    [Source("FBAAB0 sets 10 after a change and counts it down before the next try")]
    public int WaitFrames;

    /// <summary>How often the full screen state was set for this request; given up after 30</summary>
    [FieldOffset(0xC4)]
    [Source("FBAAB0 raises it with every change it makes and stops at 30; FBA990 clears it")]
    public uint FullscreenTries;

    /// <summary>Width of the picture, in pixels</summary>
    [FieldOffset(0xC8)]
    [Source("FBAC60 uses it for the window size and saves it times ResolutionScale as the setting")]
    public uint Width;

    /// <summary>Height of the picture, in pixels</summary>
    [FieldOffset(0xCC)]
    [Source("FBAC60 uses it for the window size and saves it times ResolutionScale as the setting")]
    public uint Height;

    /// <summary>Refresh rate, upper number of the fraction</summary>
    [FieldOffset(0xD0)]
    [Source("constructor FB99C0 sets 60 beside a 1; part of the block from Width that FBAAB0 passes to the full screen call")]
    public uint RefreshRateNumerator;

    /// <summary>Refresh rate, lower number of the fraction</summary>
    [FieldOffset(0xD4)]
    [Source("constructor FB99C0 sets 1; part of the block from Width that FBAAB0 passes to the full screen call")]
    public uint RefreshRateDenominator;

    /// <summary>Number of the display</summary>
    [FieldOffset(0xDC)]
    [Source("FBAC60 asks for the rectangle of this display in borderless mode")]
    public int DisplayIndex;

    /// <summary>Factor between the picture and the saved resolution</summary>
    [FieldOffset(0xE8)]
    [Source("constructor FB99C0 sets 1; FBAC60 multiplies Width and Height by it before saving in borderless mode")]
    public float ResolutionScale;
}
