using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PadManipulator. Moves a character by the controller of the player</summary>
[GameClass("NS_SPRJ::PadManipulator", Vtable = 0x29D4B30, Size = 0x450)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x450)]
public unsafe struct PadManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Movement stick at the last movement update; sideways first, forward third</summary>
    [FieldOffset(0x340)]
    [Source("7F0F50 and 7F1710 store the new stick; 7F0A70 compares the stick with it afterwards")]
    public Vector4 LastMoveStick;

    /// <summary>Message that tells other players where the character is and what it does. A leftover of multiplayer.</summary>
    [FieldOffset(0x350)]
    [Source("7EEB50 fills it (debug text says regular pad sync data) and sends it with 8DA080")]
    public PadSyncData* PadSyncData;

    /// <summary>Second, smaller message for other players. A leftover of multiplayer.</summary>
    [FieldOffset(0x358)]
    [Source("7EEB50 fills it and sends it with 8D93C0")]
    public StateSyncData* StateSyncData;

    /// <summary>Frames until the next message to other players</summary>
    [FieldOffset(0x360)]
    [Source("7EEB50 counts it down and sets it again from ChrSync.FrameSkipCount (96F8A0)")]
    public int SyncSkipFrames;

    /// <summary>True while the movement stick is let go</summary>
    [FieldOffset(0x364)]
    [Source("7F01F0 sets it while the stick is below 0.2 and clears it with the first push")]
    public bool IsStickNeutral;

    /// <summary>How long the dodge and dash button is held, in seconds. Longer than 0.4 is a dash.</summary>
    [FieldOffset(0x368)]
    [Source("7F1B70 adds the frame time while the dodge button is held and clears it on release; a dodge needs a release before 0.4")]
    public float DodgeHoldTime;

    /// <summary>Forward axis of the movement stick over the last frames</summary>
    [FieldOffset(0x36C)]
    [Source("7F1B70 writes the forward axis at HistoryIndex, 0 when the other axis is larger")]
    public fixed float StickForwardHistory[20];

    /// <summary>Sideways axis of the movement stick over the last frames</summary>
    [FieldOffset(0x3BC)]
    [Source("7F1B70 writes the sideways axis at HistoryIndex, 0 when the other axis is larger")]
    public fixed float StickSidewaysHistory[20];

    /// <summary>Entry of the two histories that was written last</summary>
    [FieldOffset(0x40C)]
    [Source("7F1B70 moves it on by one and starts again at the length set in the debug menu")]
    public int HistoryIndex;

    /// <summary>How long the movement stick has been pushed, in seconds</summary>
    [FieldOffset(0x410)]
    [Source("7F01F0 clears it when the stick leaves the centre and adds the frame time; a push within 0.06 is stored as a flick")]
    public float StickPushTime;

    /// <summary>Direction the movement stick counts from, in radians</summary>
    [FieldOffset(0x420)]
    [Source("7F0F50 copies the second angle of the camera direction and turns the stick by it")]
    public float MoveBaseYaw;

    /// <summary>True to take MoveBaseYaw from the camera again. Only matters with a debug option that is off.</summary>
    [FieldOffset(0x424)]
    [Source("virtual 38 (7EEAE0) sets it; 7F0F50 sets it when the camera stick is used, the movement stick rests or the turn passes 60 degrees")]
    public bool IsMoveBaseUpdateRequested;

    /// <summary>Direction at the time MoveBaseYaw was taken, in radians. Only matters with a debug option that is off.</summary>
    [FieldOffset(0x428)]
    [Source("7F0F50 stores the yaw here with a new MoveBaseYaw and measures the 60 degrees from it")]
    public float MoveBaseStartYaw;

    /// <summary>Seconds until a back step starts even if the button is still held</summary>
    [FieldOffset(0x42C)]
    [Source("7F1B70 sets 0.12 and counts it down; debug text backStepTime")]
    public float BackStepDelay;

    /// <summary>True from a dodge press with the stick centred until the back step starts</summary>
    [FieldOffset(0x430)]
    [Source("7F1B70 sets it when the dodge button comes with the stick centred and asks for the back step on release or once BackStepDelay is over")]
    public bool IsBackStepArmed;

    /// <summary>True from a dodge press until it became a dodge or the button is released</summary>
    [FieldOffset(0x431)]
    [Source("7F1B70 sets it when the dodge button comes, and asks for the dodge (logged as rolling) if it is released in time")]
    public bool IsRollArmed;

    /// <summary>True after a back step until the dodge button is released</summary>
    [FieldOffset(0x432)]
    [Source("7F1B70 sets it with the back step and clears it when the button is up; debug text says back step done")]
    public bool HasBackStepped;

    /// <summary>True if the buttons were ignored in the last frame</summary>
    [FieldOffset(0x433)]
    [Source("7EF960 stores whether menus or talk block the buttons, and clears the action requests when it was set before")]
    public bool WasInputBlocked;

    /// <summary>How long the movement stick has been pushed without a rest, in seconds, in whatever direction</summary>
    [FieldOffset(0x434)]
    [Source("7EF960 adds the frame time while IsStickPushed is set and clears it otherwise")]
    public float StickHeldTime;

    /// <summary>True while the movement stick is pushed. Meant to be true only while it stays in about the same direction, but the check never fails in this game.</summary>
    [FieldOffset(0x438)]
    [Source("7F0A70 sets it when the length of the stick is not 0 and it points within 45 degrees of LastMoveStick; 7F0F50 and 7F1710 have already stored the same stick there, so the angle is always 0")]
    public bool IsStickPushed;

    /// <summary>True for the manipulator that moves any character for debugging</summary>
    [FieldOffset(0x439)]
    [Source("A52B80 sets it on the pad manipulator of the debug character manager; 7F0A70 and 7F1B70 then leave the camera out")]
    public bool IsDebugManipulator;

    /// <summary>Angle between the direction to the locked-on target and the stick, in radians; 0 without a lock-on</summary>
    [FieldOffset(0x43C)]
    [Source("7F0A70 clears it each update; the locked-on movement 7F1710 stores the angle between the target and the stick; virtual 168 (7EDFF0) returns it")]
    public float LockOnStickYaw;
}
