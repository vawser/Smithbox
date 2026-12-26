using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ReplayManipulator. Moves a character along a recorded replay, such as a bloodstain ghost</summary>
[GameClass("NS_SPRJ::ReplayManipulator", Vtable = 0x29D5AE8, Size = 0x5430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5430)]
public unsafe struct ReplayManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Position the character should be at</summary>
    [FieldOffset(0x340)]
    [Source("7F4C90 sets it from the recorded frame; 7F48D0 moves the owner towards it")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character should have, in radians</summary>
    [FieldOffset(0x350)]
    [Source("7F4C90 sets it from the recorded frame; 7F48D0 turns the owner towards it")]
    public Vector4 TargetRotation;

    /// <summary>Movement per second towards the target position</summary>
    [FieldOffset(0x360)]
    [Source("7F4C90 divides the way left by the time of the frame; 7F48D0 clears it at the target")]
    public Vector4 MoveVelocity;

    /// <summary>Turn per second towards the target rotation</summary>
    [FieldOffset(0x370)]
    [Source("7F4C90 divides the turn left by the time of the frame; 7F48D0 clears it at the target")]
    public Vector4 TurnVelocity;

    /// <summary>The recording that is played</summary>
    [FieldOffset(0x380)]
    [Source("7F4C90 reads the recorded frames from it with 9A8150; the number of frames is at A8 of it")]
    public nint ReplayData;

    /// <summary>Seconds until the next recorded frame is used</summary>
    [FieldOffset(0x388)]
    [Source("7F48D0 adds the length of each new frame, counts it down and takes the next frame at 0")]
    public float FrameTimeRemaining;

    /// <summary>Number of the recorded frame that comes next</summary>
    [FieldOffset(0x38C)]
    [Source("7F48D0 raises it for each frame it has used; 7F4C90 reads the frame of this number")]
    public int FrameIndex;

    /// <summary>True once the replay has come to its end</summary>
    [FieldOffset(0x390)]
    [Source("7F48D0 and 7F4C90 set it when there are no frames left")]
    public bool IsFinished;

    /// <summary>Seconds the replay has run</summary>
    [FieldOffset(0x394)]
    [Source("7F48D0 adds the frame time and starts to fade the character in at 0")]
    public float ElapsedTime;

    /// <summary>Length of the replay in seconds</summary>
    [FieldOffset(0x398)]
    [Source("7F48D0 starts fading the character out one second before it")]
    public float Duration;

    /// <summary>Position the character aimed at when the replay was recorded</summary>
    [FieldOffset(0x3A0)]
    [Source("7F4C90 copies it from 2B9C, which is 27E4 of the recorded message at 3B8, where PadSyncData keeps its AimPosition; virtual C0 (7F4720) returns it")]
    public Vector4 AimPosition;

    /// <summary>True while the character was locked on to a target when the replay was recorded</summary>
    [FieldOffset(0x3B0)]
    [Source("7F4C90 copies it from 2BA8, which is 27F0 of the recorded message at 3B8, where PadSyncData keeps its IsLockedOn; virtual C8 (7F4790) returns it")]
    public bool IsLockedOn;

    /// <summary>True until the frame last taken from the replay was asked for</summary>
    [FieldOffset(0x3B1)]
    [Source("7F4C90 sets it with each recorded frame; virtual 100 (7F47B0) answers with it and clears it")]
    public bool HasNewFrame;

    /// <summary>As HasNewFrame, but asked for separately</summary>
    [FieldOffset(0x3B2)]
    [Source("7F4C90 sets it with each recorded frame; virtual 108 (7F47E0) answers with it and clears it, virtual 110 (7F4800) clears both")]
    public bool HasNewFrameState;

    /// <summary>True while the replay runs</summary>
    [FieldOffset(0x3B3)]
    [Source("virtual 18 (7F4830) sets it; 7F4820 clears it; 7F48D0 does nothing without it")]
    public bool IsPlaying;

    /// <summary>True to fade the character once more on the next update</summary>
    [FieldOffset(0x3B4)]
    [Source("7F48D0 fades the character over a quarter second when it is set, then clears it")]
    public bool IsFadeRequested;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x5A8)]
    public ulong Unk_5A8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;

    [FieldOffset(0x2BA4)]
    public uint Unk_2BA4;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::ReplayManipulator+3B0 IsLockedOn.</summary>
    [FieldOffset(0x2BA8)]
    public byte Unk_2BA8;

    [FieldOffset(0x2BB4)]
    public uint Unk_2BB4;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x2D88)]
    public ulong Unk_2D88;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::ReplayManipulator+2D98; tested for 0; set to 0.</summary>
    [FieldOffset(0x2D90)]
    public ulong Unk_2D90;

    /// <summary>True once the first update was done</summary>
    [FieldOffset(0x5420)]
    [Source("constructor 7F4350 clears it; 7F48D0 sets it with the first update after 9F4DA0")]
    public bool IsStarted;
}
