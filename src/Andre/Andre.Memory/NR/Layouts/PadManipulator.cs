using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PadManipulator. Turns the player's buttons and sticks into movement and requested actions</summary>
[GameClass("CS::PadManipulator", Vtable = 0x2C0A628, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct PadManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Movement stick at the last movement update; sideways first, forward third</summary>
    [FieldOffset(0xC0)]
    [Source("3B8980 and 3B9470 store the stick here with the forward axis in the third number; 3B8160 compares the new stick with it")]
    public Vector4 LastMoveStick;

    /// <summary>Movement stick when a roll was last asked for</summary>
    [FieldOffset(0xD0)]
    [Source("3B9A90 stores the stick here when action 19 is newly asked for (3E9730), which 3B9C30 logs as rolling")]
    public Vector4 RollStick;

    /// <summary>Movement stick when action 6 was last asked for</summary>
    [FieldOffset(0xE0)]
    [Source("3B9A90 stores the stick here when action 6 is newly asked for (3E96F0); 3B50D0 turns it into an angle")]
    public Vector4 StickAtAction6;

    /// <summary>Movement stick when attack action 3 was last asked for</summary>
    [FieldOffset(0xF0)]
    [Source("3B9A90 stores the stick here when action 3 is newly asked for (3E96B0); 3B50C0 turns it into an angle")]
    public Vector4 StickAtAttack3;

    /// <summary>How long the dodge and dash button has been held, in seconds</summary>
    [FieldOffset(0x100)]
    [Source("3B9C30 adds the frame time while button 13 is held and clears it on release; a roll needs a release before 0.4")]
    public float DodgeHoldTime;

    /// <summary>Forward axis of the movement stick over the last frames; only as many entries as the global count (6) are used</summary>
    [FieldOffset(0x104)]
    [Source("3B9C30 writes the forward axis at HistoryIndex, 0 when the other axis is larger")]
    public fixed float StickForwardHistory[20];

    /// <summary>Sideways axis of the movement stick over the last frames; used like StickForwardHistory</summary>
    [FieldOffset(0x154)]
    [Source("3B9C30 writes the sideways axis at HistoryIndex, 0 when the other axis is larger")]
    public fixed float StickSidewaysHistory[20];

    /// <summary>Entry of the two histories that was written last</summary>
    [FieldOffset(0x1A4)]
    [Source("3B9C30 raises it each frame and wraps it at the global count 398A57C, which is 6")]
    public int HistoryIndex;

    /// <summary>Direction the movement stick counts from, in radians</summary>
    [FieldOffset(0x1A8)]
    [Source("inferred: 3B8160 and 3B8980 copy the second angle at 60 here; 3B9C30 turns the stick by it while the byte at 1A9 of the object at 60 of the owner is set")]
    public float MoveBaseYaw;

    /// <summary>True from a dodge press with the stick centred until the button is released</summary>
    [FieldOffset(0x1AC)]
    [Source("3B9C30 sets it when button 14 comes with the stick centred, and asks for action 18 (logged as back step) on release")]
    public bool IsBackStepArmed;

    /// <summary>True from a dodge press until it became a roll or the button is released</summary>
    [FieldOffset(0x1AD)]
    [Source("3B9C30 sets it when button 14 comes, and asks for action 19 (logged as rolling) if button 13 is released in time")]
    public bool IsRollArmed;

    /// <summary>How long the movement stick has been held in one direction, in seconds</summary>
    [FieldOffset(0x1B0)]
    [Source("3B6FC0 adds the frame time while IsStickSteady is set and clears it otherwise")]
    public float SameDirectionTime;

    /// <summary>True while the movement stick is held in about the same direction</summary>
    [FieldOffset(0x1B4)]
    [Source("3B8160 sets it when the stick is moved and points within 45 degrees of LastMoveStick")]
    public bool IsStickSteady;

    /// <summary>1 once the dodge button was released, so that a new press counts; else 0</summary>
    [FieldOffset(0x1B8)]
    [Source("3B6FC0 sets 1 once button 13 is up, and only then asks for action 33 when it is pressed; back to 0 when that state ends")]
    public int HasReleasedDodge;

    /// <summary>Gesture to start on the next update; -1 for none</summary>
    [FieldOffset(0x1BC)]
    [Source("3B6FC0 looks the row of GestureParam up, asks for action 23 with it and sets -1 again")]
    public int GestureParamId;

    /// <summary>True while buttons ask for no actions</summary>
    [FieldOffset(0x1C0)]
    [Source("3B6FC0 makes it from debug switches and module states and then skips the buttons; 3B7F70 returns at once")]
    public bool IsActionInputDisabled;

    /// <summary>True while the movement stick is ignored</summary>
    [FieldOffset(0x1C1)]
    [Source("3B6FC0 makes it the same way and then sets no movement in place of calling 3B9C30")]
    public bool IsMoveInputDisabled;

    /// <summary>True while no item can be used</summary>
    [FieldOffset(0x1C2)]
    [Source("3B6FC0 makes it the same way, disables action 7 with it and skips the item use asked for by the menu")]
    public bool IsItemUseDisabled;

    /// <summary>
    /// Bit 0: IsAttack0Blocked. True while the button of attack action 0 belongs to a combination (3B6FC0 sets it (mask 01) while button 7 is held in a button combination (F71800), and disables action 0 on the next update)<br/>
    /// Bit 1: IsAttack1Blocked. True while the button of attack action 1 belongs to a combination (3B6FC0 sets it (mask 02) while button 8 is held in a button combination (F71800), and disables action 1 on the next update)<br/>
    /// Bit 2: IsAttack2Blocked. True while the button of attack action 2 belongs to a combination (3B6FC0 sets it (mask 04) while button 9 is held in a button combination (F71800), and disables action 2 on the next update)<br/>
    /// Bit 3: IsAttack3Blocked. True while the button of attack action 3 belongs to a combination (3B6FC0 sets it (mask 08) while button 10 is held in a button combination (F71800), and disables action 3 on the next update)<br/>
    /// </summary>
    [FieldOffset(0x1C3)]
    public byte Flags_1C3;
    public readonly bool IsAttack0Blocked => (Flags_1C3 >> 0 & 1) != 0;
    public readonly bool IsAttack1Blocked => (Flags_1C3 >> 1 & 1) != 0;
    public readonly bool IsAttack2Blocked => (Flags_1C3 >> 2 & 1) != 0;
    public readonly bool IsAttack3Blocked => (Flags_1C3 >> 3 & 1) != 0;

    /// <summary>True once the player has not moved for too long</summary>
    [FieldOffset(0x1C4)]
    [Source("3BA240 sets it when UncontrolledTime passes GameSystemCommonParam.uncontrolledMoveThresholdTime; 3B6570 returns it")]
    public bool IsUncontrolled;

    /// <summary>True once the warning about not moving was shown</summary>
    [FieldOffset(0x1C5)]
    [Source("3BA240 sets it after showing message 1700 at uncontrolledMoveWarningTime, and clears it on movement")]
    public bool IsIdleWarningShown;

    /// <summary>How long the player has not moved, in seconds</summary>
    [FieldOffset(0x1C8)]
    [Source("3BA240 adds the frame time while the movement is below 0.01 and clears it otherwise")]
    public float UncontrolledTime;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1CC)]
    public ushort Unk_1CC;

    /// <summary>Not named yet. Seen: mulss 0.0175f; set to 0.</summary>
    [FieldOffset(0x1D0)]
    public float Unk_1D0;

    [FieldOffset(0x1D4)]
    public float Unk_1D4;

    /// <summary>Debug: draws the direction of the last roll</summary>
    [FieldOffset(0x1D9)]
    [Source("3B56D0 draws the direction of RollStick only while it is set")]
    public bool IsRollStickDrawn;
}
