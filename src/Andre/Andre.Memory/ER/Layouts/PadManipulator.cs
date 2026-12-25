using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PadManipulator</summary>
[GameClass("CS::PadManipulator", Vtable = 0x2A30798, Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct PadManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Movement stick at the last movement update; sideways first, forward third</summary>
    [FieldOffset(0xC0)]
    [Source("3DC390 compares the new stick with it and then stores the new one")]
    public Vector4 LastMoveStick;

    /// <summary>Movement stick when a roll was last asked for</summary>
    [FieldOffset(0xD0)]
    [Source("3DD300 stores the stick here when action 17 is newly asked for (407FF0), which 3DD4E0 logs as rolling")]
    public Vector4 RollStick;

    /// <summary>Movement stick when action 6 was last asked for</summary>
    [FieldOffset(0xE0)]
    [Source("3DD300 stores the stick here when action 6 is newly asked for (407FB0)")]
    public Vector4 StickAtAction6;

    /// <summary>Movement stick when attack action 3 was last asked for</summary>
    [FieldOffset(0xF0)]
    [Source("3DD300 stores the stick here when action 3 is newly asked for (407F70); 3D8D00 turns it into an angle")]
    public Vector4 StickAtAttack3;

    /// <summary>Not named yet. Seen: set to a new object of 250h bytes; passed as r8 to 423E20; passed as rdx to 4EA440.</summary>
    [FieldOffset(0x100)]
    public PadManipulator_100* Unk_100;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as rcx to 4EA440; tested for 0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char* NetPackingVector_BehaviorStateSyncInfo_unsigned_char;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as rcx to 4EB920; tested for 0.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>How long the dodge and dash button is held, in seconds</summary>
    [FieldOffset(0x120)]
    [Source("3DD4E0 adds the frame time while button 12 is held and clears it on release; a roll needs a release before 0.4")]
    public float DodgeHoldTime;

    /// <summary>Forward axis of the movement stick over the last frames</summary>
    [FieldOffset(0x124)]
    [Source("3DD4E0 writes the forward axis at HistoryIndex, 0 when the other axis is larger")]
    public fixed float StickForwardHistory[20];

    /// <summary>Sideways axis of the movement stick over the last frames</summary>
    [FieldOffset(0x174)]
    [Source("3DD4E0 writes the sideways axis at HistoryIndex, 0 when the other axis is larger")]
    public fixed float StickSidewaysHistory[20];

    /// <summary>Entry of the two histories that was written last</summary>
    [FieldOffset(0x1C4)]
    [Source("3DD4E0 moves it on by one and stores the stick in the arrays at 124 and 174 with it")]
    public int HistoryIndex;

    /// <summary>Direction the movement stick counts from, in radians</summary>
    [FieldOffset(0x1C8)]
    [Source("3DC390 copies the second angle at 60 here on every way through; 3DD4E0 turns the stick by it")]
    public float MoveBaseYaw;

    /// <summary>Seconds until a back step starts even if the button is still held</summary>
    [FieldOffset(0x1CC)]
    [Source("3DD4E0 sets it to 0.12 with IsBackStepArmed and counts it down; the back step waits for it only while button 12 is still held")]
    public float BackStepDelay;

    /// <summary>True from a dodge press with the stick centred until the back step starts or BackStepDelay is over</summary>
    [FieldOffset(0x1D0)]
    [Source("3DD4E0 sets it when button 13 comes with the stick centred, and asks for action 16 (logged as back step) on release or once BackStepDelay is over")]
    public bool IsBackStepArmed;

    /// <summary>True from a dodge press until it became a roll or the button is released</summary>
    [FieldOffset(0x1D1)]
    [Source("3DD4E0 sets it when button 13 comes, and asks for action 17 (logged as rolling) if button 12 is released in time")]
    public bool IsRollArmed;

    /// <summary>How long the movement stick has been held in one direction, in seconds</summary>
    [FieldOffset(0x1D4)]
    [Source("3DAA90 adds the frame time while IsStickSteady is set and clears it otherwise")]
    public float SameDirectionTime;

    /// <summary>True while the movement stick is held in about the same direction</summary>
    [FieldOffset(0x1D8)]
    [Source("3DC170 sets it when the stick is moved and points within 45 degrees of LastMoveStick")]
    public bool IsStickSteady;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1D9)]
    public byte Unk_1D9;

    /// <summary>1 once the dodge button was released, so that a new press counts</summary>
    [FieldOffset(0x1DC)]
    [Source("3DD060 sets 1 once button 12 is up, and only then asks for action 31 when it is pressed; back to 0 when that state ends")]
    public int HasReleasedDodge;

    /// <summary>Gesture to start on the next update; -1 for none</summary>
    [FieldOffset(0x1E0)]
    [Source("3DB650 looks the row of GestureParam up, asks for action 21 with it and sets -1 again")]
    public int GestureParamId;

    /// <summary>True while buttons ask for no actions</summary>
    [FieldOffset(0x1E4)]
    [Source("3DB9E0 returns at once while it is set, before it reads the buttons")]
    public bool IsActionInputDisabled;

    /// <summary>True while the movement stick is ignored</summary>
    [FieldOffset(0x1E5)]
    [Source("3DAA90 makes it from debug switches and module states and then sets no movement in place of calling 3DD4E0")]
    public bool IsMoveInputDisabled;

    /// <summary>True while no item can be used</summary>
    [FieldOffset(0x1E6)]
    [Source("3DAA90 makes it from state info 319 and module states and then skips action 7 and the item use asked for by the menu")]
    public bool IsItemUseDisabled;

    /// <summary>True once the player has moved for the first time</summary>
    [FieldOffset(0x1E7)]
    [Source("3DDD00 sets it at the first movement of at least 0.01 and does nothing once it is set; virtual 138 returns it")]
    public bool HasMoved;

    /// <summary>True if the player did not move for too long at the start</summary>
    [FieldOffset(0x1E8)]
    [Source("3DDD00 sets it when FirstMoveWait passes GameSystemCommonParam.uncontrolledMoveThresholdTime")]
    public bool IsFirstMoveLate;

    /// <summary>How long it took until the first movement, in seconds</summary>
    [FieldOffset(0x1EC)]
    [Source("3DDD00 adds the frame time until HasMoved is set")]
    public float FirstMoveWait;

    /// <summary>True while the time without movement is measured</summary>
    [FieldOffset(0x1F0)]
    [Source("virtual 148 (3D9D70) sets it and clears MoveWait; 3DDC30 clears it at the next movement of at least 0.01")]
    public bool IsWaitingForMove;

    /// <summary>True if the player did not move for too long</summary>
    [FieldOffset(0x1F1)]
    [Source("3DDC30 sets it when UncontrolledTime passes GameSystemCommonParam.uncontrolledMoveThresholdTime")]
    public bool IsUncontrolled;

    /// <summary>How long the player has not moved since the wait began, in seconds</summary>
    [FieldOffset(0x1F4)]
    [Source("3DDC30 adds the frame time while IsWaitingForMove is set, and clears it on movement")]
    public float UncontrolledTime;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1F8)]
    public ushort Unk_1F8;

    /// <summary>Not named yet. Seen: mulss 0.0175f; set to 0.</summary>
    [FieldOffset(0x1FC)]
    public float Unk_1FC;

    [FieldOffset(0x200)]
    public float Unk_200;
}
