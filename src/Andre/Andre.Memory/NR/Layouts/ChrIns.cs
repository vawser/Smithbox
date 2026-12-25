using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrIns</summary>
[GameClass("CS::ChrIns", Vtable = 0x2C0BA90, Size = 0x5A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5A0)]
public unsafe struct ChrIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>Entry of the character in its character set: the character, its load state and whether it is enabled or gone.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 3C6130 stores the entry; 3D57B0, 3D8620 and 3CE970 read and change its flags at 0A")]
    public nint ChrSetEntry;

    /// <summary>State of the character that is kept when it is unloaded.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 3C6130 creates it; 3D57B0 resets it")]
    public ChrSavedState* SavedState;

    /// <summary>Backread state set by an event.</summary>
    [FieldOffset(0x28)]
    [Source("EMEVD 2004[29] writes it (608D80)")]
    public byte BackreadState;

    /// <summary>Backread state used when no event sets one.</summary>
    [FieldOffset(0x29)]
    [Source("EMEVD 2004[35] Set Character Default Backread State writes it (607F50)")]
    public byte DefaultBackreadState;

    /// <summary>Points to a FD4::FD4StepTemplateInterface&lt;FD4::FD4StepBaseInterface&gt;</summary>
    [FieldOffset(0x30)]
    public nint FD4StepTemplateInterface_FD4StepBaseInterface;

    /// <summary>Map block of the ground the character stands on; -1 none.</summary>
    [FieldOffset(0x38)]
    [Source("3D65F0 writes the block of the ground stood on")]
    public int GroundBlock;

    /// <summary>Last valid value of GroundBlock.</summary>
    [FieldOffset(0x3C)]
    [Source("3D65F0 moves GroundBlock here before a change")]
    public int PreviousGroundBlock;

    /// <summary>Map the ground belongs to. In the open world this is the map tile the ground was placed in.</summary>
    [FieldOffset(0x40)]
    [Source("3D65F0 writes it with the ground; 3D7190 copies it to C0")]
    public int GroundMapId;

    /// <summary>Last valid value of GroundMapId.</summary>
    [FieldOffset(0x44)]
    [Source("3D65F0 moves GroundMapId here before a change")]
    public int PreviousGroundMapId;

    /// <summary>Draw mask of the map block the character is in.</summary>
    [FieldOffset(0x50)]
    [Source("virtual 430 (3C7B30) stores the draw mask of the map block and gives it to the model; compared with PlayerChrMask of WorldChrMan")]
    public nint BlockDrawMask;

    /// <summary>The character's model. A player's is a CSChrAsmModelIns.</summary>
    [FieldOffset(0x58)]
    [Source("same use as in ER, function 3C6130")]
    public CSChrModelIns* ModelIns;

    [FieldOffset(0x60)]
    [Source("PlayerCtrl on a player")]
    public ChrCtrl* ChrCtrl;

    /// <summary>NpcParam row the character was created with.</summary>
    [FieldOffset(0x68)]
    [Source("same use as in ER, function 399D10")]
    public int NpcParamId;

    /// <summary>Number of the character model (c0100 is 100).</summary>
    [FieldOffset(0x6C)]
    [Source("parsed from the \"cXXXX\" name; debug text prints it as c%04d")]
    public int ModelId;

    /// <summary>Role of the character: host, phantoms, invaders and so on.</summary>
    [FieldOffset(0x70)]
    [Source("same use as in ER, function 3C6130")]
    public int ChrType;

    /// <summary>Team deciding who is an enemy or a friend.</summary>
    [FieldOffset(0x74)]
    [Source("EMEVD 2004[02] Set Character Team Type writes it (8D5AF0)")]
    public byte TeamType;

    /// <summary>First half of the handle that names the character to other players.</summary>
    [FieldOffset(0x78)]
    [Source("first half of the handle that 3D7190 sends with 4E78C0")]
    public int NetHandleLow;

    /// <summary>Second half of the handle that names the character to other players; -1 none.</summary>
    [FieldOffset(0x7C)]
    [Source("second half of the handle that 3D7190 sends with 4E78C0")]
    public int NetHandleHigh;

    /// <summary>Position the character was created at.</summary>
    [FieldOffset(0x80)]
    [Source("3D7130 writes it at the end of the EnemyIns and PlayerIns constructors; 3D7AF0 moves it with the world origin")]
    public Vector4 CreatePosition;

    /// <summary>Position where the character first stood on ground; CreatePosition until then.</summary>
    [FieldOffset(0x90)]
    [Source("3D7130 starts it as CreatePosition; 3DFE00 replaces it with the current position the first time the character stands on ground")]
    public Vector4 FirstGroundPosition;

    /// <summary>Rotation the character was created with, replaced by its rotation when it first stands on ground.</summary>
    [FieldOffset(0xA0)]
    [Source("3D7130 writes its second argument here; 3DFE00 replaces it together with 90")]
    public Vector4 CreateRotation;

    [FieldOffset(0xB0)]
    [Source("state machine 333 DT取得")]
    public float DeltaTime;

    /// <summary>Update frequency forced by an event; used while IsUpdateFrequencyForced is set.</summary>
    [FieldOffset(0xB4)]
    [Source("EMEVD 2004[34] Set Network Update Rate writes it with bit 1F2.0 (3CE790)")]
    public int UpdateFrequency;

    /// <summary>Map that FirstGroundPosition belongs to.</summary>
    [FieldOffset(0xC0)]
    [Source("3D7190 copies GroundMapId here and sends it with FirstGroundPosition; 3D86F0 and 3DFE00 store it with the ground")]
    public int FirstGroundMapId;

    [FieldOffset(0xC8)]
    public CSTargetVelocityRecorder* TargetVelocityRecorder;

    /// <summary>The recorder of the character's velocity starts again at the next update.</summary>
    [FieldOffset(0xD0)]
    [Source("3DA620, 3DA8E0 and 3DA9B0 set it; 3E2EF0 tests it and resets the recorder at C8")]
    public bool IsVelocityRecorderResetRequested;

    [FieldOffset(0xD1)]
    [Source("state machine 1118 ロック中か")]
    public byte IsLockedOn;

    /// <summary>Position of the point locked on to.</summary>
    [FieldOffset(0xE0)]
    [Source("757D20 (LockTgtManImp) writes it")]
    public Vector4 LockTargetPosition;

    /// <summary>Lock-on points switched off, one bit for each of the dummy polys 220 to 227.</summary>
    [FieldOffset(0xF0)]
    [Source("EMEVD 2004[50] Set Lock On Point clears or sets a bit (609640)")]
    public byte DisabledLockPoints;

    /// <summary>Part of a stamina point left over from the last frame.</summary>
    [FieldOffset(0xF4)]
    [Source("3E2580 adds it to the stamina recovered and keeps the part below 1 here")]
    public float StaminaRecoveryFraction;

    /// <summary>Multiplier of the stamina recovery, from the equip load for players.</summary>
    [FieldOffset(0xF8)]
    [Source("675D20 writes the equip load rate; 3E2580 multiplies the stamina recovery by it")]
    public float StaminaRecoveryRate;

    /// <summary>Effects shown instead of those of the used item; -1 none.</summary>
    [FieldOffset(0x17C)]
    [Source("489FF0 takes the effect of an item's stage 0, 1 or 2 from here before the param's own; the constructor sets -1")]
    public fixed int GoodsSfxIds[3];

    [FieldOffset(0x190)]
    [Source("SpEffect give trace")]
    public SpecialEffect* SpecialEffect;

    /// <summary>Handle of the last character that attacked it; -1 none.</summary>
    [FieldOffset(0x198)]
    [Source("43BE60 and 431B30 store the handle of the attacker, 442810 sets -1 for a fall; 3DCD00 looks it up")]
    public ulong LastAttackerHandle;

    /// <summary>Number in the character's name, cXXXX, as it was created.</summary>
    [FieldOffset(0x1B0)]
    [Source("3E1D60, 3DADE0 and 3E2580 compare it with 3180, 7530 and 10")]
    public int CharacterId;

    [FieldOffset(0x1B8)]
    [Source("table of the character's modules")]
    public ChrModules* Modules;

    /// <summary>Effects started by animation events that go on for some time.</summary>
    [FieldOffset(0x1C0)]
    [Source("getter 3D5290, used by the animation events 415710, 415920 and 415B30; 3E2EF0 updates it")]
    public ChrAnimEventEffects* AnimEventEffects;

    /// <summary>A character that is too far away becomes active again inside this horizontal distance (square of metres).</summary>
    [FieldOffset(0x1C8)]
    [Source("3D27B0: (deactivate distance - 10 m) squared; 3D3420 compares it with 418")]
    public float ReactivateDistanceSquared;

    /// <summary>Beyond this horizontal distance the character stops being active (square of metres).</summary>
    [FieldOffset(0x1CC)]
    [Source("3D27B0: NpcParam.deactivateDist squared; 3D3420 compares it with 418")]
    public float DeactivateDistanceSquared;

    /// <summary>Distance set by an event inside which the character becomes active (square of metres); -1 none.</summary>
    [FieldOffset(0x1D0)]
    [Source("EMEVD 2004[63] writes it (6086D0, 3D5E90); 3D3420 uses it instead of 1C8 when 0 or more")]
    public float EnableDistanceSquared;

    /// <summary>Distance set by an event beyond which the character stops being active (square of metres); -1 none.</summary>
    [FieldOffset(0x1D4)]
    [Source("EMEVD 2004[84] writes it (608700, 3D63A0); 3D3420 uses it instead of 1CC when 0 or more")]
    public float DisableDistanceSquared;

    /// <summary>The active condition bits gathered for the next frame.</summary>
    [FieldOffset(0x1D8)]
    [Source("the checks set bits here; 3D8AC0 moves it to 1DC once a frame")]
    public uint NextActivateConditions;

    /// <summary>
    /// Bit 0: IsDrawGroupReady. Clear: not active because its draw groups are off (debug text 描画グループ when clear (3DDE90))<br/>
    /// Bit 1: IsGroundStable. Clear: not active because the collision under it isn't loaded (debug text ヒット不安定 when clear (3DDE90))<br/>
    /// Bit 2: IsInActiveDistance. Clear: not active because it is too far away (debug text 距離 when clear (3DDE90))<br/>
    /// Bit 4: IsBackreadEnabled. Clear: not active because its backread is off (debug text バックリード無効 when clear (3DDE90))<br/>
    /// Bit 5: IsPatrolLeaderActive. Clear: not active because the leader of its patrol is off (debug text 巡回リーダー無効 when clear (3DDE90))<br/>
    /// Bit 6: IsNotGone. Clear: not active because it is dead and gone (debug text 消滅死亡 when clear (3DDE90); bit 7 in ER)<br/>
    /// Bit 7: IsWithinChrLimit. Clear: not active because characters with a better evaluation score filled the limit (debug text 評価値足切り when clear (3DDE90); its own bit in ER's next byte)<br/>
    /// </summary>
    [FieldOffset(0x1DC)]
    public byte Flags_1DC;
    public readonly bool IsDrawGroupReady => (Flags_1DC >> 0 & 1) != 0;
    public readonly bool IsGroundStable => (Flags_1DC >> 1 & 1) != 0;
    public readonly bool IsInActiveDistance => (Flags_1DC >> 2 & 1) != 0;
    public readonly bool IsBackreadEnabled => (Flags_1DC >> 4 & 1) != 0;
    public readonly bool IsPatrolLeaderActive => (Flags_1DC >> 5 & 1) != 0;
    public readonly bool IsNotGone => (Flags_1DC >> 6 & 1) != 0;
    public readonly bool IsWithinChrLimit => (Flags_1DC >> 7 & 1) != 0;

    /// <summary>The active condition bits before their last change.</summary>
    [FieldOffset(0x1E0)]
    [Source("3D8AC0 copies 1DC here when the new bits in 1D8 differ from it")]
    public uint PreviousActivateConditions;

    /// <summary>Seconds until ActivateState ends.</summary>
    [FieldOffset(0x1E4)]
    [Source("3C74F0 and 3CD840 set 3 or 5; 3D8320 counts it down and ends the state at 0")]
    public float ActivateStateTimeLeft;

    /// <summary>0 off, 1 active, 2 being switched off because it is dead and gone, 3 fading in, 4 fading out.</summary>
    [FieldOffset(0x1E8)]
    [Source("3CD840 sets 2 (5 s) and 4 (3 s), 3C74F0 sets 3 (3 s) or 1; 3D8320 ends states 2, 3 and 4 when the time is over")]
    public int ActivateState;

    /// <summary>Not named yet. Seen: set to BF800000h.</summary>
    [FieldOffset(0x1EC)]
    public float Unk_1EC;

    [FieldOffset(0x1F0)]
    [Source("state machine 399 被弱点属性攻撃値を取得")]
    public ushort WeakAttributeAttack;

    /// <summary>
    /// Bit 0: IsUpdateFrequencyForced. Set: UpdateFrequency replaces the distance based rate (3CE790 writes it with B4 (EMEVD 2004[34]); debug text 更新頻度指定 (3DE450))<br/>
    /// Bit 1: IsUpdateForced. Set: the next update runs whatever the distance. That update clears it (debug text 強制更新 (3DE450); 3C74F0, 6015F0 and 60B390 set it, 3E2580 clears it)<br/>
    /// Bit 2: IsReducedUpdate. Only a part of the update was run in this frame because the character isn't active (3D9900 and 3DA3D0 set it when only the short update runs; 3BDAC0 tests it)<br/>
    /// Bit 3: IsInMapDisplayGroup. At least one of its display groups is on (3DC730 sets it when DisplayGroups shares a bit with the groups of the map (C6B310))<br/>
    /// Bit 4: IsInView. The character is inside the view of the camera (3DC730 sets it when the sphere around the character passes the view test 21A23A0 of WorldChrMan+17620; characters without it get a higher UpdatePriority value)<br/>
    /// Bit 5: FlyingMove (state machine 264 飛行移動状態取得)<br/>
    /// Bit 6: HasStoodOnGround. FirstGroundPosition and FirstGroundHandle are filled in (3DFE00 sets it when it stores FirstGroundPosition and FirstGroundHandle; the revive functions 3D5410 and 3D55D0 clear it)<br/>
    /// Bit 7: IsFadeOnEnable. Fades in and out when enabled or disabled; clear: appears at once (EMEVD 2004[73] Set Character Fade On Enable (3D64D0))<br/>
    /// </summary>
    [FieldOffset(0x1F2)]
    public byte Flags_1F2;
    public readonly bool IsUpdateFrequencyForced => (Flags_1F2 >> 0 & 1) != 0;
    public readonly bool IsUpdateForced => (Flags_1F2 >> 1 & 1) != 0;
    public readonly bool IsReducedUpdate => (Flags_1F2 >> 2 & 1) != 0;
    public readonly bool IsInMapDisplayGroup => (Flags_1F2 >> 3 & 1) != 0;
    public readonly bool IsInView => (Flags_1F2 >> 4 & 1) != 0;
    public readonly bool FlyingMove => (Flags_1F2 >> 5 & 1) != 0;
    public readonly bool HasStoodOnGround => (Flags_1F2 >> 6 & 1) != 0;
    public readonly bool IsFadeOnEnable => (Flags_1F2 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsDisplayMaskOverridden. The visible parts of the model come from an event and not from the param (EnemyIns virtual 448 (4DB4B0) sets it and keeps the mask at EnemyIns+5F8; virtuals 5A0, 5A8 and 5B0 clear it)<br/>
    /// Bit 1: PrecisionAiming (state machine 234 精密射撃中か)<br/>
    /// Bit 3: IsVisible. Clear: the model isn't drawn (EMEVD 2012[01] Activate Map Part writes it for a character (608EC0); 3D3840 returns false without it and 3DFDC0 passes that to the model)<br/>
    /// Bit 4: IsInvincible. Takes no damage, set by an event, a respawn or a multiplayer warp (EMEVD 2004[15] Set Character Invincibility (600E70); 3DF380 makes attacks fail when set)<br/>
    /// Bit 6: IsInBattleGroup. Belongs to a battle group, which is told when it dies (3D5EE0 writes it for CSBattleGroupMan (37F980); the death code 3CD330 tells CSBattleGroupMan (37FEE0) when set)<br/>
    /// Bit 7: IsBloodStainHolder. Carries the runes a player lost and has the SpEffect for that (3C9980 gives it GameSystemCommonParam.bloodStainHolderSpEffectId and sets the bit; 3CD330 removes the effect at death and clears it)<br/>
    /// </summary>
    [FieldOffset(0x1F3)]
    public byte Flags_1F3;
    public readonly bool IsDisplayMaskOverridden => (Flags_1F3 >> 0 & 1) != 0;
    public readonly bool PrecisionAiming => (Flags_1F3 >> 1 & 1) != 0;
    public readonly bool IsVisible => (Flags_1F3 >> 3 & 1) != 0;
    public readonly bool IsInvincible => (Flags_1F3 >> 4 & 1) != 0;
    public readonly bool IsInBattleGroup => (Flags_1F3 >> 6 & 1) != 0;
    public readonly bool IsBloodStainHolder => (Flags_1F3 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsDeathForced. An event killed the character (inferred: 3CE6D0 sets it, used by EMEVD 2004[04] Force Character Death; the revive functions clear it)<br/>
    /// Bit 1: IsItemRewardGiven. The item drop was given already, or must not be given (EMEVD 2004[04] Force Character Death sets it with 1F4.2 when no rewards are wanted (6013D0); 3CE810 (Force Character Treasure) clears it before it rolls the drop)<br/>
    /// Bit 2: IsRuneRewardGiven. The runes were given already, or must not be given (3DE710 (runes) tests it and sets it afterwards)<br/>
    /// Bit 3: IsDeathCounted. The kill was counted already (3DD3D0 sets it after it counted the kill once)<br/>
    /// Bit 4: IsGroundTreatedUnsafe. An area of the map says that the ground here isn't safe to return to (setter 3D7510; 3E3490 gives reason 1 with it)<br/>
    /// Bit 5: IsAlwaysDrawn. Drawn whatever the display groups say (EMEVD 2004[54] Set Always Draw Character writes it (607F90); 3C74F0 and 3DFE00 then use full display groups)<br/>
    /// Bit 6: IsHpBarHidden. An event hides the HP bar (setter 3CD780, getter 3D3230; the chain of EMEVD 2004[30] ends there (600CE0))<br/>
    /// Bit 7: IsGroundSafe. The ground under the character is of a kind that is safe to return to (3E0A00 and 3D65F0 set it from the ground; 3E3490 gives reason 4 without it)<br/>
    /// </summary>
    [FieldOffset(0x1F4)]
    public byte Flags_1F4;
    public readonly bool IsDeathForced => (Flags_1F4 >> 0 & 1) != 0;
    public readonly bool IsItemRewardGiven => (Flags_1F4 >> 1 & 1) != 0;
    public readonly bool IsRuneRewardGiven => (Flags_1F4 >> 2 & 1) != 0;
    public readonly bool IsDeathCounted => (Flags_1F4 >> 3 & 1) != 0;
    public readonly bool IsGroundTreatedUnsafe => (Flags_1F4 >> 4 & 1) != 0;
    public readonly bool IsAlwaysDrawn => (Flags_1F4 >> 5 & 1) != 0;
    public readonly bool IsHpBarHidden => (Flags_1F4 >> 6 & 1) != 0;
    public readonly bool IsGroundSafe => (Flags_1F4 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsOnSafeGround. Stands on ground that is safe to return to (3E3490 works it out every frame; the replay recorder 4F0360 and C3C810 only store a position when it is set)<br/>
    /// Bit 1: IsPositionResetRequested (EMEVD 2004[81] Reset Character Position sets it (3DA700); 3E1F20 and 3E3820 clear it when done)<br/>
    /// Bit 3: IsTransformed. A Mimic's Veil effect is active (SpEffect state 95) (3DADE0: SpEffect state 95 is active)<br/>
    /// Bit 4: IsCharmed. A charm effect is active (SpEffect state 132) (3DADE0: SpEffect state 132 is active; the AI is reset when it changes)<br/>
    /// Bit 5: IsSpiritForm. A spirit form effect is active (SpEffect state 432); hits use another material (SpEffect state 432 is active, also set for Revenant summons; 459240 then takes another defence material)<br/>
    /// Bit 6: IsIronFlesh. An Iron Flesh effect is active (SpEffect state 134); hits use another material (3DADE0: SpEffect state 134 is active)<br/>
    /// </summary>
    [FieldOffset(0x1F5)]
    public byte Flags_1F5;
    public readonly bool IsOnSafeGround => (Flags_1F5 >> 0 & 1) != 0;
    public readonly bool IsPositionResetRequested => (Flags_1F5 >> 1 & 1) != 0;
    public readonly bool IsTransformed => (Flags_1F5 >> 3 & 1) != 0;
    public readonly bool IsCharmed => (Flags_1F5 >> 4 & 1) != 0;
    public readonly bool IsSpiritForm => (Flags_1F5 >> 5 & 1) != 0;
    public readonly bool IsIronFlesh => (Flags_1F5 >> 6 & 1) != 0;

    /// <summary>
    /// Bit 0: IsOnMovingObject. Stands on a map object that can carry it along, such as a lift (3E0670 clears it and sets it when the object stood on can carry characters)<br/>
    /// Bit 1: IsGravityDisabledAfterFade. Gravity is switched off once the character has faded out (the fade-out 3CE090 writes it from its last argument; 3E2020 tests it when FadeOpacity reaches 0 and then sets byte 1E7 of the physics module)<br/>
    /// Bit 2: IsPlacedInMap. The character comes from a map part and keeps the map block of that part (constructor sets it when the character has a map part; 3C7B30 and 3D65F0 test it)<br/>
    /// Bit 3: HasEventPartsDamage. An event gave the character damageable parts; their HP is adjusted to its max HP rate once a second (3D6560 sets it when EMEVD 2004[22] Create NPC Part runs (617CD0); 3E0AB0 tests it)<br/>
    /// Bit 4: IsFallDeath. Falling to death (3D73A0 sets it and stores the height in 244 (callers 36D5D0, 4583A0, 458960 and 461650); 3E2EF0 clears it above that height)<br/>
    /// Bit 5: IsEnableStateChanged. Enabled or disabled since the last update (inferred: 3D63D0, 3D64A0 and 3D57B0 set it, 3D8320 clears it)<br/>
    /// Bit 6: IsSetUp. The character is loaded and set up in the world (virtual 50 (3C74F0) sets it, virtual 58 (3CD090) clears it)<br/>
    /// Bit 7: IsBeyondSoundDistance. Too far away for its sounds (3E2EF0 sets it past NpcParam.enableSoundObjDist, with 1.5 or 5 m of play, and when ChrCtrl is switched off)<br/>
    /// </summary>
    [FieldOffset(0x1F6)]
    public byte Flags_1F6;
    public readonly bool IsOnMovingObject => (Flags_1F6 >> 0 & 1) != 0;
    public readonly bool IsGravityDisabledAfterFade => (Flags_1F6 >> 1 & 1) != 0;
    public readonly bool IsPlacedInMap => (Flags_1F6 >> 2 & 1) != 0;
    public readonly bool HasEventPartsDamage => (Flags_1F6 >> 3 & 1) != 0;
    public readonly bool IsFallDeath => (Flags_1F6 >> 4 & 1) != 0;
    public readonly bool IsEnableStateChanged => (Flags_1F6 >> 5 & 1) != 0;
    public readonly bool IsSetUp => (Flags_1F6 >> 6 & 1) != 0;
    public readonly bool IsBeyondSoundDistance => (Flags_1F6 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsSoundStopRequested. The character just got too far away for its sounds; they are stopped at the next update (3E2EF0 sets it together with 1F6.7; 3E2460 clears it and calls 426900, which stops the sounds)<br/>
    /// Bit 2: HasBeenUpdated. Updated at least once since it was set up (3E2EF0 sets it, 3CD090 clears it)<br/>
    /// Bit 3: IsRevenantSummon. A spirit of the Revenant's family (389000 sets it; its caller 3861A0 takes the BuddyParam row from PlayerCommonParam.revenantSummonX_BuddyParamId)<br/>
    /// Bit 7: IsWaterInteractionEnabled. Makes ripples in water (constructor sets it from the debug property ChrIns.WaterInteraction.EnableAll; 3D8320 tests it before the ripples (3E0F80))<br/>
    /// </summary>
    [FieldOffset(0x1F7)]
    public byte Flags_1F7;
    public readonly bool IsSoundStopRequested => (Flags_1F7 >> 0 & 1) != 0;
    public readonly bool HasBeenUpdated => (Flags_1F7 >> 2 & 1) != 0;
    public readonly bool IsRevenantSummon => (Flags_1F7 >> 3 & 1) != 0;
    public readonly bool IsWaterInteractionEnabled => (Flags_1F7 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: HasLastWaterInteractionPosition. LastWaterInteractionPosition is filled in (3E0F80)<br/>
    /// Bit 1: IsDistanceBasedAuthority. The nearby player gets a higher priority to control it over the network (EMEVD 2004[70] sets it (3D64C0); 3D0440 tests it for the priority)<br/>
    /// Bit 2: IsDisabledOnHitUnload. Disabled when the collision under it is unloaded (EMEVD 2004[69] sets it (609250); 3D39C0 tests it)<br/>
    /// Bit 3: IsMountInactive. The character doesn't take part because of the character it is ridden by (inferred: 3D64A0, called only by 4815A0 of the ride module; the activity check 3D3840 treats it like a disabled character)<br/>
    /// Bit 4: IsWithinSoundLoadDistance. Near enough to have its sounds loaded (3D8AC0 sets it inside NpcParam.enableSoundObjDist plus 10 m and copies it to ChrRes+11E)<br/>
    /// Bit 5: IsOverActivateThreshold. The evaluation score is over the limit of the region (3DC730 sets it when EvaluationScore reaches the threshold of CSOpenChrActivateThresholdRegionManImpl (B9B960))<br/>
    /// Bit 7: IsExecutorBeast. The beast the Executor turns into (457880 sets it on the character created from PlayerCommonParam.executorBeastNpcParamId)<br/>
    /// </summary>
    [FieldOffset(0x1F8)]
    public byte Flags_1F8;
    public readonly bool HasLastWaterInteractionPosition => (Flags_1F8 >> 0 & 1) != 0;
    public readonly bool IsDistanceBasedAuthority => (Flags_1F8 >> 1 & 1) != 0;
    public readonly bool IsDisabledOnHitUnload => (Flags_1F8 >> 2 & 1) != 0;
    public readonly bool IsMountInactive => (Flags_1F8 >> 3 & 1) != 0;
    public readonly bool IsWithinSoundLoadDistance => (Flags_1F8 >> 4 & 1) != 0;
    public readonly bool IsOverActivateThreshold => (Flags_1F8 >> 5 & 1) != 0;
    public readonly bool IsExecutorBeast => (Flags_1F8 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsLocalPlayerBeast. The Executor's beast of the player on this machine (457880 sets it; 3D3FE0 then returns true and 3D42A0 looks at it too)<br/>
    /// Bit 3: IsOutsideSafeZone. The character stands outside the circle or area that is still safe (3E2580 stores the result of 68C500 of the play area; SpEffectParam.isOnlyOutsideSafeZone needs it (50F740))<br/>
    /// Bit 6: IsRebornBuddy. A dead enemy raised again as an ally by necromancy (3918D0 (CSRebornBuddyMan) sets it on the character it creates)<br/>
    /// </summary>
    [FieldOffset(0x1F9)]
    public byte Flags_1F9;
    public readonly bool IsLocalPlayerBeast => (Flags_1F9 >> 0 & 1) != 0;
    public readonly bool IsOutsideSafeZone => (Flags_1F9 >> 3 & 1) != 0;
    public readonly bool IsRebornBuddy => (Flags_1F9 >> 6 & 1) != 0;

    /// <summary>
    /// Bit 0: HasFirstGroundPosition. FirstGroundPosition was given by the game, for example with a start point (3D7190 and 3D7E80 set it when they give the position; 3D7130 and the revives clear it)<br/>
    /// Bit 1: IsWarpLanding. The next ground touched becomes the first ground again after a warp (4D0130 (the fade and warp) sets it; 3D86F0 clears it once it has stored the new ground)<br/>
    /// Bit 2: IsLinkedToBossHealthBar. Set by the event that links the character to a boss health bar (EMEVD 2003[102] Link To Boss Health Bar sets it (609280); 3D0440 raises the network priority with it near the play area)<br/>
    /// Bit 6: IsActivationControlled. Can be switched off by distance and by the limit of active characters (inferred: 3D27B0 takes it from the map part (E359E0) or from NpcParam.disableActivateOpen and disableActivateLegacy inverted; 520680 tests it)<br/>
    /// </summary>
    [FieldOffset(0x1FA)]
    public byte Flags_1FA;
    public readonly bool HasFirstGroundPosition => (Flags_1FA >> 0 & 1) != 0;
    public readonly bool IsWarpLanding => (Flags_1FA >> 1 & 1) != 0;
    public readonly bool IsLinkedToBossHealthBar => (Flags_1FA >> 2 & 1) != 0;
    public readonly bool IsActivationControlled => (Flags_1FA >> 6 & 1) != 0;

    /// <summary>
    /// Bit 0: IsMutated. A stronger enemy of Deep of Night with its own rewards (constructor takes it from 6AE4C0; NpcParam.chaosMatchingItemLotId and chaosMatchingRewardLotId are used when set (3CFEE0, 3DF760))<br/>
    /// Bit 1: HasAlternateLethalHitEffect. The effect that changes what a lethal hit does is active (3E2580 sets it while PlayerCommonParam.alternateLethalHitEffectId is active; 431900 handles lethal hits differently with it)<br/>
    /// Bit 2: IsSpecialInvincible. The special invincibility effect is active (3E2580 sets it while PlayerCommonParam.specialInvincibilityEffectId is active; 3DF380 then lets attacks fail)<br/>
    /// Bit 3: HadHpLastCheck. Had HP at the last check (3E1D60 stores whether HP is above 0 at each check, for c3180 of the battle group)<br/>
    /// Bit 4: HasJustDied. HP reached 0 since the last check (3E1D60 sets it when HP is 0 and 1FB.3 is still set, for c3180 of the battle group; 37FEE0 reads it)<br/>
    /// </summary>
    [FieldOffset(0x1FB)]
    public byte Flags_1FB;
    public readonly bool IsMutated => (Flags_1FB >> 0 & 1) != 0;
    public readonly bool HasAlternateLethalHitEffect => (Flags_1FB >> 1 & 1) != 0;
    public readonly bool IsSpecialInvincible => (Flags_1FB >> 2 & 1) != 0;
    public readonly bool HadHpLastCheck => (Flags_1FB >> 3 & 1) != 0;
    public readonly bool HasJustDied => (Flags_1FB >> 4 & 1) != 0;

    /// <summary>Position of the last water ripple.</summary>
    [FieldOffset(0x200)]
    [Source("3E0F80 passes it with the new position to the ripple effect")]
    public Vector4 LastWaterInteractionPosition;

    /// <summary>Added to the priority for controlling the character over the network.</summary>
    [FieldOffset(0x210)]
    [Source("EMEVD 2004[28] Set Network Update Authority writes it (3D57A0); 3D0440 adds it to the priority")]
    public int NetworkUpdateAuthority;

    /// <summary>Entity ID of the map part, used by EMEVD.</summary>
    [FieldOffset(0x214)]
    [Source("same use as in ER, function 3C6130")]
    public uint EntityId;

    /// <summary>Seconds until the HP of the event parts is adjusted again.</summary>
    [FieldOffset(0x218)]
    [Source("same use as in ER, function 3C6130")]
    public float EventPartsUpdateTimeLeft;

    /// <summary>Place of the character on the navigation mesh.</summary>
    [FieldOffset(0x220)]
    [Source("constructor 3C6130 creates it; 3E1D10 updates it")]
    public ChrNavmeshPosition* NavmeshPosition;

    /// <summary>Keeps the effect that the NpcParam row gives enemies from the second day active.</summary>
    [FieldOffset(0x228)]
    [Source("3D27B0 creates it and calls 500040; 5000D0 reads NpcParam.day2SpEffectID")]
    public NpcSpEffectEquipCtrl* NpcSpEffectEquipCtrl;

    /// <summary>Keeps the extra SpEffects of the NpcParam row for Deep of Night active.</summary>
    [FieldOffset(0x230)]
    [Source("3D27B0 creates it from the NpcParam row only when the play mode of GameDataMan is 2 and marks it with 500060")]
    public NpcSpEffectEquipCtrl* PlayModeSpEffectEquipCtrl;

    /// <summary>Number of clients the multiplayer scaling was last set for, 0 for no scaling.</summary>
    [FieldOffset(0x238)]
    [Source("3DB250 stores the client count when MultiPlayCorrectionParam.bOverrideSpEffect is 2, else 0")]
    public int MultiPlayClientCount;

    /// <summary>How a death by the game is carried out: whether the character is removed at once.</summary>
    [FieldOffset(0x23C)]
    [Source("virtual 188 (3D7430) stores it with the death; 3D8620 carries the death out")]
    public byte DeathHandlingMode;

    /// <summary>Height at which the death fall began (metres), -9999.9 for none.</summary>
    [FieldOffset(0x244)]
    [Source("3D73A0 stores the height with 1F6.4; 3E2EF0 clears the bit above it")]
    public float FallDeathHeight;

    /// <summary>Slot of the Mimic's Veil form; -1 none.</summary>
    [FieldOffset(0x248)]
    [Source("3E0AB0")]
    public int MimicryFormSlot;

    /// <summary>MapMimicryEstablishmentParam row of the form; -1 none.</summary>
    [FieldOffset(0x24C)]
    [Source("3E0AB0")]
    public int MimicryParamId;

    /// <summary>Map that LightSetId belongs to.</summary>
    [FieldOffset(0x258)]
    [Source("3D6EC0 stores the map of the ground with LightSetId and gives both to the model")]
    public int LightSetMapId;

    /// <summary>Light set used to draw the character; 0 is the default of the map.</summary>
    [FieldOffset(0x25C)]
    [Source("3D6EC0 takes it from the Gparam block of the ground's or the character's map part")]
    public int LightSetId;

    /// <summary>Map that FogParamId belongs to.</summary>
    [FieldOffset(0x260)]
    [Source("3D6EC0 stores the map of the ground with FogParamId and gives both to the model")]
    public int FogMapId;

    /// <summary>Fog settings used to draw the character; 0 is the default of the map.</summary>
    [FieldOffset(0x264)]
    [Source("3D6EC0 takes it from the Gparam block of the ground's or the character's map part")]
    public int FogParamId;

    /// <summary>Opacity requested for this frame, 0 to 1.</summary>
    [FieldOffset(0x268)]
    [Source("3E2C70 copies RequestedOpacity here every frame")]
    public float FrameOpacity;

    /// <summary>Opacity requested for the next frame, by animation events for example.</summary>
    [FieldOffset(0x26C)]
    [Source("3E2C70 resets it to 1 every frame")]
    public float RequestedOpacity;

    /// <summary>Opacity of a fade such as the one after death, 0 to 1.</summary>
    [FieldOffset(0x270)]
    [Source("same use as in ER, function 3C6130")]
    public float FadeOpacity;

    /// <summary>Change of FadeOpacity per second; negative fades out.</summary>
    [FieldOffset(0x274)]
    [Source("same use as in ER, function 3D57B0")]
    public float FadeRate;

    /// <summary>Opacity factor of a camouflage effect, 0 to 1.</summary>
    [FieldOffset(0x278)]
    [Source("inferred: factor of the total opacity in 3CF870 and 3CF8E0; 499D40 compares it with the opacity of the camouflage SpEffect")]
    public float CamouflageOpacity;

    /// <summary>Opacity of the fade in and out when the character becomes active or inactive.</summary>
    [FieldOffset(0x27C)]
    [Source("3E2020 adds ActivateFadeRate to it, limited to 0 to 1")]
    public float ActivateOpacity;

    /// <summary>Change of ActivateOpacity per second; 0 when done.</summary>
    [FieldOffset(0x280)]
    [Source("3E2020 adds it times the frame time to ActivateOpacity")]
    public float ActivateFadeRate;

    /// <summary>Seconds spent 100 m or more from the player; stops at 5.</summary>
    [FieldOffset(0x284)]
    [Source("same use as in ER, function 3C6130")]
    public float FarAwayTime;

    /// <summary>The character was far away for some seconds.</summary>
    [FieldOffset(0x288)]
    [Source("3E2020 sets it once FarAwayTime has passed its limit")]
    public bool IsFarAwayLong;

    /// <summary>The draw mask of the map block is worked out again at the next update.</summary>
    [FieldOffset(0x289)]
    [Source("3D65F0 sets it when the ground changes; 3E3490 tests it and calls virtual 430")]
    public bool IsDrawMaskUpdateRequested;

    /// <summary>Display groups of the character.</summary>
    [FieldOffset(0x28C)]
    [Source("Draw Groups doc; 3D65F0")]
    public fixed uint DisplayGroups[8];

    /// <summary>Groups of the collision it stands on.</summary>
    [FieldOffset(0x2AC)]
    [Source("3D65F0 copies them from the ground")]
    public fixed uint GroundGroups[8];

    /// <summary>Display and draw groups together: the character keeps running for these without being drawn.</summary>
    [FieldOffset(0x2CC)]
    [Source("Draw Groups doc")]
    public fixed uint ActiveGroups[8];

    /// <summary>Handle of the collision or asset stood on; -1 none.</summary>
    [FieldOffset(0x2F0)]
    [Source("3D65F0")]
    public ulong GroundHandle;

    /// <summary>Handle of the last ground whose settings were copied.</summary>
    [FieldOffset(0x2F8)]
    [Source("3D65F0")]
    public ulong LastGroundHandle;

    /// <summary>Handle of the ground the character first stood on; -1 none.</summary>
    [FieldOffset(0x300)]
    [Source("3DFE00 copies LastGroundHandle here once, when it sets 1F2.6; 3D4FD0 clears it")]
    public ulong FirstGroundHandle;

    /// <summary>Handle of the ground that counts for a flying character; -1 none.</summary>
    [FieldOffset(0x308)]
    [Source("3DFE00, 3D4FD0 and 3E2580 use it instead of LastGroundHandle for a flying character")]
    public ulong FlyingGroundHandle;

    /// <summary>Kind of echo set on the ground; -1 none.</summary>
    [FieldOffset(0x310)]
    [Source("3D65F0 copies it from the ground")]
    public sbyte ReverbType;

    /// <summary>0 outdoors, 1 half indoors, 2 indoors, 255 not set.</summary>
    [FieldOffset(0x311)]
    [Source("3D65F0 copies it from the ground; 3D3D60 and the sound code read it")]
    public byte OutdoorIndoorType;

    /// <summary>0 worked out from what is above the character, 1 outdoors, 2 indoors.</summary>
    [FieldOffset(0x312)]
    [Source("3D65F0 copies it from the ground")]
    public byte IndoorSetting;

    /// <summary>Whether the ground counts as indoors for the weather, as set on the collision.</summary>
    [FieldOffset(0x313)]
    [Source("3D65F0 copies it from the ground")]
    public byte IndoorWeatherSetting;

    /// <summary>How well enemies see on this ground, as set on the collision.</summary>
    [FieldOffset(0x314)]
    [Source("3D65F0 copies it from the ground; 3E2020 uses it before the setting of the map to pick the sight rate")]
    public byte GroundAiSightType;

    /// <summary>Overrides the height below which detailed map objects are left out: 0 as the param says, 1 raises the limit out of reach, 2 lowers it out of reach.</summary>
    [FieldOffset(0x315)]
    [Source("3D65F0 copies it from the ground")]
    public byte LowDetailHeightSetting;

    /// <summary>Sound occlusion area of the ground.</summary>
    [FieldOffset(0x316)]
    [Source("3D65F0 copies it from the ground; the sound code compares it with its listener's")]
    public byte EasyOcclusionId;

    /// <summary>
    /// Bit 1: IsGroundResetRequested. The ground settings are read again (3DA620, 3DA8E0 and 3DA9B0 set it; 3E1D60 clears it and runs the ground code 3DFE00 again)<br/>
    /// Bit 2: HasGroundSettings. The settings of a ground were copied (3D65F0 sets it when it has copied the settings of a ground; 3D65B0 clears it)<br/>
    /// </summary>
    [FieldOffset(0x317)]
    public byte Flags_317;
    public readonly bool IsGroundResetRequested => (Flags_317 >> 1 & 1) != 0;
    public readonly bool HasGroundSettings => (Flags_317 >> 2 & 1) != 0;

    /// <summary>World height of the water surface over the ground.</summary>
    [FieldOffset(0x318)]
    [Source("3D65F0: hit height plus the value of the collision; 459F30 uses it as the floor when HitMtrlParam.floorHeightType is 1")]
    public float WaterSurfaceHeight;

    /// <summary>Text ID of the place name of the ground.</summary>
    [FieldOffset(0x31C)]
    [Source("3D65F0 copies it from the ground; 63D850 shows the place name")]
    public int LocationTextId;

    /// <summary>Text ID of the alternative place name; -1 none.</summary>
    [FieldOffset(0x320)]
    [Source("63D850 takes it before LocationTextId; -1 uses LocationTextId")]
    public int SecondLocationTextId;

    /// <summary>Play region of the ground, used by multiplayer.</summary>
    [FieldOffset(0x324)]
    [Source("3D65F0 copies it from the ground")]
    public int PlayRegionId;

    /// <summary>Multiplier of how far enemies see it; 1 is normal.</summary>
    [FieldOffset(0x32C)]
    [Source("same use as in ER, function 3C6130")]
    public float AiSightRate;

    [FieldOffset(0x338)]
    public ChrSlotSysBase ChrSlotSysBase;

    /// <summary>Characters this one is pushing against, so that it can walk through them after a while.</summary>
    [FieldOffset(0x378)]
    [Source("constructor 3C6130 creates it; 4D1620 adds to it, 4D18B0 counts it down")]
    public ChrPassThroughList* PassThroughList;

    /// <summary>Limits how often a change of ground is sent to the other players.</summary>
    [FieldOffset(0x380)]
    [Source("3E2EF0 sends the ground change once it is 1 or more and sets it to 0; the position setters set 1")]
    public float GroundChangeSendTimer;

    /// <summary>A change of ground still has to be sent to the other players.</summary>
    [FieldOffset(0x384)]
    [Source("3D65F0 sets it for a character controlled here; 3E2EF0 sends LastGroundHandle and clears it")]
    public bool IsGroundChangeUnsent;

    /// <summary>1 while the character moves with a map object, worked out again in each update.</summary>
    [FieldOffset(0x385)]
    [Source("3E0670 clears it at its start, sets 1 once the position on the object is stored and then leaves the movement to the object")]
    public byte MovingObjectState;

    /// <summary>Weight the character puts on the map object it stands on; 0 none.</summary>
    [FieldOffset(0x388)]
    [Source("3E0670 presses on the object (5F8110) only when it is above 0; the PlayerIns constructor 6667F0 sets 15")]
    public float MovingObjectWeight;

    /// <summary>Body of the moving map object that is stood on; -1 none.</summary>
    [FieldOffset(0x38C)]
    [Source("3E0670 stores the body index of the ground; 3BCF20 uses it when 0 or more")]
    public int StandingBodyIndex;

    /// <summary>Position of the character relative to the moving map object it stands on.</summary>
    [FieldOffset(0x390)]
    [Source("3E0670 works it out with DA4A40 from the position and the body")]
    public Vector4 StandingLocalPosition;

    /// <summary>Session time from which the received SpEffects count, in steps of 16 ms.</summary>
    [FieldOffset(0x3A0)]
    [Source("672700 stores the time sent with a joining player's SpEffects; 3CE4E0 compares the start of an effect with it")]
    public uint SpEffectSyncStartTime;

    /// <summary>Local time at which the SpEffects of a joining player arrived, in steps of 16 ms.</summary>
    [FieldOffset(0x3A4)]
    [Source("672700 copies PlayerGameData+864, the clock when the data arrived; 3CE4E0 takes it off SpEffectSyncApplyTime")]
    public uint SpEffectSyncReceiveTime;

    /// <summary>Local time at which those SpEffects were put on the character, in steps of 16 ms.</summary>
    [FieldOffset(0x3A8)]
    [Source("672700 stores the clock 3CEFA0; 3CE4E0 works out how long an effect has already run with it")]
    public uint SpEffectSyncApplyTime;

    [FieldOffset(0x3B8)]
    public CSFD4LocationHkaPoseImporter* CSFD4LocationHkaPoseImporter;

    [FieldOffset(0x3C0)]
    public CSFD4LocationHkaPoseImporter* CSFD4LocationHkaPoseImporter_3C0;

    [FieldOffset(0x3C8)]
    public CSFD4LocationAnimSkeletonToMdlObjIdxModifier* CSFD4LocationAnimSkeletonToMdlObjIdxModifier;

    [FieldOffset(0x3D0)]
    public CSFD4LocationAnimSkeletonToMdlObjIdxModifier* CSFD4LocationAnimSkeletonToMdlObjIdxModifier_3D0;

    [FieldOffset(0x3D8)]
    public CSClothState ClothState;

    /// <summary>How the cloth is simulated, -5 to 2: -5 not set yet, -3 out of view, 0 full simulation (only a limited number of characters get it), 2 over that limit or settled.</summary>
    [FieldOffset(0x408)]
    [Source("3DFA00 switches over it with CSClothImp; set by 3D5FF0; 564 overrides it when -4 or more")]
    public int ClothUpdateMode;

    /// <summary>Frames for which the cloth was not simulated.</summary>
    [FieldOffset(0x40C)]
    [Source("3DFA00 counts it up to a limit while the cloth is not simulated and resets the cloth when it is simulated again")]
    public int ClothOutOfViewFrames;

    /// <summary>Seconds of full cloth simulation left before a body counts as settled.</summary>
    [FieldOffset(0x410)]
    [Source("inferred: 3D5C70 sets 3 s; 3DFA00 counts it down only while the cloth is fully simulated; debug text 安定死体")]
    public float CorpseSettleTime;

    /// <summary>Square of the distance to the main player, not to the camera (square of metres).</summary>
    [FieldOffset(0x414)]
    [Source("3DC730 works it out from the position of the main player")]
    public float DistanceSquared;

    /// <summary>Square of the distance to the main player without height (square of metres).</summary>
    [FieldOffset(0x418)]
    [Source("3DC730 works it out like DistanceSquared without the height; 3D3420 compares it with the activation distances")]
    public float HorizontalDistanceSquared;

    /// <summary>Square of EvaluationScore before anything is added to it.</summary>
    [FieldOffset(0x41C)]
    [Source("3DC730: distance times 1.8 divided by the size, squared")]
    public float SizedDistanceSquared;

    /// <summary>Draw distance of the model (metres).</summary>
    [FieldOffset(0x420)]
    [Source("3D27B0 stores PartsDrawParam.drawDist; 3DC730 compares the distance with it")]
    public float DrawDistance;

    /// <summary>Picks the characters kept active when there are too many. Lower is better: near and large characters stay.</summary>
    [FieldOffset(0x424)]
    [Source("3DC730: distance times 1.8 divided by the size, more past DrawDistance; debug text 評価値足切り compares it with the limit")]
    public float EvaluationScore;

    /// <summary>Decides how often the character is updated. It grows with distance, so lower is more important.</summary>
    [FieldOffset(0x428)]
    [Source("3DC730: same base as EvaluationScore with additions for the state; debug text 通常 [%.1f] prints it")]
    public float UpdatePriority;

    [FieldOffset(0x430)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask;

    [FieldOffset(0x460)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_460;

    [FieldOffset(0x490)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_490;

    [FieldOffset(0x4C0)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_4C0;

    [FieldOffset(0x4F0)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_4F0;

    [FieldOffset(0x520)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_520;

    /// <summary>
    /// Bit 6: IsRotationDrawn. Debug: draws where the character is turned to (debug drawing 3C9D20 draws arrows of the rotation and of the ChrCtrl rotation)<br/>
    /// Bit 7: IsFacingDrawn. Debug: draws the direction the character faces (debug drawing 3C9D20 draws an arrow with the yaw offset of the action flags)<br/>
    /// </summary>
    [FieldOffset(0x550)]
    public byte Flags_550;
    public readonly bool IsRotationDrawn => (Flags_550 >> 6 & 1) != 0;
    public readonly bool IsFacingDrawn => (Flags_550 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsUpdateDisabled. Not updated, set for all characters at once (601280 (SetDisableAllChrUpdate) copies the setting of WorldChrManDbgImp here)<br/>
    /// Bit 1: IsCarriedByObject. The map object under the character moved it in this frame (3E0670 clears it and sets it when the object moved the character)<br/>
    /// Bit 4: IsDebugRoleKept. The appearance of the role was put on by other code and stays (3D5B90 sets it and 3DAB80 clears it)<br/>
    /// Bit 5: IsCounterHitStateDrawn. Debug: marks the character while it can take counter-hit damage (debug drawing 3C9D20 draws a shape at the character when it is set and SpEffect state 110 is active; no role code reads it)<br/>
    /// Bit 6: IsCriticalStateDrawn. Debug: marks the character while it is open to a critical hit (debug drawing 3C9D20 does the same with SpEffect state 434)<br/>
    /// </summary>
    [FieldOffset(0x551)]
    public byte Flags_551;
    public readonly bool IsUpdateDisabled => (Flags_551 >> 0 & 1) != 0;
    public readonly bool IsCarriedByObject => (Flags_551 >> 1 & 1) != 0;
    public readonly bool IsDebugRoleKept => (Flags_551 >> 4 & 1) != 0;
    public readonly bool IsCounterHitStateDrawn => (Flags_551 >> 5 & 1) != 0;
    public readonly bool IsCriticalStateDrawn => (Flags_551 >> 6 & 1) != 0;

    /// <summary>Bit 2: IsNoLockOnAngleDrawn. Debug: draws the angle in which the character can't be locked on to (debug drawing 3C9D20 draws arcs from CSChrActionFlagModule DisableLockOnAngle)</summary>
    [FieldOffset(0x552)]
    public byte Flags_552;
    public readonly bool IsNoLockOnAngleDrawn => (Flags_552 >> 2 & 1) != 0;

    /// <summary>
    /// Bit 2: IsHighTextureWanted. Near enough to need the high-resolution textures (inferred: 3D4EE0 sets it when the texture level handed over by the LOD update (4DA200) is 0; 3D8AC0 copies it to ChrRes+119)<br/>
    /// Bit 3: IsActionLocal. Dead or acting on its own here, so that its movement isn't taken from other players (3E1D60 and 3E2460 work it out every frame; with it 3D3FE0 returns true and 3D42A0 returns false)<br/>
    /// Bit 4: IsWaterSurfaceDrawn. Debug: draws the water surface at the character (debug drawing 3C9D20 draws a circle at WaterSurfaceHeight)<br/>
    /// Bit 5: IsWaterSurfaceFound. Debug: a water surface was found in this frame (3DFE00 sets it with WaterSurfaceHeight, the debug drawing clears it)<br/>
    /// </summary>
    [FieldOffset(0x553)]
    public byte Flags_553;
    public readonly bool IsHighTextureWanted => (Flags_553 >> 2 & 1) != 0;
    public readonly bool IsActionLocal => (Flags_553 >> 3 & 1) != 0;
    public readonly bool IsWaterSurfaceDrawn => (Flags_553 >> 4 & 1) != 0;
    public readonly bool IsWaterSurfaceFound => (Flags_553 >> 5 & 1) != 0;

    /// <summary>Stamina recovered per second, as last worked out.</summary>
    [FieldOffset(0x554)]
    [Source("3E2580 stores base times rate times percent")]
    public int StaminaRecoverPerSecond;

    /// <summary>Not named yet. Seen: compared with -1; set to -1.</summary>
    [FieldOffset(0x558)]
    public ulong Unk_558;

    /// <summary>Counts the updates of the character.</summary>
    [FieldOffset(0x560)]
    [Source("3D9D90 adds 1 on each call and starts again after 30000")]
    public int UpdateCounter;

    /// <summary>Forced value of ClothUpdateMode; -5 none.</summary>
    [FieldOffset(0x564)]
    [Source("3DFA00 uses it instead of ClothUpdateMode when -4 or more; -5 when created")]
    public int ClothUpdateModeOverride;

    /// <summary>Why the place under the character does not count as safe ground: 0 it is safe, 1 bit 1F4.4 is set, 2 not standing firmly, 3 on a ladder, 4 the ground itself is not safe.</summary>
    [FieldOffset(0x56C)]
    [Source("3E3490 writes it together with 1F5.0")]
    public byte UnsafeGroundReason;

    /// <summary>Not named yet. Seen: set to the result of EADE10; passed as rdx to EADB90; passed as rdx to 2153380.</summary>
    [FieldOffset(0x570)]
    public ulong Unk_570;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 542790; passed as rdx to C8A0D0.</summary>
    [FieldOffset(0x578)]
    public ulong Unk_578;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to FA59D0; passed as rcx to FA5990.</summary>
    [FieldOffset(0x580)]
    public ulong Unk_580;

    /// <summary>Not named yet. Seen: set to 20h.</summary>
    [FieldOffset(0x58C)]
    public ulong Unk_58C;
}
