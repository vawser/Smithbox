using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrIns</summary>
[GameClass("NS_SPRJ::ChrIns", Vtable = 0x2A22948, Size = 0x2000)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2000)]
public unsafe struct ChrIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to 9E5B60; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Entry of the character in its character set: its load state and whether it is hidden.</summary>
    [FieldOffset(0x18)]
    [Source("9FAD10 prints its load states; 9EEED0 tests them")]
    public ChrSetEntry* ChrSetEntry;

    /// <summary>What events forced on the character, kept for when it loads again.</summary>
    [FieldOffset(0x20)]
    [Source("debug text 9FAD10 prints its members as \"Backup ...\"")]
    public ChrSavedState* SavedState;

    /// <summary>An event keeps the character from loading.</summary>
    [FieldOffset(0x28)]
    [Source("EMEVD 2004 setter 750370; debug text \"Disable Event Backread State\"")]
    public bool IsBackreadDisabled;

    /// <summary>An event keeps the character loaded.</summary>
    [FieldOffset(0x29)]
    [Source("EMEVD 2004 setter 7502A0 (ChrCmd_SetAlwayEnableBackread_forEvent); 74F990 sets it for a bullet owner")]
    public bool IsAlwaysBackread;

    /// <summary>Loading state and files of the character.</summary>
    [FieldOffset(0x30)]
    [Source("constructor 9E88E0; 9EF830 reads its state and ChrFiles; 9F2D30 asks it for animation files")]
    public ChrRes* ChrRes;

    /// <summary>Number of the map block the character stands on, counted among all blocks; -1 none.</summary>
    [FieldOffset(0x38)]
    [Source("9F5820 stores HitIns.BlockIndex (+6B) of the ground stood on; virtual 68 returns it")]
    public int GroundBlockIndex;

    /// <summary>Value GroundBlockIndex had before the character last changed ground.</summary>
    [FieldOffset(0x3C)]
    [Source("9F5820 moves GroundBlockIndex here at every change of ground, also within a block; virtual 68 falls back to it")]
    public int PreviousGroundBlockIndex;

    /// <summary>Only a debug menu reads and changes it.</summary>
    [FieldOffset(0x40)]
    [Source("debug text 9FAD10 \"damage rate taken in stealth mode\"")]
    public float StealthDamageRate;

    /// <summary>The model instance of the character; null while it has none.</summary>
    [FieldOffset(0x48)]
    [Source("A04500 copies the matrix and 9F6B20 the opacity and draw groups into it")]
    public nint ModelIns;

    [FieldOffset(0x50)]
    [Source("PlayerCtrl on a player")]
    public ChrCtrl* ChrCtrl;

    /// <summary>What controls the character: pad, AI or network. Null when it is created without one.</summary>
    [FieldOffset(0x58)]
    [Source("A11F60 stores EnemyIns+2000 (NetAIManipulator); 9F4CE0 and A37560 call it")]
    public ChrManipulator* Manipulator;

    [FieldOffset(0x60)]
    public SprjChrTaeAnimEvent* ChrTaeAnimEvent;

    /// <summary>NpcParam row the character was created with.</summary>
    [FieldOffset(0x68)]
    [Source("9E7A60 stores the constructor argument; debug text \"CharacterId\"")]
    public int NpcParamId;

    /// <summary>Number of the character model (c0100 is 100).</summary>
    [FieldOffset(0x6C)]
    [Source("debug text prints it as c%04d")]
    public int ModelId;

    [FieldOffset(0x70)]
    [Source("state machine 1002 ゴーストか")]
    public uint ChrType;

    /// <summary>Team deciding who is an enemy or a friend, without the change by SpEffects.</summary>
    [FieldOffset(0x74)]
    [Source("debug text \"TEAM_TYPE: %d\"; 9F64D0 sets it from NpcParam.teamType or RoleParam.teamType; EMEVD setter 7507D0")]
    public int TeamType;

    /// <summary>Handle that names the character to other players; -1 none. Not used in single player.</summary>
    [FieldOffset(0x78)]
    [Source("9F8100, A05060 and 9F6320 pass it to WorldChrMan (A4A650) to find its network entry")]
    public int NetHandle;

    [FieldOffset(0x80)]
    public SprjFD4MdlMtx MdlMtx;

    [FieldOffset(0xBC)]
    public uint Unk_BC;

    [FieldOffset(0xC0)]
    public float Unk_C0;

    [FieldOffset(0xC4)]
    public float Unk_C4;

    /// <summary>Position the character was created at.</summary>
    [FieldOffset(0xD0)]
    [Source("9F6060 stores the position it is created with")]
    public Vector4 CreatePosition;

    /// <summary>Position a character other than the main player returns to when it gets onto the ground of a map block that isn't its own.</summary>
    [FieldOffset(0xE0)]
    [Source("A01D70 stores it on the first ground touched, 9F60C0 for an event or the AI; 9F5820 puts the character back there")]
    public Vector4 FirstGroundPosition;

    /// <summary>Rotation that belongs to FirstGroundPosition.</summary>
    [FieldOffset(0xF0)]
    [Source("9F6060 and 9F60C0 store it with FirstGroundPosition")]
    public Vector4 FirstGroundRotation;

    /// <summary>Length of the last update of this character (seconds).</summary>
    [FieldOffset(0x108)]
    [Source("A4B570 and 9F78A0 store the time of the update")]
    public float DeltaTime;

    /// <summary>How seldom the character is updated: 0 in every frame, then 2, 5 and 30 the farther away it is; negative while it isn't updated.</summary>
    [FieldOffset(0x110)]
    [Source("9F6270 stores the level A4E8E0 picks by distance and view; EMEVD setter 74FAE0 (ChrCmd_ForceSetOmissionLevel) stores a fixed one; debug text \"update level\"")]
    public int UpdateFrequency;

    /// <summary>Not named yet. Seen: set to the result of 10781F0; points to an object: reads its +0 (UInt64); passed as rcx to virtual 48 of NS_SPRJ::StageRend.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Not named yet. Seen: set to a new object of 20h bytes; points to an object: reads its +0 (UInt32); points to an object: reads its +4 (UInt32).</summary>
    [FieldOffset(0x120)]
    public ChrIns_120* Unk_120;

    [FieldOffset(0x130)]
    public CSTargetVelocityRecorder TargetVelocityRecorder;

    [FieldOffset(0x1070)]
    [Source("state machine 1118 ロック中か")]
    public byte IsLockedOn;

    /// <summary>Position of the point locked on to.</summary>
    [FieldOffset(0x1080)]
    [Source("LockTgtManImp update 9C5FE0 writes it (9C7C3B); getter 9EFDB0 returns it while IsLockedOn")]
    public Vector4 LockTargetPosition;

    [FieldOffset(0x1090)]
    [Source("state machine 213 ロック角度状態を取得")]
    public uint LockAngleState;

    [FieldOffset(0x1094)]
    [Source("state machine 282 新ロック状態取得")]
    public uint NewLockState;

    [FieldOffset(0x1098)]
    public SprjClothState ClothState;

    /// <summary>How the cloth is simulated: -5 not set yet, -4 not updated, -3 out of view, -2 only moved along, -1 follows the skin animation, 0 simulated, 1 changing over to the skin animation, 2 at rest and not simulated.</summary>
    [FieldOffset(0x10C8)]
    [Source("9F51A0 sets it; A48730 and A4C6C0 pick it; virtual 500 (A01970) switches over it; 1045810 counts the characters in each mode under the labels of 10462A0")]
    public int ClothUpdateMode;

    /// <summary>Updates the cloth has missed while out of view.</summary>
    [FieldOffset(0x10CC)]
    [Source("A01970 counts it up while ClothUpdateMode is -3, at most to SprjClothImp.WarpSkipCount; 9F51A0 then resets the cloth")]
    public int ClothSkippedUpdates;

    /// <summary>Multiplier of the posture recovery. Always 1 unless changed from outside.</summary>
    [FieldOffset(0x10D0)]
    [Source("A04850 multiplies the posture recovery by it (A04996) and adds the result to the posture (BD4DE0); the constructor and A37560 store 1")]
    public float PostureRecoverRate;

    [FieldOffset(0x10E0)]
    public ChrBulletEmitterSlot ChrBulletEmitterSlot;

    /// <summary>Position and direction of the player camera, as three rows of four values. Only filled in for the player.</summary>
    [FieldOffset(0x1190)]
    [Source("734790 stores three rows of the matrix of ChrCam here after updating the follow or aim camera; 9F0E00 aims shots with it")]
    public fixed float CameraMatrix[12];

    /// <summary>Selected item; its low 28 bits are the EquipParamGoods row. -1 none.</summary>
    [FieldOffset(0x11C0)]
    [Source("A369B0 stores the item in the selected slot; A28160 copies it on use")]
    public int GoodsId;

    /// <summary>Item that is being used; its low 28 bits are the EquipParamGoods row. -1 none.</summary>
    [FieldOffset(0x11C4)]
    [Source("debug text 9FAD10 \"current item ID\" prints the low 28 bits; A28160 stores GoodsId here; animation event B57740 uses the item")]
    public int UsedGoodsId;

    [FieldOffset(0x11D0)]
    [Source("SpEffect give trace")]
    public SpecialEffect* SpecialEffect;

    /// <summary>Handle of the character whose hit killed this one; -1 none.</summary>
    [FieldOffset(0x11E4)]
    [Source("the damage functions B65BB9 and B6EA09 store the attacker only when the hit left no HP; B9811D stores -1 before a fall death; the Lua HP condition 668760 compares it; debug text \"m_hLastAttacker\"")]
    public int KillerHandle;

    /// <summary>Lock-on points switched off, one bit for each of the dummy polys 220 to 227.</summary>
    [FieldOffset(0x11E8)]
    [Source("EMEVD 2004[50] setter 750710 changes one bit")]
    public byte DisabledLockPoints;

    /// <summary>
    /// Bit 0: IsUpdateFrequencyForced. Set: UpdateFrequency replaces the distance based rate (74FAE0 sets it; debug text "OmissionLock")<br/>
    /// Bit 1: IsUpdateForced. Set: the next update runs whatever the distance. That update clears it (debug text "1 frame force update"; A04850 clears it)<br/>
    /// Bit 2: IsReducedUpdate. Only a part of the update was run in this frame because the character is far away (debug text 9FAD10 shows it as the omission state)<br/>
    /// Bit 3: IsInMapDisplayGroup. At least one of its draw groups is on, or an event forces its update level (A4E8E0 sets it from the display groups)<br/>
    /// Bit 4: IsInView. The character is inside the view of the camera (A4F34E stores the view test)<br/>
    /// Bit 6: HasStoodOnGround. The character has stood on ground, and FirstGround is filled in (A01D70 sets it once with FirstGround)<br/>
    /// Bit 7: IsDisplayMaskOverridden. An event or an animation changed which parts of the model are shown (EMEVD setter 74F220 (ChrCmd_ChangeDispMask), animation event B54330 and A14210 (mask kept in SavedState) set it; A13EB0 clears it, A1399E tests it)<br/>
    /// </summary>
    [FieldOffset(0x1A10)]
    public byte Flags_1A10;
    public readonly bool IsUpdateFrequencyForced => (Flags_1A10 >> 0 & 1) != 0;
    public readonly bool IsUpdateForced => (Flags_1A10 >> 1 & 1) != 0;
    public readonly bool IsReducedUpdate => (Flags_1A10 >> 2 & 1) != 0;
    public readonly bool IsInMapDisplayGroup => (Flags_1A10 >> 3 & 1) != 0;
    public readonly bool IsInView => (Flags_1A10 >> 4 & 1) != 0;
    public readonly bool HasStoodOnGround => (Flags_1A10 >> 6 & 1) != 0;
    public readonly bool IsDisplayMaskOverridden => (Flags_1A10 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: PrecisionAiming (state machine 234 精密射撃中か)<br/>
    /// Bit 1: HasCameraMatrix. CameraMatrix is filled in. Clear while the view changes between the follow and aim camera (734790 clears it at each camera update and sets it when it fills CameraMatrix; 9F0E00 tests it)<br/>
    /// Bit 2: WasKilledByPlayer. The last hit came from the player and killed the character (9F6100, called by the damage function B6E150, clears it at each hit and sets it when the HP is gone and the attacker is the main player)<br/>
    /// Bit 3: IsVisible. Clear: the model isn't drawn (Lua SetDrawEnable 6D6A40 writes it; debug text "IsDraw")<br/>
    /// Bit 4: CanTakeItems. The dead character has items to pick up (debug text "EnableGetItem"; 9FFF50 sets it after the item lot)<br/>
    /// Bit 5: IsInvincible. Takes no damage, set by an event (EMEVD 2004[15] setter 74F9F0 (ChrCmd_EnableInvincible); 9F3250 and 9F3300 test it)<br/>
    /// Bit 7: IsDeathForced. The character was killed by the game and its death still has to be carried out (9EE7E0, 9EE830, 9EE8A0 and 9F67D0 set it; 9F7070 carries the death out and clears it)<br/>
    /// </summary>
    [FieldOffset(0x1A11)]
    public byte Flags_1A11;
    public readonly bool PrecisionAiming => (Flags_1A11 >> 0 & 1) != 0;
    public readonly bool HasCameraMatrix => (Flags_1A11 >> 1 & 1) != 0;
    public readonly bool WasKilledByPlayer => (Flags_1A11 >> 2 & 1) != 0;
    public readonly bool IsVisible => (Flags_1A11 >> 3 & 1) != 0;
    public readonly bool CanTakeItems => (Flags_1A11 >> 4 & 1) != 0;
    public readonly bool IsInvincible => (Flags_1A11 >> 5 & 1) != 0;
    public readonly bool IsDeathForced => (Flags_1A11 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsItemRewardGiven. The item drop was given already (9FFF50 tests and sets it)<br/>
    /// Bit 1: IsSoulsRewardGiven. The sen and skill experience were given already (9FFD50 tests and sets it)<br/>
    /// Bit 2: IsInUnsafeArea. An area of the map says that the ground here isn't safe to return to (map area handler 9EDF20 sets it, 9EACF0 clears it; A00B40 and A00C50 test it; debug text calls it "in no-summon area")<br/>
    /// Bit 3: IsAlwaysDrawn. Drawn whatever its draw groups say (EMEVD 2004[54] setter 7502C0 (ChrCmd_SetAlwaysDraw))<br/>
    /// Bit 4: IsRewardDisabled. Dying gives no items, sen or experience (debug text "IsDisableCollection"; 9EDD80 sets it from ChrCmd_ForceDead; 9EAF60 and 9FFD50 test it)<br/>
    /// Bit 5: IsHpBarHidden. An event hides the HP bar of the character, also while it is locked on to (EMEVD 2004[30] setter 9EDDA0 (ChrCmd_DisableHpGauge); 9C7C55 skips showing the gauge of the locked target (8C6A40), BD700A the gauge when posture is lost)<br/>
    /// Bit 6: IsEventGenerated. An event script can bring the character back to life with RequestGenerate (Lua SetEventGenerate 6DA670 sets it; Lua RequestGenerate 68CDE0 tests it before it revives the character (virtual 568))<br/>
    /// Bit 7: IsOnSafeGround. Stands on ground that is safe to return to (A04500 stores the result of A00B40 each update)<br/>
    /// </summary>
    [FieldOffset(0x1A12)]
    public byte Flags_1A12;
    public readonly bool IsItemRewardGiven => (Flags_1A12 >> 0 & 1) != 0;
    public readonly bool IsSoulsRewardGiven => (Flags_1A12 >> 1 & 1) != 0;
    public readonly bool IsInUnsafeArea => (Flags_1A12 >> 2 & 1) != 0;
    public readonly bool IsAlwaysDrawn => (Flags_1A12 >> 3 & 1) != 0;
    public readonly bool IsRewardDisabled => (Flags_1A12 >> 4 & 1) != 0;
    public readonly bool IsHpBarHidden => (Flags_1A12 >> 5 & 1) != 0;
    public readonly bool IsEventGenerated => (Flags_1A12 >> 6 & 1) != 0;
    public readonly bool IsOnSafeGround => (Flags_1A12 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsPositionResetRequested. The new position is put on the model and the control in the next update (811E80 sets it after a warp; A04500 applies the position (virtual 78) and clears it)<br/>
    /// Bit 3: IsTransformed. A mimicry effect is active (SpEffect state 95) (A02A10 stores whether SpEffect state 95 is active)<br/>
    /// Bit 5: HasChangedSides. SpEffect state 132 is active: the character counts as team type 15 (A02A10 stores whether SpEffect state 132 is active and resets the AI on a change; 9F1510 returns team type 15 while that state is active)<br/>
    /// Bit 6: IsIronSkinned. SpEffect state 134 (Iron Flesh) is active on the player. Meant to make hits sound and look like metal; has no effect in this game (A02A10 stores whether SpEffect state 134 is active on a player; BA8840, BA8A50 and BA8D20, its only readers, hand it to 843010 and 843020, which return the hit material unchanged)<br/>
    /// Bit 7: IsRenderStageSetUp. The model of the character was handed to the renderer (virtual 90 (9E9600) sets it and adds the model to a StageRend; virtual 98 (9F42D0) takes the model out and clears it)<br/>
    /// </summary>
    [FieldOffset(0x1A13)]
    public byte Flags_1A13;
    public readonly bool IsPositionResetRequested => (Flags_1A13 >> 0 & 1) != 0;
    public readonly bool IsTransformed => (Flags_1A13 >> 3 & 1) != 0;
    public readonly bool HasChangedSides => (Flags_1A13 >> 5 & 1) != 0;
    public readonly bool IsIronSkinned => (Flags_1A13 >> 6 & 1) != 0;
    public readonly bool IsRenderStageSetUp => (Flags_1A13 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsCamouflaged. A camouflage SpEffect is active that also silences the animation sounds of the types 8 and 9 (ChrCamouflageSlot 9D6A80 sets it for an effect with that option, 9D28C0 clears it; B55850 and B5AE50 skip sounds while set)<br/>
    /// Bit 2: IsOnMovingObject. Stands on an object that is moving, such as a lift (A02120 stores it; debug text "on an object that is moving")<br/>
    /// Bit 3: IsGravityOffAfterFade. The character stops falling when its fade is over (9EE4A0 stores its argument; 9F6B20 sets the physics flag when FadeOpacity reaches 0)<br/>
    /// Bit 4: IsFromMap. The character was placed in the map and not created by the game (constructor 9E7A60 sets it when the creation data names an MSB and a part of it; 9F34B0 tests it)<br/>
    /// Bit 5: HasEventPartsDamage. An event gave the character damageable parts; their HP is adjusted each second (6DBC70 sets it (6DBDAA); A02A10 tests it)<br/>
    /// Bit 6: IsTaskUpdateNeeded. The update tasks are set up again because the character was enabled or disabled (9F5380 and 9F47E0 set it; 9F44C0 registers the update tasks again; 9F6B20 clears it)<br/>
    /// Bit 7: IsActivatedImmediately. The character becomes active without waiting for its turn. Otherwise only a few characters are activated in one update (EMEVD setter 74FDF0 (ChrCmd_ImmediateActivate), and the constructor for model c3140; 9F4AA0 then skips the limit of characters activated in one update)<br/>
    /// </summary>
    [FieldOffset(0x1A14)]
    public byte Flags_1A14;
    public readonly bool IsCamouflaged => (Flags_1A14 >> 0 & 1) != 0;
    public readonly bool IsOnMovingObject => (Flags_1A14 >> 2 & 1) != 0;
    public readonly bool IsGravityOffAfterFade => (Flags_1A14 >> 3 & 1) != 0;
    public readonly bool IsFromMap => (Flags_1A14 >> 4 & 1) != 0;
    public readonly bool HasEventPartsDamage => (Flags_1A14 >> 5 & 1) != 0;
    public readonly bool IsTaskUpdateNeeded => (Flags_1A14 >> 6 & 1) != 0;
    public readonly bool IsActivatedImmediately => (Flags_1A14 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsSetUp. The character is loaded and set up in the world (virtual 48 (9F47E0) sets it, virtual 58 (9F4700) clears it; getter 9F37C0)<br/>
    /// Bit 1: IsDeathFading. The body is fading out (A02A10 sets it with FadeOpacity and FadeRate)<br/>
    /// Bit 2: IsOnSafeGroundOrLadder. Like IsOnSafeGround, but also set on a ladder, and under water only while touching the ground (A04500 stores the result of A00C50 each update; ReplayRecorder A3BC90 waits for it)<br/>
    /// Bit 3: IsFirstGroundOverridden. FirstGroundPosition was given by an event or the AI (9F60C0 sets it with FirstGroundPosition, 9F6060 clears it)<br/>
    /// Bit 4: IsWaterDeath. Killed by deep water, because it can't swim (9EE830 sets it, called by the map area handler 9EDF20 only with NpcParam.isDeadSwimMapCollision; 9F7070 takes death reason 13 from it)<br/>
    /// Bit 5: IsHitDropGiven. The one-time drop of items and sen for a special hit was given already (9EAF60 tests it, gives NpcParam.damageDropItemLotId and damageDropSoul and sets it; the damage function B6E150 calls it for hits with a certain flag)<br/>
    /// Bit 6: IsFallDeath. Killed by the fall (9EE8A0 sets it; 9F7070 takes death reason 16 from it)<br/>
    /// Bit 7: HasBeenUpdated. The character was updated at least once since it was set up (A05060 sets it at the first update, 9F4600 clears it; AI targeting 60E990 and 62BF30 ignore characters without it)<br/>
    /// </summary>
    [FieldOffset(0x1A15)]
    public byte Flags_1A15;
    public readonly bool IsSetUp => (Flags_1A15 >> 0 & 1) != 0;
    public readonly bool IsDeathFading => (Flags_1A15 >> 1 & 1) != 0;
    public readonly bool IsOnSafeGroundOrLadder => (Flags_1A15 >> 2 & 1) != 0;
    public readonly bool IsFirstGroundOverridden => (Flags_1A15 >> 3 & 1) != 0;
    public readonly bool IsWaterDeath => (Flags_1A15 >> 4 & 1) != 0;
    public readonly bool IsHitDropGiven => (Flags_1A15 >> 5 & 1) != 0;
    public readonly bool IsFallDeath => (Flags_1A15 >> 6 & 1) != 0;
    public readonly bool HasBeenUpdated => (Flags_1A15 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsWaterDeathSfxShown. The splash effect of a character that dies in deep water was shown already (9EDF20 tests it, plays SFX 601100 once and sets it)<br/>
    /// Bit 1: IsBlockChangeDeath. The player was killed for diving from one map block into another (A37560 calls 9F67D0 when the map block changes while the player dives; 9F7070 takes death reason 17 from it)<br/>
    /// </summary>
    [FieldOffset(0x1A16)]
    public byte Flags_1A16;
    public readonly bool IsWaterDeathSfxShown => (Flags_1A16 >> 0 & 1) != 0;
    public readonly bool IsBlockChangeDeath => (Flags_1A16 >> 1 & 1) != 0;

    /// <summary>Seconds until the HP of the event parts is adjusted again.</summary>
    [FieldOffset(0x1A18)]
    [Source("A02A10 counts it down from 1 s, then adjusts the event parts (6DB940)")]
    public float EventPartsUpdateTimeLeft;

    /// <summary>Added by an event to the priority that decides which player controls the character.</summary>
    [FieldOffset(0x1A1C)]
    [Source("EMEVD 2004[28] setter 9F4340; 9F0230 adds it to NetworkUpdatePriority; debug text \"authority added by an event\"")]
    public int NetworkUpdateAuthority;

    /// <summary>Second value added to NetworkUpdatePriority; always 0.</summary>
    [FieldOffset(0x1A20)]
    [Source("9F0230 adds it to NetworkUpdatePriority; the constructor and the throw code (803A00 through 9F4350) write it, both with 0")]
    public int NetworkUpdatePriorityOffset;

    /// <summary>Entity ID by which event scripts name the character; -1 none.</summary>
    [FieldOffset(0x1A24)]
    [Source("A11F60 and A217A0 store the first value of the map part's entity data; virtual 518 (A29530) returns it, for the main player a fixed number")]
    public int EventEntityId;

    /// <summary>Navmesh face the character stands on.</summary>
    [FieldOffset(0x1A28)]
    [Source("9FA0C0, 9FE990 and A04850 update and show it")]
    public ChrNavimeshFace* NavimeshFace;

    /// <summary>Stance chosen by the player. Kept from an earlier game.</summary>
    [FieldOffset(0x1A30)]
    [Source("A37560 inverts it on the switch input; debug text \"stance switch\"")]
    public bool IsStanceSwitched;

    /// <summary>Slot of the mimicry form; -1 none.</summary>
    [FieldOffset(0x1A34)]
    [Source("A02A10 stores the slot 10C3E80 picks from MapMimicryEstablishmentParam")]
    public int MimicryFormSlot;

    /// <summary>MapMimicryEstablishmentParam row of the form; -1 none.</summary>
    [FieldOffset(0x1A38)]
    [Source("A02A10 stores the row next to MimicryFormSlot")]
    public int MimicryParamId;

    /// <summary>Kind of ghost: 0 none, 1 replay ghost, 2 phantom of another player.</summary>
    [FieldOffset(0x1A3C)]
    [Source("debug text \"GhostType\"; A057A0 sets 1 for a ReplayGhostIns, 9A8530 0 or 2")]
    public int GhostType;

    /// <summary>0 fine, 1 at 30 % HP or less, 2 dead, 3 dead while SpEffect state 352 is active.</summary>
    [FieldOffset(0x1A40)]
    [Source("A02A10 works it out from the share of HP and SpEffect state 352; the HUD E34F40 shows the HP bar by it")]
    public byte HpState;

    /// <summary>Opacity asked for by animations, 0 to 1.</summary>
    [FieldOffset(0x1A44)]
    [Source("7DEFA0 resets it to 1 each update or sets 0 for the hide flag; animation events B54490 and B54E90 write it")]
    public float RequestedOpacity;

    /// <summary>Opacity of a fade such as the one after death, 0 to 1.</summary>
    [FieldOffset(0x1A48)]
    [Source("9F6B20 adds FadeRate to it")]
    public float FadeOpacity;

    /// <summary>Change of FadeOpacity per second; negative fades out.</summary>
    [FieldOffset(0x1A4C)]
    [Source("9F6B20 adds it times the frame time to FadeOpacity; 9EE4A0 works it out from a duration")]
    public float FadeRate;

    /// <summary>Opacity from camouflage effects.</summary>
    [FieldOffset(0x1A50)]
    [Source("ChrCamouflageSlot 9D6A80 multiplies it, 9D28C0 sets it back to 1")]
    public float CamouflageOpacity;

    /// <summary>Opacity of the phantom colour; 1 without one.</summary>
    [FieldOffset(0x1A54)]
    [Source("virtual 778 (9F62C0) reads PhantomParam.alpha into it")]
    public float PhantomOpacity;

    /// <summary>Opacity set for this frame only, 0 to 1.</summary>
    [FieldOffset(0x1A58)]
    [Source("virtual 400 (9F45D0) writes it; 9F6B20 uses it once and sets it back to 1")]
    public float FrameOpacity;

    /// <summary>The character casts a shadow.</summary>
    [FieldOffset(0x1A5C)]
    [Source("debug text \"casts a shadow\"")]
    public bool IsShadowCast;

    /// <summary>The character is drawn with motion blur.</summary>
    [FieldOffset(0x1A5D)]
    [Source("debug text \"motion blur\"; 9F6B20 hands it to the model")]
    public bool IsMotionBlurOn;

    /// <summary>An animation asks for feedback blur in this frame.</summary>
    [FieldOffset(0x1A5E)]
    [Source("debug text \"feedback blur (TAE)\"; animation event B59445 sets it, A04850 clears it")]
    public bool IsFeedbackBlurOn;

    [FieldOffset(0x1A5F)]
    [Source("9F45D0 sets it when FrameOpacity is under 1; 9F6B20 hands it to the model")]
    public bool IsFrameTransparent;

    /// <summary>PhantomParam row forced by a SpEffect; negative none.</summary>
    [FieldOffset(0x1A60)]
    [Source("9F6B20 reads it from the active SpEffects (SpEffectVfxParam.phantomParamOverwriteId); -2 at the start")]
    public int PhantomParamId;

    /// <summary>Draw groups of the character, taken from the collision it stands on.</summary>
    [FieldOffset(0x1A68)]
    [Source("9F5820 copies them from the ground stood on; debug text \"DrawGroup\"")]
    public fixed uint DrawGroups[8];

    /// <summary>Display groups of the collision it stands on: what is shown from there.</summary>
    [FieldOffset(0x1A88)]
    [Source("9F5820 copies them from the ground stood on; debug text \"DispGroup\"")]
    public fixed uint DisplayGroups[8];

    /// <summary>Groups for which the character stays loaded, taken from the collision it stands on.</summary>
    [FieldOffset(0x1AA8)]
    [Source("9F5820 copies them from the ground stood on; debug text \"BackReadGroup\"")]
    public fixed uint BackreadGroups[8];

    /// <summary>Play region of the ground.</summary>
    [FieldOffset(0x1AC8)]
    [Source("9F5820 stores it from the ground; debug text \"playRegionId\"")]
    public int PlayRegionId;

    /// <summary>Sound space of the ground, which picks the reverb.</summary>
    [FieldOffset(0x1ACC)]
    [Source("9F5820 stores it from the ground (9B5E70); debug text \"SoundSpace\"")]
    public byte SoundSpaceId;

    [FieldOffset(0x1ACD)]
    [Source("state machine 3040 マップ視界タイプ取得; the low 4 bits")]
    public byte MapVisibilityType;

    /// <summary>World height of the water surface over the ground.</summary>
    [FieldOffset(0x1AD0)]
    [Source("9F5820 stores it from the ground (9B5DB0)")]
    public float WaterSurfaceHeight;

    /// <summary>Collision the character stands on; null for none.</summary>
    [FieldOffset(0x1AD8)]
    [Source("9F5820 stores the collision it copies the groups from")]
    public nint Ground;

    /// <summary>Value of Ground in the update before.</summary>
    [FieldOffset(0x1AE0)]
    [Source("9F78A0 copies Ground here each update")]
    public nint PreviousGround;

    /// <summary>Collision the character first stood on.</summary>
    [FieldOffset(0x1AE8)]
    [Source("A01D70 copies Ground here when it sets HasStoodOnGround")]
    public nint FirstGround;

    /// <summary>Opacity of the floor under the character, 0 to 1.</summary>
    [FieldOffset(0x1AF0)]
    [Source("A01D70 copies it from the physics; debug text \"FloorAlpha\"")]
    public float GroundAlpha;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1AF4)]
    public byte Unk_1AF4;

    /// <summary>The ground settings are read again.</summary>
    [FieldOffset(0x1AF5)]
    [Source("virtual 698 (9F8100) sets it after a warp; A04350 clears it once there is ground")]
    public bool IsGroundResetRequested;

    /// <summary>Goes with IsGroundResetRequested: the ground is looked for with collision filter 8 instead of the character's own.</summary>
    [FieldOffset(0x1AF6)]
    [Source("A4DB20 copies WorldChrManImp.UsesGroundFilter8 here; A04350 and 9F76A0 hand it to BC3FC0, which then casts its ray with collision filter 8")]
    public bool UsesGroundFilter8;

    /// <summary>Debug: pauses the game when the ragdoll gets into the ground.</summary>
    [FieldOffset(0x1AF7)]
    [Source("debug menu item \"Pause when Ragdoll Penetrating\"")]
    public bool DebugPauseOnRagdollHit;

    /// <summary>Debug: pauses the game when the root of the ragdoll gets into the ground.</summary>
    [FieldOffset(0x1AF8)]
    [Source("debug menu item \"Pause when Ragdoll Root Penetrating\"")]
    public bool DebugPauseOnRootHit;

    /// <summary>Largest angles by which the body tilts to follow the slope of the ground: front, back, to either side (radians).</summary>
    [FieldOffset(0x1B00)]
    [Source("animation event 708 (B57620) fills it in degrees; A036F0 cuts the angles to it; debug text 9EB0A0 \"largest angle: front, back, left and right\"")]
    public fixed float SlopeTiltMaxAngles[3];

    /// <summary>Slope from which the body starts to tilt: front, back, to either side (radians). Smaller slopes are ignored.</summary>
    [FieldOffset(0x1B10)]
    [Source("animation event 708 (B57620) fills it in degrees; A036F0 uses 0 for a smaller slope; debug text 9EB0A0 \"start angle: front, back, left and right\"")]
    public fixed float SlopeTiltStartAngles[3];

    /// <summary>Current tilt of the body to the front or back (radians).</summary>
    [FieldOffset(0x1B20)]
    [Source("A036F0 moves it towards the slope of the ground and tilts the body by it; debug text 9EB0A0 \"current angle: front and back\"")]
    public float SlopeTiltPitch;

    /// <summary>Current tilt of the body to the left or right (radians).</summary>
    [FieldOffset(0x1B24)]
    [Source("A036F0 moves it towards the slope of the ground and tilts the body by it; debug text 9EB0A0 \"current angle: left and right\"")]
    public float SlopeTiltRoll;

    /// <summary>Part of the tilt done in one step of 1/30 s, 0 to 1.</summary>
    [FieldOffset(0x1B30)]
    [Source("animation event 708 (B57620) stores it; virtual 598 hands it to A036F0; debug text 9EB0A0 \"correction gain\"")]
    public float SlopeTiltGain;

    /// <summary>What GroundSlopeAngles is worked out from: 0 the ground under the character, 1 the ground points of the foot IK. With other values the ground counts as flat.</summary>
    [FieldOffset(0x1B34)]
    [Source("animation event 708 (B57620, through 9F65D0) stores it; 9F9360 picks the normal by it; debug text 9EB0A0 \"angle calculation base\"")]
    public byte SlopeAngleBase;

    [FieldOffset(0x1B40)]
    public ChrSlotSysBase ChrSlotSysBase;

    /// <summary>Not named yet. Seen: compared with 0; dec; set to 0.</summary>
    [FieldOffset(0x1B88)]
    public ulong Unk_1B88;

    /// <summary>Seconds since the groups were sent to other players. Not used in single player.</summary>
    [FieldOffset(0x1B94)]
    [Source("A05060 counts it up to 1 s and sends the three groups when AreGroupsChanged")]
    public float GroupSendTime;

    /// <summary>The groups changed and are still to be sent to other players.</summary>
    [FieldOffset(0x1B98)]
    [Source("9F5820 sets it, A05060 clears it after sending")]
    public bool AreGroupsChanged;

    /// <summary>ObjectStoodOn is valid.</summary>
    [FieldOffset(0x1BB0)]
    [Source("A02120 sets it with ObjectStoodOn and clears it at the next update")]
    public bool IsObjectStoodOnSet;

    /// <summary>Movable object the character stands on. Only valid while IsObjectStoodOnSet is set.</summary>
    [FieldOffset(0x1BB8)]
    [Source("A02120 stores the object from the ground hit, but not for the main player")]
    public nint ObjectStoodOn;

    /// <summary>Number of the rigid body of ObjectStoodOn.</summary>
    [FieldOffset(0x1BC0)]
    [Source("A02120 stores the rigid body number and passes it to 945D20")]
    public int ObjectStoodOnPart;

    /// <summary>Impulse with which the character breaks objects by walking into them.</summary>
    [FieldOffset(0x1BC8)]
    [Source("debug text \"Obj Down Impulse\"")]
    public float ObjectBreakImpulse;

    /// <summary>Distance at which the character becomes active, replacing the default (metres); 0 or less uses the default.</summary>
    [FieldOffset(0x1BD8)]
    [Source("debug text \"activate distance, off at 0 or less\"")]
    public float ActivateDistance;

    /// <summary>Distance at which the character stops being active, replacing the default (metres); 0 or less uses the default.</summary>
    [FieldOffset(0x1BDC)]
    [Source("debug text \"deactivate distance, off at 0 or less\"")]
    public float DeactivateDistance;

    /// <summary>Square of the distance to the main player (square of metres); negative when not worked out.</summary>
    [FieldOffset(0x1BE0)]
    [Source("debug text prints its root as distance to the local player")]
    public float DistanceSquared;

    /// <summary>The ground was read at least once since the character was set up.</summary>
    [FieldOffset(0x1BE8)]
    [Source("A01D70 sets it, 9F47E0 clears it")]
    public bool IsGroundRead;

    /// <summary>Updated in every frame because it stands on a moving object.</summary>
    [FieldOffset(0x1BE9)]
    [Source("A02120 sets it with IsUpdateFrequencyForced while standing on a moving object, and clears both later")]
    public bool IsUpdateForcedByObject;

    /// <summary>The player hasn't moved at all since the start for so long that he counts as away.</summary>
    [FieldOffset(0x1BEB)]
    [Source("A04850 sets it once IdleTime passes GameSystemParam.UncontrolledMoveThresholdTime, only while HasEverMoved is clear; debug text \"regarded as left alone\"")]
    public bool IsIdle;

    /// <summary>The character was moved at least once. From then on IsIdle stays clear.</summary>
    [FieldOffset(0x1BEC)]
    [Source("A04850 sets it when the stick moves; debug text \"had input at least once\"")]
    public bool HasEverMoved;

    /// <summary>Total time without movement (seconds).</summary>
    [FieldOffset(0x1BF0)]
    [Source("A04850 adds the frame time while the stick speed is under IdleSpeed and never clears it")]
    public float IdleTime;

    /// <summary>Speed under which the character counts as not moved (metres per second).</summary>
    [FieldOffset(0x1BF4)]
    [Source("debug text \"speed regarded as left alone\"")]
    public float IdleSpeed;

    /// <summary>Not named yet. Seen: compared with 0; set to 1; set to FFFF0000h.</summary>
    [FieldOffset(0x1BFA)]
    public byte Unk_1BFA;

    [FieldOffset(0x1C00)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask;

    [FieldOffset(0x1C30)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1C30;

    [FieldOffset(0x1C60)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1C60;

    [FieldOffset(0x1C90)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1C90;

    [FieldOffset(0x1CC0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1CC0;

    [FieldOffset(0x1CF0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1CF0;

    [FieldOffset(0x1D20)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1D20;

    [FieldOffset(0x1D50)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1D50;

    [FieldOffset(0x1D80)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1D80;

    [FieldOffset(0x1DB0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1DB0;

    [FieldOffset(0x1DE0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1DE0;

    [FieldOffset(0x1E10)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1E10;

    [FieldOffset(0x1E40)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1E40;

    [FieldOffset(0x1E70)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1E70;

    [FieldOffset(0x1EA0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1EA0;

    [FieldOffset(0x1ED0)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1ED0;

    [FieldOffset(0x1F00)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask_1F00;

    /// <summary>Not named yet. Seen: compared with 0; set to 2.</summary>
    [FieldOffset(0x1F30)]
    public uint Unk_1F30;

    /// <summary>The debug menu of the character exists.</summary>
    [FieldOffset(0x1F34)]
    [Source("9FF160 sets it, 9EE730 clears it")]
    public bool IsDebugMenuCreated;

    /// <summary>Collision the character starts on.</summary>
    [FieldOffset(0x1F38)]
    [Source("9F57F0 stores the collision named by the map part (A06520); 9F47E0 and A01D70 go back to it")]
    public nint StartGround;

    /// <summary>
    /// Bit 2: IsHitDrawn. A debug menu draws its collision (debug text "Draw Hit")<br/>
    /// Bit 5: IsHitOff. Set by a debug menu: attacks don't hit it (debug text "No Hit")<br/>
    /// Bit 6: IsAttackOff. Set by a debug menu: it doesn't attack (debug text "No Attack")<br/>
    /// Bit 7: IsMoveOff. Set by a debug menu: it doesn't move (debug text "No Move")<br/>
    /// </summary>
    [FieldOffset(0x1F40)]
    public byte Flags_1F40;
    public readonly bool IsHitDrawn => (Flags_1F40 >> 2 & 1) != 0;
    public readonly bool IsHitOff => (Flags_1F40 >> 5 & 1) != 0;
    public readonly bool IsAttackOff => (Flags_1F40 >> 6 & 1) != 0;
    public readonly bool IsMoveOff => (Flags_1F40 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 3: IsDirectionDrawn. A debug menu draws its direction (debug text "Draw Direction")<br/>
    /// Bit 4: IsUpdateOff. Set by a debug menu: it isn't updated (debug text "No Update")<br/>
    /// Bit 6: IsOnMovableObject. Stands on an object that can move, such as a lift, moving or not (A02120 sets it; debug text "on an object that can move")<br/>
    /// </summary>
    [FieldOffset(0x1F41)]
    public byte Flags_1F41;
    public readonly bool IsDirectionDrawn => (Flags_1F41 >> 3 & 1) != 0;
    public readonly bool IsUpdateOff => (Flags_1F41 >> 4 & 1) != 0;
    public readonly bool IsOnMovableObject => (Flags_1F41 >> 6 & 1) != 0;

    /// <summary>
    /// Bit 1: IsCounterDrawn. A debug menu draws its counters (debug text "Draw Counter")<br/>
    /// Bit 2: IsHeadSpinForced (debug text "Force Enable Head Spin")<br/>
    /// Bit 4: IsGoodsUseFree. Set by a debug menu: items aren't used up (debug text "No Goods Consume")<br/>
    /// Bit 6: IsNoLockAreaDrawn. A debug menu draws the area under the character in which it can't be locked on to (debug text "draws the no-lock-on area under it")<br/>
    /// </summary>
    [FieldOffset(0x1F42)]
    public byte Flags_1F42;
    public readonly bool IsCounterDrawn => (Flags_1F42 >> 1 & 1) != 0;
    public readonly bool IsHeadSpinForced => (Flags_1F42 >> 2 & 1) != 0;
    public readonly bool IsGoodsUseFree => (Flags_1F42 >> 4 & 1) != 0;
    public readonly bool IsNoLockAreaDrawn => (Flags_1F42 >> 6 & 1) != 0;

    /// <summary>Set by a debug menu: spirit emblems aren't used up.</summary>
    [FieldOffset(0x1F43)]
    [Source("debug text \"No ResourceItem Consume\"; 9F2C70 tests it")]
    public bool IsResourceItemUseFree;

    /// <summary>Set by a debug menu: event commands for the character, one for each slot, as scripts give them with SetEventCommand.</summary>
    [FieldOffset(0x1F44)]
    [Source("debug menu 9FF160 edits them; 9F9BB0 gives each with its slot number to the event module (BD84E0), as Lua SetEventCommand 68D8B0 does")]
    public fixed int DebugEventCommandIds[4];

    /// <summary>Last message of each slot of EzStateMessageIds; only kept while the debug text is shown.</summary>
    [FieldOffset(0x1F54)]
    [Source("debug text 9FAD10 keeps each value of EzStateMessageIds that isn't -1 here and prints it")]
    public fixed int LastEzStateMessageIds[5];

    /// <summary>Messages the state machine of the character is sending to event scripts.</summary>
    [FieldOffset(0x1F68)]
    [Source("A04850 copies them from the event module; debug text \"messages from EzState to events\"")]
    public fixed int EzStateMessageIds[5];

    /// <summary>Item a debug menu makes the character use.</summary>
    [FieldOffset(0x1F7C)]
    [Source("debug text \"UseItem\"")]
    public int DebugUseItemId;

    /// <summary>Magic a debug menu makes the character use.</summary>
    [FieldOffset(0x1F80)]
    [Source("debug text \"UseMagic\"")]
    public int DebugUseMagicId;

    /// <summary>PhantomParam row forced by a debug menu; -1 none.</summary>
    [FieldOffset(0x1F88)]
    [Source("9F0720 takes it before PhantomParamId")]
    public int DebugPhantomParamId;

    /// <summary>Which part of the game started the last fade.</summary>
    [FieldOffset(0x1F8C)]
    [Source("debug text \"FadeOut From[%d]\"; every caller of the fade stores its own number")]
    public int FadeReason;

    /// <summary>Inside an area where the character is fully visible in the dark.</summary>
    [FieldOffset(0x1F90)]
    [Source("9F5820 stores the result of the full view areas; debug text \"in a full view area\"")]
    public bool IsInBrightArea;

    /// <summary>Set by a debug menu: the model shows the burn effect.</summary>
    [FieldOffset(0x1F91)]
    [Source("debug text \"burning on\"; 9F6B20 tests it")]
    public bool IsBurnEnabled;

    /// <summary>Change of BurnRate per second.</summary>
    [FieldOffset(0x1F94)]
    [Source("debug text \"burn speed\"; 9F6B20")]
    public float BurnSpeed;

    /// <summary>How far the model is burnt.</summary>
    [FieldOffset(0x1F98)]
    [Source("9F6B20 moves it from BurnRateMin to BurnRateMax and starts again")]
    public float BurnRate;

    [FieldOffset(0x1F9C)]
    [Source("debug text \"burn rate, smallest\"")]
    public float BurnRateMin;

    [FieldOffset(0x1FA0)]
    [Source("debug text \"burn rate, largest\"")]
    public float BurnRateMax;

    /// <summary>Set by a debug menu: brightness of the ember effect of the Lords of Cinder. Kept from Dark Souls III.</summary>
    [FieldOffset(0x1FA4)]
    [Source("debug text \"Lord of Cinder EmissiveIntensity\"; 9F6B20")]
    public float LordOfCinderGlow;

    [FieldOffset(0x1FA9)]
    [Source("9F0C30 tests it before DebugRoleId is used")]
    public bool IsDebugRoleUsed;

    /// <summary>Role forced by a debug menu.</summary>
    [FieldOffset(0x1FAC)]
    [Source("9F0C30 looks RoleParam up with it while IsDebugRoleUsed is set")]
    public int DebugRoleId;

    /// <summary>Not named yet. Seen: set to the result of 10D8100; points to an object: reads its +C (UInt32); passed as rdx to 10D7E30.</summary>
    [FieldOffset(0x1FB8)]
    public ulong Unk_1FB8;

    /// <summary>Bone scales set in a debug menu; null normally.</summary>
    [FieldOffset(0x1FC0)]
    [Source("9FE2C0 creates it with the debug menu \"bone scale\"")]
    public ChrBoneScaleDebug* BoneScaleDebug;

    /// <summary>Priority with which this game claims control of the character; the highest wins. Not used in single player.</summary>
    [FieldOffset(0x1FC8)]
    [Source("9F0230 works it out from the distance to the main player, NetworkUpdatePriorityOffset and NetworkUpdateAuthority")]
    public int NetworkUpdatePriority;

    /// <summary>Debug: draws how the character follows uneven ground.</summary>
    [FieldOffset(0x1FCC)]
    [Source("debug menu item \"DispUndulation\"")]
    public bool DebugDrawUndulation;

    /// <summary>Slope of the ground seen from the character: front and back, then left and right (radians). The Slope Tilt angles follow it.</summary>
    [FieldOffset(0x1FD0)]
    [Source("9F9360, called by A036F0 each update, stores them; A036F0 clears them for a character that doesn't tilt; debug text 9EB0A0 \"terrain angle: front and back, left and right\"")]
    public fixed float GroundSlopeAngles[2];

    /// <summary>Direction the ground faces, as used for GroundSlopeAngles.</summary>
    [FieldOffset(0x1FE0)]
    [Source("9F9360 stores the normal it works out GroundSlopeAngles from; A036F0 sets it to straight up for a character that doesn't tilt")]
    public Vector4 GroundNormal;

    /// <summary>Update level forced by a debug menu; -2 none.</summary>
    [FieldOffset(0x1FF0)]
    [Source("debug text \"debug update level\"; 74FAE0 leaves the level alone when set")]
    public int DebugUpdateLevel;

    [FieldOffset(0x1FF8)]
    [Source("table of the character's modules")]
    public ChrModules* Modules;
}
