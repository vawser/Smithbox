using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAiThink. Runs the AI of one character: goals, targets, movement, attacks and the values its Lua script keeps. Reached through ComManipulator.AiThink.</summary>
[GameClass("CS::CSAiThink", Size = 0xF0D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0D0)]
public unsafe struct CSAiThink
{
    /// <summary>Gives the AI its view of the character.</summary>
    [FieldOffset(0x0)]
    [Source("2C62F0 stores the ComManipulator's think owner")]
    public CSComThinkOwner* Owner;

    /// <summary>
    /// The object whose methods the Lua scripts call as ai.<br/>
    /// Points to a CS::CSAiFunc<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor allocates it with 2FC630 and hands it to every script call")]
    public nint ScriptApi;

    /// <summary>Index of the map block whose AI scripts are used.</summary>
    [FieldOffset(0x10)]
    [Source("2D62E0 copies it to CSWorldAiManager.ScriptBlockIndex to find the scripts")]
    public int ScriptBlockIndex;

    /// <summary>Map ID the AI was made for.</summary>
    [FieldOffset(0x14)]
    [Source("2C1520 uses it when the character gives no map")]
    public int MapId;

    /// <summary>The character's NpcParam row.</summary>
    [FieldOffset(0x18)]
    [Source("D44440 looks NpcParam up")]
    public nint NpcParamRow;

    [FieldOffset(0x20)]
    [Source("row ID beside NpcParamRow, -1 at first")]
    public int NpcParamId;

    [FieldOffset(0x28)]
    [Source("AI Lua GetNpcThinkParamID returns it")]
    public int NpcThinkParamId;

    /// <summary>The character's NpcThinkParam row; row 0 is used if the ID isn't found.</summary>
    [FieldOffset(0x30)]
    [Source("D45080 looks NpcThinkParam up")]
    public nint NpcThinkParamRow;

    /// <summary>The AI's logic script and its goals.</summary>
    [FieldOffset(0x40)]
    [Source("constructor 2D5950")]
    public AiGoalManager GoalManager;

    /// <summary>Interrupts of this frame, one bit for each INTERUPT number. Cleared after the scripts handled them.</summary>
    [FieldOffset(0x78)]
    [Source("AI Lua IsInterupt tests a bit of it")]
    public ulong Interrupts;

    /// <summary>Interrupts that stay on for some time.</summary>
    [FieldOffset(0x80)]
    [Source("2C8B30 adds it to Interrupts each frame, 2C6F90 clears it when TimedInterruptTime runs out")]
    public ulong TimedInterrupts;

    /// <summary>Seconds until TimedInterrupts is cleared.</summary>
    [FieldOffset(0x88)]
    [Source("2C6F90 counts it down")]
    public float TimedInterruptTime;

    /// <summary>Seconds left on each script timer.</summary>
    [FieldOffset(0x8C)]
    [Source("AI Lua GetTimer, SetTimer and IsFinishTimer; 2D4DD0 counts them down")]
    public fixed float Timers[16];

    /// <summary>First of the 128 timers that scripts name by a number.</summary>
    [FieldOffset(0xCC)]
    [Source("AI Lua StartIdTimer searches 128 entries of 12 bytes from here")]
    public AiIdTimer FirstIdTimer;

    /// <summary>Script values by index.</summary>
    [FieldOffset(0x6CC)]
    [Source("AI Lua GetNumber and SetNumber")]
    public fixed float Numbers[64];

    /// <summary>First of the 256 script values that are named by a string.</summary>
    [FieldOffset(0x7CC)]
    [Source("AI Lua SetStringIndexedNumber searches entries of 0x88 bytes from here")]
    public AiStringNumber FirstStringNumber;

    /// <summary>Entries used from FirstStringNumber on.</summary>
    [FieldOffset(0x8FCC)]
    [Source("303700 raises it when a new name is added")]
    public int StringNumberCount;

    /// <summary>Number of entries used in the script arrays that are named by a string.</summary>
    [FieldOffset(0xC3D0)]
    [Source("AI Lua SetStringIndexedArray searches this many entries of 0x90 bytes")]
    public long StringArrayCount;

    [FieldOffset(0xC3D8)]
    [Source("AI Lua IsForceBattleGoal, SetIsForceBattleGoal and ClearForceBattleGoal")]
    public bool IsForceBattleGoal;

    /// <summary>Point the character walks to. It's the character's own position when there is nothing to walk to.</summary>
    [FieldOffset(0xC3E0)]
    [Source("3D0260 moves the character from its position towards it")]
    public Vector4 MoveTargetPosition;

    /// <summary>Rotation the character turns to, in radians.</summary>
    [FieldOffset(0xC3F0)]
    [Source("2C6900 stores the character's own rotation, 2C6860 the one towards the turn target; 3D0260 turns the character by the difference")]
    public Vector4 TurnTargetRotation;

    [FieldOffset(0xC420)]
    [Source("AI Lua SetPassiveMoveModifier")]
    public float PassiveMoveModifier;

    /// <summary>0 when the scripts ask for no movement, 1 to move at half speed, 2 at full speed.</summary>
    [FieldOffset(0xC424)]
    [Source("AI Lua FollowPath and MoveToEventPoint set it, ClearMoveRequest clears it; 3D0260 moves only when it isn't 0 and halves the speed for 1")]
    public int MoveRequest;

    [FieldOffset(0xC42C)]
    [Source("AI Lua StartDash and EndDash; 3D00A0 requests the dash action from it")]
    public bool IsDashing;

    /// <summary>0 none, 1 stop flying, 2 start flying.</summary>
    [FieldOffset(0xC430)]
    [Source("AI Lua RequestChangeFlyState; 2C7600 applies and clears it")]
    public int FlyStateRequest;

    /// <summary>The attack the AI asked for and the one that runs.</summary>
    [FieldOffset(0xC438)]
    [Source("AI Lua SetAttackRequest and IsFinishAttack")]
    public AiAttackControl AttackControl;

    /// <summary>Requests that map events send to the AI.</summary>
    [FieldOffset(0xC45C)]
    [Source("AI Lua GetEventRequest")]
    public AiEventRequests EventRequests;

    /// <summary>Damage since the last frame.</summary>
    [FieldOffset(0xC474)]
    [Source("AI Lua GetDamageLastFrame; 2C50D0 adds the damage of each hit")]
    public float DamageLastFrame;

    /// <summary>Defense of the breakable object the character touches.</summary>
    [FieldOffset(0xC478)]
    [Source("AI Lua GetTouchBreakableObjectDefense")]
    public int TouchedObjectDefense;

    [FieldOffset(0xC47C)]
    [Source("AI Lua IsTouchBreakableObject")]
    public bool IsTouchingBreakableObject;

    /// <summary>Interrupts that are waiting for the next check.</summary>
    [FieldOffset(0xC480)]
    [Source("2DA1F0 turns its bytes into bits of Interrupts")]
    public AiInterruptSources InterruptSources;

    /// <summary>Raises an interrupt when a target leaves a distance or an angle.</summary>
    [FieldOffset(0xC628)]
    [Source("vtable of an embedded CS::CSAiThink+C628, whose own fields aren't traced")]
    public nint OutOfRangeWatcher;

    /// <summary>Gives the targeting system its view of the character.</summary>
    [FieldOffset(0xC938)]
    [Source("constructor 345550")]
    public CSAiTargetingSystemOwner TargetingSystemOwner;

    /// <summary>Finds and remembers the targets.</summary>
    [FieldOffset(0xC950)]
    [Source("constructor allocates 0x480 bytes, 33A290")]
    public CSTargetingSystem* TargetingSystem;

    /// <summary>The character itself as a target.</summary>
    [FieldOffset(0xC958)]
    [Source("2C2650 returns it as a target")]
    public SelfTarget SelfTarget;

    /// <summary>The character that ChrIns+218 names, as a target.</summary>
    [FieldOffset(0xC968)]
    [Source("2C62F0 fills it from the character handle in ChrIns+218")]
    public SelfTarget LinkedChrTarget;

    /// <summary>Speed of the current target.</summary>
    [FieldOffset(0xC980)]
    [Source("2DA7F0 updates it from target 0 each frame")]
    public AiTargetMotion TargetMotion;

    /// <summary>How often the AI changed to the battle state.</summary>
    [FieldOffset(0xD98C)]
    [Source("AI Lua GetChangeBattleStateCount")]
    public int ChangeBattleStateCount;

    /// <summary>True when the current target is the main player of this game.</summary>
    [FieldOffset(0xD9C0)]
    [Source("2C6F90 compares the handle of the current target with the main player's")]
    public bool IsTargetingMainPlayer;

    /// <summary>Path finding and following.</summary>
    [FieldOffset(0xD9C8)]
    [Source("constructor allocates 0x160 bytes, 2E5F50")]
    public CSRouteManager* RouteManager;

    [FieldOffset(0xD9D0)]
    [Source("2C5780 gives RouteRequest to RouteManager when it is set, then clears it")]
    public bool HasRouteRequest;

    /// <summary>Where the AI wants to go.</summary>
    [FieldOffset(0xD9D8)]
    [Source("vtable of an embedded CS::CSAiThink+D9D8, whose own fields aren't traced")]
    public nint RouteRequest;

    [FieldOffset(0xDA00)]
    [Source("2C7370 sets it from the state of the character's ladder module")]
    public bool IsOnLadder;

    /// <summary>Last test of the navmesh along a line.</summary>
    [FieldOffset(0xDA10)]
    [Source("vtable of an embedded CS::CSAiThink+DA10, whose own fields aren't traced")]
    public nint MeshLineTest;

    /// <summary>The way back to the start position.</summary>
    [FieldOffset(0xDA70)]
    [Source("CSGoalBackToHome runs it")]
    public AiBackToHome BackToHome;

    /// <summary>Target the character turns to; -2 for none.</summary>
    [FieldOffset(0xDAB0)]
    [Source("AI Lua TurnTo")]
    public int TurnTarget;

    [FieldOffset(0xDAB4)]
    [Source("AI Lua RequestEmergencyQuickTurn; 2C6F90 clears it each frame")]
    public bool IsQuickTurnRequested;

    /// <summary>The AI's team, its platoon and calls for help.</summary>
    [FieldOffset(0xDB90)]
    [Source("AI Lua TeamHelp_Call and TeamHelp_Reply")]
    public AiTeamHelp TeamHelp;

    /// <summary>Areas the script watches for targets.</summary>
    [FieldOffset(0xDBC8)]
    [Source("AI Lua AddObserveArea")]
    public AiAreaObserver AreaObserver;

    /// <summary>Special effects the script watches for.</summary>
    [FieldOffset(0xDBF0)]
    [Source("AI Lua AddObserveSpecialEffectAttribute; its callbacks are named CS::SpecialEffectObserver")]
    public AiSpecialEffectObserver SpecialEffectObserver;

    /// <summary>Place an event tells the character to go to.</summary>
    [FieldOffset(0xDC10)]
    [Source("AI Lua SetEventMoveTarget fills it through 2C6490")]
    public CSFixedPosTarget EventMoveTarget;

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0xDC50)]
    [Source("31AD80 stores the result of the goal that 2D5A80 started, 2BEBC0 clears it")]
    public int TopGoalResult;

    /// <summary>Actions on objects the AI wants to do.</summary>
    [FieldOffset(0xDC58)]
    [Source("constructor allocates 0x40 bytes, 5B8A20; AI Lua IsExistReqObjAct reads it")]
    public AiObjActControl* ObjActControl;

    /// <summary>Looks for ladders and keeps track of climbing.</summary>
    [FieldOffset(0xDC60)]
    [Source("AI Lua OnStartLadderGoal and OnUpdateLadderGoal")]
    public AiLadderControl LadderControl;

    /// <summary>Watches the map asset the character stands on; it is not a mount.</summary>
    [FieldOffset(0xDCB0)]
    [Source("3FFC20 passes the map asset under the character's feet to 2C5300; AI Lua GetRideObjEntityID reads its EntityId")]
    public AiAssetBreakWatch GroundAsset;

    /// <summary>Map assets the script watches for breaking.</summary>
    [FieldOffset(0xDD40)]
    [Source("vtable of an embedded CS::CSAiThink+DD40, whose own fields aren't traced")]
    public nint ObjBreakObserver;

    /// <summary>Called by Replanning when the AI has to choose its goals again.</summary>
    [FieldOffset(0xDED8)]
    [Source("constructor")]
    public CSIAiReplanningCtrlImpl ReplanCallback;

    /// <summary>Decides when the AI chooses its goals again.</summary>
    [FieldOffset(0xDEE8)]
    [Source("AI Lua Replaning sets its request")]
    public AiReplanning Replanning;

    /// <summary>Same object as Owner, used to change equipment.</summary>
    [FieldOffset(0xDF08)]
    [Source("AI Lua ChangeEquipItem and ChangeEquipMagic call its virtuals")]
    public CSComThinkOwner* EquipOwner;

    /// <summary>Time since each attack and its cooldown.</summary>
    [FieldOffset(0xDF10)]
    [Source("AI Lua GetAttackPassedTime and GetRemainingAttackCoolTime")]
    public AiAttackHistory AttackHistory;

    /// <summary>An action that is asked for again until its time runs out.</summary>
    [FieldOffset(0xE958)]
    [Source("AI Lua DoEzAction")]
    public AiEzAction EzAction;

    /// <summary>Move only sideways.</summary>
    [FieldOffset(0xE978)]
    [Source("AI Lua SetMoveLROnly")]
    public bool IsMoveLROnly;

    /// <summary>Allow movement in every direction.</summary>
    [FieldOffset(0xE97A)]
    [Source("AI Lua SetMoveAllDirection_LegWalk2And4")]
    public bool IsMoveAllDirection;

    [FieldOffset(0xE980)]
    [Source("AI Lua SetTurnReferenceDirection")]
    public Vector4 TurnReferenceDirection;

    /// <summary>Who adds goals now: 0 normal script code, 1 an interrupt, 2 a goal the game itself starts.</summary>
    [FieldOffset(0xE994)]
    [Source("2C8B30 sets 1 around the interrupts, 2BEBC0 sets 2 around adding a goal; 318DC0 copies it to each new goal")]
    public int GoalAddSource;

    /// <summary>Interrupts of the last check.</summary>
    [FieldOffset(0xE9B0)]
    [Source("2C8B30 stores Interrupts after the scripts handled them")]
    public ulong LastInterrupts;

    /// <summary>Interrupts to add at the next check.</summary>
    [FieldOffset(0xE9B8)]
    [Source("2C8B30 adds it to Interrupts, 2C6F90 then clears it")]
    public ulong PendingInterrupts;

    /// <summary>Points the character wanders between.</summary>
    [FieldOffset(0xE9E8)]
    [Source("AI Lua DecideWalkAroundPos")]
    public AiWalkAroundPoints WalkAroundPoints;

    /// <summary>Points the character wanders between freely.</summary>
    [FieldOffset(0xED20)]
    [Source("AI Lua BeginWalkAroundFree")]
    public AiWalkAroundArea WalkAroundFree;

    /// <summary>Behavior state IDs of this frame, -1 for none.</summary>
    [FieldOffset(0xF050)]
    [Source("AI Lua GetBehaviorStateId; 2C5010 stores them")]
    public fixed int BehaviorStateIds[4];

    /// <summary>The patrol route of the character.</summary>
    [FieldOffset(0xF060)]
    [Source("363AF0 fills it from CSWorldWaypointManager")]
    public AiMoveRoute MoveRoute;

    /// <summary>Progress on the patrol route.</summary>
    [FieldOffset(0xF098)]
    [Source("AI Lua GetMovePointNumber and StepNextMovePoint")]
    public AiMovePoints MovePoints;
}
