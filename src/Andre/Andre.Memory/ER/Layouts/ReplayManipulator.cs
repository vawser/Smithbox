using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ReplayManipulator. Moves a character along a recorded replay, such as a bloodstain ghost</summary>
[GameClass("CS::ReplayManipulator", Vtable = 0x2A30DB0, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct ReplayManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Position the character should be at</summary>
    [FieldOffset(0xC0)]
    [Source("3DF190 moves the owner towards it, the same way as NetAIManipulator")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character should have, in radians</summary>
    [FieldOffset(0xD0)]
    [Source("3DF190 turns the owner towards it, the same way as NetAIManipulator")]
    public Vector4 TargetRotation;

    /// <summary>Movement per second towards the target position</summary>
    [FieldOffset(0xE0)]
    [Source("3DF650 divides the way left by the time of the frame; 3DF190 multiplies it by the frame time")]
    public Vector4 MoveVelocity;

    /// <summary>Turn per second towards the target rotation</summary>
    [FieldOffset(0xF0)]
    [Source("3DF650 sets it; 3DF190 multiplies it by the frame time")]
    public Vector4 TurnVelocity;

    /// <summary>The recording that is played</summary>
    [FieldOffset(0x100)]
    [Source("3DF650 reads the recorded frames from it; destructor 3DEC70 gives the reference back")]
    public nint ReplayData;

    /// <summary>Seconds until the next recorded frame is used</summary>
    [FieldOffset(0x108)]
    [Source("3DF650 sets it from the recorded frame; 3DF190 counts it down and takes the next frame at 0")]
    public float FrameTimeRemaining;

    /// <summary>True once the replay has come to its end</summary>
    [FieldOffset(0x10C)]
    [Source("3DF190 sets it when the last frame or Duration is reached")]
    public bool IsFinished;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x10D)]
    public byte Unk_10D;

    /// <summary>Seconds the replay has run</summary>
    [FieldOffset(0x110)]
    [Source("3DF190 adds the frame time and compares it with Duration")]
    public float ElapsedTime;

    /// <summary>Length of the replay in seconds</summary>
    [FieldOffset(0x114)]
    [Source("3DF190 ends the replay when ElapsedTime reaches it and starts fading a second before")]
    public float Duration;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::ReplayManipulator+120); returned by 3DEF20 virtual CS::ReplayManipulator[198]; copied to another object.</summary>
    [FieldOffset(0x120)]
    public Vector4 Unk_120;

    /// <summary>Not named yet. Seen: set to the result of 4E9A10; returned by 3DEFB0 virtual CS::ReplayManipulator[190]; set to 0.</summary>
    [FieldOffset(0x130)]
    public byte Unk_130;

    /// <summary>True while the replay runs</summary>
    [FieldOffset(0x132)]
    [Source("3DEE00 sets it, 3DEEC0 clears it; 3DF190 does nothing without it")]
    public bool IsPlaying;

    /// <summary>Not named yet. Seen: set to a new object of 250h bytes; passed as rcx to 4E99E0; passed as rdx to 423210.</summary>
    [FieldOffset(0x138)]
    public ReplayManipulator_138* Unk_138;

    [FieldOffset(0x140)]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char* NetPackingVector_BehaviorStateSyncInfo_unsigned_char;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0; set to 100h.</summary>
    [FieldOffset(0x14C)]
    public byte Unk_14C;

    /// <summary>True until the first recorded frame was applied</summary>
    [FieldOffset(0x14E)]
    [Source("constructor 3DEAA0 sets it; 3DF190 applies the current frame once and clears it")]
    public bool IsFirstFrame;
}
