using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAiThink. Runs the AI of one character: goals, targets, movement, attacks and the values its Lua script keeps. Reached through ComManipulator.AiThink.</summary>
[GameClass("CS::CSAiThink", Size = 0x6980)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6980)]
public unsafe struct CSAiThink
{
    /// <summary>Gives the AI its view of the character.</summary>
    [FieldOffset(0x0)]
    [Source("constructor E49455; 519D40, 51D300 and all position reads call its virtual functions")]
    public CSAiThinkOwner* Owner;

    /// <summary>The object whose methods the Lua scripts call as ai.</summary>
    [FieldOffset(0x8)]
    [Source("5663C0 and 55B0B0 call the AI Lua commands on it, 51D300")]
    public nint ScriptApi;

    /// <summary>The eight digits of the character's name as one number, such as 12340000 for c1234_0000.</summary>
    [FieldOffset(0x10)]
    [Source("51D300 stores the number that 5A85B0 makes from the digits of the name; AI Lua GetAiChrEntityId returns it; -1 at first")]
    public int ChrNameNumber;

    /// <summary>Index of the map block whose AI scripts are used.</summary>
    [FieldOffset(0x14)]
    [Source("6564A5 finds the block of the AI's map for the constructor, 519DA0 answers it, 5D3100 passes it to CSWorldAiManager.ScriptBlockIndex")]
    public int ScriptBlockIndex;

    /// <summary>Map ID the AI was made for.</summary>
    [FieldOffset(0x18)]
    [Source("constructor E49455 argument; 519D40 answers it when the owner names no map")]
    public int MapId;

    [FieldOffset(0x20)]
    [Source("51D300 loads the row with 15BC440; -1 at first")]
    public int NpcParamId;

    /// <summary>The character's NpcParam row.</summary>
    [FieldOffset(0x28)]
    [Source("second half of the row reference at NpcParamId")]
    public nint NpcParamRow;

    [FieldOffset(0x30)]
    [Source("AI Lua GetNpcThinkParamID returns it; 51D300 loads the row with 15BD2C0")]
    public int NpcThinkParamId;

    /// <summary>The character's NpcThinkParam row; row 0 is used if the ID isn't found.</summary>
    [FieldOffset(0x38)]
    [Source("525670, 521CF0 and AI Lua TeamHelp_GetMaxWaitTime read row fields from it")]
    public nint NpcThinkParamRow;

    /// <summary>The AI's logic script and its goals.</summary>
    [FieldOffset(0x50)]
    [Source("51D300 sets it up with 55B180, 52D380 runs it")]
    public AiGoalManager GoalManager;

    /// <summary>What the script wants to be interrupted for.</summary>
    [FieldOffset(0x78)]
    [Source("AI Lua SetInterruptParam_AiActionTypeChanged and its siblings write into it, 564500 raises the interrupts")]
    public fixed byte InterruptParams[568];

    /// <summary>First AI action type of the target that ended with the last interrupt.</summary>
    [FieldOffset(0x2B0)]
    [Source("AI Lua GetInterruptResult_AiActionTypeDeactivate compares it when interrupt 103 is set")]
    public int EndedActionType1;

    /// <summary>First AI action type of the target that started with the last interrupt.</summary>
    [FieldOffset(0x2B4)]
    [Source("AI Lua GetInterruptResult_AiActionTypeActivate compares it when interrupt 103 is set")]
    public int StartedActionType1;

    /// <summary>Second AI action type of the target that ended.</summary>
    [FieldOffset(0x2B8)]
    [Source("AI Lua GetInterruptResult_AiActionTypeDeactivate compares it too")]
    public int EndedActionType2;

    /// <summary>Second AI action type of the target that started.</summary>
    [FieldOffset(0x2BC)]
    [Source("AI Lua GetInterruptResult_AiActionTypeActivate compares it too")]
    public int StartedActionType2;

    /// <summary>Interrupts that the interrupt parameters raised.</summary>
    [FieldOffset(0x2C8)]
    [Source("52D380 gives it to 564500 beside Interrupts, 526EE0 empties it")]
    public fixed ulong RaisedInterrupts[4];

    /// <summary>Interrupts of this frame, one bit for each INTERUPT number.</summary>
    [FieldOffset(0x2E8)]
    [Source("6249B0 sets the bit of an interrupt number in it, AI Lua IsInterupt tests one")]
    public fixed ulong Interrupts[4];

    /// <summary>Interrupts that stay on for some time.</summary>
    [FieldOffset(0x308)]
    [Source("52D380 adds them to Interrupts, 526EE0 empties it when TimedInterruptTime is over")]
    public fixed ulong TimedInterrupts[4];

    /// <summary>Seconds until TimedInterrupts is cleared.</summary>
    [FieldOffset(0x328)]
    [Source("526EE0 clears TimedInterrupts and this together")]
    public float TimedInterruptTime;

    /// <summary>Seconds left on each script timer.</summary>
    [FieldOffset(0x32C)]
    [Source("AI Lua SetTimer; 558820 counts them down")]
    public fixed float Timers[16];

    /// <summary>First of the 128 timers that scripts name by a number.</summary>
    [FieldOffset(0x36C)]
    [Source("525670 counts up 0x600 bytes in steps of 0xC")]
    public AiIdTimer FirstIdTimer;

    /// <summary>Script values by index.</summary>
    [FieldOffset(0x970)]
    [Source("AI Lua SetNumber (5B0C9D) and GetNumber (565210) index it by 8")]
    public fixed double Numbers[64];

    /// <summary>First of the 64 script values that are named by a string.</summary>
    [FieldOffset(0xB78)]
    [Source("AI Lua GetStringIndexedNumber searches it in steps of 0x48 (5AB170)")]
    public AiStringNumber FirstStringNumber;

    /// <summary>Entries used from FirstStringNumber on.</summary>
    [FieldOffset(0x1D78)]
    [Source("5AB170 stops at it")]
    public int StringNumberCount;

    [FieldOffset(0x1D7C)]
    [Source("AI Lua IsForceBattleGoal, SetIsForceBattleGoal and ClearForceBattleGoal")]
    public bool IsForceBattleGoal;

    /// <summary>Point the character moves to. It's the character's own position when there is nothing to move to.</summary>
    [FieldOffset(0x1D80)]
    [Source("52C810 answers it for the move target, AI Lua ClearMoveRequest puts the own position there")]
    public Vector4 MoveTargetPosition;

    /// <summary>MoveTargetPosition before the last change.</summary>
    [FieldOffset(0x1DF0)]
    [Source("AI Lua ClearMoveRequest and 526EE0 copy MoveTargetPosition here before they change it")]
    public Vector4 PreviousMoveTargetPosition;

    /// <summary>0 when the scripts ask for no movement, 1 to move slowly, 2 at full speed.</summary>
    [FieldOffset(0x1E10)]
    [Source("52FBE0 gives the character mode 0, 1 or 2 with stick lengths 0, 0.49 and 1.1; AI Lua ClearMoveRequest sets 0")]
    public int MoveRequest;

    /// <summary>Attack asked for in this frame, -1 for none.</summary>
    [FieldOffset(0x1E14)]
    [Source("5238D0 stores it, 525670 compares it with CurrentAttack and sets -1")]
    public int RequestedAttack;

    /// <summary>0 none, 1 stop flying, 2 start flying.</summary>
    [FieldOffset(0x1E1C)]
    [Source("524090 sets 1 or 2 when the NpcParam allows flying, 526EE0 clears it")]
    public int FlyStateRequest;

    /// <summary>Attack that runs, -1 for none.</summary>
    [FieldOffset(0x1E20)]
    [Source("525670 copies RequestedAttack here when the attack starts, -1 when none runs")]
    public int CurrentAttack;

    /// <summary>The AI has asked for an attack.</summary>
    [FieldOffset(0x1E24)]
    [Source("5238D0 sets it, AI Lua IsStartAttack, IsFinishAttack and IsEnableComboAttack read it")]
    public bool HasRequestedAttack;

    /// <summary>An attack that the AI asked for starts in this frame.</summary>
    [FieldOffset(0x1E25)]
    [Source("525670 clears it at its start each frame and sets it when an attack was asked for; AI Lua IsStartAttack needs it")]
    public bool HasAttackStarted;

    /// <summary>The attack that the AI asked for has ended.</summary>
    [FieldOffset(0x1E26)]
    [Source("inferred: AI Lua IsFinishAttack returns it; 525670 writes it, 5158B0 and 9E9D80 clear it")]
    public bool IsAttackFinished;

    /// <summary>The AI has to choose its goals again.</summary>
    [FieldOffset(0x1E28)]
    [Source("AI Lua Replaning sets it through 523F90; AI Lua IsReplanning reads it")]
    public bool IsReplanRequested;

    /// <summary>Requests that map events send to the AI.</summary>
    [FieldOffset(0x1E2C)]
    [Source("AI Lua GetEventRequest and IsEventRequestReceived")]
    public AiEventRequests EventRequests;

    /// <summary>Damage taken since the last frame.</summary>
    [FieldOffset(0x1E44)]
    [Source("520910 adds the damage of each hit, 526EE0 sets 0")]
    public float DamageLastFrame;

    [FieldOffset(0x1E48)]
    [Source("AI Lua IsTouchBreakableObject; 5213A0 sets it")]
    public bool IsTouchingBreakableObject;

    /// <summary>Interrupts that are waiting for the next check.</summary>
    [FieldOffset(0x1E50)]
    [Source("560CD0 turns its flags into interrupts")]
    public AiInterruptSources InterruptSources;

    /// <summary>Raises an interrupt when a target leaves a distance or an angle.</summary>
    [FieldOffset(0x1FF8)]
    [Source("vtable of an embedded CS::CSAiThink+1FF8, whose own fields aren't traced")]
    public nint OutOfRangeWatcher;

    /// <summary>Gives the targeting system its view of the character.</summary>
    [FieldOffset(0x2310)]
    [Source("constructor 510D80 builds it with 60A000")]
    public CSAiTargetingSystemOwner TargetingSystemOwner;

    /// <summary>Finds and remembers the targets.</summary>
    [FieldOffset(0x2328)]
    [Source("AI Lua GetCurrTargetType, GetCurrTargetState and about 40 more go through it")]
    public CSTargetingSystem* TargetingSystem;

    /// <summary>The character itself as a target.</summary>
    [FieldOffset(0x2330)]
    [Source("vtable of an embedded CS::CSAiThink+2330, whose own fields aren't traced")]
    public nint SelfTarget;

    /// <summary>Speed of the current target.</summary>
    [FieldOffset(0x2340)]
    [Source("561480")]
    public AiTargetMotion TargetMotion;

    /// <summary>Place that stands for AI target number 124.</summary>
    [FieldOffset(0x3290)]
    [Source("51C5E0 returns it for AI target number 124")]
    public CSFixedPosTarget FixedPosTarget124;

    /// <summary>How often the AI changed to the battle state.</summary>
    [FieldOffset(0x32DC)]
    [Source("32D0 part, 561560 adds 1 when the AI changes to the battle state")]
    public int ChangeBattleStateCount;

    /// <summary>The main player of this game as a target.</summary>
    [FieldOffset(0x32E0)]
    [Source("vtable of an embedded CS::CSAiThink+2330, whose own fields aren't traced")]
    public nint MainPlayerTarget;

    /// <summary>Path finding and following on the navmesh.</summary>
    [FieldOffset(0x3340)]
    [Source("constructor; AI Lua GetPathResult reads through it")]
    public CSRouteManager* RouteManager;

    [FieldOffset(0x3348)]
    [Source("526EE0 sets it from the character's ladder state and gives the opposite to RouteManager")]
    public bool IsOnLadder;

    /// <summary>Last test of the navmesh along a line.</summary>
    [FieldOffset(0x3350)]
    [Source("vtable of an embedded CS::CSAiThink+3350, whose own fields aren't traced")]
    public nint MeshLineTest;

    /// <summary>The newer path finding, which also handles jumps and boosts; used instead of RouteManager.</summary>
    [FieldOffset(0x3468)]
    [Source("17218B0 decides between it and RouteManager; 525670 updates it with 5735D0, AI Lua IsArrived asks it")]
    public nint Navigator;

    /// <summary>Array of the destination points the script has found.</summary>
    [FieldOffset(0x3478)]
    [Source("51C5E0 returns entry n for AI target number 2000+n, steps of 0x18")]
    public nint DestinationPoints;

    /// <summary>Entries used in DestinationPoints.</summary>
    [FieldOffset(0x3490)]
    [Source("513080, 5153A0")]
    public int DestinationPointCount;

    /// <summary>Destination point the AI keeps for itself.</summary>
    [FieldOffset(0x3498)]
    [Source("AI Lua ReserveAiDestinationPoint and UnreserveAiDestinationPoint; AI target number 2600")]
    public AiReservedPoint ReservedDestination;

    /// <summary>Defence point the AI keeps for itself.</summary>
    [FieldOffset(0x34B0)]
    [Source("AI Lua ReserveDefencePoint and UnreserveDefencePoint; AI target number 2700")]
    public AiReservedPoint ReservedDefencePoint;

    /// <summary>Defence point the AI is about to change to.</summary>
    [FieldOffset(0x34C8)]
    [Source("522BF0 stores it, 51C5E0 prefers it to ReservedDefencePoint for AI target number 2700")]
    public AiReservedPoint NextDefencePoint;

    /// <summary>Array of points found around a target while the game runs, up to 256.</summary>
    [FieldOffset(0x3530)]
    [Source("51C5E0 returns entry n for AI target number 3000+n, steps of 0x40; AI Lua SearchAiRuntimePointEx fills it")]
    public nint RuntimePoints;

    /// <summary>Entries used in RuntimePoints.</summary>
    [FieldOffset(0x3548)]
    [Source("513230, 5153A0")]
    public int RuntimePointCount;

    /// <summary>AI target number the character turns to; -2 for none.</summary>
    [FieldOffset(0x3588)]
    [Source("AI Lua TurnTo stores it; -2 after ClearMoveRequest")]
    public int TurnTarget;

    [FieldOffset(0x358C)]
    [Source("AI Lua RequestEmergencyQuickTurn sets it; 526EE0 clears it each frame")]
    public bool IsQuickTurnRequested;

    /// <summary>Path finding had failed at the last check.</summary>
    [FieldOffset(0x3610)]
    [Source("52D380 keeps the answer of 579B10 about RouteManager and raises interrupt 15 when it becomes true")]
    public bool WasPathFailing;

    /// <summary>Place of the last breakable object the character touched.</summary>
    [FieldOffset(0x3620)]
    [Source("5213A0 stores the place of the breakable object the character touches; AI target number 112")]
    public CSFixedPosTarget TouchedObjectTarget;

    /// <summary>Place that stands for AI target number 129.</summary>
    [FieldOffset(0x3670)]
    [Source("51C5E0 returns it for AI target number 129; 527C80 fills it each frame")]
    public CSFixedPosTarget FixedPosTarget129;

    /// <summary>AI target number of the runtime point that must not be dropped.</summary>
    [FieldOffset(0x36B0)]
    [Source("AI Lua KeepAiRuntimePoint stores it; -2 for none")]
    public int KeptRuntimePoint;

    /// <summary>Copy of the runtime point named by KeptRuntimePoint.</summary>
    [FieldOffset(0x36C0)]
    [Source("51C5E0 returns it for AI target number 2800")]
    public CSFixedPosTarget KeptRuntimePointTarget;

    /// <summary>The AI's team, its platoon and calls for help.</summary>
    [FieldOffset(0x3708)]
    [Source("AI Lua TeamHelp_Call, TeamHelp_Reply, GetPlatoonState")]
    public AiTeamHelp TeamHelp;

    /// <summary>Areas the script watches for targets.</summary>
    [FieldOffset(0x3740)]
    [Source("AI Lua GetAreaObserveSlot")]
    public AiAreaObserver AreaObserver;

    /// <summary>Special effects the script watches for.</summary>
    [FieldOffset(0x3768)]
    [Source("5663C0 asks for each effect in it")]
    public AiSpecialEffectObserver SpecialEffectObserver;

    /// <summary>Place an event tells the character to go to.</summary>
    [FieldOffset(0x3790)]
    [Source("AI Lua SetEventMoveTarget stores it; AI target number 102")]
    public CSFixedPosTarget EventMoveTarget;

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0x37D0)]
    [Source("514260 clears it when the top goal is dropped; -1 at first")]
    public int TopGoalResult;

    /// <summary>Actions on objects the AI wants to do.</summary>
    [FieldOffset(0x37D8)]
    [Source("AI Lua IsExistReqObjAct and ReserveObjAct")]
    public AiObjActControl* ObjActControl;

    /// <summary>Looks for ladders and keeps track of climbing.</summary>
    [FieldOffset(0x37E0)]
    [Source("AI Lua OnStartLadderGoal and GetLadderDirMove")]
    public AiLadderControl LadderControl;

    /// <summary>Watches the map asset the character stands on.</summary>
    [FieldOffset(0x3820)]
    [Source("560E60 raises interrupts 36 and 37 for it")]
    public AiAssetBreakWatch GroundAsset;

    /// <summary>Map assets the script watches for breaking.</summary>
    [FieldOffset(0x38C0)]
    [Source("vtable of an embedded CS::CSAiThink+38C0, whose own fields aren't traced")]
    public nint ObjBreakObserver;

    /// <summary>Entry of the character's list that debug drawing shows.</summary>
    [FieldOffset(0x3A98)]
    [Source("520870 moves it on by one and wraps around, 51A9C0 shows that entry")]
    public int DebugListIndex;

    /// <summary>Weapon changes the AI asked for.</summary>
    [FieldOffset(0x3AA0)]
    [Source("AI Lua ChangeWeapon and PurgeWeapon")]
    public fixed byte WeaponControl[32];

    /// <summary>Time since each attack and its cooldown.</summary>
    [FieldOffset(0x3AC0)]
    [Source("AI Lua GetAttackPassedTime, IsHitAttack")]
    public AiAttackHistory AttackHistory;

    /// <summary>An action that is asked for again until its time runs out.</summary>
    [FieldOffset(0x4390)]
    [Source("561B90")]
    public AiEzAction EzAction;

    /// <summary>Who adds goals now: 0 normal script code, 1 an interrupt.</summary>
    [FieldOffset(0x43B4)]
    [Source("52D380 and 52BFA0 set 1 around the interrupt code of the scripts, 514260 sets 0")]
    public int GoalAddSource;

    /// <summary>What debug drawing shows of the script commands.</summary>
    [FieldOffset(0x43B8)]
    [Source("AI Lua IsInsideSquareArea and IsLOSokAtoB draw their test when their bit is set")]
    public uint DebugSwitches;

    /// <summary>What debug drawing shows for this AI.</summary>
    [FieldOffset(0x43BC)]
    [Source("5158F0 adds CSWorldAiManager.DebugDrawFlags to it")]
    public uint DebugDrawFlags;

    /// <summary>Interrupts of the last check.</summary>
    [FieldOffset(0x43D0)]
    [Source("52D380 copies Interrupts here at its end")]
    public fixed ulong LastInterrupts[4];

    /// <summary>Interrupts to add at the next check.</summary>
    [FieldOffset(0x43F0)]
    [Source("52D380 adds them to Interrupts")]
    public fixed ulong PendingInterrupts[4];

    /// <summary>Points the character wanders between.</summary>
    [FieldOffset(0x4438)]
    [Source("vtable of an embedded CS::CSAiThink+4438, whose own fields aren't traced")]
    public nint WalkAroundPoints;

    /// <summary>Points the character wanders between freely.</summary>
    [FieldOffset(0x4670)]
    [Source("AI Lua BeginWalkAroundFree and ChangeWalkAroundFreePoint")]
    public AiWalkAroundArea WalkAroundFree;

    /// <summary>Progress on the patrol route.</summary>
    [FieldOffset(0x4900)]
    [Source("AI Lua IsInsideMovePoint")]
    public AiMovePoints MovePoints;

    /// <summary>The goals are chosen again in this frame.</summary>
    [FieldOffset(0x49C8)]
    [Source("525670 sets it when AI Lua IsReplanning says yes; 52FBE0 lets the goals be chosen again (55B450) and clears it")]
    public bool IsReplanning;

    /// <summary>Operations the AI runs beside its goals, such as moving with one and shooting with another.</summary>
    [FieldOffset(0x49D0)]
    [Source("AI Lua SetupOperation, RegistOperationLayer, RequestCallOperationLocal")]
    public AiOperationControl OperationControl;

    /// <summary>AI target number the character locks on to.</summary>
    [FieldOffset(0x60AC)]
    [Source("51C5E0 returns the target of this number for AI target number 92")]
    public int LockonTargetType;

    /// <summary>Actions the scripts planned for this frame.</summary>
    [FieldOffset(0x60B0)]
    [Source("AI Lua CallActionExec gives it to 5278E0")]
    public nint ActionSchedule;

    /// <summary>Bullets that may hit the character.</summary>
    [FieldOffset(0x6120)]
    [Source("524FB0 fills entries of 0x28 bytes behind an alignment gap; AI Lua GetDangerousBullet commands read them")]
    public fixed byte DangerousBullets[408];

    /// <summary>Entries used in DangerousBullets.</summary>
    [FieldOffset(0x62B8)]
    [Source("525670 raises interrupt 81 when it is above 0")]
    public long DangerousBulletCount;

    /// <summary>A camera that the AI turns like a player would; the AI aims through it.</summary>
    [FieldOffset(0x64F0)]
    [Source("559F20 moves it each frame, 51A800 aims with it")]
    public AiCameraEmulation CameraEmulation;

    /// <summary>Seconds since a flame of an explosion hit the character; -1 for never.</summary>
    [FieldOffset(0x65D0)]
    [Source("AI Lua GetExplosiveFlameHitElapsed; -1 at first")]
    public float ExplosiveFlameTime;

    /// <summary>Largest stick deflection for ground movement, 0 to 1.</summary>
    [FieldOffset(0x65D4)]
    [Source("AI Lua SetMaxStickHorizontalVelocity; 52FBE0 multiplies the ground movement by it")]
    public float MaxStickHorizontal;

    /// <summary>Smallest stick deflection for ground movement.</summary>
    [FieldOffset(0x65D8)]
    [Source("AI Lua SetMinStickHorizontalVelocity")]
    public float MinStickHorizontal;

    /// <summary>Largest stick deflection for rising and sinking, 0 to 1.</summary>
    [FieldOffset(0x65DC)]
    [Source("AI Lua SetMaxStickVerticalVelocity")]
    public float MaxStickVertical;

    /// <summary>Smallest stick deflection for rising and sinking.</summary>
    [FieldOffset(0x65E0)]
    [Source("AI Lua SetMinStickVerticalVelocity")]
    public float MinStickVertical;

    [FieldOffset(0x65E4)]
    [Source("AI Lua GetTurnTargetMode")]
    public sbyte TurnTargetMode;

    [FieldOffset(0x65E8)]
    [Source("AI Lua IsCalcTurnAxisEnable; the constructor sets it")]
    public bool IsTurnAxisEnabled;

    /// <summary>Angle added to the direction the character turns to, in radians.</summary>
    [FieldOffset(0x65EC)]
    [Source("AI Lua SetHorizontalTurnOffset stores the angle")]
    public float HorizontalTurnOffset;

    /// <summary>0 normal, 1 searching, 2 in battle.</summary>
    [FieldOffset(0x65F4)]
    [Source("AI Lua GetBattleState returns it; 524EF0 sets it from the targeting system")]
    public sbyte BattleState;

    /// <summary>Which weapon buttons the character's action IDs belong to and if they are active.</summary>
    [FieldOffset(0x65F8)]
    [Source("525670 fills 33 entries of 0x10 bytes behind an alignment gap and raises interrupts 200 to 232")]
    public fixed byte PartsButtonStates[528];

    /// <summary>Length of the ray that looks for walls, in metres.</summary>
    [FieldOffset(0x681C)]
    [Source("AI Lua SetWallCheckRayDistance")]
    public float WallCheckRayDistance;

    /// <summary>Direction of the ray that looks for walls.</summary>
    [FieldOffset(0x6820)]
    [Source("AI Lua SetWallCheckRayType")]
    public byte WallCheckRayType;

    /// <summary>The ray found a wall.</summary>
    [FieldOffset(0x6821)]
    [Source("AI Lua IsHitWallCheckRay")]
    public bool IsHitWallCheckRay;

    /// <summary>How the newer path finding searches its routes.</summary>
    [FieldOffset(0x682C)]
    [Source("AI Lua SetNaviRouteSearchType")]
    public int NaviRouteSearchType;

    /// <summary>Seconds left until the scripts are told about a long stay on one kind of path.</summary>
    [FieldOffset(0x6840)]
    [Source("525670 starts it from NpcThinkParam +16C and raises interrupt 150 or 151 when it runs out")]
    public float NavigatorSwitchTimer;

    /// <summary>Kind of path the navigator followed in the last frame.</summary>
    [FieldOffset(0x6844)]
    [Source("525670 keeps the answer of 576090 here")]
    public int LastNavigatorType;
}
