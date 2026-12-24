using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSAiThink. Runs the AI of one character: goals, targets, movement, attacks and the values its Lua script keeps. Reached through ComManipulator.AiThink.</summary>
[GameClass("CS::CSAiThink", Size = 0xF030)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF030)]
public unsafe struct CSAiThink
{
    /// <summary>Gives the AI its view of the character.</summary>
    [FieldOffset(0x0)]
    [Source("272C10 stores the owner that 3A4110 passes in")]
    public CSComThinkOwner* Owner;

    /// <summary>
    /// The object whose methods the Lua scripts call as ai.<br/>
    /// Points to a CS::CSAiFunc<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("same use as in ER, constructor 26CCF0")]
    public nint ScriptApi;

    /// <summary>Map ID the AI was made for.</summary>
    [FieldOffset(0x10)]
    [Source("270BF0 returns it when the character gives no map")]
    public int MapId;

    /// <summary>The character's NpcParam row.</summary>
    [FieldOffset(0x18)]
    [Source("272C10 looks NpcParam up into it with E954F0")]
    public nint NpcParamRow;

    [FieldOffset(0x20)]
    [Source("row ID beside NpcParamRow, -1 at first")]
    public int NpcParamId;

    [FieldOffset(0x28)]
    [Source("272C10 passes it to the NpcThinkParam lookup E95F70")]
    public int NpcThinkParamId;

    /// <summary>The character's NpcThinkParam row; row 0 is used if the ID isn't found.</summary>
    [FieldOffset(0x30)]
    [Source("272C10 looks NpcThinkParam up into it with E95F70")]
    public nint NpcThinkParamRow;

    /// <summary>The AI's logic script and its goals.</summary>
    [FieldOffset(0x40)]
    [Source("constructor 26CCF0 builds it at its call 26CD4C")]
    public AiGoalManager GoalManager;

    /// <summary>Interrupts of this frame, one bit for each INTERUPT number. Cleared after the scripts handled them.</summary>
    [FieldOffset(0x78)]
    [Source("279290 collects the interrupts here and hands them to the scripts")]
    public ulong Interrupts;

    /// <summary>Interrupts that stay on for some time.</summary>
    [FieldOffset(0x80)]
    [Source("279290 adds it to Interrupts each frame, 276D10 clears it when TimedInterruptTime runs out")]
    public ulong TimedInterrupts;

    /// <summary>Seconds until TimedInterrupts is cleared.</summary>
    [FieldOffset(0x88)]
    [Source("276D10 counts it down")]
    public float TimedInterruptTime;

    /// <summary>Seconds left on each script timer.</summary>
    [FieldOffset(0x8C)]
    [Source("built at 26CD66, same use as in ER, function 2835B0")]
    public fixed float Timers[16];

    /// <summary>First of the 128 timers that scripts name by a number.</summary>
    [FieldOffset(0xCC)]
    [Source("276D10 counts 128 entries of 12 bytes up from here")]
    public AiIdTimer FirstIdTimer;

    /// <summary>Script values by index.</summary>
    [FieldOffset(0x6CC)]
    [Source("AI Lua GetNumber and SetNumber")]
    public fixed float Numbers[64];

    /// <summary>First of the 256 script values that are named by a string.</summary>
    [FieldOffset(0x7CC)]
    [Source("276ED0 loops over entries of 0x88 bytes from here")]
    public AiStringNumber FirstStringNumber;

    /// <summary>Entries used from FirstStringNumber on.</summary>
    [FieldOffset(0x8FCC)]
    [Source("2C1620 and 2BD520 search this many entries")]
    public int StringNumberCount;

    /// <summary>Number of entries used in the script arrays that are named by a string.</summary>
    [FieldOffset(0xC3D0)]
    [Source("2BD3A0 searches this many entries")]
    public long StringArrayCount;

    [FieldOffset(0xC3D8)]
    [Source("AI Lua IsForceBattleGoal 2BE690 and ClearForceBattleGoal 2BB0B0")]
    public bool IsForceBattleGoal;

    /// <summary>Point the character walks to. It's the character's own position when there is nothing to walk to.</summary>
    [FieldOffset(0xC3E0)]
    [Source("2774C0 copies the next point of RouteManager here, 275280 the character's position")]
    public Vector4 MoveTargetPosition;

    /// <summary>Rotation the character turns to, in radians.</summary>
    [FieldOffset(0xC3F0)]
    [Source("275280 stores the character's own rotation at first")]
    public Vector4 TurnTargetRotation;

    [FieldOffset(0xC420)]
    [Source("26CCF0 starts it at 1, D0D180 sets it")]
    public float PassiveMoveModifier;

    /// <summary>0 when the scripts ask for no movement, 1 to move at half speed, 2 at full speed.</summary>
    [FieldOffset(0xC424)]
    [Source("26EDD0 clears it, 2BFD00 sets it, 3A6B50 moves the character by it")]
    public int MoveRequest;

    [FieldOffset(0xC42C)]
    [Source("AI Lua StartDash 2C1950 and EndDash 2BB370")]
    public bool IsDashing;

    /// <summary>0 none, 1 stop flying, 2 start flying.</summary>
    [FieldOffset(0xC430)]
    [Source("276D10 changes the flying bit of the character for 1 and 2")]
    public int FlyStateRequest;

    /// <summary>The attack the AI asked for and the one that runs.</summary>
    [FieldOffset(0xC438)]
    [Source("289C90 updates it")]
    public AiAttackControl AttackControl;

    /// <summary>Requests that map events send to the AI.</summary>
    [FieldOffset(0xC45C)]
    [Source("288E30 and 2897B0 work on it")]
    public AiEventRequests EventRequests;

    /// <summary>Damage since the last frame.</summary>
    [FieldOffset(0xC474)]
    [Source("274E60 adds the damage of each hit")]
    public float DamageLastFrame;

    /// <summary>Defense of the breakable object the character touches.</summary>
    [FieldOffset(0xC478)]
    [Source("272950 returns it")]
    public int TouchedObjectDefense;

    [FieldOffset(0xC47C)]
    [Source("AI Lua IsTouchBreakableObject")]
    public bool IsTouchingBreakableObject;

    /// <summary>Interrupts that are waiting for the next check.</summary>
    [FieldOffset(0xC480)]
    [Source("279290 turns its bytes into bits of Interrupts")]
    public AiInterruptSources InterruptSources;

    /// <summary>Raises an interrupt when a target leaves a distance or an angle.</summary>
    [FieldOffset(0xC628)]
    [Source("vtable of an embedded CS::CSAiThink+C628, whose own fields aren't traced")]
    public nint OutOfRangeWatcher;

    /// <summary>Gives the targeting system its view of the character.</summary>
    [FieldOffset(0xC938)]
    [Source("272C10 gives it the character through 2FF450")]
    public CSAiTargetingSystemOwner TargetingSystemOwner;

    /// <summary>Finds and remembers the targets.</summary>
    [FieldOffset(0xC950)]
    [Source("26D265 allocates 0x540 bytes for it")]
    public CSTargetingSystem* TargetingSystem;

    /// <summary>The character itself as a target.</summary>
    [FieldOffset(0xC958)]
    [Source("vtable of an embedded CS::CSAiThink::SelfTarget, whose own fields aren't traced")]
    public nint SelfTarget;

    /// <summary>Speed of the current target.</summary>
    [FieldOffset(0xC970)]
    [Source("289650 updates it from the current target each frame")]
    public AiTargetMotion TargetMotion;

    /// <summary>How often the AI changed to the battle state.</summary>
    [FieldOffset(0xD97C)]
    [Source("AI Lua GetChangeBattleStateCount 2BBB00")]
    public int ChangeBattleStateCount;

    /// <summary>True when the current target is the main player of this game.</summary>
    [FieldOffset(0xD9B0)]
    [Source("276E96 stores whether the current target is the main player")]
    public bool IsTargetingMainPlayer;

    /// <summary>Path finding and following.</summary>
    [FieldOffset(0xD9B8)]
    [Source("constructor allocates 0x160 bytes, 2A1600")]
    public CSRouteManager* RouteManager;

    [FieldOffset(0xD9C0)]
    [Source("276D10 gives RouteRequest to RouteManager when it is set, then clears it")]
    public bool HasRouteRequest;

    /// <summary>Where the AI wants to go.</summary>
    [FieldOffset(0xD9C8)]
    [Source("vtable of an embedded CS::CSAiThink+D9C8, whose own fields aren't traced")]
    public nint RouteRequest;

    /// <summary>Last test of the navmesh along a line.</summary>
    [FieldOffset(0xDA00)]
    [Source("vtable of an embedded CS::CSAiThink+DA00, whose own fields aren't traced")]
    public nint MeshLineTest;

    /// <summary>The way back to the start position.</summary>
    [FieldOffset(0xDA60)]
    [Source("2837A0 builds it, AI Lua IsGotHome reads it")]
    public AiBackToHome BackToHome;

    /// <summary>Path finding and following with Havok's navigator. It takes the place of RouteManager when the game has this turned on, otherwise it is null.</summary>
    [FieldOffset(0xDAA0)]
    [Source("272C10 allocates 0x270 bytes for it only when F8BA50 is on")]
    public NavigatorRoute* NavigatorRoute;

    /// <summary>Target the character turns to; -2 for none.</summary>
    [FieldOffset(0xDAC0)]
    [Source("AI Lua TurnTo 2C1C40")]
    public int TurnTarget;

    [FieldOffset(0xDAC4)]
    [Source("AI Lua RequestEmergencyQuickTurn, 275560")]
    public bool IsQuickTurnRequested;

    /// <summary>The character has hardly moved for some seconds although it has a route to follow.</summary>
    [FieldOffset(0xDAC5)]
    [Source("276D10 and 279290 store the result of 2A1BB0 or 294A00, which return the flag that 291540 sets when the distance added up over some seconds is too small; turning on raises an interrupt")]
    public bool IsStuckOnRoute;

    /// <summary>The AI's team, its platoon and calls for help.</summary>
    [FieldOffset(0xDB10)]
    [Source("2853A0")]
    public AiTeamHelp TeamHelp;

    /// <summary>Areas the script watches for targets.</summary>
    [FieldOffset(0xDB48)]
    [Source("269830 checks its areas each frame")]
    public AiAreaObserver AreaObserver;

    /// <summary>Special effects the script watches for.</summary>
    [FieldOffset(0xDB70)]
    [Source("28B2D0 checks its effects each frame")]
    public AiSpecialEffectObserver SpecialEffectObserver;

    /// <summary>Place an event tells the character to go to.</summary>
    [FieldOffset(0xDB90)]
    [Source("275F70 fills it")]
    public CSFixedPosTarget EventMoveTarget;

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0xDBD0)]
    [Source("2D11C0 stores the result of the top goal at 2D1460")]
    public int TopGoalResult;

    /// <summary>Actions on objects the AI wants to do.</summary>
    [FieldOffset(0xDBD8)]
    [Source("constructor allocates 0x40 bytes, 5D40D0")]
    public AiObjActControl* ObjActControl;

    /// <summary>Looks for ladders and keeps track of climbing.</summary>
    [FieldOffset(0xDBE0)]
    [Source("286A80 builds it, 2897D0 updates it")]
    public AiLadderControl LadderControl;

    /// <summary>Watches the map asset the character stands on; it is not a mount.</summary>
    [FieldOffset(0xDC30)]
    [Source("289B30 updates it")]
    public AiAssetBreakWatch GroundAsset;

    /// <summary>Map assets the script watches for breaking.</summary>
    [FieldOffset(0xDCC0)]
    [Source("vtable of an embedded CS::CSAiThink+DCC0, whose own fields aren't traced")]
    public nint ObjBreakObserver;

    /// <summary>Called by Replanning when the AI has to choose its goals again.</summary>
    [FieldOffset(0xDE58)]
    [Source("constructor 26CCF0")]
    public CSIAiReplanningCtrlImpl ReplanCallback;

    /// <summary>Decides when the AI chooses its goals again.</summary>
    [FieldOffset(0xDE68)]
    [Source("276D10 asks it whether to run the goals, 2851E0 updates it")]
    public AiReplanning Replanning;

    /// <summary>Same object as Owner, used to change equipment.</summary>
    [FieldOffset(0xDE88)]
    [Source("272C10 stores the owner here through 289230")]
    public CSComThinkOwner* EquipOwner;

    /// <summary>Time since each attack and its cooldown.</summary>
    [FieldOffset(0xDE90)]
    [Source("26BDB0 adds attacks to it")]
    public AiAttackHistory AttackHistory;

    /// <summary>An action that is asked for again until its time runs out.</summary>
    [FieldOffset(0xE8E0)]
    [Source("AI Lua DoEzAction, 289E00")]
    public AiEzAction EzAction;

    /// <summary>Move only sideways.</summary>
    [FieldOffset(0xE900)]
    [Source("AI Lua SetMoveLROnly 2C1270")]
    public bool IsMoveLROnly;

    /// <summary>Allow movement in every direction.</summary>
    [FieldOffset(0xE902)]
    [Source("AI Lua SetMoveAllDirection_LegWalk2And4 2C1260")]
    public bool IsMoveAllDirection;

    [FieldOffset(0xE910)]
    [Source("AI Lua SetTurnReferenceDirection 2C17F0")]
    public Vector4 TurnReferenceDirection;

    /// <summary>Seconds a dead character still counts as a member of its AI team.</summary>
    [FieldOffset(0xE924)]
    [Source("starts from GameSystemCommonParam.unknown_450, 276C80 counts it down while the character is dead, 273490 tests it above 0")]
    public float DeadTeamCountTime;

    /// <summary>Who adds goals now: 0 normal script code, 1 an interrupt, 2 a goal the game itself starts.</summary>
    [FieldOffset(0xE928)]
    [Source("279290 sets 1 around the interrupts, 2D0BC8 compares the copy in the goal")]
    public int GoalAddSource;

    /// <summary>Debug switches of this AI. Draws: 1 walk and turn direction, 4 numbered map points, 10h distance to where it was created, 40h fixed target position, 80h distance to the home position, 100h more lines and boxes. 8 and 200h are for running the goals step by step.</summary>
    [FieldOffset(0xE92C)]
    [Source("26F010 tests its bits to choose what it draws, 276D10 uses bits 3 and 9 to run the goals step by step")]
    public uint DebugDrawFlags;

    /// <summary>Which debug texts to write for this AI: 1 state, 2 goals, 4 entity ID, 8 or 10h ladder and door flags, 20h initial standby value.</summary>
    [FieldOffset(0xE930)]
    [Source("26F010 combines it with CSWorldAiManager.DebugTextFlags and tests its bits")]
    public uint DebugTextFlags;

    /// <summary>Interrupts of the last check.</summary>
    [FieldOffset(0xE940)]
    [Source("279290 stores Interrupts after the scripts handled them")]
    public ulong LastInterrupts;

    /// <summary>Interrupts to add at the next check.</summary>
    [FieldOffset(0xE948)]
    [Source("279290 adds it to Interrupts, 276D10 clears it")]
    public ulong PendingInterrupts;

    /// <summary>Points the character wanders between.</summary>
    [FieldOffset(0xE958)]
    [Source("constructor 2AA740")]
    public AiWalkAroundPoints WalkAroundPoints;

    /// <summary>Points the character wanders between freely.</summary>
    [FieldOffset(0xEC90)]
    [Source("constructor 2AA770")]
    public AiWalkAroundArea WalkAroundFree;

    /// <summary>Behavior state IDs of this frame, -1 for none.</summary>
    [FieldOffset(0xEFC0)]
    [Source("270B10 returns them")]
    public fixed int BehaviorStateIds[4];

    /// <summary>The patrol route of the character.</summary>
    [FieldOffset(0xEFD0)]
    [Source("275280 fills it for the character's route")]
    public AiMoveRoute MoveRoute;

    /// <summary>Progress on the patrol route.</summary>
    [FieldOffset(0xF008)]
    [Source("AI Lua GetMovePointActionId and StepNextMovePoint")]
    public AiMovePoints MovePoints;
}
