using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSScreenModeCtrl. Changes the window between window, full screen and borderless</summary>
[GameClass("NS_SPRJ::CSScreenModeCtrl", Vtable = 0x2BD00D0, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSScreenModeCtrl
{
    [FieldOffset(0x0)]
    public SprjStepLocal_CSScreenModeCtrl Base;

    /// <summary>Mode in force: 0 window, 1 full screen, 2 borderless, -1 none yet</summary>
    [FieldOffset(0xA8)]
    [Source("STEP_ChangeWindowStyle (11B0370) copies RequestedMode here after the window style is changed; 11AF0C0 starts it at -1")]
    public int CurrentMode;

    /// <summary>Mode asked for: 0 window, 1 full screen, 2 borderless; -1 none</summary>
    [FieldOffset(0xAC)]
    [Source("11B0110 stores its argument: 0 from the windowed request 11B57D0, 1 or 2 from the full screen request 11B56E0; STEP_Standby (11B0640) waits for it to differ from CurrentMode")]
    public int RequestedMode;

    /// <summary>Monitor for the full screen</summary>
    [FieldOffset(0xB0)]
    [Source("11B0110 stores its argument, CSWindowImp.MonitorIndex; STEP_ChangeScreenMode (11B0250) passes it on")]
    public int MonitorIndex;

    /// <summary>True once drawing has begun and the mode may be changed</summary>
    [FieldOffset(0xB4)]
    [Source("11B0100 sets it from the start of drawing (11B49A0); every step waits for it")]
    public bool IsDrawStarted;

    /// <summary>Frames left before the screen mode is checked again</summary>
    [FieldOffset(0xB8)]
    [Source("STEP_ChangeScreenMode (11B0250) sets it to 10 after a change and counts it down before it checks again")]
    public int WaitFrames;

    /// <summary>Width of the picture, in pixels</summary>
    [FieldOffset(0xBC)]
    [Source("11B0110 stores the first number of the size; STEP_ChangeScreenMode passes the pair on")]
    public uint Width;

    /// <summary>Height of the picture, in pixels</summary>
    [FieldOffset(0xC0)]
    [Source("11B0110 stores the second number of the size")]
    public uint Height;
}
