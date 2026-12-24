using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFlipperImp. Frame timing: how often a frame is shown, how long a frame took and the time step the game uses</summary>
[GameClass("CS::CSFlipperImp", Vtable = 0x2CDBC78, Size = 0x2E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E8)]
public unsafe struct CSFlipperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Timing mode used when nothing else asks for one. 0, 1, 3 and 4 are 30 fps, 2 and 5 are 60, 6 is unlimited, 7 is 20, 8 takes the rate from a debug setting</summary>
    [FieldOffset(0x8)]
    [Source("used when ModeAsked is 9 or more (FB2EA0)")]
    public int DefaultMode;

    /// <summary>Timing mode for the next frame only, same values as DefaultMode; 9 for none</summary>
    [FieldOffset(0xC)]
    [Source("taken once when 8 or less, then set back to 9 (FB2EA0)")]
    public int ModeAsked;

    /// <summary>Value ModeAsked had at the start of this frame</summary>
    [FieldOffset(0x10)]
    [Source("receives ModeAsked each frame (FB2EA0)")]
    public int LastModeAsked;

    /// <summary>Timing mode of this frame, same values as DefaultMode</summary>
    [FieldOffset(0x14)]
    [Source("ModeAsked or DefaultMode, 4 for a slow frame; the jump on it sets the target (FB2EA0)")]
    public int ActiveMode;

    /// <summary>Screen refreshes to wait for per frame; 0 does not wait, as after a late frame</summary>
    [FieldOffset(0x18)]
    [Source("set by the mode, then set to 0 when IsFrameLate is on (FB2EA0); CSGraphicsImp copies it to its own PresentInterval")]
    public int PresentInterval;

    /// <summary>True when this frame runs at 30 fps because it was asked for</summary>
    [FieldOffset(0x1C)]
    [Source("copied from IsSlowFrameAsked; forces mode 4 (FB2EA0)")]
    public bool IsSlowFrame;

    /// <summary>True to run the next frame at 30 fps</summary>
    [FieldOffset(0x1D)]
    [Source("copied to IsSlowFrame and cleared each frame (FB2EA0)")]
    public bool IsSlowFrameAsked;

    /// <summary>Seconds a frame should take</summary>
    [FieldOffset(0x20)]
    [Source("set by the mode, such as 0.0167 for 60 fps (FB2EA0)")]
    public float TargetFrameTime;

    /// <summary>Clock value at the end of the last frame</summary>
    [FieldOffset(0x28)]
    [Source("receives FrameTicks before the clock is read (FB2EA0)")]
    public long LastFrameTicks;

    /// <summary>Clock value at the end of this frame</summary>
    [FieldOffset(0x30)]
    [Source("performance counter read each frame (FB2EA0)")]
    public long FrameTicks;

    /// <summary>Newest of the 32 frame records that start at 0x68</summary>
    [FieldOffset(0x268)]
    [Source("raised and masked with 31, indexes the 32 records of 16 bytes at 0x68: the ticks of the frame and whether it was late (FB3574)")]
    public uint HistoryIndex;

    /// <summary>Seconds the last frame really took</summary>
    [FieldOffset(0x26C)]
    [Source("FrameTicks minus LastFrameTicks in seconds (FB2EA0)")]
    public float FrameTime;

    /// <summary>Seconds the game moves on per frame, averaged over 16 frames</summary>
    [FieldOffset(0x270)]
    [Source("average of FrameTimes held to at most 1/20; game time step is this times TimeScale (F2F640)")]
    public float DeltaTime;

    /// <summary>Number of late frames in a row the timing makes up for</summary>
    [FieldOffset(0x274)]
    [Source("FB2EA0 looks back over at most this many late frames while the window has the focus")]
    public int CatchUpFrames;

    /// <summary>Number of late frames in a row the timing makes up for while the window is in the background</summary>
    [FieldOffset(0x278)]
    [Source("FB2EA0 takes it in place of CatchUpFrames when the window isn't the foreground window; 30 once CatchUpDelay has run out")]
    public int CatchUpFramesNoFocus;

    /// <summary>True when the last frame took too long and the next ones have to make up for it; stays false in modes that don't make up for late frames</summary>
    [FieldOffset(0x27C)]
    [Source("time used is over the target by more than 1 percent and the catch-up count allows another late frame (FB2EA0)")]
    public bool IsFrameLate;

    /// <summary>True to forget earlier late frames</summary>
    [FieldOffset(0x27D)]
    [Source("clears both catch-up counts, then itself (FB2EA0)")]
    public bool IsCatchUpReset;

    /// <summary>True to show the next frame without waiting</summary>
    [FieldOffset(0x27E)]
    [Source("the wait loop is left out and the flag cleared (FB2EA0)")]
    public bool IsWaitSkipped;

    /// <summary>Seconds taken by the last 16 frames, oldest first</summary>
    [FieldOffset(0x280)]
    [Source("shifted by one each frame, the newest is written last (FB2EA0)")]
    public fixed float FrameTimes[16];

    /// <summary>Frames per second, averaged over 16 frames</summary>
    [FieldOffset(0x2C0)]
    [Source("16 divided by the sum of FrameTimes; CSNetFpsCheckStep compares it with 15")]
    public float AverageFps;

    /// <summary>Debug: value to use for CatchUpFrames; -1 for none</summary>
    [FieldOffset(0x2C4)]
    [Source("replaces CatchUpFrames when not negative (FB2EA0)")]
    public int ForcedCatchUpFrames;

    /// <summary>Debug: value to use for CatchUpFramesNoFocus; -1 for none</summary>
    [FieldOffset(0x2C8)]
    [Source("replaces CatchUpFramesNoFocus when not negative (FB2EA0)")]
    public int ForcedCatchUpFramesNoFocus;

    /// <summary>Frames per second of the fixed time step, used when IsFpsFixed is set</summary>
    [FieldOffset(0x2CC)]
    [Source("1 over it is the target and the time step when IsFpsFixed is set and the fixed time step is in use; 30 by default (FB2EA0)")]
    public float FixedFps;

    /// <summary>True to use FixedFps for the fixed time step; no effect while the time step is measured</summary>
    [FieldOffset(0x2D0)]
    [Source("picks 1/FixedFps instead of 1/30, tested only when IsTimeStepMeasured is off or IsFixedStepAsked is on (FB2EA0)")]
    public bool IsFpsFixed;

    /// <summary>True when the game time follows the measured frame time; false for a fixed time step</summary>
    [FieldOffset(0x2D1)]
    [Source("when clear, DeltaTime is 1/30 or 1/FixedFps (FB2EA0, F2F640)")]
    public bool IsTimeStepMeasured;

    /// <summary>True to use the fixed time step for this frame</summary>
    [FieldOffset(0x2D2)]
    [Source("set each frame by a playing cutscene (CSRemoMan), cleared each frame")]
    public bool IsFixedStepAsked;

    /// <summary>Speed of the whole game; 1 is normal, 0.5 is half speed</summary>
    [FieldOffset(0x2D4)]
    [Source("multiplied with DeltaTime for the time step of all tasks (F2F640); 1 by default")]
    public float TimeScale;

    /// <summary>True when the timing also makes up for late frames in the background</summary>
    [FieldOffset(0x2D8)]
    [Source("CatchUpFramesNoFocus becomes 30 when it is set and CatchUpDelay has run out (FB2EA0)")]
    public bool IsCatchUpNoFocusOn;

    /// <summary>Seconds left before the timing may make up for late frames in the background</summary>
    [FieldOffset(0x2E0)]
    [Source("counts down with real time; catch-up without focus starts at 0 (FB2EA0)")]
    public float CatchUpDelay;
}
