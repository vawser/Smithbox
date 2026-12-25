using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::PadManipulator. Turns the player's buttons and sticks into movement and requested actions</summary>
[GameClass("CS::PadManipulator", Vtable = 0x37E0688, Size = 0x480)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x480)]
public unsafe struct PadManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Movement stick at the last movement update; sideways first, forward third; forward is negative</summary>
    [FieldOffset(0x1A0)]
    [Source("724B20 and 725760 store the stick here, or zero while movement input is not accepted")]
    public Vector4 LastMoveStick;

    /// <summary>Movement asked for in the last update, after rounding of the angle</summary>
    [FieldOffset(0x1B0)]
    [Source("724B20 stores the stick turned to the nearest step of TentativePlayerParam.MoveNotchAngleDeg, or the forced movement; 725760 does the same without the steps")]
    public Vector4 MoveDirection;

    /// <summary>Movement of the update before</summary>
    [FieldOffset(0x1C0)]
    [Source("721480 copies the movement at E0 here at the end of every update; 723200 compares both")]
    public Vector4 LastMoveVector;

    /// <summary>Regular message with the state of the character for other players</summary>
    [FieldOffset(0x1D0)]
    [Source("constructor 71F490 makes it (40h bytes); 7205F0 fills it and sends it with 954330")]
    public PadSyncData* PadSyncData;

    /// <summary>Small message about a change of state</summary>
    [FieldOffset(0x1D8)]
    [Source("constructor 71F490 makes it (10h bytes); 7205F0 stores a changed number in it and sends it with 9542A0")]
    public StateSyncData* StateSyncData;

    /// <summary>Message with the behaviour states for other players</summary>
    [FieldOffset(0x1E0)]
    [Source("constructor 71F490 makes it; 7205F0 hands it the behaviour states and sends them with 9543B0")]
    public nint BehaviorSyncData;

    /// <summary>Message with the voice chat state for other players</summary>
    [FieldOffset(0x1E8)]
    [Source("constructor 71F490 makes it (2 bytes); 7205F0 calls 954B50, which asks the voice chat manager")]
    public nint VoiceSyncData;

    /// <summary>Message with the position of the target and the targeted player, for other players</summary>
    [FieldOffset(0x1F0)]
    [Source("constructor 71F490 makes it (18h bytes); 7205F0 packs the target position and the target's player number into it with 954D40 and sends it with 9542C0")]
    public PositionSyncData* PositionSyncData;

    /// <summary>The network object the messages go through</summary>
    [FieldOffset(0x1F8)]
    [Source("7205F0 passes it to every other message it sends, which goes out through the object at 18 of it")]
    public nint SessionSender;

    /// <summary>Time since PadSyncData was sent, in seconds</summary>
    [FieldOffset(0x200)]
    [Source("7205F0 adds the frame time and takes the send interval of 1/30 or 1/60 second off when PadSyncData is due")]
    public float PadSyncTime;

    /// <summary>Time since StateSyncData was sent, in seconds</summary>
    [FieldOffset(0x204)]
    [Source("7205F0 adds the frame time; StateSyncData is sent after 0.1 at the earliest")]
    public float StateSyncTime;

    /// <summary>Time since StateSyncData was sent, for the repeat, in seconds</summary>
    [FieldOffset(0x208)]
    [Source("7205F0 adds the frame time and sends StateSyncData unchanged once it reaches 1; cleared together with StateSyncTime")]
    public float StateSyncIdleTime;

    /// <summary>Time since the damage state was sent, in seconds</summary>
    [FieldOffset(0x20C)]
    [Source("7205F0 adds the frame time; the state of the damage module is sent after 0.1 at the earliest")]
    public float DamageSyncTime;

    /// <summary>Time since the damage state was sent, for the repeat, in seconds</summary>
    [FieldOffset(0x210)]
    [Source("7205F0 adds the frame time and compares it with 1.2; cleared together with DamageSyncTime")]
    public float DamageSyncIdleTime;

    /// <summary>Time since the state of the second pulse armor was sent, in seconds</summary>
    [FieldOffset(0x214)]
    [Source("7205F0 adds the frame time; the state of the module StayPa is sent after 0.1 at the earliest")]
    public float StayPaSyncTime;

    /// <summary>Time since that message, for the repeat, in seconds</summary>
    [FieldOffset(0x218)]
    [Source("7205F0 adds the frame time and repeats the message after 0.5 while that pulse armor runs")]
    public float StayPaSyncIdleTime;

    /// <summary>Time since the state of the pulse armor was sent, in seconds</summary>
    [FieldOffset(0x21C)]
    [Source("7205F0 adds the frame time; the state of the module Pa is sent after 0.1 at the earliest")]
    public float PaSyncTime;

    /// <summary>Time since that message, for the repeat, in seconds</summary>
    [FieldOffset(0x220)]
    [Source("7205F0 adds the frame time and repeats the message after 0.5 while the pulse armor runs")]
    public float PaSyncIdleTime;

    /// <summary>Time since BehaviorSyncData was sent, in seconds</summary>
    [FieldOffset(0x224)]
    [Source("7205F0 sends the behaviour states again once it is over 0.5 and clears it with every such message")]
    public float BehaviorSyncTime;

    /// <summary>Time since that message was sent, in seconds</summary>
    [FieldOffset(0x228)]
    [Source("7205F0 sends message 18h with 14E6180 once it is over 3, then clears it")]
    public float Message18Time;

    /// <summary>Time since the lock-on state was sent, in seconds</summary>
    [FieldOffset(0x22C)]
    [Source("7205F0 sends message 19h with 14E5E20 once it is over 1 or the lock state changed, then clears it")]
    public float LockSyncTime;

    /// <summary>Clock sent with PadSyncData, in seconds</summary>
    [FieldOffset(0x230)]
    [Source("7205F0 adds the frame time, starts again from 0 at 999 and stores it in PadSyncData")]
    public float PadSyncClock;

    /// <summary>Time since that message was sent, in seconds; only runs during Message48TotalTime</summary>
    [FieldOffset(0x234)]
    [Source("7205F0 sends message 48h with 14E61A0 each time it reaches 1")]
    public float Message48Time;

    /// <summary>Time over which message 48h is sent, in seconds</summary>
    [FieldOffset(0x238)]
    [Source("7205F0 adds the frame time until it passes 30, then stops message 48h")]
    public float Message48TotalTime;

    /// <summary>Number of players in the session that target this character</summary>
    [FieldOffset(0x23C)]
    [Source("7205F0 counts in every update the players of the session whose target handle (virtual 6B8 of PlayerIns) is this character; virtual 1A8 (720360) returns it")]
    public int TargetedByPlayerCount;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::PadManipulator+258); compared with TentativePlayerParam.PadHoldTimeSec; passed as xmm0 to 765A60.</summary>
    [FieldOffset(0x258)]
    public float Unk_258;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 721340; set to 0.</summary>
    [FieldOffset(0x25C)]
    public ushort Unk_25C;

    /// <summary>Forward axis of the movement stick over the last frames; only the first 6 entries are used</summary>
    [FieldOffset(0x260)]
    [Source("7222C0 stores the stick from 11958F0 at HistoryIndex, 0 when the other axis is larger; it reads the last 6 back for the forward part of a direction")]
    public fixed float StickForwardHistory[20];

    /// <summary>Sideways axis of the movement stick over the last frames; only the first 6 entries are used</summary>
    [FieldOffset(0x2B0)]
    [Source("7222C0 stores the stick from 1195980 at HistoryIndex, 0 when the other axis is larger; it reads the last 6 back for the sideways part of a direction")]
    public fixed float StickSidewaysHistory[20];

    /// <summary>Entry of the two histories that was written last</summary>
    [FieldOffset(0x300)]
    [Source("7222C0 moves it on by one, back to 0 after 6 frames, and stores the stick in the arrays at 260 and 2B0 with it")]
    public int HistoryIndex;

    /// <summary>Watches two buttons and which of them was pressed last</summary>
    [FieldOffset(0x310)]
    [Source("723200 updates it with 7213C0 and asks for action 2Eh or 0 by its result")]
    public ButtonPair ButtonPair;

    /// <summary>Watches two buttons</summary>
    [FieldOffset(0x319)]
    [Source("723200 updates it with 7213C0 and asks for action FABh or for 3 and 4 by its result")]
    public ButtonPair ButtonPair2;

    /// <summary>Fire button of weapon slot 0 with the button that turns it into a reload</summary>
    [FieldOffset(0x322)]
    [Source("723200 updates it with 7213C0; action 1Eh is asked for when the second button was held first")]
    public ButtonPair Weapon0ReloadPair;

    /// <summary>The same for weapon slot 1</summary>
    [FieldOffset(0x32B)]
    [Source("723200 updates it with 7213C0, as Weapon0ReloadPair")]
    public ButtonPair Weapon1ReloadPair;

    /// <summary>The same for weapon slot 2</summary>
    [FieldOffset(0x334)]
    [Source("723200 updates it with 7213C0, as Weapon0ReloadPair")]
    public ButtonPair Weapon2ReloadPair;

    /// <summary>The same for weapon slot 3</summary>
    [FieldOffset(0x33D)]
    [Source("723200 updates it with 7213C0, as Weapon0ReloadPair")]
    public ButtonPair Weapon3ReloadPair;

    /// <summary>Fire button of weapon slot 0 with the button that gives it another meaning</summary>
    [FieldOffset(0x346)]
    [Source("723200 updates it with 7213C0; action FA1h is asked for in place of the shot when the second button was held first")]
    public ButtonPair Weapon0ModifierPair;

    /// <summary>The same for weapon slot 1</summary>
    [FieldOffset(0x34F)]
    [Source("723200 updates it with 7213C0, as Weapon0ModifierPair")]
    public ButtonPair Weapon1ModifierPair;

    /// <summary>The same for weapon slot 2</summary>
    [FieldOffset(0x358)]
    [Source("723200 updates it with 7213C0, as Weapon0ModifierPair")]
    public ButtonPair Weapon2ModifierPair;

    /// <summary>The same for weapon slot 3</summary>
    [FieldOffset(0x361)]
    [Source("723200 updates it with 7213C0, as Weapon0ModifierPair")]
    public ButtonPair Weapon3ModifierPair;

    /// <summary>Frames until the buttons ask for actions</summary>
    [FieldOffset(0x36C)]
    [Source("constructor 71F490 sets 2; 723200 lowers it and reads no buttons for actions while it is above 0; the player object can hold it at 2")]
    public int ActionInputDelay;

    /// <summary>Position the player aims at</summary>
    [FieldOffset(0x370)]
    [Source("724660 takes the point on the line of sight of the camera at the camera's own distance; virtual F0 (720250) returns it")]
    public Vector4 AimPosition;

    /// <summary>AimPosition of the update before</summary>
    [FieldOffset(0x380)]
    [Source("724660 copies AimPosition here before it stores the new one; virtual F8 (720340) returns it")]
    public Vector4 LastAimPosition;

    /// <summary>Allocator of the list at 3B8</summary>
    [FieldOffset(0x3B0)]
    [Source("virtual 1B0 (71FB60) passes it as the head of the vector")]
    public nint PendingBytesAllocator;

    /// <summary>Numbers of one byte each that are to be sent to the other players in the next update</summary>
    [FieldOffset(0x3B8)]
    [Source("virtual 1B0 (71FB60) adds a byte while there are fewer than 32; 7205F0 sends each of them with 14E6830 and empties the list")]
    public nint PendingBytesBegin;

    /// <summary>End of the entries in PendingBytesBegin</summary>
    [FieldOffset(0x3C0)]
    [Source("virtual 1B0 (71FB60) writes the new byte here and raises it by 1")]
    public nint PendingBytesEnd;

    /// <summary>End of the memory of PendingBytesBegin</summary>
    [FieldOffset(0x3C8)]
    [Source("virtual 1B0 (71FB60) enlarges the list when the end reaches it")]
    public nint PendingBytesCapacityEnd;

    /// <summary>True once AimHitPosition was made in this update</summary>
    [FieldOffset(0x3D0)]
    [Source("71FD30 makes AimHitPosition only while it is clear and then sets it; 724660 clears it every update")]
    public bool IsAimHitChecked;

    /// <summary>First solid point on the way to AimPosition</summary>
    [FieldOffset(0x3E0)]
    [Source("71FD30 casts a ray to AimPosition and stores the hit, or AimPosition if there was none")]
    public Vector4 AimHitPosition;

    /// <summary>Direction the movement stick counts from, in radians</summary>
    [FieldOffset(0x3F0)]
    [Source("724B20 takes the yaw at C4, or that toward another character in a special case, and turns the stick by it; 7222C0 reads it too")]
    public float MoveBaseYaw;

    /// <summary>True when the direction is to be taken again; only used in a debug mode</summary>
    [FieldOffset(0x3F4)]
    [Source("724B20 takes a new MoveBaseYaw only while it is set, in a debug mode; set again after a turn of 60 degrees, when the stick is let go or when the camera is turned")]
    public bool IsMoveBaseOutdated;

    /// <summary>Direction wanted when MoveBaseYaw was taken, in radians; only used in a debug mode</summary>
    [FieldOffset(0x3F8)]
    [Source("724B20 stores the yaw at the time MoveBaseYaw was taken and compares the later yaw with it")]
    public float MoveBaseStartYaw;

    /// <summary>True while the AC turns to face its target</summary>
    [FieldOffset(0x402)]
    [Source("725760 sets it when the target is outside the LookTarget angles of TentativePlayerParam and then uses the AtTurning ones until it is inside them")]
    public bool IsTurningToTarget;

    /// <summary>Not named yet. Seen: returned by 720540 virtual CS::PadManipulator[218].</summary>
    [FieldOffset(0x403)]
    public byte Unk_403;

    /// <summary>Not named yet. Seen: returned by 720590 virtual CS::PadManipulator[220]; set to 0.</summary>
    [FieldOffset(0x404)]
    public byte Unk_404;

    /// <summary>inferred: true while the lock-on button is used for something else</summary>
    [FieldOffset(0x40C)]
    [Source("723200 sets it when it asks for action 3Ch because button 50h is pressed while button 9 is held, sets IgnoreLockButton of the lock-on manager with it, and clears it when button 9 is up; virtual 198 (720570) returns it")]
    public bool IsLockButtonTaken;

    /// <summary>True while one of the fire buttons is held</summary>
    [FieldOffset(0x40D)]
    [Source("723200 sets it from the four fire buttons; a change to true is passed on to the action flags")]
    public bool IsFireButtonDown;

    /// <summary>True when PadSyncData may go out 60 times a second</summary>
    [FieldOffset(0x40E)]
    [Source("constructor 71F490 sets it with an interval of 1/60 second when at most 3 players are in the session; 7205F0 only then looks at the frame rate of the others")]
    public bool IsFastSync;

    /// <summary>True to match the send interval to the slowest player</summary>
    [FieldOffset(0x40F)]
    [Source("7205F0 picks the interval of 1/60 or 1/30 second from the frame times of the players only while it is set together with IsFastSync")]
    public bool IsSyncRateAdjusted;

    /// <summary>Lock-on state that was sent last</summary>
    [FieldOffset(0x410)]
    [Source("7205F0 compares the answer of the lock-on manager (C335F0) with it and sends the message when it changed")]
    public bool LastLockState;

    /// <summary>True to make no direction from the stick history; the game throws that direction away anyway</summary>
    [FieldOffset(0x411)]
    [Source("7222C0 makes no direction from the stick history while it is set")]
    public bool IsStickTurnDisabled;

    /// <summary>True while the character walks on its own</summary>
    [FieldOffset(0x412)]
    [Source("724B20 and 725760 replace the stick by ForcedMoveYaw and ForcedMoveAmount while it is set")]
    public bool IsMoveForced;

    /// <summary>Direction of the forced movement, in degrees</summary>
    [FieldOffset(0x414)]
    [Source("724B20 and 725760 turn the forced movement by it after changing it from degrees to radians")]
    public float ForcedMoveYaw;

    /// <summary>Strength of the forced movement, 1 as a stick at full tilt</summary>
    [FieldOffset(0x418)]
    [Source("724B20 and 725760 use it as the forward part of the forced movement")]
    public float ForcedMoveAmount;

    /// <summary>True to press buttons again and again, for tests</summary>
    [FieldOffset(0x41D)]
    [Source("721A60 does nothing without it")]
    public bool IsAutoPressOn;

    /// <summary>True to press action 15 in the test</summary>
    [FieldOffset(0x41E)]
    [Source("721A60 asks for action Fh with it")]
    public bool IsAutoPressAction15;

    /// <summary>True to press action 1 in the test</summary>
    [FieldOffset(0x41F)]
    [Source("721A60 asks for action 1 with it")]
    public bool IsAutoPressAction1;

    /// <summary>True to press action 23 in the test</summary>
    [FieldOffset(0x420)]
    [Source("721A60 asks for action 17h with it")]
    public bool IsAutoPressAction23;

    /// <summary>Seconds until the test presses the buttons again</summary>
    [FieldOffset(0x424)]
    [Source("721A60 counts it down and adds AutoPressInterval when it falls below 0")]
    public float AutoPressTimer;

    /// <summary>Seconds between two presses of the test</summary>
    [FieldOffset(0x428)]
    [Source("constructor 71F490 sets 5; 721A60 adds it to AutoPressTimer")]
    public float AutoPressInterval;

    /// <summary>Not named yet. Seen: returned by 1F39E7 virtual CS::PadManipulator[298]; set to 0.</summary>
    [FieldOffset(0x464)]
    public float Unk_464;
}
