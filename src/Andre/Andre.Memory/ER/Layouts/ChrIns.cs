using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrIns</summary>
[GameClass("CS::ChrIns", Vtable = 0x2A330D8, Size = 0x580)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x580)]
public unsafe struct ChrIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>Entry of the character in its character set: the character, its load state and whether it is enabled or gone.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 3E6E30 stores the entry and puts itself into it; 3F6590, 3F7A00 and 3F5790 change its flags")]
    public nint ChrSetEntry;

    /// <summary>State of the character that is kept when it is unloaded.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 3E6E30 creates 90h bytes with 3C0060")]
    public ChrSavedState* SavedState;

    /// <summary>Backread state set by an event.</summary>
    [FieldOffset(0x20)]
    [Source("EMEVD 2004[29] Set Character Backread State writes it (5F60F0)")]
    public byte BackreadState;

    /// <summary>Backread state used when no event sets one.</summary>
    [FieldOffset(0x21)]
    [Source("EMEVD 2004[35] Set Character Default Backread State writes it (5F5740); 2004[07] Create Bullet Owner sets 1")]
    public byte DefaultBackreadState;

    [FieldOffset(0x28)]
    public ChrRes* ChrRes;

    /// <summary>Map block of the ground the character stands on; -1 none.</summary>
    [FieldOffset(0x30)]
    [Source("3F67E0 writes the block of the ground stood on")]
    public int GroundBlock;

    /// <summary>Last valid value of GroundBlock.</summary>
    [FieldOffset(0x34)]
    [Source("3F67E0 moves GroundBlock here before a change")]
    public int PreviousGroundBlock;

    /// <summary>Map the ground belongs to. In the open world this is the map tile the ground was placed in.</summary>
    [FieldOffset(0x38)]
    [Source("3F67E0 writes it with the ground; 3FFA50 finds the MapDefaultInfoParam row with it, getter 3F0490")]
    public int GroundMapId;

    /// <summary>Last valid value of GroundMapId.</summary>
    [FieldOffset(0x3C)]
    [Source("3F67E0 moves GroundMapId here before a change; getter 3F0490 takes it when GroundMapId is -1")]
    public int PreviousGroundMapId;

    /// <summary>Draw mask of the map block the character is in.</summary>
    [FieldOffset(0x48)]
    [Source("virtual 420 (3E8A40) stores the draw mask of the map block; compared with the player's mask of WorldChrMan")]
    public nint BlockDrawMask;

    /// <summary>The character's model. A player's is a CSChrAsmModelIns.</summary>
    [FieldOffset(0x50)]
    [Source("constructor of the model, 3F5760 removes it; draw group and opacity setters are called on it")]
    public CSChrModelIns* ModelIns;

    [FieldOffset(0x58)]
    [Source("PlayerCtrl on a player")]
    public ChrCtrl* ChrCtrl;

    /// <summary>NpcParam row the character was created with.</summary>
    [FieldOffset(0x60)]
    [Source("436D75 looks NpcParam up with it")]
    public int NpcParamId;

    /// <summary>Number of the character model (c0100 is 100).</summary>
    [FieldOffset(0x64)]
    [Source("parsed from the \"cXXXX\" name; debug text prints it as c%04d")]
    public int ModelId;

    /// <summary>Role of the character: host, phantoms, invaders and so on.</summary>
    [FieldOffset(0x68)]
    [Source("setter 3F62F0, getter 3EEE40; RoleParam lookup")]
    public int ChrType;

    /// <summary>Team deciding who is an enemy or a friend.</summary>
    [FieldOffset(0x6C)]
    [Source("EMEVD 2004[02] Set Character Team Type writes it (3F7800)")]
    public byte TeamType;

    /// <summary>First half of the handle that names the character to other players.</summary>
    [FieldOffset(0x70)]
    [Source("first half of the handle that 37C670 returns and 4E85C0 sends")]
    public int NetHandleLow;

    /// <summary>Second half of the handle that names the character to other players; -1 none.</summary>
    [FieldOffset(0x74)]
    [Source("second half of the handle that 37C670 returns; 4DC500 treats -1 as not valid")]
    public int NetHandleHigh;

    /// <summary>Position the character was created at.</summary>
    [FieldOffset(0x80)]
    [Source("3F7340 writes it at the end of the EnemyIns and PlayerIns constructors; 3F7AB0 moves it with the world origin")]
    public Vector4 CreatePosition;

    /// <summary>Position where the character first stood on ground; CreatePosition until then.</summary>
    [FieldOffset(0x90)]
    [Source("3F7340 starts it as CreatePosition; 3FF6B0 replaces it with the current position the first time the character stands on ground")]
    public Vector4 FirstGroundPosition;

    /// <summary>Rotation the character was created with, replaced by its rotation when it first stands on ground.</summary>
    [FieldOffset(0xA0)]
    [Source("3F7340 writes its second argument here; 3FF6B0 replaces it together with 90")]
    public Vector4 CreateRotation;

    [FieldOffset(0xB0)]
    [Source("state machine 333 DT取得")]
    public float DeltaTime;

    /// <summary>Update frequency forced by an event; used while IsUpdateFrequencyForced is set.</summary>
    [FieldOffset(0xB4)]
    [Source("EMEVD 2004[34] Set Network Update Rate writes it with bit 1C4.0 (3EE7B0)")]
    public int UpdateFrequency;

    [FieldOffset(0xC0)]
    public CSTargetVelocityRecorder* TargetVelocityRecorder;

    /// <summary>The recorder of the character's velocity starts again at the next update.</summary>
    [FieldOffset(0xC8)]
    [Source("virtual 50 (3E8240) sets it; 402180 clears it and resets the recorder at C0 and its positions")]
    public bool IsVelocityRecorderResetRequested;

    [FieldOffset(0xC9)]
    [Source("state machine 1118 ロック中か")]
    public byte IsLockedOn;

    /// <summary>Position of the point locked on to.</summary>
    [FieldOffset(0xD0)]
    [Source("717560 (LockTgtManImp) writes it")]
    public Vector4 LockTargetPosition;

    /// <summary>Lock-on points switched off, one bit for each of the dummy polys 220 to 227.</summary>
    [FieldOffset(0xE0)]
    [Source("EMEVD 2004[50] Set Lock On Point clears or sets a bit (5F6890)")]
    public byte DisabledLockPoints;

    /// <summary>Part of a stamina point left over from the last frame.</summary>
    [FieldOffset(0xE4)]
    [Source("401AC0 adds it to the stamina recovered and keeps the part below 1 here")]
    public float StaminaRecoveryFraction;

    /// <summary>Multiplier of the stamina recovery, from the equip load for players.</summary>
    [FieldOffset(0xE8)]
    [Source("661420 writes the equip load rate; 401AC0 multiplies the stamina recovery by it")]
    public float StaminaRecoveryRate;

    /// <summary>Effects shown instead of those of the used item; -1 none.</summary>
    [FieldOffset(0x16C)]
    [Source("47BB40 takes the effect of an item's stage 0, 1 or 2 from here before the param's own; the constructor sets -1")]
    public fixed int GoodsSfxIds[3];

    [FieldOffset(0x178)]
    [Source("SpEffect give trace")]
    public SpecialEffect* SpecialEffect;

    /// <summary>Handle of the last character that attacked it; -1 none.</summary>
    [FieldOffset(0x180)]
    [Source("4489F0, 4413B0 and 3FB0A0 store the handle of the attacker; 3FC530 looks it up")]
    public ulong LastAttackerHandle;

    /// <summary>Number in the character's name, cXXXX, as it was created.</summary>
    [FieldOffset(0x188)]
    [Source("402C00 reads it from the four digits of the \"cXXXX\" name; getter 3EEE30")]
    public int CharacterId;

    [FieldOffset(0x190)]
    [Source("table of the character's modules")]
    public ChrModules* Modules;

    /// <summary>Effects started by animation events that go on for some time.</summary>
    [FieldOffset(0x198)]
    [Source("constructor 3E6E30 creates 420h bytes with 3E4AB0; 3E5570 runs the entries each update")]
    public ChrAnimEventEffects* AnimEventEffects;

    /// <summary>A character that is too far away becomes active again inside this distance (square of metres).</summary>
    [FieldOffset(0x1A0)]
    [Source("3F26A0: (deactivate distance - 10 m) squared")]
    public float ReactivateDistanceSquared;

    /// <summary>Beyond this distance the character stops being active (square of metres).</summary>
    [FieldOffset(0x1A4)]
    [Source("3F26A0: NpcParam.deactivateDist squared")]
    public float DeactivateDistanceSquared;

    /// <summary>Distance at which an event lets the character be enabled (square of metres); -1 none.</summary>
    [FieldOffset(0x1A8)]
    [Source("EMEVD 2004[63] Set Character Enable Distance writes it (3F61C0)")]
    public float EnableDistanceSquared;

    /// <summary>Distance set by an event beyond which the character stops being active (square of metres); -1 none.</summary>
    [FieldOffset(0x1AC)]
    [Source("constructor sets -1; 3F3420 uses it instead of DeactivateDistanceSquared when it is 0 or more")]
    public float DisableDistanceSquared;

    /// <summary>The active condition bits gathered for the next frame.</summary>
    [FieldOffset(0x1B0)]
    [Source("the checks set bits here; 3F8800 moves it to 1B4 once a frame")]
    public uint NextActivateConditions;

    /// <summary>
    /// Bit 0: IsDrawGroupReady. Clear: not active because its draw groups are off (debug text 描画グループ when clear)<br/>
    /// Bit 1: IsGroundStable. Clear: not active because the collision under it isn't loaded (debug text ヒット不安定 when clear)<br/>
    /// Bit 2: IsInActiveDistance. Clear: not active because it is too far away (debug text 距離 when clear)<br/>
    /// Bit 4: IsBackreadEnabled. Clear: not active because its backread is off (debug text バックリード無効 when clear)<br/>
    /// Bit 5: IsPatrolLeaderActive. Clear: not active because the leader of its patrol is off (debug text 巡回リーダー無効 when clear)<br/>
    /// Bit 6: IsWeatherTimeReady. Clear: not active at this weather or time of day (debug text 天候・時間帯 when clear)<br/>
    /// Bit 7: IsNotGone. Clear: not active because it is dead and gone (debug text 消滅死亡 when clear)<br/>
    /// </summary>
    [FieldOffset(0x1B4)]
    public byte Flags_1B4;
    public readonly bool IsDrawGroupReady => (Flags_1B4 >> 0 & 1) != 0;
    public readonly bool IsGroundStable => (Flags_1B4 >> 1 & 1) != 0;
    public readonly bool IsInActiveDistance => (Flags_1B4 >> 2 & 1) != 0;
    public readonly bool IsBackreadEnabled => (Flags_1B4 >> 4 & 1) != 0;
    public readonly bool IsPatrolLeaderActive => (Flags_1B4 >> 5 & 1) != 0;
    public readonly bool IsWeatherTimeReady => (Flags_1B4 >> 6 & 1) != 0;
    public readonly bool IsNotGone => (Flags_1B4 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsAwayFromPlayers. Clear: not active because a player is too close for it to appear (3F3800 and 3F2FF0 set it when no player is inside GameSystemCommonParam.chrActivateDist_forLeavePC; debug text PC近く when clear)<br/>
    /// Bit 1: IsWithinChrLimit. Clear: not active because characters with a better evaluation score filled the limit (debug text 評価値足切り when clear)<br/>
    /// Bit 2: IsHostActive. Clear: not active because the host's copy isn't (debug text ホスト非アクティブ when clear)<br/>
    /// </summary>
    [FieldOffset(0x1B5)]
    public byte Flags_1B5;
    public readonly bool IsAwayFromPlayers => (Flags_1B5 >> 0 & 1) != 0;
    public readonly bool IsWithinChrLimit => (Flags_1B5 >> 1 & 1) != 0;
    public readonly bool IsHostActive => (Flags_1B5 >> 2 & 1) != 0;

    /// <summary>The active condition bits before their last change.</summary>
    [FieldOffset(0x1B8)]
    [Source("3F8800 copies 1B4 here when the new bits in 1B0 differ from it")]
    public uint PreviousActivateConditions;

    /// <summary>Seconds until ActivateState must be finished, even when the fade isn't.</summary>
    [FieldOffset(0x1BC)]
    [Source("3EDD60, 3EDEA0 and 3EA090 set 3 or 5; 3F8180 counts it down and ends the state at 0")]
    public float ActivateStateTimeLeft;

    /// <summary>0 off, 1 active, 2 being switched off because it is dead and gone, 3 fading in, 4 fading out, 5 fading in and 6 fading out because of the weather or time of day.</summary>
    [FieldOffset(0x1C0)]
    [Source("3EDD60, 3EDEA0, 3EA090 and 3F8180")]
    public int ActivateState;

    /// <summary>
    /// Bit 0: IsUpdateFrequencyForced. Set: UpdateFrequency replaces the distance based rate (debug text 更新頻度指定; set by 3EE7B0 with B4)<br/>
    /// Bit 1: IsUpdateForced. Set: the next update runs whatever the distance. That update clears it (debug text 強制更新; 3E8240 sets it, 401AC0 clears it)<br/>
    /// Bit 2: IsReducedUpdate. Only a part of the update was run in this frame because the character isn't active (the updates of inactive characters set it; 3DF190 tests it)<br/>
    /// Bit 3: IsInMapDisplayGroup. At least one of its display groups is on (3FBF00 sets it when DisplayGroups shares a bit with the groups of the map)<br/>
    /// Bit 4: IsInView. The character is inside the view of the camera (3FBF00 sets it when the sphere around the character passes the view test)<br/>
    /// Bit 5: FlyingMove (state machine 264 飛行移動状態取得)<br/>
    /// Bit 6: HasStoodOnGround. FirstGroundPosition and FirstGroundHandle are filled in (3FF6B0 sets it when it stores FirstGroundPosition and FirstGroundHandle)<br/>
    /// Bit 7: IsFadeOnEnable. Fades in and out when enabled or disabled; clear: appears at once (EMEVD 2004[73] Set Character Fade On Enable (3F66C0))<br/>
    /// </summary>
    [FieldOffset(0x1C4)]
    public byte Flags_1C4;
    public readonly bool IsUpdateFrequencyForced => (Flags_1C4 >> 0 & 1) != 0;
    public readonly bool IsUpdateForced => (Flags_1C4 >> 1 & 1) != 0;
    public readonly bool IsReducedUpdate => (Flags_1C4 >> 2 & 1) != 0;
    public readonly bool IsInMapDisplayGroup => (Flags_1C4 >> 3 & 1) != 0;
    public readonly bool IsInView => (Flags_1C4 >> 4 & 1) != 0;
    public readonly bool FlyingMove => (Flags_1C4 >> 5 & 1) != 0;
    public readonly bool HasStoodOnGround => (Flags_1C4 >> 6 & 1) != 0;
    public readonly bool IsFadeOnEnable => (Flags_1C4 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsDisplayMaskOverridden. The visible parts of the model come from an event and not from the param (EnemyIns virtual 438 (4D0EF0) sets it and keeps the mask at EnemyIns+5D0; virtual 5A0 clears it)<br/>
    /// Bit 1: PrecisionAiming (state machine 234 精密射撃中か)<br/>
    /// Bit 3: IsVisible. Clear: the model isn't drawn (3F3930 returns false without it; the network and replay code reads it)<br/>
    /// Bit 4: IsInvincible. Takes no damage, set by an event or during a multiplayer warp (EMEVD 2004[15] Set Character Invincibility (5EE5F0))<br/>
    /// Bit 6: IsInActionButtonRange. The player stands where the prompt of this character appears (3F96C0 sets it from the region test A67180 with the player and shows or hides the map item prompt with it)<br/>
    /// Bit 7: IsDeathForced. The character was killed by the game and its death still has to be carried out (3EE730 and 3F91D0 set it; 3F8550 handles it with the dead state; 3F5790, 3F59C0 and 3FCC60 clear it)<br/>
    /// </summary>
    [FieldOffset(0x1C5)]
    public byte Flags_1C5;
    public readonly bool IsDisplayMaskOverridden => (Flags_1C5 >> 0 & 1) != 0;
    public readonly bool PrecisionAiming => (Flags_1C5 >> 1 & 1) != 0;
    public readonly bool IsVisible => (Flags_1C5 >> 3 & 1) != 0;
    public readonly bool IsInvincible => (Flags_1C5 >> 4 & 1) != 0;
    public readonly bool IsInActionButtonRange => (Flags_1C5 >> 6 & 1) != 0;
    public readonly bool IsDeathForced => (Flags_1C5 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsItemRewardGiven. The item drop was given already, or must not be given (3FED50 (item lot) tests it; EMEVD 2004[04] Force Character Death sets it when no rewards are wanted)<br/>
    /// Bit 1: IsRuneRewardGiven. The runes were given already, or must not be given (3FE030 (runes) tests it; EMEVD 2004[04] Force Character Death sets it when no rewards are wanted)<br/>
    /// Bit 2: IsGroundTreatedUnsafe. An area of the map says that the ground here isn't safe to return to (setter 3F75A0, called by the map area code 45AF00 and cleared before it; 3FEB90 returns reason 1 with it)<br/>
    /// Bit 3: IsAlwaysDrawn. Drawn whatever its display groups say (3E8240 and 3FF6B0 then use a full set of groups instead of its own)<br/>
    /// Bit 4: IsHpBarHidden. An event hides the HP bar; damage numbers and lock-on test it too (EMEVD 2004[30] Set Character HP Bar Display (3EDC80); 777D60 clears the bar when set)<br/>
    /// Bit 5: IsGroundSafe. The ground under the character is of a kind that is safe to return to (3FFFF0 sets it from the kind and movement of the ground; 3FEB90 returns reason 4 without it)<br/>
    /// Bit 6: IsOnSafeGround. Stands on ground that is safe to return to (4025A0 stores whether 3FEB90 gave no reason against it)<br/>
    /// Bit 7: IsPositionResetRequested (3FA2D0 (EMEVD 2004[81]) sets it, 4025A0 clears it when done)<br/>
    /// </summary>
    [FieldOffset(0x1C6)]
    public byte Flags_1C6;
    public readonly bool IsItemRewardGiven => (Flags_1C6 >> 0 & 1) != 0;
    public readonly bool IsRuneRewardGiven => (Flags_1C6 >> 1 & 1) != 0;
    public readonly bool IsGroundTreatedUnsafe => (Flags_1C6 >> 2 & 1) != 0;
    public readonly bool IsAlwaysDrawn => (Flags_1C6 >> 3 & 1) != 0;
    public readonly bool IsHpBarHidden => (Flags_1C6 >> 4 & 1) != 0;
    public readonly bool IsGroundSafe => (Flags_1C6 >> 5 & 1) != 0;
    public readonly bool IsOnSafeGround => (Flags_1C6 >> 6 & 1) != 0;
    public readonly bool IsPositionResetRequested => (Flags_1C6 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 1: IsTransformed. Mimic's Veil is active (SpEffect state 95) (SpEffect state 95 (Mimic's Veil) is active)<br/>
    /// Bit 2: IsCharmed. A charm effect is active (SpEffect state 132); its AI is reset when this changes (SpEffect state 132 is active)<br/>
    /// Bit 3: IsSpiritForm. A spirit form effect is active (SpEffect state 432); hits use another material (3FAB10: SpEffect state 432 is active; 454980 then takes defence material 142)<br/>
    /// Bit 4: IsIronFlesh. An Iron Flesh effect is active (SpEffect state 134); hits use another material (3FAB10: SpEffect state 134 is active; 454F00, 454F80 and 455560 read it)<br/>
    /// Bit 6: IsOnMovingObject. Stands on a map object that can carry it along, such as a lift (3FFC20 clears it and sets it when the object stood on can carry characters; the ride and throw code refuse while it is set)<br/>
    /// Bit 7: IsGravityDisabledAfterFade. Gravity is turned off once the body has faded out (setter 3EE360 takes it from its last argument; 3FF9D0 turns gravity off with it when the fade reaches 0)<br/>
    /// </summary>
    [FieldOffset(0x1C7)]
    public byte Flags_1C7;
    public readonly bool IsTransformed => (Flags_1C7 >> 1 & 1) != 0;
    public readonly bool IsCharmed => (Flags_1C7 >> 2 & 1) != 0;
    public readonly bool IsSpiritForm => (Flags_1C7 >> 3 & 1) != 0;
    public readonly bool IsIronFlesh => (Flags_1C7 >> 4 & 1) != 0;
    public readonly bool IsOnMovingObject => (Flags_1C7 >> 6 & 1) != 0;
    public readonly bool IsGravityDisabledAfterFade => (Flags_1C7 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsPlacedInMap. The character comes from a map part and keeps the map block of that part (constructor sets it when the character has a map part; 3F67E0, 3E8A40 and 3FEB10 test it)<br/>
    /// Bit 1: HasEventPartsDamage. An event gave the character damageable parts; their HP is adjusted to its max HP rate once a second (6070C0 sets it (3F6750) when it creates an event parts damage for the character; 3FF620 tests it)<br/>
    /// Bit 2: IsFallDeath. Falling to death (set by the death fall trigger; revive code clears it)<br/>
    /// Bit 3: IsEnableStateChanged. Enabled or disabled since the last check (3F6590 and 3F6640 set it, 3F8210 clears it)<br/>
    /// Bit 4: IsSetUp. The character is loaded and set up in the world (virtual 50 (3E8240) sets it, virtual 58 (3ED710) clears it; getter 3F2AE0)<br/>
    /// Bit 5: IsDeathFading. The body is fading out (3FAB10 sets it with FadeOpacity and FadeRate)<br/>
    /// Bit 6: IsBeyondSoundDistance. Too far away for its sounds (402180 sets it past the sound distance of NpcParam)<br/>
    /// Bit 7: IsSoundStopRequested. The character just got too far away for its sounds; they are stopped at the next update (402180 sets it together with 1C8.6; 401930 tests and clears it and calls 4372F0, which stops the sounds of the data module)<br/>
    /// </summary>
    [FieldOffset(0x1C8)]
    public byte Flags_1C8;
    public readonly bool IsPlacedInMap => (Flags_1C8 >> 0 & 1) != 0;
    public readonly bool HasEventPartsDamage => (Flags_1C8 >> 1 & 1) != 0;
    public readonly bool IsFallDeath => (Flags_1C8 >> 2 & 1) != 0;
    public readonly bool IsEnableStateChanged => (Flags_1C8 >> 3 & 1) != 0;
    public readonly bool IsSetUp => (Flags_1C8 >> 4 & 1) != 0;
    public readonly bool IsDeathFading => (Flags_1C8 >> 5 & 1) != 0;
    public readonly bool IsBeyondSoundDistance => (Flags_1C8 >> 6 & 1) != 0;
    public readonly bool IsSoundStopRequested => (Flags_1C8 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsTouchingTargetArea. Touches a map area that changes how it is targeted (inferred: 45A950 clears it and sets it when an area it touched asked for it; 33DF80 reads it for the player's targeting)<br/>
    /// Bit 1: HasBeenUpdated. Updated at least once since it was set up (402180 sets it, 3ED710 clears it, 3F8550 and 3EA1E0 test it)<br/>
    /// Bit 2: IsSpiritAsh. The character is a summoned spirit ash (3FC710, 400310, 3FFA50 and the summon code C5ED50)<br/>
    /// Bit 3: IsWaterInteractionEnabled. Makes ripples in water (constructor sets it from the debug property ChrIns.WaterInteraction.EnableAll; 3F8210 tests it)<br/>
    /// Bit 4: HasLastWaterInteractionPosition. LastWaterInteractionPosition is filled in (4005C0)<br/>
    /// Bit 5: IsDistanceBasedAuthority. The nearby player gets a higher priority to control it over the network (EMEVD 2004[70] sets it (3F66A0); 3F0700 raises the priority inside 220 m when set)<br/>
    /// Bit 6: IsDisabledOnHitUnload. Disabled when the collision under it is unloaded (EMEVD 2004[69] sets it (5F64F0))<br/>
    /// Bit 7: IsReviveOnReloadRequested. The dead character comes back to life when it is reset (3EDA10 sets it on a dead mount; 3FCC60 clears it, refills HP and clears the death bits)<br/>
    /// </summary>
    [FieldOffset(0x1C9)]
    public byte Flags_1C9;
    public readonly bool IsTouchingTargetArea => (Flags_1C9 >> 0 & 1) != 0;
    public readonly bool HasBeenUpdated => (Flags_1C9 >> 1 & 1) != 0;
    public readonly bool IsSpiritAsh => (Flags_1C9 >> 2 & 1) != 0;
    public readonly bool IsWaterInteractionEnabled => (Flags_1C9 >> 3 & 1) != 0;
    public readonly bool HasLastWaterInteractionPosition => (Flags_1C9 >> 4 & 1) != 0;
    public readonly bool IsDistanceBasedAuthority => (Flags_1C9 >> 5 & 1) != 0;
    public readonly bool IsDisabledOnHitUnload => (Flags_1C9 >> 6 & 1) != 0;
    public readonly bool IsReviveOnReloadRequested => (Flags_1C9 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsMountInactive. The character doesn't take part because of the character it is ridden by (inferred: 3F6640, called only by 4752F0 of the ride module; every activity check treats it like a disabled character)<br/>
    /// Bit 1: IsWithinSoundLoadDistance. Near enough to have its sounds loaded (3F8800 sets it inside NpcParam.enableSoundObjDist plus 10 m, with 4 m of play, and copies it to ChrRes+11D)<br/>
    /// Bit 2: IsOverActivateThreshold. Too low on the list of characters worth keeping active (3FBF00 sets it when EvaluationScore reaches the threshold)<br/>
    /// Bit 4: IsElixirBuddyStateActive. A state that strengthens the spirit ashes is active (SpEffect state 476) (661030: SpEffect state 476 is active; when it changes 4B6E60 gives GameSystemCommonParam.elixirBuddyEnforceSpEffectId)<br/>
    /// </summary>
    [FieldOffset(0x1CA)]
    public byte Flags_1CA;
    public readonly bool IsMountInactive => (Flags_1CA >> 0 & 1) != 0;
    public readonly bool IsWithinSoundLoadDistance => (Flags_1CA >> 1 & 1) != 0;
    public readonly bool IsOverActivateThreshold => (Flags_1CA >> 2 & 1) != 0;
    public readonly bool IsElixirBuddyStateActive => (Flags_1CA >> 4 & 1) != 0;

    /// <summary>
    /// Bit 0: IsReadyToAppear. The character is already set up, or no player is near enough to see it appear (400CF0 sets it when 1C8.4 is set, otherwise with 3F2FF0, which is true when no player is within GameSystemCommonParam.chrActivateDist_forLeavePC; 3F6660 takes it from the network)<br/>
    /// Bit 1: IsActiveForSession. The character is enabled, alive and may act, as told to the other players (400CF0 stores the result of 3F3320; 4D9910 writes it for the network)<br/>
    /// Bit 3: IsActivationControlled. Its activity follows the distance rules (inferred: 3F26A0 takes it from the map part or NpcParam)<br/>
    /// </summary>
    [FieldOffset(0x1CC)]
    public byte Flags_1CC;
    public readonly bool IsReadyToAppear => (Flags_1CC >> 0 & 1) != 0;
    public readonly bool IsActiveForSession => (Flags_1CC >> 1 & 1) != 0;
    public readonly bool IsActivationControlled => (Flags_1CC >> 3 & 1) != 0;

    /// <summary>Position of the last water ripple.</summary>
    [FieldOffset(0x1D0)]
    [Source("4005C0 passes it with the new position to the ripple effect")]
    public Vector4 LastWaterInteractionPosition;

    /// <summary>Added to the priority that decides which player controls the character.</summary>
    [FieldOffset(0x1E4)]
    [Source("EMEVD 2004[28] Set Network Update Authority writes it (3F59A0); 3F0700 adds it to the priority")]
    public int NetworkUpdateAuthority;

    /// <summary>Entity ID of the map part, used by EMEVD.</summary>
    [FieldOffset(0x1E8)]
    [Source("getter 3EFB20 (virtual 300); compared with BuddyStoneParam.talkChrEntityId")]
    public uint EntityId;

    /// <summary>Seconds until the HP of the event parts is adjusted again.</summary>
    [FieldOffset(0x1EC)]
    [Source("3FF620 counts it down and sets it to 1 again after calling 606DB0")]
    public float EventPartsUpdateTimeLeft;

    /// <summary>Place of the character on the navigation mesh.</summary>
    [FieldOffset(0x1F0)]
    [Source("constructor 48C600")]
    public ChrNavmeshPosition* NavmeshPosition;

    /// <summary>Keeps the permanent SpEffects of the NpcParam row active.</summary>
    [FieldOffset(0x1F8)]
    [Source("3FC890 creates it")]
    public NpcSpEffectEquipCtrl* NpcSpEffectEquipCtrl;

    /// <summary>Not named yet. Seen: set to the result of 4F2920 sets up or destroys CS::NpcSpEffectEquipCtrl; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Number of clients the multiplayer scaling was last set for.</summary>
    [FieldOffset(0x208)]
    [Source("3FAF60 compares it with the client count before it applies MultiPlayCorrectionParam")]
    public int MultiPlayClientCount;

    /// <summary>Role used for RoleParam instead of ChrType; -1 none.</summary>
    [FieldOffset(0x20C)]
    [Source("3F1440 looks RoleParam up with it when 0 or more")]
    public int RoleOverride;

    /// <summary>How a death by the game is carried out: whether the character is removed at once.</summary>
    [FieldOffset(0x210)]
    [Source("3EE730 stores its argument with IsDeathForced; 3F8550 reads it once the character is dead and clears it")]
    public byte DeathHandlingMode;

    /// <summary>Slot of the Mimic's Veil form; -1 none.</summary>
    [FieldOffset(0x220)]
    [Source("400090")]
    public int MimicryFormSlot;

    /// <summary>MapMimicryEstablishmentParam row of the form; -1 none.</summary>
    [FieldOffset(0x224)]
    [Source("400090")]
    public int MimicryParamId;

    /// <summary>Map that LightSetId belongs to.</summary>
    [FieldOffset(0x228)]
    [Source("3F70D0 stores the map of the ground with LightSetId; the model gets both (9F2FC0)")]
    public int LightSetMapId;

    /// <summary>Light set used to draw the character; 0 is the default of the map.</summary>
    [FieldOffset(0x22C)]
    [Source("3F70D0 takes it from the Gparam block of the ground's or the character's map part (CF08F0)")]
    public int LightSetId;

    /// <summary>Map that FogParamId belongs to.</summary>
    [FieldOffset(0x230)]
    [Source("3F70D0 stores the map of the ground with FogParamId; the model gets both (9F2FC0)")]
    public int FogMapId;

    /// <summary>Fog settings used to draw the character; 0 is the default of the map.</summary>
    [FieldOffset(0x234)]
    [Source("3F70D0 takes it from the Gparam block of the ground's or the character's map part (CF0350)")]
    public int FogParamId;

    /// <summary>Opacity requested for this frame, 0 to 1.</summary>
    [FieldOffset(0x238)]
    [Source("401FC0 copies RequestedOpacity here every frame")]
    public float FrameOpacity;

    /// <summary>Opacity requested for the next frame, by animation events for example.</summary>
    [FieldOffset(0x23C)]
    [Source("401FC0 resets it to 1 every frame")]
    public float RequestedOpacity;

    /// <summary>Opacity of a fade such as the one after death, 0 to 1.</summary>
    [FieldOffset(0x240)]
    [Source("3FF9D0 adds FadeRate to it; part of the total in 3EFB30")]
    public float FadeOpacity;

    /// <summary>Change of FadeOpacity per second; negative fades out.</summary>
    [FieldOffset(0x244)]
    [Source("3FF9D0")]
    public float FadeRate;

    /// <summary>Opacity factor of a camouflage effect, 0 to 1.</summary>
    [FieldOffset(0x248)]
    [Source("inferred: factor of the total opacity in 3EFB30 and 3EFBA0; 488B80 compares it with the opacity of the camouflage SpEffect")]
    public float CamouflageOpacity;

    /// <summary>Opacity of the fade in and out when the character becomes active or inactive.</summary>
    [FieldOffset(0x24C)]
    [Source("401680 adds ActivateFadeRate to it, limited to 0 to 1")]
    public float ActivateOpacity;

    /// <summary>Change of ActivateOpacity per second; 0 when done.</summary>
    [FieldOffset(0x250)]
    [Source("401680")]
    public float ActivateFadeRate;

    /// <summary>Seconds spent 100 m or more from the player; stops at 5.</summary>
    [FieldOffset(0x254)]
    [Source("3FC7E0 counts it up to 5 while DistanceSquared is at least 100 squared, otherwise resets it")]
    public float FarAwayTime;

    /// <summary>The character was 100 m or more away for more than 5 seconds.</summary>
    [FieldOffset(0x258)]
    [Source("3FC7E0 sets it once FarAwayTime has passed 5 seconds")]
    public bool IsFarAwayLong;

    /// <summary>BlockDrawMask is worked out again at the next update.</summary>
    [FieldOffset(0x259)]
    [Source("3F67E0 sets it when the ground changes; 4025A0 tests it and calls virtual 420, which clears it")]
    public bool IsDrawMaskUpdateRequested;

    /// <summary>Display groups of the character.</summary>
    [FieldOffset(0x25C)]
    [Source("Draw Groups doc; 3F67E0")]
    public fixed uint DisplayGroups[8];

    /// <summary>Groups of the collision it stands on.</summary>
    [FieldOffset(0x27C)]
    [Source("3F67E0 copies them from the ground")]
    public fixed uint GroundGroups[8];

    /// <summary>Display and draw groups together: the character keeps running for these without being drawn.</summary>
    [FieldOffset(0x29C)]
    [Source("Draw Groups doc")]
    public fixed uint ActiveGroups[8];

    /// <summary>Handle of the collision or asset stood on; -1 none.</summary>
    [FieldOffset(0x2C0)]
    [Source("3F67E0")]
    public ulong GroundHandle;

    /// <summary>Handle of the last ground whose settings were copied.</summary>
    [FieldOffset(0x2C8)]
    [Source("3F67E0")]
    public ulong LastGroundHandle;

    /// <summary>Handle of the ground the character first stood on; -1 none.</summary>
    [FieldOffset(0x2D0)]
    [Source("3FF6B0 copies LastGroundHandle here once, when it sets 1C4.6; 3F51C0 clears it")]
    public ulong FirstGroundHandle;

    /// <summary>Handle of the ground that counts for a flying character; -1 none.</summary>
    [FieldOffset(0x2D8)]
    [Source("used instead of LastGroundHandle while bit 1C4.5 is set (3E8240, 3FF6B0, 401AC0)")]
    public ulong FlyingGroundHandle;

    /// <summary>Kind of echo set on the ground; -1 none.</summary>
    [FieldOffset(0x2E0)]
    [Source("3F67E0 copies it from the ground; B04300 gives the player's value to the sound system as its override (DACEF0)")]
    public sbyte ReverbType;

    /// <summary>0 outdoors, 1 half indoors, 2 indoors, 255 not set.</summary>
    [FieldOffset(0x2E1)]
    [Source("3F67E0 copies it from the ground; 3F3D90 and the sound code read it")]
    public byte OutdoorIndoorType;

    /// <summary>0 worked out from what is above the character, 1 outdoors, 2 indoors.</summary>
    [FieldOffset(0x2E2)]
    [Source("3F67E0 copies it from the ground; 3F3D10 answers whether the character is indoors with it")]
    public byte IndoorSetting;

    /// <summary>Whether the ground counts as indoors for the weather, as set on the collision.</summary>
    [FieldOffset(0x2E3)]
    [Source("3F67E0 copies it from the ground; 648E80 gives the player's value to the weather as PlayerIndoorOverride")]
    public byte IndoorWeatherSetting;

    /// <summary>How well enemies see on this ground, as set on the collision.</summary>
    [FieldOffset(0x2E4)]
    [Source("3F67E0 copies it from the ground; 3FFA50 uses it before MapDefaultInfoParam.MapAiSightType to pick GameSystemCommonParam.aiSightRate")]
    public byte GroundAiSightType;

    /// <summary>Overrides the height below which detailed map objects are left out: 0 as the param says, 1 raises the limit out of reach, 2 lowers it out of reach.</summary>
    [FieldOffset(0x2E5)]
    [Source("3F67E0 copies it from the ground; 6D7E90 adds or subtracts 10000 m from the height limit of MapGridCreateHeightDetailLimitInfo with it")]
    public byte LowDetailHeightSetting;

    /// <summary>Sound occlusion area of the ground.</summary>
    [FieldOffset(0x2E6)]
    [Source("3F67E0 copies it from the ground; the sound code compares it with its listener's")]
    public byte EasyOcclusionId;

    /// <summary>
    /// Bit 1: IsGroundResetRequested. The ground settings are read again (3FA2D0 sets it, 401540 and 4614F0 clear it)<br/>
    /// Bit 2: HasGroundSettings. The settings of a ground were copied (3F67E0 sets it when it has copied the settings of a ground)<br/>
    /// Bit 3: IsGroundSafePosition. The map allows this ground as a place to return to and to put summon signs (3F67E0 takes it from the ground's map part (6C5FE0); 659490, 658290 and 658330 only keep a last valid position with it)<br/>
    /// </summary>
    [FieldOffset(0x2E7)]
    public byte Flags_2E7;
    public readonly bool IsGroundResetRequested => (Flags_2E7 >> 1 & 1) != 0;
    public readonly bool HasGroundSettings => (Flags_2E7 >> 2 & 1) != 0;
    public readonly bool IsGroundSafePosition => (Flags_2E7 >> 3 & 1) != 0;

    /// <summary>World height of the water surface over the ground.</summary>
    [FieldOffset(0x2E8)]
    [Source("3F67E0: hit height plus the value of the collision; 4554F0 uses it as the floor when HitMtrlParam.floorHeightType is 1")]
    public float WaterSurfaceHeight;

    /// <summary>Text ID of the place name of the ground.</summary>
    [FieldOffset(0x2EC)]
    [Source("3F67E0 copies it from the ground; 62B6F0 shows the place name")]
    public int LocationTextId;

    /// <summary>Text ID of the alternative place name; -1 none.</summary>
    [FieldOffset(0x2F0)]
    [Source("62B6F0 takes it before LocationTextId; -1 uses LocationTextId")]
    public int SecondLocationTextId;

    /// <summary>Play region of the ground, used by multiplayer.</summary>
    [FieldOffset(0x2F4)]
    [Source("3F67E0 copies it from the ground")]
    public int PlayRegionId;

    /// <summary>Multiplier of how far enemies see it; 1 is normal.</summary>
    [FieldOffset(0x2FC)]
    [Source("3FFA50 works it out from GameSystemCommonParam.aiSightRate; AI module 435AC0 reads it")]
    public float AiSightRate;

    /// <summary>vtable of an embedded CS::ChrSlotSys, whose own fields aren't traced</summary>
    [FieldOffset(0x308)]
    public nint ChrSlotSys;

    /// <summary>Characters this one is pushing against, so that it can walk through them after a while.</summary>
    [FieldOffset(0x348)]
    [Source("constructor 3E6E30 creates 18h bytes with 4C7FF0; 4C8260 adds to it, 4C83C0 counts it down")]
    public ChrPassThroughList* PassThroughList;

    /// <summary>Limits how often a change of ground is sent to the other players.</summary>
    [FieldOffset(0x350)]
    [Source("402180 sends the ground change once it is 1 or more and sets it to 0; the position setters set 1")]
    public float GroundChangeSendTimer;

    /// <summary>A change of ground still has to be sent to the other players.</summary>
    [FieldOffset(0x354)]
    [Source("3F67E0 sets it for a character controlled here; 402180 sends LastGroundHandle and clears it")]
    public bool IsGroundChangeUnsent;

    /// <summary>Moves along with MovingObject.</summary>
    [FieldOffset(0x355)]
    [Source("3FFC20 sets it with MovingObject and forces an update every frame; cleared when it lets go")]
    public bool IsMovingObjectAttached;

    /// <summary>Map object that carries the character along.</summary>
    [FieldOffset(0x358)]
    [Source("3FFC20 stores the map object with its body index and reads them back at the next update")]
    public nint MovingObject;

    /// <summary>Which body of MovingObject the character stands on.</summary>
    [FieldOffset(0x360)]
    [Source("3FFC20 stores the index of the body stood on here and in 36C")]
    public int MovingObjectBodyIndex;

    /// <summary>1 once the character has started to move with a map object.</summary>
    [FieldOffset(0x364)]
    [Source("3FFC20 sets 1 for the player and copies of players and then takes the movement from MovingObject")]
    public byte MovingObjectState;

    /// <summary>Weight the character puts on the map object it stands on; 0 none.</summary>
    [FieldOffset(0x368)]
    [Source("3FFC20 presses on the object (5E61D0) only when it is above 0; 15 for players")]
    public float MovingObjectWeight;

    /// <summary>Body of the moving map object that is stood on; -1 none.</summary>
    [FieldOffset(0x36C)]
    [Source("3FFC20 stores the body index of the ground; 3DA760 sends it with StandingLocalPosition when 0 or more")]
    public int StandingBodyIndex;

    /// <summary>Position of the character relative to the moving map object it stands on.</summary>
    [FieldOffset(0x370)]
    [Source("3FFC20 works it out with C6AAE0 from the position and the body; 3DA760 sends it")]
    public Vector4 StandingLocalPosition;

    /// <summary>Session time from which the received SpEffects count, in steps of 16 ms.</summary>
    [FieldOffset(0x380)]
    [Source("65E2E0 stores the time sent with a joining player's SpEffects; 3EE690 leaves out effects from before it")]
    public uint SpEffectSyncStartTime;

    /// <summary>Local time at which the SpEffects of a joining player arrived, in steps of 16 ms.</summary>
    [FieldOffset(0x384)]
    [Source("65E2E0 copies PlayerGameData+A9C, the clock when the data arrived; 3EE690 takes it off SpEffectSyncApplyTime")]
    public uint SpEffectSyncReceiveTime;

    /// <summary>Local time at which those SpEffects were put on the character, in steps of 16 ms.</summary>
    [FieldOffset(0x388)]
    [Source("65E2E0 stores the clock 3EF070; 3EE690 works out how long an effect has already run with it")]
    public uint SpEffectSyncApplyTime;

    /// <summary>Not named yet. Seen: passed as rcx to A714A0; tested for 0; set to 0.</summary>
    [FieldOffset(0x390)]
    public ulong Unk_390;

    /// <summary>Puts the pose of the behaviour on the skeleton.</summary>
    [FieldOffset(0x398)]
    [Source("401680 passes it to the behaviour")]
    public CSFD4LocationHkaPoseImporter* BehaviorPoseImporter;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to B4BDD0; passed as rcx to virtual 0 of CS::CSFD4LocationHkaPoseImporter.</summary>
    [FieldOffset(0x3A0)]
    public ulong Unk_3A0;

    [FieldOffset(0x3A8)]
    public CSFD4LocationHkaPoseImporter* CSFD4LocationHkaPoseImporter;

    [FieldOffset(0x3B0)]
    public CSFD4LocationAnimSkeletonToMdlObjIdxModifier* CSFD4LocationAnimSkeletonToMdlObjIdxModifier;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x3B8)]
    public ulong Unk_3B8;

    [FieldOffset(0x3C0)]
    public CSClothState ClothState;

    /// <summary>How the cloth is simulated, -5 to 2: -5 not set yet, -3 out of view, 0 full simulation (only a limited number of characters get it), 2 over that limit or settled.</summary>
    [FieldOffset(0x3F0)]
    [Source("3FF170 switches over it with CSClothImp; set by 3F6310; 550 overrides it when -4 or more")]
    public int ClothUpdateMode;

    /// <summary>Frames for which the cloth was not simulated.</summary>
    [FieldOffset(0x3F4)]
    [Source("3FF170 counts it up to CSClothImp+48 while the cloth is not simulated and resets the cloth when it is simulated again")]
    public int ClothOutOfViewFrames;

    /// <summary>Seconds of full cloth simulation left before a body counts as settled.</summary>
    [FieldOffset(0x3F8)]
    [Source("inferred: 3F5E40 sets 3 s; 3FF170 counts it down only while the cloth is fully simulated; debug text 安定死体")]
    public float CorpseSettleTime;

    /// <summary>Square of the distance to the main player, not to the camera (square of metres).</summary>
    [FieldOffset(0x3FC)]
    [Source("3FBF00 works it out from the position of the main player")]
    public float DistanceSquared;

    /// <summary>Square of the distance to the main player without the height (square of metres).</summary>
    [FieldOffset(0x400)]
    [Source("3FBF00 works it out like DistanceSquared without the height; 3F3420 compares it with the activation distances")]
    public float HorizontalDistanceSquared;

    /// <summary>Square of EvaluationScore before anything is added to it.</summary>
    [FieldOffset(0x404)]
    [Source("3FBF00: distance times 1.8 divided by the size, squared")]
    public float SizedDistanceSquared;

    /// <summary>Draw distance of the model (metres).</summary>
    [FieldOffset(0x408)]
    [Source("PartsDrawParam.drawDist")]
    public float DrawDistance;

    /// <summary>Picks the characters kept active when there are too many. Lower is better: near and large characters stay.</summary>
    [FieldOffset(0x40C)]
    [Source("3FBF00: distance times 1.8 divided by the size, more past DrawDistance; debug text 評価値足切り compares it with the limit")]
    public float EvaluationScore;

    /// <summary>Decides how often the character is updated. It grows with distance, so lower is more important.</summary>
    [FieldOffset(0x410)]
    [Source("3FBF00: same base as EvaluationScore with additions for the state; debug text 通常 [%.1f] prints it")]
    public float UpdatePriority;

    [FieldOffset(0x418)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask;

    [FieldOffset(0x448)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_448;

    [FieldOffset(0x478)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_478;

    [FieldOffset(0x4A8)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_4A8;

    [FieldOffset(0x4D8)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_4D8;

    [FieldOffset(0x508)]
    public CSEzVoidTask_CSEzRabbitNoUpdateTask EzVoidTask_CSEzRabbitNoUpdateTask_508;

    /// <summary>
    /// Bit 6: IsRotationDrawn. Debug: draws where the character is turned to (debug drawing 3EA4D0 draws arrows of the rotation and of the ChrCtrl rotation)<br/>
    /// Bit 7: IsFacingDrawn. Debug: draws the direction the character faces (debug drawing 3EA4D0 draws an arrow with the yaw offset of the action flags)<br/>
    /// </summary>
    [FieldOffset(0x538)]
    public byte Flags_538;
    public readonly bool IsRotationDrawn => (Flags_538 >> 6 & 1) != 0;
    public readonly bool IsFacingDrawn => (Flags_538 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsUpdateDisabled. Not updated, set for all characters at once (5EE890 (SetDisableAllChrUpdate) copies the setting of WorldChrManDbgImp here; E63170 sets it)<br/>
    /// Bit 1: IsCarriedByObject. The map object under the character moved it in this frame (3FFC20 clears it and sets it when 45CA70 returns the movement of the object)<br/>
    /// Bit 4: IsDebugRoleKept. The appearance of the role was put on by other code and stays (479280 skips the role change 3FA160 of a mount while it is set; 3F5D50 sets it and 3FA770 clears it)<br/>
    /// Bit 5: IsDebugRoleUsed (tested before DebugRoleId is used)<br/>
    /// Bit 6: IsCounterHitStateDrawn. Debug: marks the character while it takes counter damage (debug drawing 3EA4D0 draws a shape when it is set and SpEffect state 110 is active)<br/>
    /// Bit 7: IsCriticalStateDrawn. Debug: marks the character while it is open to a critical hit (debug drawing 3EA4D0 does the same with SpEffect state 434)<br/>
    /// </summary>
    [FieldOffset(0x539)]
    public byte Flags_539;
    public readonly bool IsUpdateDisabled => (Flags_539 >> 0 & 1) != 0;
    public readonly bool IsCarriedByObject => (Flags_539 >> 1 & 1) != 0;
    public readonly bool IsDebugRoleKept => (Flags_539 >> 4 & 1) != 0;
    public readonly bool IsDebugRoleUsed => (Flags_539 >> 5 & 1) != 0;
    public readonly bool IsCounterHitStateDrawn => (Flags_539 >> 6 & 1) != 0;
    public readonly bool IsCriticalStateDrawn => (Flags_539 >> 7 & 1) != 0;

    /// <summary>Bit 3: IsNoLockOnAngleDrawn. Debug: draws the angle in which the character can't be locked on to (debug drawing 3EA4D0 draws arcs from CSChrActionFlagModule DisableLockOnAngle)</summary>
    [FieldOffset(0x53A)]
    public byte Flags_53A;
    public readonly bool IsNoLockOnAngleDrawn => (Flags_53A >> 3 & 1) != 0;

    /// <summary>
    /// Bit 3: IsHighTextureWanted. Near enough to need the high-resolution textures (inferred: 3F50D0 sets it when the texture level handed over by the LOD update (4CFDE0) is 0; 3F8800 copies it to ChrRes+119)<br/>
    /// Bit 4: IsActionLocal. Dead or acting on its own here, so that its movement isn't taken from other players (401930 works it out every frame; with it 3F4060 returns true and 3F4350 returns false)<br/>
    /// Bit 5: IsWaterSurfaceDrawn. Debug: draws the water surface at the character (debug drawing 3EA4D0 draws a circle at WaterSurfaceHeight)<br/>
    /// Bit 6: IsWaterSurfaceFound. Debug: a water surface was found in this frame (400B60 sets it with WaterSurfaceHeight, the debug drawing clears it)<br/>
    /// </summary>
    [FieldOffset(0x53B)]
    public byte Flags_53B;
    public readonly bool IsHighTextureWanted => (Flags_53B >> 3 & 1) != 0;
    public readonly bool IsActionLocal => (Flags_53B >> 4 & 1) != 0;
    public readonly bool IsWaterSurfaceDrawn => (Flags_53B >> 5 & 1) != 0;
    public readonly bool IsWaterSurfaceFound => (Flags_53B >> 6 & 1) != 0;

    /// <summary>Stamina recovered per second, as last worked out.</summary>
    [FieldOffset(0x53C)]
    [Source("401AC0 stores base times rate times percent")]
    public int StaminaRecoverPerSecond;

    /// <summary>Not named yet. Seen: compared with -1; set to -1.</summary>
    [FieldOffset(0x540)]
    public ulong Unk_540;

    /// <summary>Counts the updates of the character.</summary>
    [FieldOffset(0x548)]
    [Source("3F96C0 adds 1 and starts again after 30000")]
    public int UpdateCounter;

    /// <summary>Role forced by a debug menu.</summary>
    [FieldOffset(0x54C)]
    [Source("used with 539.5")]
    public int DebugRoleId;

    /// <summary>Forced value of ClothUpdateMode; -5 none.</summary>
    [FieldOffset(0x550)]
    [Source("3FF170 uses it instead of ClothUpdateMode when -4 or more; -5 when created")]
    public int ClothUpdateModeOverride;

    /// <summary>Why the place under the character does not count as safe ground: 0 it is safe, 1 an area forbids it, 2 not standing firmly, 3 on a ladder, 4 the ground itself is not.</summary>
    [FieldOffset(0x558)]
    [Source("4025A0 writes it together with 1C6.6 from 3FEB90")]
    public byte UnsafeGroundReason;

    /// <summary>Not named yet. Seen: set to the result of D604B0; passed as rdx to D601D0; passed as rdx to D602D0.</summary>
    [FieldOffset(0x560)]
    public ulong Unk_560;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 4F3D51E; passed as rcx to 4F6D295.</summary>
    [FieldOffset(0x568)]
    public ulong Unk_568;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0x570)]
    public ulong Unk_570;
}
