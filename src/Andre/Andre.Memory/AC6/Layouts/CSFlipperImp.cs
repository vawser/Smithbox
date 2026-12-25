using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFlipperImp. Frame timing: how often a frame is shown, how long a frame took and the time step the game uses</summary>
[GameClass("CS::CSFlipperImp", Vtable = 0x3B773D0, Size = 0x308)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x308)]
public unsafe struct CSFlipperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Timing mode. 4 and 5 are 30 frames per second, 6 and 7 are 60, 9 and 10 are 90, 11 and 12 are 120; the first of each pair waits for the screen refresh. 8 is 360 without waiting for the refresh</summary>
    [FieldOffset(0x8)]
    [Source("set from FrameRateLimit and VSync (1776EB0) or for a computer that only allows 30 (17608A0); 175F2D0 switches on it")]
    public int DefaultMode;

    /// <summary>Timing mode used while IsModeOverridden is set, same values as DefaultMode</summary>
    [FieldOffset(0xC)]
    [Source("175F2D0 uses it in place of DefaultMode while IsModeOverridden is set; 6 in the constructor")]
    public int OverrideMode;

    /// <summary>Screen refreshes to wait for per frame; 0 does not wait</summary>
    [FieldOffset(0x10)]
    [Source("175F2D0 sets it with the mode, 12960B0 reads it")]
    public int PresentInterval;

    /// <summary>True in a frame that uses OverrideMode instead of DefaultMode</summary>
    [FieldOffset(0x14)]
    [Source("175F2D0 copies IsOverrideAsked here each frame and tests it before it picks the mode")]
    public bool IsModeOverridden;

    /// <summary>True to use OverrideMode in the next frame; must be set again every frame</summary>
    [FieldOffset(0x15)]
    [Source("175FDA0 sets it while a movie plays, 175F2D0 copies it to IsModeOverridden and clears it")]
    public bool IsOverrideAsked;

    /// <summary>True in a frame of a loading screen; only the wait for the screen's refresh is left</summary>
    [FieldOffset(0x16)]
    [Source("175F2D0 copies IsLoadingModeAsked here each frame; it then uses the mode for 60 frames per second and leaves out the game's own wait for the time of the frame")]
    public bool IsLoadingMode;

    /// <summary>True to run the next frame in loading mode; must be set again every frame</summary>
    [FieldOffset(0x17)]
    [Source("175FDB0 sets it in the loading steps of MoveMapStep, 175F2D0 copies it to IsLoadingMode and clears it")]
    public bool IsLoadingModeAsked;

    /// <summary>Seconds a frame should take</summary>
    [FieldOffset(0x18)]
    [Source("175F2D0 sets it with the mode, such as 0.0167 for 60 frames per second")]
    public float TargetFrameTime;

    /// <summary>Clock value at the end of the last frame</summary>
    [FieldOffset(0x20)]
    [Source("175F2D0 copies FrameTicks here before it reads the clock")]
    public long LastFrameTicks;

    /// <summary>Clock value at the end of this frame</summary>
    [FieldOffset(0x28)]
    [Source("175F2D0 stores the performance counter")]
    public long FrameTicks;

    /// <summary>Not named yet. Seen: returned by 175F230 virtual CS::CSFlipperImp[10]; set to Ch.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 175F290 virtual CS::CSFlipperImp[18]; set to Ch.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Newest of the 32 frame records that start at 0x60; a record is the ticks the frame took and whether it was late</summary>
    [FieldOffset(0x260)]
    [Source("175F2D0 raises it each frame within 0 to 31 and stores the frame there")]
    public uint HistoryIndex;

    /// <summary>Seconds the last frame took, with the wait</summary>
    [FieldOffset(0x264)]
    [Source("175F2D0, FrameTicks less LastFrameTicks after the wait")]
    public float LastFrameTime;

    /// <summary>Seconds the game moves on per frame, before the time scales; the average of the last 16 frames</summary>
    [FieldOffset(0x268)]
    [Source("175F2D0 stores the average of FrameTimes with an upper limit; 167DB50 multiplies it with both time scales for the step of all tasks")]
    public float DeltaTime;

    /// <summary>Seconds the last frame needed before it waited for its time</summary>
    [FieldOffset(0x26C)]
    [Source("175F2D0, FrameTicks less LastFrameTicks before the wait")]
    public float LastWorkTime;

    /// <summary>Part of the frame's time that was needed; above 1 the game is too slow for the timing mode</summary>
    [FieldOffset(0x270)]
    [Source("175F2D0 divides LastWorkTime by TargetFrameTime")]
    public float FrameTimeUse;

    /// <summary>Speed of the whole game set by an event; 1 is normal</summary>
    [FieldOffset(0x274)]
    [Source("event command 2003[1036] Trigger Slow Effect sets it (175FDF0); 167DB50 multiplies the time step with it; 175F2D0 sets 1 once SlowEffectTimeLeft is 0")]
    public float SlowEffectTimeScale;

    /// <summary>Seconds the slow effect still lasts; at 0 SlowEffectTimeScale goes back to 1</summary>
    [FieldOffset(0x27C)]
    [Source("second number of event command 2003[1036] Trigger Slow Effect (175FDF0); 175F2D0 counts it down")]
    public float SlowEffectTimeLeft;

    /// <summary>Speed of the whole game for this frame only; 1 is normal</summary>
    [FieldOffset(0x288)]
    [Source("167DB50 multiplies the time step with it, 175F110 sets it back to 1")]
    public float FrameTimeScale;

    /// <summary>Number of late frames in a row the timing makes up for</summary>
    [FieldOffset(0x28C)]
    [Source("175F2D0 sets it with the mode and replaces it with ForcedCatchUpFrames")]
    public int CatchUpFrames;

    /// <summary>Number of late frames in a row the timing makes up for while the window is in the background</summary>
    [FieldOffset(0x290)]
    [Source("175F2D0 uses it in place of CatchUpFrames without the focus and sets 30 once CatchUpDelay has run out")]
    public int CatchUpFramesNoFocus;

    /// <summary>True when the last frame took too long and the next ones have to make up for it</summary>
    [FieldOffset(0x294)]
    [Source("175F2D0 works it out from the frame records and then sets the present interval to 0; 12963A0 reads it through 175F240")]
    public bool IsFrameLate;

    /// <summary>True to forget earlier late frames</summary>
    [FieldOffset(0x295)]
    [Source("175FD80 sets it, 175F2D0 clears both counts and then the flag")]
    public bool IsCatchUpReset;

    /// <summary>True to show the next frame without waiting</summary>
    [FieldOffset(0x296)]
    [Source("175F2D0 leaves out the wait with it and clears it each frame")]
    public bool IsWaitSkipped;

    /// <summary>True when the last frame was shown without waiting; the next one then doesn't wait either</summary>
    [FieldOffset(0x297)]
    [Source("175F2D0 sets it from IsWaitSkipped and leaves the wait out in the next frame too")]
    public bool WasWaitSkipped;

    /// <summary>Seconds taken by the last 16 frames, oldest first</summary>
    [FieldOffset(0x298)]
    [Source("175F2D0 moves them down by one and puts the newest at the end")]
    public fixed float FrameTimes[16];

    /// <summary>Frames per second, averaged over 16 frames</summary>
    [FieldOffset(0x2D8)]
    [Source("175F2D0, 16 divided by the sum of FrameTimes; 162ACA0 and the load balancer read it")]
    public float AverageFps;

    /// <summary>Debug: value to use for CatchUpFrames; -1 for none</summary>
    [FieldOffset(0x2DC)]
    [Source("175F2D0 puts it in CatchUpFrames when it isn't negative and DefaultMode isn't 8")]
    public int ForcedCatchUpFrames;

    /// <summary>Debug: value to use for CatchUpFramesNoFocus; -1 for none</summary>
    [FieldOffset(0x2E0)]
    [Source("175F2D0 puts it in CatchUpFramesNoFocus when it isn't negative and DefaultMode isn't 8")]
    public int ForcedCatchUpFramesNoFocus;

    /// <summary>True when the timing may leave out frames while the window is in the background</summary>
    [FieldOffset(0x2ED)]
    [Source("constructor 175EEA0 stores the setting Game.IsEnableBackgroundFrameSkip; 175F2D0 tests it")]
    public bool IsBackgroundCatchUpOn;

    /// <summary>Seconds that CatchUpDelay starts from</summary>
    [FieldOffset(0x2F0)]
    [Source("inferred: constructor 175EEA0 takes it from the settings, 5 by default, beside CatchUpDelay; no code was found that copies it")]
    public float CatchUpDelayLength;

    /// <summary>Seconds left before the timing may make up for late frames in the background</summary>
    [FieldOffset(0x2F4)]
    [Source("175F2D0 counts it down and lets the catch-up in the background start once it is 0")]
    public float CatchUpDelay;
}
