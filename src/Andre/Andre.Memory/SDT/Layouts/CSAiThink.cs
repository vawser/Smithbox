using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiThink. Runs the AI of one character: goals, targets, movement, attacks and the values its Lua script keeps. Reached through ComManipulator.AiThink.</summary>
[GameClass("NS_SPRJ::SprjAiThink", Size = 0xBC10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBC10)]
public unsafe struct CSAiThink
{
    /// <summary>Gives the AI its view of the character.</summary>
    [FieldOffset(0x0)]
    [Source("604280 returns it and asserts m_pOwner")]
    public SprjComThinkOwner* Owner;

    /// <summary>The object whose methods the Lua scripts call as ai.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 5FFEC0 makes it and every script call gets it")]
    public SprjAiFunc* ScriptApi;

    /// <summary>Index of the map block whose AI scripts are used.</summary>
    [FieldOffset(0x10)]
    [Source("5CFFA0 copies it to CSWorldAiManager.ScriptBlockIndex to find the scripts")]
    public int ScriptBlockIndex;

    /// <summary>Row ID in NpcParam, -1 at first.</summary>
    [FieldOffset(0x18)]
    [Source("608650 looks NpcParam up with 10C6650 from here")]
    public int NpcParamId;

    [FieldOffset(0x28)]
    [Source("AI Lua GetNpcThinkParamID returns it")]
    public int NpcThinkParamId;

    /// <summary>The character's NpcThinkParam row.</summary>
    [FieldOffset(0x30)]
    [Source("5AD450 looks the row up with 10C7010, 60C710 and 5B0F80 read it")]
    public nint NpcThinkParamRow;

    /// <summary>The AI's logic script and its goals.</summary>
    [FieldOffset(0x40)]
    [Source("constructor 5AD1D0")]
    public AiGoalManager GoalManager;

    /// <summary>Interrupts of this frame, one bit for each INTERUPT number. Cleared after the scripts handled them.</summary>
    [FieldOffset(0x68)]
    [Source("AI Lua IsInterupt tests a bit of it, 60C460 collects them")]
    public ulong Interrupts;

    /// <summary>Interrupts that stay on for some time.</summary>
    [FieldOffset(0x70)]
    [Source("60C460 adds it to Interrupts each frame, 608990 clears it when TimedInterruptTime runs out")]
    public ulong TimedInterrupts;

    /// <summary>Seconds until TimedInterrupts is cleared.</summary>
    [FieldOffset(0x78)]
    [Source("608990 counts it down, AI Lua SetUserInterupt starts it at 0.3")]
    public float TimedInterruptTime;

    /// <summary>Seconds left on each script timer.</summary>
    [FieldOffset(0x7C)]
    [Source("AI Lua GetTimer, SetTimer and IsFinishTimer; 5AAEB0 counts them down")]
    public fixed float Timers[16];

    /// <summary>First of the 128 timers that scripts name by a number.</summary>
    [FieldOffset(0xBC)]
    [Source("AI Lua StartIdTimer searches 128 entries of 12 bytes from here")]
    public AiIdTimer FirstIdTimer;

    /// <summary>Script values by index.</summary>
    [FieldOffset(0x6BC)]
    [Source("AI Lua GetNumber and SetNumber")]
    public fixed float Numbers[64];

    /// <summary>First of the script values that are named by a string.</summary>
    [FieldOffset(0x7BC)]
    [Source("AI Lua SetStringIndexedNumber gives this place to 5E80F0")]
    public AiStringNumber FirstStringNumber;

    /// <summary>Entries used from FirstStringNumber on.</summary>
    [FieldOffset(0x4FBC)]
    [Source("constructor 5FFEC0 clears it behind the 0x4800 bytes of the values")]
    public int StringNumberCount;

    /// <summary>Entries used in the script arrays that are named by a string.</summary>
    [FieldOffset(0x73C0)]
    [Source("constructor 5FFEC0 clears it behind the 0x2400 bytes that AI Lua SetStringIndexedArray fills")]
    public long StringArrayCount;

    [FieldOffset(0x73C8)]
    [Source("AI Lua IsForceBattleGoal, SetIsForceBattleGoal and ClearForceBattleGoal")]
    public bool IsForceBattleGoal;

    /// <summary>Point the character walks to.</summary>
    [FieldOffset(0x73D0)]
    [Source("608990 copies the next point of the route here; AI Lua MoveToEventPoint")]
    public Vector4 MoveTargetPosition;

    /// <summary>Direction the character should turn to, angles in radians.</summary>
    [FieldOffset(0x73E0)]
    [Source("7E67A0 takes the angle to turn to from it and works out how far the character has to turn")]
    public Vector4 TargetRotation;

    /// <summary>Factor for the walking speed; 1 for no change.</summary>
    [FieldOffset(0x73F8)]
    [Source("AI Lua SetPassiveMoveModifier; 5A4AA0 writes the speed factor of a swarm member into it; 601C90 multiplies the speed with it")]
    public float PassiveMoveModifier;

    /// <summary>MoveTargetPosition before the last change.</summary>
    [FieldOffset(0x7400)]
    [Source("608990 and AI Lua MoveToEventPoint move MoveTargetPosition here first")]
    public Vector4 PreviousMoveTarget;

    /// <summary>0 when the scripts ask for no movement, 1 to move at half speed, 2 at full speed.</summary>
    [FieldOffset(0x7410)]
    [Source("AI Lua FollowPath and MoveToEventPoint store their argument")]
    public int MoveRequest;

    /// <summary>Guard action the script asked for, -1 for none.</summary>
    [FieldOffset(0x7414)]
    [Source("AI Lua StartGuard (608720) stores it, EndGuard (6035C0) sets -1; 7E6570 asks the character for it while no attack is requested")]
    public int GuardActionRequest;

    [FieldOffset(0x7418)]
    [Source("AI Lua StartDash and EndDash")]
    public bool IsDashing;

    /// <summary>0 none, 1 stop flying, 2 start flying.</summary>
    [FieldOffset(0x741C)]
    [Source("AI Lua RequestChangeFlyingState sets it for characters that can fly, 608990 clears it each frame")]
    public int FlyStateRequest;

    /// <summary>The attack the AI asked for and the one that runs.</summary>
    [FieldOffset(0x7420)]
    [Source("AI Lua SetAttackRequest and IsFinishAttack")]
    public AiAttackControl AttackControl;

    /// <summary>While it is on, the scripts get only the interrupt for a character that can't get ahead.</summary>
    [FieldOffset(0x7439)]
    [Source("7E5000 sets it, 608990 leaves out the interrupt check 60C460 while it is on")]
    public bool SkipsInterruptCheck;

    /// <summary>Requests that map events send to the AI.</summary>
    [FieldOffset(0x743C)]
    [Source("AI Lua GetEventRequest")]
    public AiEventRequests EventRequests;

    /// <summary>Damage since the last frame.</summary>
    [FieldOffset(0x7454)]
    [Source("AI Lua GetDamageLastFrame, 608990 clears it each frame")]
    public float DamageLastFrame;

    [FieldOffset(0x7458)]
    [Source("AI Lua IsTouchBreakableObject, cleared each frame")]
    public bool IsTouchingBreakableObject;

    /// <summary>Interrupts that are waiting for the next check.</summary>
    [FieldOffset(0x7460)]
    [Source("60C460 turns its bytes into bits of Interrupts")]
    public AiInterruptSources InterruptSources;

    /// <summary>Raises an interrupt when a target leaves a distance or an angle.</summary>
    [FieldOffset(0x7688)]
    [Source("constructor 5B6690, 5B6E00 adds its interrupts; its callbacks are named TargetOutOfRangeWatcher")]
    public AiOutOfRangeWatcher OutOfRangeWatcher;

    /// <summary>Gives the targeting system its view of the character.</summary>
    [FieldOffset(0x7B18)]
    [Source("constructor 60E3A0")]
    public SprjAiTargetingSystemOwner TargetingSystemOwner;

    /// <summary>Finds and remembers the targets.</summary>
    [FieldOffset(0x7B30)]
    [Source("constructor 5FFEC0 allocates 0x190 bytes, 61E2C0")]
    public CSTargetingSystem* TargetingSystem;

    /// <summary>The character itself as a target.</summary>
    [FieldOffset(0x7B38)]
    [Source("constructor 5FFEC0; 6045E0 returns it as a target")]
    public SelfTarget SelfTarget;

    /// <summary>How fast the current target comes nearer.</summary>
    [FieldOffset(0x7B50)]
    [Source("constructor 5B21A0, updated by 5B5180")]
    public AiTargetApproach TargetApproach;

    /// <summary>Speed of the current target.</summary>
    [FieldOffset(0x7D60)]
    [Source("5B4C80 updates it each frame")]
    public AiTargetMotion TargetMotion;

    /// <summary>Place where the AI expects its target to be.</summary>
    [FieldOffset(0x8CB0)]
    [Source("6045E0 returns it for target 124, which the game's scripts call POINT_AIPredictionTargetPos")]
    public SprjFixedPosTarget PredictionTarget;

    /// <summary>Helper that reads a character as a target from its handle.</summary>
    [FieldOffset(0x8CF0)]
    [Source("constructor 5FFEC0 builds it with 6126A0")]
    public SprjChrInsHandleTargetAccessor CharacterTarget;

    /// <summary>Notices when the AI changes to the battle state.</summary>
    [FieldOffset(0x8D08)]
    [Source("constructor 5B1F60, updated by 5B4DA0")]
    public AiBattleStateWatch BattleStateWatch;

    /// <summary>A remembered place relative to something else.</summary>
    [FieldOffset(0x8D20)]
    [Source("constructor 5FFEC0 builds it with 612840; 6045E0 returns it for target 26, which the game's scripts call TARGET_MEMORIED_RELATIVE_TARGET")]
    public SprjRelativePosTarget MemorizedRelativeTarget;

    /// <summary>Map object that is the home of the AI, as a target.</summary>
    [FieldOffset(0x8D50)]
    [Source("constructor 5FFEC0 builds it with 612800; 6045E0 returns it for target 50, which the game's scripts call TARGET_ENEMY_AVATOR_HOME, while HomeObjectHandle is valid")]
    public SprjObjInsAccessorBase HomeObject;

    /// <summary>Handle of the map object that is the AI's home; -1 for none.</summary>
    [FieldOffset(0x8D60)]
    [Source("6045E0 finds the object of target 50 with it and sets -1 when the object is gone")]
    public int HomeObjectHandle;

    /// <summary>Map object that is the home of this one character, as a target.</summary>
    [FieldOffset(0x8D68)]
    [Source("constructor 5FFEC0 builds it with 612800; 6045E0 returns it for target 51, which the game's scripts call TARGET_PERSONAL_AVATOR_HOME")]
    public SprjObjInsAccessorBase PersonalHomeObject;

    /// <summary>Path finding and following.</summary>
    [FieldOffset(0x8D78)]
    [Source("constructor 5FFEC0 allocates 0x160 bytes, 5B9DB0")]
    public CSRouteManager* RouteManager;

    [FieldOffset(0x8D80)]
    [Source("608990 sets it from the ladder state of the character's module")]
    public bool IsOnLadder;

    /// <summary>Last test of the navmesh along a line.</summary>
    [FieldOffset(0x8D90)]
    [Source("vtable of an embedded NS_SPRJ::SprjAiThink+8D90, whose own fields aren't traced")]
    public nint MeshLineTest;

    /// <summary>Characters that stand in the way.</summary>
    [FieldOffset(0x8DF0)]
    [Source("constructor 5AB9D0, updated by 5ABCC0; CsAiAvoidChrMoveBehavior reads it")]
    public AiNearbyCharacters NearbyCharacters;

    /// <summary>Small movements the AI does itself: making room for others and turning.</summary>
    [FieldOffset(0x9020)]
    [Source("constructor 5A65E0 makes a CsAiAvoidChrMoveBehavior and a CsAiTurnMoveBehavior in it")]
    public CsAiMoveBehaviorCtrl* MoveBehaviorCtrl;

    /// <summary>The way back to the start position.</summary>
    [FieldOffset(0x9028)]
    [Source("constructor 5AB0B0, updated by 5AB300")]
    public AiBackToHome BackToHome;

    /// <summary>Target the character turns to; -2 for none.</summary>
    [FieldOffset(0x9050)]
    [Source("AI Lua TurnTo")]
    public int TurnTarget;

    [FieldOffset(0x9054)]
    [Source("AI Lua RequestEmergencyQuickTurn; 608990 clears it each frame")]
    public bool IsQuickTurnRequested;

    /// <summary>The patrol route of the character and its progress on it.</summary>
    [FieldOffset(0x9060)]
    [Source("AI Lua GetMovePointNumber and StepNextMovePoint")]
    public AiMovePoints MovePoints;

    /// <summary>The character could not get ahead in the last frame.</summary>
    [FieldOffset(0x90F0)]
    [Source("5BA2A0 reports a stuck check; when this was still off, 60C460 raises interrupt 15, INTERUPT_CANNOT_MOVE in the game's scripts, or 608990 raises 23, INTERUPT_CANNOT_MOVE_DisableInterupt, while SkipsInterruptCheck is on")]
    public bool WasStuck;

    /// <summary>Place where the character hit an obstacle.</summary>
    [FieldOffset(0x9100)]
    [Source("6045E0 returns it for target 112, which the game's scripts call POINT_HitObstacle")]
    public SprjFixedPosTarget HitObstacleTarget;

    /// <summary>The AI's team, its platoon and calls for help.</summary>
    [FieldOffset(0x9140)]
    [Source("AI Lua TeamHelp_Call and TeamHelp_Reply")]
    public AiTeamHelp TeamHelp;

    /// <summary>Takes events that are meant for the AI.</summary>
    [FieldOffset(0x9170)]
    [Source("constructor 5FFEC0 makes it with 5A5630; 6511F0 hands AI events to its function 5A56F0")]
    public AiEventReceiver* EventReceiver;

    /// <summary>Areas the script watches for targets.</summary>
    [FieldOffset(0x9178)]
    [Source("AI Lua AddObserveArea")]
    public AiAreaObserver AreaObserver;

    /// <summary>Special effects the script watches for.</summary>
    [FieldOffset(0x91A0)]
    [Source("AI Lua AddObserveSpecialEffectAttribute")]
    public AiSpecialEffectObserver SpecialEffectObserver;

    /// <summary>Trigger regions the script watches, such as the ones that show where the player can go.</summary>
    [FieldOffset(0x91C0)]
    [Source("vtable of an embedded NS_SPRJ::SprjAiThink+91C0, whose own fields aren't traced")]
    public nint TriggerRegionObserver;

    /// <summary>Place an event tells the character to go to.</summary>
    [FieldOffset(0xABD0)]
    [Source("AI Lua SetEventMoveTarget fills it through 608300")]
    public SprjFixedPosTarget EventMoveTarget;

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0xAC10)]
    [Source("5D06C0 stores the result of the goal that 601290 started")]
    public int TopGoalResult;

    /// <summary>Actions on objects the AI wants to do.</summary>
    [FieldOffset(0xAC18)]
    [Source("constructor 5FFEC0 allocates 0x40 bytes, 6AEA60; AI Lua IsExistReqObjAct reads it")]
    public AiObjActControl* ObjActControl;

    /// <summary>Looks for ladders and keeps track of climbing.</summary>
    [FieldOffset(0xAC20)]
    [Source("AI Lua OnStartLadderGoal and OnUpdateLadderGoal; its menu callbacks are named SprjAiLadderCtrl")]
    public AiLadderControl LadderControl;

    /// <summary>Checks whether the character is at a door.</summary>
    [FieldOffset(0xAC48)]
    [Source("constructor 5B2070, updated by 5B4E90")]
    public AiDoorSearch DoorSearch;

    /// <summary>Looks for navmesh where the character can go under a floor.</summary>
    [FieldOffset(0xAC68)]
    [Source("constructor 5B2050, updated by 5B4E40")]
    public AiUnderfloorSearch UnderfloorSearch;

    /// <summary>Watches the map object the character stands on; it is not a mount.</summary>
    [FieldOffset(0xAC90)]
    [Source("AI Lua GetRideObjEntityID reads it")]
    public AiAssetBreakWatch GroundAsset;

    /// <summary>Map objects the script watches for breaking.</summary>
    [FieldOffset(0xAD10)]
    [Source("vtable of an embedded NS_SPRJ::SprjAiThink+AD10, whose own fields aren't traced")]
    public nint ObjBreakObserver;

    /// <summary>Called by Replanning when the AI has to choose its goals again.</summary>
    [FieldOffset(0xAE68)]
    [Source("constructor 5FFEC0")]
    public CSIAiReplanningCtrlImpl ReplanCallback;

    /// <summary>Decides when the AI chooses its goals again.</summary>
    [FieldOffset(0xAE78)]
    [Source("AI Lua Replanning sets its request")]
    public AiReplanning Replanning;

    /// <summary>Same object as Owner, used to change equipment.</summary>
    [FieldOffset(0xAEB8)]
    [Source("AI Lua ChangeEquipItem calls its virtual B0h")]
    public SprjComThinkOwner* EquipOwner;

    /// <summary>Time since each attack and its cooldown.</summary>
    [FieldOffset(0xAEC0)]
    [Source("AI Lua GetAttackPassedTime and GetRemainingAttackCoolTime")]
    public AiAttackHistory AttackHistory;

    /// <summary>An action that is asked for again until its time runs out.</summary>
    [FieldOffset(0xB6E8)]
    [Source("5B5630 updates it; AI Lua DoEzAction")]
    public AiEzAction EzAction;

    /// <summary>Move only sideways.</summary>
    [FieldOffset(0xB6F0)]
    [Source("AI Lua SetMoveLROnly")]
    public bool IsMoveLROnly;

    [FieldOffset(0xB700)]
    [Source("AI Lua SetTurnReferenceDirection")]
    public Vector4 TurnReferenceDirection;

    /// <summary>Who adds goals now: 0 the running goals, 1 an interrupt, 2 the logic script.</summary>
    [FieldOffset(0xB710)]
    [Source("60C460 sets 1 around the interrupts, 601290 sets 2 while the logic script chooses new goals, both set 0 again")]
    public int GoalAddSource;

    /// <summary>What the debug drawing shows for this AI.</summary>
    [FieldOffset(0xB71C)]
    [Source("602430 joins it with the flags of CSWorldAiManager")]
    public uint DebugDrawFlags;

    [FieldOffset(0xB724)]
    [Source("603420 stores the face of the navmesh below the character")]
    public int StandingFaceIndex;

    /// <summary>Interrupts of the last check.</summary>
    [FieldOffset(0xB730)]
    [Source("60C460 stores Interrupts after the scripts handled them")]
    public ulong LastInterrupts;

    /// <summary>Interrupts to add at the next check.</summary>
    [FieldOffset(0xB738)]
    [Source("60C460 adds it to Interrupts, 608990 then clears it")]
    public ulong PendingInterrupts;

    /// <summary>Number of the act the battle script has to choose, for testing; 0 for its own choice.</summary>
    [FieldOffset(0xB741)]
    [Source("AI Lua DbgGetForceActIdx returns it, 608990 copies CSWorldAiManager.ForcedAction here")]
    public sbyte ForcedAction;

    /// <summary>Number of the act the battle script chose last.</summary>
    [FieldOffset(0xB742)]
    [Source("AI Lua DbgSetLastActIdx stores it")]
    public sbyte LastAction;

    /// <summary>Number of the act the script has to choose when swords clash, for testing; 0 for its own choice.</summary>
    [FieldOffset(0xB743)]
    [Source("AI Lua DbgGetForceKengekiActIdx returns it, 608990 copies CSWorldAiManager.ForcedDeflectAction here")]
    public sbyte ForcedDeflectAction;

    /// <summary>Number of the act the script chose last when swords clashed.</summary>
    [FieldOffset(0xB744)]
    [Source("AI Lua DbgSetLastKengekiActIdx stores it")]
    public sbyte LastDeflectAction;

    /// <summary>Points the character wanders between.</summary>
    [FieldOffset(0xB7A0)]
    [Source("AI Lua DecideWalkAroundPos")]
    public AiWalkAroundPoints WalkAroundPoints;

    /// <summary>Points the character wanders between freely.</summary>
    [FieldOffset(0xB9D8)]
    [Source("vtable of an embedded NS_SPRJ::SprjAiThink+B9D8, whose own fields aren't traced")]
    public nint WalkAroundFree;
}
