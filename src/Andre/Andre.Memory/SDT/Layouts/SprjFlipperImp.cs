using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFlipperImp. Frame timing: how often a frame is shown, how long a frame took and the time step the game uses</summary>
[GameClass("NS_SPRJ::SprjFlipperImp", Vtable = 0x2BCECC0, Size = 0x370)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x370)]
public unsafe struct SprjFlipperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Timing mode used when nothing else asks for one; 5 by default. 0, 1, 3 and 4 are 30 fps, 2, 5 and 7 are 60, 6 waits for no screen refresh and allows up to 360</summary>
    [FieldOffset(0x8)]
    [Source("config \"Game.FlipMode\", at most 7 (11AAD30); 11AB400 sets the timing from it")]
    public int DefaultMode;

    /// <summary>Timing mode of a frame that asked for it</summary>
    [FieldOffset(0xC)]
    [Source("11AAD30 sets 5; 11AB400 takes it in place of DefaultMode when IsTemporaryMode is set")]
    public int TemporaryMode;

    /// <summary>Screen refreshes to wait for per frame; 0 does not wait, as after a late frame</summary>
    [FieldOffset(0x10)]
    [Source("set by the mode in 11AB400 (2, 1 or 0), then set to 0 when IsFrameLate is on; F80FF0 reads it for the graphics")]
    public int PresentInterval;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x14)]
    public byte Unk_14;

    /// <summary>True when this frame uses TemporaryMode</summary>
    [FieldOffset(0x15)]
    [Source("copied from IsTemporaryModeAsked in 11AB400")]
    public bool IsTemporaryMode;

    /// <summary>True to run the next frame with TemporaryMode</summary>
    [FieldOffset(0x16)]
    [Source("set by 11ABE80, copied to IsTemporaryMode and cleared each frame (11AB400)")]
    public bool IsTemporaryModeAsked;

    /// <summary>Seconds a frame should take</summary>
    [FieldOffset(0x18)]
    [Source("set by the mode in 11AB400, such as 0.0167 for 60 fps")]
    public float TargetFrameTime;

    /// <summary>Clock value at the end of the frame before</summary>
    [FieldOffset(0x20)]
    [Source("11AB400 copies FrameTicks here before it reads the clock")]
    public long LastFrameTicks;

    /// <summary>Clock value at the end of the last frame</summary>
    [FieldOffset(0x28)]
    [Source("11AB400 reads the clock into it until the frame time is over")]
    public long FrameTicks;

    /// <summary>First of 32 records of past frames, each 0x10 bytes</summary>
    [FieldOffset(0x60)]
    [Source("11AB400 writes the entry at HistoryIndex")]
    public FrameRecord FirstFrameRecord;

    /// <summary>Newest of the 32 frame records that start at 0x60</summary>
    [FieldOffset(0x260)]
    [Source("11AB400 adds 1 and keeps the lowest five bits")]
    public int HistoryIndex;

    /// <summary>Seconds the last frame took</summary>
    [FieldOffset(0x264)]
    [Source("FrameTicks minus LastFrameTicks in seconds, at most 1 over MinimumFps (11AB400)")]
    public float FrameTime;

    /// <summary>Seconds the game moves on per frame, averaged over a few frames</summary>
    [FieldOffset(0x268)]
    [Source("average of the first SampleCount entries of DeltaSamples (11AB400); the game time step is this times TimeScale (1194E00)")]
    public float DeltaTime;

    /// <summary>Seconds per frame averaged over more frames, for effects</summary>
    [FieldOffset(0x26C)]
    [Source("average of the first SmoothSampleCount entries of DeltaSamples (11AB400)")]
    public float SmoothDeltaTime;

    /// <summary>Number of late frames in a row the timing makes up for</summary>
    [FieldOffset(0x270)]
    [Source("11AB400 looks back over at most this many late frames and shortens this one by what they ran over")]
    public int CatchUpFrames;

    /// <summary>Number of late frames in a row the timing makes up for while the window is in the background</summary>
    [FieldOffset(0x274)]
    [Source("11AB400 takes it in place of CatchUpFrames when the window isn't in front and \"Game.Debug.IsEnableFrameSkipOnDisactiveWindow\" is set; 30 with \"Game.IsBackgroundFrameSkip\"")]
    public int CatchUpFramesNoFocus;

    /// <summary>True when the last frame took too long and the next ones have to make up for it</summary>
    [FieldOffset(0x278)]
    [Source("time used is over the target by more than 1 percent and the catch-up count allows another late frame (11AB400)")]
    public bool IsFrameLate;

    /// <summary>True to forget earlier late frames</summary>
    [FieldOffset(0x279)]
    [Source("set by 11ABE60; 11AB400 clears both catch-up counts, then this")]
    public bool IsCatchUpReset;

    [FieldOffset(0x27A)]
    public byte Unk_27A;

    /// <summary>True to show the next frame without waiting</summary>
    [FieldOffset(0x27B)]
    [Source("set by 11ABE70; 11AB400 leaves out the waiting loop and clears it")]
    public bool IsWaitSkipped;

    /// <summary>Seconds taken by the last 16 frames, oldest first</summary>
    [FieldOffset(0x27C)]
    [Source("shifted by one each frame, the newest is written last (11AB400)")]
    public fixed float FrameTimes[16];

    /// <summary>Frames per second, averaged over 16 frames</summary>
    [FieldOffset(0x2BC)]
    [Source("16 divided by the sum of FrameTimes (11AB400)")]
    public float AverageFps;

    /// <summary>Lowest frame rate the time step follows; below it the game slows down</summary>
    [FieldOffset(0x2C0)]
    [Source("debug menu 11AB0F0, label \"lowest FPS\"; 20 by default; limits FrameTime in 11AB400")]
    public float MinimumFps;

    /// <summary>Limited times of the last 32 frames in seconds, newest first</summary>
    [FieldOffset(0x2C4)]
    [Source("11AB400 shifts them by one and writes FrameTime first")]
    public fixed float DeltaSamples[32];

    /// <summary>Speed of the game, 1 for normal</summary>
    [FieldOffset(0x344)]
    [Source("debug menu 11AB0F0, \"TimeScale\"; 1194E00 multiplies DeltaTime by it")]
    public float TimeScale;

    /// <summary>Debug: value to use for CatchUpFrames; -1 for none</summary>
    [FieldOffset(0x348)]
    [Source("replaces CatchUpFrames when not negative (11AB400)")]
    public int ForcedCatchUpFrames;

    /// <summary>Debug: value to use for CatchUpFramesNoFocus; -1 for none</summary>
    [FieldOffset(0x34C)]
    [Source("replaces CatchUpFramesNoFocus when not negative (11AB400)")]
    public int ForcedCatchUpFramesNoFocus;

    /// <summary>Number of frames DeltaTime is averaged over</summary>
    [FieldOffset(0x350)]
    [Source("debug menu 11AB0F0, label \"samples for smoothing dT [n/32]\"; 3 by default")]
    public int SampleCount;

    /// <summary>Number of frames SmoothDeltaTime is averaged over</summary>
    [FieldOffset(0x354)]
    [Source("debug menu 11AB0F0, label \"samples for smoothing dT for effects [n/32]\"; 16 by default")]
    public int SmoothSampleCount;

    /// <summary>Debug: frame rate to run at</summary>
    [FieldOffset(0x358)]
    [Source("debug menu 11AB0F0, label \"debug FPS\"; 1 over it is the target when IsDebugFpsOn is set (11AB400); 30 by default")]
    public float DebugFps;

    /// <summary>Debug: how much DebugFps grows per frame, 0 for not at all</summary>
    [FieldOffset(0x360)]
    [Source("debug menu 11AB0F0, label \"make the FPS vary for debugging, step\"; 11AB400 adds it to DebugFps each frame and starts again at MinimumFps after 60")]
    public float DebugFpsStep;

    /// <summary>Not named yet. Seen: used in mulss with a calculation with NS_SPRJ::SprjFlipperImp+344 TimeScale; set to 1f.</summary>
    [FieldOffset(0x364)]
    public float Unk_364;

    /// <summary>Debug: true to run at DebugFps</summary>
    [FieldOffset(0x368)]
    [Source("debug menu 11AB0F0, label \"use the debug FPS or not\"; tested in 11AB400")]
    public bool IsDebugFpsOn;

    /// <summary>True to let the time step follow the real frame time</summary>
    [FieldOffset(0x36A)]
    [Source("config \"Game.IsVFRMode\"; debug menu 11AB0F0, label \"run with a variable frame rate or not\"; without it 11AB400 uses 1/30")]
    public bool IsTimeStepMeasured;

    /// <summary>True to use a time step of 1/30 second for this frame</summary>
    [FieldOffset(0x36B)]
    [Source("set by EC8570 while a cutscene is captured, cleared in 11AB400")]
    public bool IsFixedStepAsked;

    /// <summary>Debug: show the frame rate</summary>
    [FieldOffset(0x36C)]
    [Source("config \"Graphics.DbgDraw.DispFps\"; debug menu 11AB0F0, \"Disp FPS\"")]
    public bool IsFpsShown;
}
