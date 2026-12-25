using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ReplayManipulator. Moves a character along a recorded replay, such as a bloodstain ghost</summary>
[GameClass("CS::ReplayManipulator", Vtable = 0x2C0ABF8, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct ReplayManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Position the character should be at</summary>
    [FieldOffset(0xC0)]
    [Source("3BE050 sets it from the recorded frame; 3BDAC0 moves the owner towards it")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character should have, in radians</summary>
    [FieldOffset(0xD0)]
    [Source("3BE050 sets it from the recorded frame; 3BDAC0 turns the owner towards it")]
    public Vector4 TargetRotation;

    /// <summary>Movement per second towards the target position</summary>
    [FieldOffset(0xE0)]
    [Source("3BE050 divides the way left by the time of the frame; 3BDAC0 multiplies it by the frame time")]
    public Vector4 MoveVelocity;

    /// <summary>Turn per second towards the target rotation</summary>
    [FieldOffset(0xF0)]
    [Source("3BE050 sets it; 3BDAC0 multiplies it by the frame time")]
    public Vector4 TurnVelocity;

    /// <summary>The recording that is played</summary>
    [FieldOffset(0x100)]
    [Source("3BE050 reads the recorded frames from it; destructor 3BD560 gives the reference back")]
    public nint ReplayData;

    /// <summary>Seconds until the next recorded frame is used</summary>
    [FieldOffset(0x108)]
    [Source("3BE050 sets it from the recorded frame; 3BDAC0 counts it down and takes the next frame at 0")]
    public float FrameTimeRemaining;

    /// <summary>True once the replay has come to its end</summary>
    [FieldOffset(0x10C)]
    [Source("3BDAC0 sets it when the last frame or Duration is reached")]
    public bool IsFinished;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x10D)]
    public byte Unk_10D;

    /// <summary>Seconds the replay has run</summary>
    [FieldOffset(0x110)]
    [Source("3BDAC0 adds the frame time and compares it with Duration")]
    public float ElapsedTime;

    /// <summary>Length of the replay in seconds</summary>
    [FieldOffset(0x114)]
    [Source("3BDAC0 ends the replay when ElapsedTime reaches it")]
    public float Duration;

    [FieldOffset(0x120)]
    public Vector4 Unk_120;

    /// <summary>Not named yet. Seen: set to the result of 4F54A0; returned by 3BD800 virtual CS::ReplayManipulator[1A8]; set to 0.</summary>
    [FieldOffset(0x130)]
    public byte Unk_130;

    /// <summary>True while the replay runs</summary>
    [FieldOffset(0x132)]
    [Source("3BD660 sets it, 3BD670 clears it; 3BDAC0 does nothing without it")]
    public bool IsPlaying;

    /// <summary>Not named yet. Seen: set to a new object of 190h bytes; passed as rcx to 4F5460; passed as rcx to 4F54A0.</summary>
    [FieldOffset(0x138)]
    public ReplayManipulator_138* Unk_138;

    [FieldOffset(0x140)]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char* NetPackingVector_BehaviorStateSyncInfo_unsigned_char;

    /// <summary>Not named yet. Seen: tested for 0; set to 100h.</summary>
    [FieldOffset(0x14C)]
    public byte Unk_14C;

    /// <summary>True until the first recorded frame was applied</summary>
    [FieldOffset(0x14E)]
    [Source("constructor 3BD360 sets it; 3BDAC0 applies the current frame once and clears it")]
    public bool IsFirstFrame;
}
