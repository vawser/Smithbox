using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrIns", Vtable = 0x2A330D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x578)]
public unsafe struct ChrIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of this character: object type in bits 28 to 30 of the low half, map block in the high half.</summary>
    [FieldOffset(0x8)]
    [Source("passed to 62F360 (handle to object lookup), compared with the player's")]
    public ulong FieldInsHandle;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ChrSavedState* Unk_18;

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

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x48)]
    public nint Unk_48;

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

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x74)]
    public uint Unk_74;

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

    [FieldOffset(0xC8)]
    public byte Unk_C8;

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

    [FieldOffset(0xE4)]
    public float Unk_E4;

    /// <summary>Multiplier of the stamina recovery, from the equip load for players.</summary>
    [FieldOffset(0xE8)]
    [Source("661420 writes the equip load rate; 401AC0 multiplies the stamina recovery by it")]
    public float StaminaRecoveryRate;

    [FieldOffset(0x178)]
    [Source("SpEffect give trace")]
    public SpecialEffect* SpecialEffect;

    /// <summary>Handle of the last character that attacked it; -1 none.</summary>
    [FieldOffset(0x180)]
    [Source("4489F0, 4413B0 and 3FB0A0 store the handle of the attacker; 3FC530 looks it up")]
    public ulong LastAttackerHandle;

    [FieldOffset(0x190)]
    [Source("table of the character's modules")]
    public ChrModules* Modules;

    [FieldOffset(0x198)]
    public ChrIns_198* Unk_198;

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
    /// Bit 1: IsUpdateForced. Set: updated every frame whatever the distance (debug text 強制更新)<br/>
    /// Bit 5: FlyingMove (state machine 264 飛行移動状態取得)<br/>
    /// Bit 7: IsFadeOnEnable. Fades in and out when enabled or disabled; clear: appears at once (EMEVD 2004[73] Set Character Fade On Enable (3F66C0))<br/>
    /// </summary>
    [FieldOffset(0x1C4)]
    public byte Flags_1C4;
    public readonly bool IsUpdateFrequencyForced => (Flags_1C4 >> 0 & 1) != 0;
    public readonly bool IsUpdateForced => (Flags_1C4 >> 1 & 1) != 0;
    public readonly bool FlyingMove => (Flags_1C4 >> 5 & 1) != 0;
    public readonly bool IsFadeOnEnable => (Flags_1C4 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 1: PrecisionAiming (state machine 234 精密射撃中か)<br/>
    /// Bit 4: IsInvincible. Takes no damage, set by an event or during a multiplayer warp (EMEVD 2004[15] Set Character Invincibility (5EE5F0))<br/>
    /// </summary>
    [FieldOffset(0x1C5)]
    public byte Flags_1C5;
    public readonly bool PrecisionAiming => (Flags_1C5 >> 1 & 1) != 0;
    public readonly bool IsInvincible => (Flags_1C5 >> 4 & 1) != 0;

    /// <summary>
    /// Bit 0: IsItemRewardGiven. The item drop was given already, or must not be given (3FED50 (item lot) tests it; EMEVD 2004[04] Force Character Death sets it when no rewards are wanted)<br/>
    /// Bit 1: IsRuneRewardGiven. The runes were given already, or must not be given (3FE030 (runes) tests it; EMEVD 2004[04] Force Character Death sets it when no rewards are wanted)<br/>
    /// Bit 4: IsHpBarHidden. An event hides the HP bar; damage numbers and lock-on test it too (EMEVD 2004[30] Set Character HP Bar Display (3EDC80); 777D60 clears the bar when set)<br/>
    /// Bit 7: IsPositionResetRequested (3FA2D0 (EMEVD 2004[81]) sets it, 4025A0 clears it when done)<br/>
    /// </summary>
    [FieldOffset(0x1C6)]
    public byte Flags_1C6;
    public readonly bool IsItemRewardGiven => (Flags_1C6 >> 0 & 1) != 0;
    public readonly bool IsRuneRewardGiven => (Flags_1C6 >> 1 & 1) != 0;
    public readonly bool IsHpBarHidden => (Flags_1C6 >> 4 & 1) != 0;
    public readonly bool IsPositionResetRequested => (Flags_1C6 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 1: IsTransformed. Mimic's Veil is active (SpEffect state 95) (SpEffect state 95 (Mimic's Veil) is active)<br/>
    /// Bit 2: IsCharmed. A charm effect is active (SpEffect state 132); its AI is reset when this changes (SpEffect state 132 is active)<br/>
    /// </summary>
    [FieldOffset(0x1C7)]
    public byte Flags_1C7;
    public readonly bool IsTransformed => (Flags_1C7 >> 1 & 1) != 0;
    public readonly bool IsCharmed => (Flags_1C7 >> 2 & 1) != 0;

    /// <summary>
    /// Bit 1: HasEventPartsDamage. An event gave the character damageable parts; their HP is adjusted to its max HP rate once a second (6070C0 sets it (3F6750) when it creates an event parts damage for the character; 3FF620 tests it)<br/>
    /// Bit 2: IsFallDeath. Falling to death (set by the death fall trigger; revive code clears it)<br/>
    /// Bit 4: IsSetUp. The character is loaded and set up in the world (virtual 50 (3E8240) sets it, virtual 58 (3ED710) clears it; getter 3F2AE0)<br/>
    /// Bit 5: IsDeathFading. The body is fading out (3FAB10 sets it with FadeOpacity and FadeRate)<br/>
    /// </summary>
    [FieldOffset(0x1C8)]
    public byte Flags_1C8;
    public readonly bool HasEventPartsDamage => (Flags_1C8 >> 1 & 1) != 0;
    public readonly bool IsFallDeath => (Flags_1C8 >> 2 & 1) != 0;
    public readonly bool IsSetUp => (Flags_1C8 >> 4 & 1) != 0;
    public readonly bool IsDeathFading => (Flags_1C8 >> 5 & 1) != 0;

    /// <summary>
    /// Bit 3: IsWaterInteractionEnabled. Makes ripples in water (constructor sets it from the debug property ChrIns.WaterInteraction.EnableAll; 3F8210 tests it)<br/>
    /// Bit 4: HasLastWaterInteractionPosition. LastWaterInteractionPosition is filled in (4005C0)<br/>
    /// Bit 5: IsDistanceBasedAuthority. The nearby player gets a higher priority to control it over the network (EMEVD 2004[70] sets it (3F66A0); 3F0700 raises the priority inside 220 m when set)<br/>
    /// Bit 6: IsDisabledOnHitUnload. Disabled when the collision under it is unloaded (EMEVD 2004[69] sets it (5F64F0))<br/>
    /// </summary>
    [FieldOffset(0x1C9)]
    public byte Flags_1C9;
    public readonly bool IsWaterInteractionEnabled => (Flags_1C9 >> 3 & 1) != 0;
    public readonly bool HasLastWaterInteractionPosition => (Flags_1C9 >> 4 & 1) != 0;
    public readonly bool IsDistanceBasedAuthority => (Flags_1C9 >> 5 & 1) != 0;
    public readonly bool IsDisabledOnHitUnload => (Flags_1C9 >> 6 & 1) != 0;

    [FieldOffset(0x1CA)]
    public byte Unk_1CA;

    [FieldOffset(0x1CC)]
    public uint Unk_1CC;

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

    [FieldOffset(0x1F0)]
    public ChrNavmeshPosition* Unk_1F0;

    /// <summary>Keeps the permanent SpEffects of the NpcParam row active.</summary>
    [FieldOffset(0x1F8)]
    [Source("3FC890 creates it")]
    public NpcSpEffectEquipCtrl* NpcSpEffectEquipCtrl;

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

    /// <summary>Slot of the Mimic's Veil form; -1 none.</summary>
    [FieldOffset(0x220)]
    [Source("400090")]
    public int MimicryFormSlot;

    /// <summary>MapMimicryEstablishmentParam row of the form; -1 none.</summary>
    [FieldOffset(0x224)]
    [Source("400090")]
    public int MimicryParamId;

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

    [FieldOffset(0x259)]
    public byte Unk_259;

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

    [FieldOffset(0x2D8)]
    public ulong Unk_2D8;

    /// <summary>0 outdoors, 1 half indoors, 2 indoors, 255 not set.</summary>
    [FieldOffset(0x2E1)]
    [Source("3F67E0 copies it from the ground; 3F3D90 and the sound code read it")]
    public byte OutdoorIndoorType;

    [FieldOffset(0x2E4)]
    public byte Unk_2E4;

    /// <summary>Sound occlusion area of the ground.</summary>
    [FieldOffset(0x2E6)]
    [Source("3F67E0 copies it from the ground; the sound code compares it with its listener's")]
    public byte EasyOcclusionId;

    /// <summary>Bit 1: IsGroundResetRequested. The ground settings are read again (3FA2D0 sets it, 401540 and 4614F0 clear it)</summary>
    [FieldOffset(0x2E7)]
    public byte Flags_2E7;
    public readonly bool IsGroundResetRequested => (Flags_2E7 >> 1 & 1) != 0;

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

    [FieldOffset(0x308)]
    public ChrSlotSys ChrSlotSys;

    [FieldOffset(0x348)]
    public ChrIns_348* Unk_348;

    [FieldOffset(0x350)]
    public float Unk_350;

    [FieldOffset(0x354)]
    public byte Unk_354;

    /// <summary>Puts the pose of the behaviour on the skeleton.</summary>
    [FieldOffset(0x398)]
    [Source("401680 passes it to the behaviour")]
    public CSFD4LocationHkaPoseImporter* BehaviorPoseImporter;

    [FieldOffset(0x3A0)]
    public ulong Unk_3A0;

    [FieldOffset(0x3A8)]
    public CSFD4LocationHkaPoseImporter* CSFD4LocationHkaPoseImporter;

    [FieldOffset(0x3B0)]
    public CSFD4LocationAnimSkeletonToMdlObjIdxModifier* CSFD4LocationAnimSkeletonToMdlObjIdxModifier;

    [FieldOffset(0x3B8)]
    public ulong Unk_3B8;

    [FieldOffset(0x3C0)]
    public CSClothState ClothState;

    /// <summary>How the cloth is simulated, -5 to 2: -5 not set yet, -3 out of view, 0 full simulation (only a limited number of characters get it), 2 over that limit or settled.</summary>
    [FieldOffset(0x3F0)]
    [Source("3FF170 switches over it with CSClothImp; set by 3F6310; 550 overrides it when -4 or more")]
    public int ClothUpdateMode;

    [FieldOffset(0x3F4)]
    public uint Unk_3F4;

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

    [FieldOffset(0x404)]
    public float Unk_404;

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

    [FieldOffset(0x538)]
    public byte Unk_538;

    /// <summary>Bit 5: IsDebugRoleUsed (tested before DebugRoleId is used)</summary>
    [FieldOffset(0x539)]
    public byte Flags_539;
    public readonly bool IsDebugRoleUsed => (Flags_539 >> 5 & 1) != 0;

    [FieldOffset(0x53A)]
    public byte Unk_53A;

    [FieldOffset(0x53B)]
    public byte Unk_53B;

    /// <summary>Stamina recovered per second, as last worked out.</summary>
    [FieldOffset(0x53C)]
    [Source("401AC0 stores base times rate times percent")]
    public int StaminaRecoverPerSecond;

    [FieldOffset(0x540)]
    public ulong Unk_540;

    /// <summary>Role forced by a debug menu.</summary>
    [FieldOffset(0x54C)]
    [Source("used with 539.5")]
    public int DebugRoleId;

    [FieldOffset(0x550)]
    public uint Unk_550;

    [FieldOffset(0x560)]
    public ulong Unk_560;

    [FieldOffset(0x568)]
    public ulong Unk_568;

    [FieldOffset(0x570)]
    public ulong Unk_570;
}
