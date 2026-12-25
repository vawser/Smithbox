using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ChrIns</summary>
[GameClass("CS::ChrIns", Vtable = 0x37E8030, Size = 0x4700)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4700)]
public unsafe struct ChrIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>Entry of the character in its character set: the character, its load state and whether it is disabled or gone.</summary>
    [FieldOffset(0x10)]
    [Source("743EB0 writes bit 0 at A, 73FD30 reads 8 and A")]
    public nint ChrSetEntry;

    /// <summary>State of the character that is kept when it is unloaded.</summary>
    [FieldOffset(0x18)]
    [Source("7305F0 makes it (7304B0); 742D80 restores the character from it")]
    public nint SavedState;

    /// <summary>Set by an event: 0 loaded and active as usual, 1 kept off.</summary>
    [FieldOffset(0x20)]
    [Source("EMEVD 2004[29] Set Character Backread State writes it (B01EA0); 97C4A0 blocks the character when it isn't 0 (reason 4274.4)")]
    public byte BackreadState;

    /// <summary>Set by an event: 0 active only when near enough, 1 always kept active.</summary>
    [FieldOffset(0x21)]
    [Source("EMEVD 2004[35] Set Character Default Backread State writes it (B01010); 97C4A0 then skips the tests for draw groups, distance and patrol")]
    public byte DefaultBackreadState;

    /// <summary>Files of the character: models, animations, sounds and effects.</summary>
    [FieldOffset(0x28)]
    [Source("constructor 7305F0 makes it (912FF0)")]
    public ChrRes* Res;

    /// <summary>Map block of the ground the character stands on; -1 none.</summary>
    [FieldOffset(0x38)]
    [Source("7444C0 writes the block of the ground stood on; getter 73B700")]
    public int GroundBlock;

    /// <summary>Last valid value of GroundBlock.</summary>
    [FieldOffset(0x3C)]
    [Source("7444C0 moves GroundBlock here before a change; getter 73B700 takes it when GroundBlock is -1")]
    public int PreviousGroundBlock;

    /// <summary>Map the ground belongs to; -1 none.</summary>
    [FieldOffset(0x40)]
    [Source("7444C0 writes it; getter 73B720")]
    public int GroundMapId;

    /// <summary>Last valid value of GroundMapId.</summary>
    [FieldOffset(0x44)]
    [Source("7444C0 moves GroundMapId here before a change; getter 73B720 takes it when GroundMapId is -1")]
    public int PreviousGroundMapId;

    /// <summary>Not named yet. Seen: set to WorldChrMan&lt;CS::WorldChrManImp&gt;+A688 ModelDrawHolder; passed as rdx to 82A160; tested for 0.</summary>
    [FieldOffset(0x50)]
    public WorldChrMan_A688* Unk_50;

    /// <summary>The character's model. A character built from AC parts is drawn with AsmModelIns instead.</summary>
    [FieldOffset(0x58)]
    [Source("7592D0 stores the new model; 753E30 and B71850 show and hide it")]
    public CSChrModelIns* ModelIns;

    /// <summary>Not named yet. Seen: passed as rcx to 23789B0; passed as rcx to 14BC130; passed as rcx to 237A980.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Movement, collision and model placement of the character.</summary>
    [FieldOffset(0x80)]
    [Source("constructors 945B20 (CS::EnemyCtrl) and B61FF0 (CS::PlayerCtrl)")]
    public ChrCtrl* ChrCtrl;

    /// <summary>NpcParam row the character was created with.</summary>
    [FieldOffset(0x88)]
    [Source("73E740 looks NpcParam up with it (15BC440) to read threatLv")]
    public int NpcParamId;

    /// <summary>Number of the character model, as in the c0000 file names.</summary>
    [FieldOffset(0x8C)]
    [Source("7592D0 stores it; getter 739E00; 743EB0 compares it with 3100")]
    public int CharacterId;

    /// <summary>Role of the character: player, NPC, enemy, opponent and so on.</summary>
    [FieldOffset(0x90)]
    [Source("setter 743A30, getter 73A4D0")]
    public int ChrType;

    /// <summary>Team deciding who is an enemy or a friend.</summary>
    [FieldOffset(0xA0)]
    [Source("EMEVD 2004[02] Set Character Team Type writes it (745B40); getter 73E240")]
    public byte TeamType;

    /// <summary>Handle of the character in online play.</summary>
    [FieldOffset(0xA8)]
    [Source("getter 702E70, passed to the session code (740E50)")]
    public ulong NetHandle;

    /// <summary>Matrix handed to the model.</summary>
    [FieldOffset(0xB0)]
    [Source("constructor 7305F0")]
    public CSFD4MdlMtx ModelMatrix;

    /// <summary>Position the character was created at.</summary>
    [FieldOffset(0x110)]
    [Source("745520 writes its first argument here; 745E80 moves it with the world")]
    public Vector4 CreatePosition;

    /// <summary>Rotation the character was created with.</summary>
    [FieldOffset(0x120)]
    [Source("745520 writes its second argument here")]
    public Vector4 CreateRotation;

    /// <summary>Home of the character: where it first stood on ground, or the place an event chose.</summary>
    [FieldOffset(0x130)]
    [Source("753F50 stores the position on the first ground; EMEVD 2004[13] Set Character Home writes it (7455A0)")]
    public Vector4 FirstGroundPosition;

    /// <summary>Rotation at home.</summary>
    [FieldOffset(0x140)]
    [Source("753F50 and 7455A0 write it together with FirstGroundPosition")]
    public Vector4 FirstGroundRotation;

    /// <summary>Position inside the map block of the ground.</summary>
    [FieldOffset(0x150)]
    [Source("754730 finds the map block of the ground and takes the position of the block off the character's")]
    public Vector4 BlockPosition;

    /// <summary>LastSupportedPosition is filled in.</summary>
    [FieldOffset(0x160)]
    [Source("747B70 sets it with LastSupportedPosition")]
    public bool HasSupportedPosition;

    /// <summary>Position when the character last stood on something.</summary>
    [FieldOffset(0x170)]
    [Source("747B70 stores the position while 741AE0 says that the character is supported; 732E30 starts it")]
    public Vector4 LastSupportedPosition;

    /// <summary>Time that passes for the character in this update (seconds).</summary>
    [FieldOffset(0x180)]
    [Source("747B70 replaces it by what the hit stop module makes of it; 747390 to 747A20 pass it on")]
    public float ScaledDeltaTime;

    /// <summary>Time since the last update of the character (seconds).</summary>
    [FieldOffset(0x184)]
    [Source("9811F0 stores the elapsed time")]
    public float DeltaTime;

    /// <summary>Update frequency forced by an event; used while IsUpdateFrequencyForced is set.</summary>
    [FieldOffset(0x188)]
    [Source("EMEVD 2004[34] Set Network Update Rate writes it with 364.0 (739910)")]
    public int UpdateFrequency;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); passed as rcx to virtual 48 of CS::CSTargetVelocityRecorder.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt32); returned by 746340 virtual CS::ChrIns[2D8]; passed as rcx to 94BB40.</summary>
    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    /// <summary>Records how the character moves, so that shots can lead the target.</summary>
    [FieldOffset(0x1A8)]
    [Source("constructor 7305F0")]
    public CSTargetVelocityRecorder* TargetVelocityRecorder;

    /// <summary>The character has a target locked on.</summary>
    [FieldOffset(0x1B0)]
    [Source("the lock-on code C33CC0 writes it (7456E0); getter 7410C0; 71B2F0 writes it from the received state")]
    public bool IsLockedOn;

    /// <summary>Position of the locked target.</summary>
    [FieldOffset(0x1C0)]
    [Source("71B2F0 fills it from the received state; 745E80 moves it with the world; getter 73BDD0")]
    public Vector4 LockTargetPosition;

    /// <summary>Not named yet. Seen: passed as xmm0 to B2F5E0; passed as xmm0 to 16D13C0.</summary>
    [FieldOffset(0x1E0)]
    public float Unk_1E0;

    [FieldOffset(0x1E4)]
    public float Unk_1E4;

    [FieldOffset(0x1E8)]
    public float Unk_1E8;

    [FieldOffset(0x1EC)]
    public float Unk_1EC;

    /// <summary>Position and direction the player aims with.</summary>
    [FieldOffset(0x2A0)]
    [Source("6C02B0 copies the four rows of the camera here and sets 365.3; 73D5B0 needs that bit")]
    public Matrix4x4 AimMatrix;

    /// <summary>Position of the target under the reticle.</summary>
    [FieldOffset(0x2E0)]
    [Source("6C02B0 stores the position of the character found on the line of aim, together with TargetHandle")]
    public Vector4 TargetPosition;

    /// <summary>Handle of the target under the reticle; -1 none.</summary>
    [FieldOffset(0x2F0)]
    [Source("6C02B0 stores the character that is aimed at; 73EDF0 answers whether it isn't -1; C33CC0 sets -1")]
    public ulong TargetHandle;

    [FieldOffset(0x308)]
    [Source("SpEffect give trace")]
    public SpecialEffect* SpecialEffect;

    /// <summary>Number of the character model.</summary>
    [FieldOffset(0x318)]
    [Source("getter 73A4C0; constructor 7305F0 stores the same value as CharacterId")]
    public int CharacterIdCopy;

    /// <summary>Table with a part of the character for each kind of work: physics, damage, EN, weapons and so on.</summary>
    [FieldOffset(0x320)]
    [Source("751400 fills it")]
    public ChrModules* Modules;

    /// <summary>Not named yet. Seen: returned by 742C20; passed as xmm0 to 72C4B0; passed as rcx to 72C4B0.</summary>
    [FieldOffset(0x328)]
    public ulong Unk_328;

    /// <summary>Conditions for being active that are met, collected for the next update. Bits: 0 draw groups on, 1 ground ready, 2 near enough, 4 backread on, 5 patrol leader active, 6 right time of day, 7 not dead and gone, 8 the character it hangs on is there.</summary>
    [FieldOffset(0x330)]
    [Source("97C4A0 stores the conditions that are met; 746E90 copies them to ActivateConditions")]
    public uint NextActivateConditions;

    /// <summary>Conditions for being active that are met, with the same bits.</summary>
    [FieldOffset(0x334)]
    [Source("746E90 copies NextActivateConditions into it; 738E20")]
    public uint ActivateConditions;

    /// <summary>The conditions before their last change.</summary>
    [FieldOffset(0x338)]
    [Source("746E90 copies ActivateConditions into it; 738E20 compares the two")]
    public uint PreviousActivateConditions;

    /// <summary>Seconds until the fade in or out starts.</summary>
    [FieldOffset(0x33C)]
    [Source("753DC0 counts it down before the fade; 7428C0 keeps it at 0.3 or less")]
    public float ActivateFadeDelay;

    /// <summary>Seconds until ActivateState must be finished, even when the fade isn't.</summary>
    [FieldOffset(0x340)]
    [Source("738E20 sets 3")]
    public float ActivateStateTimeLeft;

    /// <summary>0 off, 1 active, 2 off because it is dead and gone, 3 fading in, 4 fading out, 5 fading in and 6 fading out because of the time of day.</summary>
    [FieldOffset(0x344)]
    [Source("738E20 and 7362E0 set 3 or 5, 738EF0 the states for switching off; 743140 compares it with 2")]
    public byte ActivateState;

    /// <summary>Seconds left of the fade an event asked for.</summary>
    [FieldOffset(0x348)]
    [Source("743FC0 (EMEVD 2004[1033] Change Character Enable State With Fade) sets it; 74B170 counts it down and then switches the character")]
    public float EnableFadeTimeLeft;

    /// <summary>0 no fade, 1 fading out to be disabled.</summary>
    [FieldOffset(0x34C)]
    [Source("743FC0 sets 1 to switch off and ends with 0 when switching on; 74B170 disables the character at the end of 1")]
    public byte EnableFadeState;

    /// <summary>The effect of the destroyed character is running.</summary>
    [FieldOffset(0x35F)]
    [Source("753A60")]
    public bool IsDeathEffectPlaying;

    /// <summary>Seconds since the effect of the destroyed character started.</summary>
    [FieldOffset(0x360)]
    [Source("753A60 adds the frame time and compares it with GameSystemParam.DeadEffectMaxTime or TentativePlayerParam.deadEffectMaxTime")]
    public float DeathEffectTime;

    /// <summary>
    /// Bit 0: IsUpdateFrequencyForced. Set: UpdateFrequency replaces the distance based rate (739910 writes it with 188 (EMEVD 2004[34]); debug text of 750CC0)<br/>
    /// Bit 1: IsUpdateForced. Set: the next update runs whatever the distance. That update clears it (debug text of 750CC0; 756C60 clears it)<br/>
    /// Bit 2: IsReducedUpdate. Only a part of the update was run in this frame (7566A0 sets it, 756C60 clears it)<br/>
    /// Bit 3: IsInMapDisplayGroup. At least one of its display groups is on (74A7B0 sets it; 750CC0 prints the group mask text when it is clear)<br/>
    /// Bit 4: IsInView. The character is inside the view of the camera (74A7B0 sets it; 750CC0)<br/>
    /// Bit 6: IsGravityDisabled. Gravity is turned off (EMEVD 2004[10] Set Character Gravity writes it (7440C0) together with the physics module; 7467C0 sets it when a fade ends)<br/>
    /// Bit 7: HasStoodOnGround. FirstGroundPosition and FirstGroundHandle are filled in (753F50 sets it when it stores FirstGroundPosition and FirstGroundHandle; 742D80 clears it)<br/>
    /// </summary>
    [FieldOffset(0x364)]
    public byte Flags_364;
    public readonly bool IsUpdateFrequencyForced => (Flags_364 >> 0 & 1) != 0;
    public readonly bool IsUpdateForced => (Flags_364 >> 1 & 1) != 0;
    public readonly bool IsReducedUpdate => (Flags_364 >> 2 & 1) != 0;
    public readonly bool IsInMapDisplayGroup => (Flags_364 >> 3 & 1) != 0;
    public readonly bool IsInView => (Flags_364 >> 4 & 1) != 0;
    public readonly bool IsGravityDisabled => (Flags_364 >> 6 & 1) != 0;
    public readonly bool HasStoodOnGround => (Flags_364 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsDisplayMaskOverridden. The visible parts of the model come from an event and not from the param (EMEVD 2004[26] Change Character DispMask sets it (AF5560); 948900 clears it)<br/>
    /// Bit 3: HasAimMatrix. AimMatrix is filled in for this frame (6C02B0 sets it when it fills AimMatrix; 73D5B0 tests it)<br/>
    /// Bit 4: IsVisible. Clear: the model isn't drawn (753E30 and B71850 hide the model when it is clear; B020E0 writes it)<br/>
    /// Bit 5: IsInvincible. Takes no damage, set by an event (EMEVD 2004[15] Set Character Invincibility (AF6F40); 740C50 tests it)<br/>
    /// Bit 7: IsAttachedToCharacter. The character hangs on another character (753F50 stores whether the attach module has a parent and acts on the change)<br/>
    /// </summary>
    [FieldOffset(0x365)]
    public byte Flags_365;
    public readonly bool IsDisplayMaskOverridden => (Flags_365 >> 0 & 1) != 0;
    public readonly bool HasAimMatrix => (Flags_365 >> 3 & 1) != 0;
    public readonly bool IsVisible => (Flags_365 >> 4 & 1) != 0;
    public readonly bool IsInvincible => (Flags_365 >> 5 & 1) != 0;
    public readonly bool IsAttachedToCharacter => (Flags_365 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsDeathForced. The character was killed by the game and its death still has to be carried out (739670 and 7396C0 set it; 746B30 carries it out and clears it)<br/>
    /// Bit 1: IsItemRewardGiven. The item drop was given already (752780 (item lot) tests and sets it)<br/>
    /// Bit 2: IsKillRewardGiven. The reward for destroying the character was given already (751120 tests it, gives the reward of the NpcParam row and sets it)<br/>
    /// Bit 4: IsAlwaysDrawn. Drawn whatever its display groups say (EMEVD 2004[54] Set Always Draw Character writes it (B01050); 753F50 then uses a full set of groups)<br/>
    /// Bit 5: IsRewardDisabled. Destroying the character gives no reward (EMEVD 2004[04] Force Character Death writes it (738D20); 73FD90 tests it before a reward is given)<br/>
    /// Bit 6: IsHpBarHidden. No HP bar is shown for the character (EMEVD 2004[30] Set Character HP Bar Display writes it (738D60); 73F300 sets it when NpcParam gives no bar)<br/>
    /// </summary>
    [FieldOffset(0x366)]
    public byte Flags_366;
    public readonly bool IsDeathForced => (Flags_366 >> 0 & 1) != 0;
    public readonly bool IsItemRewardGiven => (Flags_366 >> 1 & 1) != 0;
    public readonly bool IsKillRewardGiven => (Flags_366 >> 2 & 1) != 0;
    public readonly bool IsAlwaysDrawn => (Flags_366 >> 4 & 1) != 0;
    public readonly bool IsRewardDisabled => (Flags_366 >> 5 & 1) != 0;
    public readonly bool IsHpBarHidden => (Flags_366 >> 6 & 1) != 0;

    /// <summary>
    /// Bit 0: IsGroundSafe. The ground under the character is of a kind that is safe to return to (7571D0 stores the result of 752170, which wants firm ground that can't move)<br/>
    /// Bit 2: IsDamageIgnored. Takes no damage (inferred: 740C50 and 740CF0 treat it like IsInvincible; nothing was seen that sets it)<br/>
    /// Bit 6: IsTeamTypeChanged. The team changed since the last update (745B40 and 745BB0 set it; 755A10 then resets the AI and clears it)<br/>
    /// </summary>
    [FieldOffset(0x367)]
    public byte Flags_367;
    public readonly bool IsGroundSafe => (Flags_367 >> 0 & 1) != 0;
    public readonly bool IsDamageIgnored => (Flags_367 >> 2 & 1) != 0;
    public readonly bool IsTeamTypeChanged => (Flags_367 >> 6 & 1) != 0;

    /// <summary>
    /// Bit 2: IsOnMovingObject. Stands on a map object that can carry it along (the ride code 8E7930 and the throw code 8F7080 refuse while it is set)<br/>
    /// Bit 3: IsGravityDisabledAfterFade. Gravity is turned off once the body has faded out (7467C0 turns gravity off with it when the fade reaches 0)<br/>
    /// Bit 4: IsPlacedInMap. The character comes from a map part and keeps the map block of that part (741160 and 733B60 test it, else they compare the block of the handle)<br/>
    /// Bit 5: IsEventPartsMaxHpUpdated. The largest HP of the parts given by an event follows the SpEffects of the character (744240 sets it for the event parts code (B10190, B10340); 753EB0 then works out the largest HP of the parts once a second (AB0CC0))<br/>
    /// Bit 6: IsFallDeath. Falling to death (setter 7455F0: 8C3550 sets it on touching a fall death area, 17C5D10 clears it when the player is put back; 742D80 and 736600 clear it too)<br/>
    /// Bit 7: IsEnableStateChanged. Enabled or disabled since the last check (743EB0 and 743FC0 set it, 7467C0 clears it)<br/>
    /// </summary>
    [FieldOffset(0x368)]
    public byte Flags_368;
    public readonly bool IsOnMovingObject => (Flags_368 >> 2 & 1) != 0;
    public readonly bool IsGravityDisabledAfterFade => (Flags_368 >> 3 & 1) != 0;
    public readonly bool IsPlacedInMap => (Flags_368 >> 4 & 1) != 0;
    public readonly bool IsEventPartsMaxHpUpdated => (Flags_368 >> 5 & 1) != 0;
    public readonly bool IsFallDeath => (Flags_368 >> 6 & 1) != 0;
    public readonly bool IsEnableStateChanged => (Flags_368 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsSetUp. The character is loaded and set up in the world (getter 73F840; 7387E0 clears it when the character is taken down)<br/>
    /// Bit 3: HasEventParts. An event gave the character parts with HP of their own (AB0C50 sets it when it registers a part of EMEVD 2004[22]; B0FDC0, B0FE70, B108E0 and others return when it is clear)<br/>
    /// Bit 5: IsFullUpdateForced. Updated in full in this frame (740920, 7419C0 and 751FE0 take the update frequency as 0 with it; 7571D0 clears it)<br/>
    /// Bit 6: IsBehaviorResetRequested. The behaviour is reset in the next update (743340 sets it; 756C60 resets the behaviour module and clears it)<br/>
    /// </summary>
    [FieldOffset(0x369)]
    public byte Flags_369;
    public readonly bool IsSetUp => (Flags_369 >> 0 & 1) != 0;
    public readonly bool HasEventParts => (Flags_369 >> 3 & 1) != 0;
    public readonly bool IsFullUpdateForced => (Flags_369 >> 5 & 1) != 0;
    public readonly bool IsBehaviorResetRequested => (Flags_369 >> 6 & 1) != 0;

    /// <summary>
    /// Bit 0: IsModelModifierResetRequested. The object that carries the animated pose to the model has to be made again (736470 sets it with the wanted mode; 74B170 calls virtual 98 and clears it)<br/>
    /// Bit 4: IsFallDeathHandled. The game is putting the player back after a fall; no damage meanwhile (step CSFallDeadStep (17C58C0) writes it; 740C50 ignores damage with it)<br/>
    /// Bit 5: HasReachedGround. The home position was taken since the last reset (753F50 sets it when the character first stands on ground)<br/>
    /// Bit 6: IsDeathPending. The character was destroyed and its death and rewards still have to be handled (742D30 sets it, called by 7AB5D0; 7562C0 and 746B30 give the rewards with it and clear it)<br/>
    /// Bit 7: IsDeathFadeStarted. The destroyed character has finished its death and fades out if its NpcParam row says so (756770 sets it once the death is finished (703930), with ActivateFadeRate from GameSystemParam.DeadFadeOutTimeSec when NpcParam asks for the fade)<br/>
    /// </summary>
    [FieldOffset(0x36A)]
    public byte Flags_36A;
    public readonly bool IsModelModifierResetRequested => (Flags_36A >> 0 & 1) != 0;
    public readonly bool IsFallDeathHandled => (Flags_36A >> 4 & 1) != 0;
    public readonly bool HasReachedGround => (Flags_36A >> 5 & 1) != 0;
    public readonly bool IsDeathPending => (Flags_36A >> 6 & 1) != 0;
    public readonly bool IsDeathFadeStarted => (Flags_36A >> 7 & 1) != 0;

    /// <summary>Bit 4: IsKilledByFall. Destroyed by a fall (7396C0 sets it, called only by the fall damage code 88E0B0; 746B30 then asks for action 6 and not for the usual death action)</summary>
    [FieldOffset(0x36B)]
    public byte Flags_36B;
    public readonly bool IsKilledByFall => (Flags_36B >> 4 & 1) != 0;

    /// <summary>An inactive character becomes active below it; -1 takes the value of the map.</summary>
    [FieldOffset(0x378)]
    [Source("743E10 stores the square of its distance less 10 m; 740110 compares HorizontalDistanceSquared and VerticalDistanceSquared with it")]
    public float ActivateDistanceSquared;

    /// <summary>An active character is switched off above it; -1 takes the value of the map.</summary>
    [FieldOffset(0x37C)]
    [Source("743E10 stores the square of its distance; 740110 compares the same two distances with it")]
    public float DeactivateDistanceSquared;

    /// <summary>Entity ID of the map part, used by EMEVD.</summary>
    [FieldOffset(0x388)]
    [Source("getter 73B1B0 (virtual 360); B66BC0 compares it")]
    public uint EntityId;

    /// <summary>Seconds until the largest HP of the event parts is worked out again.</summary>
    [FieldOffset(0x38C)]
    [Source("753EB0 counts it down and sets it to 1 again after calling B0FDC0")]
    public float EventPartsUpdateTimeLeft;

    /// <summary>The character is an AC made of parts, of a player or an NPC.</summary>
    [FieldOffset(0x3B2)]
    [Source("constructor B61FF0 of PlayerIns sets it; read by the code for AC parts")]
    public bool IsPlayerLike;

    /// <summary>Not named yet. Seen: passed as r9 to 712FB0 sets up or destroys CS::ComManipulator; passed as rcx to 911800; passed as rcx to 912550.</summary>
    [FieldOffset(0x3B8)]
    public ulong Unk_3B8;

    /// <summary>Not named yet. Seen: passed as rcx to 912B50; passed as rcx to 912B90; tested for 0.</summary>
    [FieldOffset(0x3C0)]
    public ulong Unk_3C0;

    [FieldOffset(0x3C8)]
    public NpcSpEffectEquipCtrl* NpcSpEffectEquipCtrl;

    /// <summary>Control by the AI; null when the character has none.</summary>
    [FieldOffset(0x3D0)]
    [Source("5322D0 reads the AI (1A0) from it; 74BE10 stops it on death")]
    public ChrManipulator* AiManipulator;

    /// <summary>Updates that still run whatever the distance.</summary>
    [FieldOffset(0x3E0)]
    [Source("756C60 counts it down; 750CC0 then prints the forced update text")]
    public int ForcedUpdateCount;

    /// <summary>Not named yet. Seen: passed as xmm0 to 13A92F0; used in shufps with CS::ChrIns+5F0; shufps CS::ChrIns+5F0.</summary>
    [FieldOffset(0x5F0)]
    public Vector4 Unk_5F0;

    /// <summary>Not named yet. Seen: address passed as rdx to 36AD20; shufps CS::ChrIns+600; used in shufps with CS::ChrIns+600.</summary>
    [FieldOffset(0x600)]
    public Vector4 Unk_600;

    /// <summary>Not named yet. Seen: used in mulss with CS::ChrIns+402C FadeOpacity; set to 1f.</summary>
    [FieldOffset(0x4028)]
    public float Unk_4028;

    /// <summary>Opacity of a fade, 0 invisible to 1.</summary>
    [FieldOffset(0x402C)]
    [Source("7467C0 adds FadeRate times the frame time")]
    public float FadeOpacity;

    /// <summary>Change of FadeOpacity per second.</summary>
    [FieldOffset(0x4030)]
    [Source("7467C0")]
    public float FadeRate;

    /// <summary>Not named yet. Seen: used in mulss with a calculation with CS::ChrIns+402C FadeOpacity; set to 1f.</summary>
    [FieldOffset(0x4034)]
    public float Unk_4034;

    /// <summary>Opacity asked for this frame only, 0 to 1.</summary>
    [FieldOffset(0x4038)]
    [Source("setter 7433D0; set back to 1 after every use")]
    public float FrameOpacity;

    /// <summary>Opacity of the fade when the character becomes active or inactive, 0 to 1.</summary>
    [FieldOffset(0x4040)]
    [Source("753DC0 adds ActivateFadeRate; 743FC0 starts it")]
    public float ActivateOpacity;

    /// <summary>Not named yet. Seen: used in mulss with a calculation with CS::ChrIns+4040 ActivateOpacity.</summary>
    [FieldOffset(0x4044)]
    public float Unk_4044;

    /// <summary>Change of ActivateOpacity per second.</summary>
    [FieldOffset(0x4048)]
    [Source("743FC0, 738DA0 and 756770 set it")]
    public float ActivateFadeRate;

    /// <summary>Not named yet. Seen: passed as rdx to 10F5C90; passed as rdx to 10EED60; passed as rdx to 10E16A0.</summary>
    [FieldOffset(0x4051)]
    public byte Unk_4051;

    /// <summary>Not named yet. Seen: set to the result of 967D20; compared with the result of 967D20.</summary>
    [FieldOffset(0x4052)]
    public byte Unk_4052;

    /// <summary>Display groups of the character.</summary>
    [FieldOffset(0x4054)]
    [Source("7444C0 copies them from the ground; 753F50")]
    public fixed uint DisplayGroups[8];

    /// <summary>Second set of groups taken from the ground.</summary>
    [FieldOffset(0x4074)]
    [Source("7444C0 copies them from the ground")]
    public fixed uint GroundGroups[8];

    /// <summary>Third set of groups taken from the ground.</summary>
    [FieldOffset(0x4094)]
    [Source("7444C0 and 753F50")]
    public fixed uint ActiveGroups[8];

    /// <summary>Handle of the collision, asset or map part stood on; -1 none.</summary>
    [FieldOffset(0x40B8)]
    [Source("7444C0")]
    public ulong GroundHandle;

    /// <summary>Handle of the last ground whose settings were copied.</summary>
    [FieldOffset(0x40C0)]
    [Source("7444C0; 752170 looks the ground up with it")]
    public ulong LastGroundHandle;

    /// <summary>Handle of the ground the character first stood on; -1 none.</summary>
    [FieldOffset(0x40C8)]
    [Source("753F50")]
    public ulong FirstGroundHandle;

    /// <summary>Handle of a ground that counts although the character doesn't stand on it; -1 none.</summary>
    [FieldOffset(0x40D0)]
    [Source("753F50 takes it as the ground when 364.5 is set")]
    public ulong FlyingGroundHandle;

    /// <summary>Play region of the ground.</summary>
    [FieldOffset(0x40D8)]
    [Source("7444C0 copies it from the ground (AF86E0)")]
    public int PlayRegionId;

    /// <summary>Kind of echo set on the ground; -1 none.</summary>
    [FieldOffset(0x40DC)]
    [Source("7444C0 copies it from the ground; 1278170")]
    public sbyte ReverbType;

    /// <summary>Whether the ground says it is indoors: 0 outdoors, 1 half indoors, 2 indoors, -1 not set.</summary>
    [FieldOffset(0x40DD)]
    [Source("7444C0 copies it from the ground next to ReverbType; 1643600 reads the player's")]
    public sbyte OutdoorIndoor;

    /// <summary>0 worked out from what is above the character, 1 outdoors, 2 indoors.</summary>
    [FieldOffset(0x40DE)]
    [Source("7444C0 copies it from the ground; 740BD0 answers whether the character is indoors with it")]
    public byte IndoorSetting;

    /// <summary>World height of the water surface over the ground.</summary>
    [FieldOffset(0x40E0)]
    [Source("7444C0: hit height plus the value of the collision; 8C14E0 uses it when HitMtrlParam.floorHeightType is 1")]
    public float WaterSurfaceHeight;

    /// <summary>The ground is kept until the game chooses another.</summary>
    [FieldOffset(0x40E4)]
    [Source("C279F0 sets it with a given ground; 7444C0 then ignores other grounds")]
    public bool IsGroundLocked;

    /// <summary>Not named yet. Seen: compared with 0; set to 1; set to 0.</summary>
    [FieldOffset(0x40E5)]
    public ushort Unk_40E5;

    /// <summary>The settings of a ground were copied.</summary>
    [FieldOffset(0x40E7)]
    [Source("7444C0 sets it, 732E30 clears it")]
    public bool HasGroundSettings;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x40E8)]
    public byte Unk_40E8;

    /// <summary>Not named yet. Seen: set to 101h; set to 0.</summary>
    [FieldOffset(0x40E9)]
    public byte Unk_40E9;

    /// <summary>The ground of the character it hangs on counts.</summary>
    [FieldOffset(0x40EB)]
    [Source("76F970 sets it, 770590 clears it; 73F8C0 tests it")]
    public bool IsAttachGroundUsed;

    /// <summary>Effects and helpers attached to the character.</summary>
    [FieldOffset(0x40F0)]
    [Source("constructor 7305F0; 921B50 ends its slots when the character is disabled")]
    public ChrSlotSysBase SlotSys;

    [FieldOffset(0x4190)]
    public float Unk_4190;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::ChrIns+4194).</summary>
    [FieldOffset(0x4194)]
    public float Unk_4194;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::ChrIns+4198).</summary>
    [FieldOffset(0x4198)]
    public float Unk_4198;

    [FieldOffset(0x419C)]
    public float Unk_419C;

    /// <summary>Time stamp of the SpEffects of a joining player, in steps of 16 ms.</summary>
    [FieldOffset(0x41A0)]
    [Source("7395F0 compares it with its argument and works out the time that passed since then")]
    public int SpEffectSyncApplyTime;

    /// <summary>Local time at which these SpEffects arrived, in steps of 16 ms.</summary>
    [FieldOffset(0x41A4)]
    [Source("7395F0")]
    public int SpEffectSyncReceiveTime;

    /// <summary>Takes the pose of the skeleton over to the model.</summary>
    [FieldOffset(0x41B0)]
    [Source("73CA00 hands it out; 72BBA0 finds a bone with it")]
    public CSFD4LocationHkaPoseImporter* BehaviorPoseImporter;

    [FieldOffset(0x41B8)]
    public CSFD4LocationHkaPoseImporter* CSFD4LocationHkaPoseImporter;

    /// <summary>Not named yet. Seen: set to a new object of 98h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 12F8C10.</summary>
    [FieldOffset(0x41C0)]
    public ulong Unk_41C0;

    /// <summary>State of the cloth simulation.</summary>
    [FieldOffset(0x41C8)]
    [Source("constructor 7305F0")]
    public CSClothState ClothState;

    /// <summary>Which kind of cloth update is wanted, -5 to 2. Without effect in this game.</summary>
    [FieldOffset(0x41F8)]
    [Source("setter 743A60 (from 93AA30), getter 73A4E0; 753860 chooses a cloth function with it, but these functions are empty in this game")]
    public int ClothUpdateMode;

    /// <summary>Updates run with ClothUpdateMode 0. Without effect in this game.</summary>
    [FieldOffset(0x41FC)]
    [Source("753860 counts it up to the limit of CSClothImp while the mode is 0 and else down")]
    public int ClothUpdateCount;

    /// <summary>Not named yet. Seen: copied to CS::ChrIns+4204; bits a calculation with CS::ChrIns+4204 tested; set to 0.</summary>
    [FieldOffset(0x4200)]
    public uint Unk_4200;

    /// <summary>Square of the distance to the main player, not to the camera (square metres).</summary>
    [FieldOffset(0x4250)]
    [Source("735BE0 works it out from the position of the main player")]
    public float DistanceSquared;

    /// <summary>Square of the horizontal distance to the main player.</summary>
    [FieldOffset(0x4254)]
    [Source("735BE0 leaves the height out")]
    public float HorizontalDistanceSquared;

    /// <summary>Square of the difference in height to the main player.</summary>
    [FieldOffset(0x4258)]
    [Source("735BE0 keeps only the height; 740110 compares it with ActivateDistanceSquared")]
    public float VerticalDistanceSquared;

    /// <summary>Distance used for the update rate; large characters count as nearer.</summary>
    [FieldOffset(0x4264)]
    [Source("74A7B0: distance times 10 divided by the size of the character, squared")]
    public float SizedDistanceSquared;

    /// <summary>Distance up to which the character is drawn (metres).</summary>
    [FieldOffset(0x4268)]
    [Source("73F300 stores the result of 15BE690 (PartsDrawParam.drawDist)")]
    public float DrawDistance;

    /// <summary>Score by distance and state for choosing which characters stay active; lower is more important.</summary>
    [FieldOffset(0x426C)]
    [Source("74A7B0: distance divided by the size, with additions out of draw distance and by state")]
    public float EvaluationScore;

    /// <summary>Decides how often the character is updated. It grows with distance, so lower is more important.</summary>
    [FieldOffset(0x4270)]
    [Source("74A7B0: same base as EvaluationScore with additions for the state; debug text of 750CC0 prints it")]
    public float UpdatePriority;

    /// <summary>
    /// Bit 0: IsDrawGroupOff. Not active because its draw groups are off (debug text (750880) names the draw group)<br/>
    /// Bit 1: IsGroundUnstable. Not active because the collision under it isn't ready (debug text (750880) says that the hit is unstable)<br/>
    /// Bit 2: IsTooFarAway. Not active because it is too far away (debug text (750880) names the distance)<br/>
    /// Bit 3: IsOverActiveLimit. Not active because other characters filled the limit (debug text (750880) names the active limit; 97C4A0 sets it at first and clears it for the characters within the limit)<br/>
    /// Bit 4: IsBackreadDisabled. Not active because its backread is off (debug text (750880) says that backread is off)<br/>
    /// Bit 5: IsPatrolLeaderInactive. Not active because the leader of its patrol is off. Not used in this game (debug text (750880) says that the patrol leader is off; the test 740500 always passes, so it is never set)<br/>
    /// Bit 6: IsOutsideActiveTime. Not active because it only appears at other times of the day (97C4A0 sets it when virtual 638 fails; for enemies (948600) that compares the time of day with two minutes of the data module)<br/>
    /// Bit 7: IsGone. Not active because it is dead and gone (debug text (750880) says that it is dead and gone)<br/>
    /// Bit 8: IsAttachParentGone. Not active because the character it hangs on is gone (debug text (750880) says that the character it is attached to is gone)<br/>
    /// </summary>
    [FieldOffset(0x4274)]
    public ushort Flags_4274;
    public readonly bool IsDrawGroupOff => (Flags_4274 >> 0 & 1) != 0;
    public readonly bool IsGroundUnstable => (Flags_4274 >> 1 & 1) != 0;
    public readonly bool IsTooFarAway => (Flags_4274 >> 2 & 1) != 0;
    public readonly bool IsOverActiveLimit => (Flags_4274 >> 3 & 1) != 0;
    public readonly bool IsBackreadDisabled => (Flags_4274 >> 4 & 1) != 0;
    public readonly bool IsPatrolLeaderInactive => (Flags_4274 >> 5 & 1) != 0;
    public readonly bool IsOutsideActiveTime => (Flags_4274 >> 6 & 1) != 0;
    public readonly bool IsGone => (Flags_4274 >> 7 & 1) != 0;
    public readonly bool IsAttachParentGone => (Flags_4274 >> 8 & 1) != 0;

    /// <summary>Which update tasks run for the character: 0, 1 or 2.</summary>
    [FieldOffset(0x4278)]
    [Source("743140 stores the mode it registered the tasks for; getter 73E570")]
    public int UpdateMode;

    /// <summary>vtable of an embedded CS::CSEzVoidTask&lt;CS::CSEzRabbitNoUpdateTask,*&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x4280)]
    public nint EzVoidTask_CSEzRabbitNoUpdateTask;

    /// <summary>vtable of an embedded CS::CSEzVoidTask&lt;CS::CSEzRabbitNoUpdateTask,*&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x42A8)]
    public nint EzVoidTask_CSEzRabbitNoUpdateTask_42A8;

    [FieldOffset(0x42D0)]
    public CSEzTask EzTask;

    [FieldOffset(0x4300)]
    public CSEzTask EzTask_4300;

    [FieldOffset(0x4330)]
    public CSEzTask EzTask_4330;

    [FieldOffset(0x4360)]
    public CSEzTask EzTask_4360;

    [FieldOffset(0x4390)]
    public CSEzTask EzTask_4390;

    [FieldOffset(0x43C0)]
    public CSEzTask EzTask_43C0;

    [FieldOffset(0x43F0)]
    public CSEzTask EzTask_43F0;

    [FieldOffset(0x4420)]
    public CSEzTask EzTask_4420;

    [FieldOffset(0x4450)]
    public CSEzTask EzTask_4450;

    [FieldOffset(0x4480)]
    public CSEzTask EzTask_4480;

    [FieldOffset(0x44B0)]
    public CSEzTask EzTask_44B0;

    [FieldOffset(0x44E0)]
    public CSEzTask EzTask_44E0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addps CS::ChrIns+4560); shufps CS::ChrIns+4560; used in shufps with CS::ChrIns+4560.</summary>
    [FieldOffset(0x4560)]
    public Vector4 Unk_4560;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addps CS::ChrIns+4570); passed as xmm3 to 3A2390; shufps CS::ChrIns+4570.</summary>
    [FieldOffset(0x4570)]
    public Vector4 Unk_4570;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addps CS::ChrIns+4580); passed as xmm3 to 3A2390; used in shufps with CS::ChrIns+4580.</summary>
    [FieldOffset(0x4580)]
    public Vector4 Unk_4580;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addps CS::ChrIns+4590); passed as xmm3 to 3A2390; shufps CS::ChrIns+4590.</summary>
    [FieldOffset(0x4590)]
    public Vector4 Unk_4590;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addps CS::ChrIns+45A0); passed as xmm3 to 3A2390; shufps CS::ChrIns+45A0.</summary>
    [FieldOffset(0x45A0)]
    public Vector4 Unk_45A0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addps CS::ChrIns+45B0); shufps CS::ChrIns+45B0; used in shufps with CS::ChrIns+45B0.</summary>
    [FieldOffset(0x45B0)]
    public Vector4 Unk_45B0;

    /// <summary>Not named yet. Seen: bits 4 tested; bits 40h tested; bits Fh tested.</summary>
    [FieldOffset(0x45C0)]
    public byte Unk_45C0;

    /// <summary>Not named yet. Seen: bits 4 tested; bits 1 tested; bits 8 tested.</summary>
    [FieldOffset(0x45C1)]
    public byte Unk_45C1;

    /// <summary>Not named yet. Seen: bits 20h tested; bits 10h tested; bits 40h tested.</summary>
    [FieldOffset(0x45C2)]
    public byte Unk_45C2;

    /// <summary>Not named yet. Seen: bits 4 tested; bits 10h tested; bits 1 tested.</summary>
    [FieldOffset(0x45C3)]
    public byte Unk_45C3;

    /// <summary>Not named yet. Seen: compared with -1.</summary>
    [FieldOffset(0x460C)]
    public uint Unk_460C;

    /// <summary>Replaces the material of the ground the character stands on; -1 none.</summary>
    [FieldOffset(0x4610)]
    [Source("8C1400 (material module) stores it as GroundHitMaterialId when it isn't negative; getter 73ADA0")]
    public int GroundHitMaterialOverride;

    /// <summary>Counts the updates of the character.</summary>
    [FieldOffset(0x4614)]
    [Source("747B70 adds 1 and starts again at 30000")]
    public int UpdateCount;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x4625)]
    public byte Unk_4625;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x462D)]
    public byte Unk_462D;

    /// <summary>Not named yet. Seen: returned by 73A860 virtual CS::ChrIns[630]; set to argument rdx.</summary>
    [FieldOffset(0x462E)]
    public byte Unk_462E;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; passed as rdx to 15DB980; tested for 0.</summary>
    [FieldOffset(0x4630)]
    public ulong Unk_4630;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 9AFEF0; passed as rcx to 9AFF40.</summary>
    [FieldOffset(0x4638)]
    public ulong Unk_4638;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 1749200; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x4640)]
    public ulong Unk_4640;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x4649)]
    public byte Unk_4649;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x464A)]
    public byte Unk_464A;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x464B)]
    public byte Unk_464B;

    /// <summary>Not named yet. Seen: set to the result of 3CEC60; compared with 0; points to an object: reads its +90 (UInt64).</summary>
    [FieldOffset(0x46E0)]
    public ulong Unk_46E0;

    [FieldOffset(0x46E8)]
    public ulong Unk_46E8;
}
