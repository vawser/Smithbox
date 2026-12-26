using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PlayerIns</summary>
[GameClass("NS_SPRJ::PlayerIns", Vtable = 0x2A2B338, Size = 0x2290)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2290)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    /// <summary>Stats, equipment and items of the player.</summary>
    [FieldOffset(0x2000)]
    [Source("menu A33190 prints PlayerNumber and the resurrection points through it; A23550 uses the EquipGameData in it")]
    public PlayerGameData* PlayerGameData;

    /// <summary>State the player was saved in, asked for by the behaviour script; -1 none.</summary>
    [FieldOffset(0x2008)]
    [Source("HKS env 3055 (GetSavedState) returns it; A73B90 copies it from GameMan+AE0")]
    public int SavedState;

    /// <summary>How the player comes back to a safe place after a fall, asked for by the behaviour script; -1 none.</summary>
    [FieldOffset(0x200C)]
    [Source("HKS env 3061 (GetSafePositionReturnState) returns it; 11D70E0 sets it after a fall")]
    public int SafePositionReturnState;

    /// <summary>Controls the character with the player's own input.</summary>
    [FieldOffset(0x2010)]
    [Source("constructor A217A0 creates it (9EAEA0); A2F260 makes it the active manipulator")]
    public ChrManipulator* PadManipulator;

    /// <summary>Controls the character by AI in a network session.</summary>
    [FieldOffset(0x2018)]
    [Source("constructor A217A0")]
    public NetAIManipulator* NetAIManipulator;

    [FieldOffset(0x2020)]
    [Source("constructor A217A0")]
    public PlayerSessionHolder SessionHolder;

    /// <summary>Map ID of the block the player is in, one byte for each part of the name; -1 none.</summary>
    [FieldOffset(0x2048)]
    [Source("A2D6F0 stores it when the map block changes (A73430, A76AB0) and gives it to the budget monitor (10B76A0); getter A29BD0, which 9FAD10 prints as m%02d_%02d_%02d_%02d")]
    public int CurrentBlockId;

    /// <summary>Records movement for bloodstains and ghosts.</summary>
    [FieldOffset(0x2050)]
    [Source("A38C10 creates it for the main player (A3B360) and feeds it each update")]
    public ReplayRecorder* ReplayRecorder;

    /// <summary>Second recorder of movement, for the debug test that leaves a ghost behind.</summary>
    [FieldOffset(0x2058)]
    [Source("A38C10 creates it and uses it with the numbers of the debug menu group LeaveGhost")]
    public ReplayRecorder* LeaveGhostRecorder;

    /// <summary>The worn equipment is applied again at the next update.</summary>
    [FieldOffset(0x2060)]
    [Source("A26150 and the HKS actions that change the equipment style (B32410) set it; A37560 treats the equipment as changed and clears it")]
    public bool IsChrAsmUpdateRequested;

    /// <summary>Seconds until the equipment weight is worked out again.</summary>
    [FieldOffset(0x2068)]
    [Source("A37560 counts it down, then works out the weight of the equipment (79DD90) and sets 1 again")]
    public float EquipLoadCheckTimer;

    /// <summary>Seconds since the used item was last sent to the other players. Left over from multiplayer.</summary>
    [FieldOffset(0x206C)]
    [Source("A37560 adds the frame time and above 3 sends the used item to the other players (8D9760) and clears it")]
    public float UsedItemSendTimer;

    /// <summary>Opacity factor that hides the player while aiming precisely.</summary>
    [FieldOffset(0x2070)]
    [Source("A2F780 raises or lowers it by the frame time between 0 and 1; virtual 408 returns it")]
    public float PrecisionAimOpacity;

    /// <summary>Value given to the decorations of the armour model.</summary>
    [FieldOffset(0x2074)]
    [Source("virtual 400 (A2C230) stores it; A2F780 hands it to all 65 decorations of the armour model (E84AF0)")]
    public float DecoOpacity;

    [FieldOffset(0x2078)]
    [Source("A2C230 sets it with DecoOpacity; A2F780 applies the value and clears it")]
    public bool IsDecoOpacityChanged;

    /// <summary>Reads which item and magic other players use. Left over from multiplayer.</summary>
    [FieldOffset(0x2080)]
    [Source("A37560 calls 8D7530 on it; that writes UsedGoodsId and the magic of the sending player's character")]
    public nint UsedItemPacketReader;

    /// <summary>Receives the hits that other players landed on this player. Left over from multiplayer.</summary>
    [FieldOffset(0x2088)]
    [Source("A37560 gives it to B72A80, which reads hits (8D7B10) and applies each to this character")]
    public nint DamagePacketReader;

    /// <summary>Receives the SpEffects that other players put on this player. Left over from multiplayer.</summary>
    [FieldOffset(0x2090)]
    [Source("A35290 reads SpEffect IDs with it (8D7C40) and applies them (A31480)")]
    public nint SpEffectPacketReader;

    /// <summary>Receives sen from other players. Left over from multiplayer.</summary>
    [FieldOffset(0x2098)]
    [Source("A37560 reads amounts with it (8D7BB0) and gives them to the player with virtual 398")]
    public nint SenPacketReader;

    /// <summary>Not named yet. Seen: set to the result of 991C70; compared with 0; points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x20A0)]
    public ulong Unk_20A0;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; returned by A29E60 virtual NS_SPRJ::PlayerIns[178]; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x20B0)]
    public nint Unk_20B0;

    /// <summary>SpEffects of the equipped accessories.</summary>
    [FieldOffset(0x20B8)]
    [Source("A32790 creates it (A3D880); A341E0")]
    public RingSpEffectEquipCtrl* RingSpEffectEquipCtrl;

    /// <summary>SpEffects of the weapons.</summary>
    [FieldOffset(0x20C0)]
    [Source("A32790 creates it (A3D8D0); A341E0")]
    public WepSpEffectEquipCtrl* WepSpEffectEquipCtrl;

    /// <summary>SpEffects of the armour.</summary>
    [FieldOffset(0x20C8)]
    [Source("A32790 creates it (A3D830); A341E0")]
    public ProSpEffectEquipCtrl* ProSpEffectEquipCtrl;

    /// <summary>SpEffects of the NpcParam row.</summary>
    [FieldOffset(0x20D0)]
    [Source("A32790 creates it (A3D790) from the player's NpcParam row; A341E0")]
    public NpcSpEffectEquipCtrl* PlayerNpcSpEffectEquipCtrl;

    /// <summary>SpEffects for the difficulty of the playthrough.</summary>
    [FieldOffset(0x20D8)]
    [Source("A32790 creates it (A3D740)")]
    public HardModeSpEffectEquipCtrl* HardModeSpEffectEquipCtrl;

    /// <summary>SpEffects for the player's attack power level.</summary>
    [FieldOffset(0x20E0)]
    [Source("A32790 creates it (A3D7E0)")]
    public PlayerAttackGrowthSpEffectCtrl* AttackGrowthSpEffectCtrl;

    /// <summary>The effect of a healing item is attached to the character.</summary>
    [FieldOffset(0x20E8)]
    [Source("A36CC0 attaches the recovery effect of GameSystemParam while SpEffect state 150h is active and sets it, else clears it")]
    public bool IsRecoverySfxAttached;

    /// <summary>Not named yet. Seen: returned by A2A7D0 virtual NS_SPRJ::PlayerIns[5A8]; set to argument rdx; set to 0.</summary>
    [FieldOffset(0x20F0)]
    public ulong Unk_20F0;

    /// <summary>Not named yet. Seen: returned by A2A7E0 virtual NS_SPRJ::PlayerIns[5B0]; set to argument r8; set to -1.</summary>
    [FieldOffset(0x20F8)]
    public uint Unk_20F8;

    /// <summary>Offset of the eye texture, which turns the eyes.</summary>
    [FieldOffset(0x20FC)]
    [Source("menu A33190 item Eye Scroll Offset U V; A2F780 compares it with the model and copies it over")]
    public Vector2 EyeScroll;

    /// <summary>
    /// Plays the face animations.<br/>
    /// Points to a NS_SPRJ::FdpChrFaceAnimModule<br/>
    /// </summary>
    [FieldOffset(0x2108)]
    [Source("A2C2B0 creates it, A353E0 destroys it")]
    public nint FaceAnimModule;

    /// <summary>Fits the skeleton to the gender of the character.</summary>
    [FieldOffset(0x2110)]
    [Source("A2C2B0 creates it (B997A0) and picks the other skeleton by PlayerGameData+B2; debug menu A33190 GenderMapper, \"control of the difference between men and women\"; A37390 runs it")]
    public FdpChrGenderMapper* GenderMapper;

    /// <summary>Lets event scripts address the player.</summary>
    [FieldOffset(0x2118)]
    [Source("A2BD90 creates it (751180) and registers it with the event groups; virtual 7B8 returns it")]
    public EventChrEntity* EventEntity;

    /// <summary>Map block in which the player started to dive; -1 while not diving.</summary>
    [FieldOffset(0x2120)]
    [Source("A37560 stores the map block of the ground when IsUnderwater begins and -1 while it is clear; entering another block then kills the player (9F67D0)")]
    public int DiveBlockId;

    /// <summary>Cost of a resurrection. Only the debug menu uses it.</summary>
    [FieldOffset(0x2124)]
    [Source("debug menu A33190 RevivalCost; constructor sets 10")]
    public int RevivalCost;

    /// <summary>Longest time, in seconds, that the player can lie down and choose between dying and resurrecting.</summary>
    [FieldOffset(0x2128)]
    [Source("debug menu A33190 RevivalTimeLimit; A36A60 copies it to RevivalTimeCount when the wait begins; starts at 15")]
    public float RevivalTimeLimit;

    /// <summary>Seconds left to choose between dying and resurrecting; 0 when not waiting.</summary>
    [FieldOffset(0x212C)]
    [Source("debug menu A33190 RevivalTimeCount; A36A60 counts it down and lets the player die at 0 (9EDA50)")]
    public float RevivalTimeCount;

    /// <summary>Resurrection recast points that go away per second. Starts at 0, and only a debug menu changes it.</summary>
    [FieldOffset(0x2130)]
    [Source("debug menu A33190 RevivalRecastGain; A36A60 takes it times the frame time from the recast points (A23730)")]
    public float RevivalRecastGain;

    /// <summary>Seconds from the deadly hit to the choice between dying and resurrecting.</summary>
    [FieldOffset(0x2134)]
    [Source("debug menu A33190 RevivalReserveTimeLimit; A2CC30 copies it to RevivalReserveTimeCount; the constructor sets 1.8")]
    public float RevivalReserveTimeLimit;

    /// <summary>Seconds left until the choice between dying and resurrecting comes up; -1 when not waiting. SpEffect state 351 holds it at 0.</summary>
    [FieldOffset(0x2138)]
    [Source("debug menu A33190 RevivalReserveTimeCount; A2CC30 starts it with RevivalReserveTimeLimit, called by animation event B53170; A36A60 counts it down and then starts RevivalTimeCount; A2B610 tests for 0 or more")]
    public float RevivalReserveTimeCount;

    /// <summary>The player is drawn from its equipment parts and not from one whole model.</summary>
    [FieldOffset(0x213C)]
    [Source("debug menu A33190 item Enable ChrAsm")]
    public bool IsAsmModelUsed;

    /// <summary>The files of the equipment parts are loaded.</summary>
    [FieldOffset(0x213D)]
    [Source("A361C0 sets it after loading the parts; virtual 60 (A2B5C0) and A2F780 test it")]
    public bool IsAsmModelResLoaded;

    /// <summary>Equipment worn, as used to build the model.</summary>
    [FieldOffset(0x2140)]
    [Source("constructor A217A0 creates it (9CAFA0); virtual 2F0; A26150 asserts it by the name chrAsm")]
    public ChrAsm* ChrAsm;

    /// <summary>Files of the armour and weapon models.</summary>
    [FieldOffset(0x2148)]
    [Source("A2BF20 creates it (E7AAF0)")]
    public ChrAsmModelRes* AsmModelRes;

    /// <summary>Model put together from the armour and weapon models.</summary>
    [FieldOffset(0x2150)]
    [Source("A2C2B0 creates it from AsmModelRes (E66D20)")]
    public ChrAsmModel* AsmModel;

    /// <summary>Not named yet. Seen: set to a new object of 118h bytes; compared with 0; passed as rcx to E72380.</summary>
    [FieldOffset(0x2158)]
    public PlayerIns_2158* Unk_2158;

    [FieldOffset(0x2160)]
    [Source("A2C2B0 creates it, A353E0 destroys it")]
    public MdlObjIdxTrans* MdlObjIdxTrans;

    /// <summary>vtable of an embedded NS_SPRJ::ChrBodyScale, whose own fields aren't traced</summary>
    [FieldOffset(0x2168)]
    public nint ChrBodyScale;

    /// <summary>Scales of the body parts from the character's face settings.</summary>
    [FieldOffset(0x2170)]
    [Source("A27460 prints scale 0 to 6 from here; A37560 copies them from the face data")]
    public fixed float BodyScales[7];

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x2190)]
    public byte Unk_2190;

    /// <summary>Copy of the equipment for the debug menu; null until that menu is made.</summary>
    [FieldOffset(0x2198)]
    [Source("debug menu A33190 creates it from ChrAsm (A095D0); A37560 keeps it like ChrAsm")]
    public DbgMenuChrAsm* DebugChrAsmMenu;

    /// <summary>Time without damage left (seconds). Starts at 10 when the player is created.</summary>
    [FieldOffset(0x21A0)]
    [Source("the constructor A217A0 sets 10; A37560 counts it down; A2B2D0 answers invincible while it is above 0")]
    public float InvincibleTimer;

    /// <summary>Durability level a weapon fell to in this frame, one for each equipment slot. Only the first 12, the weapon slots, are used. Left over; weapons don't break in this game.</summary>
    [FieldOffset(0x21A4)]
    [Source("A23550 and A30A00 store the durability level (A25980) of a weapon under its slot in ChrAsm, 0 to 11; A38C10 clears all; A2A940 returns it")]
    public fixed byte WeaponDurabilityStates[17];

    /// <summary>Not named yet. Seen: subss a calculation with NS_SPRJ::PlayerIns+21BC; used in addss with a calculation with the result of BFBF50; set to 0.</summary>
    [FieldOffset(0x21B8)]
    public float Unk_21B8;

    /// <summary>Not named yet. Seen: set to the result of BFBF50.</summary>
    [FieldOffset(0x21BC)]
    public float Unk_21BC;

    /// <summary>First event flag of an old system for saved humanity. Left over.</summary>
    [FieldOffset(0x21C0)]
    [Source("debug menu A33190 item SaveHumanity FlagTop")]
    public int SaveHumanityFlagTop;

    /// <summary>
    /// Bit 0: IsReplayRecording. The movement of the player is being recorded for bloodstains and ghosts (the constructor and 6D7570 set it; A38C10 feeds ReplayRecorder while it is set and clears it on an animation flag of the main player)<br/>
    /// Bit 1: IsSosMenuEventPending. A summon menu event is running. Left over from multiplayer (A26540 sets it when it starts the menu event SprjLuaEventConditionSosMenu, which clears it at its end (66F4A0))<br/>
    /// Bit 2: IsAsmModelUpdateRequested. The equipment parts of the model are applied again at the next update (A37480 and A39030 set it after equipment changes; A2F780 updates the parts and clears it)<br/>
    /// </summary>
    [FieldOffset(0x21C4)]
    public byte Flags_21C4;
    public readonly bool IsReplayRecording => (Flags_21C4 >> 0 & 1) != 0;
    public readonly bool IsSosMenuEventPending => (Flags_21C4 >> 1 & 1) != 0;
    public readonly bool IsAsmModelUpdateRequested => (Flags_21C4 >> 2 & 1) != 0;

    /// <summary>Not named yet. Seen: returned by A2A390 virtual NS_SPRJ::PlayerIns[528]; set to argument rdx; set to -1.</summary>
    [FieldOffset(0x21C8)]
    public uint Unk_21C8;

    /// <summary>Not named yet. Seen: returned by A2A380 virtual NS_SPRJ::PlayerIns[538]; copied to another object.</summary>
    [FieldOffset(0x21D0)]
    public Vector4 Unk_21D0;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0x21E4)]
    public byte Unk_21E4;

    /// <summary>Stamina used while sneaking, in percent. Always 200 unless changed from outside.</summary>
    [FieldOffset(0x21EC)]
    [Source("A240E0 and A25E00 scale the stamina used with it while FdpDataExModule.IsStealth is set; only the constructor A217A0 stores it, with 200")]
    public int StealthStaminaUseRate;

    /// <summary>Stamina recovered while sneaking, in percent. Always 50 unless changed from outside.</summary>
    [FieldOffset(0x21F0)]
    [Source("A2A5D0 and A25E00 scale the stamina gained with it while FdpDataExModule.IsStealth is set; only the constructor A217A0 stores it, with 50")]
    public int StealthStaminaRecoverRate;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 98; points to an object: calls its virtual 80.</summary>
    [FieldOffset(0x21F8)]
    public ulong Unk_21F8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x2200)]
    public byte Unk_2200;

    /// <summary>Seconds for which another player stays invisible after joining. Left over from multiplayer.</summary>
    [FieldOffset(0x2208)]
    [Source("vtable of an embedded FD4::FD4Time, whose own fields aren't traced")]
    public nint JoinHideTime;

    /// <summary>Another player who joined may be shown.</summary>
    [FieldOffset(0x2218)]
    [Source("A2F780 sets it when JoinHideTime is over")]
    public bool IsJoinHideDone;

    /// <summary>Not named yet. Seen: returned by A295B0 virtual NS_SPRJ::PlayerIns[3E0]; inc; set to 0.</summary>
    [FieldOffset(0x221C)]
    public uint Unk_221C;

    /// <summary>0 while HP is above the low HP limit, 1 in the update it falls below, 2 after that.</summary>
    [FieldOffset(0x2220)]
    [Source("A36810 compares the HP with TentativePlayerParam.DyingHp each update")]
    public byte DyingState;

    /// <summary>This player, for the part that starts here.</summary>
    [FieldOffset(0x2240)]
    [Source("constructor A217A0 stores the player itself; A2F3C0 and A2CAF0 work through it")]
    public PlayerIns* SelfPlayer;

    /// <summary>Not named yet. Seen: compared with 0; set to 100h; set to 0.</summary>
    [FieldOffset(0x2248)]
    public byte Unk_2248;

    /// <summary>Not named yet. Seen: tested for 0; set to FFh; set to 1.</summary>
    [FieldOffset(0x2250)]
    public byte Unk_2250;

    /// <summary>Writes blood messages. Left over from multiplayer.</summary>
    [FieldOffset(0x2258)]
    [Source("constructor A217A0")]
    public CSBloodMessageCreater* BloodMessageCreater;

    [FieldOffset(0x2264)]
    [Source("debug menu A33040 item Draw Weapon Dammy Polygon All")]
    public bool DebugDrawWeaponDummyPolygons;

    [FieldOffset(0x2265)]
    [Source("debug menu A33040 item Draw BloodMarkPos")]
    public bool DebugDrawBloodMarkPosition;

    [FieldOffset(0x2266)]
    [Source("debug menu A33040 item Draw Weapon Aabb All")]
    public bool DebugDrawWeaponAabbs;

    [FieldOffset(0x2267)]
    public byte Unk_2267;

    /// <summary>Debug: moves the mouth as a test.</summary>
    [FieldOffset(0x2268)]
    [Source("debug menu A33190 item LipsyncTest")]
    public bool DebugLipsyncTest;

    /// <summary>Overrides CharaInitParam.npcPlayerDrawType; 0 none.</summary>
    [FieldOffset(0x226C)]
    [Source("debug menu A33040, forced look of the player; A361C0 and A2E290 use it before the character's own type when above 0")]
    public int NpcPlayerDrawType;

    /// <summary>Debug: seconds of movement to record for the ghost test.</summary>
    [FieldOffset(0x2270)]
    [Source("debug menu A33190 group LeaveGhost, recording time")]
    public float LeaveGhostRecordTime;

    /// <summary>Debug: seconds recorded so far.</summary>
    [FieldOffset(0x2274)]
    [Source("A38C10 adds the frame time and compares it with LeaveGhostRecordTime")]
    public float LeaveGhostElapsedTime;

    /// <summary>Debug: 1 while the ghost test records, 2 when it is done.</summary>
    [FieldOffset(0x2278)]
    [Source("A38C10 records while it is 1 and sets 2 at the end")]
    public int LeaveGhostState;
}
