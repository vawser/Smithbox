using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFlipperImp. Frame timing: how often a frame is shown, how long a frame took and the time step the game uses</summary>
[GameClass("CS::CSFlipperImp", Vtable = 0x2C01608, Size = 0x2E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E0)]
public unsafe struct CSFlipperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Timing mode used when nothing else asks for one. 1 is 30 fps, 2 and 5 are 60, 4 is 30, 6 is unlimited, 7 is 20, 9 is 85, 11 is 120</summary>
    [FieldOffset(0x8)]
    [Source("used when ModeLimit is 13; capture tools set 6 or 8 here and restore it")]
    public int DefaultMode;

    /// <summary>Timing mode of this frame, same values as DefaultMode</summary>
    [FieldOffset(0xC)]
    [Source("picked from DefaultMode and ModeLimit each frame, then switched on (E85F20)")]
    public int ActiveMode;

    /// <summary>Timing mode that the frame rate option asks for; 13 for none</summary>
    [FieldOffset(0x10)]
    [Source("set each frame from CSWindowImp.FrameRateLimit: 4, 5, 9 or 11; 13 for none")]
    public int ModeLimit;

    /// <summary>True when this frame runs at 30 fps because it was asked for</summary>
    [FieldOffset(0x15)]
    [Source("copied from IsSlowFrameAsked; forces mode 4 (E85F20)")]
    public bool IsSlowFrame;

    /// <summary>True to run the next frame at 30 fps</summary>
    [FieldOffset(0x16)]
    [Source("copied to IsSlowFrame and cleared each frame (E85F20)")]
    public bool IsSlowFrameAsked;

    /// <summary>Screen refreshes to wait for per frame; 0 does not wait, as after a late frame</summary>
    [FieldOffset(0x18)]
    [Source("set by the mode, then set to 0 when IsFrameLate is on (E85F20); CSGraphicsImp copies it to its own PresentInterval")]
    public int PresentInterval;

    /// <summary>Seconds a frame should take</summary>
    [FieldOffset(0x1C)]
    [Source("set by the mode, such as 0.0167 for 60 fps")]
    public float TargetFrameTime;

    /// <summary>Clock value at the end of the last frame</summary>
    [FieldOffset(0x20)]
    [Source("receives FrameTicks before the clock is read (E85F20)")]
    public long LastFrameTicks;

    /// <summary>Clock value at the end of this frame</summary>
    [FieldOffset(0x28)]
    [Source("performance counter read each frame (E85F20)")]
    public long FrameTicks;

    /// <summary>Newest of the 32 frame records that start at 0x60</summary>
    [FieldOffset(0x260)]
    [Source("raised and masked with 31, indexes the 32 records of 16 bytes at 0x60")]
    public uint HistoryIndex;

    /// <summary>Seconds the last frame really took</summary>
    [FieldOffset(0x264)]
    [Source("FrameTicks minus LastFrameTicks in seconds")]
    public float FrameTime;

    /// <summary>Seconds the game moves on per frame, averaged over 16 frames</summary>
    [FieldOffset(0x268)]
    [Source("average of FrameTimes held to at most 1/20; game time step is this times TimeScale (DED8D0)")]
    public float DeltaTime;

    /// <summary>Number of late frames in a row the timing makes up for</summary>
    [FieldOffset(0x26C)]
    [Source("E85F20 looks back over at most this many late frames and shortens this one by what they ran over, while the window has the focus")]
    public int CatchUpFrames;

    /// <summary>Number of late frames in a row the timing makes up for while the window is in the background</summary>
    [FieldOffset(0x270)]
    [Source("E85F20 takes it in place of CatchUpFrames when the window isn't the foreground window; 30 once CatchUpDelay has run out")]
    public int CatchUpFramesNoFocus;

    /// <summary>True when the last frame took too long and the next ones have to make up for it; stays false in modes that don't make up for late frames</summary>
    [FieldOffset(0x274)]
    [Source("time used is over the target by more than 1 percent and the catch-up count allows another late frame (E85F20)")]
    public bool IsFrameLate;

    /// <summary>True to forget earlier late frames</summary>
    [FieldOffset(0x275)]
    [Source("clears both catch-up counts, then itself (E85F20)")]
    public bool IsCatchUpReset;

    /// <summary>True to show the next frame without waiting</summary>
    [FieldOffset(0x276)]
    [Source("the wait loop is left out and the flag cleared (E85F20)")]
    public bool IsWaitSkipped;

    /// <summary>Seconds taken by the last 16 frames, oldest first</summary>
    [FieldOffset(0x278)]
    [Source("shifted by one each frame, the newest is written last (E85F20)")]
    public fixed float FrameTimes[16];

    /// <summary>Frames per second, averaged over 16 frames</summary>
    [FieldOffset(0x2B8)]
    [Source("16 divided by the sum of FrameTimes; CSNetFpsCheckStep compares it with 15")]
    public float AverageFps;

    /// <summary>Debug: value to use for CatchUpFrames; -1 for none</summary>
    [FieldOffset(0x2BC)]
    [Source("replaces CatchUpFrames when not negative (E85F20)")]
    public int ForcedCatchUpFrames;

    /// <summary>Debug: value to use for CatchUpFramesNoFocus; -1 for none</summary>
    [FieldOffset(0x2C0)]
    [Source("replaces CatchUpFramesNoFocus when not negative (E85F20)")]
    public int ForcedCatchUpFramesNoFocus;

    /// <summary>Frames per second of the fixed time step, used when IsFpsFixed is set</summary>
    [FieldOffset(0x2C4)]
    [Source("1 over it is the target and the time step when IsFpsFixed is set and the fixed time step is in use; 30 by default (E85F20)")]
    public float FixedFps;

    /// <summary>True to use FixedFps for the fixed time step; no effect while the time step is measured</summary>
    [FieldOffset(0x2C8)]
    [Source("picks 1/FixedFps instead of 1/30, tested only when IsTimeStepMeasured is off or IsFixedStepAsked is on (E85F20)")]
    public bool IsFpsFixed;

    /// <summary>True when the game time follows the measured frame time; false for a fixed time step</summary>
    [FieldOffset(0x2C9)]
    [Source("when clear, DeltaTime is 1/30 or 1/FixedFps (E85F20, DED8D0)")]
    public bool IsTimeStepMeasured;

    /// <summary>True to use the fixed time step for this frame</summary>
    [FieldOffset(0x2CA)]
    [Source("set each frame by a playing cutscene (CSRemoMan), cleared each frame")]
    public bool IsFixedStepAsked;

    /// <summary>Debug: True to show the frame rate</summary>
    [FieldOffset(0x2CB)]
    [Source("E85E40 stores the setting Graphics.DbgDraw.DispFps")]
    public bool IsFpsShown;

    /// <summary>Speed of the whole game; 1 is normal, 0.5 is half speed</summary>
    [FieldOffset(0x2CC)]
    [Source("multiplied with DeltaTime for the time step of all tasks (DED8D0); 1 by default")]
    public float TimeScale;

    /// <summary>Not named yet. Seen: set to the result of 57560DD.</summary>
    [FieldOffset(0x2D0)]
    public byte Unk_2D0;

    /// <summary>Seconds that CatchUpDelay starts from</summary>
    [FieldOffset(0x2D4)]
    [Source("E85E70 copies it to CatchUpDelay")]
    public float CatchUpDelayLength;

    /// <summary>Seconds left before the timing may make up for late frames in the background</summary>
    [FieldOffset(0x2D8)]
    [Source("counts down with real time; catch-up without focus starts at 0 (E85F20)")]
    public float CatchUpDelay;
}
